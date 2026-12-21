using System.Text;
using System.Text.Json;
using Althes.Domain;
using Althes.Inference;
using Althes.Memory;
using Microsoft.Extensions.Logging;

namespace Althes.Session;

public sealed class ChapterSessionEngine
{
    private static readonly JsonSerializerOptions JsonOpts = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private readonly IStoryRepository _repo;
    private readonly IInferenceCoordinator _coordinator;
    private readonly MemorySelector _memorySelector;
    private readonly ChapterPromptBuilder _promptBuilder;
    private readonly SuggestionEngine _suggestionEngine;
    private readonly GoalCheckEngine _goalCheckEngine;
    private readonly ITokenEstimator _tokenEstimator;
    private readonly ILogger<ChapterExtractor>? _extractorLogger;

    public ChapterSessionEngine(
        IStoryRepository repo,
        IInferenceCoordinator coordinator,
        ITokenEstimator? tokenEstimator = null,
        ILogger<ChapterExtractor>? extractorLogger = null)
    {
        _repo = repo;
        _coordinator = coordinator;
        _tokenEstimator = tokenEstimator ?? new HeuristicTokenEstimator();
        _extractorLogger = extractorLogger;
        _memorySelector = new MemorySelector(repo, _tokenEstimator);
        _promptBuilder = new ChapterPromptBuilder();
        _suggestionEngine = new SuggestionEngine(coordinator, _promptBuilder);
        _goalCheckEngine = new GoalCheckEngine(coordinator, _promptBuilder, repo);
    }

    public async Task<ChapterSessionState> OpenOrResumeChapterAsync(
        string storyId,
        SessionOptions options,
        string? chapterTitle = null,
        string? openingSituation = null,
        bool generateOpeningScene = false,
        Func<LlmStreamChunk, Task>? onOpeningChunk = null,
        CancellationToken ct = default)
    {
        var story = await _repo.GetStoryAsync(storyId, ct)
            ?? throw new InvalidOperationException($"Story '{storyId}' not found.");

        var chapters = await _repo.ListChaptersAsync(storyId, ct);
        var openChapter = chapters
            .Where(c => c.Status == ChapterStatus.Open)
            .OrderByDescending(c => c.Number)
            .FirstOrDefault();

        int targetNumber = openChapter?.Number
            ?? (chapters.Count > 0 ? chapters.Max(c => c.Number) + 1 : 1);

        var memory = await _memorySelector.SelectForChapterAsync(storyId, targetNumber, ct: ct);
        var cast = (await _repo.ListCastMembersAsync(storyId, includeMerged: false, ct)).ToList();
        var locations = (await _repo.ListStoryLocationsAsync(storyId, ct)).ToList();
        var goals = (await _repo.ListGoalsAsync(storyId, ct)).ToList();

        Chapter chapter;
        List<Turn> activeTurns;
        if (openChapter is not null)
        {
            chapter = openChapter;
            activeTurns = (await _repo.ListTurnsAsync(chapter.Id, includeDiscarded: false, ct)).ToList();
        }
        else
        {
            chapter = new Chapter
            {
                Id = $"ch-{targetNumber:D3}-{Guid.NewGuid():N}"[..15],
                StoryId = storyId,
                Number = targetNumber,
                Title = chapterTitle ?? $"Capítulo {targetNumber}",
                Status = ChapterStatus.Open,
                OpeningSituation = openingSituation ?? memory.CurrentSituationText,
                MemorySelectionJson = JsonSerializer.Serialize(memory.TokenUsage, JsonOpts),
                StorySoFarText = memory.StorySoFarText,
                CreatedAt = DateTimeOffset.UtcNow
            };
            await _repo.SaveChapterAsync(chapter, ct);
            activeTurns = [];
        }

        var fixedPrefix = _promptBuilder.BuildFixedChapterPrefix(
            story,
            chapter.Number,
            chapter.Title,
            chapter.OpeningSituation,
            cast,
            locations,
            memory);

        var session = new ChapterSessionState
        {
            Story = story,
            Chapter = chapter,
            MemorySelection = memory,
            FixedSystemPrefix = fixedPrefix,
            Options = options,
            ActiveTurns = activeTurns,
            Cast = cast,
            Locations = locations,
            Goals = goals
        };

        if (generateOpeningScene && session.ActiveTurns.Count == 0)
        {
            bool isEs = ChapterPromptBuilder.IsSpanish(story.Language);
            var openingPrompt = isEs
                ? $"Abre el capítulo {chapter.Number} estableciendo la escena inicial a partir de la situación actual y la memoria del capítulo. No decidas acciones del protagonista; deja la escena abierta para su primera intervención."
                : $"Open chapter {chapter.Number} by establishing the initial scene from the current situation and chapter memory. Do not decide actions for the protagonist; leave the scene open for their first input.";

            var privateNote = options.EnablePrivateNote
                ? _promptBuilder.BuildPrivateNote(
                    story.Language,
                    chapter.Number,
                    session.Goals,
                    memory.SecretFacts,
                    [],
                    undiscoveredLocations: session.Locations.Where(l => !l.Discovered).ToList(),
                    notIntroducedCast: GetNotIntroducedCast(session))
                : null;

            var messages = _promptBuilder.BuildNarrationMessages(fixedPrefix, [], openingPrompt, story.Language, privateNote);
            var (text, _) = await StreamNarrationAsync(messages, options, onOpeningChunk, ct);

            var openingTurn = new Turn
            {
                Id = $"turn-{Guid.NewGuid():N}"[..15],
                ChapterId = chapter.Id,
                TurnNumber = 0,
                PlayerText = string.Empty,
                NarratorText = text.Trim(),
                CreatedAt = DateTimeOffset.UtcNow
            };
            await _repo.SaveTurnAsync(openingTurn, ct);
            session.ActiveTurns.Add(openingTurn);
        }

        return session;
    }

