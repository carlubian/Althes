using System.Text;
using Althes.Domain;

namespace Althes.Memory;

public sealed class MemorySelector
{
    private readonly IStoryRepository _repo;
    private readonly ITokenEstimator _tokens;

    public MemorySelector(IStoryRepository repo, ITokenEstimator? tokens = null)
    {
        _repo = repo;
        _tokens = tokens ?? new HeuristicTokenEstimator();
    }

    public async Task<MemorySelection> SelectForChapterAsync(
        string storyId,
        int targetChapterNumber,
        MemoryBudget? budget = null,
        IReadOnlyCollection<string>? focusCastIds = null,
        IReadOnlyCollection<string>? focusLocationIds = null,
        CancellationToken ct = default)
    {
        budget ??= new MemoryBudget();

        var cast = await _repo.ListCastMembersAsync(storyId, includeMerged: false, ct);
        var locations = await _repo.ListStoryLocationsAsync(storyId, ct);
        var goals = await _repo.ListGoalsAsync(storyId, ct);
        var activeFacts = await _repo.ListFactsAsync(storyId, activeOnly: true, ct);
        var visibleEvents = await _repo.ListEventsAsync(storyId, includeSecrets: false, ct);
        var chapters = await _repo.ListChaptersAsync(storyId, ct);

        var prevChapter = chapters
            .Where(c => c.Number < targetChapterNumber && c.Status == ChapterStatus.Closed)
            .OrderByDescending(c => c.Number)
            .FirstOrDefault();

        // 1. Current Situation (1K budget)
        var situationText = BuildCurrentSituation(cast, locations, budget.CurrentSituationTokens);
        int situationTokens = _tokens.EstimateTokens(situationText);

        // 2. Goals (1K budget, private note only)
        var (selectedGoals, goalsTokens) = SelectGoals(goals, targetChapterNumber, budget.GoalsTokens);

        // 3. Previous chapter summary (1.5K budget)
        var prevSummary = TruncateToBudget(prevChapter?.Summary ?? string.Empty, budget.PreviousChapterTokens);
        int prevTokens = _tokens.EstimateTokens(prevSummary);

        // 4. Story so far (2.5K budget, strictly built from stored non-secret events)
        var (storySoFar, includedEvents, ssfTokens) = BuildStorySoFar(visibleEvents, budget.StorySoFarTokens);

        // 5. Facts (4K budget, prioritized: Pinned -> Active cast/loc/goal high -> Active cast/loc/goal med/low -> FTS5 -> remaining)
        var activeCastIds = new HashSet<string>(
            focusCastIds ?? cast.Where(c => c.Role == CastRole.Protagonist || c.Status == CastStatus.Present).Select(c => c.Id),
            StringComparer.OrdinalIgnoreCase);

        var activeLocIds = new HashSet<string>(
            focusLocationIds ?? locations.Where(l => l.Discovered).Select(l => l.Id),
            StringComparer.OrdinalIgnoreCase);

        var activeGoalIds = new HashSet<string>(
            selectedGoals.Select(g => g.Goal.Id),
            StringComparer.OrdinalIgnoreCase);

        var ftsHitIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        if (!string.IsNullOrWhiteSpace(prevSummary))
        {
            var ftsHits = await _repo.SearchFactsFtsAsync(storyId, prevSummary, limit: 25, ct);
            foreach (var hit in ftsHits) ftsHitIds.Add(hit.Id);
        }

        var (visibleFacts, secretFacts, factsTokens) = SelectFacts(
            activeFacts,
            activeCastIds,
            activeLocIds,
            activeGoalIds,
            ftsHitIds,
            budget.FactsTokens);

        return new MemorySelection
        {
            StoryId = storyId,
            TargetChapterNumber = targetChapterNumber,
            CurrentSituationText = situationText,
            VisibleFacts = visibleFacts,
            SecretFacts = secretFacts,
            PrivateGoals = selectedGoals,
            PreviousChapterSummary = prevSummary,
            StorySoFarText = storySoFar,
            IncludedEvents = includedEvents,
            TokenUsage = new TokenUsageBreakdown
            {
                CurrentSituationTokens = situationTokens,
                GoalsTokens = goalsTokens,
                FactsTokens = factsTokens,
                PreviousChapterTokens = prevTokens,
                StorySoFarTokens = ssfTokens
            }
        };
    }

