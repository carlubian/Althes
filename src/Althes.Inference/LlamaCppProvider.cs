using System.Diagnostics;
using System.Net;
using System.Net.Http.Json;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Extensions.Logging;

namespace Althes.Inference;

public sealed record LlamaCppOptions
{
    public TimeSpan ModelUnloadTimeout { get; init; } = TimeSpan.FromSeconds(30);
    public TimeSpan ModelLoadTimeout { get; init; } = TimeSpan.FromSeconds(240);
    public TimeSpan ModelPollInterval { get; init; } = TimeSpan.FromMilliseconds(250);
}

public sealed class LlamaCppProvider : ILlmProvider
{
    private readonly HttpClient _http;
    private readonly LlamaCppOptions _options;
    private readonly ILogger<LlamaCppProvider>? _logger;

    public string Name => "llama.cpp";

    public LlamaCppProvider(
        HttpClient http,
        LlamaCppOptions? options = null,
        ILogger<LlamaCppProvider>? logger = null)
    {
        _http = http;
        _options = options ?? new LlamaCppOptions();
        _logger = logger;
    }

    public LlamaCppProvider(
        string baseUrl = "http://127.0.0.1:8080",
        LlamaCppOptions? options = null,
        ILogger<LlamaCppProvider>? logger = null)
        : this(new HttpClient { BaseAddress = new Uri(baseUrl), Timeout = TimeSpan.FromMinutes(15) }, options, logger)
    {
    }

    public async Task<bool> IsHealthyAsync(CancellationToken ct = default)
    {
        try
        {
            using var resp = await _http.GetAsync("/health", ct);
            if (resp.IsSuccessStatusCode)
                return true;

            // Router mode may return 200 on /models even when no model is currently loaded
            using var modelsResp = await _http.GetAsync("/models", ct);
            return modelsResp.IsSuccessStatusCode;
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

    public async Task<LlmModelState> GetModelStateAsync(string model, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(model))
            return LlmModelState.Unknown;

        try
        {
            using var resp = await _http.GetAsync("/models", ct);
            if (!resp.IsSuccessStatusCode)
                return LlmModelState.Unknown;

            var json = await resp.Content.ReadAsStringAsync(ct);
            using var doc = JsonDocument.Parse(json);
            if (!doc.RootElement.TryGetProperty("data", out var data) || data.ValueKind != JsonValueKind.Array)
                return LlmModelState.Unknown;

            foreach (var item in data.EnumerateArray())
            {
                if (!item.TryGetProperty("id", out var idEl)
                    || !string.Equals(idEl.GetString(), model, StringComparison.OrdinalIgnoreCase))
                    continue;

                if (!item.TryGetProperty("status", out var statusEl))
                    return LlmModelState.Loaded; // Single-model /models response without status object

                string? value = statusEl.ValueKind switch
                {
                    JsonValueKind.Object when statusEl.TryGetProperty("value", out var v) && v.ValueKind == JsonValueKind.String => v.GetString(),
                    JsonValueKind.String => statusEl.GetString(),
                    _ => null
                };

                return value?.ToLowerInvariant() switch
                {
                    "loaded" => LlmModelState.Loaded,
                    "loading" => LlmModelState.Loading,
                    "unloaded" => LlmModelState.Unloaded,
                    _ => LlmModelState.Unknown
                };
            }
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            _logger?.LogDebug(ex, "Failed to query llama.cpp /models state for {Model}.", model);
        }

        return LlmModelState.Unknown;
    }

    public async Task LoadAsync(string model, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(model))
            return;

        var currentState = await GetModelStateAsync(model, ct);
        if (currentState == LlmModelState.Loaded)
            return;

        var sw = Stopwatch.StartNew();
        using var resp = await _http.PostAsJsonAsync("/models/load", new { model }, ct);
        if (resp.StatusCode == HttpStatusCode.NotFound)
        {
            // Single-model llama-server without router mode
            return;
        }

        if (!resp.IsSuccessStatusCode)
        {
            var err = await resp.Content.ReadAsStringAsync(ct);
            throw new HttpRequestException($"llama.cpp /models/load failed ({(int)resp.StatusCode}): {err}");
        }

        var deadline = DateTimeOffset.UtcNow + _options.ModelLoadTimeout;
        while (DateTimeOffset.UtcNow < deadline)
        {
            var state = await GetModelStateAsync(model, ct);
            if (state == LlmModelState.Loaded)
            {
                _logger?.LogInformation("Loaded llama.cpp model {Model} in {ElapsedMs:F0} ms.", model, sw.Elapsed.TotalMilliseconds);
                return;
            }

            if (state == LlmModelState.Unknown)
                return;

            await Task.Delay(_options.ModelPollInterval, ct);
        }

        throw new TimeoutException($"Timed out waiting for llama.cpp model '{model}' to load after {_options.ModelLoadTimeout.TotalSeconds:F0}s.");
    }

