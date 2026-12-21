using System.Net;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using Althes.Api.Contracts;
using Althes.Domain;
using Althes.Inference;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Althes.Api.Tests;

public sealed class PlayApiFactory : WebApplicationFactory<Program>
{
    public string TempDbPath { get; } = Path.Combine(Path.GetTempPath(), $"althes-play-test-{Guid.NewGuid():N}.db");
    public string TempImagesRoot { get; } = Path.Combine(Path.GetTempPath(), $"althes-play-images-{Guid.NewGuid():N}");
    public string? TargetUserEditedFactId { get; set; }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((_, config) =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Althes:DatabasePath"] = TempDbPath,
                ["Althes:ImagesRootPath"] = TempImagesRoot,
                ["Althes:DefaultModel"] = "stub-play-model"
            });
        });

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<ILlmProvider>();
            services.RemoveAll<IInferenceCoordinator>();
            services.AddSingleton<ILlmProvider>(_ => new PlayStubLlmProvider(this));
            services.AddSingleton<IInferenceCoordinator>(sp =>
                new LocalInferenceCoordinator(sp.GetRequiredService<ILlmProvider>()));
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
        {
            try { if (File.Exists(TempDbPath)) File.Delete(TempDbPath); } catch { }
            try { if (File.Exists(TempDbPath + "-wal")) File.Delete(TempDbPath + "-wal"); } catch { }
            try { if (File.Exists(TempDbPath + "-shm")) File.Delete(TempDbPath + "-shm"); } catch { }
            try { if (Directory.Exists(TempImagesRoot)) Directory.Delete(TempImagesRoot, recursive: true); } catch { }
        }
    }

    private sealed class PlayStubLlmProvider(PlayApiFactory owner) : ILlmProvider
    {
        private int _streamCount;

        public string Name => "stub-play";
        public Task<bool> IsHealthyAsync(CancellationToken ct = default) => Task.FromResult(true);

        public Task<LlmChatResponse> CompleteAsync(LlmChatRequest request, CancellationToken ct = default)
        {
            var schemaName = request.JsonSchemaName ?? string.Empty;

            if (schemaName.Contains("suggestion", StringComparison.OrdinalIgnoreCase))
            {
                return Task.FromResult(new LlmChatResponse
                {
                    Content = """{ "suggestions": ["Examinar el farol oxidado", "Preguntar a la capitana por el cuaderno", "Volver al muelle sur"] }""",
                    FinishReason = "stop",
                    Metrics = new LlmMetrics { PromptTokens = 30, CompletionTokens = 20 }
                });
            }

            if (schemaName.Contains("contradiction", StringComparison.OrdinalIgnoreCase))
            {
                return Task.FromResult(new LlmChatResponse
                {
                    Content = """{ "contradictions": [] }""",
                    FinishReason = "stop",
                    Metrics = new LlmMetrics { PromptTokens = 25, CompletionTokens = 10 }
                });
            }

            // Chapter extraction payload matching ExtractionSchemas.ChapterExtractionJsonSchema
            var replaceBlock = owner.TargetUserEditedFactId is not null
                ? $$"""
                  ,
                  {
                    "action": "replace_fact",
                    "targetFactId": "{{owner.TargetUserEditedFactId}}",
                    "text": "El faro del espigón fue apagado la noche del martes.",
                    "category": "state",
                    "importance": "high",
                    "isSecret": false,
                    "sourceTurn": 1,
                    "subjectIds": []
                  }
                  """
                : string.Empty;

            var extractionJson = $$"""
                {
                  "chapterSummary": "Elena inspeccionó el muelle brumoso y halló una pista en el farol.",
                  "castUpdates": [],
                  "locationUpdates": [],
                  "events": [
                    {
                      "text": "Elena recorrió el muelle al amanecer.",
                      "importance": "medium",
                      "isSecret": false,
                      "sourceTurn": 1,
                      "subjectIds": []
                    }
                  ],
                  "factChanges": [
                    {
                      "action": "add_fact",
                      "text": "Elena encontró una medalla de latón junto al embarcadero.",
                      "category": "possession",
                      "importance": "medium",
                      "isSecret": false,
                      "sourceTurn": 1,
                      "subjectIds": []
                    },
                    {
                      "action": "add_fact",
                      "text": "SECRETO: El farero esconde el libro original bajo las tablas.",
                      "category": "secret",
                      "importance": "high",
                      "isSecret": true,
                      "sourceTurn": 1,
                      "subjectIds": []
                    }
                    {{replaceBlock}}
                  ],
                  "goalUpdates": []
                }
                """;

            return Task.FromResult(new LlmChatResponse
            {
                Content = extractionJson,
                FinishReason = "stop",
                Metrics = new LlmMetrics { PromptTokens = 120, CompletionTokens = 95 }
            });
        }

        public async IAsyncEnumerable<LlmStreamChunk> StreamAsync(LlmChatRequest request, [EnumeratorCancellation] CancellationToken ct = default)
        {
            int n = Interlocked.Increment(ref _streamCount);
            yield return new LlmStreamChunk { ContentDelta = $"Escena #{n}: ", IsDone = false };
            await Task.Yield();
            yield return new LlmStreamChunk
            {
                ContentDelta = "La niebla salina envuelve el muelle mientras las boyas tintinean.",
                IsDone = true,
                Metrics = new LlmMetrics { PromptTokens = 180, CachedPromptTokens = 150, CompletionTokens = 22, TotalDurationMs = 45 }
            };
        }

        public Task UnloadAsync(string? model = null, CancellationToken ct = default) => Task.CompletedTask;
    }
}

