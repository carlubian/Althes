using System.Runtime.CompilerServices;
using Althes.Domain;
using Althes.Inference;
using Althes.Persistence;
using Althes.Session;
using Microsoft.Data.Sqlite;

namespace Althes.Session.Tests;

public sealed class SessionEngineTests : IAsyncLifetime
{
    private readonly string _dbPath = Path.Combine(Path.GetTempPath(), $"althes-session-test-{Guid.NewGuid():N}.db");
    private SqliteStoryRepository _repo = null!;

    public async Task InitializeAsync()
    {
        var connStr = $"Data Source={_dbPath}";
        var init = new SqliteDatabaseInitializer(connStr);
        await init.InitializeAsync();
        _repo = new SqliteStoryRepository(connStr);
    }

    public Task DisposeAsync()
    {
        SqliteConnection.ClearAllPools();
        if (File.Exists(_dbPath))
        {
            try { File.Delete(_dbPath); } catch { /* ignore temp cleanup races */ }
        }
        return Task.CompletedTask;
    }

    private async Task<string> SeedSampleStoryAsync()
    {
        const string storyId = "story-1";
        await _repo.SaveStoryAsync(new Story
        {
            Id = storyId,
            Title = "El Cuaderno Sumergido",
            Premise = "Una investigación portuaria llena de secretos.",
            Tone = "Noir marítimo",
            Language = "es"
        });

        await _repo.SaveStoryLocationAsync(new StoryLocation
        {
            Id = "loc-pier",
            StoryId = storyId,
            Name = "Muelle 4",
            Description = "Un embarcadero envuelto en niebla.",
            Discovered = true
        });

        await _repo.SaveStoryLocationAsync(new StoryLocation
        {
            Id = "loc-vault",
            StoryId = storyId,
            Name = "Cámara Oculta del Faro",
            Description = "Lugar secreto no descubierto todavía.",
            Discovered = false
        });

        await _repo.SaveCastMemberAsync(new CastMember
        {
            Id = "c-protag",
            StoryId = storyId,
            Name = "Elena Vance",
            Role = CastRole.Protagonist,
            Status = CastStatus.Present,
            CurrentLocationId = "loc-pier",
            ShortDescription = "Inspectora portuaria retirada."
        });

        await _repo.SaveCastMemberAsync(new CastMember
        {
            Id = "c-mara",
            StoryId = storyId,
            Name = "Mara Solis",
            Role = CastRole.Npc,
            Status = CastStatus.Present,
            CurrentLocationId = "loc-pier",
            ShortDescription = "Archivista del muelle."
        });

        await _repo.SaveCastMemberAsync(new CastMember
        {
            Id = "c-krol",
            StoryId = storyId,
            Name = "Bram Krol",
            Role = CastRole.Npc,
            Status = CastStatus.Absent,
            ShortDescription = "Contrabandista reservado."
        });

        await _repo.SaveFactAsync(new Fact
        {
            Id = "f-vis-1",
            StoryId = storyId,
            Text = "Elena tiene la llave de latón del muelle.",
            Category = FactCategory.Possession,
            Importance = Importance.High,
            IsSecret = false,
            Subjects = [new FactSubject(SubjectKind.CastMember, "c-protag")]
        });

        await _repo.SaveFactAsync(new Fact
        {
            Id = "f-sec-1",
            StoryId = storyId,
            Text = "SECRETO_TRAICION: Mara falsificó el registro de aduanas en secreto.",
            Category = FactCategory.Secret,
            Importance = Importance.High,
            IsSecret = true,
            Subjects = [new FactSubject(SubjectKind.CastMember, "c-mara")]
        });

        await _repo.SaveFactAsync(new Fact
        {
            Id = "f-krol-1",
            StoryId = storyId,
            Text = "Bram Krol esconde un sello de plomo en su barcaza.",
            Category = FactCategory.Possession,
            Importance = Importance.Low,
            IsSecret = false,
            Subjects = [new FactSubject(SubjectKind.CastMember, "c-krol")]
        });

        await _repo.SaveGoalAsync(new Goal
        {
            Id = "g-1",
            StoryId = storyId,
            Level = GoalLevel.Chapter,
            Text = "OBJETIVO_CUADERNO: Que Elena descubra el cuaderno alterado.",
            Status = GoalStatus.Active
        });

        await _repo.SaveGoalAsync(new Goal
        {
            Id = "g-2",
            StoryId = storyId,
            Level = GoalLevel.Chapter,
            Text = "OBJETIVO_POSPUESTO: Confrontar a Krol en el astillero.",
            Status = GoalStatus.Postponed,
            PostponeReason = "Elena siguió otra pista.",
            ResumeHint = "Hacer aparecer un cargamento de Krol.",
            PostponedAtChapter = 1
        });

        return storyId;
    }

