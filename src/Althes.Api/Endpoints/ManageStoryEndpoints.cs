using Althes.Api.Contracts;
using Althes.Api.Options;
using Althes.Domain;
using Althes.Session;
using Microsoft.Extensions.Options;

namespace Althes.Api.Endpoints;

public static class ManageStoryEndpoints
{
    public static RouteGroupBuilder MapManageStoryEndpoints(this RouteGroupBuilder api)
    {
        // Full spoiler-aware inspector snapshot
        api.MapGet("/stories/{id}/manage", async (string id, IStoryRepository repo, CancellationToken ct) =>
        {
            var story = await repo.GetStoryAsync(id, ct);
            if (story is null) return Results.NotFound(new { error = "Historia no encontrada." });

            var cast = await repo.ListCastMembersAsync(id, includeMerged: true, ct);
            var locs = await repo.ListStoryLocationsAsync(id, ct);
            var goals = await repo.ListGoalsAsync(id, ct);
            var facts = await repo.ListFactsAsync(id, activeOnly: false, ct);
            var events = await repo.ListEventsAsync(id, includeSecrets: true, ct);
            var conflicts = await repo.ListConflictsAsync(id, includeHidden: true, ct);
            var chapters = await repo.ListChaptersAsync(id, ct);

            var factsById = facts.ToDictionary(f => f.Id, StringComparer.Ordinal);
            var conflictDetails = conflicts.Select(c =>
            {
                factsById.TryGetValue(c.ExistingFactId, out var existingFact);
                return new ConflictDetailDto
                {
                    Conflict = c,
                    ExistingFactText = existingFact?.Text ?? "(hecho original no encontrado)",
                    ExistingFactIsSecret = existingFact?.IsSecret ?? c.IsHidden
                };
            }).ToList();

            return Results.Ok(new StoryManageDto
            {
                Story = story,
                Cast = cast,
                Locations = locs,
                Goals = goals,
                Facts = facts,
                Events = events,
                Conflicts = conflictDetails,
                Chapters = chapters.Select(c => new SafeChapterSummaryDto
                {
                    Id = c.Id,
                    Number = c.Number,
                    Title = c.Title,
                    Status = c.Status,
                    OpeningSituation = c.OpeningSituation,
                    Summary = c.Summary,
                    CreatedAt = c.CreatedAt,
                    ClosedAt = c.ClosedAt
                }).ToList()
            });
        });

        // ==========================================
        // Cast management
        // ==========================================

        api.MapPost("/stories/{id}/cast", async (string id, CastMemberCreateRequest req, IStoryRepository repo, CancellationToken ct) =>
        {
            var story = await repo.GetStoryAsync(id, ct);
            if (story is null) return Results.NotFound(new { error = "Historia no encontrada." });

            var now = DateTimeOffset.UtcNow;
            CastMember member;

            if (!string.IsNullOrWhiteSpace(req.SourceCharacterId))
            {
                var libChar = await repo.GetCharacterAsync(req.SourceCharacterId, ct);
                if (libChar is null)
                    return Results.BadRequest(new { error = "El personaje de biblioteca seleccionado no existe." });

                if (libChar.IsProtagonist && req.Role != CastRole.Protagonist)
                    return Results.BadRequest(new { error = $"«{libChar.Name}» es un protagonista y no puede añadirse como NPC." });

                if (!libChar.IsProtagonist && req.Role == CastRole.Protagonist)
                    return Results.BadRequest(new { error = $"«{libChar.Name}» no está marcado como protagonista en la biblioteca." });

                member = new CastMember
                {
                    Id = $"cast-{Guid.NewGuid():N}"[..17],
                    StoryId = id,
                    SourceCharacterId = libChar.Id,
                    Name = libChar.Name,
                    Role = req.Role,
                    Status = req.Status,
                    CurrentLocationId = req.CurrentLocationId,
                    ShortDescription = libChar.ShortDescription,
                    Personality = libChar.Personality,
                    Preferences = libChar.Preferences,
                    WayOfSpeaking = libChar.WayOfSpeaking,
                    PhysicalAppearance = libChar.PhysicalAppearance,
                    EditedByUser = true,
                    CreatedAt = now,
                    UpdatedAt = now
                };
            }
            else
            {
                if (string.IsNullOrWhiteSpace(req.Name))
                    return Results.BadRequest(new { error = "El nombre del personaje es obligatorio." });

                member = new CastMember
                {
                    Id = $"cast-{Guid.NewGuid():N}"[..17],
                    StoryId = id,
                    SourceCharacterId = null,
                    Name = req.Name.Trim(),
                    Role = req.Role,
                    Status = req.Status,
                    CurrentLocationId = req.CurrentLocationId,
                    ShortDescription = req.ShortDescription.Trim(),
                    Personality = req.Personality.Trim(),
                    Preferences = req.Preferences.Trim(),
                    WayOfSpeaking = req.WayOfSpeaking.Trim(),
                    PhysicalAppearance = req.PhysicalAppearance.Trim(),
                    EditedByUser = true,
                    CreatedAt = now,
                    UpdatedAt = now
                };
            }

            await repo.SaveCastMemberAsync(member, ct);
            return Results.Created($"/api/v1/stories/{id}/cast/{member.Id}", member);
        });

        api.MapPut("/stories/{id}/cast/{castId}", async (string id, string castId, CastMemberUpdateRequest req, IStoryRepository repo, CancellationToken ct) =>
        {
            var existing = await repo.GetCastMemberAsync(castId, ct);
            if (existing is null || existing.StoryId != id)
                return Results.NotFound(new { error = "Personaje de reparto no encontrado." });

            if (string.IsNullOrWhiteSpace(req.Name))
                return Results.BadRequest(new { error = "El nombre es obligatorio." });

            var updated = existing with
            {
                Name = req.Name.Trim(),
                Status = req.Status,
                CurrentLocationId = string.IsNullOrWhiteSpace(req.CurrentLocationId) ? null : req.CurrentLocationId,
                ShortDescription = req.ShortDescription.Trim(),
                Personality = req.Personality.Trim(),
                Preferences = req.Preferences.Trim(),
                WayOfSpeaking = req.WayOfSpeaking.Trim(),
                PhysicalAppearance = req.PhysicalAppearance.Trim(),
                EditedByUser = true,
                UpdatedAt = DateTimeOffset.UtcNow
            };

            await repo.SaveCastMemberAsync(updated, ct);
            return Results.Ok(updated);
        });

        api.MapDelete("/stories/{id}/cast/{castId}", async (string id, string castId, IStoryRepository repo, CancellationToken ct) =>
        {
            var existing = await repo.GetCastMemberAsync(castId, ct);
            if (existing is null || existing.StoryId != id)
                return Results.NotFound(new { error = "Personaje de reparto no encontrado." });
            if (existing.Role == CastRole.Protagonist)
                return Results.BadRequest(new { error = "No se puede eliminar al protagonista de la historia." });

            await repo.DeleteCastMemberAsync(castId, ct);
            return Results.NoContent();
        });

        // Promote story-invented cast member back to reusable library
        api.MapPost("/stories/{id}/cast/{castId}/promote-to-library", async (string id, string castId, IStoryRepository repo, CancellationToken ct) =>
        {
            var member = await repo.GetCastMemberAsync(castId, ct);
            if (member is null || member.StoryId != id)
                return Results.NotFound(new { error = "Personaje de reparto no encontrado." });

            var now = DateTimeOffset.UtcNow;
            var libraryChar = new Character
            {
                Id = $"char-{Guid.NewGuid():N}"[..17],
                Name = member.Name,
                IsProtagonist = member.Role == CastRole.Protagonist,
                ShortDescription = member.ShortDescription,
                Personality = member.Personality,
                Preferences = member.Preferences,
                WayOfSpeaking = member.WayOfSpeaking,
                PhysicalAppearance = member.PhysicalAppearance,
                Tags = [],
                CreatedAt = now,
                UpdatedAt = now
            };

            await repo.SaveCharacterAsync(libraryChar, ct);
            await repo.SaveCastMemberAsync(member with { SourceCharacterId = libraryChar.Id, UpdatedAt = now }, ct);

            return Results.Created($"/api/v1/characters/{libraryChar.Id}", libraryChar);
        });

        // ==========================================
        // Story Locations management
        // ==========================================

        api.MapPost("/stories/{id}/locations", async (string id, StoryLocationCreateRequest req, IStoryRepository repo, ILocalImageStorage imageStorage, CancellationToken ct) =>
        {
            var story = await repo.GetStoryAsync(id, ct);
            if (story is null) return Results.NotFound(new { error = "Historia no encontrada." });

            var now = DateTimeOffset.UtcNow;
            StoryLocation storyLoc;

            if (!string.IsNullOrWhiteSpace(req.SourceLocationId))
            {
                var libLoc = await repo.GetLocationAsync(req.SourceLocationId, ct);
                if (libLoc is null)
                    return Results.BadRequest(new { error = "La localización de biblioteca no existe." });

                var slocId = $"sloc-{Guid.NewGuid():N}"[..17];
                var copiedImagePath = await imageStorage.CopyAsync(
                    libLoc.ReferenceImagePath,
                    ext => ImagePathConvention.GetStoryLocationImageRelativePath(id, slocId, Guid.NewGuid().ToString("N")[..8], ext),
                    ct);

                storyLoc = new StoryLocation
                {
                    Id = slocId,
                    StoryId = id,
                    SourceLocationId = libLoc.Id,
                    Name = libLoc.Name,
                    Description = libLoc.Description,
                    Atmosphere = libLoc.Atmosphere,
                    NotableElements = libLoc.NotableElements,
                    ReferenceImagePath = copiedImagePath,
                    Discovered = req.Discovered,
                    EditedByUser = true,
                    CreatedAt = now,
                    UpdatedAt = now
                };
            }
            else
            {
                if (string.IsNullOrWhiteSpace(req.Name))
                    return Results.BadRequest(new { error = "El nombre de la localización es obligatorio." });

                storyLoc = new StoryLocation
                {
                    Id = $"sloc-{Guid.NewGuid():N}"[..17],
                    StoryId = id,
                    SourceLocationId = null,
                    Name = req.Name.Trim(),
                    Description = req.Description.Trim(),
                    Atmosphere = req.Atmosphere.Trim(),
                    NotableElements = req.NotableElements.Trim(),
                    Discovered = req.Discovered,
                    EditedByUser = true,
                    CreatedAt = now,
                    UpdatedAt = now
                };
            }

            await repo.SaveStoryLocationAsync(storyLoc, ct);
            return Results.Created($"/api/v1/stories/{id}/locations/{storyLoc.Id}", storyLoc);
        });

        api.MapPut("/stories/{id}/locations/{locId}", async (string id, string locId, StoryLocationUpdateRequest req, IStoryRepository repo, CancellationToken ct) =>
        {
            var existing = await repo.GetStoryLocationAsync(locId, ct);
            if (existing is null || existing.StoryId != id)
                return Results.NotFound(new { error = "Localización de historia no encontrada." });
            if (string.IsNullOrWhiteSpace(req.Name))
                return Results.BadRequest(new { error = "El nombre es obligatorio." });

            var updated = existing with
            {
                Name = req.Name.Trim(),
                Description = req.Description.Trim(),
                Atmosphere = req.Atmosphere.Trim(),
                NotableElements = req.NotableElements.Trim(),
                Discovered = req.Discovered,
                EditedByUser = true,
                UpdatedAt = DateTimeOffset.UtcNow
            };

            await repo.SaveStoryLocationAsync(updated, ct);
            return Results.Ok(updated);
        });

        api.MapDelete("/stories/{id}/locations/{locId}", async (string id, string locId, IStoryRepository repo, ILocalImageStorage imageStorage, CancellationToken ct) =>
        {
            var existing = await repo.GetStoryLocationAsync(locId, ct);
            if (existing is null || existing.StoryId != id)
                return Results.NotFound(new { error = "Localización de historia no encontrada." });

            await repo.DeleteStoryLocationAsync(locId, ct);
            imageStorage.DeleteFile(existing.ReferenceImagePath);
            return Results.NoContent();
        });

        api.MapPost("/stories/{id}/locations/{locId}/promote-to-library", async (string id, string locId, IStoryRepository repo, ILocalImageStorage imageStorage, CancellationToken ct) =>
        {
            var storyLoc = await repo.GetStoryLocationAsync(locId, ct);
            if (storyLoc is null || storyLoc.StoryId != id)
                return Results.NotFound(new { error = "Localización de historia no encontrada." });

            var now = DateTimeOffset.UtcNow;
            var libLocId = $"loc-{Guid.NewGuid():N}"[..16];
            var copiedImagePath = await imageStorage.CopyAsync(
                storyLoc.ReferenceImagePath,
                ext => ImagePathConvention.GetLocationImageRelativePath(libLocId, Guid.NewGuid().ToString("N")[..8], ext),
                ct);
            var libLoc = new Location
            {
                Id = libLocId,
                Name = storyLoc.Name,
                Description = storyLoc.Description,
                Atmosphere = storyLoc.Atmosphere,
                NotableElements = storyLoc.NotableElements,
                ReferenceImagePath = copiedImagePath,
                Tags = [],
                CreatedAt = now,
                UpdatedAt = now
            };

            await repo.SaveLocationAsync(libLoc, ct);
            await repo.SaveStoryLocationAsync(storyLoc with { SourceLocationId = libLoc.Id, UpdatedAt = now }, ct);

            return Results.Created($"/api/v1/locations/{libLoc.Id}", libLoc);
        });

        // ==========================================
        // Goals CRUD & AI generation
        // ==========================================

        api.MapPost("/stories/{id}/goals", async (string id, GoalCreateRequest req, IStoryRepository repo, CancellationToken ct) =>
        {
            var story = await repo.GetStoryAsync(id, ct);
            if (story is null) return Results.NotFound(new { error = "Historia no encontrada." });
            if (string.IsNullOrWhiteSpace(req.Text))
                return Results.BadRequest(new { error = "El texto del objetivo es obligatorio." });

            var now = DateTimeOffset.UtcNow;
            var goal = new Goal
            {
                Id = $"goal-{Guid.NewGuid():N}"[..17],
                StoryId = id,
                Level = req.Level,
                ParentGoalId = string.IsNullOrWhiteSpace(req.ParentGoalId) ? null : req.ParentGoalId,
                Text = req.Text.Trim(),
                Status = req.Status,
                EditedByUser = true,
                CreatedAt = now,
                UpdatedAt = now
            };

            await repo.SaveGoalAsync(goal, ct);
            return Results.Created($"/api/v1/stories/{id}/goals/{goal.Id}", goal);
        });

        api.MapPut("/stories/{id}/goals/{goalId}", async (string id, string goalId, GoalUpdateRequest req, IStoryRepository repo, CancellationToken ct) =>
        {
            var existing = await repo.GetGoalAsync(goalId, ct);
            if (existing is null || existing.StoryId != id)
                return Results.NotFound(new { error = "Objetivo no encontrado." });
            if (string.IsNullOrWhiteSpace(req.Text))
                return Results.BadRequest(new { error = "El texto del objetivo es obligatorio." });

            var updated = existing with
            {
                Text = req.Text.Trim(),
                Level = req.Level,
                ParentGoalId = string.IsNullOrWhiteSpace(req.ParentGoalId) ? null : req.ParentGoalId,
                Status = req.Status,
                PostponeReason = string.IsNullOrWhiteSpace(req.PostponeReason) ? null : req.PostponeReason.Trim(),
                ResumeHint = string.IsNullOrWhiteSpace(req.ResumeHint) ? null : req.ResumeHint.Trim(),
                CloseReason = string.IsNullOrWhiteSpace(req.CloseReason) ? null : req.CloseReason.Trim(),
                EditedByUser = true,
                UpdatedAt = DateTimeOffset.UtcNow
            };

            await repo.SaveGoalAsync(updated, ct);
            return Results.Ok(updated);
        });

        api.MapPost("/stories/{id}/goals/generate", async (
            string id,
            IStoryRepository repo,
            StoryGoalGenerator generator,
            IOptions<AlthesApiOptions> opts,
            int? count,
            CancellationToken ct) =>
        {
            var story = await repo.GetStoryAsync(id, ct);
            if (story is null) return Results.NotFound(new { error = "Historia no encontrada." });

            var cast = await repo.ListCastMembersAsync(id, includeMerged: false, ct);
            var locs = await repo.ListStoryLocationsAsync(id, ct);
            var protagonist = cast.FirstOrDefault(c => c.Role == CastRole.Protagonist);

            try
            {
                var cfg = opts.Value;
                var result = await generator.GenerateAsync(
                    new StoryGoalGenerationRequest
                    {
                        Title = story.Title,
                        Premise = story.Premise,
                        Tone = story.Tone,
                        Language = story.Language,
                        NarratorRules = story.NarratorRules,
                        ProtagonistSummary = protagonist is null ? null : $"{protagonist.Name}: {protagonist.ShortDescription}".Trim(),
                        CastSummaries = cast.Where(c => c.Role != CastRole.Protagonist).Select(c => $"{c.Name}: {c.ShortDescription}".Trim()).ToList(),
                        LocationSummaries = locs.Select(l => $"{l.Name}: {l.Description}".Trim()).ToList(),
                        Count = count ?? 3
                    },
                    cfg.DefaultModel,
                    cfg.EnableThinkingForStructured,
                    ct);

                return Results.Ok(new GenerateStoryGoalsResponse
                {
                    Goals = result.Goals.Select(g => new GeneratedGoalDto(g.Text, g.Rationale)).ToList(),
                    Model = cfg.DefaultModel
                });
            }
            catch (HttpRequestException)
            {
                return Results.Json(
                    new { error = "El motor LLM local no responde. Inicia llama-server o añade objetivos manualmente." },
                    statusCode: StatusCodes.Status503ServiceUnavailable);
            }
        });

        // ==========================================
        // Facts & Secrets CRUD
        // ==========================================

        api.MapPost("/stories/{id}/facts", async (string id, FactCreateRequest req, IStoryRepository repo, CancellationToken ct) =>
        {
            var story = await repo.GetStoryAsync(id, ct);
            if (story is null) return Results.NotFound(new { error = "Historia no encontrada." });
            if (string.IsNullOrWhiteSpace(req.Text))
                return Results.BadRequest(new { error = "El texto del hecho es obligatorio." });

            var fact = new Fact
            {
                Id = $"fact-{Guid.NewGuid():N}"[..17],
                StoryId = id,
                Text = req.Text.Trim(),
                Category = req.Category,
                Importance = req.Importance,
                IsPinned = req.IsPinned,
                IsSecret = req.IsSecret,
                Status = FactStatus.Active,
                EditedByUser = true,
                Subjects = req.Subjects ?? [],
                CreatedAt = DateTimeOffset.UtcNow
            };

            await repo.SaveFactAsync(fact, ct);
            return Results.Created($"/api/v1/stories/{id}/facts/{fact.Id}", fact);
        });

        api.MapPut("/stories/{id}/facts/{factId}", async (string id, string factId, FactUpdateRequest req, IStoryRepository repo, CancellationToken ct) =>
        {
            var existing = await repo.GetFactAsync(factId, ct);
            if (existing is null || existing.StoryId != id)
                return Results.NotFound(new { error = "Hecho no encontrado." });
            if (string.IsNullOrWhiteSpace(req.Text))
                return Results.BadRequest(new { error = "El texto del hecho es obligatorio." });

            var updated = existing with
            {
                Text = req.Text.Trim(),
                Category = req.Category,
                Importance = req.Importance,
                IsPinned = req.IsPinned,
                IsSecret = req.IsSecret,
                Status = req.Status,
                EditedByUser = true,
                Subjects = req.Subjects ?? existing.Subjects
            };

            await repo.SaveFactAsync(updated, ct);
            return Results.Ok(updated);
        });

        // ==========================================
        // Conflicts resolution (visible & hidden)
        // ==========================================

        api.MapPost("/stories/{id}/conflicts/{conflictId}/resolve", async (
            string id,
            string conflictId,
            ResolveConflictRequest req,
            IStoryRepository repo,
            CancellationToken ct) =>
        {
            var conflict = await repo.GetConflictAsync(conflictId, ct);
            if (conflict is null || conflict.StoryId != id)
                return Results.NotFound(new { error = "Conflicto no encontrado." });

            if (req.Resolution == ConflictResolutionStatus.Open)
                return Results.BadRequest(new { error = "Selecciona una resolución válida (KeepExisting, AcceptProposed o Dismissed)." });

            if (req.Resolution == ConflictResolutionStatus.AcceptProposed)
            {
                var existingFact = await repo.GetFactAsync(conflict.ExistingFactId, ct);
                var newFactId = $"fact-{Guid.NewGuid():N}"[..17];
                var newFact = new Fact
                {
                    Id = newFactId,
                    StoryId = id,
                    Text = string.IsNullOrWhiteSpace(req.ReplacementText) ? conflict.ProposedText : req.ReplacementText.Trim(),
                    Category = existingFact?.Category ?? FactCategory.State,
                    Importance = existingFact?.Importance ?? Importance.Medium,
                    IsPinned = existingFact?.IsPinned ?? false,
                    IsSecret = req.IsSecret ?? existingFact?.IsSecret ?? conflict.IsHidden,
                    Status = FactStatus.Active,
                    SourceChapterId = conflict.ChapterId,
                    EditedByUser = true,
                    Subjects = existingFact?.Subjects ?? [],
                    CreatedAt = DateTimeOffset.UtcNow
                };

                await repo.SaveFactAsync(newFact, ct);
                if (existingFact is not null)
                {
                    await repo.SaveFactAsync(existingFact with
                    {
                        Status = FactStatus.Replaced,
                        ReplacedByFactId = newFactId
                    }, ct);
                }
            }

            await repo.ResolveConflictAsync(conflictId, req.Resolution, ct);
            var resolved = await repo.GetConflictAsync(conflictId, ct);
            return Results.Ok(resolved);
        });

        return api;
    }
}
