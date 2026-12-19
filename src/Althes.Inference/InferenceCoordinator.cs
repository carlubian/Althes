using System.Runtime.CompilerServices;

namespace Althes.Inference;

public enum InferenceWorkloadKind
{
    Idle,
    Text,
    /// <summary>M2 hook: exclusive GPU ownership for image generation (ComfyUI).</summary>
    Image
}

public enum InferencePriority
{
    Foreground,
    Background
}

/// <summary>
/// Single-owner GPU coordinator for local inference.
/// Serializes text calls against single-slot runtimes (llama-server -np 1),
/// lets foreground narration preempt background calls (suggestions, goal checks),
/// and provides the exclusive workload boundary needed for M2 text/image GPU switching (R4).
/// </summary>
public interface IInferenceCoordinator : IAsyncDisposable
{
    InferenceWorkloadKind CurrentWorkload { get; }
    string? ActiveTextModel { get; }

    Task<bool> IsTextHealthyAsync(CancellationToken ct = default);

    Task<LlmChatResponse> CompleteTextAsync(
        LlmChatRequest request,
        InferencePriority priority = InferencePriority.Foreground,
        CancellationToken ct = default);

    IAsyncEnumerable<LlmStreamChunk> StreamTextAsync(
        LlmChatRequest request,
        InferencePriority priority = InferencePriority.Foreground,
        CancellationToken ct = default);

    /// <summary>Cancels any in-flight or queued background text work (e.g. suggestions).</summary>
    void CancelBackgroundWork();

    /// <summary>
    /// M2 extension point: acquires exclusive GPU ownership for a non-text workload (e.g. Image),
    /// cancelling background work and optionally unloading the active text model before returning.
    /// </summary>
    Task<IAsyncDisposable> AcquireExclusiveWorkloadAsync(
        InferenceWorkloadKind workload,
        bool unloadTextModelIfNeeded = true,
        CancellationToken ct = default);
}

public sealed class LocalInferenceCoordinator : IInferenceCoordinator
{
    private readonly ILlmProvider _textProvider;
    private readonly SemaphoreSlim _gpuGate = new(1, 1);
    private readonly object _bgLock = new();
    private CancellationTokenSource _backgroundCts = new();
    private volatile InferenceWorkloadKind _currentWorkload = InferenceWorkloadKind.Idle;
    private string? _activeTextModel;

    public LocalInferenceCoordinator(ILlmProvider textProvider)
    {
        _textProvider = textProvider ?? throw new ArgumentNullException(nameof(textProvider));
    }

    public InferenceWorkloadKind CurrentWorkload => _currentWorkload;
    public string? ActiveTextModel => Volatile.Read(ref _activeTextModel);

    public Task<bool> IsTextHealthyAsync(CancellationToken ct = default)
        => _textProvider.IsHealthyAsync(ct);

    public void CancelBackgroundWork()
    {
        CancellationTokenSource old;
        lock (_bgLock)
        {
            old = _backgroundCts;
            _backgroundCts = new CancellationTokenSource();
        }

        try
        {
            old.Cancel();
        }
        finally
        {
            old.Dispose();
        }
    }

    public async Task<LlmChatResponse> CompleteTextAsync(
        LlmChatRequest request,
        InferencePriority priority = InferencePriority.Foreground,
        CancellationToken ct = default)
    {
        if (priority == InferencePriority.Foreground)
            CancelBackgroundWork();

        using var linked = CreateLinkedCts(priority, ct);
        var token = linked?.Token ?? ct;

        await _gpuGate.WaitAsync(token);
        try
        {
            _currentWorkload = InferenceWorkloadKind.Text;
            Volatile.Write(ref _activeTextModel, request.Model);
            return await _textProvider.CompleteAsync(request, token);
        }
        finally
        {
            _currentWorkload = InferenceWorkloadKind.Idle;
            _gpuGate.Release();
        }
    }

