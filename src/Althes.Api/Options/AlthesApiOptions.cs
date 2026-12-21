namespace Althes.Api.Options;

public sealed class AlthesApiOptions
{
    public const string SectionName = "Althes";

    public string DatabasePath { get; set; } = "data/althes.db";
    public string ImagesRootPath { get; set; } = "data/images";
    public string LlmProvider { get; set; } = "llama";
    public string LlmBaseUrl { get; set; } = "http://127.0.0.1:8080";
    public string DefaultModel { get; set; } = "qwen4-35b-a3b-uncensored";
    public double? NarrationRepeatPenalty { get; set; } = 1.05;
    public int NarrationMaxTokens { get; set; } = 1200;
    public bool EnableThinkingForStructured { get; set; } = false;
    public string ComfyUiBaseUrl { get; set; } = "http://127.0.0.1:8188";
    public string KvCacheFilename { get; set; } = "althes_active_chapter.bin";
}
