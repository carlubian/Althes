using System.Text.Json;
using Althes.Domain;
using Althes.Inference;

namespace Althes.Session;

public sealed class SuggestionEngine
{
    public const string SuggestionsJsonSchema = """
        {
          "type": "object",
          "additionalProperties": false,
          "required": ["suggestions"],
          "properties": {
            "suggestions": {
              "type": "array",
              "minItems": 2,
              "maxItems": 3,
              "items": { "type": "string" }
            }
          }
        }
        """;

    private readonly IInferenceCoordinator _coordinator;
    private readonly ChapterPromptBuilder _promptBuilder;

    public SuggestionEngine(IInferenceCoordinator coordinator, ChapterPromptBuilder promptBuilder)
    {
        _coordinator = coordinator;
        _promptBuilder = promptBuilder;
    }

    public async Task<(IReadOnlyList<string> Suggestions, LlmMetrics? Metrics)> GenerateAsync(
        string fixedPrefix,
        IReadOnlyList<Turn> activeTurns,
        string language,
        SessionOptions options,
        CancellationToken ct = default)
    {
        var messages = _promptBuilder.BuildSuggestionMessages(fixedPrefix, activeTurns, language);
        var request = new LlmChatRequest
        {
            Model = options.Model,
            Messages = messages,
            Temperature = options.SuggestionTemperature,
            MaxTokens = options.SuggestionMaxTokens,
            JsonSchema = SuggestionsJsonSchema,
            JsonSchemaName = "player_suggestions",
            EnableThinking = options.EnableThinkingForStructured
        };

        try
        {
            var response = await _coordinator.CompleteTextAsync(request, InferencePriority.Background, ct);
            var parsed = ParseSuggestions(response.Content);
            return (parsed, response.Metrics);
        }
        catch (OperationCanceledException)
        {
            return ([], null);
        }
    }

    public static IReadOnlyList<string> ParseSuggestions(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return [];

        try
        {
            using var doc = JsonDocument.Parse(json);
            if (!doc.RootElement.TryGetProperty("suggestions", out var arr) || arr.ValueKind != JsonValueKind.Array)
                return [];

            var list = new List<string>(3);
            foreach (var item in arr.EnumerateArray())
            {
                if (item.ValueKind == JsonValueKind.String)
                {
                    var text = item.GetString()?.Trim();
                    if (!string.IsNullOrWhiteSpace(text))
                        list.Add(text);
                }
            }

            return list.Take(3).ToList();
        }
        catch (JsonException)
        {
            return [];
        }
    }
}
