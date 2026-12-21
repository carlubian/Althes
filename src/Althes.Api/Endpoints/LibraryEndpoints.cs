using Althes.Api.Contracts;
using Althes.Domain;

namespace Althes.Api.Endpoints;

public static class LibraryEndpoints
{
    public static RouteGroupBuilder MapLibraryEndpoints(this RouteGroupBuilder api)
    {
        // ==========================================
        // Characters
        // ==========================================

        api.MapGet("/characters", async (
            IStoryRepository repo,
            bool? protagonist,
            string? q,
            string? tag,
            CancellationToken ct) =>
        {
            var all = await repo.ListCharactersAsync(ct);
            IEnumerable<Character> filtered = all;

            if (protagonist.HasValue)
                filtered = filtered.Where(c => c.IsProtagonist == protagonist.Value);

            if (!string.IsNullOrWhiteSpace(q))
            {
                var term = q.Trim();
                filtered = filtered.Where(c =>
                    c.Name.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    c.ShortDescription.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    c.Personality.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    c.Tags.Any(t => t.Contains(term, StringComparison.OrdinalIgnoreCase)));
            }

            if (!string.IsNullOrWhiteSpace(tag))
            {
                var tagTerm = tag.Trim();
                filtered = filtered.Where(c => c.Tags.Any(t => string.Equals(t, tagTerm, StringComparison.OrdinalIgnoreCase)));
            }

            var result = new List<CharacterDto>();
            foreach (var c in filtered)
            {
                var portraits = await repo.ListPortraitsAsync(c.Id, ct);
                result.Add(ToDto(c, portraits));
            }

            return Results.Ok(result);
        });

        api.MapGet("/characters/{id}", async (string id, IStoryRepository repo, CancellationToken ct) =>
        {
            var c = await repo.GetCharacterAsync(id, ct);
            if (c is null) return Results.NotFound(new { error = "Personaje no encontrado." });
            var portraits = await repo.ListPortraitsAsync(c.Id, ct);
            return Results.Ok(ToDto(c, portraits));
        });

        api.MapPost("/characters", async (CharacterUpsertRequest req, IStoryRepository repo, CancellationToken ct) =>
        {
            if (string.IsNullOrWhiteSpace(req.Name))
                return Results.BadRequest(new { error = "El nombre del personaje es obligatorio." });

            var now = DateTimeOffset.UtcNow;
            var character = new Character
            {
                Id = $"char-{Guid.NewGuid():N}"[..17],
                Name = req.Name.Trim(),
                IsProtagonist = req.IsProtagonist,
                ShortDescription = req.ShortDescription.Trim(),
                Personality = req.Personality.Trim(),
                Preferences = req.Preferences.Trim(),
                WayOfSpeaking = req.WayOfSpeaking.Trim(),
                PhysicalAppearance = req.PhysicalAppearance.Trim(),
                Tags = NormalizeTags(req.Tags),
                CreatedAt = now,
                UpdatedAt = now
            };

            await repo.SaveCharacterAsync(character, ct);
            return Results.Created($"/api/v1/characters/{character.Id}", ToDto(character, []));
        });

        api.MapPut("/characters/{id}", async (string id, CharacterUpsertRequest req, IStoryRepository repo, CancellationToken ct) =>
        {
            var existing = await repo.GetCharacterAsync(id, ct);
            if (existing is null) return Results.NotFound(new { error = "Personaje no encontrado." });

            if (string.IsNullOrWhiteSpace(req.Name))
                return Results.BadRequest(new { error = "El nombre del personaje es obligatorio." });

            var updated = existing with
            {
                Name = req.Name.Trim(),
                IsProtagonist = req.IsProtagonist,
                ShortDescription = req.ShortDescription.Trim(),
                Personality = req.Personality.Trim(),
                Preferences = req.Preferences.Trim(),
                WayOfSpeaking = req.WayOfSpeaking.Trim(),
                PhysicalAppearance = req.PhysicalAppearance.Trim(),
                Tags = NormalizeTags(req.Tags),
                UpdatedAt = DateTimeOffset.UtcNow
            };

            await repo.SaveCharacterAsync(updated, ct);
            var portraits = await repo.ListPortraitsAsync(updated.Id, ct);
            return Results.Ok(ToDto(updated, portraits));
        });

        api.MapDelete("/characters/{id}", async (string id, IStoryRepository repo, ILocalImageStorage imageStorage, CancellationToken ct) =>
        {
            var deleted = await repo.DeleteCharacterAsync(id, ct);
            if (!deleted) return Results.NotFound(new { error = "Personaje no encontrado." });
            imageStorage.DeleteCharacterDirectory(id);
            return Results.NoContent();
        });

        // ==========================================
        // Portraits (M2 hooks)
        // ==========================================

        api.MapGet("/characters/{id}/portraits", async (string id, IStoryRepository repo, CancellationToken ct) =>
        {
            var c = await repo.GetCharacterAsync(id, ct);
            if (c is null) return Results.NotFound(new { error = "Personaje no encontrado." });
            var portraits = await repo.ListPortraitsAsync(id, ct);
            return Results.Ok(portraits);
        });

        api.MapPost("/characters/{id}/portraits", async (string id, PortraitCreateRequest req, IStoryRepository repo, CancellationToken ct) =>
        {
            var c = await repo.GetCharacterAsync(id, ct);
            if (c is null) return Results.NotFound(new { error = "Personaje no encontrado." });
            if (string.IsNullOrWhiteSpace(req.VisualStyle))
                return Results.BadRequest(new { error = "El estilo visual del retrato es obligatorio." });

            var portraitId = $"port-{Guid.NewGuid():N}"[..17];
            var portrait = new Portrait
            {
                Id = portraitId,
                CharacterId = id,
                VisualStyle = req.VisualStyle.Trim(),
                FilePath = string.IsNullOrWhiteSpace(req.FilePath)
                    ? ImagePathConvention.GetPortraitRelativePath(id, portraitId)
                    : req.FilePath.Trim(),
                IsPrimary = req.IsPrimary,
                CreatedAt = DateTimeOffset.UtcNow
            };

            await repo.SavePortraitAsync(portrait, ct);
            return Results.Created($"/api/v1/characters/{id}/portraits/{portrait.Id}", portrait);
        });

        api.MapDelete("/characters/{id}/portraits/{portraitId}", async (string id, string portraitId, IStoryRepository repo, ILocalImageStorage imageStorage, CancellationToken ct) =>
        {
            var portrait = await repo.GetPortraitAsync(portraitId, ct);
            if (portrait is null || !string.Equals(portrait.CharacterId, id, StringComparison.Ordinal))
                return Results.NotFound(new { error = "Retrato no encontrado." });

            var deleted = await repo.DeletePortraitAsync(portraitId, ct);
            if (!deleted) return Results.NotFound(new { error = "Retrato no encontrado." });

            imageStorage.DeleteFile(portrait.FilePath);
            return Results.NoContent();
        });

        // ==========================================
        // Locations
        // ==========================================

        api.MapGet("/locations", async (IStoryRepository repo, string? q, string? tag, CancellationToken ct) =>
        {
            var all = await repo.ListLocationsAsync(ct);
            IEnumerable<Location> filtered = all;

            if (!string.IsNullOrWhiteSpace(q))
            {
                var term = q.Trim();
                filtered = filtered.Where(l =>
                    l.Name.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    l.Description.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    l.Atmosphere.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    l.Tags.Any(t => t.Contains(term, StringComparison.OrdinalIgnoreCase)));
            }

            if (!string.IsNullOrWhiteSpace(tag))
            {
                var tagTerm = tag.Trim();
                filtered = filtered.Where(l => l.Tags.Any(t => string.Equals(t, tagTerm, StringComparison.OrdinalIgnoreCase)));
            }

            return Results.Ok(filtered.ToList());
        });

        api.MapGet("/locations/{id}", async (string id, IStoryRepository repo, CancellationToken ct) =>
        {
            var loc = await repo.GetLocationAsync(id, ct);
            return loc is null ? Results.NotFound(new { error = "Localización no encontrada." }) : Results.Ok(loc);
        });

        api.MapPost("/locations", async (LocationUpsertRequest req, IStoryRepository repo, CancellationToken ct) =>
        {
            if (string.IsNullOrWhiteSpace(req.Name))
                return Results.BadRequest(new { error = "El nombre de la localización es obligatorio." });

            var now = DateTimeOffset.UtcNow;
            var location = new Location
            {
                Id = $"loc-{Guid.NewGuid():N}"[..16],
                Name = req.Name.Trim(),
                Description = req.Description.Trim(),
                Atmosphere = req.Atmosphere.Trim(),
                NotableElements = req.NotableElements.Trim(),
                Tags = NormalizeTags(req.Tags),
                CreatedAt = now,
                UpdatedAt = now
            };

            await repo.SaveLocationAsync(location, ct);
            return Results.Created($"/api/v1/locations/{location.Id}", location);
        });

        api.MapPut("/locations/{id}", async (string id, LocationUpsertRequest req, IStoryRepository repo, CancellationToken ct) =>
        {
            var existing = await repo.GetLocationAsync(id, ct);
            if (existing is null) return Results.NotFound(new { error = "Localización no encontrada." });

            if (string.IsNullOrWhiteSpace(req.Name))
                return Results.BadRequest(new { error = "El nombre de la localización es obligatorio." });

            var updated = existing with
            {
                Name = req.Name.Trim(),
                Description = req.Description.Trim(),
                Atmosphere = req.Atmosphere.Trim(),
                NotableElements = req.NotableElements.Trim(),
                Tags = NormalizeTags(req.Tags),
                UpdatedAt = DateTimeOffset.UtcNow
            };

            await repo.SaveLocationAsync(updated, ct);
            return Results.Ok(updated);
        });

        api.MapDelete("/locations/{id}", async (string id, IStoryRepository repo, ILocalImageStorage imageStorage, CancellationToken ct) =>
        {
            var deleted = await repo.DeleteLocationAsync(id, ct);
            if (!deleted) return Results.NotFound(new { error = "Localización no encontrada." });
            imageStorage.DeleteLocationDirectory(id);
            return Results.NoContent();
        });

        return api;
    }

    private static CharacterDto ToDto(Character c, IReadOnlyList<Portrait> portraits) => new()
    {
        Id = c.Id,
        Name = c.Name,
        IsProtagonist = c.IsProtagonist,
        ShortDescription = c.ShortDescription,
        Personality = c.Personality,
        Preferences = c.Preferences,
        WayOfSpeaking = c.WayOfSpeaking,
        PhysicalAppearance = c.PhysicalAppearance,
        Tags = c.Tags,
        Portraits = portraits,
        CreatedAt = c.CreatedAt,
        UpdatedAt = c.UpdatedAt
    };

    private static IReadOnlyList<string> NormalizeTags(IReadOnlyList<string>? tags)
    {
        if (tags is null || tags.Count == 0) return [];
        return tags
            .Select(t => t.Trim())
            .Where(t => !string.IsNullOrWhiteSpace(t))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }
}
