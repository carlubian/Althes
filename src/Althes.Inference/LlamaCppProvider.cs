using System.Diagnostics;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Althes.Inference;

public sealed class LlamaCppProvider : ILlmProvider
{
    private readonly HttpClient _http;

    public string Name => "llama.cpp";

    public LlamaCppProvider(HttpClient http)
    {
        _http = http;
    }

    public LlamaCppProvider(string baseUrl = "http://127.0.0.1:8080")
        : this(new HttpClient { BaseAddress = new Uri(baseUrl), Timeout = TimeSpan.FromMinutes(15) })
    {
    }

    public async Task<bool> IsHealthyAsync(CancellationToken ct = default)
    {
        try
        {
            using var resp = await _http.GetAsync("/health", ct);
            return resp.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    public async Task<LlmChatResponse> CompleteAsync(LlmChatRequest request, CancellationToken ct = default)
    {
        var content = new StringBuilder();
        var reasoning = new StringBuilder();
        string? finishReason = null;
        LlmMetrics? metrics = null;

        await foreach (var chunk in StreamAsync(request, ct))
        {
            if (chunk.ContentDelta is not null)
                content.Append(chunk.ContentDelta);
            if (chunk.ReasoningDelta is not null)
                reasoning.Append(chunk.ReasoningDelta);
            if (chunk.FinishReason is not null)
                finishReason = chunk.FinishReason;
            if (chunk.Metrics is not null)
                metrics = chunk.Metrics;
        }

        return new LlmChatResponse
        {
            Content = content.ToString(),
            ReasoningContent = reasoning.Length > 0 ? reasoning.ToString() : null,
            FinishReason = finishReason,
            Metrics = metrics ?? new LlmMetrics()
        };
    }

    public async IAsyncEnumerable<LlmStreamChunk> StreamAsync(
        LlmChatRequest request,
        [EnumeratorCancellation] CancellationToken ct = default)
    {
        var payload = BuildPayload(request, stream: true);
        using var httpRequest = new HttpRequestMessage(HttpMethod.Post, "/v1/chat/completions")
        {
            Content = new StringContent(payload.ToJsonString(), Encoding.UTF8, "application/json")
        };

        var sw = Stopwatch.StartNew();
        double? ttftMs = null;
        int promptTokens = 0;
        int cachedTokens = 0;
        int completionTokens = 0;
        double promptTps = 0;
        double completionTps = 0;
        string? finishReason = null;

        using var response = await _http.SendAsync(httpRequest, HttpCompletionOption.ResponseHeadersRead, ct);
        if (!response.IsSuccessStatusCode)
        {
            var err = await response.Content.ReadAsStringAsync(ct);
            throw new HttpRequestException($"llama.cpp error {(int)response.StatusCode}: {err}");
        }

        await using var stream = await response.Content.ReadAsStreamAsync(ct);
        using var reader = new StreamReader(stream, Encoding.UTF8);

        while (await reader.ReadLineAsync(ct) is { } line)
        {
            if (string.IsNullOrWhiteSpace(line) || !line.StartsWith("data:", StringComparison.Ordinal))
                continue;

            var data = line["data:".Length..].Trim();
            if (data == "[DONE]")
                break;

            using var doc = JsonDocument.Parse(data);
            var root = doc.RootElement;

            if (root.TryGetProperty("timings", out var timings) && timings.ValueKind == JsonValueKind.Object)
            {
                if (timings.TryGetProperty("prompt_n", out var pn)) promptTokens = pn.GetInt32();
                if (timings.TryGetProperty("cache_n", out var cn)) cachedTokens = cn.GetInt32();
                if (timings.TryGetProperty("predicted_n", out var prn)) completionTokens = prn.GetInt32();
                if (timings.TryGetProperty("prompt_per_second", out var pps)) promptTps = pps.GetDouble();
                if (timings.TryGetProperty("predicted_per_second", out var prps)) completionTps = prps.GetDouble();
            }

            if (root.TryGetProperty("usage", out var usage) && usage.ValueKind == JsonValueKind.Object)
            {
                if (promptTokens == 0 && usage.TryGetProperty("prompt_tokens", out var pt))
                    promptTokens = pt.GetInt32();
                if (completionTokens == 0 && usage.TryGetProperty("completion_tokens", out var ctEl))
                    completionTokens = ctEl.GetInt32();
            }

            if (!root.TryGetProperty("choices", out var choices) || choices.GetArrayLength() == 0)
                continue;

            var choice = choices[0];
            if (choice.TryGetProperty("finish_reason", out var fr) && fr.ValueKind == JsonValueKind.String)
                finishReason = fr.GetString();

            if (!choice.TryGetProperty("delta", out var delta) || delta.ValueKind != JsonValueKind.Object)
                continue;

            string? contentDelta = delta.TryGetProperty("content", out var c) && c.ValueKind == JsonValueKind.String
                ? c.GetString()
                : null;
            string? reasoningDelta = delta.TryGetProperty("reasoning_content", out var rc) && rc.ValueKind == JsonValueKind.String
                ? rc.GetString()
                : null;

            if (ttftMs is null && (!string.IsNullOrEmpty(contentDelta) || !string.IsNullOrEmpty(reasoningDelta)))
                ttftMs = sw.Elapsed.TotalMilliseconds;

            if (contentDelta is not null || reasoningDelta is not null)
            {
                yield return new LlmStreamChunk
                {
                    ContentDelta = contentDelta,
                    ReasoningDelta = reasoningDelta
                };
            }
        }

        sw.Stop();
        var totalMs = sw.Elapsed.TotalMilliseconds;
        var resolvedTtft = ttftMs ?? totalMs;
        if (completionTps == 0 && completionTokens > 0 && totalMs > resolvedTtft)
            completionTps = completionTokens / ((totalMs - resolvedTtft) / 1000.0);

        yield return new LlmStreamChunk
        {
            IsDone = true,
            FinishReason = finishReason,
            Metrics = new LlmMetrics
            {
                TimeToFirstTokenMs = resolvedTtft,
                TotalDurationMs = totalMs,
                PromptTokens = promptTokens,
                CachedPromptTokens = cachedTokens,
                CompletionTokens = completionTokens,
                PromptTokensPerSecond = promptTps,
                CompletionTokensPerSecond = completionTps
            }
        };
    }

    public async Task UnloadAsync(string? model = null, CancellationToken ct = default)
    {
        // Only applicable when llama-server runs in router mode; single-model instances unload via process stop.
        if (string.IsNullOrWhiteSpace(model))
            return;

        try
        {
            using var resp = await _http.PostAsJsonAsync("/models/unload", new { model }, ct);
        }
        catch
        {
            // Ignore if server is in single-model mode.
        }
    }

    public static JsonObject BuildPayload(LlmChatRequest request, bool stream)
    {
        var messages = new JsonArray();
        foreach (var msg in request.Messages)
        {
            messages.Add(new JsonObject
            {
                ["role"] = msg.ToApiRole(),
                ["content"] = msg.Content
            });
        }

        var obj = new JsonObject
        {
            ["model"] = request.Model,
            ["messages"] = messages,
            ["temperature"] = request.Temperature,
            ["max_tokens"] = request.MaxTokens,
            ["stream"] = stream,
            ["cache_prompt"] = true
        };

        if (stream)
        {
            obj["stream_options"] = new JsonObject { ["include_usage"] = true };
        }

        if (request.RepeatPenalty.HasValue)
            obj["repeat_penalty"] = request.RepeatPenalty.Value;

        if (request.Seed.HasValue)
            obj["seed"] = request.Seed.Value;

        if (!string.IsNullOrWhiteSpace(request.JsonSchema))
        {
            obj["response_format"] = new JsonObject
            {
                ["type"] = "json_schema",
                ["json_schema"] = new JsonObject
                {
                    ["name"] = request.JsonSchemaName,
                    ["strict"] = true,
                    ["schema"] = JsonNode.Parse(request.JsonSchema)
                }
            };
        }

        if (request.EnableThinking.HasValue)
        {
            obj["chat_template_kwargs"] = new JsonObject
            {
                ["enable_thinking"] = request.EnableThinking.Value
            };
        }

        return obj;
    }
}
