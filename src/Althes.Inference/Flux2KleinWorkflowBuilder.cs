using System.Text.Json.Nodes;

namespace Althes.Inference;

public sealed record UploadedReferenceImage(
    string ComfyImageName,
    ImageReferenceRole Role,
    double Megapixels);

public sealed record BuiltComfyWorkflow(
    JsonObject Graph,
    long Seed,
    string WorkflowName,
    int Width,
    int Height,
    int Steps,
    double Cfg,
    bool UseNsfwLora);

/// <summary>
/// Builds flat ComfyUI /prompt API graphs for Flux.2 Klein 9B / 9B-KV using 100% comfy-core nodes
/// (0..3 chained ReferenceLatent, 1.0 MP character portraits, 0.5 MP location references,
/// optional FluxKVCache and optional consistency/NSFW LoRAs).
/// </summary>
public static class Flux2KleinWorkflowBuilder
{
    public static BuiltComfyWorkflow Build(
        ImageGenerationRequest request,
        IReadOnlyList<UploadedReferenceImage> uploadedReferences,
        ComfyUiOptions options)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(options);

        long seed = request.Seed ?? Random.Shared.NextInt64(1, 1L << 50);
        int width = request.Width > 0 ? request.Width : 1152;
        int height = request.Height > 0 ? request.Height : 768;
        int steps = request.Steps is > 0 ? request.Steps.Value : options.DefaultSteps;
        double cfg = request.Cfg ?? (request.UseNsfwLora ? options.NsfwCfg : options.NormalCfg);

        var graph = new JsonObject
        {
            ["1"] = new JsonObject
            {
                ["class_type"] = "UNETLoader",
                ["inputs"] = new JsonObject
                {
                    ["unet_name"] = options.UnetName,
                    ["weight_dtype"] = "default"
                }
            },
            ["2"] = new JsonObject
            {
                ["class_type"] = "CLIPLoader",
                ["inputs"] = new JsonObject
                {
                    ["clip_name"] = options.ClipName,
                    ["type"] = "flux2",
                    ["device"] = "default"
                }
            },
            ["3"] = new JsonObject
            {
                ["class_type"] = "VAELoader",
                ["inputs"] = new JsonObject
                {
                    ["vae_name"] = options.VaeName
                }
            }
        };

        var modelRef = NodeOutput("1", 0);
        var clipPosRef = NodeOutput("2", 0);
        var clipNegRef = NodeOutput("2", 0);

        int nextLoraId = 10;
        bool nsfwLoraApplied = false;
        if (request.UseNsfwLora
            && !string.IsNullOrWhiteSpace(options.NsfwLoraName)
            && options.NsfwLoraStrength > 0)
        {
            string nid = nextLoraId.ToString();
            nextLoraId++;
            graph[nid] = new JsonObject
            {
                ["class_type"] = "LoraLoader",
                ["inputs"] = new JsonObject
                {
                    ["model"] = modelRef,
                    ["clip"] = clipPosRef,
                    ["lora_name"] = options.NsfwLoraName,
                    ["strength_model"] = options.NsfwLoraStrength,
                    ["strength_clip"] = options.NsfwLoraStrength
                }
            };
            modelRef = NodeOutput(nid, 0);
            clipPosRef = NodeOutput(nid, 1);
            nsfwLoraApplied = true;
        }

        if (!string.IsNullOrWhiteSpace(options.ConsistencyLoraName)
            && options.ConsistencyLoraStrength > 0)
        {
            string nid = nextLoraId.ToString();
            nextLoraId++;
            graph[nid] = new JsonObject
            {
                ["class_type"] = "LoraLoader",
                ["inputs"] = new JsonObject
                {
                    ["model"] = modelRef,
                    ["clip"] = clipPosRef,
                    ["lora_name"] = options.ConsistencyLoraName,
                    ["strength_model"] = options.ConsistencyLoraStrength,
                    ["strength_clip"] = options.ConsistencyLoraStrength
                }
            };
            modelRef = NodeOutput(nid, 0);
            clipPosRef = NodeOutput(nid, 1);
        }

        if (options.UseKvCache)
        {
            graph["15"] = new JsonObject
            {
                ["class_type"] = "FluxKVCache",
                ["inputs"] = new JsonObject
                {
                    ["model"] = modelRef
                }
            };
            modelRef = NodeOutput("15", 0);
        }

        graph["20"] = new JsonObject
        {
            ["class_type"] = "CLIPTextEncode",
            ["inputs"] = new JsonObject
            {
                ["text"] = request.Prompt,
                ["clip"] = clipPosRef
            }
        };

        graph["21"] = new JsonObject
        {
            ["class_type"] = "CLIPTextEncode",
            ["inputs"] = new JsonObject
            {
                ["text"] = request.NegativePrompt ?? string.Empty,
                ["clip"] = clipNegRef
            }
        };

