using System.Text;
using System.Text.Json;
using Althes.Domain;
using Althes.Inference;
using Microsoft.Extensions.Logging;

namespace Althes.Session;

public sealed record VisualPromptContext
{
    public required Story Story { get; init; }
    public required Turn TargetTurn { get; init; }
    public IReadOnlyList<Turn> PrecedingTurns { get; init; } = [];
    public IReadOnlyList<CastMember> Cast { get; init; } = [];
    public IReadOnlyList<StoryLocation> Locations { get; init; } = [];
    public IReadOnlyDictionary<string, Portrait> PrimaryPortraitsByCharacterId { get; init; }
        = new Dictionary<string, Portrait>(StringComparer.Ordinal);
    public int MaxReferences { get; init; } = 3;
    public double CharacterReferenceMegapixels { get; init; } = 1.0;
    public double LocationReferenceMegapixels { get; init; } = 0.5;
}

public sealed record ResolvedVisualReference
{
    public required ImageReferenceRole Role { get; init; }
    public required string EntityId { get; init; }
    public required string EntityName { get; init; }
    public required string RelativePath { get; init; }
    public required double Megapixels { get; init; }
}

public sealed record VisualPromptResult
{
    public required string EnglishPrompt { get; init; }
    public IReadOnlyList<string> SelectedCastMemberIds { get; init; } = [];
    public string? SelectedLocationId { get; init; }
    public IReadOnlyList<ResolvedVisualReference> ResolvedReferences { get; init; } = [];
    public bool UseNsfwLora { get; init; }
    public int Width { get; init; } = 1152;
    public int Height { get; init; } = 768;
    public string Reasoning { get; init; } = string.Empty;
    public string RawJson { get; init; } = string.Empty;
    public required LlmMetrics Metrics { get; init; }
}

/// <summary>
/// Converts a narrative turn + cast/location metadata into an English Flux.2 Klein photography prompt
/// and selects up to 3 reference images (max 2 character portraits + 1 location photo), following the
/// Phase 0 A/B identity-preservation rules.
/// </summary>
public sealed class VisualPromptBuilder
{
    private readonly ILogger<VisualPromptBuilder>? _logger;

    public const string VisualPromptJsonSchema = """
        {
          "type": "object",
          "properties": {
            "englishPrompt": { "type": "string" },
            "selectedCastMemberIds": {
              "type": "array",
              "items": { "type": "string" }
            },
            "selectedLocationId": { "type": ["string", "null"] },
            "useNsfwLora": { "type": "boolean" },
            "aspectRatio": {
              "type": "string",
              "enum": ["landscape", "square"]
            },
            "reasoning": { "type": "string" }
          },
          "required": [
            "englishPrompt",
            "selectedCastMemberIds",
            "selectedLocationId",
            "useNsfwLora",
            "aspectRatio",
            "reasoning"
          ],
          "additionalProperties": false
        }
        """;

    public VisualPromptBuilder(ILogger<VisualPromptBuilder>? logger = null)
    {
        _logger = logger;
    }

    public async Task<VisualPromptResult> BuildAsync(
        ILlmProvider llm,
        VisualPromptContext context,
        string model,
        bool? enableThinking = false,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(llm);
        ArgumentNullException.ThrowIfNull(context);
        ArgumentException.ThrowIfNullOrWhiteSpace(model);

        var systemPrompt = BuildSystemPrompt(context.Story);
        var userPrompt = BuildUserPrompt(context);

        var request = new LlmChatRequest
        {
            Model = model,
            Messages =
            [
                new LlmMessage(LlmRole.System, systemPrompt),
                new LlmMessage(LlmRole.User, userPrompt)
            ],
            Temperature = 0.3,
            MaxTokens = 512,
            JsonSchema = VisualPromptJsonSchema,
            JsonSchemaName = "visual_prompt",
            EnableThinking = enableThinking
        };

        var response = await llm.CompleteAsync(request, ct);
        var result = ParseResponse(response.Content, context, response.Metrics);

        _logger?.LogInformation(
            "Built visual prompt for story {StoryId} turn {TurnId} ({Width}x{Height}, nsfw={UseNsfw}, refs={RefCount}, finish={FinishReason}, durationMs={DurationMs:F0}): {Prompt}",
            context.Story.Id,
            context.TargetTurn.Id,
            result.Width,
            result.Height,
            result.UseNsfwLora,
            result.ResolvedReferences.Count,
            response.FinishReason ?? "unknown",
            response.Metrics.TotalDurationMs,
            result.EnglishPrompt);

        return result;
    }

