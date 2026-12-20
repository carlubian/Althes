using Althes.Domain;
using Althes.Inference;
using Althes.Memory;

namespace Althes.Session;

public sealed record SessionOptions
{
    public required string Model { get; init; }
    public int ChapterTokenBudget { get; init; } = 64_000;
    public double ContextWarningThresholdRatio { get; init; } = 0.80;
    public double NarrationTemperature { get; init; } = 0.75;
    public double? NarrationRepeatPenalty { get; init; } = 1.05;
    public int NarrationMaxTokens { get; init; } = 1200;
    public double SuggestionTemperature { get; init; } = 0.70;
    public int SuggestionMaxTokens { get; init; } = 256;
    public int GoalCheckCadenceTurns { get; init; } = 10;
    public bool EnableSuggestions { get; init; } = true;
    public bool EnableGoalChecks { get; init; } = true;
    /// <summary>When false, omits Part 3 private note (used for R1 baseline A/B testing).</summary>
    public bool EnablePrivateNote { get; init; } = true;
    public bool? EnableThinkingForNarration { get; init; } = false;
    public bool? EnableThinkingForStructured { get; init; } = false;
}

public sealed record ContextBudgetStatus
{
    public int EstimatedUsedTokens { get; init; }
    public int ChapterTokenBudget { get; init; }
    public double UsageRatio => ChapterTokenBudget > 0 ? (double)EstimatedUsedTokens / ChapterTokenBudget : 0;
    public bool IsWarning { get; init; }
    public bool IsNearLimit => UsageRatio >= 0.92;
}

public sealed record GoalCheckUpdate
{
    public required string GoalId { get; init; }
    public required string Action { get; init; }
    public string Reason { get; init; } = string.Empty;
    public string? ResumeHint { get; init; }
    public string? ReplacementGoalText { get; init; }
    public string? CreatedReplacementGoalId { get; init; }
}

public sealed record GoalCheckResult
{
    public int AtTurnNumber { get; init; }
    public IReadOnlyList<GoalCheckUpdate> Updates { get; init; } = [];
    public required LlmMetrics Metrics { get; init; }
}

public sealed record TurnExecutionResult
{
    public required Turn Turn { get; init; }
    public required LlmMetrics NarrationMetrics { get; init; }
    public required ContextBudgetStatus BudgetStatus { get; init; }
    public int DynamicFactsInjectedCount { get; init; }
    public required Task<IReadOnlyList<string>> SuggestionsTask { get; init; }
    public required Task<GoalCheckResult?> GoalCheckTask { get; init; }
}

public sealed class ChapterSessionState
{
    public required Story Story { get; init; }
    public required Chapter Chapter { get; set; }
    public required MemorySelection MemorySelection { get; init; }
    public required string FixedSystemPrefix { get; init; }
    public required SessionOptions Options { get; init; }
    public required List<Turn> ActiveTurns { get; init; }
    public required List<CastMember> Cast { get; init; }
    public required List<StoryLocation> Locations { get; init; }
    public required List<Goal> Goals { get; set; }
}

public sealed record ChapterCloseResult
{
    public required Chapter Chapter { get; init; }
    public string? ClosingNarrationText { get; init; }
    public required ChapterProcessingReport ProcessingReport { get; init; }
    public IReadOnlyList<ProposedChange> PendingVisibleChanges { get; init; } = [];
    public IReadOnlyList<StoryConflict> VisibleConflicts { get; init; } = [];
    public int HiddenChangeCount { get; init; }
    public int HiddenConflictCount { get; init; }
}

public sealed record ChapterReviewDraft
{
    public required Chapter Chapter { get; init; }
    public string? ClosingNarrationText { get; init; }
    public required string ChapterSummary { get; init; }
    public required ChapterExtractionDraft ExtractionDraft { get; init; }
    public IReadOnlyList<ProposedChange> VisiblePendingChanges { get; init; } = [];
    public IReadOnlyList<StoryConflict> VisibleConflicts { get; init; } = [];
    public int HiddenChangeCount { get; init; }
    public int HiddenConflictCount { get; init; }
}

public sealed record VisibleChangeDecision
{
    public required string ChangeId { get; init; }
    public ReviewStatus Decision { get; init; } = ReviewStatus.Accepted;
    public string? EditedText { get; init; }
    public bool? IsSecret { get; init; }
}

public sealed record VisibleConflictDecision
{
    public required string ConflictId { get; init; }
    public ConflictResolutionStatus Resolution { get; init; }
    public string? ReplacementText { get; init; }
    public bool? IsSecret { get; init; }
}
