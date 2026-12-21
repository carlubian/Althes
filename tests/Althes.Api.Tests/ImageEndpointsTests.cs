using System.Net;
using System.Net.Http.Headers;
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

public sealed class ImageApiFactory : WebApplicationFactory<Program>
{
    public string TempDbPath { get; } = Path.Combine(Path.GetTempPath(), $"althes-img-test-{Guid.NewGuid():N}.db");
    public string TempImagesRoot { get; } = Path.Combine(Path.GetTempPath(), $"althes-img-root-{Guid.NewGuid():N}");

    public bool ComfyHealthy { get; set; } = true;
    public TaskCompletionSource<bool>? HoldGenerationStarted { get; set; }
    public TaskCompletionSource<bool>? ReleaseGeneration { get; set; }
    public List<string> LifecycleLog { get; } = [];

    // Minimal valid 1x1 PNG
    public static readonly byte[] SamplePngBytes =
    [
        0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A,
        0x00, 0x00, 0x00, 0x0D, 0x49, 0x48, 0x44, 0x52,
        0x00, 0x00, 0x00, 0x01, 0x00, 0x00, 0x00, 0x01,
        0x08, 0x06, 0x00, 0x00, 0x00, 0x1F, 0x15, 0xC4,
        0x89, 0x00, 0x00, 0x00, 0x0A, 0x49, 0x44, 0x41,
        0x54, 0x78, 0x9C, 0x63, 0x00, 0x01, 0x00, 0x00,
        0x05, 0x00, 0x01, 0x0D, 0x0A, 0x2D, 0xB4, 0x00,
        0x00, 0x00, 0x00, 0x49, 0x45, 0x4E, 0x44, 0xAE,
        0x42, 0x60, 0x82
    ];

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((_, config) =>
        {
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Althes:DatabasePath"] = TempDbPath,
                ["Althes:ImagesRootPath"] = TempImagesRoot,
                ["Althes:DefaultModel"] = "stub-img-model",
                ["Althes:ComfyUiBaseUrl"] = "http://127.0.0.1:8188"
            });
        });

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<ILlmProvider>();
            services.RemoveAll<IImageGenerator>();
            services.RemoveAll<IInferenceCoordinator>();

            services.AddSingleton<ILlmProvider>(_ => new StubImageLlmProvider(this));
            services.AddSingleton<IImageGenerator>(_ => new StubImageGenerator(this));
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

    private sealed class StubImageLlmProvider(ImageApiFactory owner) : ILlmProvider
    {
        public string Name => "stub-img-llm";
        public Task<bool> IsHealthyAsync(CancellationToken ct = default) => Task.FromResult(true);

        public Task<LlmSlotCacheResult> SaveSlotCacheAsync(string model, string filename, int slotId = 0, CancellationToken ct = default)
        {
            owner.LifecycleLog.Add("save-kv");
            return Task.FromResult(new LlmSlotCacheResult { Success = true, Tokens = 1024, DurationMs = 50 });
        }

        public Task<LlmSlotCacheResult> RestoreSlotCacheAsync(string model, string filename, int slotId = 0, CancellationToken ct = default)
        {
            owner.LifecycleLog.Add("restore-kv");
            return Task.FromResult(new LlmSlotCacheResult { Success = true, Tokens = 1024, DurationMs = 25 });
        }

        public Task UnloadAsync(string? model = null, CancellationToken ct = default)
        {
            owner.LifecycleLog.Add("unload-llm");
            return Task.CompletedTask;
        }

        public Task LoadAsync(string model, CancellationToken ct = default)
        {
            owner.LifecycleLog.Add("load-llm");
            return Task.CompletedTask;
        }

        public Task<LlmChatResponse> CompleteAsync(LlmChatRequest request, CancellationToken ct = default)
        {
            owner.LifecycleLog.Add($"complete:{request.JsonSchemaName}");
            if (string.Equals(request.JsonSchemaName, "visual_prompt", StringComparison.OrdinalIgnoreCase))
            {
                return Task.FromResult(new LlmChatResponse
                {
                    Content = """
                    {
                      "englishPrompt": "Cinematic candid photograph of the exact same person from the first reference image standing on a misty harbor pier at dusk, keeping their exact face and hair unchanged, warm lantern glow, 35mm film grain.",
                      "selectedCastMemberIds": [],
                      "selectedLocationId": null,
                      "useNsfwLora": false,
                      "aspectRatio": "landscape",
                      "reasoning": "Harbor pier dusk shot."
                    }
                    """,
                    FinishReason = "stop",
                    Metrics = new LlmMetrics { PromptTokens = 120, CompletionTokens = 65 }
                });
            }

            return Task.FromResult(new LlmChatResponse
            {
                Content = """{ "suggestions": ["Seguir adelante"] }""",
                FinishReason = "stop",
                Metrics = new LlmMetrics { PromptTokens = 20, CompletionTokens = 10 }
            });
        }

        public async IAsyncEnumerable<LlmStreamChunk> StreamAsync(
            LlmChatRequest request,
            [EnumeratorCancellation] CancellationToken ct = default)
        {
            await Task.Yield();
            yield return new LlmStreamChunk
            {
                ContentDelta = "La niebla envolvía los muelles bajo la luz ámbar de los faroles.",
                IsDone = true,
                FinishReason = "stop",
                Metrics = new LlmMetrics { PromptTokens = 40, CompletionTokens = 20 }
            };
        }
    }

    private sealed class StubImageGenerator(ImageApiFactory owner) : IImageGenerator
    {
        public string Name => "stub-comfyui";
        public Task<bool> IsHealthyAsync(CancellationToken ct = default) => Task.FromResult(owner.ComfyHealthy);

        public async Task<ImageGenerationResult> GenerateAsync(
            ImageGenerationRequest request,
            Func<ImageGenerationProgress, Task>? onProgress = null,
            CancellationToken ct = default)
        {
            owner.LifecycleLog.Add("comfy-generate");
            if (onProgress is not null)
            {
                await onProgress(new ImageGenerationProgress { Stage = "sampling", CurrentStep = 1, TotalSteps = 2, Message = "Step 1/2" });
            }

            if (owner.HoldGenerationStarted is not null && owner.ReleaseGeneration is not null)
            {
                owner.HoldGenerationStarted.TrySetResult(true);
                using var reg = ct.Register(() => owner.ReleaseGeneration.TrySetCanceled(ct));
                await owner.ReleaseGeneration.Task;
            }

            ct.ThrowIfCancellationRequested();

            if (onProgress is not null)
            {
                await onProgress(new ImageGenerationProgress { Stage = "sampling", CurrentStep = 2, TotalSteps = 2, Message = "Step 2/2" });
            }

            return new ImageGenerationResult
            {
                ImageBytes = SamplePngBytes,
                ContentType = "image/png",
                FileExtension = ".png",
                Seed = request.Seed ?? 424242,
                WorkflowName = "flux2-klein-9b-realistic",
                Width = request.Width,
                Height = request.Height,
                UseNsfwLora = request.UseNsfwLora,
                DurationMs = 1500,
                PromptId = "stub-prompt-1"
            };
        }

        public Task FreeMemoryAsync(CancellationToken ct = default) => Task.CompletedTask;

        public Task InterruptAsync(CancellationToken ct = default)
        {
            owner.LifecycleLog.Add("comfy-interrupt");
            return Task.CompletedTask;
        }
    }
}

