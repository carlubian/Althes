using Althes.Domain;

namespace Althes.Api.Contracts;

// ==========================================
// System
// ==========================================

public sealed record SystemHealthDto
{
    public required string Status { get; init; }
    public required string DatabaseStatus { get; init; }
    public required bool LlmReachable { get; init; }
    public required string LlmProvider { get; init; }
    public required string LlmBaseUrl { get; init; }
    public required string DefaultModel { get; init; }
    public bool ComfyUiReachable { get; init; }
    public string ComfyUiBaseUrl { get; init; } = string.Empty;
    public required string CurrentWorkload { get; init; }
    public required int CharacterCount { get; init; }
    public required int ProtagonistCount { get; init; }
    public required int LocationCount { get; init; }
    public required int StoryCount { get; init; }
}

// ==========================================
// Library: Characters, Portraits (M2), Locations
// ==========================================

public sealed record CharacterUpsertRequest
{
    public required string Name { get; init; }
    public bool IsProtagonist { get; init; }
    public string ShortDescription { get; init; } = string.Empty;
    public string Personality { get; init; } = string.Empty;
    public string Preferences { get; init; } = string.Empty;
    public string WayOfSpeaking { get; init; } = string.Empty;
    public string PhysicalAppearance { get; init; } = string.Empty;
    public IReadOnlyList<string> Tags { get; init; } = [];
}

public sealed record CharacterDto
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public bool IsProtagonist { get; init; }
    public string ShortDescription { get; init; } = string.Empty;
    public string Personality { get; init; } = string.Empty;
    public string Preferences { get; init; } = string.Empty;
    public string WayOfSpeaking { get; init; } = string.Empty;
    public string PhysicalAppearance { get; init; } = string.Empty;
    public IReadOnlyList<string> Tags { get; init; } = [];
    public IReadOnlyList<Portrait> Portraits { get; init; } = [];
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset UpdatedAt { get; init; }
}

public sealed record PortraitCreateRequest
{
    public required string VisualStyle { get; init; }
    public string? FilePath { get; init; }
    public bool IsPrimary { get; init; }
}

public sealed record LocationUpsertRequest
{
    public required string Name { get; init; }
    public string Description { get; init; } = string.Empty;
    public string Atmosphere { get; init; } = string.Empty;
    public string NotableElements { get; init; } = string.Empty;
    public IReadOnlyList<string> Tags { get; init; } = [];
}

// ==========================================
// Stories (Player-safe — strictly NO secrets, goals, or hidden conflicts)
// ==========================================