    [Fact]
    public async Task PromptBuilder_ExcludesSecretsGoalsAndUndiscoveredLocations_FromPart1AndSuggestions()
    {
        var storyId = await SeedSampleStoryAsync();
        var mockLlm = new MockLlmProvider();
        await using var coordinator = new LocalInferenceCoordinator(mockLlm);
        var engine = new ChapterSessionEngine(_repo, coordinator);

        var session = await engine.OpenOrResumeChapterAsync(
            storyId,
            new SessionOptions { Model = "mock", EnableSuggestions = true, EnableGoalChecks = false });

        // Part 1 must never contain secrets, goals, or undiscovered locations
        Assert.Contains("Elena tiene la llave de latón del muelle.", session.FixedSystemPrefix);
        Assert.DoesNotContain("SECRETO_TRAICION", session.FixedSystemPrefix);
        Assert.DoesNotContain("OBJETIVO_CUADERNO", session.FixedSystemPrefix);
        Assert.DoesNotContain("OBJETIVO_POSPUESTO", session.FixedSystemPrefix);
        Assert.DoesNotContain("Cámara Oculta del Faro", session.FixedSystemPrefix);

        var turnResult = await engine.SubmitTurnAsync(session, "Examino los amarres del Muelle 4.");
        var suggestions = await turnResult.SuggestionsTask;
        Assert.Equal(3, suggestions.Count);

        // Narration call (first request) has Part 3 with secrets & goals
        var narrationReq = mockLlm.RecordedRequests[0];
        Assert.Contains("SECRETO_TRAICION", narrationReq.Messages[^1].Content);
        Assert.Contains("OBJETIVO_CUADERNO", narrationReq.Messages[^1].Content);

        // Suggestion call (second request) must have ZERO secrets and ZERO goals anywhere
        var suggestionReq = mockLlm.RecordedRequests[1];
        var fullSuggestionPrompt = string.Join("\n", suggestionReq.Messages.Select(m => m.Content));
        Assert.DoesNotContain("SECRETO_TRAICION", fullSuggestionPrompt);
        Assert.DoesNotContain("OBJETIVO_CUADERNO", fullSuggestionPrompt);
        Assert.DoesNotContain("OBJETIVO_POSPUESTO", fullSuggestionPrompt);
        Assert.DoesNotContain(ChapterPromptBuilder.PrivateNoteHeaderEs, fullSuggestionPrompt);
    }