    public static string BuildSystemPrompt(Story story)
    {
        var style = string.IsNullOrWhiteSpace(story.VisualStyle) ? "realistic" : story.VisualStyle;
        return $"""
            You are the visual director for Althes, generating photorealistic scene prompts in English for Flux.2 Klein 9B (multi-reference image generation).
            Story: "{story.Title}" | Tone: {story.Tone} | Visual style: {style}

            STRICT RULES:
            1. Write `englishPrompt` in natural, concrete English describing a single cinematic photograph of the TARGET TURN (45-85 words). Avoid abstract prose, dialogue, UI text, watermarks, or phone frames.
            2. Select at most 2 cast members visually present in the scene (`selectedCastMemberIds`, using ONLY exact IDs from the provided list) and at most 1 location (`selectedLocationId`, exact ID or null).
            3. CRITICAL IDENTITY RULE FOR PORTRAIT REFERENCES:
               - Characters with `hasPortrait=true` will be passed as ReferenceLatent images in the exact order you list them (first portrait-backed character = "the first reference image", second portrait-backed character = "the second reference image").
               - When a selected character has `hasPortrait=true`, DO NOT re-describe their facial features, eye color, hair color, hairstyle, or age in `englishPrompt` (text adjectives compete with the reference image and cause facial drift). Instead, refer to them explicitly as "the exact same person from the first reference image, keeping their exact face and hair unchanged" (and "the second reference image" if two portrait-backed characters are selected), and describe ONLY their pose, clothing, expression, gesture, interaction, lighting, and framing.
               - When two characters appear together, anchor them spatially (e.g. left vs. right) with distinct clothing colors and prefer a medium or medium close-up shot so both faces stay clear and unmistakable.
               - When a selected character has `hasPortrait=false`, briefly include their key physical appearance from the list.
            4. LOCATION REFERENCE RULE:
               - If the selected location has `hasReferencePhoto=true`, refer to "the exact setting from the reference location image" and describe camera angle, depth of field, time of day, and lighting rather than inventing conflicting architecture.
            5. Set `useNsfwLora` to `true` ONLY when the scene explicitly depicts nudity or explicit adult/intimate acts. For all normal, clothed, dramatic, or atmospheric scenes, set `useNsfwLora` to `false` to maximize facial likeness.
            6. Choose `aspectRatio`: `"landscape"` (1152x768) for 2 characters or scenes showing the environment; `"square"` (1024x1024) for solo close-up portraits.
            7. Respond ONLY with the JSON object matching the schema.
            """;
    }

    public static string BuildUserPrompt(VisualPromptContext context)
    {
        var sb = new StringBuilder();
        sb.AppendLine("=== CAST (castMemberId | Name | Role | hasPortrait | Details) ===");
        foreach (var member in context.Cast.Where(c => c.Status != CastStatus.Gone))
        {
            bool hasPortrait = HasPrimaryPortrait(member, context.PrimaryPortraitsByCharacterId);
            if (hasPortrait)
            {
                // Intentionally omit detailed facial traits when a portrait reference exists (Phase 0 A/B rule)
                sb.AppendLine($"- `{member.Id}` | {member.Name} | {member.Role} | hasPortrait=true | Role note: {member.ShortDescription}");
            }
            else
            {
                var appearance = string.IsNullOrWhiteSpace(member.PhysicalAppearance)
                    ? member.ShortDescription
                    : member.PhysicalAppearance;
                sb.AppendLine($"- `{member.Id}` | {member.Name} | {member.Role} | hasPortrait=false | Appearance: {appearance}");
            }
        }
        sb.AppendLine();

        sb.AppendLine("=== LOCATIONS (locationId | Name | hasReferencePhoto | Details) ===");
        foreach (var loc in context.Locations)
        {
            bool hasPhoto = !string.IsNullOrWhiteSpace(loc.ReferenceImagePath);
            var desc = string.IsNullOrWhiteSpace(loc.Atmosphere)
                ? loc.Description
                : $"{loc.Description} (Atmosphere: {loc.Atmosphere})";
            sb.AppendLine($"- `{loc.Id}` | {loc.Name} | hasReferencePhoto={hasPhoto.ToString().ToLowerInvariant()} | {desc}");
        }
        sb.AppendLine();

        if (context.PrecedingTurns.Count > 0)
        {
            sb.AppendLine("=== RECENT CONTEXT (for continuity only) ===");
            foreach (var t in context.PrecedingTurns.OrderBy(x => x.TurnNumber).TakeLast(2))
            {
                sb.AppendLine($"[Turn {t.TurnNumber}]");
                if (!string.IsNullOrWhiteSpace(t.PlayerText))
                    sb.AppendLine($"Player: {t.PlayerText}");
                sb.AppendLine($"Narrator: {t.NarratorText}");
            }
            sb.AppendLine();
        }

        sb.AppendLine($"=== TARGET TURN TO ILLUSTRATE (Turn {context.TargetTurn.TurnNumber}) ===");
        if (!string.IsNullOrWhiteSpace(context.TargetTurn.PlayerText))
            sb.AppendLine($"Player: {context.TargetTurn.PlayerText}");
        sb.AppendLine($"Narrator: {context.TargetTurn.NarratorText}");

        return sb.ToString();
    }

