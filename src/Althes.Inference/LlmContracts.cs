using System.Text.Json;

namespace Althes.Inference;

public enum LlmRole
{
    System,
    User,
    Assistant
}

public sealed record LlmMessage(LlmRole Role, string Content)
{
    public string ToApiRole() => Role switch
    {
        LlmRole.System => "system",
        LlmRole.User => "user",
        LlmRole.Assistant => "assistant",
        _ => throw new ArgumentOutOfRangeException(nameof(Role), Role, null)
    };
}

public sealed record LlmChatRequest
{
    public required string Model { get; init; }
    public required IReadOnlyList<LlmMessage> Messages { get; init; }
    public double Temperature { get; init; } = 0.7;
    public double? RepeatPenalty { get; init; }
    public int MaxTokens { get; init; } = 1024;
    public int? NumCtx { get; init; }
    public string? JsonSchema { get; init; }
    public string JsonSchemaName { get; init; } = "response";
    public bool? EnableThinking { get; init; }
    public string? KeepAlive { get; init; }
    public int? Seed { get; init; }
}

public sealed record LlmMetrics
{
    public double TimeToFirstTokenMs { get; init; }
    public double TotalDurationMs { get; init; }
    public int PromptTokens { get; init; }
    public int CachedPromptTokens { get; init; }
    public int CompletionTokens { get; init; }
    public double PromptTokensPerSecond { get; init; }
    public double CompletionTokensPerSecond { get; init; }
}

public sealed record LlmChatResponse
{
    public required string Content { get; init; }
    public string? ReasoningContent { get; init; }
    public string? FinishReason { get; init; }
    public required LlmMetrics Metrics { get; init; }
}

public sealed record LlmStreamChunk
{
    public string? ContentDelta { get; init; }
    public string? ReasoningDelta { get; init; }
    public bool IsDone { get; init; }
    public string? FinishReason { get; init; }
    public LlmMetrics? Metrics { get; init; }
}

public enum LlmModelState
{
    Unknown,
    Unloaded,
    Loading,
    Loaded
}

public sealed record LlmSlotCacheResult
{
    public bool Success { get; init; }
    public int Tokens { get; init; }
    public double DurationMs { get; init; }
    public string? Error { get; init; }
}

public interface ILlmProvider
{
    string Name { get; }
    Task<bool> IsHealthyAsync(CancellationToken ct = default);
    Task<LlmChatResponse> CompleteAsync(LlmChatRequest request, CancellationToken ct = default);
    IAsyncEnumerable<LlmStreamChunk> StreamAsync(LlmChatRequest request, CancellationToken ct = default);
    Task UnloadAsync(string? model = null, CancellationToken ct = default);

    /// <summary>Loads a model in router mode and waits until it reports loaded.</summary>
    Task LoadAsync(string model, CancellationToken ct = default) => Task.CompletedTask;

    /// <summary>Queries the current router-mode load state of a model.</summary>
    Task<LlmModelState> GetModelStateAsync(string model, CancellationToken ct = default)
        => Task.FromResult(LlmModelState.Unknown);

    /// <summary>Saves the active KV cache slot to disk (e.g. before GPU swap or auxiliary prompts).</summary>
    Task<LlmSlotCacheResult> SaveSlotCacheAsync(
        string model,
        string filename,
        int slotId = 0,
        CancellationToken ct = default)
        => Task.FromResult(new LlmSlotCacheResult { Success = false, Error = "Slot cache not supported by provider." });

    /// <summary>Restores a previously saved KV cache slot from disk.</summary>
    Task<LlmSlotCacheResult> RestoreSlotCacheAsync(
        string model,
        string filename,
        int slotId = 0,
        CancellationToken ct = default)
        => Task.FromResult(new LlmSlotCacheResult { Success = false, Error = "Slot cache not supported by provider." });
}