public sealed class ImageEndpointsTests
{
    private static readonly JsonSerializerOptions JsonOpts = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    private static MultipartFormDataContent CreateImageForm(byte[] bytes, string fileName, string? visualStyle = null, bool? isPrimary = null)
    {
        var form = new MultipartFormDataContent();
        var fileContent = new ByteArrayContent(bytes);
        fileContent.Headers.ContentType = new MediaTypeHeaderValue("image/png");
        form.Add(fileContent, "file", fileName);
        if (visualStyle is not null)
            form.Add(new StringContent(visualStyle), "visualStyle");
        if (isPrimary.HasValue)
            form.Add(new StringContent(isPrimary.Value.ToString()), "isPrimary");
        return form;
    }

    [Fact]
    public async Task ReferenceImages_UploadServeReplacePrimaryAndDelete_WorkEndToEnd()
    {
        using var factory = new ImageApiFactory();
        using var client = factory.CreateClient();

        // 0. Health reports ComfyUI reachability
        var health = await client.GetFromJsonAsync<SystemHealthDto>("/api/v1/health", JsonOpts);
        Assert.NotNull(health);
        Assert.True(health.ComfyUiReachable);

        // 1. Character portrait upload, primary toggle, serve, invalid file rejection, and delete
        var charResp = await client.PostAsJsonAsync("/api/v1/characters", new CharacterUpsertRequest
        {
            Name = "Clara",
            IsProtagonist = true,
            ShortDescription = "Investigadora"
        });
        var character = await charResp.Content.ReadFromJsonAsync<CharacterDto>(JsonOpts);
        Assert.NotNull(character);

        // Reject invalid non-image bytes
        using (var badForm = CreateImageForm("not-an-image"u8.ToArray(), "fake.png", "realistic"))
        {
            var badResp = await client.PostAsync($"/api/v1/characters/{character.Id}/portraits/upload", badForm);
            Assert.Equal(HttpStatusCode.BadRequest, badResp.StatusCode);
        }

        // Upload first portrait (auto-primary)
        Portrait? p1;
        using (var form1 = CreateImageForm(ImageApiFactory.SamplePngBytes, "clara1.png", "realistic"))
        {
            var up1 = await client.PostAsync($"/api/v1/characters/{character.Id}/portraits/upload", form1);
            Assert.Equal(HttpStatusCode.Created, up1.StatusCode);
            p1 = await up1.Content.ReadFromJsonAsync<Portrait>(JsonOpts);
            Assert.NotNull(p1);
            Assert.True(p1.IsPrimary);
            Assert.StartsWith($"images/portraits/{character.Id}/", p1.FilePath);
        }

        // Serve portrait via /api/v1/images/{*path}
        var servePath = p1.FilePath.Replace("images/", "", StringComparison.OrdinalIgnoreCase);
        var imgResp = await client.GetAsync($"/api/v1/images/{servePath}");
        Assert.Equal(HttpStatusCode.OK, imgResp.StatusCode);
        Assert.Equal("image/png", imgResp.Content.Headers.ContentType?.MediaType);
        var servedBytes = await imgResp.Content.ReadAsByteArrayAsync();
        Assert.Equal(ImageApiFactory.SamplePngBytes, servedBytes);

        // Path traversal must fail
        var traversalResp = await client.GetAsync("/api/v1/images/..%2F..%2Fappsettings.json");
        Assert.Equal(HttpStatusCode.NotFound, traversalResp.StatusCode);

        // Upload second portrait (not primary) and promote to primary
        Portrait? p2;
        using (var form2 = CreateImageForm(ImageApiFactory.SamplePngBytes, "clara2.png", "realistic", isPrimary: false))
        {
            var up2 = await client.PostAsync($"/api/v1/characters/{character.Id}/portraits/upload", form2);
            Assert.Equal(HttpStatusCode.Created, up2.StatusCode);
            p2 = await up2.Content.ReadFromJsonAsync<Portrait>(JsonOpts);
            Assert.NotNull(p2);
            Assert.False(p2.IsPrimary);
        }

        var primaryResp = await client.PutAsync($"/api/v1/characters/{character.Id}/portraits/{p2.Id}/primary", null);
        Assert.Equal(HttpStatusCode.OK, primaryResp.StatusCode);
        var allPortraits = await client.GetFromJsonAsync<List<Portrait>>($"/api/v1/characters/{character.Id}/portraits", JsonOpts);
        Assert.NotNull(allPortraits);
        Assert.False(allPortraits.Single(p => p.Id == p1.Id).IsPrimary);
        Assert.True(allPortraits.Single(p => p.Id == p2.Id).IsPrimary);

        // 2. Library location image upload, replace (old deleted), and story location isolation
        var locResp = await client.PostAsJsonAsync("/api/v1/locations", new LocationUpsertRequest
        {
            Name = "Muelle Norte",
            Description = "Muelles de piedra con grúas antiguas."
        });
        var libLoc = await locResp.Content.ReadFromJsonAsync<Location>(JsonOpts);
        Assert.NotNull(libLoc);

        string firstLocPath;
        using (var locForm1 = CreateImageForm(ImageApiFactory.SamplePngBytes, "pier1.png"))
        {
            var locUp1 = await client.PostAsync($"/api/v1/locations/{libLoc.Id}/image", locForm1);
            Assert.Equal(HttpStatusCode.OK, locUp1.StatusCode);
            var updated1 = await locUp1.Content.ReadFromJsonAsync<Location>(JsonOpts);
            Assert.NotNull(updated1?.ReferenceImagePath);
            firstLocPath = updated1.ReferenceImagePath!;
        }

        using (var locForm2 = CreateImageForm(ImageApiFactory.SamplePngBytes, "pier2.png"))
        {
            var locUp2 = await client.PostAsync($"/api/v1/locations/{libLoc.Id}/image", locForm2);
            Assert.Equal(HttpStatusCode.OK, locUp2.StatusCode);
            var updated2 = await locUp2.Content.ReadFromJsonAsync<Location>(JsonOpts);
            Assert.NotNull(updated2?.ReferenceImagePath);
            Assert.NotEqual(firstLocPath, updated2.ReferenceImagePath);
        }

        // Old library location image file should have been removed
        var oldServeResp = await client.GetAsync($"/api/v1/images/{firstLocPath.Replace("images/", "")}");
        Assert.Equal(HttpStatusCode.NotFound, oldServeResp.StatusCode);

        // Create story copying the location, then replace story location image independently
        var storyResp = await client.PostAsJsonAsync("/api/v1/stories", new StoryCreateRequest
        {
            Title = "Niebla en el muelle",
            Premise = "Prueba de imágenes",
            VisualStyle = "realistic",
            ProtagonistCharacterId = character.Id,
            LocationIds = [libLoc.Id]
        });
        var story = await storyResp.Content.ReadFromJsonAsync<Story>(JsonOpts);
        Assert.NotNull(story);

        var manage = await client.GetFromJsonAsync<StoryManageDto>($"/api/v1/stories/{story.Id}/manage", JsonOpts);
        var storyLoc = Assert.Single(manage!.Locations);
        Assert.NotNull(storyLoc.ReferenceImagePath);

        using (var slocForm = CreateImageForm(ImageApiFactory.SamplePngBytes, "story-pier.png"))
        {
            var slocUp = await client.PostAsync($"/api/v1/stories/{story.Id}/locations/{storyLoc.Id}/image", slocForm);
            Assert.Equal(HttpStatusCode.OK, slocUp.StatusCode);
            var updatedSloc = await slocUp.Content.ReadFromJsonAsync<StoryLocation>(JsonOpts);
            Assert.NotNull(updatedSloc?.ReferenceImagePath);
            Assert.NotEqual(storyLoc.ReferenceImagePath, updatedSloc.ReferenceImagePath);
        }

        // Deleting story location image must leave library location image untouched
        var delSlocImg = await client.DeleteAsync($"/api/v1/stories/{story.Id}/locations/{storyLoc.Id}/image");
        Assert.Equal(HttpStatusCode.OK, delSlocImg.StatusCode);
        var libLocAfter = await client.GetFromJsonAsync<Location>($"/api/v1/locations/{libLoc.Id}", JsonOpts);
        Assert.NotNull(libLocAfter?.ReferenceImagePath);
    }