public sealed record StorySummaryDto
{
    public required string Id { get; init; }
    public required string Title { get; init; }
    public string Premise { get; init; } = string.Empty;
    public string Tone { get; init; } = string.Empty;
    public string Language { get; init; } = "es";
    public string VisualStyle { get; init; } = string.Empty;
    public string? ProtagonistName { get; init; }
    public int CastCount { get; init; }
    public int LocationCount { get; init; }
    public int ChapterCount { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset UpdatedAt { get; init; }
}

public sealed record SafeChapterSummaryDto
{
    public required string Id { get; init; }
    public int Number { get; init; }
    public string Title { get; init; } = string.Empty;
    public ChapterStatus Status { get; init; }
    public string OpeningSituation { get; init; } = string.Empty;
    public string Summary { get; init; } = string.Empty;
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset? ClosedAt { get; init; }
}

/// <summary>
/// Player-safe story overview. Deliberately omits narrator goals, secret facts/events, and hidden conflicts.
/// </summary>
public sealed record StoryOverviewDto
{
    public required Story Story { get; init; }
    public CastMember? Protagonist { get; init; }
    public IReadOnlyList<CastMember> KnownCast { get; init; } = [];
    public IReadOnlyList<StoryLocation> DiscoveredLocations { get; init; } = [];
    public IReadOnlyList<SafeChapterSummaryDto> Chapters { get; init; } = [];
    public int PublicFactCount { get; init; }
    public int PublicEventCount { get; init; }
}

public sealed record InitialGoalInput
{
    public required string Text { get; init; }
    public GoalStatus Status { get; init; } = GoalStatus.Active;
}

public sealed record StoryCreateRequest
{
    public required string Title { get; init; }
    public string Premise { get; init; } = string.Empty;
    public string Tone { get; init; } = string.Empty;
    public string Language { get; init; } = "es";
    public string VisualStyle { get; init; } = string.Empty;
    public string NarratorRules { get; init; } = string.Empty;
    public string ContentLimits { get; init; } = string.Empty;
    public string ModelConfigJson { get; init; } = "{}";
    /// <summary>Library character ID marked IsProtagonist = true. Copied into cast_members with CastRole.Protagonist.</summary>
    public required string ProtagonistCharacterId { get; init; }
    /// <summary>Optional library NPC IDs (IsProtagonist must be false). Copied into cast_members with CastRole.Npc.</summary>
    public IReadOnlyList<string> NpcCharacterIds { get; init; } = [];
    /// <summary>Optional library location IDs copied into story_locations.</summary>
    public IReadOnlyList<string> LocationIds { get; init; } = [];
    /// <summary>Subset of LocationIds that start already known/discovered by the protagonist in Chapter 1.</summary>
    public IReadOnlyList<string> DiscoveredLocationIds { get; init; } = [];
    /// <summary>Optional initial story-level goals (AI-generated or user-authored).</summary>
    public IReadOnlyList<InitialGoalInput> InitialGoals { get; init; } = [];
}

public sealed record StoryDuplicateRequest
{
    public string? Title { get; init; }
    public string? Premise { get; init; }
    public string? Tone { get; init; }
    public string? Language { get; init; }
    public string? VisualStyle { get; init; }
    public string? NarratorRules { get; init; }
    public string? ContentLimits { get; init; }
    public string? ModelConfigJson { get; init; }
    public IReadOnlyList<string>? DiscoveredStoryLocationIds { get; init; }
    public bool CopyGoals { get; init; } = true;
}

public sealed record StoryUpdateRequest
{
    public required string Title { get; init; }
    public string Premise { get; init; } = string.Empty;
    public string Tone { get; init; } = string.Empty;
    public string Language { get; init; } = "es";
    public string VisualStyle { get; init; } = string.Empty;
    public string NarratorRules { get; init; } = string.Empty;
    public string ContentLimits { get; init; } = string.Empty;
    public string ModelConfigJson { get; init; } = "{}";
}

public sealed record GenerateStoryGoalsRequest
{
    public required string Title { get; init; }
    public required string Premise { get; init; }
    public string Tone { get; init; } = string.Empty;
    public string Language { get; init; } = "es";
    public string NarratorRules { get; init; } = string.Empty;
    public string? ProtagonistCharacterId { get; init; }
    public IReadOnlyList<string> NpcCharacterIds { get; init; } = [];
    public IReadOnlyList<string> LocationIds { get; init; } = [];
    public int Count { get; init; } = 4;
}

public sealed record GeneratedGoalDto(string Text, string Rationale);

public sealed record GenerateStoryGoalsResponse
{
    public IReadOnlyList<GeneratedGoalDto> Goals { get; init; } = [];
    public string Model { get; init; } = string.Empty;
}

// ==========================================
// Manage Story (Full author/inspector view — includes goals, secrets, hidden conflicts)
// ==========================================

public sealed record ConflictDetailDto
{
    public required StoryConflict Conflict { get; init; }
    public string ExistingFactText { get; init; } = string.Empty;
    public bool ExistingFactIsSecret { get; init; }
}

public sealed record StoryManageDto
{
    public required Story Story { get; init; }
    public IReadOnlyList<CastMember> Cast { get; init; } = [];
    public IReadOnlyList<StoryLocation> Locations { get; init; } = [];
    public IReadOnlyList<Goal> Goals { get; init; } = [];
    public IReadOnlyList<Fact> Facts { get; init; } = [];
    public IReadOnlyList<StoryEvent> Events { get; init; } = [];
    public IReadOnlyList<ConflictDetailDto> Conflicts { get; init; } = [];
    public IReadOnlyList<SafeChapterSummaryDto> Chapters { get; init; } = [];
}

public sealed record CastMemberCreateRequest
{
    /// <summary>When set, copies the character definition from the library (must match role rules).</summary>
    public string? SourceCharacterId { get; init; }
    public string? Name { get; init; }
    public CastRole Role { get; init; } = CastRole.Npc;
    public CastStatus Status { get; init; } = CastStatus.NotIntroduced;
    public string? CurrentLocationId { get; init; }
    public string ShortDescription { get; init; } = string.Empty;
    public string Personality { get; init; } = string.Empty;
    public string Preferences { get; init; } = string.Empty;
    public string WayOfSpeaking { get; init; } = string.Empty;
    public string PhysicalAppearance { get; init; } = string.Empty;
}

public sealed record CastMemberUpdateRequest
{
    public required string Name { get; init; }
    public CastStatus Status { get; init; } = CastStatus.NotIntroduced;
    public string? CurrentLocationId { get; init; }
    public string ShortDescription { get; init; } = string.Empty;
    public string Personality { get; init; } = string.Empty;
    public string Preferences { get; init; } = string.Empty;
    public string WayOfSpeaking { get; init; } = string.Empty;
    public string PhysicalAppearance { get; init; } = string.Empty;
}

public sealed record StoryLocationCreateRequest
{
    public string? SourceLocationId { get; init; }
    public string? Name { get; init; }
    public string Description { get; init; } = string.Empty;
    public string Atmosphere { get; init; } = string.Empty;
    public string NotableElements { get; init; } = string.Empty;
    public bool Discovered { get; init; }
}

public sealed record StoryLocationUpdateRequest
{
    public required string Name { get; init; }
    public string Description { get; init; } = string.Empty;
    public string Atmosphere { get; init; } = string.Empty;
    public string NotableElements { get; init; } = string.Empty;
    public bool Discovered { get; init; }
}

public sealed record GoalCreateRequest
{
    public GoalLevel Level { get; init; } = GoalLevel.Story;
    public string? ParentGoalId { get; init; }
    public required string Text { get; init; }
    public GoalStatus Status { get; init; } = GoalStatus.Pending;
}

public sealed record GoalUpdateRequest
{
    public required string Text { get; init; }
    public GoalLevel Level { get; init; } = GoalLevel.Story;
    public string? ParentGoalId { get; init; }
    public GoalStatus Status { get; init; } = GoalStatus.Pending;
    public string? PostponeReason { get; init; }
    public string? ResumeHint { get; init; }
    public string? CloseReason { get; init; }
}

public sealed record FactCreateRequest
{
    public required string Text { get; init; }
    public FactCategory Category { get; init; } = FactCategory.State;
    public Importance Importance { get; init; } = Importance.Medium;
    public bool IsPinned { get; init; }
    public bool IsSecret { get; init; }
    public IReadOnlyList<FactSubject> Subjects { get; init; } = [];
}

public sealed record FactUpdateRequest
{
    public required string Text { get; init; }
    public FactCategory Category { get; init; } = FactCategory.State;
    public Importance Importance { get; init; } = Importance.Medium;
    public bool IsPinned { get; init; }
    public bool IsSecret { get; init; }
    public FactStatus Status { get; init; } = FactStatus.Active;
    public IReadOnlyList<FactSubject> Subjects { get; init; } = [];
}

public sealed record ResolveConflictRequest
{
    public required ConflictResolutionStatus Resolution { get; init; }
    /// <summary>Optional edited text when accepting the proposed fact.</summary>
    public string? ReplacementText { get; init; }
    /// <summary>Optional secret flag override when accepting the proposed fact.</summary>
    public bool? IsSecret { get; init; }
}
