using System.Text.Json;
using System.Text.Json.Serialization;
using Althes.Api.Options;
using Althes.Api.Services;
using Althes.Domain;
using Althes.Inference;
using Althes.Session;
using Microsoft.Extensions.Options;

namespace Althes.Api.Endpoints;

public sealed record GenerateTurnImageRequest
{
    /// <summary>Optional aspect ratio override ("landscape" or "square"). Defaults to the visual prompt builder's choice.</summary>
    public string? AspectRatio { get; init; }
    /// <summary>Optional explicit seed for reproducible rendering.</summary>
    public long? Seed { get; init; }
    /// <summary>Optional sampling step override.</summary>
    public int? Steps { get; init; }
}

public static class ImageEndpoints
{
    private static readonly JsonSerializerOptions SseJsonOpts = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Converters = { new JsonStringEnumConverter() }
    };

    private static readonly JsonSerializerOptions BodyJsonOpts = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };

    public static RouteGroupBuilder MapImageEndpoints(this RouteGroupBuilder api)
    {
        // ==========================================
        // Serve local stored images safely
        // ==========================================
        api.MapGet("/images/{*path}", (string path, HttpContext http, ILocalImageStorage imageStorage) =>
        {
            if (string.IsNullOrWhiteSpace(path))
                return Results.NotFound();

            var normalized = path.Replace('\\', '/').TrimStart('/');
            if (!normalized.StartsWith("images/", StringComparison.OrdinalIgnoreCase))
                normalized = "images/" + normalized;

            if (!imageStorage.TryGetFile(normalized, out var fullPath, out var contentType))
                return Results.NotFound();

            http.Response.Headers.CacheControl = "public, max-age=31536000, immutable";
            return Results.File(fullPath, contentType);
        });

        // ==========================================
        // Character portraits: multipart upload & primary toggle
        // ==========================================
        api.MapPost("/characters/{id}/portraits/upload", async (
            string id,
            HttpRequest request,
            IStoryRepository repo,
            ILocalImageStorage imageStorage,
            CancellationToken ct) =>
        {
            var character = await repo.GetCharacterAsync(id, ct);
            if (character is null)
                return Results.NotFound(new { error = "Personaje no encontrado." });

            if (!request.HasFormContentType)
                return Results.BadRequest(new { error = "Se esperaba una petición multipart/form-data con el campo 'file'." });

            var form = await request.ReadFormAsync(ct);
            var file = form.Files.GetFile("file") ?? form.Files.FirstOrDefault();
            if (file is null || file.Length == 0)
                return Results.BadRequest(new { error = "Selecciona una imagen válida (PNG, JPEG o WebP)." });

            var visualStyle = form["visualStyle"].ToString().Trim();
            if (string.IsNullOrWhiteSpace(visualStyle))
                visualStyle = "realistic";

            var existingPortraits = await repo.ListPortraitsAsync(id, ct);
            bool isPrimary;
            var rawPrimary = form["isPrimary"].ToString().Trim();
            if (!string.IsNullOrWhiteSpace(rawPrimary) && bool.TryParse(rawPrimary, out var parsedPrimary))
            {
                isPrimary = parsedPrimary;
            }
            else
            {
                isPrimary = !existingPortraits.Any(p =>
                    string.Equals(p.VisualStyle, visualStyle, StringComparison.OrdinalIgnoreCase) && p.IsPrimary);
            }

            var portraitId = $"port-{Guid.NewGuid():N}"[..17];
            StoredImageInfo stored;
            try
            {
                await using var stream = file.OpenReadStream();
                stored = await imageStorage.SaveAsync(
                    ext => ImagePathConvention.GetPortraitRelativePath(id, portraitId, ext),
                    stream,
                    ct);
            }
            catch (Exception ex) when (ex is InvalidDataException or InvalidOperationException)
            {
                return Results.BadRequest(new { error = ex.Message });
            }

            var portrait = new Portrait
            {
                Id = portraitId,
                CharacterId = id,
                VisualStyle = visualStyle,
                FilePath = stored.RelativePath,
                IsPrimary = isPrimary,
                CreatedAt = DateTimeOffset.UtcNow
            };

            await repo.SavePortraitAsync(portrait, ct);
            return Results.Created($"/api/v1/characters/{id}/portraits/{portrait.Id}", portrait);
        }).DisableAntiforgery();

        api.MapPut("/characters/{id}/portraits/{portraitId}/primary", async (
            string id,
            string portraitId,
            IStoryRepository repo,
            CancellationToken ct) =>
        {
            var portrait = await repo.GetPortraitAsync(portraitId, ct);
            if (portrait is null || !string.Equals(portrait.CharacterId, id, StringComparison.Ordinal))
                return Results.NotFound(new { error = "Retrato no encontrado." });

            var updated = portrait with { IsPrimary = true };
            await repo.SavePortraitAsync(updated, ct);
            return Results.Ok(updated);
        });

        // ==========================================
        // Library Location reference image: upload & delete
        // ==========================================
        api.MapPost("/locations/{id}/image", async (
            string id,
            HttpRequest request,
            IStoryRepository repo,
            ILocalImageStorage imageStorage,
            CancellationToken ct) =>
        {
            var existing = await repo.GetLocationAsync(id, ct);
            if (existing is null)
                return Results.NotFound(new { error = "Localización no encontrada." });

            if (!request.HasFormContentType)
                return Results.BadRequest(new { error = "Se esperaba una petición multipart/form-data con el campo 'file'." });

            var form = await request.ReadFormAsync(ct);
            var file = form.Files.GetFile("file") ?? form.Files.FirstOrDefault();
            if (file is null || file.Length == 0)
                return Results.BadRequest(new { error = "Selecciona una imagen válida (PNG, JPEG o WebP)." });

            var imageId = Guid.NewGuid().ToString("N")[..10];
            StoredImageInfo stored;
            try
            {
                await using var stream = file.OpenReadStream();
                stored = await imageStorage.SaveAsync(
                    ext => ImagePathConvention.GetLocationImageRelativePath(id, imageId, ext),
                    stream,
                    ct);
            }
            catch (Exception ex) when (ex is InvalidDataException or InvalidOperationException)
            {
                return Results.BadRequest(new { error = ex.Message });
            }

            var previousPath = existing.ReferenceImagePath;
            var updated = existing with
            {
                ReferenceImagePath = stored.RelativePath,
                UpdatedAt = DateTimeOffset.UtcNow
            };

            await repo.SaveLocationAsync(updated, ct);
            if (!string.IsNullOrWhiteSpace(previousPath) &&
                !string.Equals(previousPath, stored.RelativePath, StringComparison.OrdinalIgnoreCase))
            {
                imageStorage.DeleteFile(previousPath);
            }

            return Results.Ok(updated);
        }).DisableAntiforgery();

        api.MapDelete("/locations/{id}/image", async (
            string id,
            IStoryRepository repo,
            ILocalImageStorage imageStorage,
            CancellationToken ct) =>
        {
            var existing = await repo.GetLocationAsync(id, ct);
            if (existing is null)
                return Results.NotFound(new { error = "Localización no encontrada." });

            var previousPath = existing.ReferenceImagePath;
            var updated = existing with
            {
                ReferenceImagePath = null,
                UpdatedAt = DateTimeOffset.UtcNow
            };

            await repo.SaveLocationAsync(updated, ct);
            imageStorage.DeleteFile(previousPath);
            return Results.Ok(updated);
        });

        // ==========================================
        // Story Location reference image: upload & delete
        // ==========================================
        api.MapPost("/stories/{storyId}/locations/{locId}/image", async (
            string storyId,
            string locId,
            HttpRequest request,
            IStoryRepository repo,
            ILocalImageStorage imageStorage,
            CancellationToken ct) =>
        {
            var existing = await repo.GetStoryLocationAsync(locId, ct);
            if (existing is null || !string.Equals(existing.StoryId, storyId, StringComparison.Ordinal))
                return Results.NotFound(new { error = "Localización de historia no encontrada." });

            if (!request.HasFormContentType)
                return Results.BadRequest(new { error = "Se esperaba una petición multipart/form-data con el campo 'file'." });

            var form = await request.ReadFormAsync(ct);
            var file = form.Files.GetFile("file") ?? form.Files.FirstOrDefault();
            if (file is null || file.Length == 0)
                return Results.BadRequest(new { error = "Selecciona una imagen válida (PNG, JPEG o WebP)." });

            var imageId = Guid.NewGuid().ToString("N")[..10];
            StoredImageInfo stored;
            try
            {
                await using var stream = file.OpenReadStream();
                stored = await imageStorage.SaveAsync(
                    ext => ImagePathConvention.GetStoryLocationImageRelativePath(storyId, locId, imageId, ext),
                    stream,
                    ct);
            }
            catch (Exception ex) when (ex is InvalidDataException or InvalidOperationException)
            {
                return Results.BadRequest(new { error = ex.Message });
            }

            var previousPath = existing.ReferenceImagePath;
            var updated = existing with
            {
                ReferenceImagePath = stored.RelativePath,
                EditedByUser = true,
                UpdatedAt = DateTimeOffset.UtcNow
            };

            await repo.SaveStoryLocationAsync(updated, ct);
            if (!string.IsNullOrWhiteSpace(previousPath) &&
                !string.Equals(previousPath, stored.RelativePath, StringComparison.OrdinalIgnoreCase))
            {
                imageStorage.DeleteFile(previousPath);
            }

            return Results.Ok(updated);
        }).DisableAntiforgery();

        api.MapDelete("/stories/{storyId}/locations/{locId}/image", async (
            string storyId,
            string locId,
            IStoryRepository repo,
            ILocalImageStorage imageStorage,
            CancellationToken ct) =>
        {
            var existing = await repo.GetStoryLocationAsync(locId, ct);
            if (existing is null || !string.Equals(existing.StoryId, storyId, StringComparison.Ordinal))
                return Results.NotFound(new { error = "Localización de historia no encontrada." });

            var previousPath = existing.ReferenceImagePath;
            var updated = existing with
            {
                ReferenceImagePath = null,
                EditedByUser = true,
                UpdatedAt = DateTimeOffset.UtcNow
            };

            await repo.SaveStoryLocationAsync(updated, ct);
            imageStorage.DeleteFile(previousPath);
            return Results.Ok(updated);
        });

        // ==========================================
        // Turn & Chapter scene images: list, generate (SSE), cancel, delete
        // ==========================================
        api.MapGet("/stories/{storyId}/chapters/{chapterId}/images", async (
            string storyId,
            string chapterId,
            IStoryRepository repo,
            CancellationToken ct) =>
        {
            var chapter = await repo.GetChapterAsync(chapterId, ct);
            if (chapter is null || !string.Equals(chapter.StoryId, storyId, StringComparison.Ordinal))
                return Results.NotFound(new { error = "Capítulo no encontrado." });

            var images = await repo.ListImagesByChapterAsync(chapterId, ct);
            return Results.Ok(images);
        });

        api.MapGet("/stories/{storyId}/chapters/{chapterId}/turns/{turnId}/images", async (
            string storyId,
            string chapterId,
            string turnId,
            IStoryRepository repo,
            CancellationToken ct) =>
        {
            var chapter = await repo.GetChapterAsync(chapterId, ct);
            if (chapter is null || !string.Equals(chapter.StoryId, storyId, StringComparison.Ordinal))
                return Results.NotFound(new { error = "Capítulo no encontrado." });

            var turns = await repo.ListTurnsAsync(chapterId, includeDiscarded: false, ct);
            if (!turns.Any(t => string.Equals(t.Id, turnId, StringComparison.Ordinal)))
                return Results.NotFound(new { error = "Turno no encontrado." });

            var images = await repo.ListImagesByTurnAsync(turnId, ct);
            return Results.Ok(images);
        });

        api.MapPost("/stories/{storyId}/chapters/{chapterId}/turns/{turnId}/images", async (
            string storyId,
            string chapterId,
            string turnId,
            HttpContext http,
            IStoryRepository repo,
            ILocalImageStorage imageStorage,
            IInferenceCoordinator coordinator,
            IImageGenerator imageGenerator,
            VisualPromptBuilder visualPromptBuilder,
            PlaySessionManager sessionManager,
            ImageGenerationTracker tracker,
            IOptions<AlthesApiOptions> opts,
            ILoggerFactory loggerFactory,
            CancellationToken ct) =>
        {
            var logger = loggerFactory.CreateLogger("Althes.Api.ImageEndpoints");
            var cfg = opts.Value;

            GenerateTurnImageRequest? req = null;
            if (http.Request.ContentLength is > 0 &&
                http.Request.ContentType is not null &&
                http.Request.ContentType.Contains("application/json", StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    req = await JsonSerializer.DeserializeAsync<GenerateTurnImageRequest>(
                        http.Request.Body, BodyJsonOpts, ct);
                }
                catch (JsonException)
                {
                    http.Response.StatusCode = StatusCodes.Status400BadRequest;
                    await http.Response.WriteAsJsonAsync(new { error = "Cuerpo JSON inválido." }, SseJsonOpts, ct);
                    return;
                }
            }

            var story = await repo.GetStoryAsync(storyId, ct);
            if (story is null)
            {
                http.Response.StatusCode = StatusCodes.Status404NotFound;
                await http.Response.WriteAsJsonAsync(new { error = "Historia no encontrada." }, SseJsonOpts, ct);
                return;
            }

            var chapter = await repo.GetChapterAsync(chapterId, ct);
            if (chapter is null || !string.Equals(chapter.StoryId, storyId, StringComparison.Ordinal))
            {
                http.Response.StatusCode = StatusCodes.Status404NotFound;
                await http.Response.WriteAsJsonAsync(new { error = "Capítulo no encontrado." }, SseJsonOpts, ct);
                return;
            }

            var turns = await repo.ListTurnsAsync(chapterId, includeDiscarded: false, ct);
            var targetTurn = turns.FirstOrDefault(t => string.Equals(t.Id, turnId, StringComparison.Ordinal));
            if (targetTurn is null)
            {
                http.Response.StatusCode = StatusCodes.Status404NotFound;
                await http.Response.WriteAsJsonAsync(new { error = "Turno no encontrado." }, SseJsonOpts, ct);
                return;
            }

            // Fail fast before opening SSE if ComfyUI is not reachable
            bool comfyHealthy;
            try
            {
                using var healthCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
                healthCts.CancelAfter(TimeSpan.FromSeconds(3));
                comfyHealthy = await imageGenerator.IsHealthyAsync(healthCts.Token);
            }
            catch
            {
                comfyHealthy = false;
            }

            if (!comfyHealthy)
            {
                http.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
                await http.Response.WriteAsJsonAsync(
                    new { error = $"ComfyUI no responde en {cfg.ComfyUiBaseUrl}. Inicia ComfyUI antes de ilustrar una escena." },
                    SseJsonOpts,
                    ct);
                return;
            }

            if (!tracker.TryBegin(turnId, ct, out var genCts) || genCts is null)
            {
                http.Response.StatusCode = StatusCodes.Status409Conflict;
                await http.Response.WriteAsJsonAsync(
                    new { error = "Ya hay una ilustración en curso para este turno." },
                    SseJsonOpts,
                    ct);
                return;
            }

            PrepareSseResponse(http);
            var storyLock = sessionManager.GetStoryLock(storyId);
            var genToken = genCts.Token;

            var imageId = $"img-{Guid.NewGuid():N}"[..16];
            var visualStyle = string.IsNullOrWhiteSpace(story.VisualStyle) ? "realistic" : story.VisualStyle.Trim();
            var record = new StoryImage
            {
                Id = imageId,
                StoryId = storyId,
                TurnId = turnId,
                FilePath = string.Empty,
                VisualStyle = visualStyle,
                Model = imageGenerator.Name,
                Status = ImageStatus.Pending,
                CreatedAt = DateTimeOffset.UtcNow
            };

            bool lockAcquired = false;
            try
            {
                await storyLock.WaitAsync(genToken);
                lockAcquired = true;

                await repo.SaveImageAsync(record, genToken);

                var cast = await repo.ListCastMembersAsync(storyId, includeMerged: false, genToken);
                var locations = await repo.ListStoryLocationsAsync(storyId, genToken);
                var primaryPortraits = await LoadPrimaryPortraitsAsync(repo, imageStorage, cast, visualStyle, genToken);

                var precedingTurns = turns
                    .Where(t => t.TurnNumber < targetTurn.TurnNumber)
                    .OrderBy(t => t.TurnNumber)
                    .TakeLast(3)
                    .ToList();

                var promptContext = new VisualPromptContext
                {
                    Story = story,
                    TargetTurn = targetTurn,
                    PrecedingTurns = precedingTurns,
                    Cast = cast,
                    Locations = locations,
                    PrimaryPortraitsByCharacterId = primaryPortraits
                };

                var finalImage = await coordinator.ExecuteImageWorkflowAsync<VisualPromptResult, StoryImage>(
                    textModel: cfg.DefaultModel,
                    kvCacheFilename: cfg.KvCacheFilename,
                    prepareWhileTextLoaded: async (llm, token) =>
                    {
                        var promptResult = await visualPromptBuilder.BuildAsync(
                            llm,
                            promptContext,
                            cfg.DefaultModel,
                            enableThinking: false,
                            ct: token);

                        record = record with
                        {
                            Prompt = promptResult.EnglishPrompt,
                            CastMemberIds = promptResult.SelectedCastMemberIds,
                            StoryLocationId = promptResult.SelectedLocationId,
                            ReferenceImages = promptResult.ResolvedReferences.Select(r => r.RelativePath).ToList(),
                            Width = promptResult.Width,
                            Height = promptResult.Height,
                            UseNsfwLora = promptResult.UseNsfwLora,
                            Status = ImageStatus.Generating
                        };
                        await repo.SaveImageAsync(record, token);

                        await SafeWriteSseEventAsync(http, "prompt", new
                        {
                            imageId = record.Id,
                            englishPrompt = promptResult.EnglishPrompt,
                            selectedCastMemberIds = promptResult.SelectedCastMemberIds,
                            selectedLocationId = promptResult.SelectedLocationId,
                            useNsfwLora = promptResult.UseNsfwLora,
                            width = promptResult.Width,
                            height = promptResult.Height,
                            reasoning = promptResult.Reasoning,
                            references = promptResult.ResolvedReferences.Select(r => new
                            {
                                role = r.Role.ToString(),
                                entityId = r.EntityId,
                                entityName = r.EntityName,
                                relativePath = r.RelativePath,
                                megapixels = r.Megapixels
                            })
                        }, token);

                        return promptResult;
                    },
                    runImageGeneration: async (promptResult, token) =>
                    {
                        var (width, height) = ResolveDimensions(req?.AspectRatio, promptResult.Width, promptResult.Height);
                        var references = new List<ImageReferenceInput>();
                        foreach (var resolved in promptResult.ResolvedReferences)
                        {
                            if (imageStorage.TryGetFile(resolved.RelativePath, out var fullPath, out _))
                            {
                                references.Add(new ImageReferenceInput
                                {
                                    FilePath = fullPath,
                                    FileName = Path.GetFileName(fullPath),
                                    Role = resolved.Role,
                                    Megapixels = resolved.Megapixels
                                });
                            }
                        }

                        var genRequest = new ImageGenerationRequest
                        {
                            Prompt = promptResult.EnglishPrompt,
                            VisualStyle = visualStyle,
                            Width = width,
                            Height = height,
                            Steps = req?.Steps,
                            Seed = req?.Seed,
                            UseNsfwLora = promptResult.UseNsfwLora,
                            FilenamePrefix = $"althes_{storyId}_ch{chapter.Number:D3}_t{targetTurn.TurnNumber:D3}",
                            References = references
                        };

                        var genResult = await imageGenerator.GenerateAsync(
                            genRequest,
                            onProgress: async progress =>
                            {
                                await SafeWriteSseEventAsync(http, "progress", new
                                {
                                    stage = progress.Stage,
                                    currentStep = progress.CurrentStep,
                                    totalSteps = progress.TotalSteps,
                                    message = progress.Message
                                }, token);
                            },
                            ct: token);

                        await using var imgStream = new MemoryStream(genResult.ImageBytes, writable: false);
                        var stored = await imageStorage.SaveAsync(
                            ext => ImagePathConvention.GetSceneImageRelativePath(storyId, chapter.Number, imageId, ext),
                            imgStream,
                            token);

                        record = record with
                        {
                            FilePath = stored.RelativePath,
                            Seed = genResult.Seed,
                            WorkflowName = genResult.WorkflowName,
                            Width = genResult.Width,
                            Height = genResult.Height,
                            UseNsfwLora = genResult.UseNsfwLora,
                            DurationMs = genResult.DurationMs,
                            Status = ImageStatus.Ready,
                            ErrorMessage = null
                        };
                        await repo.SaveImageAsync(record, token);
                        return record;
                    },
                    onImageReadyBeforeRestore: async readyImage =>
                    {
                        await SafeWriteSseEventAsync(http, "image", readyImage, CancellationToken.None);
                    },
                    onPhaseChanged: async phase =>
                    {
                        await SafeWriteSseEventAsync(http, "phase", new
                        {
                            phase = phase.ToString(),
                            message = FormatPhaseMessage(phase)
                        }, CancellationToken.None);
                    },
                    ct: genToken);

                await SafeWriteSseEventAsync(http, "done", new { image = finalImage }, CancellationToken.None);
            }
            catch (OperationCanceledException)
            {
                logger.LogInformation("Scene image generation cancelled for story {StoryId}, turn {TurnId}.", storyId, turnId);
                record = record with { Status = ImageStatus.Cancelled, ErrorMessage = "Generación cancelada por el usuario." };
                await repo.SaveImageAsync(record, CancellationToken.None);
                await SafeWriteSseEventAsync(http, "cancelled", new { imageId = record.Id, message = "Generación cancelada." }, CancellationToken.None);
            }
            catch (HttpRequestException ex)
            {
                logger.LogError(ex, "Scene image generation HTTP error for story {StoryId}, turn {TurnId}.", storyId, turnId);
                var msg = "Error de comunicación con el motor local (llama-server o ComfyUI).";
                record = record with { Status = ImageStatus.Failed, ErrorMessage = $"{msg} {ex.Message}" };
                await repo.SaveImageAsync(record, CancellationToken.None);
                await SafeWriteSseEventAsync(http, "error", new { error = msg, details = ex.Message }, CancellationToken.None);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Scene image generation failed unexpectedly for story {StoryId}, turn {TurnId}.", storyId, turnId);
                record = record with { Status = ImageStatus.Failed, ErrorMessage = ex.Message };
                await repo.SaveImageAsync(record, CancellationToken.None);
                await SafeWriteSseEventAsync(http, "error", new { error = ex.Message }, CancellationToken.None);
            }
            finally
            {
                if (lockAcquired)
                    storyLock.Release();
                tracker.End(turnId, genCts);
            }
        });

        api.MapPost("/stories/{storyId}/chapters/{chapterId}/turns/{turnId}/images/cancel", async (
            string storyId,
            string chapterId,
            string turnId,
            IStoryRepository repo,
            IImageGenerator imageGenerator,
            ImageGenerationTracker tracker,
            CancellationToken ct) =>
        {
            var chapter = await repo.GetChapterAsync(chapterId, ct);
            if (chapter is null || !string.Equals(chapter.StoryId, storyId, StringComparison.Ordinal))
                return Results.NotFound(new { error = "Capítulo no encontrado." });

            var cancelled = tracker.TryCancel(turnId);
            if (!cancelled)
                return Results.NotFound(new { error = "No hay ninguna generación activa para este turno." });

            try
            {
                using var interruptCts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
                await imageGenerator.InterruptAsync(interruptCts.Token);
            }
            catch
            {
                // Best-effort interrupt; token cancellation already stops the pipeline
            }

            return Results.Ok(new { cancelled = true, turnId });
        });

        api.MapDelete("/stories/{storyId}/chapters/{chapterId}/turns/{turnId}/images/{imageId}", async (
            string storyId,
            string chapterId,
            string turnId,
            string imageId,
            IStoryRepository repo,
            ILocalImageStorage imageStorage,
            CancellationToken ct) =>
        {
            var image = await repo.GetImageAsync(imageId, ct);
            if (image is null ||
                !string.Equals(image.StoryId, storyId, StringComparison.Ordinal) ||
                !string.Equals(image.TurnId, turnId, StringComparison.Ordinal))
            {
                return Results.NotFound(new { error = "Imagen no encontrada." });
            }

            var chapter = await repo.GetChapterAsync(chapterId, ct);
            if (chapter is null || !string.Equals(chapter.StoryId, storyId, StringComparison.Ordinal))
                return Results.NotFound(new { error = "Capítulo no encontrado." });

            await repo.DeleteImageAsync(imageId, ct);
            imageStorage.DeleteFile(image.FilePath);
            return Results.NoContent();
        });

        return api;
    }

    private static async Task<IReadOnlyDictionary<string, Portrait>> LoadPrimaryPortraitsAsync(
        IStoryRepository repo,
        ILocalImageStorage imageStorage,
        IReadOnlyList<CastMember> cast,
        string visualStyle,
        CancellationToken ct)
    {
        var result = new Dictionary<string, Portrait>(StringComparer.Ordinal);
        var sourceIds = cast
            .Where(c => !string.IsNullOrWhiteSpace(c.SourceCharacterId))
            .Select(c => c.SourceCharacterId!)
            .Distinct(StringComparer.Ordinal);

        foreach (var charId in sourceIds)
        {
            var portraits = await repo.ListPortraitsAsync(charId, ct);
            var existingOnDisk = portraits
                .Where(p => !string.IsNullOrWhiteSpace(p.FilePath) && imageStorage.TryGetFile(p.FilePath, out _, out _))
                .ToList();

            if (existingOnDisk.Count == 0)
                continue;

            var chosen =
                existingOnDisk.FirstOrDefault(p =>
                    string.Equals(p.VisualStyle, visualStyle, StringComparison.OrdinalIgnoreCase) && p.IsPrimary)
                ?? existingOnDisk.FirstOrDefault(p => p.IsPrimary)
                ?? existingOnDisk.First();

            result[charId] = chosen;
        }

        return result;
    }

    private static (int Width, int Height) ResolveDimensions(string? aspectRatioOverride, int defaultWidth, int defaultHeight)
    {
        if (string.Equals(aspectRatioOverride, "square", StringComparison.OrdinalIgnoreCase))
            return (1024, 1024);
        if (string.Equals(aspectRatioOverride, "landscape", StringComparison.OrdinalIgnoreCase))
            return (1152, 768);
        return (defaultWidth, defaultHeight);
    }

    private static string FormatPhaseMessage(ImageSwapPhase phase) => phase switch
    {
        ImageSwapPhase.SavingKvCache => "Guardando caché de contexto del narrador...",
        ImageSwapPhase.BuildingVisualPrompt => "Construyendo prompt visual de la escena...",
        ImageSwapPhase.UnloadingTextModel => "Cambiando GPU al generador de imágenes...",
        ImageSwapPhase.GeneratingImage => "Renderizando escena en ComfyUI...",
        ImageSwapPhase.RestoringTextModel => "Restaurando narrador en GPU...",
        ImageSwapPhase.Completed => "Ilustración completada.",
        _ => phase.ToString()
    };

    private static void PrepareSseResponse(HttpContext http)
    {
        http.Response.StatusCode = StatusCodes.Status200OK;
        http.Response.Headers.ContentType = "text/event-stream; charset=utf-8";
        http.Response.Headers.CacheControl = "no-cache";
        http.Response.Headers.Connection = "keep-alive";
        http.Response.Headers["X-Accel-Buffering"] = "no";
    }

    private static async Task SafeWriteSseEventAsync(HttpContext http, string eventName, object payload, CancellationToken ct)
    {
        if (http.RequestAborted.IsCancellationRequested)
            return;

        try
        {
            var json = JsonSerializer.Serialize(payload, SseJsonOpts);
            await http.Response.WriteAsync($"event: {eventName}\ndata: {json}\n\n", ct);
            await http.Response.Body.FlushAsync(ct);
        }
        catch
        {
            // Client disconnected while writing SSE
        }
    }
}