    public async Task UnloadAsync(string? model = null, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(model))
            return;

        var sw = Stopwatch.StartNew();
        HttpResponseMessage resp;
        try
        {
            resp = await _http.PostAsJsonAsync("/models/unload", new { model }, ct);
        }
        catch (HttpRequestException ex)
        {
            _logger?.LogWarning(ex, "llama.cpp /models/unload request failed for {Model}.", model);
            return;
        }

        using (resp)
        {
            if (resp.StatusCode == HttpStatusCode.NotFound)
            {
                // Single-model llama-server without router mode
                return;
            }

            if (!resp.IsSuccessStatusCode)
            {
                var err = await resp.Content.ReadAsStringAsync(ct);
                throw new HttpRequestException($"llama.cpp /models/unload failed ({(int)resp.StatusCode}): {err}");
            }
        }

        // Phase 0 takeaway #2: /models/unload returns 200 asynchronously; poll /models until unloaded
        var deadline = DateTimeOffset.UtcNow + _options.ModelUnloadTimeout;
        while (DateTimeOffset.UtcNow < deadline)
        {
            var state = await GetModelStateAsync(model, ct);
            if (state is LlmModelState.Unloaded or LlmModelState.Unknown)
            {
                _logger?.LogInformation("Unloaded llama.cpp model {Model} in {ElapsedMs:F0} ms.", model, sw.Elapsed.TotalMilliseconds);
                return;
            }

            await Task.Delay(_options.ModelPollInterval, ct);
        }

        throw new TimeoutException($"Timed out waiting for llama.cpp model '{model}' to unload after {_options.ModelUnloadTimeout.TotalSeconds:F0}s.");
    }

    public Task<LlmSlotCacheResult> SaveSlotCacheAsync(
        string model,
        string filename,
        int slotId = 0,
        CancellationToken ct = default)
        => ExecuteSlotActionAsync("save", model, filename, slotId, ct);

    public Task<LlmSlotCacheResult> RestoreSlotCacheAsync(
        string model,
        string filename,
        int slotId = 0,
        CancellationToken ct = default)
        => ExecuteSlotActionAsync("restore", model, filename, slotId, ct);

    private async Task<LlmSlotCacheResult> ExecuteSlotActionAsync(
        string action,
        string model,
        string filename,
        int slotId,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(filename))
            return new LlmSlotCacheResult { Success = false, Error = "Filename is required." };

        var sw = Stopwatch.StartNew();
        string[] candidateUrls = string.IsNullOrWhiteSpace(model)
            ? [$"/slots/{slotId}?action={action}"]
            : [$"/slots/{slotId}?action={action}&model={Uri.EscapeDataString(model)}", $"/slots/{slotId}?action={action}"];

        string? lastError = null;
        foreach (var url in candidateUrls)
        {
            try
            {
                var payload = string.IsNullOrWhiteSpace(model)
                    ? (object)new { filename }
                    : new { filename, model };

                using var resp = await _http.PostAsJsonAsync(url, payload, ct);
                var body = await resp.Content.ReadAsStringAsync(ct);
                if (!resp.IsSuccessStatusCode)
                {
                    lastError = $"HTTP {(int)resp.StatusCode}: {body}";
                    continue;
                }

                int tokens = 0;
                try
                {
                    using var doc = JsonDocument.Parse(body);
                    var root = doc.RootElement;
                    if (root.TryGetProperty("n_saved", out var ns) && ns.TryGetInt32(out var saved))
                        tokens = saved;
                    else if (root.TryGetProperty("n_restored", out var nr) && nr.TryGetInt32(out var restored))
                        tokens = restored;
                }
                catch
                {
                    // Response body may be empty or non-JSON; treat HTTP 200 as success
                }

                _logger?.LogInformation(
                    "llama.cpp slot {SlotId} {Action} ({Filename}) succeeded: {Tokens} tokens in {ElapsedMs:F0} ms.",
                    slotId, action, filename, tokens, sw.Elapsed.TotalMilliseconds);

                return new LlmSlotCacheResult
                {
                    Success = true,
                    Tokens = tokens,
                    DurationMs = sw.Elapsed.TotalMilliseconds
                };
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                lastError = ex.Message;
            }
        }

        _logger?.LogWarning(
            "llama.cpp slot {SlotId} {Action} ({Filename}) failed after {ElapsedMs:F0} ms: {Error}",
            slotId, action, filename, sw.Elapsed.TotalMilliseconds, lastError);

        return new LlmSlotCacheResult
        {
            Success = false,
            DurationMs = sw.Elapsed.TotalMilliseconds,
            Error = lastError ?? "Unknown slot error."
        };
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
