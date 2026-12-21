namespace Althes.Domain;

public sealed record Chapter
{
    public required string Id { get; init; }
    public required string StoryId { get; init; }
    public int Number { get; init; }
    public string Title { get; init; } = string.Empty;
    public ChapterStatus Status { get; init; } = ChapterStatus.Open;
    public string OpeningSituation { get; init; } = string.Empty;
    public string Summary { get; init; } = string.Empty;
    public string? MemorySelectionJson { get; init; }
    public string? StorySoFarText { get; init; }
    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? ClosedAt { get; init; }
}

public sealed record Turn
{
    public required string Id { get; init; }
    public required string ChapterId { get; init; }
    public int TurnNumber { get; init; }
    public required string PlayerText { get; init; }
    public required string NarratorText { get; init; }
    public IReadOnlyList<string> Suggestions { get; init; } = [];
    public IReadOnlyList<string> DiscardedReplies { get; init; } = [];
    public bool IsDiscarded { get; init; }
    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
}

public sealed record ProposedChange
{
    public required string Id { get; init; }
    public required string ChapterId { get; init; }
    public int SourceTurnNumber { get; init; }
    public ProposedChangeType ChangeType { get; init; }
    public required string PayloadJson { get; init; }
    public bool IsSecret { get; init; }
    public bool AffectsGoal { get; init; }
    public ValidationStatus ValidationStatus { get; init; } = ValidationStatus.Valid;
    public string? ValidationMessage { get; init; }
    public ReviewStatus ReviewStatus { get; init; } = ReviewStatus.Pending;
    public string? AppliedEntityId { get; init; }
    public string? PreviousStateJson { get; init; }
    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? AppliedAt { get; init; }
}

/// <summary>Per-turn generated scene image and generation metadata.</summary>
public sealed record StoryImage
{
    public required string Id { get; init; }
    public required string StoryId { get; init; }
    public required string TurnId { get; init; }
    public required string FilePath { get; init; }
    public string VisualStyle { get; init; } = string.Empty;
    public string Prompt { get; init; } = string.Empty;
    public string Model { get; init; } = string.Empty;
    public IReadOnlyList<string> CastMemberIds { get; init; } = [];
    public string? StoryLocationId { get; init; }
    public long? Seed { get; init; }
    public string WorkflowName { get; init; } = string.Empty;
    public IReadOnlyList<string> ReferenceImages { get; init; } = [];
    public int? Width { get; init; }
    public int? Height { get; init; }
    public bool UseNsfwLora { get; init; }
    public long? DurationMs { get; init; }
    public string? ErrorMessage { get; init; }
    public ImageStatus Status { get; init; } = ImageStatus.Pending;
    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
}
