using System.Text.Json;
using System.Text.Json.Serialization;
using Althes.Api.Contracts;
using Althes.Api.Services;
using Althes.Domain;
using Althes.Inference;
using Althes.Session;

namespace Althes.Api.Endpoints;

public static class PlayEndpoints
{
    private static readonly JsonSerializerOptions SseJsonOpts = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonStringEnumConverter() }
    };

    private static readonly JsonSerializerOptions PayloadJsonOpts = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };

    public static RouteGroupBuilder MapPlayEndpoints(this RouteGroupBuilder api)
    {
        // ==========================================
        // Get player-safe play state (zero spoilers)
        // ==========================================
        api.MapGet("/stories/{storyId}/play", async (
            string storyId,
            IStoryRepository repo,
            ILlmProvider llm,
            IImageGenerator imageGenerator,
            IInferenceCoordinator coordinator,
            ChapterSessionEngine engine,
            PlaySessionManager manager,
            CancellationToken ct) =>
        {
            var story = await repo.GetStoryAsync(storyId, ct);
            if (story is null)
                return Results.NotFound(new { error = "Historia no encontrada." });

            var state = await BuildPlayStateAsync(storyId, story, repo, llm, imageGenerator, coordinator, engine, manager, ct);
            return Results.Ok(state);
        });

        // ==========================================
        // Read-only chapter transcript (open or closed)
        // ==========================================
        api.MapGet("/stories/{storyId}/play/chapters/{chapterId}", async (
            string storyId,
            string chapterId,
            IStoryRepository repo,
            CancellationToken ct) =>
        {
            var chapter = await repo.GetChapterAsync(chapterId, ct);
            if (chapter is null || !string.Equals(chapter.StoryId, storyId, StringComparison.Ordinal))
                return Results.NotFound(new { error = "Capítulo no encontrado." });

            var turns = await repo.ListTurnsAsync(chapter.Id, includeDiscarded: false, ct);
            return Results.Ok(MapChapterDetail(chapter, turns));
        });

        // ==========================================
        // Open new chapter (or resume open chapter) — SSE stream
        // ==========================================
        api.MapPost("/stories/{storyId}/play/chapters/open", async (
            string storyId,
            OpenChapterRequest req,
            HttpContext http,
            IStoryRepository repo,
            ILlmProvider llm,
            IImageGenerator imageGenerator,
            IInferenceCoordinator coordinator,
            ChapterSessionEngine engine,
            PlaySessionManager manager,
            ILoggerFactory loggerFactory,
            CancellationToken ct) =>
        {
            var logger = loggerFactory.CreateLogger("Althes.Api.PlayEndpoints");
            var story = await repo.GetStoryAsync(storyId, ct);
            if (story is null)
            {
                http.Response.StatusCode = StatusCodes.Status404NotFound;
                await http.Response.WriteAsJsonAsync(new { error = "Historia no encontrada." }, SseJsonOpts, ct);
                return;
            }

            PrepareSseResponse(http);
            var storyLock = manager.GetStoryLock(storyId);
            await storyLock.WaitAsync(ct);
            try
            {
                manager.ClearReviewDraft(storyId);
                var session = await engine.OpenOrResumeChapterAsync(
                    storyId,
                    manager.CreateSessionOptions(),
                    chapterTitle: string.IsNullOrWhiteSpace(req.Title) ? null : req.Title.Trim(),
                    openingSituation: string.IsNullOrWhiteSpace(req.OpeningSituation) ? null : req.OpeningSituation.Trim(),
                    generateOpeningScene: req.GenerateOpeningScene,
                    onOpeningChunk: async chunk =>
                    {
                        if (!string.IsNullOrEmpty(chunk.ContentDelta))
                            await WriteSseEventAsync(http, "token", new { delta = chunk.ContentDelta }, ct);
                    },
                    ct: ct);

                manager.SetSession(storyId, session);
                var state = await BuildPlayStateAsync(storyId, story, repo, llm, imageGenerator, coordinator, engine, manager, ct);
                await WriteSseEventAsync(http, "state", state, ct);
            }
            catch (HttpRequestException ex)
            {
                logger.LogError(ex, "SSE open chapter failed (LLM HTTP error) for story {StoryId}.", storyId);
                await WriteSseEventAsync(http, "error", new { error = "El motor LLM local no responde. Verifica que llama-server esté activo." }, ct);
            }
            catch (OperationCanceledException)
            {
                // Client disconnected or cancelled
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "SSE open chapter failed unexpectedly for story {StoryId}.", storyId);
                await WriteSseEventAsync(http, "error", new { error = ex.Message }, ct);
            }
            finally
            {
                storyLock.Release();
            }
        });

        // ==========================================
        // Submit turn — SSE streaming narration + async suggestions
        // ==========================================
        api.MapPost("/stories/{storyId}/play/turns/stream", async (
            string storyId,
            SubmitTurnRequest req,
            HttpContext http,
            IStoryRepository repo,
            ChapterSessionEngine engine,
            PlaySessionManager manager,
            ILoggerFactory loggerFactory,
            CancellationToken ct) =>
        {
            var logger = loggerFactory.CreateLogger("Althes.Api.PlayEndpoints");
            if (string.IsNullOrWhiteSpace(req.PlayerText))
            {
                http.Response.StatusCode = StatusCodes.Status400BadRequest;
                await http.Response.WriteAsJsonAsync(new { error = "Escribe una acción o diálogo para continuar." }, SseJsonOpts, ct);
                return;
            }

            var story = await repo.GetStoryAsync(storyId, ct);
            if (story is null)
            {
                http.Response.StatusCode = StatusCodes.Status404NotFound;
                await http.Response.WriteAsJsonAsync(new { error = "Historia no encontrada." }, SseJsonOpts, ct);
                return;
            }

            PrepareSseResponse(http);
            Task<IReadOnlyList<string>>? suggestionsTask = null;
            string? turnId = null;

            var storyLock = manager.GetStoryLock(storyId);
            await storyLock.WaitAsync(ct);
            try
            {
                var session = await manager.GetOpenSessionAsync(storyId, ct);
                if (session is null)
                {
                    await WriteSseEventAsync(http, "error", new { error = "No hay ningún capítulo abierto. Abre un capítulo primero." }, ct);
                    return;
                }

                manager.ClearReviewDraft(storyId);

                var result = await engine.SubmitTurnAsync(
                    session,
                    req.PlayerText,
                    onChunk: async chunk =>
                    {
                        if (!string.IsNullOrEmpty(chunk.ContentDelta))
                            await WriteSseEventAsync(http, "token", new { delta = chunk.ContentDelta }, ct);
                    },
                    ct: ct);

                turnId = result.Turn.Id;
                suggestionsTask = result.SuggestionsTask;
                _ = ObserveBackgroundTaskAsync(result.GoalCheckTask);

                await WriteSseEventAsync(http, "turn", new
                {
                    turn = MapTurn(result.Turn),
                    budgetStatus = MapBudget(result.BudgetStatus),
                    metrics = MapMetrics(result.NarrationMetrics)
                }, ct);
            }
            catch (HttpRequestException ex)
            {
                logger.LogError(ex, "SSE submit turn failed (LLM HTTP error) for story {StoryId}.", storyId);
                await WriteSseEventAsync(http, "error", new { error = "El motor LLM local no responde. Verifica que llama-server esté activo." }, ct);
                return;
            }
            catch (OperationCanceledException)
            {
                return;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "SSE submit turn failed unexpectedly for story {StoryId}.", storyId);
                await WriteSseEventAsync(http, "error", new { error = ex.Message }, ct);
                return;
            }
            finally
            {
                storyLock.Release();
            }

            // Stream background suggestions without holding the story lock so the player can type/submit immediately
            if (suggestionsTask is not null && turnId is not null && !ct.IsCancellationRequested)
            {
                try
                {
                    var suggestions = await suggestionsTask.WaitAsync(ct);
                    if (suggestions.Count > 0 && !ct.IsCancellationRequested)
                    {
                        await WriteSseEventAsync(http, "suggestions", new { turnId, suggestions }, ct);
                    }
                }
                catch
                {
                    // Preempted or client disconnected; ignore gracefully
                }
            }
        });

        // ==========================================
        // Edit last turn narrator text
        // ==========================================
        api.MapPut("/stories/{storyId}/play/turns/last", async (
            string storyId,
            EditLastTurnRequest req,
            ChapterSessionEngine engine,
            PlaySessionManager manager,
            CancellationToken ct) =>
        {
            if (string.IsNullOrWhiteSpace(req.NarratorText))
                return Results.BadRequest(new { error = "El texto del narrador no puede quedar vacío." });

            var storyLock = manager.GetStoryLock(storyId);
            await storyLock.WaitAsync(ct);
            try
            {
                var session = await manager.GetOpenSessionAsync(storyId, ct);
                if (session is null)
                    return Results.BadRequest(new { error = "No hay ningún capítulo abierto." });

                manager.ClearReviewDraft(storyId);
                var updated = await engine.EditLastTurnAsync(session, req.NarratorText, ct);
                var budget = engine.EstimateBudgetStatus(session, string.Empty);

                return Results.Ok(new TurnActionResponse
                {
                    Turn = MapTurn(updated),
                    BudgetStatus = MapBudget(budget)
                });
            }
            catch (InvalidOperationException ex)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
            finally
            {
                storyLock.Release();
            }
        });

        // ==========================================
        // Regenerate last turn — SSE stream
        // ==========================================
        api.MapPost("/stories/{storyId}/play/turns/last/regenerate", async (
            string storyId,
            HttpContext http,
            IStoryRepository repo,
            ILocalImageStorage imageStorage,
            ChapterSessionEngine engine,
            PlaySessionManager manager,
            ILoggerFactory loggerFactory,
            CancellationToken ct) =>
        {
            var logger = loggerFactory.CreateLogger("Althes.Api.PlayEndpoints");
            PrepareSseResponse(http);
            Task<IReadOnlyList<string>>? suggestionsTask = null;
            string? turnId = null;

            var storyLock = manager.GetStoryLock(storyId);
            await storyLock.WaitAsync(ct);
            try
            {
                var session = await manager.GetOpenSessionAsync(storyId, ct);
                if (session is null)
                {
                    await WriteSseEventAsync(http, "error", new { error = "No hay ningún capítulo abierto." }, ct);
                    return;
                }

                manager.ClearReviewDraft(storyId);

                var result = await engine.RegenerateLastTurnAsync(
                    session,
                    onChunk: async chunk =>
                    {
                        if (!string.IsNullOrEmpty(chunk.ContentDelta))
                            await WriteSseEventAsync(http, "token", new { delta = chunk.ContentDelta }, ct);
                    },
                    ct: ct);

                turnId = result.Turn.Id;
                suggestionsTask = result.SuggestionsTask;

                // Clean up stale scene images generated for the discarded narration of this turn
                await DeleteTurnImagesAsync(repo, imageStorage, result.Turn.Id, ct);

                await WriteSseEventAsync(http, "turn", new
                {
                    turn = MapTurn(result.Turn),
                    budgetStatus = MapBudget(result.BudgetStatus),
                    metrics = MapMetrics(result.NarrationMetrics)
                }, ct);
            }
            catch (HttpRequestException ex)
            {
                logger.LogError(ex, "SSE regenerate turn failed (LLM HTTP error) for story {StoryId}.", storyId);
                await WriteSseEventAsync(http, "error", new { error = "El motor LLM local no responde." }, ct);
                return;
            }
            catch (OperationCanceledException)
            {
                return;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "SSE regenerate turn failed unexpectedly for story {StoryId}.", storyId);
                await WriteSseEventAsync(http, "error", new { error = ex.Message }, ct);
                return;
            }
            finally
            {
                storyLock.Release();
            }

            if (suggestionsTask is not null && turnId is not null && !ct.IsCancellationRequested)
            {
                try
                {
                    var suggestions = await suggestionsTask.WaitAsync(ct);
                    if (suggestions.Count > 0 && !ct.IsCancellationRequested)
                        await WriteSseEventAsync(http, "suggestions", new { turnId, suggestions }, ct);
                }
                catch
                {
                    // Ignore preemption
                }
            }
        });

        // ==========================================
        // Rewind chapter to a specific turn number
        // ==========================================
        api.MapPost("/stories/{storyId}/play/turns/rewind", async (
            string storyId,
            RewindTurnsRequest req,
            IStoryRepository repo,
            ILocalImageStorage imageStorage,
            ChapterSessionEngine engine,
            PlaySessionManager manager,
            CancellationToken ct) =>
        {
            var storyLock = manager.GetStoryLock(storyId);
            await storyLock.WaitAsync(ct);
            try
            {
                var session = await manager.GetOpenSessionAsync(storyId, ct);
                if (session is null)
                    return Results.BadRequest(new { error = "No hay ningún capítulo abierto." });

                var discardedTurnIds = session.ActiveTurns
                    .Where(t => t.TurnNumber > req.TargetTurnNumber)
                    .Select(t => t.Id)
                    .ToList();

                manager.ClearReviewDraft(storyId);
                int discarded = await engine.RewindToTurnAsync(session, req.TargetTurnNumber, ct);

                foreach (var discardedId in discardedTurnIds)
                    await DeleteTurnImagesAsync(repo, imageStorage, discardedId, ct);

                var budget = engine.EstimateBudgetStatus(session, string.Empty);

                return Results.Ok(new RewindTurnsResponse
                {
                    DiscardedCount = discarded,
                    Turns = session.ActiveTurns.Select(MapTurn).ToList(),
                    BudgetStatus = MapBudget(budget)
                });
            }
            catch (InvalidOperationException ex)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
            finally
            {
                storyLock.Release();
            }
        });

        // ==========================================
        // End-of-chapter review: Step 1 (Prepare & Extract) — SSE stream
        // ==========================================
        api.MapPost("/stories/{storyId}/play/chapters/close/prepare", async (
            string storyId,
            PrepareCloseChapterRequest req,
            HttpContext http,
            IStoryRepository repo,
            ChapterSessionEngine engine,
            PlaySessionManager manager,
            ILoggerFactory loggerFactory,
            CancellationToken ct) =>
        {
            var logger = loggerFactory.CreateLogger("Althes.Api.PlayEndpoints");
            PrepareSseResponse(http);

            var storyLock = manager.GetStoryLock(storyId);
            await storyLock.WaitAsync(ct);
            try
            {
                var session = await manager.GetOpenSessionAsync(storyId, ct);
                if (session is null)
                {
                    await WriteSseEventAsync(http, "error", new { error = "No hay ningún capítulo abierto para cerrar." }, ct);
                    return;
                }

                var draft = await engine.PrepareChapterCloseAsync(
                    session,
                    generateClosingScene: req.GenerateClosingScene,
                    runSemanticContradictionCheck: req.RunSemanticContradictionCheck,
                    onClosingChunk: async chunk =>
                    {
                        if (!string.IsNullOrEmpty(chunk.ContentDelta))
                            await WriteSseEventAsync(http, "token", new { delta = chunk.ContentDelta }, ct);
                    },
                    onStatus: async status =>
                    {
                        await WriteSseEventAsync(http, "status", new { message = status }, ct);
                    },
                    ct: ct);

                manager.SetReviewDraft(storyId, draft);

                var reviewDto = await BuildReviewDtoAsync(storyId, draft, repo, ct);
                await WriteSseEventAsync(http, "review", reviewDto, ct);
            }
            catch (HttpRequestException ex)
            {
                logger.LogError(ex, "SSE chapter close/prepare failed (LLM HTTP error) for story {StoryId}.", storyId);
                await WriteSseEventAsync(http, "error", new { error = "El motor LLM local no responde para extraer la memoria del capítulo." }, ct);
            }
            catch (OperationCanceledException)
            {
                // Cancelled
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "SSE chapter close/prepare failed unexpectedly for story {StoryId}.", storyId);
                await WriteSseEventAsync(http, "error", new { error = ex.Message }, ct);
            }
            finally
            {
                storyLock.Release();
            }
        });

        // ==========================================
        // Get cached pending review draft (if any)
        // ==========================================
        api.MapGet("/stories/{storyId}/play/chapters/close/review", async (
            string storyId,
            IStoryRepository repo,
            PlaySessionManager manager,
            CancellationToken ct) =>
        {
            var draft = manager.GetReviewDraft(storyId);
            if (draft is null)
                return Results.NotFound(new { error = "No hay ninguna revisión de cierre pendiente." });

            var dto = await BuildReviewDtoAsync(storyId, draft, repo, ct);
            return Results.Ok(dto);
        });

        // ==========================================
        // End-of-chapter review: Step 2 (Commit & Close)
        // ==========================================
        api.MapPost("/stories/{storyId}/play/chapters/close/commit", async (
            string storyId,
            CommitCloseChapterRequest req,
            ChapterSessionEngine engine,
            PlaySessionManager manager,
            CancellationToken ct) =>
        {
            var storyLock = manager.GetStoryLock(storyId);
            await storyLock.WaitAsync(ct);
            try
            {
                var session = await manager.GetOpenSessionAsync(storyId, ct);
                if (session is null)
                    return Results.BadRequest(new { error = "No hay ningún capítulo abierto." });

                var draft = manager.GetReviewDraft(storyId);
                if (draft is null || !string.Equals(draft.Chapter.Id, session.Chapter.Id, StringComparison.Ordinal))
                    return Results.BadRequest(new { error = "Primero debes preparar el cierre del capítulo para generar la revisión." });

                var changeDecisions = req.ChangeDecisions
                    .Select(d => new VisibleChangeDecision
                    {
                        ChangeId = d.ChangeId,
                        Decision = d.Decision,
                        EditedText = d.EditedText,
                        IsSecret = d.IsSecret
                    })
                    .ToList();

                var conflictDecisions = req.ConflictDecisions
                    .Select(d => new VisibleConflictDecision
                    {
                        ConflictId = d.ConflictId,
                        Resolution = d.Resolution,
                        ReplacementText = d.ReplacementText,
                        IsSecret = d.IsSecret
                    })
                    .ToList();

                var closeResult = await engine.CommitChapterCloseAsync(
                    session,
                    draft,
                    req.ChapterSummary,
                    changeDecisions,
                    conflictDecisions,
                    ct);

                manager.InvalidateStory(storyId);

                return Results.Ok(new CommitCloseChapterResponse
                {
                    ClosedChapter = MapSafeChapterSummary(closeResult.Chapter),
                    NextChapterNumber = closeResult.Chapter.Number + 1,
                    StorySoFarPreview = closeResult.ProcessingReport.NextChapterMemory.StorySoFarText,
                    HiddenChangeCount = closeResult.HiddenChangeCount,
                    HiddenConflictCount = closeResult.HiddenConflictCount
                });
            }
            catch (InvalidOperationException ex)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
            finally
            {
                storyLock.Release();
            }
        });

        // ==========================================
        // Reopen latest closed chapter (atomic undo)
        // ==========================================
        api.MapPost("/stories/{storyId}/play/chapters/reopen", async (
            string storyId,
            IStoryRepository repo,
            ILlmProvider llm,
            IImageGenerator imageGenerator,
            IInferenceCoordinator coordinator,
            ChapterSessionEngine engine,
            PlaySessionManager manager,
            CancellationToken ct) =>
        {
            var story = await repo.GetStoryAsync(storyId, ct);
            if (story is null)
                return Results.NotFound(new { error = "Historia no encontrada." });

            var storyLock = manager.GetStoryLock(storyId);
            await storyLock.WaitAsync(ct);
            try
            {
                var chapters = await repo.ListChaptersAsync(storyId, ct);
                if (chapters.Any(c => c.Status == ChapterStatus.Open))
                    return Results.BadRequest(new { error = "Ya hay un capítulo abierto. Ciérralo antes de reabrir el anterior." });

                manager.InvalidateStory(storyId);
                var reopened = await engine.ReopenLatestChapterAsync(storyId, manager.CreateSessionOptions(), ct);
                manager.SetSession(storyId, reopened);

                var state = await BuildPlayStateAsync(storyId, story, repo, llm, imageGenerator, coordinator, engine, manager, ct);
                return Results.Ok(state);
            }
            catch (InvalidOperationException ex)
            {
                return Results.BadRequest(new { error = ex.Message });
            }
            finally
            {
                storyLock.Release();
            }
        });

        return api;
    }

    // ==========================================
    // Helpers
    // ==========================================

    private static void PrepareSseResponse(HttpContext http)
    {
        http.Response.Headers.ContentType = "text/event-stream; charset=utf-8";
        http.Response.Headers.CacheControl = "no-cache";
        http.Response.Headers.Connection = "keep-alive";
        http.Response.Headers["X-Accel-Buffering"] = "no";
    }

    private static async Task WriteSseEventAsync(HttpContext http, string eventName, object payload, CancellationToken ct)
    {
        var json = JsonSerializer.Serialize(payload, SseJsonOpts);
        await http.Response.WriteAsync($"event: {eventName}\ndata: {json}\n\n", ct);
        await http.Response.Body.FlushAsync(ct);
    }

    private static async Task ObserveBackgroundTaskAsync(Task task)
    {
        try
        {
            await task;
        }
        catch
        {
            // Swallow background errors cleanly
        }
    }

    private static async Task DeleteTurnImagesAsync(
        IStoryRepository repo,
        ILocalImageStorage imageStorage,
        string turnId,
        CancellationToken ct)
    {
        var images = await repo.ListImagesByTurnAsync(turnId, ct);
        foreach (var img in images)
        {
            await repo.DeleteImageAsync(img.Id, ct);
            imageStorage.DeleteFile(img.FilePath);
        }
    }

    private static async Task<PlayStateDto> BuildPlayStateAsync(
        string storyId,
        Story story,
        IStoryRepository repo,
        ILlmProvider llm,
        IImageGenerator imageGenerator,
        IInferenceCoordinator coordinator,
        ChapterSessionEngine engine,
        PlaySessionManager manager,
        CancellationToken ct)
    {
        var cast = await repo.ListCastMembersAsync(storyId, includeMerged: false, ct);
        var protagonist = cast.FirstOrDefault(c => c.Role == CastRole.Protagonist);
        var chapters = await repo.ListChaptersAsync(storyId, ct);

        var openSession = await manager.GetOpenSessionAsync(storyId, ct);
        PlayChapterDetailDto? activeChapterDto = null;
        ContextBudgetDto? budgetDto = null;

        if (openSession is not null)
        {
            activeChapterDto = MapChapterDetail(openSession.Chapter, openSession.ActiveTurns);
            budgetDto = MapBudget(engine.EstimateBudgetStatus(openSession, string.Empty));
        }

        bool hasOpen = openSession is not null;
        bool hasClosed = chapters.Any(c => c.Status == ChapterStatus.Closed);
        int nextNum = chapters.Count > 0 ? chapters.Max(c => c.Number) + 1 : 1;

        bool llmReachable = false;
        try
        {
            using var pingCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            pingCts.CancelAfter(TimeSpan.FromSeconds(2));
            llmReachable = await llm.IsHealthyAsync(pingCts.Token);
        }
        catch
        {
            llmReachable = false;
        }

        bool comfyUiReachable = false;
        try
        {
            using var comfyCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            comfyCts.CancelAfter(TimeSpan.FromSeconds(2));
            comfyUiReachable = await imageGenerator.IsHealthyAsync(comfyCts.Token);
        }
        catch
        {
            comfyUiReachable = false;
        }

        var draft = manager.GetReviewDraft(storyId);
        bool hasPendingDraft = draft is not null
            && openSession is not null
            && string.Equals(draft.Chapter.Id, openSession.Chapter.Id, StringComparison.Ordinal);

        return new PlayStateDto
        {
            Story = story,
            Protagonist = protagonist,
            ActiveChapter = activeChapterDto,
            Chapters = chapters.Select(MapSafeChapterSummary).ToList(),
            BudgetStatus = budgetDto,
            CanReopenLatest = !hasOpen && hasClosed,
            NextChapterNumber = nextNum,
            LlmReachable = llmReachable,
            ComfyUiReachable = comfyUiReachable,
            CurrentWorkload = coordinator.CurrentWorkload.ToString(),
            HasPendingReviewDraft = hasPendingDraft
        };
    }

    private static async Task<ChapterCloseReviewDto> BuildReviewDtoAsync(
        string storyId,
        ChapterReviewDraft draft,
        IStoryRepository repo,
        CancellationToken ct)
    {
        var facts = await repo.ListFactsAsync(storyId, activeOnly: false, ct);
        var factsById = facts.ToDictionary(f => f.Id, StringComparer.Ordinal);
        var cast = await repo.ListCastMembersAsync(storyId, includeMerged: true, ct);
        var castById = cast.ToDictionary(c => c.Id, StringComparer.Ordinal);
        var locs = await repo.ListStoryLocationsAsync(storyId, ct);
        var locsById = locs.ToDictionary(l => l.Id, StringComparer.Ordinal);

        var visibleChanges = draft.VisiblePendingChanges
            .Select(ch => MapVisibleChange(ch, factsById, castById, locsById))
            .ToList();

        var visibleConflicts = draft.VisibleConflicts
            .Select(c =>
            {
                factsById.TryGetValue(c.ExistingFactId, out var existingFact);
                return new ReviewVisibleConflictDto
                {
                    Id = c.Id,
                    ExistingFactId = c.ExistingFactId,
                    ExistingFactText = existingFact?.Text ?? "(hecho anterior no encontrado)",
                    ProposedText = c.ProposedText,
                    ConflictReason = c.ConflictReason
                };
            })
            .ToList();

        return new ChapterCloseReviewDto
        {
            ChapterId = draft.Chapter.Id,
            ChapterNumber = draft.Chapter.Number,
            ChapterTitle = draft.Chapter.Title,
            ClosingNarrationText = draft.ClosingNarrationText,
            ChapterSummary = draft.ChapterSummary,
            VisibleChanges = visibleChanges,
            VisibleConflicts = visibleConflicts,
            HiddenChangeCount = draft.HiddenChangeCount,
            HiddenConflictCount = draft.HiddenConflictCount
        };
    }

    private static ReviewVisibleChangeDto MapVisibleChange(
        ProposedChange ch,
        Dictionary<string, Fact> factsById,
        Dictionary<string, CastMember> castById,
        Dictionary<string, StoryLocation> locsById)
    {
        switch (ch.ChangeType)
        {
            case ProposedChangeType.AddFact:
            {
                var p = JsonSerializer.Deserialize<AddFactPayload>(ch.PayloadJson, PayloadJsonOpts)!;
                return new ReviewVisibleChangeDto
                {
                    Id = ch.Id,
                    SourceTurnNumber = ch.SourceTurnNumber,
                    ChangeType = ch.ChangeType,
                    TypeLabel = "Nuevo hecho",
                    DisplayText = p.Text,
                    SupportsTextEdit = true,
                    SupportsSecretToggle = true,
                    IsSecret = p.IsSecret,
                    Category = p.Category.ToString(),
                    Importance = p.Importance.ToString()
                };
            }
            case ProposedChangeType.ReplaceFact:
            {
                var p = JsonSerializer.Deserialize<ReplaceFactPayload>(ch.PayloadJson, PayloadJsonOpts)!;
                factsById.TryGetValue(p.TargetFactId, out var oldFact);
                return new ReviewVisibleChangeDto
                {
                    Id = ch.Id,
                    SourceTurnNumber = ch.SourceTurnNumber,
                    ChangeType = ch.ChangeType,
                    TypeLabel = "Actualizar hecho",
                    DisplayText = p.NewText,
                    SecondaryText = oldFact is not null ? $"Reemplaza: {oldFact.Text}" : null,
                    SupportsTextEdit = true,
                    SupportsSecretToggle = true,
                    IsSecret = p.IsSecret,
                    Category = p.Category.ToString(),
                    Importance = p.Importance.ToString()
                };
            }
            case ProposedChangeType.AddEvent:
            {
                var p = JsonSerializer.Deserialize<AddEventPayload>(ch.PayloadJson, PayloadJsonOpts)!;
                return new ReviewVisibleChangeDto
                {
                    Id = ch.Id,
                    SourceTurnNumber = ch.SourceTurnNumber,
                    ChangeType = ch.ChangeType,
                    TypeLabel = "Evento",
                    DisplayText = p.Text,
                    SupportsTextEdit = true,
                    SupportsSecretToggle = true,
                    IsSecret = p.IsSecret,
                    Importance = p.Importance.ToString()
                };
            }
            case ProposedChangeType.IntroduceCharacter:
            {
                var p = JsonSerializer.Deserialize<IntroduceCharacterPayload>(ch.PayloadJson, PayloadJsonOpts)!;
                return new ReviewVisibleChangeDto
                {
                    Id = ch.Id,
                    SourceTurnNumber = ch.SourceTurnNumber,
                    ChangeType = ch.ChangeType,
                    TypeLabel = "Nuevo personaje",
                    DisplayText = string.IsNullOrWhiteSpace(p.ShortDescription) ? p.Name : p.ShortDescription,
                    SecondaryText = p.Name,
                    SupportsTextEdit = true,
                    SupportsSecretToggle = false,
                    IsSecret = false
                };
            }
            case ProposedChangeType.UpdateCastStatus:
            {
                var p = JsonSerializer.Deserialize<UpdateCastStatusPayload>(ch.PayloadJson, PayloadJsonOpts)!;
                castById.TryGetValue(p.CastMemberId, out var member);
                return new ReviewVisibleChangeDto
                {
                    Id = ch.Id,
                    SourceTurnNumber = ch.SourceTurnNumber,
                    ChangeType = ch.ChangeType,
                    TypeLabel = "Estado de personaje",
                    DisplayText = $"{member?.Name ?? p.CastMemberId} → {p.Status}",
                    SupportsTextEdit = false,
                    SupportsSecretToggle = false,
                    IsSecret = false
                };
            }
            case ProposedChangeType.MergeCharacters:
            {
                var p = JsonSerializer.Deserialize<MergeCharactersPayload>(ch.PayloadJson, PayloadJsonOpts)!;
                castById.TryGetValue(p.SourceCastMemberId, out var src);
                castById.TryGetValue(p.TargetCastMemberId, out var tgt);
                return new ReviewVisibleChangeDto
                {
                    Id = ch.Id,
                    SourceTurnNumber = ch.SourceTurnNumber,
                    ChangeType = ch.ChangeType,
                    TypeLabel = "Fusionar personajes",
                    DisplayText = $"{src?.Name ?? p.SourceCastMemberId} → {tgt?.Name ?? p.TargetCastMemberId}",
                    SecondaryText = p.Reason,
                    SupportsTextEdit = false,
                    SupportsSecretToggle = false,
                    IsSecret = false
                };
            }
            case ProposedChangeType.DiscoverLocation:
            {
                var p = JsonSerializer.Deserialize<DiscoverLocationPayload>(ch.PayloadJson, PayloadJsonOpts)!;
                locsById.TryGetValue(p.StoryLocationId, out var loc);
                return new ReviewVisibleChangeDto
                {
                    Id = ch.Id,
                    SourceTurnNumber = ch.SourceTurnNumber,
                    ChangeType = ch.ChangeType,
                    TypeLabel = "Lugar descubierto",
                    DisplayText = loc?.Name ?? p.StoryLocationId,
                    SupportsTextEdit = false,
                    SupportsSecretToggle = false,
                    IsSecret = false
                };
            }
            case ProposedChangeType.IntroduceLocation:
            {
                var p = JsonSerializer.Deserialize<IntroduceLocationPayload>(ch.PayloadJson, PayloadJsonOpts)!;
                return new ReviewVisibleChangeDto
                {
                    Id = ch.Id,
                    SourceTurnNumber = ch.SourceTurnNumber,
                    ChangeType = ch.ChangeType,
                    TypeLabel = "Nuevo lugar",
                    DisplayText = string.IsNullOrWhiteSpace(p.Description) ? p.Name : p.Description,
                    SecondaryText = p.Name,
                    SupportsTextEdit = true,
                    SupportsSecretToggle = false,
                    IsSecret = false
                };
            }
            default:
                return new ReviewVisibleChangeDto
                {
                    Id = ch.Id,
                    SourceTurnNumber = ch.SourceTurnNumber,
                    ChangeType = ch.ChangeType,
                    TypeLabel = ch.ChangeType.ToString(),
                    DisplayText = ch.PayloadJson,
                    SupportsTextEdit = false,
                    SupportsSecretToggle = false,
                    IsSecret = ch.IsSecret
                };
        }
    }

    private static PlayTurnDto MapTurn(Turn t) => new()
    {
        Id = t.Id,
        TurnNumber = t.TurnNumber,
        PlayerText = t.PlayerText,
        NarratorText = t.NarratorText,
        Suggestions = t.Suggestions,
        DiscardedReplyCount = t.DiscardedReplies.Count,
        CreatedAt = t.CreatedAt
    };

    private static PlayChapterDetailDto MapChapterDetail(Chapter c, IReadOnlyList<Turn> turns) => new()
    {
        Id = c.Id,
        Number = c.Number,
        Title = c.Title,
        Status = c.Status,
        OpeningSituation = c.OpeningSituation,
        Summary = c.Summary,
        Turns = turns.Select(MapTurn).ToList(),
        CreatedAt = c.CreatedAt,
        ClosedAt = c.ClosedAt
    };

    private static SafeChapterSummaryDto MapSafeChapterSummary(Chapter c) => new()
    {
        Id = c.Id,
        Number = c.Number,
        Title = c.Title,
        Status = c.Status,
        OpeningSituation = c.OpeningSituation,
        Summary = c.Summary,
        CreatedAt = c.CreatedAt,
        ClosedAt = c.ClosedAt
    };

    private static ContextBudgetDto MapBudget(ContextBudgetStatus b) => new()
    {
        EstimatedUsedTokens = b.EstimatedUsedTokens,
        ChapterTokenBudget = b.ChapterTokenBudget,
        UsageRatio = b.UsageRatio,
        IsWarning = b.IsWarning,
        IsNearLimit = b.IsNearLimit
    };

    private static TurnMetricsDto MapMetrics(LlmMetrics m)
    {
        // In llama.cpp timings, PromptTokens (prompt_n) is newly evaluated tokens and CachedPromptTokens (cache_n) is reused tokens.
        int totalPrompt = m.PromptTokens + m.CachedPromptTokens;
        int cachePct = totalPrompt > 0
            ? Math.Clamp((int)Math.Round((double)m.CachedPromptTokens / totalPrompt * 100.0), 0, 100)
            : 0;

        return new TurnMetricsDto
        {
            PromptTokens = totalPrompt,
            CachedPromptTokens = m.CachedPromptTokens,
            CompletionTokens = m.CompletionTokens,
            CacheHitPercent = cachePct,
            TimeToFirstTokenMs = (long)Math.Round(m.TimeToFirstTokenMs),
            CompletionTokensPerSecond = Math.Round(m.CompletionTokensPerSecond, 1),
            DurationMs = (long)Math.Round(m.TotalDurationMs)
        };
    }
}