    public async Task<TurnExecutionResult> SubmitTurnAsync(
        ChapterSessionState session,
        string playerText,
        Func<LlmStreamChunk, Task>? onChunk = null,
        CancellationToken ct = default)
    {
        if (session.Chapter.Status != ChapterStatus.Open)
            throw new InvalidOperationException("Cannot submit a turn to a closed chapter.");

        if (string.IsNullOrWhiteSpace(playerText))
            throw new ArgumentException("Player text cannot be empty.", nameof(playerText));

        // Preempt any in-flight background suggestions or goal checks immediately
        _coordinator.CancelBackgroundWork();

        var midChapterFacts = await FindMidChapterFactsAsync(session, playerText, ct);
        var budget = EstimateBudgetStatus(session, playerText);

        var privateNote = session.Options.EnablePrivateNote
            ? _promptBuilder.BuildPrivateNote(
                session.Story.Language,
                session.Chapter.Number,
                session.Goals,
                session.MemorySelection.SecretFacts,
                midChapterFacts,
                budget,
                undiscoveredLocations: session.Locations.Where(l => !l.Discovered).ToList(),
                notIntroducedCast: GetNotIntroducedCast(session))
            : null;

        var messages = _promptBuilder.BuildNarrationMessages(
            session.FixedSystemPrefix,
            session.ActiveTurns,
            playerText,
            session.Story.Language,
            privateNote);

        var (narratorText, metrics) = await StreamNarrationAsync(messages, session.Options, onChunk, ct);

        int nextTurnNumber = session.ActiveTurns.Count == 0
            ? 1
            : Math.Max(1, session.ActiveTurns.Max(t => t.TurnNumber) + 1);

        var turn = new Turn
        {
            Id = $"turn-{Guid.NewGuid():N}"[..15],
            ChapterId = session.Chapter.Id,
            TurnNumber = nextTurnNumber,
            PlayerText = playerText.Trim(),
            NarratorText = narratorText.Trim(),
            CreatedAt = DateTimeOffset.UtcNow
        };

        await _repo.SaveTurnAsync(turn, ct);
        session.ActiveTurns.Add(turn);

        var postTurnBudget = EstimateBudgetStatus(session, string.Empty);

        // Snapshot turns for background tasks so future edits/rewinds don't mutate their view
        var turnsSnapshot = session.ActiveTurns.ToList();

        Task<IReadOnlyList<string>> suggestionsTask = session.Options.EnableSuggestions
            ? RunBackgroundSuggestionsAsync(session, turn, turnsSnapshot)
            : Task.FromResult<IReadOnlyList<string>>([]);

        bool shouldCheckGoals = session.Options.EnableGoalChecks
            && session.Options.GoalCheckCadenceTurns > 0
            && nextTurnNumber % session.Options.GoalCheckCadenceTurns == 0;

        Task<GoalCheckResult?> goalCheckTask = shouldCheckGoals
            ? RunBackgroundGoalCheckAsync(session, nextTurnNumber)
            : Task.FromResult<GoalCheckResult?>(null);

        return new TurnExecutionResult
        {
            Turn = turn,
            NarrationMetrics = metrics,
            BudgetStatus = postTurnBudget,
            DynamicFactsInjectedCount = midChapterFacts.Count,
            SuggestionsTask = suggestionsTask,
            GoalCheckTask = goalCheckTask
        };
    }

