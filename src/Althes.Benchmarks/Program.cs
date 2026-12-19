using System.Text;
using System.Text.Json;
using Althes.Inference;

namespace Althes.Benchmarks;

internal static class Program
{
    public static async Task<int> Main(string[] args)
    {
        var opts = ParseArgs(args);
        if (opts is null)
        {
            Console.WriteLine("Usage: Althes.Benchmarks --provider llama|ollama --url <url> --model <model> --label <label> [--num-ctx 16384] [--thinking false] [--out <file>] [--skip-16k]");
            return 1;
        }

        ILlmProvider provider = opts.Provider.Equals("ollama", StringComparison.OrdinalIgnoreCase)
            ? new OllamaProvider(opts.Url)
            : new LlamaCppProvider(opts.Url);

        Console.WriteLine($"=== Althes Phase 0 Benchmark: {opts.Label} ({provider.Name} @ {opts.Url}, model={opts.Model}) ===");

        if (!await provider.IsHealthyAsync())
        {
            Console.Error.WriteLine($"Provider {provider.Name} at {opts.Url} is not healthy.");
            return 2;
        }

        var report = new StringBuilder();
        report.AppendLine($"# Phase 0 Screening: {opts.Label}");
        report.AppendLine();
        report.AppendLine($"- **Provider:** `{provider.Name}` (`{opts.Url}`)");
        report.AppendLine($"- **Model:** `{opts.Model}`");
        report.AppendLine($"- **NumCtx:** `{opts.NumCtx}` | **EnableThinking:** `{opts.EnableThinking}`");
        report.AppendLine($"- **Timestamp:** `{DateTimeOffset.Now:O}`");
        report.AppendLine();

        // Warmup small call
        Console.Write("Warmup... ");
        var warmup = await provider.CompleteAsync(new LlmChatRequest
        {
            Model = opts.Model,
            Messages = [new LlmMessage(LlmRole.User, "Responde solo con OK.")],
            MaxTokens = 16,
            Temperature = 0.0,
            NumCtx = opts.NumCtx,
            EnableThinking = opts.EnableThinking
        });
        Console.WriteLine($"done ({warmup.Metrics.TotalDurationMs:F0} ms, {warmup.Metrics.CompletionTokensPerSecond:F1} tok/s)");

        // 1. R7 Structured JSON Output
        report.AppendLine("## R7: Structured JSON Output");
        report.AppendLine();
        report.AppendLine("| ID | Valid JSON | Checks | TTFT (ms) | Gen (tok/s) | Tokens |");
        report.AppendLine("| --- | --- | --- | ---: | ---: | ---: |");

        int jsonValidCount = 0;
        int jsonSemanticCount = 0;
        var jsonDetails = new StringBuilder();

        foreach (var test in BenchmarkScenarios.JsonTests)
        {
            Console.Write($"Running {test.Id} ({test.Title})... ");
            var resp = await provider.CompleteAsync(new LlmChatRequest
            {
                Model = opts.Model,
                Messages =
                [
                    new LlmMessage(LlmRole.System, test.SystemPrompt),
                    new LlmMessage(LlmRole.User, test.UserPrompt)
                ],
                Temperature = 0.1,
                MaxTokens = 700,
                NumCtx = opts.NumCtx,
                JsonSchema = test.Schema,
                JsonSchemaName = test.Id.Replace('-', '_'),
                EnableThinking = opts.EnableThinking,
                Seed = 42
            });

            bool validJson = false;
            int hits = 0;
            try
            {
                using var doc = JsonDocument.Parse(resp.Content);
                validJson = doc.RootElement.ValueKind == JsonValueKind.Object;
            }
            catch
            {
                validJson = false;
            }

            if (validJson) jsonValidCount++;
            foreach (var sub in test.ExpectedSubstrings)
            {
                if (resp.Content.Contains(sub, StringComparison.OrdinalIgnoreCase))
                    hits++;
            }
            if (validJson && hits == test.ExpectedSubstrings.Length)
                jsonSemanticCount++;

            Console.WriteLine($"valid={validJson}, hits={hits}/{test.ExpectedSubstrings.Length}, {resp.Metrics.CompletionTokensPerSecond:F1} tok/s");
            report.AppendLine($"| {test.Id} | {(validJson ? "YES" : "NO")} | {hits}/{test.ExpectedSubstrings.Length} | {resp.Metrics.TimeToFirstTokenMs:F0} | {resp.Metrics.CompletionTokensPerSecond:F1} | {resp.Metrics.CompletionTokens} |");

            jsonDetails.AppendLine($"### {test.Id}: {test.Title}");
            jsonDetails.AppendLine("```json");
            jsonDetails.AppendLine(resp.Content.Trim());
            jsonDetails.AppendLine("```");
            jsonDetails.AppendLine();
        }

        report.AppendLine();
        report.AppendLine($"**R7 Summary:** {jsonValidCount}/{BenchmarkScenarios.JsonTests.Length} valid JSON, {jsonSemanticCount}/{BenchmarkScenarios.JsonTests.Length} passed all semantic checks.");
        report.AppendLine();

        // 2. R6 Prose Screening (ES/EN)
        report.AppendLine("## R6: Prose Screening (ES/EN)");
        report.AppendLine();
        report.AppendLine("| ID | Lang | Title | TTFT (ms) | Gen (tok/s) | Tokens |");
        report.AppendLine("| --- | --- | --- | ---: | ---: | ---: |");

        var proseDetails = new StringBuilder();
        foreach (var scene in BenchmarkScenarios.Prose)
        {
            Console.Write($"Running {scene.Id} ({scene.Title})... ");
            var resp = await provider.CompleteAsync(new LlmChatRequest
            {
                Model = opts.Model,
                Messages =
                [
                    new LlmMessage(LlmRole.System, scene.SystemPrompt),
                    new LlmMessage(LlmRole.User, scene.UserPrompt)
                ],
                Temperature = 0.75,
                MaxTokens = 550,
                NumCtx = opts.NumCtx,
                EnableThinking = opts.EnableThinking,
                Seed = 42
            });

            Console.WriteLine($"{resp.Metrics.CompletionTokens} tok @ {resp.Metrics.CompletionTokensPerSecond:F1} tok/s (TTFT {resp.Metrics.TimeToFirstTokenMs:F0} ms)");
            report.AppendLine($"| {scene.Id} | {scene.Language} | {scene.Title} | {resp.Metrics.TimeToFirstTokenMs:F0} | {resp.Metrics.CompletionTokensPerSecond:F1} | {resp.Metrics.CompletionTokens} |");

            proseDetails.AppendLine($"### {scene.Id} ({scene.Language}): {scene.Title}");
            proseDetails.AppendLine($"> **Player:** {scene.UserPrompt}");
            proseDetails.AppendLine();
            proseDetails.AppendLine(resp.Content.Trim());
            proseDetails.AppendLine();
        }

        // 3. R3 Latency & Prompt Cache Reuse (4K and optionally 16K)
        report.AppendLine();
        report.AppendLine("## R3: Context Latency and Prompt Cache Reuse");
        report.AppendLine();
        report.AppendLine("| Test | Prompt Tok | Cached Tok | TTFT (ms) | Prompt (tok/s) | Gen (tok/s) | Total (ms) | Recall |");
        report.AppendLine("| --- | ---: | ---: | ---: | ---: | ---: | ---: | --- |");

        int[] ctxSizes = opts.Skip16k ? [4000] : [4000, 14000];
        foreach (var ctxSize in ctxSizes)
        {
            var syntheticCtx = BenchmarkScenarios.BuildSyntheticContext(ctxSize);
            var sysMsg = new LlmMessage(LlmRole.System, "Eres un narrador asistente preciso. Responde en 2 frases cortas.\n\n" + syntheticCtx);
            var turn1User = new LlmMessage(LlmRole.User, "¿Cuál era la contraseña acordada con Elena para abrir la compuerta del faro?");

            Console.Write($"Running R3-{ctxSize} cold... ");
            var cold = await provider.CompleteAsync(new LlmChatRequest
            {
                Model = opts.Model,
                Messages = [sysMsg, turn1User],
                Temperature = 0.2,
                MaxTokens = 120,
                NumCtx = opts.NumCtx,
                EnableThinking = opts.EnableThinking,
                Seed = 42
            });
            var coldRecall = cold.Content.Contains("Cobre y Niebla", StringComparison.OrdinalIgnoreCase) ? "OK" : "MISS";
            Console.WriteLine($"TTFT={cold.Metrics.TimeToFirstTokenMs:F0}ms, gen={cold.Metrics.CompletionTokensPerSecond:F1} tok/s, recall={coldRecall}");
            report.AppendLine($"| ~{ctxSize / 1000}K cold | {cold.Metrics.PromptTokens} | {cold.Metrics.CachedPromptTokens} | {cold.Metrics.TimeToFirstTokenMs:F0} | {cold.Metrics.PromptTokensPerSecond:F1} | {cold.Metrics.CompletionTokensPerSecond:F1} | {cold.Metrics.TotalDurationMs:F0} | {coldRecall} |");

            var turn2Messages = new[]
            {
                sysMsg,
                turn1User,
                new LlmMessage(LlmRole.Assistant, cold.Content),
                new LlmMessage(LlmRole.User, "Bien. Ahora dime qué color tenía el sello de cera de la cofradía de fareros.")
            };

            Console.Write($"Running R3-{ctxSize} warm (cache reuse)... ");
            var warm = await provider.CompleteAsync(new LlmChatRequest
            {
                Model = opts.Model,
                Messages = turn2Messages,
                Temperature = 0.2,
                MaxTokens = 120,
                NumCtx = opts.NumCtx,
                EnableThinking = opts.EnableThinking,
                Seed = 42
            });
            var warmRecall = warm.Content.Contains("gris", StringComparison.OrdinalIgnoreCase) ? "OK" : "MISS";
            Console.WriteLine($"TTFT={warm.Metrics.TimeToFirstTokenMs:F0}ms, cached={warm.Metrics.CachedPromptTokens}, gen={warm.Metrics.CompletionTokensPerSecond:F1} tok/s, recall={warmRecall}");
            report.AppendLine($"| ~{ctxSize / 1000}K warm | {warm.Metrics.PromptTokens} | {warm.Metrics.CachedPromptTokens} | {warm.Metrics.TimeToFirstTokenMs:F0} | {warm.Metrics.PromptTokensPerSecond:F1} | {warm.Metrics.CompletionTokensPerSecond:F1} | {warm.Metrics.TotalDurationMs:F0} | {warmRecall} |");
        }

        report.AppendLine();
        report.AppendLine("## Prose Outputs (R6)");
        report.AppendLine();
        report.Append(proseDetails);
        report.AppendLine("## JSON Outputs (R7)");
        report.AppendLine();
        report.Append(jsonDetails);

        var outPath = opts.OutPath ?? Path.Combine("benchmarks", "results", $"{Sanitize(opts.Label)}.md");
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(outPath))!);
        await File.WriteAllTextAsync(outPath, report.ToString(), Encoding.UTF8);
        Console.WriteLine($"Report written to: {Path.GetFullPath(outPath)}");
        return 0;
    }

    private static string Sanitize(string s) =>
        string.Concat(s.Select(c => char.IsLetterOrDigit(c) || c == '-' || c == '_' ? c : '_'));

    private sealed record CliOptions(
        string Provider,
        string Url,
        string Model,
        string Label,
        int NumCtx,
        bool EnableThinking,
        string? OutPath,
        bool Skip16k);

    private static CliOptions? ParseArgs(string[] args)
    {
        string? provider = null, url = null, model = null, label = null, outPath = null;
        int numCtx = 16384;
        bool thinking = false;
        bool skip16k = false;

        for (int i = 0; i < args.Length; i++)
        {
            switch (args[i])
            {
                case "--provider" when i + 1 < args.Length: provider = args[++i]; break;
                case "--url" when i + 1 < args.Length: url = args[++i]; break;
                case "--model" when i + 1 < args.Length: model = args[++i]; break;
                case "--label" when i + 1 < args.Length: label = args[++i]; break;
                case "--num-ctx" when i + 1 < args.Length: numCtx = int.Parse(args[++i]); break;
                case "--thinking" when i + 1 < args.Length: thinking = bool.Parse(args[++i]); break;
                case "--out" when i + 1 < args.Length: outPath = args[++i]; break;
                case "--skip-16k": skip16k = true; break;
            }
        }

        if (provider is null || url is null || model is null || label is null)
            return null;

        return new CliOptions(provider, url, model, label, numCtx, thinking, outPath, skip16k);
    }
}
