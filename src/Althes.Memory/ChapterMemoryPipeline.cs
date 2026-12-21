using System.Text.Json;
using Althes.Domain;
using Althes.Inference;
using Microsoft.Extensions.Logging;

namespace Althes.Memory;

public sealed record ChapterExtractionDraft
{
    public required int ChapterNumber { get; init; }
    public required string ChapterId { get; init; }
    public required ChapterExtractionOutput Extraction { get; init; }
    public required ValidationResult Validation { get; init; }
}

public sealed record ChapterProcessingReport
{
    public required int ChapterNumber { get; init; }
    public required string ChapterId { get; init; }
    public required ChapterExtractionOutput Extraction { get; init; }
    public required ValidationResult Validation { get; init; }
    public required MemorySelection NextChapterMemory { get; init; }
}

public sealed class ChapterMemoryPipeline
{
    private static readonly JsonSerializerOptions JsonOpts = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private readonly IStoryRepository _repo;
    private readonly ChapterExtractor _extractor;
    private readonly ChangeValidator _validator;
    private readonly MemorySelector _selector;
    private readonly ILlmProvider _llm;

    public ChapterMemoryPipeline(
        IStoryRepository repo,
        ILlmProvider llm,
        ITokenEstimator? tokenEstimator = null,
        ILogger<ChapterExtractor>? extractorLogger = null)
    {
        _repo = repo;
        _llm = llm;
        _extractor = new ChapterExtractor(llm, extractorLogger);
        _validator = new ChangeValidator();
        _selector = new MemorySelector(repo, tokenEstimator);
    }

    public async Task<ChapterExtractionDraft> ExtractAndValidateChapterAsync(
        string storyId,
        Chapter chapter,
        IReadOnlyList<Turn> turns,
        string model,
        bool runSemanticContradictionCheck = true,
        bool? enableThinking = false,
        Func<string, Task>? onStatus = null,
        CancellationToken ct = default)
    {
        var story = await _repo.GetStoryAsync(storyId, ct)
            ?? throw new InvalidOperationException($"Story '{storyId}' not found.");

        await _repo.SaveChapterAsync(chapter, ct);
        foreach (var turn in turns)
            await _repo.SaveTurnAsync(turn, ct);

        var cast = await _repo.ListCastMembersAsync(storyId, includeMerged: false, ct);
        var locations = await _repo.ListStoryLocationsAsync(storyId, ct);
        var goals = await _repo.ListGoalsAsync(storyId, ct);
        var activeFacts = await _repo.ListFactsAsync(storyId, activeOnly: true, ct);

        if (onStatus is not null)
            await onStatus("Extrayendo hechos, eventos y cambios del capítulo...");

        var extraction = await _extractor.ExtractAsync(
            story, chapter, turns, cast, locations, goals, activeFacts, model, enableThinking, ct);

        if (onStatus is not null)
            await onStatus("Validando coherencia de los cambios propuestos...");

        int maxTurn = turns.Count > 0 ? turns.Max(t => t.TurnNumber) : 0;
        var validation = _validator.ValidateDeterministic(
            storyId, chapter.Id, maxTurn, extraction.ProposedChanges, cast, locations, goals, activeFacts);

        if (runSemanticContradictionCheck)
        {
            if (onStatus is not null)
                await onStatus("Comprobando contradicciones con la memoria anterior...");

            validation = await _validator.CheckSemanticContradictionsAsync(
                _llm, model, storyId, chapter.Id, validation, activeFacts, enableThinking, ct);
        }

        return new ChapterExtractionDraft
        {
            ChapterNumber = chapter.Number,
            ChapterId = chapter.Id,
            Extraction = extraction,
            Validation = validation
        };
    }

    public async Task<ChapterProcessingReport> CommitChapterAsync(
        string storyId,
        Chapter chapter,
        ChapterExtractionDraft draft,
        string chapterSummary,
        IReadOnlyList<ProposedChange> finalizedChanges,
        IReadOnlyList<StoryConflict> conflicts,
        CancellationToken ct = default)
    {
        await _repo.SaveProposedChangesAsync(finalizedChanges, ct);

        await _repo.ApplyChapterChangesAsync(
            storyId,
            chapter.Id,
            chapterSummary,
            finalizedChanges,
            conflicts,
            ct);

        var nextMemory = await _selector.SelectForChapterAsync(storyId, chapter.Number + 1, ct: ct);

        // Persist memory snapshot on the closed chapter for auditability
        var closedChapter = await _repo.GetChapterAsync(chapter.Id, ct);
        if (closedChapter is not null)
        {
            await _repo.SaveChapterAsync(closedChapter with
            {
                MemorySelectionJson = JsonSerializer.Serialize(nextMemory.TokenUsage, JsonOpts),
                StorySoFarText = nextMemory.StorySoFarText
            }, ct);
        }

        return new ChapterProcessingReport
        {
            ChapterNumber = chapter.Number,
            ChapterId = chapter.Id,
            Extraction = draft.Extraction with { ChapterSummary = chapterSummary },
            Validation = draft.Validation with
            {
                ValidatedChanges = finalizedChanges,
                DetectedConflicts = conflicts
            },
            NextChapterMemory = nextMemory
        };
    }

    public async Task<ChapterProcessingReport> ProcessChapterAsync(
        string storyId,
        Chapter chapter,
        IReadOnlyList<Turn> turns,
        string model,
        bool runSemanticContradictionCheck = true,
        bool autoAcceptValidChanges = true,
        bool? enableThinking = false,
        CancellationToken ct = default)
    {
        var draft = await ExtractAndValidateChapterAsync(
            storyId, chapter, turns, model, runSemanticContradictionCheck, enableThinking, ct: ct);

        var reviewedChanges = draft.Validation.ValidatedChanges
            .Select(c =>
            {
                if (autoAcceptValidChanges && c.ValidationStatus == ValidationStatus.Valid && c.ReviewStatus == ReviewStatus.Pending)
                    return c with { ReviewStatus = ReviewStatus.Accepted };
                return c;
            })
            .ToList();

        return await CommitChapterAsync(
            storyId,
            chapter,
            draft,
            draft.Extraction.ChapterSummary,
            reviewedChanges,
            draft.Validation.DetectedConflicts,
            ct);
    }
}