public sealed class PlayEndpointsTests : IClassFixture<PlayApiFactory>
{
    private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly PlayApiFactory _factory;
    private readonly HttpClient _client;

    public PlayEndpointsTests(PlayApiFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task FullChapterLifecycle_StreamEditRegenerateRewindReviewCommitAndReopen_WorksEndToEnd()
    {
        // 1. Seed protagonist + story + user-edited fact (to trigger deterministic visible conflict on close)
        var protResp = await _client.PostAsJsonAsync("/api/v1/characters", new CharacterUpsertRequest
        {
            Name = "Elena",
            IsProtagonist = true,
            ShortDescription = "Cartógrafa naval"
        });
        protResp.EnsureSuccessStatusCode();
        var prot = await protResp.Content.ReadFromJsonAsync<CharacterDto>(JsonOpts);

        var storyResp = await _client.PostAsJsonAsync("/api/v1/stories", new StoryCreateRequest
        {
            Title = "Crónica del Faro",
            Premise = "Un faro apagado esconde un misterio en la ría.",
            Tone = "Misterio marítimo",
            Language = "es",
            ProtagonistCharacterId = prot!.Id,
            InitialGoals = [new InitialGoalInput { Text = "Objetivo secreto del narrador", Status = GoalStatus.Active }]
        });
        storyResp.EnsureSuccessStatusCode();
        var story = await storyResp.Content.ReadFromJsonAsync<Story>(JsonOpts);

        var factResp = await _client.PostAsJsonAsync($"/api/v1/stories/{story!.Id}/facts", new FactCreateRequest
        {
            Text = "El faro del espigón sigue encendido cada noche.",
            Category = FactCategory.State,
            Importance = Importance.High,
            IsPinned = true,
            IsSecret = false
        });
        factResp.EnsureSuccessStatusCode();
        var userFact = await factResp.Content.ReadFromJsonAsync<Fact>(JsonOpts);
        _factory.TargetUserEditedFactId = userFact!.Id;

        // 2. Initial play state has no open chapter and no spoilers
        var initialStateRaw = await _client.GetStringAsync($"/api/v1/stories/{story.Id}/play");
        Assert.DoesNotContain("Objetivo secreto del narrador", initialStateRaw);
        var initialState = JsonSerializer.Deserialize<PlayStateDto>(initialStateRaw, JsonOpts)!;
        Assert.Null(initialState.ActiveChapter);
        Assert.Equal(1, initialState.NextChapterNumber);
        Assert.False(initialState.CanReopenLatest);

        // 3. Open Chapter 1 with streamed opening scene
        var openEvents = await PostSseAsync($"/api/v1/stories/{story.Id}/play/chapters/open", new OpenChapterRequest
        {
            Title = "Niebla en el espigón",
            GenerateOpeningScene = true
        });
        Assert.Contains(openEvents, e => e.Event == "token");
        var openStateEvent = openEvents.Last(e => e.Event == "state");
        var openState = JsonSerializer.Deserialize<PlayStateDto>(openStateEvent.Data, JsonOpts)!;
        Assert.NotNull(openState.ActiveChapter);
        Assert.Single(openState.ActiveChapter!.Turns);
        Assert.Equal(0, openState.ActiveChapter.Turns[0].TurnNumber);

        // 4. Submit Turn 1 via SSE — receives tokens, turn, and async suggestions
        var turn1Events = await PostSseAsync($"/api/v1/stories/{story.Id}/play/turns/stream", new SubmitTurnRequest
        {
            PlayerText = "Camino hacia el farol del muelle."
        });
        Assert.Contains(turn1Events, e => e.Event == "token");
        Assert.Contains(turn1Events, e => e.Event == "turn");
        var sugEvent = turn1Events.FirstOrDefault(e => e.Event == "suggestions");
        Assert.NotNull(sugEvent);
        Assert.Contains("Examinar el farol oxidado", sugEvent.Data);

        // 5. Submit Turn 2, edit it, regenerate it, then rewind to Turn 1
        var turn2Events = await PostSseAsync($"/api/v1/stories/{story.Id}/play/turns/stream", new SubmitTurnRequest
        {
            PlayerText = "Llamo a la puerta de la caseta."
        });
        Assert.Contains(turn2Events, e => e.Event == "turn");

        var editResp = await _client.PutAsJsonAsync($"/api/v1/stories/{story.Id}/play/turns/last", new EditLastTurnRequest
        {
            NarratorText = "Texto editado manualmente por el jugador."
        });
        editResp.EnsureSuccessStatusCode();
        var editBody = await editResp.Content.ReadFromJsonAsync<TurnActionResponse>(JsonOpts);
        Assert.Equal("Texto editado manualmente por el jugador.", editBody!.Turn.NarratorText);
        Assert.Equal(1, editBody.Turn.DiscardedReplyCount);

        var regenEvents = await PostSseAsync($"/api/v1/stories/{story.Id}/play/turns/last/regenerate", new { });
        Assert.Contains(regenEvents, e => e.Event == "token");
        Assert.Contains(regenEvents, e => e.Event == "turn");

        var rewindResp = await _client.PostAsJsonAsync($"/api/v1/stories/{story.Id}/play/turns/rewind", new RewindTurnsRequest
        {
            TargetTurnNumber = 1
        });
        rewindResp.EnsureSuccessStatusCode();
        var rewindBody = await rewindResp.Content.ReadFromJsonAsync<RewindTurnsResponse>(JsonOpts);
        Assert.Equal(1, rewindBody!.DiscardedCount);
        Assert.Equal(2, rewindBody.Turns.Count); // Turn 0 + Turn 1

        // 6. Prepare chapter close review — verify spoiler isolation + visible conflict detection
        var prepareEvents = await PostSseAsync($"/api/v1/stories/{story.Id}/play/chapters/close/prepare", new PrepareCloseChapterRequest
        {
            GenerateClosingScene = false,
            RunSemanticContradictionCheck = true
        });
        var reviewEvent = prepareEvents.Last(e => e.Event == "review");
        Assert.DoesNotContain("SECRETO: El farero esconde", reviewEvent.Data);

        var review = JsonSerializer.Deserialize<ChapterCloseReviewDto>(reviewEvent.Data, JsonOpts)!;
        Assert.Equal(1, review.HiddenChangeCount);
        Assert.Equal(2, review.VisibleChanges.Count); // 1 visible AddFact + 1 visible AddEvent
        Assert.Single(review.VisibleConflicts);

        // 7. Attempting to commit without resolving visible conflict fails with 400
        var badCommit = await _client.PostAsJsonAsync($"/api/v1/stories/{story.Id}/play/chapters/close/commit", new CommitCloseChapterRequest
        {
            ChapterSummary = review.ChapterSummary
        });
        Assert.Equal(HttpStatusCode.BadRequest, badCommit.StatusCode);

        // 8. Commit with conflict resolved via AcceptProposed + edit visible fact & toggle isSecret
        var visibleFactChange = review.VisibleChanges.First(c => c.ChangeType == ProposedChangeType.AddFact);
        var visibleConflict = review.VisibleConflicts[0];

        var commitResp = await _client.PostAsJsonAsync($"/api/v1/stories/{story.Id}/play/chapters/close/commit", new CommitCloseChapterRequest
        {
            ChapterSummary = "Resumen editado del capítulo 1.",
            ChangeDecisions =
            [
                new ReviewChangeDecisionRequest
                {
                    ChangeId = visibleFactChange.Id,
                    Decision = ReviewStatus.Edited,
                    EditedText = "Elena guardó una medalla de latón grabada.",
                    IsSecret = true
                }
            ],
            ConflictDecisions =
            [
                new ReviewConflictDecisionRequest
                {
                    ConflictId = visibleConflict.Id,
                    Resolution = ConflictResolutionStatus.AcceptProposed,
                    ReplacementText = "El faro del espigón lleva apagado desde el martes."
                }
            ]
        });
        commitResp.EnsureSuccessStatusCode();
        var commitBody = await commitResp.Content.ReadFromJsonAsync<CommitCloseChapterResponse>(JsonOpts);
        Assert.Equal(ChapterStatus.Closed, commitBody!.ClosedChapter.Status);
        Assert.Equal("Resumen editado del capítulo 1.", commitBody.ClosedChapter.Summary);
        Assert.Equal(2, commitBody.NextChapterNumber);

        // Verify state in Manage Story: old fact is Replaced, new fact is Active, edited fact is Secret, hidden secret applied
        var manageAfterClose = await _client.GetFromJsonAsync<StoryManageDto>($"/api/v1/stories/{story.Id}/manage", JsonOpts);
        Assert.Contains(manageAfterClose!.Facts, f => f.Id == userFact.Id && f.Status == FactStatus.Replaced);
        Assert.Contains(manageAfterClose.Facts, f => f.Text == "El faro del espigón lleva apagado desde el martes." && f.Status == FactStatus.Active);
        Assert.Contains(manageAfterClose.Facts, f => f.Text == "Elena guardó una medalla de latón grabada." && f.IsSecret);
        Assert.Contains(manageAfterClose.Facts, f => f.Text.Contains("El farero esconde") && f.IsSecret);

        // 9. Reopen latest closed chapter — verify atomic rollback of ALL changes including conflict replacement
        var reopenResp = await _client.PostAsync($"/api/v1/stories/{story.Id}/play/chapters/reopen", null);
        reopenResp.EnsureSuccessStatusCode();
        var reopenedState = await reopenResp.Content.ReadFromJsonAsync<PlayStateDto>(JsonOpts);
        Assert.NotNull(reopenedState!.ActiveChapter);
        Assert.Equal(ChapterStatus.Open, reopenedState.ActiveChapter!.Status);

        var manageAfterReopen = await _client.GetFromJsonAsync<StoryManageDto>($"/api/v1/stories/{story.Id}/manage", JsonOpts);
        Assert.Contains(manageAfterReopen!.Facts, f => f.Id == userFact.Id && f.Status == FactStatus.Active);
        Assert.DoesNotContain(manageAfterReopen.Facts, f => f.Text == "El faro del espigón lleva apagado desde el martes.");
        Assert.DoesNotContain(manageAfterReopen.Facts, f => f.Text == "Elena guardó una medalla de latón grabada.");
        Assert.DoesNotContain(manageAfterReopen.Facts, f => f.Text.Contains("El farero esconde"));
    }

    private sealed record SseEvent(string Event, string Data);

    private async Task<List<SseEvent>> PostSseAsync(string url, object body)
    {
        using var req = new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = JsonContent.Create(body, options: JsonOpts)
        };
        using var resp = await _client.SendAsync(req, HttpCompletionOption.ResponseHeadersRead);
        resp.EnsureSuccessStatusCode();

        var events = new List<SseEvent>();
        await using var stream = await resp.Content.ReadAsStreamAsync();
        using var reader = new StreamReader(stream);

        string? currentEvent = null;
        string? line;
        while ((line = await reader.ReadLineAsync()) is not null)
        {
            if (line.StartsWith("event: ", StringComparison.Ordinal))
            {
                currentEvent = line["event: ".Length..].Trim();
            }
            else if (line.StartsWith("data: ", StringComparison.Ordinal) && currentEvent is not null)
            {
                events.Add(new SseEvent(currentEvent, line["data: ".Length..]));
                currentEvent = null;
            }
        }

        return events;
    }
}