    [Fact]
    public async Task PromptBuilder_MaintainsExactPrefixInvariance_AcrossTurnsAndSuggestions()
    {
        var storyId = await SeedSampleStoryAsync();
        var mockLlm = new MockLlmProvider();
        await using var coordinator = new LocalInferenceCoordinator(mockLlm);
        var engine = new ChapterSessionEngine(_repo, coordinator);

        var session = await engine.OpenOrResumeChapterAsync(
            storyId,
            new SessionOptions { Model = "mock", EnableSuggestions = true, EnableGoalChecks = false });

        var t1 = await engine.SubmitTurnAsync(session, "Saludo a Mara.");
        await t1.SuggestionsTask;

        var t2 = await engine.SubmitTurnAsync(session, "Pregunto por el barco de medianoche.");
        await t2.SuggestionsTask;

        var narration1 = mockLlm.RecordedRequests[0];
        var suggestion1 = mockLlm.RecordedRequests[1];
        var narration2 = mockLlm.RecordedRequests[2];

        // System message (Part 1) is byte-for-byte identical across all calls
        Assert.Equal(narration1.Messages[0].Content, suggestion1.Messages[0].Content);
        Assert.Equal(narration1.Messages[0].Content, narration2.Messages[0].Content);

        // Turn 1 conversation messages in suggestion1 and narration2 are byte-for-byte identical
        // and do NOT contain the private note from turn 1
        Assert.Equal("Saludo a Mara.", suggestion1.Messages[1].Content);
        Assert.Equal("Saludo a Mara.", narration2.Messages[1].Content);
        Assert.Equal(suggestion1.Messages[2].Content, narration2.Messages[2].Content);
        Assert.DoesNotContain(ChapterPromptBuilder.PrivateNoteHeaderEs, narration2.Messages[1].Content);
    }

    [Fact]
    public async Task SessionEngine_MidChapterUnexpectedEntity_InjectsIntoPart3WithoutAlteringPart1()
    {
        var storyId = await SeedSampleStoryAsync();
        var mockLlm = new MockLlmProvider();
        await using var coordinator = new LocalInferenceCoordinator(mockLlm);
        var engine = new ChapterSessionEngine(_repo, coordinator);

        // Make f-krol-1 excluded from initial selection by adding a tiny budget or checking absent entity:
        // Wait: MemorySelector selects f-krol-1 if budget has room. Let's add a brand-new fact after opening the chapter!
        var session = await engine.OpenOrResumeChapterAsync(
            storyId,
            new SessionOptions { Model = "mock", EnableSuggestions = false, EnableGoalChecks = false });

        await _repo.SaveFactAsync(new Fact
        {
            Id = "f-krol-mid",
            StoryId = storyId,
            Text = "HECHO_MID_CHAPTER: Krol perdió dos dedos en el incendio del astillero.",
            Category = FactCategory.Trait,
            Importance = Importance.High,
            IsSecret = false,
            Subjects = [new FactSubject(SubjectKind.CastMember, "c-krol")]
        });

        var prefixBefore = session.FixedSystemPrefix;
        var res = await engine.SubmitTurnAsync(session, "Pregunto si alguien ha visto a Bram Krol por aquí.");

        Assert.Equal(prefixBefore, session.FixedSystemPrefix);
        Assert.True(res.DynamicFactsInjectedCount >= 1);
        Assert.Contains("HECHO_MID_CHAPTER", mockLlm.RecordedRequests[0].Messages[^1].Content);
        Assert.DoesNotContain("HECHO_MID_CHAPTER", mockLlm.RecordedRequests[0].Messages[0].Content);
    }

    [Fact]
    public async Task InferenceCoordinator_ForegroundPreemptsBackground_AndImageLeaseUnloadsText()
    {
        var slowBgStarted = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var bgWasCancelled = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);

        var mockLlm = new MockLlmProvider
        {
            OnCompleteAsync = async (req, ct) =>
            {
                if (req.JsonSchemaName == "slow_bg")
                {
                    slowBgStarted.TrySetResult();
                    try
                    {
                        await Task.Delay(TimeSpan.FromSeconds(10), ct);
                        bgWasCancelled.TrySetResult(false);
                    }
                    catch (OperationCanceledException)
                    {
                        bgWasCancelled.TrySetResult(true);
                        throw;
                    }
                }
                return new LlmChatResponse { Content = "ok", Metrics = new LlmMetrics() };
            }
        };

        await using var coordinator = new LocalInferenceCoordinator(mockLlm);