    [Fact]
    public async Task TurnSceneImage_SseWorkflow_StreamsPhasesAndPersistsImage()
    {
        using var factory = new ImageApiFactory();
        using var client = factory.CreateClient();

        // Seed protagonist, story, open chapter, and a turn
        var charResp = await client.PostAsJsonAsync("/api/v1/characters", new CharacterUpsertRequest
        {
            Name = "Elena",
            IsProtagonist = true
        });
        var protag = await charResp.Content.ReadFromJsonAsync<CharacterDto>(JsonOpts);

        var storyResp = await client.PostAsJsonAsync("/api/v1/stories", new StoryCreateRequest
        {
            Title = "El faro",
            Premise = "Una noche de niebla",
            VisualStyle = "realistic",
            ProtagonistCharacterId = protag!.Id
        });
        var story = await storyResp.Content.ReadFromJsonAsync<Story>(JsonOpts);

        // Open chapter with generated opening turn
        var openResp = await client.PostAsJsonAsync($"/api/v1/stories/{story!.Id}/play/chapters/open", new OpenChapterRequest
        {
            Title = "Capítulo 1",
            OpeningSituation = "Elena llega al muelle.",
            GenerateOpeningScene = true
        });
        Assert.Equal(HttpStatusCode.OK, openResp.StatusCode);
        _ = await openResp.Content.ReadAsStringAsync();

        var playState = await client.GetFromJsonAsync<PlayStateDto>($"/api/v1/stories/{story.Id}/play", JsonOpts);
        var chapter = playState!.ActiveChapter!;
        var turn = Assert.Single(chapter.Turns);

        // Fail fast 503 when ComfyUI is unreachable
        factory.ComfyHealthy = false;
        var unavailableResp = await client.PostAsJsonAsync(
            $"/api/v1/stories/{story.Id}/chapters/{chapter.Id}/turns/{turn.Id}/images",
            new { });
        Assert.Equal(HttpStatusCode.ServiceUnavailable, unavailableResp.StatusCode);

        // Now run full SSE generation
        factory.ComfyHealthy = true;
        var sseResp = await client.PostAsJsonAsync(
            $"/api/v1/stories/{story.Id}/chapters/{chapter.Id}/turns/{turn.Id}/images",
            new { seed = 9999L });
        Assert.Equal(HttpStatusCode.OK, sseResp.StatusCode);
        var sseBody = await sseResp.Content.ReadAsStringAsync();

        Assert.Contains("event: phase", sseBody);
        Assert.Contains("SavingKvCache", sseBody);
        Assert.Contains("BuildingVisualPrompt", sseBody);
        Assert.Contains("UnloadingTextModel", sseBody);
        Assert.Contains("GeneratingImage", sseBody);
        Assert.Contains("RestoringTextModel", sseBody);
        Assert.Contains("event: prompt", sseBody);
        Assert.Contains("event: progress", sseBody);
        Assert.Contains("event: image", sseBody);
        Assert.Contains("event: done", sseBody);

        // Image event must arrive BEFORE RestoringTextModel phase
        Assert.True(sseBody.IndexOf("event: image", StringComparison.Ordinal) <
                    sseBody.IndexOf("RestoringTextModel", StringComparison.Ordinal));

        // Verify persisted image in SQLite and servable via /api/v1/images
        var turnImages = await client.GetFromJsonAsync<List<StoryImage>>(
            $"/api/v1/stories/{story.Id}/chapters/{chapter.Id}/turns/{turn.Id}/images", JsonOpts);
        var saved = Assert.Single(turnImages!);
        Assert.Equal(ImageStatus.Ready, saved.Status);
        Assert.Equal(9999L, saved.Seed);
        Assert.Equal("flux2-klein-9b-realistic", saved.WorkflowName);

        var served = await client.GetAsync($"/api/v1/images/{saved.FilePath.Replace("images/", "")}");
        Assert.Equal(HttpStatusCode.OK, served.StatusCode);

        // Delete generated image and verify file removed
        var delResp = await client.DeleteAsync(
            $"/api/v1/stories/{story.Id}/chapters/{chapter.Id}/turns/{turn.Id}/images/{saved.Id}");
        Assert.Equal(HttpStatusCode.NoContent, delResp.StatusCode);

        var afterDel = await client.GetAsync($"/api/v1/images/{saved.FilePath.Replace("images/", "")}");
        Assert.Equal(HttpStatusCode.NotFound, afterDel.StatusCode);
    }

