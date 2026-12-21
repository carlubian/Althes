using System.Diagnostics;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Extensions.Logging;

namespace Althes.Inference;

public sealed class ComfyUiClient : IImageGenerator
{
    private readonly HttpClient _http;
    private readonly ComfyUiOptions _options;
    private readonly ILogger<ComfyUiClient>? _logger;

    public string Name => "comfyui";

    public ComfyUiClient(
        HttpClient http,
        ComfyUiOptions? options = null,
        ILogger<ComfyUiClient>? logger = null)
    {
        _http = http ?? throw new ArgumentNullException(nameof(http));
        _options = options ?? new ComfyUiOptions();
        _logger = logger;
    }

    public ComfyUiClient(
        ComfyUiOptions? options = null,
        ILogger<ComfyUiClient>? logger = null)
        : this(
            new HttpClient
            {
                BaseAddress = new Uri((options ?? new ComfyUiOptions()).BaseUrl),
                Timeout = TimeSpan.FromMinutes(15)
            },
            options,
            logger)
    {
    }

    public async Task<bool> IsHealthyAsync(CancellationToken ct = default)
    {
        try
        {
            using var resp = await _http.GetAsync("/system_stats", ct);
            return resp.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    public async Task<string> UploadImageAsync(
        string filePath,
        string? fileName = null,
        CancellationToken ct = default)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException($"Reference image not found: '{filePath}'.", filePath);

        var resolvedName = string.IsNullOrWhiteSpace(fileName)
            ? Path.GetFileName(filePath)
            : Path.GetFileName(fileName);

        await using var fileStream = File.OpenRead(filePath);
        using var form = new MultipartFormDataContent();
        using var fileContent = new StreamContent(fileStream);
        fileContent.Headers.ContentType = new MediaTypeHeaderValue(GuessContentType(resolvedName));

        form.Add(fileContent, "image", resolvedName);
        form.Add(new StringContent("true"), "overwrite");
        if (!string.IsNullOrWhiteSpace(_options.UploadSubfolder))
            form.Add(new StringContent(_options.UploadSubfolder), "subfolder");

        using var resp = await _http.PostAsync("/upload/image", form, ct);
        var body = await resp.Content.ReadAsStringAsync(ct);
        if (!resp.IsSuccessStatusCode)
            throw new HttpRequestException($"ComfyUI /upload/image failed ({(int)resp.StatusCode}): {body}");

        using var doc = JsonDocument.Parse(body);
        var root = doc.RootElement;
        var uploadedName = root.TryGetProperty("name", out var nameEl) ? nameEl.GetString() : resolvedName;
        var subfolder = root.TryGetProperty("subfolder", out var subEl) ? subEl.GetString() : string.Empty;

        if (string.IsNullOrWhiteSpace(uploadedName))
            uploadedName = resolvedName;

        return string.IsNullOrWhiteSpace(subfolder)
            ? uploadedName
            : $"{subfolder.TrimEnd('/')}/{uploadedName}";
    }

    public async Task<ImageGenerationResult> GenerateAsync(
        ImageGenerationRequest request,
        Func<ImageGenerationProgress, Task>? onProgress = null,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var sw = Stopwatch.StartNew();
        var clientId = Guid.NewGuid().ToString("N");
        bool shouldFreeMemory = false;

        try
        {
            // 1. Upload reference images (capped at MaxReferences)
            var uploadedRefs = new List<UploadedReferenceImage>();
            int maxRefs = Math.Max(0, _options.MaxReferences);
            if (request.References.Count > 0 && maxRefs > 0)
            {
                await EmitProgressAsync(onProgress, new ImageGenerationProgress
                {
                    Stage = "uploading_references",
                    Message = "Subiendo imágenes de referencia a ComfyUI..."
                });

                foreach (var reference in request.References.Take(maxRefs))
                {
                    var uploadedName = await UploadImageAsync(reference.FilePath, reference.FileName, ct);
                    double mp = reference.Megapixels ?? (reference.Role == ImageReferenceRole.LocationReference
                        ? _options.LocationReferenceMegapixels
                        : _options.CharacterReferenceMegapixels);
                    uploadedRefs.Add(new UploadedReferenceImage(uploadedName, reference.Role, mp));
                }
            }

            // 2. Build Flux.2 Klein workflow
            var built = Flux2KleinWorkflowBuilder.Build(request, uploadedRefs, _options);

            // 3. Connect WebSocket before queueing /prompt so we never miss early progress events
            using var ws = await TryConnectWebSocketAsync(clientId, ct);

            // 4. Queue prompt
            await EmitProgressAsync(onProgress, new ImageGenerationProgress
            {
                Stage = "queued",
                TotalSteps = built.Steps,
                Message = "Enviando escena a ComfyUI..."
            });

            var promptPayload = new JsonObject
            {
                ["prompt"] = built.Graph,
                ["client_id"] = clientId
            };

            using var promptReq = new HttpRequestMessage(HttpMethod.Post, "/prompt")
            {
                Content = new StringContent(promptPayload.ToJsonString(), Encoding.UTF8, "application/json")
            };

            using var promptResp = await _http.SendAsync(promptReq, ct);
            var promptBody = await promptResp.Content.ReadAsStringAsync(ct);
            if (!promptResp.IsSuccessStatusCode)
                throw new HttpRequestException($"ComfyUI /prompt failed ({(int)promptResp.StatusCode}): {promptBody}");

            shouldFreeMemory = true;
            string promptId;
            using (var doc = JsonDocument.Parse(promptBody))
            {
                promptId = doc.RootElement.GetProperty("prompt_id").GetString()
                    ?? throw new InvalidOperationException("ComfyUI /prompt response did not contain prompt_id.");
            }

            _logger?.LogInformation(
                "Queued ComfyUI prompt {PromptId} ({Width}x{Height}, steps={Steps}, cfg={Cfg}, nsfw={Nsfw}, refs={RefCount}).",
                promptId, built.Width, built.Height, built.Steps, built.Cfg, built.UseNsfwLora, uploadedRefs.Count);

            // 5. Wait for completion (WS progress if available, otherwise /history polling)
            using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            timeoutCts.CancelAfter(_options.GenerationTimeout);

            try
            {
                if (ws is not null)
                {
                    await WaitViaWebSocketAsync(ws, promptId, built.Steps, onProgress, timeoutCts.Token);
                }
                else
                {
                    await WaitViaHistoryPollingAsync(promptId, timeoutCts.Token);
                }
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                _logger?.LogInformation("ComfyUI generation {PromptId} cancelled by caller; sending /interrupt.", promptId);
                await SafeInterruptAsync();
                throw;
            }

            // 6. Retrieve output filename from /history/{promptId}
            var (filename, subfolder, folderType) = await ResolveOutputImageInfoAsync(promptId, timeoutCts.Token);

            // 7. Download generated image bytes from /view
            await EmitProgressAsync(onProgress, new ImageGenerationProgress
            {
                Stage = "downloading",
                CurrentStep = built.Steps,
                TotalSteps = built.Steps,
                Message = "Descargando imagen generada..."
            });

            var query = $"filename={Uri.EscapeDataString(filename)}" +
                        $"&subfolder={Uri.EscapeDataString(subfolder)}" +
                        $"&type={Uri.EscapeDataString(folderType)}";
            using var viewResp = await _http.GetAsync($"/view?{query}", timeoutCts.Token);
            if (!viewResp.IsSuccessStatusCode)
            {
                var err = await viewResp.Content.ReadAsStringAsync(timeoutCts.Token);
                throw new HttpRequestException($"ComfyUI /view failed ({(int)viewResp.StatusCode}): {err}");
            }

            var bytes = await viewResp.Content.ReadAsByteArrayAsync(timeoutCts.Token);
            sw.Stop();

            var ext = Path.GetExtension(filename);
            if (string.IsNullOrWhiteSpace(ext))
                ext = ".png";

            _logger?.LogInformation(
                "ComfyUI prompt {PromptId} completed in {ElapsedMs} ms ({Bytes} bytes).",
                promptId, sw.ElapsedMilliseconds, bytes.Length);

            return new ImageGenerationResult
            {
                ImageBytes = bytes,
                ContentType = GuessContentType(filename),
                FileExtension = ext.ToLowerInvariant(),
                Seed = built.Seed,
                WorkflowName = built.WorkflowName,
                Width = built.Width,
                Height = built.Height,
                UseNsfwLora = built.UseNsfwLora,
                DurationMs = sw.ElapsedMilliseconds,
                PromptId = promptId
            };
        }
        finally
        {
            if (shouldFreeMemory)
            {
                await SafeFreeMemoryAsync();
            }
        }
    }

    public async Task FreeMemoryAsync(CancellationToken ct = default)
    {
        var sw = Stopwatch.StartNew();
        using var resp = await _http.PostAsJsonAsync(
            "/free",
            new { unload_models = true, free_memory = true },
            ct);
        if (!resp.IsSuccessStatusCode)
        {
            var err = await resp.Content.ReadAsStringAsync(ct);
            throw new HttpRequestException($"ComfyUI /free failed ({(int)resp.StatusCode}): {err}");
        }

        _logger?.LogInformation("ComfyUI /free completed in {ElapsedMs:F0} ms.", sw.Elapsed.TotalMilliseconds);
    }

    public async Task InterruptAsync(CancellationToken ct = default)
    {
        using var resp = await _http.PostAsync("/interrupt", content: null, ct);
        resp.EnsureSuccessStatusCode();
    }

    private async Task<ClientWebSocket?> TryConnectWebSocketAsync(string clientId, CancellationToken ct)
    {
        if (!_options.EnableWebSocketProgress || _http.BaseAddress is null)
            return null;

        var wsScheme = _http.BaseAddress.Scheme.Equals("https", StringComparison.OrdinalIgnoreCase) ? "wss" : "ws";
        var builder = new UriBuilder(_http.BaseAddress)
        {
            Scheme = wsScheme,
            Path = "/ws",
            Query = $"clientId={Uri.EscapeDataString(clientId)}"
        };

        var ws = new ClientWebSocket();
        try
        {
            using var connectCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            connectCts.CancelAfter(TimeSpan.FromSeconds(5));
            await ws.ConnectAsync(builder.Uri, connectCts.Token);
            return ws;
        }
        catch (Exception ex) when (ex is not OperationCanceledException || !ct.IsCancellationRequested)
        {
            _logger?.LogDebug(ex, "Could not connect ComfyUI WebSocket at {Uri}; falling back to /history polling.", builder.Uri);
            ws.Dispose();
            return null;
        }
    }

    private async Task WaitViaWebSocketAsync(
        ClientWebSocket ws,
        string promptId,
        int totalSteps,
        Func<ImageGenerationProgress, Task>? onProgress,
        CancellationToken ct)
    {
        var buffer = new byte[16 * 1024];
        using var ms = new MemoryStream();

        while (ws.State == WebSocketState.Open && !ct.IsCancellationRequested)
        {
            ms.SetLength(0);
            WebSocketReceiveResult result;
            do
            {
                result = await ws.ReceiveAsync(buffer, ct);
                if (result.MessageType == WebSocketMessageType.Close)
                    break;
                if (result.MessageType == WebSocketMessageType.Text)
                    ms.Write(buffer, 0, result.Count);
            }
            while (!result.EndOfMessage);

            if (result.MessageType == WebSocketMessageType.Close)
                break;

            if (result.MessageType != WebSocketMessageType.Text || ms.Length == 0)
                continue;

            var text = Encoding.UTF8.GetString(ms.GetBuffer(), 0, (int)ms.Length);
            using var doc = JsonDocument.Parse(text);
            var root = doc.RootElement;
            var msgType = root.TryGetProperty("type", out var tEl) ? tEl.GetString() : null;
            if (!root.TryGetProperty("data", out var data) || data.ValueKind != JsonValueKind.Object)
                continue;

            string? msgPromptId = data.TryGetProperty("prompt_id", out var pidEl) && pidEl.ValueKind == JsonValueKind.String
                ? pidEl.GetString()
                : null;
            if (msgPromptId is not null && !string.Equals(msgPromptId, promptId, StringComparison.Ordinal))
                continue;

            if (msgType == "progress")
            {
                int current = data.TryGetProperty("value", out var vEl) && vEl.TryGetInt32(out var v) ? v : 0;
                int max = data.TryGetProperty("max", out var mEl) && mEl.TryGetInt32(out var m) ? m : totalSteps;
                string? nodeId = data.TryGetProperty("node", out var nEl) && nEl.ValueKind == JsonValueKind.String ? nEl.GetString() : null;

                await EmitProgressAsync(onProgress, new ImageGenerationProgress
                {
                    Stage = "rendering",
                    CurrentStep = current,
                    TotalSteps = max,
                    NodeId = nodeId,
                    Message = $"Generando imagen (paso {current}/{max})..."
                });
            }
            else if (msgType == "executing")
            {
                bool hasNode = data.TryGetProperty("node", out var nEl) && nEl.ValueKind == JsonValueKind.String && !string.IsNullOrEmpty(nEl.GetString());
                if (!hasNode)
                {
                    // node == null signals prompt execution completed
                    return;
                }
            }
            else if (msgType == "execution_error")
            {
                var errMsg = data.TryGetProperty("exception_message", out var emEl) && emEl.ValueKind == JsonValueKind.String
                    ? emEl.GetString()
                    : data.GetRawText();
                throw new InvalidOperationException($"ComfyUI execution error: {errMsg}");
            }
            else if (msgType == "execution_interrupted")
            {
                throw new OperationCanceledException("ComfyUI execution was interrupted.");
            }
        }

        // If the WebSocket closed before signaling completion, verify via /history polling
        await WaitViaHistoryPollingAsync(promptId, ct);
    }

    private async Task WaitViaHistoryPollingAsync(string promptId, CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            var status = await TryGetHistoryItemAsync(promptId, ct);
            if (status is not null)
            {
                if (status.Value.IsError)
                    throw new InvalidOperationException($"ComfyUI execution error: {status.Value.ErrorDetail}");
                if (status.Value.IsCompleted)
                    return;
            }

            await Task.Delay(_options.HistoryPollInterval, ct);
        }

        ct.ThrowIfCancellationRequested();
    }