    public async Task<Turn> EditLastTurnAsync(
        ChapterSessionState session,
        string newNarratorText,
        CancellationToken ct = default)
    {
        if (session.Chapter.Status != ChapterStatus.Open)
            throw new InvalidOperationException("Cannot edit a turn in a closed chapter.");
        if (session.ActiveTurns.Count == 0)
            throw new InvalidOperationException("There are no active turns to edit.");

        _coordinator.CancelBackgroundWork();

        var last = session.ActiveTurns[^1];
        var discarded = last.DiscardedReplies.Concat([last.NarratorText]).ToList();
        var updated = last with
        {
            NarratorText = newNarratorText.Trim(),
            DiscardedReplies = discarded
        };

        await _repo.SaveTurnAsync(updated, ct);
        session.ActiveTurns[^1] = updated;
        return updated;
    }

    public async Task<TurnExecutionResult> RegenerateLastTurnAsync(
        ChapterSessionState session,
        Func<LlmStreamChunk, Task>? onChunk = null,
        CancellationToken ct = default)
    {
        if (session.Chapter.Status != ChapterStatus.Open)
            throw new InvalidOperationException("Cannot regenerate a turn in a closed chapter.");
        if (session.ActiveTurns.Count == 0)
            throw new InvalidOperationException("There are no active turns to regenerate.");

        _coordinator.CancelBackgroundWork();

        var last = session.ActiveTurns[^1];
        var priorTurns = session.ActiveTurns.Take(session.ActiveTurns.Count - 1).ToList();

        var midChapterFacts = string.IsNullOrWhiteSpace(last.PlayerText)
            ? []
            : await FindMidChapterFactsAsync(session, last.PlayerText, ct);

        var budget = EstimateBudgetStatus(session, last.PlayerText);
        var privateNote = session.Options.EnablePrivateNote
            ? _promptBuilder.BuildPrivateNote(
                session.Story.Language,
                session.Chapter.Number,
                session.Goals,
                session.MemorySelection.SecretFacts,
                midChapterFacts,
                budget,
                undiscoveredLocations: session.Locations.Where(l => !l.Discovered).ToList(),
                notIntroducedCast: GetNotIntroducedCast(session))
            : null;

        var playerPrompt = string.IsNullOrWhiteSpace(last.PlayerText)
            ? (ChapterPromptBuilder.IsSpanish(session.Story.Language)
                ? $"Abre el capítulo {session.Chapter.Number} con una nueva variación de la escena inicial."
                : $"Open chapter {session.Chapter.Number} with a fresh variation of the opening scene.")
            : last.PlayerText;

        var messages = _promptBuilder.BuildNarrationMessages(
            session.FixedSystemPrefix,
            priorTurns,
            playerPrompt,
            session.Story.Language,
            privateNote);

        var (newText, metrics) = await StreamNarrationAsync(messages, session.Options, onChunk, ct);

        var discarded = last.DiscardedReplies.Concat([last.NarratorText]).ToList();
        var updated = last with
        {
            NarratorText = newText.Trim(),
            DiscardedReplies = discarded,
            Suggestions = []
        };

        await _repo.SaveTurnAsync(updated, ct);
        session.ActiveTurns[^1] = updated;

        var turnsSnapshot = session.ActiveTurns.ToList();
        Task<IReadOnlyList<string>> suggestionsTask = session.Options.EnableSuggestions
            ? RunBackgroundSuggestionsAsync(session, updated, turnsSnapshot)
            : Task.FromResult<IReadOnlyList<string>>([]);

        return new TurnExecutionResult
        {
            Turn = updated,
            NarrationMetrics = metrics,
            BudgetStatus = EstimateBudgetStatus(session, string.Empty),
            DynamicFactsInjectedCount = midChapterFacts.Count,
            SuggestionsTask = suggestionsTask,
            GoalCheckTask = Task.FromResult<GoalCheckResult?>(null)
        };
    }

    public async Task<int> RewindToTurnAsync(
        ChapterSessionState session,
        int targetTurnNumber,
        CancellationToken ct = default)
    {
        if (session.Chapter.Status != ChapterStatus.Open)
            throw new InvalidOperationException("Cannot rewind a closed chapter.");

        _coordinator.CancelBackgroundWork();

        var toDiscard = session.ActiveTurns.Where(t => t.TurnNumber > targetTurnNumber).ToList();
        foreach (var turn in toDiscard)
        {
            await _repo.SaveTurnAsync(turn with { IsDiscarded = true }, ct);
        }

        session.ActiveTurns.RemoveAll(t => t.TurnNumber > targetTurnNumber);
        return toDiscard.Count;
    }

