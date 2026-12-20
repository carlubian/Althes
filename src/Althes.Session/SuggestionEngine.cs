using System.Text.Json;
using System.Text.RegularExpressions;
using Althes.Domain;
using Althes.Inference;

namespace Althes.Session;

public sealed partial class SuggestionEngine
{
    [GeneratedRegex(@"(?:^|\s)\d+[\.\)]\s+", RegexOptions.CultureInvariant)]
    private static partial Regex NumberedListSplitRegex();

    [GeneratedRegex(@"^\s*(?:[-•*]|\d+[\.\)])\s+", RegexOptions.CultureInvariant)]
    private static partial Regex LeadingBulletRegex();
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
            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var item in arr.EnumerateArray())
            {
                if (item.ValueKind != JsonValueKind.String)
                    continue;

                var raw = item.GetString()?.Trim();
                if (string.IsNullOrWhiteSpace(raw))
                    continue;

                // Handle models that occasionally pack "1. ... 2. ... 3. ..." into one array entry
                var parts = NumberedListSplitRegex().Matches(raw).Count >= 2
                    ? NumberedListSplitRegex().Split(raw)
                    : [raw];

                foreach (var part in parts)
                {
                    var cleaned = LeadingBulletRegex().Replace(part.Trim(), string.Empty).Trim();
                    if (!string.IsNullOrWhiteSpace(cleaned) && seen.Add(cleaned))
                    {
                        list.Add(cleaned);
                        if (list.Count == 3)
                            return list;
                    }
                }
            }

            return list;
        }
        catch (JsonException)
        {
            return [];
        }
    }
}
