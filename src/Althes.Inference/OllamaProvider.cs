using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Althes.Inference;

public sealed class OllamaProvider : ILlmProvider
{
    private readonly HttpClient _http;

    public string Name => "ollama";

    public OllamaProvider(HttpClient http)
    {
        _http = http;
    }

    public OllamaProvider(string baseUrl = "http://127.0.0.1:11434")
        : this(new HttpClient { BaseAddress = new Uri(baseUrl), Timeout = TimeSpan.FromMinutes(15) })
    {
    }

    public async Task<bool> IsHealthyAsync(CancellationToken ct = default)
    {
        try
        {
            using var resp = await _http.GetAsync("/api/version", ct);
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
        using var httpRequest = new HttpRequestMessage(HttpMethod.Post, "/api/chat")
        {
            Content = new StringContent(payload.ToJsonString(), Encoding.UTF8, "application/json")
        };

        var sw = Stopwatch.StartNew();
        double? ttftMs = null;
        int promptTokens = 0;
        int completionTokens = 0;
        double promptTps = 0;
        double completionTps = 0;
        string? finishReason = null;

        using var response = await _http.SendAsync(httpRequest, HttpCompletionOption.ResponseHeadersRead, ct);
        if (!response.IsSuccessStatusCode)
        {
            var err = await response.Content.ReadAsStringAsync(ct);
            throw new HttpRequestException($"Ollama error {(int)response.StatusCode}: {err}");
        }

        await using var stream = await response.Content.ReadAsStreamAsync(ct);
        using var reader = new StreamReader(stream, Encoding.UTF8);

        while (await reader.ReadLineAsync(ct) is { } line)
        {
            if (string.IsNullOrWhiteSpace(line))
                continue;

            using var doc = JsonDocument.Parse(line);
            var root = doc.RootElement;

            if (root.TryGetProperty("message", out var msg) && msg.ValueKind == JsonValueKind.Object)
            {
                string? contentDelta = msg.TryGetProperty("content", out var c) && c.ValueKind == JsonValueKind.String
                    ? c.GetString()
                    : null;
                string? reasoningDelta = msg.TryGetProperty("thinking", out var th) && th.ValueKind == JsonValueKind.String
                    ? th.GetString()
                    : null;

                if (ttftMs is null && (!string.IsNullOrEmpty(contentDelta) || !string.IsNullOrEmpty(reasoningDelta)))
                    ttftMs = sw.Elapsed.TotalMilliseconds;

                if (!string.IsNullOrEmpty(contentDelta) || !string.IsNullOrEmpty(reasoningDelta))
                {
                    yield return new LlmStreamChunk
                    {
                        ContentDelta = string.IsNullOrEmpty(contentDelta) ? null : contentDelta,
                        ReasoningDelta = string.IsNullOrEmpty(reasoningDelta) ? null : reasoningDelta
                    };
                }
            }

            if (root.TryGetProperty("done", out var doneEl) && doneEl.GetBoolean())
            {
                if (root.TryGetProperty("done_reason", out var dr) && dr.ValueKind == JsonValueKind.String)
                    finishReason = dr.GetString();
                if (root.TryGetProperty("prompt_eval_count", out var pec))
                    promptTokens = pec.GetInt32();
                if (root.TryGetProperty("eval_count", out var ec))
                    completionTokens = ec.GetInt32();
                if (root.TryGetProperty("prompt_eval_duration", out var ped) && ped.GetInt64() > 0 && promptTokens > 0)
                    promptTps = promptTokens / (ped.GetInt64() / 1_000_000_000.0);
                if (root.TryGetProperty("eval_duration", out var ed) && ed.GetInt64() > 0 && completionTokens > 0)
                    completionTps = completionTokens / (ed.GetInt64() / 1_000_000_000.0);
                break;
            }
        }

        sw.Stop();
        var totalMs = sw.Elapsed.TotalMilliseconds;
        yield return new LlmStreamChunk
        {
            IsDone = true,
            FinishReason = finishReason,
            Metrics = new LlmMetrics
            {
                TimeToFirstTokenMs = ttftMs ?? totalMs,
                TotalDurationMs = totalMs,
                PromptTokens = promptTokens,
                CachedPromptTokens = 0, // Ollama does not expose cached token count directly
                CompletionTokens = completionTokens,
                PromptTokensPerSecond = promptTps,
                CompletionTokensPerSecond = completionTps
            }
        };
    }

    public async Task UnloadAsync(string? model = null, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(model))
            return;

        var payload = new JsonObject
        {
            ["model"] = model,
            ["messages"] = new JsonArray(),
            ["keep_alive"] = 0
        };
        using var req = new HttpRequestMessage(HttpMethod.Post, "/api/chat")
        {
            Content = new StringContent(payload.ToJsonString(), Encoding.UTF8, "application/json")
        };
        using var resp = await _http.SendAsync(req, ct);
        resp.EnsureSuccessStatusCode();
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

        var options = new JsonObject
        {
            ["temperature"] = request.Temperature,
            ["num_predict"] = request.MaxTokens
        };
        if (request.NumCtx.HasValue)
            options["num_ctx"] = request.NumCtx.Value;
        if (request.Seed.HasValue)
            options["seed"] = request.Seed.Value;

        var obj = new JsonObject
        {
            ["model"] = request.Model,
            ["messages"] = messages,
            ["stream"] = stream,
            ["options"] = options
        };

        if (!string.IsNullOrWhiteSpace(request.JsonSchema))
            obj["format"] = JsonNode.Parse(request.JsonSchema);

        if (request.EnableThinking.HasValue)
            obj["think"] = request.EnableThinking.Value;

        if (!string.IsNullOrWhiteSpace(request.KeepAlive))
            obj["keep_alive"] = request.KeepAlive;

        return obj;
    }
}
