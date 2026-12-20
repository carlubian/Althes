namespace Althes.Domain;

public sealed record AddFactPayload
{
    public required string Text { get; init; }
    public FactCategory Category { get; init; } = FactCategory.State;
    public Importance Importance { get; init; } = Importance.Medium;
    public bool IsSecret { get; init; }
    public IReadOnlyList<FactSubject> Subjects { get; init; } = [];
    public string? ExplicitId { get; init; }
}

public sealed record ReplaceFactPayload
{
    public required string TargetFactId { get; init; }
    public required string NewText { get; init; }
    public FactCategory Category { get; init; } = FactCategory.State;
    public Importance Importance { get; init; } = Importance.Medium;
    public bool IsSecret { get; init; }
    public IReadOnlyList<FactSubject> Subjects { get; init; } = [];
    public string? ExplicitId { get; init; }
}

public sealed record AddEventPayload
{
    public required string Text { get; init; }
    public Importance Importance { get; init; } = Importance.Medium;
    public bool IsSecret { get; init; }
    public IReadOnlyList<FactSubject> Subjects { get; init; } = [];
    public string? ExplicitId { get; init; }
}

public sealed record IntroduceCharacterPayload
{
    public required string Name { get; init; }
    public string ShortDescription { get; init; } = string.Empty;
    public string Personality { get; init; } = string.Empty;
    public string WayOfSpeaking { get; init; } = string.Empty;
    public string PhysicalAppearance { get; init; } = string.Empty;
    public CastStatus Status { get; init; } = CastStatus.Present;
    public string? CurrentLocationId { get; init; }
    public string? ExplicitId { get; init; }
}

public sealed record UpdateCastStatusPayload
{
    public required string CastMemberId { get; init; }
    public CastStatus Status { get; init; }
    public string? CurrentLocationId { get; init; }
}

public sealed record MergeCharactersPayload
{
    public required string SourceCastMemberId { get; init; }
    public required string TargetCastMemberId { get; init; }
    public string? Reason { get; init; }
}

public sealed record DiscoverLocationPayload
{
    public required string StoryLocationId { get; init; }
}

public sealed record IntroduceLocationPayload
{
    public required string Name { get; init; }
    public string Description { get; init; } = string.Empty;
    public string Atmosphere { get; init; } = string.Empty;
    public string NotableElements { get; init; } = string.Empty;
    public bool Discovered { get; init; } = true;
    public string? ExplicitId { get; init; }
}

public sealed record AddGoalPayload
{
    public GoalLevel Level { get; init; } = GoalLevel.Chapter;
    public string? ParentGoalId { get; init; }
    public required string Text { get; init; }
    public GoalStatus Status { get; init; } = GoalStatus.Active;
    public string? ExplicitId { get; init; }
}

public sealed record UpdateGoalPayload
{
    public required string GoalId { get; init; }
    public GoalStatus NewStatus { get; init; }
    public string? PostponeReason { get; init; }
    public string? ResumeHint { get; init; }
    public string? AchievedEventId { get; init; }
    public string? ReplacedByGoalId { get; init; }
    public string? CloseReason { get; init; }
}