    [Fact]
    public async Task TurnSceneImage_CancelEndpoint_AbortsAndPersistsCancelledStatus()
    {
        using var factory = new ImageApiFactory();
        factory.HoldGenerationStarted = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        factory.ReleaseGeneration = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        using var client = factory.CreateClient();

        var charResp = await client.PostAsJsonAsync("/api/v1/characters", new CharacterUpsertRequest
        {
            Name = "Ana",
            IsProtagonist = true
        });
        var protag = await charResp.Content.ReadFromJsonAsync<CharacterDto>(JsonOpts);

        var storyResp = await client.PostAsJsonAsync("/api/v1/stories", new StoryCreateRequest
        {
            Title = "Prueba cancelación",
            Premise = "Premisa",
            ProtagonistCharacterId = protag!.Id
        });
        var story = await storyResp.Content.ReadFromJsonAsync<Story>(JsonOpts);

        var openResp = await client.PostAsJsonAsync($"/api/v1/stories/{story!.Id}/play/chapters/open", new OpenChapterRequest
        {
            GenerateOpeningScene = true
        });
        _ = await openResp.Content.ReadAsStringAsync();

        var playState = await client.GetFromJsonAsync<PlayStateDto>($"/api/v1/stories/{story.Id}/play", JsonOpts);
        var chapter = playState!.ActiveChapter!;
        var turn = Assert.Single(chapter.Turns);

        var sseTask = client.PostAsJsonAsync(
            $"/api/v1/stories/{story.Id}/chapters/{chapter.Id}/turns/{turn.Id}/images",
            new { });

        // Wait until stub ComfyUI generation has started
        await factory.HoldGenerationStarted.Task.WaitAsync(TimeSpan.FromSeconds(10));

        // Call cancel endpoint
        var cancelResp = await client.PostAsync(
            $"/api/v1/stories/{story.Id}/chapters/{chapter.Id}/turns/{turn.Id}/images/cancel",
            null);
        Assert.Equal(HttpStatusCode.OK, cancelResp.StatusCode);

        var sseResp = await sseTask.WaitAsync(TimeSpan.FromSeconds(10));
        var sseBody = await sseResp.Content.ReadAsStringAsync();
        Assert.Contains("event: cancelled", sseBody);

        var turnImages = await client.GetFromJsonAsync<List<StoryImage>>(
            $"/api/v1/stories/{story.Id}/chapters/{chapter.Id}/turns/{turn.Id}/images", JsonOpts);
        var cancelledImg = Assert.Single(turnImages!);
        Assert.Equal(ImageStatus.Cancelled, cancelledImg.Status);
        Assert.Contains("load-llm", factory.LifecycleLog);
    }