        var posCond = NodeOutput("20", 0);
        var negCond = NodeOutput("21", 0);

        int maxRefs = Math.Max(0, options.MaxReferences);
        int refBase = 30;
        for (int idx = 0; idx < uploadedReferences.Count && idx < maxRefs; idx++)
        {
            var r = uploadedReferences[idx];
            string loadId = (refBase + idx * 10 + 0).ToString();
            string scaleId = (refBase + idx * 10 + 1).ToString();
            string encId = (refBase + idx * 10 + 2).ToString();
            string refPosId = (refBase + idx * 10 + 3).ToString();
            string refNegId = (refBase + idx * 10 + 4).ToString();

            graph[loadId] = new JsonObject
            {
                ["class_type"] = "LoadImage",
                ["inputs"] = new JsonObject
                {
                    ["image"] = r.ComfyImageName
                }
            };

            graph[scaleId] = new JsonObject
            {
                ["class_type"] = "ImageScaleToTotalPixels",
                ["inputs"] = new JsonObject
                {
                    ["image"] = NodeOutput(loadId, 0),
                    ["upscale_method"] = "lanczos",
                    ["megapixels"] = r.Megapixels,
                    ["resolution_steps"] = 1
                }
            };

            graph[encId] = new JsonObject
            {
                ["class_type"] = "VAEEncode",
                ["inputs"] = new JsonObject
                {
                    ["pixels"] = NodeOutput(scaleId, 0),
                    ["vae"] = NodeOutput("3", 0)
                }
            };

            graph[refPosId] = new JsonObject
            {
                ["class_type"] = "ReferenceLatent",
                ["inputs"] = new JsonObject
                {
                    ["conditioning"] = posCond,
                    ["latent"] = NodeOutput(encId, 0)
                }
            };

            graph[refNegId] = new JsonObject
            {
                ["class_type"] = "ReferenceLatent",
                ["inputs"] = new JsonObject
                {
                    ["conditioning"] = negCond,
                    ["latent"] = NodeOutput(encId, 0)
                }
            };

            posCond = NodeOutput(refPosId, 0);
            negCond = NodeOutput(refNegId, 0);
        }

        graph["80"] = new JsonObject
        {
            ["class_type"] = "EmptyFlux2LatentImage",
            ["inputs"] = new JsonObject
            {
                ["width"] = width,
                ["height"] = height,
                ["batch_size"] = 1
            }
        };

        graph["81"] = new JsonObject
        {
            ["class_type"] = "RandomNoise",
            ["inputs"] = new JsonObject
            {
                ["noise_seed"] = seed
            }
        };

        graph["82"] = new JsonObject
        {
            ["class_type"] = "KSamplerSelect",
            ["inputs"] = new JsonObject
            {
                ["sampler_name"] = "euler"
            }
        };

        graph["83"] = new JsonObject
        {
            ["class_type"] = "Flux2Scheduler",
            ["inputs"] = new JsonObject
            {
                ["steps"] = steps,
                ["width"] = width,
                ["height"] = height
            }
        };

        graph["84"] = new JsonObject
        {
            ["class_type"] = "CFGGuider",
            ["inputs"] = new JsonObject
            {
                ["model"] = modelRef,
                ["positive"] = posCond,
                ["negative"] = negCond,
                ["cfg"] = cfg
            }
        };

        graph["85"] = new JsonObject
        {
            ["class_type"] = "SamplerCustomAdvanced",
            ["inputs"] = new JsonObject
            {
                ["noise"] = NodeOutput("81", 0),
                ["guider"] = NodeOutput("84", 0),
                ["sampler"] = NodeOutput("82", 0),
                ["sigmas"] = NodeOutput("83", 0),
                ["latent_image"] = NodeOutput("80", 0)
            }
        };

        graph["86"] = new JsonObject
        {
            ["class_type"] = "VAEDecode",
            ["inputs"] = new JsonObject
            {
                ["samples"] = NodeOutput("85", 0),
                ["vae"] = NodeOutput("3", 0)
            }
        };

        graph["87"] = new JsonObject
        {
            ["class_type"] = "SaveImage",
            ["inputs"] = new JsonObject
            {
                ["images"] = NodeOutput("86", 0),
                ["filename_prefix"] = string.IsNullOrWhiteSpace(request.FilenamePrefix) ? "althes" : request.FilenamePrefix
            }
        };

        return new BuiltComfyWorkflow(
            graph,
            seed,
            options.WorkflowName,
            width,
            height,
            steps,
            cfg,
            nsfwLoraApplied);
    }

    private static JsonArray NodeOutput(string nodeId, int slot) => [nodeId, slot];
}
