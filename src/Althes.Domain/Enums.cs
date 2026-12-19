namespace Althes.Domain;

public enum CastRole
{
    Protagonist,
    Npc
}

public enum CastStatus
{
    NotIntroduced,
    Present,
    Absent,
    Gone
}

public enum GoalLevel
{
    Story,
    Chapter
}

public enum GoalStatus
{
    Pending,
    Active,
    Postponed,
    Achieved,
    Replaced
}

public enum FactCategory
{
    Trait,
    Relationship,
    Possession,
    Secret,
    WorldRule,
    Claim,
    State
}

public enum Importance
{
    Low,
    Medium,
    High
}

public enum FactStatus
{
    Active,
    Replaced,
    Retracted
}

public enum ChapterStatus
{
    Open,
    Closed
}

public enum ProposedChangeType
{
    AddFact,
    ReplaceFact,
    AddEvent,
    IntroduceCharacter,
    UpdateCastStatus,
    MergeCharacters,
    DiscoverLocation,
    IntroduceLocation,
    UpdateGoal,
    AddGoal
}

public enum ValidationStatus
{
    Valid,
    Rejected,
    Conflict
}

public enum ReviewStatus
{
    Pending,
    Accepted,
    Edited,
    Rejected
}

public enum ConflictResolutionStatus
{
    Open,
    KeepExisting,
    AcceptProposed,
    Dismissed
}

public enum ImageStatus
{
    Pending,
    Generating,
    Ready,
    Failed,
    Cancelled
}

public enum SubjectKind
{
    CastMember,
    StoryLocation,
    Goal,
    Keyword
}
