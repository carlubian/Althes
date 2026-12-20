using System.Text;
using System.Text.Json;
using Althes.Inference;

namespace Althes.Session;

public sealed record StoryGoalGenerationRequest
{
    public required string Title { get; init; }
    public required string Premise { get; init; }
    public string Tone { get; init; } = string.Empty;
    public string Language { get; init; } = "es";
    public string NarratorRules { get; init; } = string.Empty;
    public string? ProtagonistSummary { get; init; }
    public IReadOnlyList<string> CastSummaries { get; init; } = [];
    public IReadOnlyList<string> LocationSummaries { get; init; } = [];
    public int Count { get; init; } = 4;
}

public sealed record GeneratedStoryGoal(string Text, string Rationale);

public sealed record StoryGoalGenerationResult
{
    public IReadOnlyList<GeneratedStoryGoal> Goals { get; init; } = [];
    public required LlmMetrics Metrics { get; init; }
}

/// <summary>
/// Uses the local LLM (via IInferenceCoordinator) to propose initial long-arc story goals
/// from a story's premise, tone, protagonist, cast, and locations.
/// </summary>
public sealed class StoryGoalGenerator
{
    public const string GoalsJsonSchema = """
        {
          "type": "object",
          "additionalProperties": false,
          "required": ["goals"],
          "properties": {
            "goals": {
              "type": "array",
              "items": {
                "type": "object",
                "additionalProperties": false,
                "required": ["text", "rationale"],
                "properties": {
                  "text": { "type": "string" },
                  "rationale": { "type": "string" }
                }
              }
            }
          }
        }
        """;

    private readonly IInferenceCoordinator _coordinator;

    public StoryGoalGenerator(IInferenceCoordinator coordinator)
    {
        _coordinator = coordinator ?? throw new ArgumentNullException(nameof(coordinator));
    }

    public async Task<StoryGoalGenerationResult> GenerateAsync(
        StoryGoalGenerationRequest input,
        string model,
        bool? enableThinking = false,
        CancellationToken ct = default)
    {
        var count = Math.Clamp(input.Count, 2, 6);
        var isSpanish = input.Language.StartsWith("es", StringComparison.OrdinalIgnoreCase);

        var systemPrompt = isSpanish
            ? """
              Eres el diseñador narrativo de Althes. Tu tarea es proponer objetivos de historia (arcos largos) para el narrador.
              Cada objetivo debe:
              - Representar un hito narrativo amplio y abierto que guíe varios capítulos sin forzar una única acción del jugador.
              - Respetar la agencia del protagonista (el narrador prepara situaciones y tensiones, nunca decide qué piensa o hace el protagonista).
              - Estar redactado en español claro y conciso.
              Devuelve únicamente JSON válido ajustado al esquema solicitado.
              """
            : """
              You are the narrative designer for Althes. Your task is to propose long-arc story goals for the narrator.
              Each goal must:
              - Represent a broad, open-ended narrative arc that can span multiple chapters without railroading the player.
              - Respect protagonist agency (the narrator sets up situations and stakes, never dictates what the protagonist does or thinks).
              - Be written in clear, concise prose matching the story language.
              Return only valid JSON matching the requested schema.
              """;

        var userSb = new StringBuilder();
        userSb.AppendLine(isSpanish
            ? $"Propón exactamente {count} objetivos de historia para la siguiente narrativa:"
            : $"Propose exactly {count} story-level goals for the following narrative:");
        userSb.AppendLine();
        userSb.AppendLine($"Title: {input.Title}");
        userSb.AppendLine($"Premise: {input.Premise}");
        if (!string.IsNullOrWhiteSpace(input.Tone))
            userSb.AppendLine($"Tone: {input.Tone}");
        if (!string.IsNullOrWhiteSpace(input.NarratorRules))
            userSb.AppendLine($"Narrator rules: {input.NarratorRules}");
        if (!string.IsNullOrWhiteSpace(input.ProtagonistSummary))
            userSb.AppendLine($"Protagonist: {input.ProtagonistSummary}");
        if (input.CastSummaries.Count > 0)
        {
            userSb.AppendLine("Cast:");
            foreach (var c in input.CastSummaries)
                userSb.AppendLine($"- {c}");
        }
        if (input.LocationSummaries.Count > 0)
        {
            userSb.AppendLine("Locations:");
            foreach (var l in input.LocationSummaries)
                userSb.AppendLine($"- {l}");
        }

        var request = new LlmChatRequest
        {
            Model = model,
            Messages =
            [
                new LlmMessage(LlmRole.System, systemPrompt),
                new LlmMessage(LlmRole.User, userSb.ToString())
            ],
            Temperature = 0.65,
            MaxTokens = 768,
            JsonSchema = GoalsJsonSchema,
            JsonSchemaName = "story_goals",
            EnableThinking = enableThinking
        };

        var response = await _coordinator.CompleteTextAsync(request, InferencePriority.Foreground, ct);
        var goals = ParseGoals(response.Content);

        return new StoryGoalGenerationResult
        {
            Goals = goals,
            Metrics = response.Metrics
        };
    }

    public static IReadOnlyList<GeneratedStoryGoal> ParseGoals(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return [];

        try
        {
            using var doc = JsonDocument.Parse(json);
            if (!doc.RootElement.TryGetProperty("goals", out var arr) || arr.ValueKind != JsonValueKind.Array)
                return [];

            var list = new List<GeneratedStoryGoal>();
            foreach (var item in arr.EnumerateArray())
            {
                var text = item.TryGetProperty("text", out var t) ? t.GetString()?.Trim() : null;
                var rationale = item.TryGetProperty("rationale", out var r) ? r.GetString()?.Trim() ?? string.Empty : string.Empty;
                if (!string.IsNullOrWhiteSpace(text))
                    list.Add(new GeneratedStoryGoal(text, rationale));
            }
            return list;
        }
        catch (JsonException)
        {
            return [];
        }
    }
}
