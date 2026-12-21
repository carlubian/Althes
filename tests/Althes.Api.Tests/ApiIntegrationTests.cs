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

public sealed class AlthesApiFactory : WebApplicationFactory<Program>
{
    public string TempDbPath { get; } = Path.Combine(Path.GetTempPath(), $"althes-api-test-{Guid.NewGuid():N}.db");
    public string TempImagesRoot { get; } = Path.Combine(Path.GetTempPath(), $"althes-api-images-{Guid.NewGuid():N}");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((_, config) =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Althes:DatabasePath"] = TempDbPath,
                ["Althes:ImagesRootPath"] = TempImagesRoot,
                ["Althes:DefaultModel"] = "stub-model"
            });
        });

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<ILlmProvider>();
            services.RemoveAll<IInferenceCoordinator>();
            services.AddSingleton<ILlmProvider, StubLlmProvider>();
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

    private sealed class StubLlmProvider : ILlmProvider
    {
        public string Name => "stub";
        public Task<bool> IsHealthyAsync(CancellationToken ct = default) => Task.FromResult(true);

        public Task<LlmChatResponse> CompleteAsync(LlmChatRequest request, CancellationToken ct = default)
        {
            var json = """
                {
                  "goals": [
                    { "text": "Descubrir quién manipuló el libro de mareas", "rationale": "Misterio central del puerto." },
                    { "text": "Ganarse la confianza de la capitana Mara", "rationale": "Abre acceso al archivo marítimo." }
                  ]
                }
                """;
            return Task.FromResult(new LlmChatResponse
            {
                Content = json,
                FinishReason = "stop",
                Metrics = new LlmMetrics { PromptTokens = 50, CompletionTokens = 40 }
            });
        }

        public async IAsyncEnumerable<LlmStreamChunk> StreamAsync(LlmChatRequest request, [EnumeratorCancellation] CancellationToken ct = default)
        {
            yield return new LlmStreamChunk { ContentDelta = "ok", IsDone = true };
            await Task.CompletedTask;
        }

        public Task UnloadAsync(string? model = null, CancellationToken ct = default) => Task.CompletedTask;
    }
}

public sealed class ApiIntegrationTests : IClassFixture<AlthesApiFactory>
{
    private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    private readonly AlthesApiFactory _factory;
    private readonly HttpClient _client;