    public async Task<ChapterReviewDraft> PrepareChapterCloseAsync(
        ChapterSessionState session,
        bool generateClosingScene = false,
        bool runSemanticContradictionCheck = true,
        Func<LlmStreamChunk, Task>? onClosingChunk = null,
        Func<string, Task>? onStatus = null,
        CancellationToken ct = default)
    {
        if (session.Chapter.Status != ChapterStatus.Open)
            throw new InvalidOperationException("Chapter is already closed.");

        _coordinator.CancelBackgroundWork();

        string? closingText = null;
        if (generateClosingScene)
        {
            if (onStatus is not null)
                await onStatus("Generando escena de cierre del capítulo...");

            bool isEs = ChapterPromptBuilder.IsSpanish(session.Story.Language);
            var closePrompt = isEs
                ? "Cierra este capítulo con una breve escena final atmosférica que recoja el punto en que queda la historia, sin decidir nuevas acciones del protagonista."
                : "Close this chapter with a brief atmospheric closing scene capturing where the story stands, without deciding new actions for the protagonist.";

            var privateNote = session.Options.EnablePrivateNote
                ? _promptBuilder.BuildPrivateNote(
                    session.Story.Language,
                    session.Chapter.Number,
                    session.Goals,
                    session.MemorySelection.SecretFacts,
                    [],
                    undiscoveredLocations: session.Locations.Where(l => !l.Discovered).ToList(),
                    notIntroducedCast: GetNotIntroducedCast(session))
                : null;

            var messages = _promptBuilder.BuildNarrationMessages(
                session.FixedSystemPrefix,
                session.ActiveTurns,
                closePrompt,
                session.Story.Language,
                privateNote);

            var (text, _) = await StreamNarrationAsync(messages, session.Options, onClosingChunk, ct);
            closingText = text.Trim();

            int nextTurnNumber = session.ActiveTurns.Count == 0
                ? 1
                : Math.Max(1, session.ActiveTurns.Max(t => t.TurnNumber) + 1);

            var closingTurn = new Turn
            {
                Id = $"turn-{Guid.NewGuid():N}"[..15],
                ChapterId = session.Chapter.Id,
                TurnNumber = nextTurnNumber,
                PlayerText = isEs ? "[Cierre del capítulo]" : "[Chapter closing]",
                NarratorText = closingText,
                CreatedAt = DateTimeOffset.UtcNow
            };
            await _repo.SaveTurnAsync(closingTurn, ct);
            session.ActiveTurns.Add(closingTurn);
        }

        var coordinatedLlm = new CoordinatedLlmProvider(_coordinator, InferencePriority.Foreground);
        var pipeline = new ChapterMemoryPipeline(_repo, coordinatedLlm, _tokenEstimator, _extractorLogger);

        var extractionDraft = await pipeline.ExtractAndValidateChapterAsync(
            session.Story.Id,
            session.Chapter,
            session.ActiveTurns,
            session.Options.Model,
            runSemanticContradictionCheck: runSemanticContradictionCheck,
            enableThinking: session.Options.EnableThinkingForStructured,
            onStatus: onStatus,
            ct: ct);

        var visiblePending = extractionDraft.Validation.ValidatedChanges
            .Where(c => !c.IsSecret && !c.AffectsGoal && c.ValidationStatus == ValidationStatus.Valid)
            .ToList();

        var visibleConflicts = extractionDraft.Validation.DetectedConflicts
            .Where(c => !c.IsHidden)
            .ToList();

        return new ChapterReviewDraft
        {
            Chapter = session.Chapter,
            ClosingNarrationText = closingText,
            ChapterSummary = extractionDraft.Extraction.ChapterSummary,
            ExtractionDraft = extractionDraft,
            VisiblePendingChanges = visiblePending,
            VisibleConflicts = visibleConflicts,
            HiddenChangeCount = extractionDraft.Validation.HiddenChangeCount,
            HiddenConflictCount = extractionDraft.Validation.HiddenConflictCount
        };
    }

