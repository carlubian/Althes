using System.Runtime.CompilerServices;
using Microsoft.Extensions.Logging;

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

public enum ImageSwapPhase
{
    SavingKvCache,
    BuildingVisualPrompt,
    UnloadingTextModel,
    GeneratingImage,
    RestoringTextModel,
    Completed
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

    /// <summary>
    /// Orchestrates the full M2 R4 single-GPU swap atomically under the exclusive GPU gate:
    /// save KV cache -> build visual prompt while LLM is loaded -> unload LLM -> generate image ->
    /// notify caller immediately when image is ready -> reload LLM &amp; restore KV cache.
    /// Guarantees the GPU gate is always released and attempts safe recovery on error or cancellation.
    /// </summary>
    Task<TImageResult> ExecuteImageWorkflowAsync<TPrompt, TImageResult>(
        string textModel,
        string? kvCacheFilename,
        Func<ILlmProvider, CancellationToken, Task<TPrompt>> prepareWhileTextLoaded,
        Func<TPrompt, CancellationToken, Task<TImageResult>> runImageGeneration,
        Func<TImageResult, Task>? onImageReadyBeforeRestore = null,
        Func<ImageSwapPhase, Task>? onPhaseChanged = null,
        CancellationToken ct = default);
}

public sealed class LocalInferenceCoordinator : IInferenceCoordinator
{
    private readonly ILlmProvider _textProvider;
    private readonly ILogger<LocalInferenceCoordinator>? _logger;
    private readonly TimeSpan _restoreTimeout;
    private readonly SemaphoreSlim _gpuGate = new(1, 1);
    private readonly object _bgLock = new();
    private CancellationTokenSource _backgroundCts = new();
    private volatile InferenceWorkloadKind _currentWorkload = InferenceWorkloadKind.Idle;
    private string? _activeTextModel;

    public LocalInferenceCoordinator(
        ILlmProvider textProvider,
        ILogger<LocalInferenceCoordinator>? logger = null,
        TimeSpan? restoreTimeout = null)
    {
        _textProvider = textProvider ?? throw new ArgumentNullException(nameof(textProvider));
        _logger = logger;
        _restoreTimeout = restoreTimeout ?? TimeSpan.FromMinutes(4);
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

    public async Task<TImageResult> ExecuteImageWorkflowAsync<TPrompt, TImageResult>(
        string textModel,
        string? kvCacheFilename,
        Func<ILlmProvider, CancellationToken, Task<TPrompt>> prepareWhileTextLoaded,
        Func<TPrompt, CancellationToken, Task<TImageResult>> runImageGeneration,
        Func<TImageResult, Task>? onImageReadyBeforeRestore = null,
        Func<ImageSwapPhase, Task>? onPhaseChanged = null,
        CancellationToken ct = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(textModel);
        ArgumentNullException.ThrowIfNull(prepareWhileTextLoaded);
        ArgumentNullException.ThrowIfNull(runImageGeneration);

        CancelBackgroundWork();
        await _gpuGate.WaitAsync(ct);

        bool kvSaved = false;
        bool textUnloaded = false;
        bool completedNormally = false;

        try
        {
            _currentWorkload = InferenceWorkloadKind.Image;

            // 1. Save active chapter KV cache BEFORE auxiliary visual-prompt call (Phase 0 takeaway #1)
            if (!string.IsNullOrWhiteSpace(kvCacheFilename))
            {
                await NotifyPhaseAsync(onPhaseChanged, ImageSwapPhase.SavingKvCache);
                var saveRes = await _textProvider.SaveSlotCacheAsync(textModel, kvCacheFilename, ct: ct);
                kvSaved = saveRes.Success;
                if (!kvSaved)
                {
                    _logger?.LogDebug(
                        "KV cache save skipped or failed for {Model} ({Filename}): {Error}",
                        textModel, kvCacheFilename, saveRes.Error);
                }
            }

            // 2. Build visual prompt using the still-loaded text LLM
            await NotifyPhaseAsync(onPhaseChanged, ImageSwapPhase.BuildingVisualPrompt);
            Volatile.Write(ref _activeTextModel, textModel);
            var promptData = await prepareWhileTextLoaded(_textProvider, ct);

            // 3. Unload text model and wait for router-mode confirmation before queueing ComfyUI
            await NotifyPhaseAsync(onPhaseChanged, ImageSwapPhase.UnloadingTextModel);
            await _textProvider.UnloadAsync(textModel, ct);
            Volatile.Write(ref _activeTextModel, null);
            textUnloaded = true;

            // 4. Run image generation (ComfyUiClient frees its own VRAM in its finally block)
            await NotifyPhaseAsync(onPhaseChanged, ImageSwapPhase.GeneratingImage);
            var imageResult = await runImageGeneration(promptData, ct);

            // 5. Deliver the generated image immediately while we restore the narrator model
            if (onImageReadyBeforeRestore is not null)
                await onImageReadyBeforeRestore(imageResult);

            completedNormally = true;
            return imageResult;
        }
        finally
        {
            try
            {
                if (textUnloaded)
                {
                    await SafeNotifyPhaseAsync(onPhaseChanged, ImageSwapPhase.RestoringTextModel);
                    using var restoreCts = new CancellationTokenSource(_restoreTimeout);
                    try
                    {
                        await _textProvider.LoadAsync(textModel, restoreCts.Token);
                        Volatile.Write(ref _activeTextModel, textModel);

                        if (kvSaved && !string.IsNullOrWhiteSpace(kvCacheFilename))
                        {
                            var restoreRes = await _textProvider.RestoreSlotCacheAsync(
                                textModel, kvCacheFilename, ct: restoreCts.Token);
                            if (!restoreRes.Success)
                            {
                                _logger?.LogWarning(
                                    "KV cache restore failed for {Model} ({Filename}): {Error}",
                                    textModel, kvCacheFilename, restoreRes.Error);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger?.LogError(
                            ex,
                            "Failed to restore text model {Model} after image workload.",
                            textModel);
                    }
                }
                else if (kvSaved && !string.IsNullOrWhiteSpace(kvCacheFilename))
                {
                    // Prompt builder failed/cancelled before unload; restore chapter KV prefix best-effort
                    using var restoreCts = new CancellationTokenSource(TimeSpan.FromSeconds(30));
                    try
                    {
                        await _textProvider.RestoreSlotCacheAsync(textModel, kvCacheFilename, ct: restoreCts.Token);
                    }
                    catch (Exception ex)
                    {
                        _logger?.LogWarning(ex, "Best-effort KV cache restore failed after pre-unload abort.");
                    }
                }

                if (completedNormally)
                    await SafeNotifyPhaseAsync(onPhaseChanged, ImageSwapPhase.Completed);
            }
            finally
            {
                _currentWorkload = InferenceWorkloadKind.Idle;
                _gpuGate.Release();
            }
        }
    }

    private static async Task NotifyPhaseAsync(Func<ImageSwapPhase, Task>? callback, ImageSwapPhase phase)
    {
        if (callback is not null)
            await callback(phase);
    }

    private async Task SafeNotifyPhaseAsync(Func<ImageSwapPhase, Task>? callback, ImageSwapPhase phase)
    {
        if (callback is null)
            return;
        try
        {
            await callback(phase);
        }
        catch (Exception ex)
        {
            _logger?.LogDebug(ex, "Ignoring error in ImageSwapPhase callback for {Phase}.", phase);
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