    [Fact]
    public async Task TurnSceneImages_RewindAndRegenerate_CleanUpStaleImagesAndExposeComfyHealth()
    {
        using var factory = new ImageApiFactory();
        using var client = factory.CreateClient();

        var charResp = await client.PostAsJsonAsync("/api/v1/characters", new CharacterUpsertRequest
        {
            Name = "Nora",
            IsProtagonist = true
        });
        var protag = await charResp.Content.ReadFromJsonAsync<CharacterDto>(JsonOpts);

        var storyResp = await client.PostAsJsonAsync("/api/v1/stories", new StoryCreateRequest
        {
            Title = "Rebobinado y regeneración",
            Premise = "Premisa de prueba",
            VisualStyle = "realistic",
            ProtagonistCharacterId = protag!.Id
        });
        var story = await storyResp.Content.ReadFromJsonAsync<Story>(JsonOpts);

        // Open chapter (creates turn 0)
        var openResp = await client.PostAsJsonAsync($"/api/v1/stories/{story!.Id}/play/chapters/open", new OpenChapterRequest
        {
            GenerateOpeningScene = true
        });
        _ = await openResp.Content.ReadAsStringAsync();

        // Submit turn 1
        var turn1Resp = await client.PostAsJsonAsync($"/api/v1/stories/{story.Id}/play/turns/stream", new SubmitTurnRequest
        {
            PlayerText = "Avanzo hacia el muelle."
        });
        _ = await turn1Resp.Content.ReadAsStringAsync();

        // Verify PlayStateDto exposes ComfyUiReachable
        factory.ComfyHealthy = false;
        var playOffline = await client.GetFromJsonAsync<PlayStateDto>($"/api/v1/stories/{story.Id}/play", JsonOpts);
        Assert.False(playOffline!.ComfyUiReachable);

        factory.ComfyHealthy = true;
        var playOnline = await client.GetFromJsonAsync<PlayStateDto>($"/api/v1/stories/{story.Id}/play", JsonOpts);
        Assert.True(playOnline!.ComfyUiReachable);

        var chapter = playOnline.ActiveChapter!;
        Assert.Equal(2, chapter.Turns.Count);
        var turn0 = chapter.Turns[0];
        var turn1 = chapter.Turns[1];

        // Generate an image on turn 0 and an image on turn 1
        var gen0 = await client.PostAsJsonAsync($"/api/v1/stories/{story.Id}/chapters/{chapter.Id}/turns/{turn0.Id}/images", new { seed = 101L });
        _ = await gen0.Content.ReadAsStringAsync();
        var gen1 = await client.PostAsJsonAsync($"/api/v1/stories/{story.Id}/chapters/{chapter.Id}/turns/{turn1.Id}/images", new { seed = 202L });
        _ = await gen1.Content.ReadAsStringAsync();

        var chImagesBefore = await client.GetFromJsonAsync<List<StoryImage>>(
            $"/api/v1/stories/{story.Id}/chapters/{chapter.Id}/images", JsonOpts);
        Assert.Equal(2, chImagesBefore!.Count);
        var img1Before = chImagesBefore.Single(i => i.TurnId == turn1.Id);

        // Regenerate turn 1 -> stale image on turn 1 must be deleted (DB + disk), turn 0 image stays
        var regenResp = await client.PostAsync($"/api/v1/stories/{story.Id}/play/turns/last/regenerate", null);
        Assert.Equal(HttpStatusCode.OK, regenResp.StatusCode);
        _ = await regenResp.Content.ReadAsStringAsync();

        var chImagesAfterRegen = await client.GetFromJsonAsync<List<StoryImage>>(
            $"/api/v1/stories/{story.Id}/chapters/{chapter.Id}/images", JsonOpts);
        var remainingAfterRegen = Assert.Single(chImagesAfterRegen!);
        Assert.Equal(turn0.Id, remainingAfterRegen.TurnId);

        var oldImg1File = await client.GetAsync($"/api/v1/images/{img1Before.FilePath.Replace("images/", "")}");
        Assert.Equal(HttpStatusCode.NotFound, oldImg1File.StatusCode);

        // Generate a new image on turn 1, then rewind to turn 0 -> turn 1 image must be deleted (DB + disk)
        var gen1Again = await client.PostAsJsonAsync($"/api/v1/stories/{story.Id}/chapters/{chapter.Id}/turns/{turn1.Id}/images", new { seed = 303L });
        _ = await gen1Again.Content.ReadAsStringAsync();

        var turn1Images = await client.GetFromJsonAsync<List<StoryImage>>(
            $"/api/v1/stories/{story.Id}/chapters/{chapter.Id}/turns/{turn1.Id}/images", JsonOpts);
        var img1New = Assert.Single(turn1Images!);

        var rewindResp = await client.PostAsJsonAsync($"/api/v1/stories/{story.Id}/play/turns/rewind", new RewindTurnsRequest
        {
            TargetTurnNumber = 0
        });
        Assert.Equal(HttpStatusCode.OK, rewindResp.StatusCode);

        var chImagesAfterRewind = await client.GetFromJsonAsync<List<StoryImage>>(
            $"/api/v1/stories/{story.Id}/chapters/{chapter.Id}/images", JsonOpts);
        var remainingAfterRewind = Assert.Single(chImagesAfterRewind!);
        Assert.Equal(turn0.Id, remainingAfterRewind.TurnId);

        var rewoundFile = await client.GetAsync($"/api/v1/images/{img1New.FilePath.Replace("images/", "")}");
        Assert.Equal(HttpStatusCode.NotFound, rewoundFile.StatusCode);
    }
}