    public static VisualPromptResult ParseResponse(
        string json,
        VisualPromptContext context,
        LlmMetrics metrics)
    {
        JsonDocument doc;
        try
        {
            doc = JsonDocument.Parse(json);
        }
        catch (JsonException ex)
        {
            throw new InvalidOperationException(
                $"VisualPromptBuilder received invalid JSON: {ex.Message}. Raw snippet: {TruncateSnippet(json)}",
                ex);
        }

        using (doc)
        {
            var root = doc.RootElement;
            var englishPrompt = root.TryGetProperty("englishPrompt", out var pEl) && pEl.ValueKind == JsonValueKind.String
                ? pEl.GetString()?.Trim() ?? string.Empty
                : string.Empty;

            if (string.IsNullOrWhiteSpace(englishPrompt))
                throw new InvalidOperationException("VisualPromptBuilder returned an empty englishPrompt.");

            var castById = context.Cast.ToDictionary(c => c.Id, StringComparer.OrdinalIgnoreCase);
            var locById = context.Locations.ToDictionary(l => l.Id, StringComparer.OrdinalIgnoreCase);

            var selectedCastIds = new List<string>();
            if (root.TryGetProperty("selectedCastMemberIds", out var castArr) && castArr.ValueKind == JsonValueKind.Array)
            {
                foreach (var item in castArr.EnumerateArray())
                {
                    var rawId = item.GetString()?.Trim();
                    if (string.IsNullOrWhiteSpace(rawId))
                        continue;
                    if (castById.TryGetValue(rawId, out var member)
                        && !selectedCastIds.Contains(member.Id, StringComparer.Ordinal))
                    {
                        selectedCastIds.Add(member.Id);
                        if (selectedCastIds.Count >= 2)
                            break;
                    }
                }
            }

            string? selectedLocationId = null;
            if (root.TryGetProperty("selectedLocationId", out var locEl) && locEl.ValueKind == JsonValueKind.String)
            {
                var rawLocId = locEl.GetString()?.Trim();
                if (!string.IsNullOrWhiteSpace(rawLocId) && locById.TryGetValue(rawLocId, out var loc))
                    selectedLocationId = loc.Id;
            }

            bool useNsfw = root.TryGetProperty("useNsfwLora", out var nsfwEl) && nsfwEl.ValueKind == JsonValueKind.True;
            var aspectRatio = root.TryGetProperty("aspectRatio", out var arEl) && arEl.ValueKind == JsonValueKind.String
                ? arEl.GetString()?.Trim().ToLowerInvariant()
                : "landscape";
            var reasoning = root.TryGetProperty("reasoning", out var rEl) && rEl.ValueKind == JsonValueKind.String
                ? rEl.GetString()?.Trim() ?? string.Empty
                : string.Empty;

            var (width, height) = aspectRatio == "square" ? (1024, 1024) : (1152, 768);

            // Resolve ordered reference images (characters first at 1.0 MP, location last at 0.5 MP), capped at MaxReferences
            int maxRefs = Math.Max(0, context.MaxReferences);
            var resolvedRefs = new List<ResolvedVisualReference>();

            foreach (var castId in selectedCastIds)
            {
                if (resolvedRefs.Count >= maxRefs)
                    break;

                var member = castById[castId];
                if (!string.IsNullOrWhiteSpace(member.SourceCharacterId)
                    && context.PrimaryPortraitsByCharacterId.TryGetValue(member.SourceCharacterId, out var portrait)
                    && !string.IsNullOrWhiteSpace(portrait.FilePath))
                {
                    resolvedRefs.Add(new ResolvedVisualReference
                    {
                        Role = ImageReferenceRole.CharacterPortrait,
                        EntityId = member.Id,
                        EntityName = member.Name,
                        RelativePath = portrait.FilePath,
                        Megapixels = context.CharacterReferenceMegapixels
                    });
                }
            }

            if (selectedLocationId is not null && resolvedRefs.Count < maxRefs)
            {
                var loc = locById[selectedLocationId];
                if (!string.IsNullOrWhiteSpace(loc.ReferenceImagePath))
                {
                    resolvedRefs.Add(new ResolvedVisualReference
                    {
                        Role = ImageReferenceRole.LocationReference,
                        EntityId = loc.Id,
                        EntityName = loc.Name,
                        RelativePath = loc.ReferenceImagePath,
                        Megapixels = context.LocationReferenceMegapixels
                    });
                }
            }

            return new VisualPromptResult
            {
                EnglishPrompt = englishPrompt,
                SelectedCastMemberIds = selectedCastIds,
                SelectedLocationId = selectedLocationId,
                ResolvedReferences = resolvedRefs,
                UseNsfwLora = useNsfw,
                Width = width,
                Height = height,
                Reasoning = reasoning,
                RawJson = json,
                Metrics = metrics
            };
        }
    }

    private static bool HasPrimaryPortrait(
        CastMember member,
        IReadOnlyDictionary<string, Portrait> portraits)
        => !string.IsNullOrWhiteSpace(member.SourceCharacterId)
           && portraits.TryGetValue(member.SourceCharacterId, out var p)
           && !string.IsNullOrWhiteSpace(p.FilePath);

    private static string TruncateSnippet(string text)
    {
        if (string.IsNullOrEmpty(text) || text.Length <= 400)
            return text;
        return $"{text[..200]} ... {text[^200..]}";
    }
}