    private string BuildCurrentSituation(IReadOnlyList<CastMember> cast, IReadOnlyList<StoryLocation> locations, int budgetTokens)
    {
        var sb = new StringBuilder();
        var protagonist = cast.FirstOrDefault(c => c.Role == CastRole.Protagonist);
        var locById = locations.ToDictionary(l => l.Id, StringComparer.OrdinalIgnoreCase);

        if (protagonist is not null)
        {
            var locName = protagonist.CurrentLocationId is not null && locById.TryGetValue(protagonist.CurrentLocationId, out var pl)
                ? pl.Name
                : "Sin especificar";
            sb.AppendLine($"Protagonista: {protagonist.Name} (Ubicación actual: {locName})");
        }

        var presentNpcs = cast.Where(c => c.Role == CastRole.Npc && c.Status == CastStatus.Present).ToList();
        if (presentNpcs.Count > 0)
        {
            sb.AppendLine("Personajes presentes: " + string.Join(", ", presentNpcs.Select(c => c.Name)));
        }

        var discoveredLocs = locations.Where(l => l.Discovered).Select(l => l.Name).ToList();
        if (discoveredLocs.Count > 0)
        {
            sb.AppendLine("Lugares conocidos: " + string.Join(", ", discoveredLocs));
        }

        return TruncateToBudget(sb.ToString().Trim(), budgetTokens);
    }

    private (IReadOnlyList<SelectedGoal> Goals, int UsedTokens) SelectGoals(
        IReadOnlyList<Goal> allGoals,
        int targetChapterNumber,
        int budgetTokens)
    {
        var relevant = allGoals
            .Where(g => g.Status is GoalStatus.Active or GoalStatus.Postponed
                        || (g.Level == GoalLevel.Story && g.Status == GoalStatus.Pending))
            .Select(g => new SelectedGoal
            {
                Goal = g,
                RequiresResurfacing = g.Status == GoalStatus.Postponed
                    && g.PostponedAtChapter.HasValue
                    && (targetChapterNumber - g.PostponedAtChapter.Value) >= 2
            })
            .OrderByDescending(sg => sg.RequiresResurfacing)
            .ThenBy(sg => sg.Goal.Status switch
            {
                GoalStatus.Active => 0,
                GoalStatus.Postponed => 1,
                _ => 2
            })
            .ThenBy(sg => sg.Goal.Level == GoalLevel.Chapter ? 0 : 1)
            .ToList();

        var selected = new List<SelectedGoal>();
        int used = 0;

        foreach (var sg in relevant)
        {
            var line = FormatGoalLine(sg);
            int cost = _tokens.EstimateTokens(line);
            if (used + cost > budgetTokens)
                break;
            selected.Add(sg);
            used += cost;
        }

        return (selected, used);
    }

