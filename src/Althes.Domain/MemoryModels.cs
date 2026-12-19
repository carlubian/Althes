namespace Althes.Domain;

public sealed record MemoryBudget
{
    public int CurrentSituationTokens { get; init; } = 1000;
    public int GoalsTokens { get; init; } = 1000;
    public int FactsTokens { get; init; } = 4000;
    public int PreviousChapterTokens { get; init; } = 1500;
    public int StorySoFarTokens { get; init; } = 2500;

    public int TotalTokens =>
        CurrentSituationTokens + GoalsTokens + FactsTokens + PreviousChapterTokens + StorySoFarTokens;
}

public sealed record SelectedGoal
{
    public required Goal Goal { get; init; }
    public bool RequiresResurfacing { get; init; }
}

public sealed record TokenUsageBreakdown
{
    public int CurrentSituationTokens { get; init; }
    public int GoalsTokens { get; init; }
    public int FactsTokens { get; init; }
    public int PreviousChapterTokens { get; init; }
    public int StorySoFarTokens { get; init; }
    public int TotalTokens =>
        CurrentSituationTokens + GoalsTokens + FactsTokens + PreviousChapterTokens + StorySoFarTokens;
}

public sealed record MemorySelection
{
    public required string StoryId { get; init; }
    public int TargetChapterNumber { get; init; }
    public required string CurrentSituationText { get; init; }
    public IReadOnlyList<Fact> VisibleFacts { get; init; } = [];
    public IReadOnlyList<Fact> SecretFacts { get; init; } = [];
    public IReadOnlyList<SelectedGoal> PrivateGoals { get; init; } = [];
    public string PreviousChapterSummary { get; init; } = string.Empty;
    public string StorySoFarText { get; init; } = string.Empty;
    public IReadOnlyList<StoryEvent> IncludedEvents { get; init; } = [];
    public required TokenUsageBreakdown TokenUsage { get; init; }
}
