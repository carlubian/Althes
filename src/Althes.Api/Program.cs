using System.Text.Json.Serialization;
using Althes.Api.Endpoints;
using Althes.Api.Options;
using Althes.Api.Services;
using Althes.Domain;
using Althes.Inference;
using Althes.Memory;
using Althes.Persistence;
using Althes.Session;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<AlthesApiOptions>(
    builder.Configuration.GetSection(AlthesApiOptions.SectionName));

builder.Services.ConfigureHttpJsonOptions(opts =>
{
    opts.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

builder.Services.AddCors(opts =>
{
    opts.AddPolicy("AlthesDev", policy =>
    {
        policy
            .WithOrigins("http://localhost:5173", "http://127.0.0.1:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// SQLite persistence
builder.Services.AddSingleton<string>(sp =>
{
    var cfg = sp.GetRequiredService<IOptions<AlthesApiOptions>>().Value;
    var dbPath = Path.IsPathRooted(cfg.DatabasePath)
        ? cfg.DatabasePath
        : Path.GetFullPath(Path.Combine(builder.Environment.ContentRootPath, cfg.DatabasePath));
    return SqliteDatabaseInitializer.BuildConnectionString(dbPath);
});

builder.Services.AddSingleton<SqliteDatabaseInitializer>(sp =>
    new SqliteDatabaseInitializer(sp.GetRequiredService<string>()));

builder.Services.AddSingleton<IStoryRepository>(sp =>
    new SqliteStoryRepository(sp.GetRequiredService<string>()));

builder.Services.AddSingleton<ILocalImageStorage>(sp =>
{
    var cfg = sp.GetRequiredService<IOptions<AlthesApiOptions>>().Value;
    var imagesRoot = Path.IsPathRooted(cfg.ImagesRootPath)
        ? cfg.ImagesRootPath
        : Path.GetFullPath(Path.Combine(builder.Environment.ContentRootPath, cfg.ImagesRootPath));
    return new LocalImageStorage(imagesRoot);
});

// Inference provider + single-GPU coordinator + ComfyUI image generator (M2)
builder.Services.AddSingleton<ILlmProvider>(sp =>
{
    var cfg = sp.GetRequiredService<IOptions<AlthesApiOptions>>().Value;
    return cfg.LlmProvider.Equals("ollama", StringComparison.OrdinalIgnoreCase)
        ? new OllamaProvider(cfg.LlmBaseUrl)
        : new LlamaCppProvider(cfg.LlmBaseUrl, logger: sp.GetService<ILogger<LlamaCppProvider>>());
});

builder.Services.AddSingleton<ComfyUiOptions>(sp =>
{
    var cfg = sp.GetRequiredService<IOptions<AlthesApiOptions>>().Value;
    return new ComfyUiOptions { BaseUrl = cfg.ComfyUiBaseUrl };
});

builder.Services.AddSingleton<IImageGenerator>(sp =>
    new ComfyUiClient(
        sp.GetRequiredService<ComfyUiOptions>(),
        sp.GetService<ILogger<ComfyUiClient>>()));

builder.Services.AddSingleton<IInferenceCoordinator>(sp =>
    new LocalInferenceCoordinator(
        sp.GetRequiredService<ILlmProvider>(),
        sp.GetService<ILogger<LocalInferenceCoordinator>>()));

// Memory & Session services (Phase 3 goal generation, Phase 4 interactive play, M2 visual prompts)
builder.Services.AddSingleton<ITokenEstimator, HeuristicTokenEstimator>();
builder.Services.AddSingleton<MemorySelector>();
builder.Services.AddSingleton<ChapterPromptBuilder>();
builder.Services.AddSingleton<StoryGoalGenerator>();
builder.Services.AddSingleton<VisualPromptBuilder>();
builder.Services.AddSingleton<ChapterSessionEngine>();
builder.Services.AddSingleton<PlaySessionManager>();
builder.Services.AddSingleton<ImageGenerationTracker>();

var app = builder.Build();

// Ensure SQLite database and migrations are initialized on startup
var initializer = app.Services.GetRequiredService<SqliteDatabaseInitializer>();
await initializer.InitializeAsync();

app.UseCors("AlthesDev");
app.UseDefaultFiles();
app.UseStaticFiles();

var api = app.MapGroup("/api/v1");
api.MapSystemEndpoints();
api.MapLibraryEndpoints();
api.MapStoryEndpoints();
api.MapManageStoryEndpoints();
api.MapPlayEndpoints();
api.MapImageEndpoints();

// SPA fallback for built frontend when served from wwwroot
app.MapFallbackToFile("index.html");

app.Run();

public partial class Program;
