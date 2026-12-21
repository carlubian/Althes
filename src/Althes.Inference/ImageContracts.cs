namespace Althes.Inference;

public enum ImageReferenceRole
{
    CharacterPortrait,
    LocationReference
}

public sealed record ImageReferenceInput
{
    public required string FilePath { get; init; }
    public string? FileName { get; init; }
    public ImageReferenceRole Role { get; init; } = ImageReferenceRole.CharacterPortrait;
    public double? Megapixels { get; init; }
}

public sealed record ImageGenerationRequest
{
    public required string Prompt { get; init; }
    public string NegativePrompt { get; init; } = string.Empty;
    public string VisualStyle { get; init; } = "realistic";
    public int Width { get; init; } = 1152;
    public int Height { get; init; } = 768;
    public int? Steps { get; init; }
    public double? Cfg { get; init; }
    public long? Seed { get; init; }
    public bool UseNsfwLora { get; init; }
    public string FilenamePrefix { get; init; } = "althes";
    public IReadOnlyList<ImageReferenceInput> References { get; init; } = [];
}

public sealed record ImageGenerationProgress
{
    public required string Stage { get; init; }
    public int? CurrentStep { get; init; }
    public int? TotalSteps { get; init; }
    public string? NodeId { get; init; }
    public string? Message { get; init; }
}

public sealed record ImageGenerationResult
{
    public required byte[] ImageBytes { get; init; }
    public string ContentType { get; init; } = "image/png";
    public string FileExtension { get; init; } = ".png";
    public long Seed { get; init; }
    public required string WorkflowName { get; init; }
    public int Width { get; init; }
    public int Height { get; init; }
    public bool UseNsfwLora { get; init; }
    public long DurationMs { get; init; }
    public string PromptId { get; init; } = string.Empty;
}

public sealed record ComfyUiOptions
{
    public string BaseUrl { get; init; } = "http://127.0.0.1:8188";
    public string WorkflowName { get; init; } = "flux2-klein-9b-realistic";
    public string UnetName { get; init; } = "flux2Klein_9b.safetensors";
    public string ClipName { get; init; } = "qwen_3_8b_fp8mixed.safetensors";
    public string VaeName { get; init; } = "flux2-vae.safetensors";
    public string? NsfwLoraName { get; init; } = "Flux Klein - NSFW v2.safetensors";
    public double NsfwLoraStrength { get; init; } = 0.5;
    public string? ConsistencyLoraName { get; init; } = "Flux2-Klein-9B-consistency-V2.safetensors";
    public double ConsistencyLoraStrength { get; init; } = 0.5;
    public double NormalCfg { get; init; } = 4.0;
    public double NsfwCfg { get; init; } = 3.5;
    public int DefaultSteps { get; init; } = 20;
    public double CharacterReferenceMegapixels { get; init; } = 1.0;
    public double LocationReferenceMegapixels { get; init; } = 0.5;
    public int MaxReferences { get; init; } = 3;
    public string UploadSubfolder { get; init; } = "althes";
    public bool EnableWebSocketProgress { get; init; } = true;
    public TimeSpan GenerationTimeout { get; init; } = TimeSpan.FromMinutes(10);
    public TimeSpan FreeMemoryTimeout { get; init; } = TimeSpan.FromSeconds(30);
    public TimeSpan HistoryPollInterval { get; init; } = TimeSpan.FromMilliseconds(500);
}

public interface IImageGenerator
{
    string Name { get; }
    Task<bool> IsHealthyAsync(CancellationToken ct = default);
    Task<ImageGenerationResult> GenerateAsync(
        ImageGenerationRequest request,
        Func<ImageGenerationProgress, Task>? onProgress = null,
        CancellationToken ct = default);
    Task FreeMemoryAsync(CancellationToken ct = default);
    Task InterruptAsync(CancellationToken ct = default);
}