        // Start a slow background call
        var bgTask = coordinator.CompleteTextAsync(
            new LlmChatRequest { Model = "qwen4", Messages = [new(LlmRole.User, "bg")], JsonSchemaName = "slow_bg" },
            InferencePriority.Background);

        await slowBgStarted.Task.WaitAsync(TimeSpan.FromSeconds(2));

        // Foreground call must immediately cancel the background call and succeed
        var fgResp = await coordinator.CompleteTextAsync(
            new LlmChatRequest { Model = "qwen4", Messages = [new(LlmRole.User, "fg")] },
            InferencePriority.Foreground);

        Assert.Equal("ok", fgResp.Content);
        Assert.True(await bgWasCancelled.Task.WaitAsync(TimeSpan.FromSeconds(2)));
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => bgTask);

        // M2 hook: acquiring Image workload unloads active text model and tracks workload kind
        Assert.Equal("qwen4", coordinator.ActiveTextModel);
        await using (await coordinator.AcquireExclusiveWorkloadAsync(InferenceWorkloadKind.Image))
        {
            Assert.Equal(InferenceWorkloadKind.Image, coordinator.CurrentWorkload);
            Assert.Contains("qwen4", mockLlm.UnloadedModels);
            Assert.Null(coordinator.ActiveTextModel);
        }
        Assert.Equal(InferenceWorkloadKind.Idle, coordinator.CurrentWorkload);
    }

    [Fact]
    public async Task SessionEngine_EditRegenerateAndRewind_PreserveHistoryOnDisk()
    {
        var storyId = await SeedSampleStoryAsync();
        var mockLlm = new MockLlmProvider();
        await using var coordinator = new LocalInferenceCoordinator(mockLlm);
        var engine = new ChapterSessionEngine(_repo, coordinator);

        var session = await engine.OpenOrResumeChapterAsync(
            storyId,
            new SessionOptions { Model = "mock", EnableSuggestions = false, EnableGoalChecks = false });

        var r1 = await engine.SubmitTurnAsync(session, "Turno 1");
        var r2 = await engine.SubmitTurnAsync(session, "Turno 2");
        var r3 = await engine.SubmitTurnAsync(session, "Turno 3");

        // Edit last turn
        var edited = await engine.EditLastTurnAsync(session, "Respuesta editada manualmente.");
        Assert.Equal("Respuesta editada manualmente.", edited.NarratorText);
        Assert.Single(edited.DiscardedReplies);
        Assert.Equal(r3.Turn.NarratorText, edited.DiscardedReplies[0]);

        // Regenerate last turn
        var regen = await engine.RegenerateLastTurnAsync(session);
        Assert.Equal(2, regen.Turn.DiscardedReplies.Count);
        Assert.Equal("Respuesta editada manualmente.", regen.Turn.DiscardedReplies[1]);

        // Rewind to turn 1
        int discardedCount = await engine.RewindToTurnAsync(session, targetTurnNumber: 1);
        Assert.Equal(2, discardedCount);
        Assert.Single(session.ActiveTurns);
        Assert.Equal(1, session.ActiveTurns[0].TurnNumber);

        // All 3 turns still exist on disk (2 marked IsDiscarded = true)
        var allOnDisk = await _repo.ListTurnsAsync(session.Chapter.Id, includeDiscarded: true);
        Assert.Equal(3, allOnDisk.Count);
        Assert.Equal(2, allOnDisk.Count(t => t.IsDiscarded));
    }

    [Fact]
    public async Task SessionEngine_PeriodicGoalCheck_UpdatesGoalsAndPrivateNote()
    {
        var storyId = await SeedSampleStoryAsync();
        var mockLlm = new MockLlmProvider
        {
            GoalCheckResponseJson = """
                {
                  "updates": [
                    {
                      "goalId": "g-1",
                      "action": "postpone",
                      "reason": "Elena decidió abandonar el muelle hacia la taberna.",
                      "resumeHint": "Un marinero menciona el cuaderno en la taberna.",
                      "replacementGoalText": null
                    }
                  ]
                }
                """
        };

        await using var coordinator = new LocalInferenceCoordinator(mockLlm);
        var engine = new ChapterSessionEngine(_repo, coordinator);

        var session = await engine.OpenOrResumeChapterAsync(
            storyId,
            new SessionOptions
            {
                Model = "mock",
                EnableSuggestions = false,
                EnableGoalChecks = true,
                GoalCheckCadenceTurns = 2
            });

        var t1 = await engine.SubmitTurnAsync(session, "Paso de largo del muelle.");
        Assert.Null(await t1.GoalCheckTask);

        var t2 = await engine.SubmitTurnAsync(session, "Me marcho a la taberna del sur.");
        var check = await t2.GoalCheckTask;
        Assert.NotNull(check);
        Assert.Single(check!.Updates);
        Assert.Equal("postpone", check.Updates[0].Action);

        // Goal in DB is now Postponed
        var g1 = await _repo.GetGoalAsync("g-1");
        Assert.Equal(GoalStatus.Postponed, g1!.Status);
        Assert.Equal("Un marinero menciona el cuaderno en la taberna.", g1.ResumeHint);

        // Turn 3 private note reflects postponed status
        await engine.SubmitTurnAsync(session, "Pido un café en la barra.");
        var turn3NarrationReq = mockLlm.RecordedRequests[^1];
        Assert.Contains("Pospuesto:", turn3NarrationReq.Messages[^1].Content);
    }

    [Fact]
    public void NarrationTextSanitizer_TrimsIncompleteSentence_OnlyWhenFinishReasonIsLength()
    {
        const string truncated =
            "El pasillo metálico vibraba con un zumbido constante. Sara ajustó el paso mientras contaba las puertas numeradas del módulo E. " +
            "Al llegar a la esquina, el reloj del brazalete marcaba diecise";

        var trimmed = NarrationTextSanitizer.TrimIncompleteEnding(truncated, "length");
        Assert.EndsWith("módulo E.", trimmed);
        Assert.DoesNotContain("diecise", trimmed);

        // When finish_reason is "stop", do not trim even if ending lacks punctuation
        var untouched = NarrationTextSanitizer.TrimIncompleteEnding(truncated, "stop");
        Assert.Equal(truncated, untouched);

        // Already complete sentence on length boundary stays intact
        const string complete = "La puerta se cerró con un clic metálico. Nadie respondió al otro lado.";
        Assert.Equal(complete, NarrationTextSanitizer.TrimIncompleteEnding(complete, "length"));
    }

    [Fact]
    public void PromptBuilder_UndiscoveredLocations_IncludedInPrivateNoteOnly()
    {
        var builder = new ChapterPromptBuilder();
        var story = new Story { Id = "s-loc", Title = "Solaria", Language = "es" };
        var discovered = new StoryLocation
        {
            Id = "loc-1",
            StoryId = "s-loc",
            Name = "Academia de Las Banderas",
            Description = "Universidad militar de la Flota.",
            Discovered = true
        };
        var undiscovered = new StoryLocation
        {
            Id = "loc-2",
            StoryId = "s-loc",
            Name = "Titán",
            Description = "Satélite de Saturno, capital de la Guardia Amarilla.",
            Discovered = false
        };

        var emptyMem = new MemorySelection
        {
            StoryId = "s-loc",
            StorySoFarText = "",
            PreviousChapterSummary = "",
            CurrentSituationText = "",
            VisibleFacts = [],
            SecretFacts = [],
            PrivateGoals = [],
            TokenUsage = new TokenUsageBreakdown()
        };

        var fixedPrefix = builder.BuildFixedChapterPrefix(story, 1, "Cap 1", "", [], [discovered, undiscovered], emptyMem);
        Assert.Contains("Academia de Las Banderas", fixedPrefix);
        Assert.DoesNotContain("Titán", fixedPrefix);

        var privateNote = builder.BuildPrivateNote("es", 1, [], [], [], undiscoveredLocations: [undiscovered]);
        Assert.Contains("Titán", privateNote);
        Assert.Contains("Guardia Amarilla", privateNote);
    }

    [Fact]
    public void PromptBuilder_NotIntroducedCast_IncludedInPrivateNoteOnly()
    {
        var builder = new ChapterPromptBuilder();
        var story = new Story { Id = "s-cast", Title = "Solaria", Language = "es" };
        var protagonist = new CastMember
        {
            Id = "c-sara",
            StoryId = "s-cast",
            Name = "Sara Berrio",
            Role = CastRole.Protagonist,
            Status = CastStatus.Present,
            ShortDescription = "Heredera de una Antigua Familia."
        };
        var presentNpc = new CastMember
        {
            Id = "c-marta",
            StoryId = "s-cast",
            Name = "Marta Apellániz",
            Role = CastRole.Npc,
            Status = CastStatus.Present,
            ShortDescription = "Cadete becaria de Io."
        };
        var notIntroducedNpc = new CastMember
        {
            Id = "c-ana",
            StoryId = "s-cast",
            Name = "Ana Miranda",
            Role = CastRole.Npc,
            Status = CastStatus.NotIntroduced,
            ShortDescription = "Cadete de primer año de la Luna, rama Armada Imperial.",
            Personality = "Amable y educada.",
            PhysicalAppearance = "Pelo largo oscuro y uniforme azul y dorado."
        };

        var emptyMem = new MemorySelection
        {
            StoryId = "s-cast",
            StorySoFarText = "",
            PreviousChapterSummary = "",
            CurrentSituationText = "",
            VisibleFacts = [],
            SecretFacts = [],
            PrivateGoals = [],
            TokenUsage = new TokenUsageBreakdown()
        };

        var allCast = new[] { protagonist, presentNpc, notIntroducedNpc };
        var fixedPrefix = builder.BuildFixedChapterPrefix(story, 1, "Cap 1", "", allCast, [], emptyMem);
        Assert.Contains("Sara Berrio", fixedPrefix);
        Assert.Contains("Marta Apellániz", fixedPrefix);
        Assert.DoesNotContain("Ana Miranda", fixedPrefix);

        var privateNote = builder.BuildPrivateNote("es", 1, [], [], [], notIntroducedCast: allCast);
        Assert.Contains("Ana Miranda", privateNote);
        Assert.Contains("Armada Imperial", privateNote);
        Assert.Contains("uniforme azul y dorado", privateNote);
        Assert.DoesNotContain("Marta Apellániz", privateNote);
        Assert.DoesNotContain("Sara Berrio", privateNote);
    }

    [Fact]
    public async Task SessionEngine_CloseAndReopenChapter_RoundTripsCleanly()
    {
        var storyId = await SeedSampleStoryAsync();
        var mockLlm = new MockLlmProvider();
        await using var coordinator = new LocalInferenceCoordinator(mockLlm);
        var engine = new ChapterSessionEngine(_repo, coordinator);

        var options = new SessionOptions { Model = "mock", EnableSuggestions = false, EnableGoalChecks = false };
        var session = await engine.OpenOrResumeChapterAsync(storyId, options);
        await engine.SubmitTurnAsync(session, "Abro el cofre del muelle.");

        var closeResult = await engine.CloseChapterAsync(
            session,
            generateClosingScene: false,
            runSemanticContradictionCheck: false,
            autoAcceptValidChanges: true);

        Assert.Equal(ChapterStatus.Closed, closeResult.Chapter.Status);
        var factsAfterClose = await _repo.ListFactsAsync(storyId, activeOnly: true);
        Assert.Contains(factsAfterClose, f => f.Text.Contains("cofre del muelle está vacío"));

        // Reopen latest chapter undoes the applied fact and restores Open status
        var reopened = await engine.ReopenLatestChapterAsync(storyId, options);
        Assert.Equal(ChapterStatus.Open, reopened.Chapter.Status);
        Assert.Single(reopened.ActiveTurns);

        var factsAfterReopen = await _repo.ListFactsAsync(storyId, activeOnly: true);
        Assert.DoesNotContain(factsAfterReopen, f => f.Text.Contains("cofre del muelle está vacío"));
    }

    [Fact]
    public void SuggestionEngine_ParseSuggestions_SplitsNumberedListsAndDeduplicates()
    {
        const string json = """
            {
              "suggestions": [
                "1. Preguntar a Elena por el manifiesto 2. Inspeccionar la estantería trasera 3. Salir al muelle",
                "1. Preguntar a Elena por el manifiesto 2. Inspeccionar la estantería trasera 3. Salir al muelle"
              ]
            }
            """;

        var parsed = SuggestionEngine.ParseSuggestions(json);

        Assert.Equal(3, parsed.Count);
        Assert.Equal("Preguntar a Elena por el manifiesto", parsed[0]);
        Assert.Equal("Inspeccionar la estantería trasera", parsed[1]);
        Assert.Equal("Salir al muelle", parsed[2]);
    }

    private sealed class MockLlmProvider : ILlmProvider
    {
        private int _narrationCount;
        public List<LlmChatRequest> RecordedRequests { get; } = [];
        public List<string> UnloadedModels { get; } = [];
        public Func<LlmChatRequest, CancellationToken, Task<LlmChatResponse>>? OnCompleteAsync { get; set; }
        public string GoalCheckResponseJson { get; set; } = """{"updates":[]}""";

        public string Name => "mock";

        public Task<bool> IsHealthyAsync(CancellationToken ct = default) => Task.FromResult(true);

        public Task<LlmChatResponse> CompleteAsync(LlmChatRequest request, CancellationToken ct = default)
        {
            RecordedRequests.Add(request);
            if (OnCompleteAsync is not null)
                return OnCompleteAsync(request, ct);

            string content = request.JsonSchemaName switch
            {
                "player_suggestions" => """{"suggestions":["Inspeccionar el muelle","Hablar con Mara","Revisar el faro"]}""",
                "goal_check" => GoalCheckResponseJson,
                "chapter_extraction" => """
                    {
                      "chapterSummary": "Elena inspeccionó el cofre del muelle y lo encontró vacío.",
                      "events": [
                        {
                          "text": "Elena abrió el cofre del muelle.",
                          "importance": "medium",
                          "isSecret": false,
                          "subjectIds": ["loc-pier"],
                          "sourceTurn": 1
                        }
                      ],
                      "factChanges": [
                        {
                          "action": "add_fact",
                          "targetFactId": null,
                          "text": "El cofre del muelle está vacío.",
                          "category": "state",
                          "importance": "medium",
                          "isSecret": false,
                          "subjectIds": ["loc-pier"],
                          "sourceTurn": 1
                        }
                      ],
                      "castUpdates": [],
                      "locationUpdates": [],
                      "goalUpdates": []
                    }
                    """,
                _ => $"Narración simulada #{++_narrationCount}."
            };

            return Task.FromResult(new LlmChatResponse
            {
                Content = content,
                FinishReason = "stop",
                Metrics = new LlmMetrics { PromptTokens = 200, CachedPromptTokens = 150, CompletionTokens = 25 }
            });
        }

        public async IAsyncEnumerable<LlmStreamChunk> StreamAsync(
            LlmChatRequest request,
            [EnumeratorCancellation] CancellationToken ct = default)
        {
            var resp = await CompleteAsync(request, ct);
            yield return new LlmStreamChunk { ContentDelta = resp.Content };
            yield return new LlmStreamChunk { IsDone = true, FinishReason = "stop", Metrics = resp.Metrics };
        }

        public Task UnloadAsync(string? model = null, CancellationToken ct = default)
        {
            if (!string.IsNullOrWhiteSpace(model))
                UnloadedModels.Add(model);
            return Task.CompletedTask;
        }
    }
}
