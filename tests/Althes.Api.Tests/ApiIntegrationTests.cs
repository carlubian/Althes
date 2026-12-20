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

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((_, config) =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Althes:DatabasePath"] = TempDbPath,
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
}