    private async Task<(string Filename, string Subfolder, string Type)> ResolveOutputImageInfoAsync(
        string promptId,
        CancellationToken ct)
    {
        // ComfyUI can take a moment after WS executing=null to flush history entry
        for (int attempt = 0; attempt < 20; attempt++)
        {
            var item = await TryGetHistoryItemAsync(promptId, ct);
            if (item is not null)
            {
                if (item.Value.IsError)
                    throw new InvalidOperationException($"ComfyUI execution error: {item.Value.ErrorDetail}");
                if (!string.IsNullOrWhiteSpace(item.Value.Filename))
                    return (item.Value.Filename, item.Value.Subfolder ?? string.Empty, item.Value.Type ?? "output");
            }

            await Task.Delay(TimeSpan.FromMilliseconds(200), ct);
        }

        throw new InvalidOperationException($"No output image found in ComfyUI history for prompt '{promptId}'.");
    }

    private async Task<(bool IsCompleted, bool IsError, string? ErrorDetail, string? Filename, string? Subfolder, string? Type)?> TryGetHistoryItemAsync(
        string promptId,
        CancellationToken ct)
    {
        using var resp = await _http.GetAsync($"/history/{Uri.EscapeDataString(promptId)}", ct);
        if (!resp.IsSuccessStatusCode)
            return null;

        var body = await resp.Content.ReadAsStringAsync(ct);
        using var doc = JsonDocument.Parse(body);
        if (!doc.RootElement.TryGetProperty(promptId, out var item) || item.ValueKind != JsonValueKind.Object)
            return null;

        bool isError = false;
        bool isCompleted = false;
        string? errorDetail = null;

        if (item.TryGetProperty("status", out var status) && status.ValueKind == JsonValueKind.Object)
        {
            if (status.TryGetProperty("status_str", out var ss) && ss.GetString() == "error")
            {
                isError = true;
                errorDetail = status.GetRawText();
            }

            if (status.TryGetProperty("completed", out var comp) && comp.ValueKind == JsonValueKind.True)
                isCompleted = true;
        }

        string? filename = null;
        string? subfolder = null;
        string? folderType = null;

        if (item.TryGetProperty("outputs", out var outputs) && outputs.ValueKind == JsonValueKind.Object)
        {
            foreach (var prop in outputs.EnumerateObject())
            {
                if (prop.Value.TryGetProperty("images", out var imgs)
                    && imgs.ValueKind == JsonValueKind.Array
                    && imgs.GetArrayLength() > 0)
                {
                    var first = imgs[0];
                    filename = first.TryGetProperty("filename", out var fn) ? fn.GetString() : null;
                    subfolder = first.TryGetProperty("subfolder", out var sf) ? sf.GetString() : string.Empty;
                    folderType = first.TryGetProperty("type", out var tp) ? tp.GetString() : "output";
                    isCompleted = true;
                    break;
                }
            }
        }

        return (isCompleted, isError, errorDetail, filename, subfolder, folderType);
    }

    private async Task SafeFreeMemoryAsync()
    {
        try
        {
            using var freeCts = new CancellationTokenSource(_options.FreeMemoryTimeout);
            await FreeMemoryAsync(freeCts.Token);
        }
        catch (Exception ex)
        {
            _logger?.LogWarning(ex, "ComfyUI /free failed during cleanup.");
        }
    }

    private async Task SafeInterruptAsync()
    {
        try
        {
            using var intCts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
            await InterruptAsync(intCts.Token);
        }
        catch (Exception ex)
        {
            _logger?.LogWarning(ex, "ComfyUI /interrupt failed during cancellation.");
        }
    }

    private static async Task EmitProgressAsync(
        Func<ImageGenerationProgress, Task>? onProgress,
        ImageGenerationProgress progress)
    {
        if (onProgress is not null)
            await onProgress(progress);
    }

    private static string GuessContentType(string fileName)
        => Path.GetExtension(fileName).ToLowerInvariant() switch
        {
            ".jpg" or ".jpeg" => "image/jpeg",
            ".webp" => "image/webp",
            _ => "image/png"
        };
}