    public async Task<ChapterCloseResult> CommitChapterCloseAsync(
        ChapterSessionState session,
        ChapterReviewDraft draft,
        string? chapterSummaryOverride = null,
        IReadOnlyList<VisibleChangeDecision>? changeDecisions = null,
        IReadOnlyList<VisibleConflictDecision>? conflictDecisions = null,
        CancellationToken ct = default)
    {
        if (session.Chapter.Status != ChapterStatus.Open)
            throw new InvalidOperationException("Chapter is already closed.");
        if (!string.Equals(session.Chapter.Id, draft.Chapter.Id, StringComparison.Ordinal))
            throw new InvalidOperationException("Review draft does not match the active chapter.");

        var changeDecisionMap = (changeDecisions ?? [])
            .ToDictionary(d => d.ChangeId, StringComparer.Ordinal);
        var conflictDecisionMap = (conflictDecisions ?? [])
            .ToDictionary(d => d.ConflictId, StringComparer.Ordinal);

        // Enforce that every visible conflict is resolved before closing
        foreach (var vc in draft.VisibleConflicts)
        {
            if (!conflictDecisionMap.TryGetValue(vc.Id, out var dec) || dec.Resolution == ConflictResolutionStatus.Open)
                throw new InvalidOperationException($"Visible conflict '{vc.Id}' must be resolved before closing the chapter.");
        }

        var finalizedChanges = new List<ProposedChange>(draft.ExtractionDraft.Validation.ValidatedChanges.Count + draft.VisibleConflicts.Count);

        foreach (var ch in draft.ExtractionDraft.Validation.ValidatedChanges)
        {
            if (ch.ValidationStatus != ValidationStatus.Valid)
            {
                finalizedChanges.Add(ch);
                continue;
            }

            if (ch.IsSecret || ch.AffectsGoal)
            {
                // Hidden/goal changes are auto-accepted silently without spoiling the player
                finalizedChanges.Add(ch with { ReviewStatus = ReviewStatus.Accepted });
                continue;
            }

            if (changeDecisionMap.TryGetValue(ch.Id, out var decision))
            {
                if (decision.Decision == ReviewStatus.Rejected)
                {
                    finalizedChanges.Add(ch with { ReviewStatus = ReviewStatus.Rejected });
                }
                else
                {
                    var updated = ApplyVisibleChangeEdits(ch, decision);
                    finalizedChanges.Add(updated);
                }
            }
            else
            {
                // Default 1-click accept for visible valid changes
                finalizedChanges.Add(ch with { ReviewStatus = ReviewStatus.Accepted });
            }
        }

        var now = DateTimeOffset.UtcNow;
        var finalizedConflicts = new List<StoryConflict>(draft.ExtractionDraft.Validation.DetectedConflicts.Count);

        foreach (var conflict in draft.ExtractionDraft.Validation.DetectedConflicts)
        {
            if (conflict.IsHidden)
            {
                finalizedConflicts.Add(conflict);
                continue;
            }

            var dec = conflictDecisionMap[conflict.Id];
            finalizedConflicts.Add(conflict with
            {
                ResolutionStatus = dec.Resolution,
                ResolvedAt = now
            });

            if (dec.Resolution == ConflictResolutionStatus.AcceptProposed)
            {
                var existingFact = await _repo.GetFactAsync(conflict.ExistingFactId, ct);
                var replacementText = string.IsNullOrWhiteSpace(dec.ReplacementText)
                    ? conflict.ProposedText
                    : dec.ReplacementText.Trim();
                bool isSecret = dec.IsSecret ?? existingFact?.IsSecret ?? false;

                var replacePayload = new ReplaceFactPayload
                {
                    TargetFactId = conflict.ExistingFactId,
                    NewText = replacementText,
                    Category = existingFact?.Category ?? FactCategory.State,
                    Importance = existingFact?.Importance ?? Importance.Medium,
                    IsSecret = isSecret,
                    Subjects = existingFact?.Subjects ?? []
                };

                finalizedChanges.Add(new ProposedChange
                {
                    Id = $"{session.Chapter.Id}-res-{Guid.NewGuid():N}"[..Math.Min(session.Chapter.Id.Length + 13, 32)],
                    ChapterId = session.Chapter.Id,
                    SourceTurnNumber = session.ActiveTurns.Count > 0 ? session.ActiveTurns.Max(t => t.TurnNumber) : 0,
                    ChangeType = ProposedChangeType.ReplaceFact,
                    PayloadJson = JsonSerializer.Serialize(replacePayload, JsonOpts),
                    IsSecret = isSecret,
                    AffectsGoal = false,
                    ValidationStatus = ValidationStatus.Valid,
                    ReviewStatus = string.IsNullOrWhiteSpace(dec.ReplacementText) ? ReviewStatus.Accepted : ReviewStatus.Edited,
                    CreatedAt = now
                });
            }
        }

        var finalSummary = string.IsNullOrWhiteSpace(chapterSummaryOverride)
            ? draft.ChapterSummary
            : chapterSummaryOverride.Trim();

        var coordinatedLlm = new CoordinatedLlmProvider(_coordinator, InferencePriority.Foreground);
        var pipeline = new ChapterMemoryPipeline(_repo, coordinatedLlm, _tokenEstimator, _extractorLogger);

        var report = await pipeline.CommitChapterAsync(
            session.Story.Id,
            session.Chapter,
            draft.ExtractionDraft,
            finalSummary,
            finalizedChanges,
            finalizedConflicts,
            ct);

        var closedChapter = await _repo.GetChapterAsync(session.Chapter.Id, ct) ?? session.Chapter;
        session.Chapter = closedChapter;
        session.Goals = (await _repo.ListGoalsAsync(session.Story.Id, ct)).ToList();

        return new ChapterCloseResult
        {
            Chapter = closedChapter,
            ClosingNarrationText = draft.ClosingNarrationText,
            ProcessingReport = report,
            PendingVisibleChanges = [],
            VisibleConflicts = finalizedConflicts.Where(c => !c.IsHidden).ToList(),
            HiddenChangeCount = draft.HiddenChangeCount,
            HiddenConflictCount = draft.HiddenConflictCount
        };
    }