    public async IAsyncEnumerable<LlmStreamChunk> StreamTextAsync(
        LlmChatRequest request,
        InferencePriority priority = InferencePriority.Foreground,
        [EnumeratorCancellation] CancellationToken ct = default)
    {
        if (priority == InferencePriority.Foreground)
            CancelBackgroundWork();

        using var linked = CreateLinkedCts(priority, ct);
        var token = linked?.Token ?? ct;

        await _gpuGate.WaitAsync(token);
        try
        {
            _currentWorkload = InferenceWorkloadKind.Text;
            Volatile.Write(ref _activeTextModel, request.Model);

            await foreach (var chunk in _textProvider.StreamAsync(request, token))
            {
                yield return chunk;
            }
        }
        finally
        {
            _currentWorkload = InferenceWorkloadKind.Idle;
            _gpuGate.Release();
        }
    }

    public async Task<IAsyncDisposable> AcquireExclusiveWorkloadAsync(
        InferenceWorkloadKind workload,
        bool unloadTextModelIfNeeded = true,
        CancellationToken ct = default)
    {
        if (workload == InferenceWorkloadKind.Idle)
            throw new ArgumentException("Workload must be Text or Image.", nameof(workload));

        CancelBackgroundWork();
        await _gpuGate.WaitAsync(ct);
        try
        {
            if (workload == InferenceWorkloadKind.Image && unloadTextModelIfNeeded)
            {
                var model = Volatile.Read(ref _activeTextModel);
                if (!string.IsNullOrWhiteSpace(model))
                {
                    await _textProvider.UnloadAsync(model, ct);
                    Volatile.Write(ref _activeTextModel, null);
                }
            }

            _currentWorkload = workload;
            return new WorkloadLease(this);
        }
        catch
        {
            _currentWorkload = InferenceWorkloadKind.Idle;
            _gpuGate.Release();
            throw;
        }
    }

    private CancellationTokenSource? CreateLinkedCts(InferencePriority priority, CancellationToken ct)
    {
        if (priority != InferencePriority.Background)
            return null;

        lock (_bgLock)
        {
            return CancellationTokenSource.CreateLinkedTokenSource(_backgroundCts.Token, ct);
        }
    }

    private void ReleaseExclusiveWorkload()
    {
        _currentWorkload = InferenceWorkloadKind.Idle;
        _gpuGate.Release();
    }

    public ValueTask DisposeAsync()
    {
        CancelBackgroundWork();
        _gpuGate.Dispose();
        return ValueTask.CompletedTask;
    }

    private sealed class WorkloadLease(LocalInferenceCoordinator owner) : IAsyncDisposable
    {
        private int _disposed;

        public ValueTask DisposeAsync()
        {
            if (Interlocked.Exchange(ref _disposed, 1) == 0)
            {
                owner.ReleaseExclusiveWorkload();
            }
            return ValueTask.CompletedTask;
        }
    }
}

/// <summary>
/// Adapter that routes ILlmProvider calls (e.g. ChapterMemoryPipeline) through IInferenceCoordinator
/// so extraction and contradiction checks respect the same single-GPU gate.
/// </summary>
public sealed class CoordinatedLlmProvider : ILlmProvider
{
    private readonly IInferenceCoordinator _coordinator;
    private readonly InferencePriority _priority;

    public CoordinatedLlmProvider(
        IInferenceCoordinator coordinator,
        InferencePriority priority = InferencePriority.Foreground)
    {
        _coordinator = coordinator;
        _priority = priority;
    }

    public string Name => "coordinated";

    public Task<bool> IsHealthyAsync(CancellationToken ct = default)
        => _coordinator.IsTextHealthyAsync(ct);

    public Task<LlmChatResponse> CompleteAsync(LlmChatRequest request, CancellationToken ct = default)
        => _coordinator.CompleteTextAsync(request, _priority, ct);

    public IAsyncEnumerable<LlmStreamChunk> StreamAsync(LlmChatRequest request, CancellationToken ct = default)
        => _coordinator.StreamTextAsync(request, _priority, ct);

    public Task UnloadAsync(string? model = null, CancellationToken ct = default)
        => Task.CompletedTask;
}
