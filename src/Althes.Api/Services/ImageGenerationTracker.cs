using System.Collections.Concurrent;

namespace Althes.Api.Services;

/// <summary>
/// Tracks active per-turn scene image generation tasks so a separate HTTP cancel request
/// can abort an in-flight generation cleanly without relying solely on SSE disconnect.
/// </summary>
public sealed class ImageGenerationTracker
{
    private readonly ConcurrentDictionary<string, CancellationTokenSource> _active = new(StringComparer.Ordinal);

    public bool TryBegin(string turnId, CancellationToken requestAborted, out CancellationTokenSource? linkedCts)
    {
        var cts = CancellationTokenSource.CreateLinkedTokenSource(requestAborted);
        if (_active.TryAdd(turnId, cts))
        {
            linkedCts = cts;
            return true;
        }

        cts.Dispose();
        linkedCts = null;
        return false;
    }

    public bool TryCancel(string turnId)
    {
        if (!_active.TryGetValue(turnId, out var cts))
            return false;

        try
        {
            cts.Cancel();
            return true;
        }
        catch (ObjectDisposedException)
        {
            return false;
        }
    }

    public void End(string turnId, CancellationTokenSource cts)
    {
        if (_active.TryGetValue(turnId, out var current) && ReferenceEquals(current, cts))
        {
            _active.TryRemove(turnId, out _);
        }

        cts.Dispose();
    }
}