    private static ProposedChange ApplyVisibleChangeEdits(ProposedChange change, VisibleChangeDecision decision)
    {
        bool hasTextEdit = !string.IsNullOrWhiteSpace(decision.EditedText);
        bool hasSecretEdit = decision.IsSecret.HasValue && decision.IsSecret.Value != change.IsSecret;

        if (!hasTextEdit && !hasSecretEdit)
            return change with { ReviewStatus = decision.Decision == ReviewStatus.Edited ? ReviewStatus.Edited : ReviewStatus.Accepted };

        string newPayload = change.PayloadJson;
        bool newIsSecret = decision.IsSecret ?? change.IsSecret;

        switch (change.ChangeType)
        {
            case ProposedChangeType.AddFact:
            {
                var p = JsonSerializer.Deserialize<AddFactPayload>(change.PayloadJson, JsonOpts)!;
                newPayload = JsonSerializer.Serialize(p with
                {
                    Text = hasTextEdit ? decision.EditedText!.Trim() : p.Text,
                    IsSecret = newIsSecret
                }, JsonOpts);
                break;
            }
            case ProposedChangeType.ReplaceFact:
            {
                var p = JsonSerializer.Deserialize<ReplaceFactPayload>(change.PayloadJson, JsonOpts)!;
                newPayload = JsonSerializer.Serialize(p with
                {
                    NewText = hasTextEdit ? decision.EditedText!.Trim() : p.NewText,
                    IsSecret = newIsSecret
                }, JsonOpts);
                break;
            }
            case ProposedChangeType.AddEvent:
            {
                var p = JsonSerializer.Deserialize<AddEventPayload>(change.PayloadJson, JsonOpts)!;
                newPayload = JsonSerializer.Serialize(p with
                {
                    Text = hasTextEdit ? decision.EditedText!.Trim() : p.Text,
                    IsSecret = newIsSecret
                }, JsonOpts);
                break;
            }
            case ProposedChangeType.IntroduceCharacter:
            {
                var p = JsonSerializer.Deserialize<IntroduceCharacterPayload>(change.PayloadJson, JsonOpts)!;
                newPayload = JsonSerializer.Serialize(p with
                {
                    ShortDescription = hasTextEdit ? decision.EditedText!.Trim() : p.ShortDescription
                }, JsonOpts);
                break;
            }
            case ProposedChangeType.IntroduceLocation:
            {
                var p = JsonSerializer.Deserialize<IntroduceLocationPayload>(change.PayloadJson, JsonOpts)!;
                newPayload = JsonSerializer.Serialize(p with
                {
                    Description = hasTextEdit ? decision.EditedText!.Trim() : p.Description
                }, JsonOpts);
                break;
            }
        }

        return change with
        {
            PayloadJson = newPayload,
            IsSecret = newIsSecret,
            ReviewStatus = ReviewStatus.Edited
        };
    }

