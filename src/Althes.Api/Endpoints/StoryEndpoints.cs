using Althes.Api.Contracts;
using Althes.Api.Options;
using Althes.Domain;
using Althes.Session;
using Microsoft.Extensions.Options;

namespace Althes.Api.Endpoints;

public static class StoryEndpoints
{
    public static RouteGroupBuilder MapStoryEndpoints(this RouteGroupBuilder api)
    {
        // Player-safe story list (no goals, secrets, or hidden conflicts)
        api.MapGet("/stories", async (IStoryRepository repo, string? q, CancellationToken ct) =>
        {
            var stories = await repo.ListStoriesAsync(ct);
            IEnumerable<Story> filtered = stories;
            if (!string.IsNullOrWhiteSpace(q))
            {
                var term = q.Trim();
                filtered = filtered.Where(s =>
                    s.Title.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    s.Premise.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    s.Tone.Contains(term, StringComparison.OrdinalIgnoreCase));
            }

            var summaries = new List<StorySummaryDto>();
            foreach (var s in filtered)
            {
                var cast = await repo.ListCastMembersAsync(s.Id, includeMerged: false, ct);
                var locs = await repo.ListStoryLocationsAsync(s.Id, ct);
                var chapters = await repo.ListChaptersAsync(s.Id, ct);
                var protagonist = cast.FirstOrDefault(c => c.Role == CastRole.Protagonist);

                summaries.Add(new StorySummaryDto
                {
                    Id = s.Id,
                    Title = s.Title,
                    Premise = s.Premise,
                    Tone = s.Tone,
                    Language = s.Language,
                    VisualStyle = s.VisualStyle,
                    ProtagonistName = protagonist?.Name,
                    CastCount = cast.Count,
                    LocationCount = locs.Count,
                    ChapterCount = chapters.Count,
                    CreatedAt = s.CreatedAt,
                    UpdatedAt = s.UpdatedAt
                });
            }

            return Results.Ok(summaries);
        });

        // Player-safe story overview (strictly NO secrets, NO goals, NO hidden conflicts)
        api.MapGet("/stories/{id}", async (string id, IStoryRepository repo, CancellationToken ct) =>
        {
            var story = await repo.GetStoryAsync(id, ct);
            if (story is null) return Results.NotFound(new { error = "Historia no encontrada." });

            var cast = await repo.ListCastMembersAsync(id, includeMerged: false, ct);
            var locs = await repo.ListStoryLocationsAsync(id, ct);
            var chapters = await repo.ListChaptersAsync(id, ct);
            var facts = await repo.ListFactsAsync(id, activeOnly: true, ct);
            var publicEvents = await repo.ListEventsAsync(id, includeSecrets: false, ct);

            var protagonist = cast.FirstOrDefault(c => c.Role == CastRole.Protagonist);
            var knownCast = cast
                .Where(c => c.Role != CastRole.Protagonist && c.Status != CastStatus.NotIntroduced)
                .ToList();
            var discoveredLocations = locs.Where(l => l.Discovered).ToList();

            var dto = new StoryOverviewDto
            {
                Story = story,
                Protagonist = protagonist,
                KnownCast = knownCast,
                DiscoveredLocations = discoveredLocations,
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
                }).ToList(),
                PublicFactCount = facts.Count(f => !f.IsSecret),
                PublicEventCount = publicEvents.Count
            };

            return Results.Ok(dto);
        });

        // Create story with isolated copies of protagonist, NPCs, locations, and initial goals
        api.MapPost("/stories", async (StoryCreateRequest req, IStoryRepository repo, CancellationToken ct) =>
        {
            if (string.IsNullOrWhiteSpace(req.Title))
                return Results.BadRequest(new { error = "El título de la historia es obligatorio." });

            if (string.IsNullOrWhiteSpace(req.ProtagonistCharacterId))
                return Results.BadRequest(new { error = "Debes seleccionar un personaje protagonista de la biblioteca." });

            var protagonistChar = await repo.GetCharacterAsync(req.ProtagonistCharacterId, ct);
            if (protagonistChar is null)
                return Results.BadRequest(new { error = "El protagonista seleccionado no existe en la biblioteca." });

            if (!protagonistChar.IsProtagonist)
                return Results.BadRequest(new { error = $"«{protagonistChar.Name}» no está marcado como protagonista en la biblioteca." });

            var npcChars = new List<Character>();
            foreach (var npcId in req.NpcCharacterIds.Distinct(StringComparer.Ordinal))
            {
                if (string.Equals(npcId, protagonistChar.Id, StringComparison.Ordinal))
                    continue;
                var npc = await repo.GetCharacterAsync(npcId, ct);
                if (npc is null)
                    return Results.BadRequest(new { error = $"El personaje NPC '{npcId}' no existe en la biblioteca." });
                if (npc.IsProtagonist)
                    return Results.BadRequest(new { error = $"«{npc.Name}» está marcado como protagonista y no puede añadirse como NPC." });
                npcChars.Add(npc);
            }

            var libLocations = new List<Location>();
            foreach (var locId in req.LocationIds.Distinct(StringComparer.Ordinal))
            {
                var loc = await repo.GetLocationAsync(locId, ct);
                if (loc is null)
                    return Results.BadRequest(new { error = $"La localización '{locId}' no existe en la biblioteca." });
                libLocations.Add(loc);
            }

            var now = DateTimeOffset.UtcNow;
            var story = new Story
            {
                Id = $"story-{Guid.NewGuid():N}"[..18],
                Title = req.Title.Trim(),
                Premise = req.Premise.Trim(),
                Tone = req.Tone.Trim(),
                Language = string.IsNullOrWhiteSpace(req.Language) ? "es" : req.Language.Trim(),
                VisualStyle = req.VisualStyle.Trim(),
                NarratorRules = req.NarratorRules.Trim(),
                ContentLimits = req.ContentLimits.Trim(),
                ModelConfigJson = string.IsNullOrWhiteSpace(req.ModelConfigJson) ? "{}" : req.ModelConfigJson.Trim(),
                CreatedAt = now,
                UpdatedAt = now
            };

            await repo.SaveStoryAsync(story, ct);

            // Copy protagonist into isolated cast
            await repo.SaveCastMemberAsync(new CastMember
            {
                Id = $"cast-{Guid.NewGuid():N}"[..17],
                StoryId = story.Id,
                SourceCharacterId = protagonistChar.Id,
                Name = protagonistChar.Name,
                Role = CastRole.Protagonist,
                Status = CastStatus.Present,
                ShortDescription = protagonistChar.ShortDescription,
                Personality = protagonistChar.Personality,
                Preferences = protagonistChar.Preferences,
                WayOfSpeaking = protagonistChar.WayOfSpeaking,
                PhysicalAppearance = protagonistChar.PhysicalAppearance,
                CreatedAt = now,
                UpdatedAt = now
            }, ct);

            // Copy initial NPCs into isolated cast
            foreach (var npc in npcChars)
            {
                await repo.SaveCastMemberAsync(new CastMember
                {
                    Id = $"cast-{Guid.NewGuid():N}"[..17],
                    StoryId = story.Id,
                    SourceCharacterId = npc.Id,
                    Name = npc.Name,
                    Role = CastRole.Npc,
                    Status = CastStatus.NotIntroduced,
                    ShortDescription = npc.ShortDescription,
                    Personality = npc.Personality,
                    Preferences = npc.Preferences,
                    WayOfSpeaking = npc.WayOfSpeaking,
                    PhysicalAppearance = npc.PhysicalAppearance,
                    CreatedAt = now,
                    UpdatedAt = now
                }, ct);
            }

            // Copy initial locations into isolated story_locations
            foreach (var loc in libLocations)
            {
                await repo.SaveStoryLocationAsync(new StoryLocation
                {
                    Id = $"sloc-{Guid.NewGuid():N}"[..17],
                    StoryId = story.Id,
                    SourceLocationId = loc.Id,
                    Name = loc.Name,
                    Description = loc.Description,
                    Atmosphere = loc.Atmosphere,
                    NotableElements = loc.NotableElements,
                    Discovered = false,
                    CreatedAt = now,
                    UpdatedAt = now
                }, ct);
            }

            // Save initial story goals
            foreach (var g in req.InitialGoals.Where(x => !string.IsNullOrWhiteSpace(x.Text)))
            {
                await repo.SaveGoalAsync(new Goal
                {
                    Id = $"goal-{Guid.NewGuid():N}"[..17],
                    StoryId = story.Id,
                    Level = GoalLevel.Story,
                    Text = g.Text.Trim(),
                    Status = g.Status,
                    EditedByUser = true,
                    CreatedAt = now,
                    UpdatedAt = now
                }, ct);
            }

            return Results.Created($"/api/v1/stories/{story.Id}", story);
        });

        // Update story metadata
        api.MapPut("/stories/{id}", async (string id, StoryUpdateRequest req, IStoryRepository repo, CancellationToken ct) =>
        {
            var existing = await repo.GetStoryAsync(id, ct);
            if (existing is null) return Results.NotFound(new { error = "Historia no encontrada." });
            if (string.IsNullOrWhiteSpace(req.Title))
                return Results.BadRequest(new { error = "El título de la historia es obligatorio." });

            var updated = existing with
            {
                Title = req.Title.Trim(),
                Premise = req.Premise.Trim(),
                Tone = req.Tone.Trim(),
                Language = string.IsNullOrWhiteSpace(req.Language) ? "es" : req.Language.Trim(),
                VisualStyle = req.VisualStyle.Trim(),
                NarratorRules = req.NarratorRules.Trim(),
                ContentLimits = req.ContentLimits.Trim(),
                ModelConfigJson = string.IsNullOrWhiteSpace(req.ModelConfigJson) ? "{}" : req.ModelConfigJson.Trim(),
                UpdatedAt = DateTimeOffset.UtcNow
            };

            await repo.SaveStoryAsync(updated, ct);
            return Results.Ok(updated);
        });

        api.MapDelete("/stories/{id}", async (string id, IStoryRepository repo, CancellationToken ct) =>
        {
            var deleted = await repo.DeleteStoryAsync(id, ct);
            return deleted ? Results.NoContent() : Results.NotFound(new { error = "Historia no encontrada." });
        });

        // AI-generated story goals from draft premise + library references
        api.MapPost("/stories/generate-goals", async (
            GenerateStoryGoalsRequest req,
            IStoryRepository repo,
            StoryGoalGenerator generator,
            IOptions<AlthesApiOptions> opts,
            CancellationToken ct) =>
        {
            if (string.IsNullOrWhiteSpace(req.Premise))
                return Results.BadRequest(new { error = "Escribe una premisa antes de generar objetivos con el narrador." });

            string? protSummary = null;
            if (!string.IsNullOrWhiteSpace(req.ProtagonistCharacterId))
            {
                var p = await repo.GetCharacterAsync(req.ProtagonistCharacterId, ct);
                if (p is not null)
                    protSummary = $"{p.Name}: {p.ShortDescription}".Trim();
            }

            var castSummaries = new List<string>();
            foreach (var cid in req.NpcCharacterIds.Distinct(StringComparer.Ordinal))
            {
                var c = await repo.GetCharacterAsync(cid, ct);
                if (c is not null)
                    castSummaries.Add($"{c.Name}: {c.ShortDescription}".Trim());
            }

            var locSummaries = new List<string>();
            foreach (var lid in req.LocationIds.Distinct(StringComparer.Ordinal))
            {
                var l = await repo.GetLocationAsync(lid, ct);
                if (l is not null)
                    locSummaries.Add($"{l.Name}: {l.Description}".Trim());
            }

            try
            {
                var cfg = opts.Value;
                var result = await generator.GenerateAsync(
                    new StoryGoalGenerationRequest
                    {
                        Title = string.IsNullOrWhiteSpace(req.Title) ? "Sin título" : req.Title.Trim(),
                        Premise = req.Premise.Trim(),
                        Tone = req.Tone.Trim(),
                        Language = string.IsNullOrWhiteSpace(req.Language) ? "es" : req.Language.Trim(),
                        NarratorRules = req.NarratorRules.Trim(),
                        ProtagonistSummary = protSummary,
                        CastSummaries = castSummaries,
                        LocationSummaries = locSummaries,
                        Count = req.Count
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
                    new { error = "El motor LLM local no responde. Puedes añadir y editar objetivos manualmente o iniciar llama-server." },
                    statusCode: StatusCodes.Status503ServiceUnavailable);
            }
            catch (TaskCanceledException)
            {
                return Results.Json(
                    new { error = "Se agotó el tiempo de espera del motor LLM local. Puedes añadir objetivos manualmente." },
                    statusCode: StatusCodes.Status504GatewayTimeout);
            }
        });

        return api;
    }
}