    public ApiIntegrationTests(AlthesApiFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Health_ReturnsOkAndCounts()
    {
        var resp = await _client.GetAsync("/api/v1/health");
        resp.EnsureSuccessStatusCode();
        var health = await resp.Content.ReadFromJsonAsync<SystemHealthDto>(JsonOpts);
        Assert.NotNull(health);
        Assert.Equal("ok", health!.Status);
        Assert.True(health.LlmReachable);
    }

    [Fact]
    public async Task LibraryCrud_AndPortraits_WorkEndToEnd()
    {
        // Create character
        var createResp = await _client.PostAsJsonAsync("/api/v1/characters", new CharacterUpsertRequest
        {
            Name = "Elena Vance",
            IsProtagonist = true,
            ShortDescription = "Investigadora marítima",
            PhysicalAppearance = "Cabello oscuro recogido, abrigo azul marino",
            Tags = ["protagonista", "puerto"]
        });
        Assert.Equal(HttpStatusCode.Created, createResp.StatusCode);
        var created = await createResp.Content.ReadFromJsonAsync<CharacterDto>(JsonOpts);
        Assert.NotNull(created);
        Assert.True(created!.IsProtagonist);

        // Add M2 portrait slot
        var portResp = await _client.PostAsJsonAsync($"/api/v1/characters/{created.Id}/portraits", new PortraitCreateRequest
        {
            VisualStyle = "Acuarela mediterránea",
            IsPrimary = true
        });
        Assert.Equal(HttpStatusCode.Created, portResp.StatusCode);
        var portrait = await portResp.Content.ReadFromJsonAsync<Portrait>(JsonOpts);
        Assert.NotNull(portrait);
        Assert.StartsWith("images/portraits/", portrait!.FilePath);

        // Create location
        var locResp = await _client.PostAsJsonAsync("/api/v1/locations", new LocationUpsertRequest
        {
            Name = "Faro de Cabo Norte",
            Description = "Torre de piedra blanca sobre el acantilado",
            Atmosphere = "Viento salino y calma",
            Tags = ["costa"]
        });
        Assert.Equal(HttpStatusCode.Created, locResp.StatusCode);
        var loc = await locResp.Content.ReadFromJsonAsync<Location>(JsonOpts);
        Assert.NotNull(loc);

        // Clean up
        Assert.Equal(HttpStatusCode.NoContent, (await _client.DeleteAsync($"/api/v1/characters/{created.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await _client.DeleteAsync($"/api/v1/locations/{loc!.Id}")).StatusCode);
    }

    [Fact]
    public async Task StoryCreation_EnforcesProtagonist_IsolatesLibrary_AndIsolatesSpoilers()
    {
        // Create protagonist + NPC + Location
        var prot = await (await _client.PostAsJsonAsync("/api/v1/characters", new CharacterUpsertRequest
        {
            Name = "Nadia",
            IsProtagonist = true,
            ShortDescription = "Cartógrafa"
        })).Content.ReadFromJsonAsync<CharacterDto>(JsonOpts);

        var npc = await (await _client.PostAsJsonAsync("/api/v1/characters", new CharacterUpsertRequest
        {
            Name = "Capitán Soler",
            IsProtagonist = false,
            ShortDescription = "Veterano del puerto"
        })).Content.ReadFromJsonAsync<CharacterDto>(JsonOpts);

        var loc = await (await _client.PostAsJsonAsync("/api/v1/locations", new LocationUpsertRequest
        {
            Name = "Muelle Viejo",
            Description = "Atracadero antiguo"
        })).Content.ReadFromJsonAsync<Location>(JsonOpts);

        // Reject creating story with an NPC as protagonist
        var badResp = await _client.PostAsJsonAsync("/api/v1/stories", new StoryCreateRequest
        {
            Title = "Historia inválida",
            ProtagonistCharacterId = npc!.Id
        });
        Assert.Equal(HttpStatusCode.BadRequest, badResp.StatusCode);

        // Generate goals with stub LLM
        var genResp = await _client.PostAsJsonAsync("/api/v1/stories/generate-goals", new GenerateStoryGoalsRequest
        {
            Title = "El libro sumergido",
            Premise = "Un registro portuario desaparece la noche de la marea viva.",
            ProtagonistCharacterId = prot!.Id,
            NpcCharacterIds = [npc.Id],
            LocationIds = [loc!.Id]
        });
        genResp.EnsureSuccessStatusCode();
        var generated = await genResp.Content.ReadFromJsonAsync<GenerateStoryGoalsResponse>(JsonOpts);
        Assert.NotNull(generated);
        Assert.Equal(2, generated!.Goals.Count);

        // Create story
        var storyResp = await _client.PostAsJsonAsync("/api/v1/stories", new StoryCreateRequest
        {
            Title = "El libro sumergido",
            Premise = "Un registro portuario desaparece la noche de la marea viva.",
            Tone = "Misterio costero",
            Language = "es",
            VisualStyle = "Pintura luminosa",
            ProtagonistCharacterId = prot.Id,
            NpcCharacterIds = [npc.Id],
            LocationIds = [loc.Id],
            InitialGoals = generated.Goals.Select(g => new InitialGoalInput { Text = g.Text }).ToList()
        });
        Assert.Equal(HttpStatusCode.Created, storyResp.StatusCode);
        var story = await storyResp.Content.ReadFromJsonAsync<Story>(JsonOpts);
        Assert.NotNull(story);

        // Library isolation: update library NPC name; story cast copy must stay unchanged
        await _client.PutAsJsonAsync($"/api/v1/characters/{npc.Id}", new CharacterUpsertRequest
        {
            Name = "Capitán Soler (Editado en biblioteca)",
            IsProtagonist = false
        });

        // Add public fact and secret fact via Manage Story
        var publicFact = await (await _client.PostAsJsonAsync($"/api/v1/stories/{story!.Id}/facts", new FactCreateRequest
        {
            Text = "La marea baja a medianoche.",
            IsSecret = false
        })).Content.ReadFromJsonAsync<Fact>(JsonOpts);

        var secretFact = await (await _client.PostAsJsonAsync($"/api/v1/stories/{story.Id}/facts", new FactCreateRequest
        {
            Text = "Soler escondió la llave bajo el farol rojo.",
            IsSecret = true,
            Category = FactCategory.Secret,
            Importance = Importance.High
        })).Content.ReadFromJsonAsync<Fact>(JsonOpts);

        Assert.NotNull(publicFact);
        Assert.NotNull(secretFact);
        Assert.True(secretFact!.EditedByUser);

        // Seed a hidden conflict directly via repository to verify Manage Story conflict resolution
        using (var scope = _factory.Services.CreateScope())
        {
            var repo = scope.ServiceProvider.GetRequiredService<IStoryRepository>();
            var chapter = new Chapter { Id = $"ch-{Guid.NewGuid():N}"[..15], StoryId = story.Id, Number = 1, Title = "Cap 1" };
            await repo.SaveChapterAsync(chapter);
            var change = new ProposedChange
            {
                Id = $"pc-{Guid.NewGuid():N}"[..15],
                ChapterId = chapter.Id,
                SourceTurnNumber = 4,
                ChangeType = ProposedChangeType.AddFact,
                PayloadJson = "{}",
                IsSecret = true
            };
            await repo.SaveProposedChangesAsync([change]);
            await repo.SaveConflictAsync(new StoryConflict
            {
                Id = "conf-hidden-1",
                StoryId = story.Id,
                ChapterId = chapter.Id,
                ProposedChangeId = change.Id,
                ExistingFactId = secretFact.Id,
                ProposedText = "Soler entregó la llave a su hermana.",
                ConflictReason = "Contradice la ubicación secreta de la llave.",
                IsHidden = true
            });
        }

        // Spoiler isolation check: safe overview response must NOT contain secret text, goal text, or conflict text
        var safeJson = await _client.GetStringAsync($"/api/v1/stories/{story.Id}");
        Assert.DoesNotContain("escondió la llave", safeJson);
        Assert.DoesNotContain("libro de mareas", safeJson);
        Assert.DoesNotContain("conf-hidden-1", safeJson);

        var overview = JsonSerializer.Deserialize<StoryOverviewDto>(safeJson, JsonOpts);
        Assert.NotNull(overview);
        Assert.Equal(1, overview!.PublicFactCount);

        // Manage Story inspector must expose goals, secrets, cast (still original name!), and hidden conflict
        var manage = await _client.GetFromJsonAsync<StoryManageDto>($"/api/v1/stories/{story.Id}/manage", JsonOpts);
        Assert.NotNull(manage);
        Assert.Equal(2, manage!.Goals.Count);
        Assert.Equal(2, manage.Facts.Count);
        Assert.Contains(manage.Cast, c => c.Name == "Capitán Soler");
        Assert.Single(manage.Conflicts);
        Assert.True(manage.Conflicts[0].Conflict.IsHidden);

        // Resolve hidden conflict by accepting proposed replacement
        var resolveResp = await _client.PostAsJsonAsync($"/api/v1/stories/{story.Id}/conflicts/conf-hidden-1/resolve", new ResolveConflictRequest
        {
            Resolution = ConflictResolutionStatus.AcceptProposed,
            ReplacementText = "Soler entregó la llave a su hermana antes de zarpar."
        });
        resolveResp.EnsureSuccessStatusCode();

        var afterManage = await _client.GetFromJsonAsync<StoryManageDto>($"/api/v1/stories/{story.Id}/manage", JsonOpts);
        Assert.Equal(ConflictResolutionStatus.AcceptProposed, afterManage!.Conflicts[0].Conflict.ResolutionStatus);
        var oldFact = afterManage.Facts.Single(f => f.Id == secretFact.Id);
        Assert.Equal(FactStatus.Replaced, oldFact.Status);
        Assert.NotNull(oldFact.ReplacedByFactId);
        Assert.Contains(afterManage.Facts, f => f.Id == oldFact.ReplacedByFactId && f.Status == FactStatus.Active && f.IsSecret);
    }

    [Fact]
    public async Task Story_DuplicateAndReset_StartCleanlyFromChapter1_PreservingInitialSetup()
    {
        var prot = await (await _client.PostAsJsonAsync("/api/v1/characters", new CharacterUpsertRequest
        {
            Name = "Sara Berrio",
            IsProtagonist = true,
            ShortDescription = "Cadete."
        })).Content.ReadFromJsonAsync<CharacterDto>(JsonOpts);

        var npc = await (await _client.PostAsJsonAsync("/api/v1/characters", new CharacterUpsertRequest
        {
            Name = "Comandante Vega",
            IsProtagonist = false,
            ShortDescription = "Instructora."
        })).Content.ReadFromJsonAsync<CharacterDto>(JsonOpts);

        var loc1 = await (await _client.PostAsJsonAsync("/api/v1/locations", new LocationUpsertRequest
        {
            Name = "Academia de Las Banderas",
            Description = "Centro de formación de la Flota."
        })).Content.ReadFromJsonAsync<Location>(JsonOpts);

        var loc2 = await (await _client.PostAsJsonAsync("/api/v1/locations", new LocationUpsertRequest
        {
            Name = "Titán",
            Description = "Satélite de Saturno."
        })).Content.ReadFromJsonAsync<Location>(JsonOpts);

        var storyResp = await _client.PostAsJsonAsync("/api/v1/stories", new StoryCreateRequest
        {
            Title = "Solaria Test",
            Premise = "Premisa original.",
            Tone = "Sci-fi",
            Language = "es",
            ProtagonistCharacterId = prot!.Id,
            NpcCharacterIds = [npc!.Id],
            LocationIds = [loc1!.Id, loc2!.Id],
            DiscoveredLocationIds = [loc1.Id],
            InitialGoals = [new InitialGoalInput { Text = "Completar la instrucción", Status = GoalStatus.Active }]
        });
        storyResp.EnsureSuccessStatusCode();
        var story = await storyResp.Content.ReadFromJsonAsync<Story>(JsonOpts);

        // Seed playthrough artifacts: chapter, fact, event, play-invented NPC & location, chapter goal
        using (var scope = _factory.Services.CreateScope())
        {
            var repo = scope.ServiceProvider.GetRequiredService<IStoryRepository>();
            await repo.SaveChapterAsync(new Chapter { Id = "ch-reset-1", StoryId = story!.Id, Number = 1, Title = "Cap 1", Status = ChapterStatus.Closed });
            await repo.SaveFactAsync(new Fact { Id = "f-reset-1", StoryId = story.Id, Text = "Hecho de prueba", SourceChapterNumber = 1 });
            await repo.SaveEventAsync(new StoryEvent { Id = "e-reset-1", StoryId = story.Id, Text = "Evento de prueba", SourceChapterNumber = 1 });
            await repo.SaveCastMemberAsync(new CastMember { Id = "c-ai-1", StoryId = story.Id, Name = "Figurante IA", Role = CastRole.Npc, Status = CastStatus.Present, EditedByUser = false });
            await repo.SaveStoryLocationAsync(new StoryLocation { Id = "l-ai-1", StoryId = story.Id, Name = "Pasillo inventado", Discovered = true, EditedByUser = false });
            await repo.SaveGoalAsync(new Goal { Id = "g-ch-1", StoryId = story.Id, Level = GoalLevel.Chapter, Text = "Objetivo efímero", Status = GoalStatus.Achieved, EditedByUser = false });
        }

        // 1) Duplicate from scratch with modified premise
        var dupResp = await _client.PostAsJsonAsync($"/api/v1/stories/{story!.Id}/duplicate", new StoryDuplicateRequest
        {
            Title = "Solaria v2",
            Premise = "Premisa modificada para nueva prueba."
        });
        dupResp.EnsureSuccessStatusCode();
        var dupStory = await dupResp.Content.ReadFromJsonAsync<Story>(JsonOpts);
        Assert.Equal("Solaria v2", dupStory!.Title);
        Assert.Equal("Premisa modificada para nueva prueba.", dupStory.Premise);

        var dupManage = await _client.GetFromJsonAsync<StoryManageDto>($"/api/v1/stories/{dupStory.Id}/manage", JsonOpts);
        Assert.Empty(dupManage!.Chapters);
        Assert.Empty(dupManage.Facts);
        Assert.Empty(dupManage.Events);
        Assert.Equal(2, dupManage.Cast.Count); // Protagonist + initial NPC only (no Figurante IA)
        Assert.Equal(2, dupManage.Locations.Count); // Only initial locations (no Pasillo inventado)
        Assert.True(dupManage.Locations.Single(l => l.Name == "Academia de Las Banderas").Discovered);
        Assert.False(dupManage.Locations.Single(l => l.Name == "Titán").Discovered);
        Assert.Single(dupManage.Goals); // Only initial story goal

        // 2) Reset original story in-place
        var resetResp = await _client.PostAsync($"/api/v1/stories/{story.Id}/reset", null);
        resetResp.EnsureSuccessStatusCode();

        var resetManage = await _client.GetFromJsonAsync<StoryManageDto>($"/api/v1/stories/{story.Id}/manage", JsonOpts);
        Assert.Empty(resetManage!.Chapters);
        Assert.Empty(resetManage.Facts);
        Assert.Empty(resetManage.Events);
        Assert.Equal(2, resetManage.Cast.Count);
        Assert.Equal(2, resetManage.Locations.Count);
        Assert.True(resetManage.Locations.Single(l => l.Name == "Academia de Las Banderas").Discovered);
        Assert.False(resetManage.Locations.Single(l => l.Name == "Titán").Discovered);
        Assert.Single(resetManage.Goals);
        Assert.Equal(GoalStatus.Active, resetManage.Goals[0].Status);
    }

    [Fact]
    public async Task StoryLifecycle_IsolatesLocationImages_AndCleansUpFilesOnResetAndDelete()
    {
        byte[] minimalPng = [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0x00, 0x00, 0x00, 0x0D];

        var prot = await (await _client.PostAsJsonAsync("/api/v1/characters", new CharacterUpsertRequest
        {
            Name = "Elena",
            IsProtagonist = true
        })).Content.ReadFromJsonAsync<CharacterDto>(JsonOpts);

        var libLoc = await (await _client.PostAsJsonAsync("/api/v1/locations", new LocationUpsertRequest
        {
            Name = "Terraza",
            Description = "Terraza frente al mar."
        })).Content.ReadFromJsonAsync<Location>(JsonOpts);

        // Seed library location image + character portrait on disk
        string libLocImgPath;
        string portraitPath;
        using (var scope = _factory.Services.CreateScope())
        {
            var repo = scope.ServiceProvider.GetRequiredService<IStoryRepository>();
            var storage = scope.ServiceProvider.GetRequiredService<ILocalImageStorage>();

            await using (var s = new MemoryStream(minimalPng))
                libLocImgPath = (await storage.SaveAsync(ext => ImagePathConvention.GetLocationImageRelativePath(libLoc!.Id, "ref", ext), s)).RelativePath;
            await repo.SaveLocationAsync(libLoc! with { ReferenceImagePath = libLocImgPath });

            await using (var s = new MemoryStream(minimalPng))
                portraitPath = (await storage.SaveAsync(ext => ImagePathConvention.GetPortraitRelativePath(prot!.Id, "port-1", ext), s)).RelativePath;
            await repo.SavePortraitAsync(new Portrait { Id = "port-1", CharacterId = prot!.Id, VisualStyle = "Realistic", FilePath = portraitPath, IsPrimary = true });
        }

        // Create story -> copies library location image into story-isolated path
        var story = await (await _client.PostAsJsonAsync("/api/v1/stories", new StoryCreateRequest
        {
            Title = "Verano en la costa",
            Premise = "Historia de prueba con imágenes.",
            VisualStyle = "Realistic",
            ProtagonistCharacterId = prot!.Id,
            LocationIds = [libLoc!.Id],
            DiscoveredLocationIds = [libLoc.Id]
        })).Content.ReadFromJsonAsync<Story>(JsonOpts);

        var manage = await _client.GetFromJsonAsync<StoryManageDto>($"/api/v1/stories/{story!.Id}/manage", JsonOpts);
        var storyLocImg = manage!.Locations.Single().ReferenceImagePath;
        Assert.NotNull(storyLocImg);
        Assert.NotEqual(libLocImgPath, storyLocImg);
        Assert.StartsWith($"images/stories/{story.Id}/locations/", storyLocImg);

        // Duplicate story -> creates another independent copy
        var dupStory = await (await _client.PostAsJsonAsync($"/api/v1/stories/{story.Id}/duplicate", new StoryDuplicateRequest { Title = "Copia" }))
            .Content.ReadFromJsonAsync<Story>(JsonOpts);
        var dupManage = await _client.GetFromJsonAsync<StoryManageDto>($"/api/v1/stories/{dupStory!.Id}/manage", JsonOpts);
        var dupLocImg = dupManage!.Locations.Single().ReferenceImagePath;
        Assert.NotNull(dupLocImg);
        Assert.NotEqual(storyLocImg, dupLocImg);
        Assert.StartsWith($"images/stories/{dupStory.Id}/locations/", dupLocImg);

        // Seed a generated chapter scene image + play-invented location image on original story
        string sceneImgPath;
        string inventedLocImgPath;
        using (var scope = _factory.Services.CreateScope())
        {
            var repo = scope.ServiceProvider.GetRequiredService<IStoryRepository>();
            var storage = scope.ServiceProvider.GetRequiredService<ILocalImageStorage>();

            await repo.SaveChapterAsync(new Chapter { Id = "ch-img-1", StoryId = story.Id, Number = 1, Title = "Cap 1" });
            await repo.SaveTurnAsync(new Turn { Id = "t-img-1", ChapterId = "ch-img-1", TurnNumber = 1, PlayerText = "Hola", NarratorText = "Hola" });

            await using (var s = new MemoryStream(minimalPng))
                sceneImgPath = (await storage.SaveAsync(ext => ImagePathConvention.GetSceneImageRelativePath(story.Id, 1, "scene-1", ext), s)).RelativePath;
            await repo.SaveImageAsync(new StoryImage { Id = "scene-1", StoryId = story.Id, TurnId = "t-img-1", FilePath = sceneImgPath, Status = ImageStatus.Ready });

            await using (var s = new MemoryStream(minimalPng))
                inventedLocImgPath = (await storage.SaveAsync(ext => ImagePathConvention.GetStoryLocationImageRelativePath(story.Id, "sloc-ai", "ref", ext), s)).RelativePath;
            await repo.SaveStoryLocationAsync(new StoryLocation { Id = "sloc-ai", StoryId = story.Id, Name = "Cala inventada", ReferenceImagePath = inventedLocImgPath, EditedByUser = false });
        }

        // Reset original story -> wipes chapter scene image and play-invented location image, preserves initial location image
        var resetResp = await _client.PostAsync($"/api/v1/stories/{story.Id}/reset", null);
        resetResp.EnsureSuccessStatusCode();

        using (var scope = _factory.Services.CreateScope())
        {
            var storage = scope.ServiceProvider.GetRequiredService<ILocalImageStorage>();
            Assert.False(storage.TryGetFile(sceneImgPath, out _, out _));
            Assert.False(storage.TryGetFile(inventedLocImgPath, out _, out _));
            Assert.True(storage.TryGetFile(storyLocImg!, out _, out _));
            Assert.True(storage.TryGetFile(dupLocImg!, out _, out _));
        }

        // Delete original story, library location, and portrait -> files cleaned up, duplicate story unaffected
        Assert.Equal(HttpStatusCode.NoContent, (await _client.DeleteAsync($"/api/v1/stories/{story.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await _client.DeleteAsync($"/api/v1/locations/{libLoc.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, (await _client.DeleteAsync($"/api/v1/characters/{prot.Id}/portraits/port-1")).StatusCode);

        using (var scope = _factory.Services.CreateScope())
        {
            var storage = scope.ServiceProvider.GetRequiredService<ILocalImageStorage>();
            Assert.False(storage.TryGetFile(storyLocImg!, out _, out _));
            Assert.False(storage.TryGetFile(libLocImgPath, out _, out _));
            Assert.False(storage.TryGetFile(portraitPath, out _, out _));
            Assert.True(storage.TryGetFile(dupLocImg!, out _, out _));
        }
    }
}