    public async Task<ChapterCloseResult> CloseChapterAsync(
        ChapterSessionState session,
        bool generateClosingScene = false,
        bool runSemanticContradictionCheck = true,
        bool autoAcceptValidChanges = true,
        Func<LlmStreamChunk, Task>? onClosingChunk = null,
        CancellationToken ct = default)
    {
        if (session.Chapter.Status != ChapterStatus.Open)
            throw new InvalidOperationException("Chapter is already closed.");

        _coordinator.CancelBackgroundWork();

        string? closingText = null;
        if (generateClosingScene)
        {
            bool isEs = ChapterPromptBuilder.IsSpanish(session.Story.Language);
            var closePrompt = isEs
                ? "Cierra este capítulo con una breve escena final atmosférica que recoja el punto en que queda la historia, sin decidir nuevas acciones del protagonista."
                : "Close this chapter with a brief atmospheric closing scene capturing where the story stands, without deciding new actions for the protagonist.";

            var privateNote = session.Options.EnablePrivateNote
                ? _promptBuilder.BuildPrivateNote(
                    session.Story.Language,
                    session.Chapter.Number,
                    session.Goals,
                    session.MemorySelection.SecretFacts,
                    [],
                    undiscoveredLocations: session.Locations.Where(l => !l.Discovered).ToList(),
                    notIntroducedCast: GetNotIntroducedCast(session))
                : null;

            var messages = _promptBuilder.BuildNarrationMessages(
                session.FixedSystemPrefix,
                session.ActiveTurns,
                closePrompt,
                session.Story.Language,
                privateNote);

            var (text, _) = await StreamNarrationAsync(messages, session.Options, onClosingChunk, ct);
            closingText = text.Trim();

            int nextTurnNumber = session.ActiveTurns.Count == 0
                ? 1
                : Math.Max(1, session.ActiveTurns.Max(t => t.TurnNumber) + 1);

            var closingTurn = new Turn
            {
                Id = $"turn-{Guid.NewGuid():N}"[..15],
                ChapterId = session.Chapter.Id,
                TurnNumber = nextTurnNumber,
                PlayerText = isEs ? "[Cierre del capítulo]" : "[Chapter closing]",
                NarratorText = closingText,
                CreatedAt = DateTimeOffset.UtcNow
            };
            await _repo.SaveTurnAsync(closingTurn, ct);
            session.ActiveTurns.Add(closingTurn);
        }

        // Run ChapterMemoryPipeline through the coordinator so it shares the single-GPU gate
        var coordinatedLlm = new CoordinatedLlmProvider(_coordinator, InferencePriority.Foreground);
        var pipeline = new ChapterMemoryPipeline(_repo, coordinatedLlm, _tokenEstimator, _extractorLogger);

        var report = await pipeline.ProcessChapterAsync(
            session.Story.Id,
            session.Chapter,
            session.ActiveTurns,
            session.Options.Model,
            runSemanticContradictionCheck: runSemanticContradictionCheck,
            autoAcceptValidChanges: autoAcceptValidChanges,
            enableThinking: session.Options.EnableThinkingForStructured,
            ct: ct);

        var closedChapter = await _repo.GetChapterAsync(session.Chapter.Id, ct) ?? session.Chapter;
        session.Chapter = closedChapter;
        session.Goals = (await _repo.ListGoalsAsync(session.Story.Id, ct)).ToList();

        var persistedChanges = await _repo.ListProposedChangesAsync(session.Chapter.Id, ct);
        var allConflicts = report.Validation.DetectedConflicts;

        var pendingVisibleChanges = persistedChanges
            .Where(c => !c.IsSecret && !c.AffectsGoal && c.ReviewStatus == ReviewStatus.Pending)
            .ToList();

        int hiddenChangeCount = persistedChanges.Count(c => c.IsSecret || c.AffectsGoal);
        var visibleConflicts = allConflicts.Where(c => !c.IsHidden).ToList();
        int hiddenConflictCount = allConflicts.Count(c => c.IsHidden);

        return new ChapterCloseResult
        {
            Chapter = closedChapter,
            ClosingNarrationText = closingText,
            ProcessingReport = report,
            PendingVisibleChanges = pendingVisibleChanges,
            VisibleConflicts = visibleConflicts,
            HiddenChangeCount = hiddenChangeCount,
            HiddenConflictCount = hiddenConflictCount
        };
    }

    public async Task<ChapterSessionState> ReopenLatestChapterAsync(
        string storyId,
        SessionOptions options,
        CancellationToken ct = default)
    {
        _coordinator.CancelBackgroundWork();
        await _repo.ReopenLatestChapterAsync(storyId, ct);
        return await OpenOrResumeChapterAsync(storyId, options, generateOpeningScene: false, ct: ct);
    }

    public ContextBudgetStatus EstimateBudgetStatus(ChapterSessionState session, string pendingPlayerText)
    {
        int tokens = _tokenEstimator.EstimateTokens(session.FixedSystemPrefix);
        foreach (var t in session.ActiveTurns)
        {
            tokens += _tokenEstimator.EstimateTokens(t.PlayerText);
            tokens += _tokenEstimator.EstimateTokens(t.NarratorText);
        }
        tokens += _tokenEstimator.EstimateTokens(pendingPlayerText);

        // Approximate Part 3 overhead when enabled
        if (session.Options.EnablePrivateNote)
            tokens += 300;

        int budget = session.Options.ChapterTokenBudget;
        double ratio = budget > 0 ? (double)tokens / budget : 0;
        return new ContextBudgetStatus
        {
            EstimatedUsedTokens = tokens,
            ChapterTokenBudget = budget,
            IsWarning = ratio >= session.Options.ContextWarningThresholdRatio
        };
    }

