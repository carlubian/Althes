using System.Net;
using System.Runtime.CompilerServices;
using System.Text;
using Althes.Inference;

namespace Althes.Inference.Tests;

public class LlamaRouterAndCoordinatorTests
{
    private sealed class StubHttpMessageHandler(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> handler)
        : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            => handler(request, cancellationToken);
    }

    [Fact]
    public async Task LlamaCppProvider_UnloadAndLoad_PollsModelsUntilTargetState()
    {
        int unloadPolls = 0;
        int loadPolls = 0;
        string currentStatus = "loaded";

        var handler = new StubHttpMessageHandler((req, _) =>
        {
            var path = req.RequestUri!.PathAndQuery;
            if (req.Method == HttpMethod.Post && path == "/models/unload")
            {
                currentStatus = "loaded"; // Still unloading on first poll
                return Task.FromResult(JsonResponse(HttpStatusCode.OK, "{}"));
            }

            if (req.Method == HttpMethod.Post && path == "/models/load")
            {
                currentStatus = "loading";
                return Task.FromResult(JsonResponse(HttpStatusCode.OK, "{}"));
            }

            if (req.Method == HttpMethod.Get && path == "/models")
            {
                if (currentStatus == "loaded" && unloadPolls >= 0 && loadPolls == 0)
                {
                    unloadPolls++;
                    if (unloadPolls >= 2)
                        currentStatus = "unloaded";
                }
                else if (currentStatus == "loading")
                {
                    loadPolls++;
                    if (loadPolls >= 2)
                        currentStatus = "loaded";
                }

                var json = "{\"data\":[{\"id\":\"qwen4\",\"status\":{\"value\":\"" + currentStatus + "\"}}]}";
                return Task.FromResult(JsonResponse(HttpStatusCode.OK, json));
            }

            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.NotFound));
        });

        var http = new HttpClient(handler) { BaseAddress = new Uri("http://127.0.0.1:8080") };
        var opts = new LlamaCppOptions
        {
            ModelPollInterval = TimeSpan.FromMilliseconds(1),
            ModelUnloadTimeout = TimeSpan.FromSeconds(5),
            ModelLoadTimeout = TimeSpan.FromSeconds(5)
        };
        var provider = new LlamaCppProvider(http, opts);

        await provider.UnloadAsync("qwen4");
        Assert.Equal("unloaded", currentStatus);
        Assert.True(unloadPolls >= 2);

        await provider.LoadAsync("qwen4");
        Assert.Equal("loaded", currentStatus);
        Assert.True(loadPolls >= 2);
    }

    [Fact]
    public async Task LlamaCppProvider_SaveAndRestoreSlotCache_ParsesTokenCounts()
    {
        var seenUrls = new List<string>();
        var handler = new StubHttpMessageHandler((req, _) =>
        {
            var path = req.RequestUri!.PathAndQuery;
            seenUrls.Add(path);
            if (path.Contains("action=save"))
                return Task.FromResult(JsonResponse(HttpStatusCode.OK, """{"n_saved":3180}"""));
            if (path.Contains("action=restore"))
                return Task.FromResult(JsonResponse(HttpStatusCode.OK, """{"n_restored":3180}"""));
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.NotFound));
        });

        var http = new HttpClient(handler) { BaseAddress = new Uri("http://127.0.0.1:8080") };
        var provider = new LlamaCppProvider(http);

        var saved = await provider.SaveSlotCacheAsync("qwen4", "chapter.bin");
        Assert.True(saved.Success);
        Assert.Equal(3180, saved.Tokens);

        var restored = await provider.RestoreSlotCacheAsync("qwen4", "chapter.bin");
        Assert.True(restored.Success);
        Assert.Equal(3180, restored.Tokens);
        Assert.Contains("/slots/0?action=save&model=qwen4", seenUrls);
        Assert.Contains("/slots/0?action=restore&model=qwen4", seenUrls);
    }

    [Fact]
    public async Task Coordinator_ExecuteImageWorkflow_RunsFullR4SequenceInOrder()
    {
        var events = new List<string>();
        var fakeLlm = new RecordingLlmProvider(events);
        await using var coordinator = new LocalInferenceCoordinator(fakeLlm);

        var phases = new List<ImageSwapPhase>();
        var result = await coordinator.ExecuteImageWorkflowAsync(
            textModel: "qwen4",
            kvCacheFilename: "ch1.bin",
            prepareWhileTextLoaded: async (llm, ct) =>
            {
                events.Add("build_prompt");
                var resp = await llm.CompleteAsync(new LlmChatRequest
                {
                    Model = "qwen4",
                    Messages = [new LlmMessage(LlmRole.User, "scene")]
                }, ct);
                return resp.Content;
            },
            runImageGeneration: (prompt, _) =>
            {
                events.Add($"generate_image:{prompt}");
                return Task.FromResult("img-ok");
            },
            onImageReadyBeforeRestore: img =>
            {
                events.Add($"image_ready:{img}");
                return Task.CompletedTask;
            },
            onPhaseChanged: phase =>
            {
                phases.Add(phase);
                return Task.CompletedTask;
            });

        Assert.Equal("img-ok", result);
        Assert.Equal(InferenceWorkloadKind.Idle, coordinator.CurrentWorkload);
        Assert.Equal("qwen4", coordinator.ActiveTextModel);
        Assert.Equal(
            [
                "save_kv:ch1.bin",
                "build_prompt",
                "complete:qwen4",
                "unload:qwen4",
                "generate_image:prompt-json",
                "image_ready:img-ok",
                "load:qwen4",
                "restore_kv:ch1.bin"
            ],
            events);
        Assert.Equal(
            [
                ImageSwapPhase.SavingKvCache,
                ImageSwapPhase.BuildingVisualPrompt,
                ImageSwapPhase.UnloadingTextModel,
                ImageSwapPhase.GeneratingImage,
                ImageSwapPhase.RestoringTextModel,
                ImageSwapPhase.Completed
            ],
            phases);
    }

    [Fact]
    public async Task Coordinator_ExecuteImageWorkflow_RecoversAndNeverDeadlocksOnImageFailureOrCancel()
    {
        var events = new List<string>();
        var fakeLlm = new RecordingLlmProvider(events);
        await using var coordinator = new LocalInferenceCoordinator(fakeLlm);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            coordinator.ExecuteImageWorkflowAsync<string, string>(
                textModel: "qwen4",
                kvCacheFilename: "ch1.bin",
                prepareWhileTextLoaded: (_, _) =>
                {
                    events.Add("build_prompt");
                    return Task.FromResult("prompt");
                },
                runImageGeneration: (_, _) =>
                {
                    events.Add("generate_fail");
                    throw new InvalidOperationException("ComfyUI crashed");
                }));

        // Coordinator must have reloaded text model, restored KV cache, and released GPU gate
        Assert.Equal(InferenceWorkloadKind.Idle, coordinator.CurrentWorkload);
        Assert.Contains("load:qwen4", events);
        Assert.Contains("restore_kv:ch1.bin", events);

        // Next text call must succeed immediately without deadlock
        var followUp = await coordinator.CompleteTextAsync(new LlmChatRequest
        {
            Model = "qwen4",
            Messages = [new LlmMessage(LlmRole.User, "next turn")]
        });
        Assert.Equal("prompt-json", followUp.Content);
    }

    private static HttpResponseMessage JsonResponse(HttpStatusCode status, string json)
        => new(status) { Content = new StringContent(json, Encoding.UTF8, "application/json") };

    private sealed class RecordingLlmProvider(List<string> events) : ILlmProvider
    {
        public string Name => "fake";

        public Task<bool> IsHealthyAsync(CancellationToken ct = default) => Task.FromResult(true);

        public Task<LlmChatResponse> CompleteAsync(LlmChatRequest request, CancellationToken ct = default)
        {
            events.Add($"complete:{request.Model}");
            return Task.FromResult(new LlmChatResponse
            {
                Content = "prompt-json",
                FinishReason = "stop",
                Metrics = new LlmMetrics()
            });
        }

        public async IAsyncEnumerable<LlmStreamChunk> StreamAsync(
            LlmChatRequest request,
            [EnumeratorCancellation] CancellationToken ct = default)
        {
            await Task.CompletedTask;
            yield return new LlmStreamChunk { ContentDelta = "ok", IsDone = true, Metrics = new LlmMetrics() };
        }

        public Task UnloadAsync(string? model = null, CancellationToken ct = default)
        {
            events.Add($"unload:{model}");
            return Task.CompletedTask;
        }

        public Task LoadAsync(string model, CancellationToken ct = default)
        {
            events.Add($"load:{model}");
            return Task.CompletedTask;
        }

        public Task<LlmSlotCacheResult> SaveSlotCacheAsync(string model, string filename, int slotId = 0, CancellationToken ct = default)
        {
            events.Add($"save_kv:{filename}");
            return Task.FromResult(new LlmSlotCacheResult { Success = true, Tokens = 1000 });
        }

        public Task<LlmSlotCacheResult> RestoreSlotCacheAsync(string model, string filename, int slotId = 0, CancellationToken ct = default)
        {
            events.Add($"restore_kv:{filename}");
            return Task.FromResult(new LlmSlotCacheResult { Success = true, Tokens = 1000 });
        }
    }
}