    private (IReadOnlyList<Fact> Visible, IReadOnlyList<Fact> Secret, int UsedTokens) SelectFacts(
        IReadOnlyList<Fact> activeFacts,
        HashSet<string> activeCastIds,
        HashSet<string> activeLocIds,
        HashSet<string> activeGoalIds,
        HashSet<string> ftsHitIds,
        int budgetTokens)
    {
        int ScoreFact(Fact f)
        {
            int score = 0;
            if (f.IsPinned) score += 10_000;

            bool matchesSubject = f.Subjects.Any(s =>
                (s.Kind == SubjectKind.CastMember && activeCastIds.Contains(s.SubjectId)) ||
                (s.Kind == SubjectKind.StoryLocation && activeLocIds.Contains(s.SubjectId)) ||
                (s.Kind == SubjectKind.Goal && activeGoalIds.Contains(s.SubjectId)));

            if (matchesSubject) score += 1_000;
            if (ftsHitIds.Contains(f.Id)) score += 400;

            score += f.Importance switch
            {
                Importance.High => 300,
                Importance.Medium => 150,
                _ => 50
            };

            // Slight recency boost so newer state is favored in ties
            score += Math.Min(f.SourceChapterNumber, 200);
            return score;
        }

        var ordered = activeFacts
            .Where(f => f.Status == FactStatus.Active)
            .OrderByDescending(ScoreFact)
            .ThenByDescending(f => f.SourceChapterNumber)
            .ThenBy(f => f.Id, StringComparer.Ordinal)
            .ToList();

        var visible = new List<Fact>();
        var secret = new List<Fact>();
        int used = 0;

        foreach (var fact in ordered)
        {
            var line = $"[{fact.Id}] ({fact.Category}) {fact.Text}\n";
            int cost = _tokens.EstimateTokens(line);
            if (used + cost > budgetTokens)
                continue;

            used += cost;
            if (fact.IsSecret)
                secret.Add(fact);
            else
                visible.Add(fact);
        }

        return (visible, secret, used);
    }

    private (string Text, IReadOnlyList<StoryEvent> Included, int UsedTokens) BuildStorySoFar(
        IReadOnlyList<StoryEvent> visibleEvents,
        int budgetTokens)
    {
        if (visibleEvents.Count == 0)
            return (string.Empty, [], 0);

        // Prioritize High importance events first, then Medium, then Low; within budget, render chronologically.
        var prioritized = visibleEvents
            .OrderByDescending(e => e.Importance)
            .ThenByDescending(e => e.SourceChapterNumber)
            .ThenByDescending(e => e.SourceTurnNumber)
            .ToList();

        var chosen = new List<StoryEvent>();
        int used = 0;

        foreach (var ev in prioritized)
        {
            var line = $"- Cap. {ev.SourceChapterNumber}: {ev.Text}\n";
            int cost = _tokens.EstimateTokens(line);
            if (used + cost > budgetTokens)
                continue;

            chosen.Add(ev);
            used += cost;
        }

        chosen.Sort((a, b) =>
        {
            int c = a.SourceChapterNumber.CompareTo(b.SourceChapterNumber);
            return c != 0 ? c : a.SourceTurnNumber.CompareTo(b.SourceTurnNumber);
        });

        var sb = new StringBuilder();
        foreach (var ev in chosen)
            sb.Append($"- Cap. {ev.SourceChapterNumber}: {ev.Text}\n");

        var text = TruncateToBudget(sb.ToString().Trim(), budgetTokens);
        return (text, chosen, _tokens.EstimateTokens(text));
    }

    private static string FormatGoalLine(SelectedGoal sg)
    {
        var g = sg.Goal;
        var extra = sg.RequiresResurfacing
            ? $" [RETOMAR: pospuesto en cap. {g.PostponedAtChapter}; pista: {g.ResumeHint}]"
            : g.Status == GoalStatus.Postponed
                ? $" [Pospuesto en cap. {g.PostponedAtChapter}: {g.PostponeReason}]"
                : string.Empty;
        return $"- [{g.Id}] ({g.Level}/{g.Status}) {g.Text}{extra}\n";
    }

    private string TruncateToBudget(string text, int budgetTokens)
    {
        if (string.IsNullOrEmpty(text) || _tokens.EstimateTokens(text) <= budgetTokens)
            return text;

        int maxChars = Math.Max(0, (int)(budgetTokens * 3.5) - 3);
        if (maxChars <= 0) return string.Empty;
        return text.Length <= maxChars ? text : text[..maxChars].TrimEnd() + "...";
    }
}
