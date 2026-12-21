using Althes.Domain;

namespace Althes.Api.Contracts;

// ==========================================
// Phase 4: Interactive Play & Chapter Lifecycle (Player-safe — zero spoilers)
// ==========================================

public sealed record ContextBudgetDto
{
    public int EstimatedUsedTokens { get; init; }
    public int ChapterTokenBudget { get; init; }
    public double UsageRatio { get; init; }
    public bool IsWarning { get; init; }
    public bool IsNearLimit { get; init; }
}

public sealed record PlayTurnDto
{
    public required string Id { get; init; }
    public int TurnNumber { get; init; }
    public required string PlayerText { get; init; }
    public required string NarratorText { get; init; }
    public IReadOnlyList<string> Suggestions { get; init; } = [];
    public int DiscardedReplyCount { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
}

public sealed record PlayChapterDetailDto
{
    public required string Id { get; init; }
    public int Number { get; init; }
    public string Title { get; init; } = string.Empty;
    public ChapterStatus Status { get; init; }
    public string OpeningSituation { get; init; } = string.Empty;
    public string Summary { get; init; } = string.Empty;
    public IReadOnlyList<PlayTurnDto> Turns { get; init; } = [];
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset? ClosedAt { get; init; }
}

public sealed record PlayStateDto
{
    public required Story Story { get; init; }
    public CastMember? Protagonist { get; init; }
    public PlayChapterDetailDto? ActiveChapter { get; init; }
    public IReadOnlyList<SafeChapterSummaryDto> Chapters { get; init; } = [];
    public ContextBudgetDto? BudgetStatus { get; init; }
    public bool CanReopenLatest { get; init; }
    public int NextChapterNumber { get; init; }
    public bool LlmReachable { get; init; }
    public bool ComfyUiReachable { get; init; }
    public string CurrentWorkload { get; init; } = "Idle";
    public bool HasPendingReviewDraft { get; init; }
}

public sealed record OpenChapterRequest
{
    public string? Title { get; init; }
    public string? OpeningSituation { get; init; }
    public bool GenerateOpeningScene { get; init; } = true;
}

public sealed record SubmitTurnRequest
{
    public required string PlayerText { get; init; }
}

public sealed record EditLastTurnRequest
{
    public required string NarratorText { get; init; }
}

public sealed record RewindTurnsRequest
{
    public int TargetTurnNumber { get; init; }
}

public sealed record TurnActionResponse
{
    public required PlayTurnDto Turn { get; init; }
    public required ContextBudgetDto BudgetStatus { get; init; }
}

public sealed record RewindTurnsResponse
{
    public int DiscardedCount { get; init; }
    public IReadOnlyList<PlayTurnDto> Turns { get; init; } = [];
    public required ContextBudgetDto BudgetStatus { get; init; }
}

public sealed record PrepareCloseChapterRequest
{
    public bool GenerateClosingScene { get; init; } = false;
    public bool RunSemanticContradictionCheck { get; init; } = true;
}

public sealed record ReviewVisibleChangeDto
{
    public required string Id { get; init; }
    public int SourceTurnNumber { get; init; }
    public ProposedChangeType ChangeType { get; init; }
    public required string TypeLabel { get; init; }
    public required string DisplayText { get; init; }
    public string? SecondaryText { get; init; }
    public bool SupportsTextEdit { get; init; }
    public bool SupportsSecretToggle { get; init; }
    public bool IsSecret { get; init; }
    public string? Category { get; init; }
    public string? Importance { get; init; }
}

public sealed record ReviewVisibleConflictDto
{
    public required string Id { get; init; }
    public required string ExistingFactId { get; init; }
    public required string ExistingFactText { get; init; }
    public required string ProposedText { get; init; }
    public required string ConflictReason { get; init; }
}

public sealed record ChapterCloseReviewDto
{
    public required string ChapterId { get; init; }
    public int ChapterNumber { get; init; }
    public string ChapterTitle { get; init; } = string.Empty;
    public string? ClosingNarrationText { get; init; }
    public required string ChapterSummary { get; init; }
    public IReadOnlyList<ReviewVisibleChangeDto> VisibleChanges { get; init; } = [];
    public IReadOnlyList<ReviewVisibleConflictDto> VisibleConflicts { get; init; } = [];
    public int HiddenChangeCount { get; init; }
    public int HiddenConflictCount { get; init; }
}

public sealed record ReviewChangeDecisionRequest
{
    public required string ChangeId { get; init; }
    public ReviewStatus Decision { get; init; } = ReviewStatus.Accepted;
    public string? EditedText { get; init; }
    public bool? IsSecret { get; init; }
}

public sealed record ReviewConflictDecisionRequest
{
    public required string ConflictId { get; init; }
    public ConflictResolutionStatus Resolution { get; init; }
    public string? ReplacementText { get; init; }
    public bool? IsSecret { get; init; }
}

public sealed record CommitCloseChapterRequest
{
    public string? ChapterSummary { get; init; }
    public IReadOnlyList<ReviewChangeDecisionRequest> ChangeDecisions { get; init; } = [];
    public IReadOnlyList<ReviewConflictDecisionRequest> ConflictDecisions { get; init; } = [];
}

public sealed record CommitCloseChapterResponse
{
    public required SafeChapterSummaryDto ClosedChapter { get; init; }
    public int NextChapterNumber { get; init; }
    public string StorySoFarPreview { get; init; } = string.Empty;
    public int HiddenChangeCount { get; init; }
    public int HiddenConflictCount { get; init; }
}

public sealed record TurnMetricsDto
{
    public int PromptTokens { get; init; }
    public int CachedPromptTokens { get; init; }
    public int CompletionTokens { get; init; }
    public int CacheHitPercent { get; init; }
    public long TimeToFirstTokenMs { get; init; }
    public double CompletionTokensPerSecond { get; init; }
    public long DurationMs { get; init; }
}
