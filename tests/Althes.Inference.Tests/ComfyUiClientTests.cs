using System.Net;
using System.Text;
using Althes.Inference;

namespace Althes.Inference.Tests;

public class ComfyUiClientTests
{
    private sealed class StubHttpMessageHandler(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> handler)
        : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            => handler(request, cancellationToken);
    }

    [Fact]
    public void Flux2KleinWorkflowBuilder_NormalScene_SkipsNsfwLoraAndUsesCfg4AndScaledRefs()
    {
        var opts = new ComfyUiOptions();
        var req = new ImageGenerationRequest
        {
            Prompt = "the exact same person from the first reference image standing by the window",
            Width = 1152,
            Height = 768,
            Seed = 71001,
            UseNsfwLora = false
        };

        var refs = new List<UploadedReferenceImage>
        {
            new("althes/ana.png", ImageReferenceRole.CharacterPortrait, 1.0),
            new("althes/study.jpg", ImageReferenceRole.LocationReference, 0.5)
        };

        var built = Flux2KleinWorkflowBuilder.Build(req, refs, opts);

        Assert.Equal(71001, built.Seed);
        Assert.Equal(4.0, built.Cfg);
        Assert.False(built.UseNsfwLora);

        // Only consistency LoRA (node 10), no NSFW LoRA (no node 11)
        Assert.Equal("LoraLoader", built.Graph["10"]!["class_type"]!.GetValue<string>());
        Assert.Equal(opts.ConsistencyLoraName, built.Graph["10"]!["inputs"]!["lora_name"]!.GetValue<string>());
        Assert.Null(built.Graph["11"]);

        // Reference 0 (portrait) at 1.0 MP, Reference 1 (location) at 0.5 MP
        Assert.Equal("althes/ana.png", built.Graph["30"]!["inputs"]!["image"]!.GetValue<string>());
        Assert.Equal(1.0, built.Graph["31"]!["inputs"]!["megapixels"]!.GetValue<double>());
        Assert.Equal("althes/study.jpg", built.Graph["40"]!["inputs"]!["image"]!.GetValue<string>());
        Assert.Equal(0.5, built.Graph["41"]!["inputs"]!["megapixels"]!.GetValue<double>());

        // Decoupled resolution on EmptyFlux2LatentImage (80) and Flux2Scheduler (83)
        Assert.Equal(1152, built.Graph["80"]!["inputs"]!["width"]!.GetValue<int>());
        Assert.Equal(768, built.Graph["80"]!["inputs"]!["height"]!.GetValue<int>());
        Assert.Equal(4.0, built.Graph["84"]!["inputs"]!["cfg"]!.GetValue<double>());
    }

    [Fact]
    public void Flux2KleinWorkflowBuilder_NsfwScene_EnablesNsfwLoraAt05AndCfg35AndCapsAt3Refs()
    {
        var opts = new ComfyUiOptions();
        var req = new ImageGenerationRequest
        {
            Prompt = "mature scene",
            UseNsfwLora = true,
            Seed = 999
        };

        var refs = new List<UploadedReferenceImage>
        {
            new("althes/c1.png", ImageReferenceRole.CharacterPortrait, 1.0),
            new("althes/c2.png", ImageReferenceRole.CharacterPortrait, 1.0),
            new("althes/loc.jpg", ImageReferenceRole.LocationReference, 0.5),
            new("althes/extra.jpg", ImageReferenceRole.LocationReference, 0.5) // Must be ignored (cap = 3)
        };

        var built = Flux2KleinWorkflowBuilder.Build(req, refs, opts);

        Assert.Equal(3.5, built.Cfg);
        Assert.Equal(opts.NsfwLoraName, built.Graph["10"]!["inputs"]!["lora_name"]!.GetValue<string>());
        Assert.Equal(0.5, built.Graph["10"]!["inputs"]!["strength_model"]!.GetValue<double>());
        Assert.Equal(opts.ConsistencyLoraName, built.Graph["11"]!["inputs"]!["lora_name"]!.GetValue<string>());

        Assert.NotNull(built.Graph["50"]); // 3rd ref (index 2)
        Assert.Null(built.Graph["60"]);    // 4th ref ignored
    }

    [Fact]
    public async Task ComfyUiClient_GenerateAsync_UploadsQueuesDownloadsAndAlwaysFreesVram()
    {
        var tmpFile = Path.Combine(Path.GetTempPath(), $"althes-ref-{Guid.NewGuid():N}.png");
        await File.WriteAllBytesAsync(tmpFile, [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]);

        try
        {
            var calls = new List<string>();
            byte[] fakeOutputPng = [0x89, 0x50, 0x4E, 0x47, 1, 2, 3, 4];

            var handler = new StubHttpMessageHandler((req, _) =>
            {
                var path = req.RequestUri!.PathAndQuery;
                calls.Add($"{req.Method} {path}");

                if (req.Method == HttpMethod.Post && path == "/upload/image")
                    return Task.FromResult(JsonResponse(HttpStatusCode.OK, """{"name":"ref.png","subfolder":"althes"}"""));

                if (req.Method == HttpMethod.Post && path == "/prompt")
                    return Task.FromResult(JsonResponse(HttpStatusCode.OK, """{"prompt_id":"pid-123"}"""));

                if (req.Method == HttpMethod.Get && path == "/history/pid-123")
                {
                    var historyJson = """
                        {
                          "pid-123": {
                            "status": { "completed": true, "status_str": "success" },
                            "outputs": {
                              "87": {
                                "images": [{ "filename": "althes_0001.png", "subfolder": "", "type": "output" }]
                              }
                            }
                          }
                        }
                        """;
                    return Task.FromResult(JsonResponse(HttpStatusCode.OK, historyJson));
                }

                if (req.Method == HttpMethod.Get && path.StartsWith("/view?", StringComparison.Ordinal))
                    return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
                    {
                        Content = new ByteArrayContent(fakeOutputPng)
                    });

                if (req.Method == HttpMethod.Post && path == "/free")
                    return Task.FromResult(JsonResponse(HttpStatusCode.OK, "{}"));

                return Task.FromResult(new HttpResponseMessage(HttpStatusCode.NotFound));
            });

            var http = new HttpClient(handler) { BaseAddress = new Uri("http://127.0.0.1:8188") };
            var client = new ComfyUiClient(http, new ComfyUiOptions
            {
                EnableWebSocketProgress = false,
                HistoryPollInterval = TimeSpan.FromMilliseconds(1)
            });

            var result = await client.GenerateAsync(new ImageGenerationRequest
            {
                Prompt = "realistic test scene",
                Seed = 42,
                References = [new ImageReferenceInput { FilePath = tmpFile, FileName = "ref.png" }]
            });

            Assert.Equal(fakeOutputPng, result.ImageBytes);
            Assert.Equal(42, result.Seed);
            Assert.Equal("pid-123", result.PromptId);
            Assert.Contains("POST /upload/image", calls);
            Assert.Contains("POST /prompt", calls);
            Assert.Contains("POST /free", calls);
        }
        finally
        {
            if (File.Exists(tmpFile))
                File.Delete(tmpFile);
        }
    }

    [Fact]
    public async Task ComfyUiClient_GenerateAsync_CallsFreeEvenWhenComfyErrors()
    {
        bool freeCalled = false;
        var handler = new StubHttpMessageHandler((req, _) =>
        {
            var path = req.RequestUri!.PathAndQuery;
            if (req.Method == HttpMethod.Post && path == "/prompt")
                return Task.FromResult(JsonResponse(HttpStatusCode.OK, """{"prompt_id":"pid-err"}"""));
            if (req.Method == HttpMethod.Get && path == "/history/pid-err")
                return Task.FromResult(JsonResponse(HttpStatusCode.OK, """{"pid-err":{"status":{"status_str":"error"}}}"""));
            if (req.Method == HttpMethod.Post && path == "/free")
            {
                freeCalled = true;
                return Task.FromResult(JsonResponse(HttpStatusCode.OK, "{}"));
            }
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.NotFound));
        });

        var http = new HttpClient(handler) { BaseAddress = new Uri("http://127.0.0.1:8188") };
        var client = new ComfyUiClient(http, new ComfyUiOptions
        {
            EnableWebSocketProgress = false,
            HistoryPollInterval = TimeSpan.FromMilliseconds(1)
        });

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            client.GenerateAsync(new ImageGenerationRequest { Prompt = "error test" }));

        Assert.True(freeCalled);
    }

    private static HttpResponseMessage JsonResponse(HttpStatusCode status, string json)
        => new(status) { Content = new StringContent(json, Encoding.UTF8, "application/json") };
}
