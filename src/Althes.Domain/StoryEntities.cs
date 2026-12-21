namespace Althes.Domain;

public sealed record Story
{
    public required string Id { get; init; }
    public required string Title { get; init; }
    public string Premise { get; init; } = string.Empty;
    public string Tone { get; init; } = string.Empty;
    public string Language { get; init; } = "es";
    /// <summary>M2 hook: visual style is defined per story.</summary>
    public string VisualStyle { get; init; } = string.Empty;
    public string NarratorRules { get; init; } = string.Empty;
    public string ContentLimits { get; init; } = string.Empty;
    public string ModelConfigJson { get; init; } = "{}";
    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; init; } = DateTimeOffset.UtcNow;
}

public sealed record CastMember
{
    public required string Id { get; init; }
    public required string StoryId { get; init; }
    public string? SourceCharacterId { get; init; }
    public required string Name { get; init; }
    public CastRole Role { get; init; } = CastRole.Npc;
    public CastStatus Status { get; init; } = CastStatus.NotIntroduced;
    public string? CurrentLocationId { get; init; }
    public string ShortDescription { get; init; } = string.Empty;
    public string Personality { get; init; } = string.Empty;
    public string Preferences { get; init; } = string.Empty;
    public string WayOfSpeaking { get; init; } = string.Empty;
    public string PhysicalAppearance { get; init; } = string.Empty;
    /// <summary>When two cast members are revealed to be the same person, the alias points to the canonical ID.</summary>
    public string? MergedIntoCastMemberId { get; init; }
    public bool EditedByUser { get; init; }
    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; init; } = DateTimeOffset.UtcNow;
}

public sealed record StoryLocation
{
    public required string Id { get; init; }
    public required string StoryId { get; init; }
    public string? SourceLocationId { get; init; }
    public required string Name { get; init; }
    public string Description { get; init; } = string.Empty;
    public string Atmosphere { get; init; } = string.Empty;
    public string NotableElements { get; init; } = string.Empty;
    /// <summary>Relative path under &lt;data-root&gt;/images/ for the story-isolated location reference photo.</summary>
    public string? ReferenceImagePath { get; init; }
    public bool Discovered { get; init; }
    public bool EditedByUser { get; init; }
    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; init; } = DateTimeOffset.UtcNow;
}

public sealed record Goal
{
    public required string Id { get; init; }
    public required string StoryId { get; init; }
    public GoalLevel Level { get; init; } = GoalLevel.Story;
    public string? ParentGoalId { get; init; }
    public required string Text { get; init; }
    public GoalStatus Status { get; init; } = GoalStatus.Pending;
    public string? PostponeReason { get; init; }
    public string? ResumeHint { get; init; }
    public int? PostponedAtChapter { get; init; }
    public string? AchievedEventId { get; init; }
    public string? ReplacedByGoalId { get; init; }
    public string? CloseReason { get; init; }
    public bool EditedByUser { get; init; }
    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAt { get; init; } = DateTimeOffset.UtcNow;
}

public sealed record FactSubject(SubjectKind Kind, string SubjectId);

public sealed record Fact
{
    public required string Id { get; init; }
    public required string StoryId { get; init; }
    public required string Text { get; init; }
    public FactCategory Category { get; init; } = FactCategory.State;
    public Importance Importance { get; init; } = Importance.Medium;
    public bool IsPinned { get; init; }
    public bool IsSecret { get; init; }
    public FactStatus Status { get; init; } = FactStatus.Active;
    public string? ReplacedByFactId { get; init; }
    public string? SourceChapterId { get; init; }
    public int SourceChapterNumber { get; init; }
    public int SourceTurnNumber { get; init; }
    public bool EditedByUser { get; init; }
    public IReadOnlyList<FactSubject> Subjects { get; init; } = [];
    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
}

public sealed record StoryEvent
{
    public required string Id { get; init; }
    public required string StoryId { get; init; }
    public required string Text { get; init; }
    public Importance Importance { get; init; } = Importance.Medium;
    public bool IsSecret { get; init; }
    public string? SourceChapterId { get; init; }
    public int SourceChapterNumber { get; init; }
    public int SourceTurnNumber { get; init; }
    public IReadOnlyList<FactSubject> Subjects { get; init; } = [];
    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
}

public sealed record StoryConflict
{
    public required string Id { get; init; }
    public required string StoryId { get; init; }
    public required string ChapterId { get; init; }
    public required string ProposedChangeId { get; init; }
    public required string ExistingFactId { get; init; }
    public required string ProposedText { get; init; }
    public string ConflictReason { get; init; } = string.Empty;
    /// <summary>When true, involves a secret fact and must be hidden from player review (shown only in Manage Story).</summary>
    public bool IsHidden { get; init; }
    public ConflictResolutionStatus ResolutionStatus { get; init; } = ConflictResolutionStatus.Open;
    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? ResolvedAt { get; init; }
}