    private async Task<IReadOnlyList<Fact>> FindMidChapterFactsAsync(
        ChapterSessionState session,
        string playerText,
        CancellationToken ct)
    {
        if (!session.Options.EnablePrivateNote || string.IsNullOrWhiteSpace(playerText))
            return [];

        var alreadyIncluded = new HashSet<string>(
            session.MemorySelection.VisibleFacts.Select(f => f.Id)
                .Concat(session.MemorySelection.SecretFacts.Select(f => f.Id)),
            StringComparer.OrdinalIgnoreCase);

        // Check if any cast member or location not already fully covered is mentioned in playerText
        var mentionedEntityIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var c in session.Cast)
        {
            if (ContainsName(playerText, c.Name))
                mentionedEntityIds.Add(c.Id);
        }
        foreach (var l in session.Locations)
        {
            if (ContainsName(playerText, l.Name))
                mentionedEntityIds.Add(l.Id);
        }

        if (mentionedEntityIds.Count == 0)
            return [];

        var allActiveFacts = await _repo.ListFactsAsync(session.Story.Id, activeOnly: true, ct);
        var extra = allActiveFacts
            .Where(f => !alreadyIncluded.Contains(f.Id)
                        && f.Subjects.Any(s => mentionedEntityIds.Contains(s.SubjectId)))
            .OrderByDescending(f => f.Importance)
            .ThenByDescending(f => f.SourceChapterNumber)
            .Take(6)
            .ToList();

        return extra;
    }

    private static bool ContainsName(string text, string entityName)
    {
        if (string.IsNullOrWhiteSpace(entityName) || entityName.Length < 3)
            return false;

        if (text.Contains(entityName, StringComparison.OrdinalIgnoreCase))
            return true;

        // Also check first word of multi-word names (e.g. "Mara" for "Mara Voss") if >= 4 chars
        var firstWord = entityName.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault();
        return firstWord is { Length: >= 4 }
               && text.Contains(firstWord, StringComparison.OrdinalIgnoreCase);
    }

    private async Task<(string Text, LlmMetrics Metrics)> StreamNarrationAsync(
        IReadOnlyList<LlmMessage> messages,
        SessionOptions options,
        Func<LlmStreamChunk, Task>? onChunk,
        CancellationToken ct)
    {
        var request = new LlmChatRequest
        {
            Model = options.Model,
            Messages = messages,
            Temperature = options.NarrationTemperature,
            RepeatPenalty = options.NarrationRepeatPenalty,
            MaxTokens = options.NarrationMaxTokens,
            EnableThinking = options.EnableThinkingForNarration
        };

        var sb = new StringBuilder();
        LlmMetrics? metrics = null;
        string? finishReason = null;

        await foreach (var chunk in _coordinator.StreamTextAsync(request, InferencePriority.Foreground, ct))
        {
            if (chunk.ContentDelta is not null)
                sb.Append(chunk.ContentDelta);
            if (chunk.FinishReason is not null)
                finishReason = chunk.FinishReason;
            if (chunk.Metrics is not null)
                metrics = chunk.Metrics;

            if (onChunk is not null)
                await onChunk(chunk);
        }

        var cleaned = NarrationTextSanitizer.TrimIncompleteEnding(sb.ToString(), finishReason);
        return (cleaned, metrics ?? new LlmMetrics());
    }

    private async Task<IReadOnlyList<string>> RunBackgroundSuggestionsAsync(
        ChapterSessionState session,
        Turn turn,
        IReadOnlyList<Turn> turnsSnapshot)
    {
        try
        {
            var (suggestions, _) = await _suggestionEngine.GenerateAsync(
                session.FixedSystemPrefix,
                turnsSnapshot,
                session.Story.Language,
                session.Options);

            if (suggestions.Count > 0)
            {
                var updatedTurn = turn with { Suggestions = suggestions };
                await _repo.SaveTurnAsync(updatedTurn);

                int idx = session.ActiveTurns.FindIndex(t => t.Id == turn.Id);
                if (idx >= 0)
                    session.ActiveTurns[idx] = updatedTurn;
            }

            return suggestions;
        }
        catch
        {
            return [];
        }
    }

    private async Task<GoalCheckResult?> RunBackgroundGoalCheckAsync(
        ChapterSessionState session,
        int atTurnNumber)
    {
        try
        {
            return await _goalCheckEngine.RunCheckAsync(
                session,
                atTurnNumber,
                InferencePriority.Background);
        }
        catch
        {
            return null;
        }
    }

    private static IReadOnlyList<CastMember> GetNotIntroducedCast(ChapterSessionState session)
        => session.Cast
            .Where(c => c.MergedIntoCastMemberId is null && c.Role == CastRole.Npc && c.Status == CastStatus.NotIntroduced)
            .ToList();
}
