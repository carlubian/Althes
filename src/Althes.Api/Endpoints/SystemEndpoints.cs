using Althes.Api.Contracts;
using Althes.Api.Options;
using Althes.Domain;
using Althes.Inference;
using Microsoft.Extensions.Options;

namespace Althes.Api.Endpoints;

public static class SystemEndpoints
{
    public static RouteGroupBuilder MapSystemEndpoints(this RouteGroupBuilder api)
    {
        api.MapGet("/health", async (
            IStoryRepository repo,
            IInferenceCoordinator coordinator,
            IImageGenerator imageGenerator,
            IOptions<AlthesApiOptions> opts,
            CancellationToken ct) =>
        {
            var cfg = opts.Value;
            var characters = await repo.ListCharactersAsync(ct);
            var locations = await repo.ListLocationsAsync(ct);
            var stories = await repo.ListStoriesAsync(ct);

            bool llmReachable;
            try
            {
                using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
                timeoutCts.CancelAfter(TimeSpan.FromSeconds(2));
                llmReachable = await coordinator.IsTextHealthyAsync(timeoutCts.Token);
            }
            catch
            {
                llmReachable = false;
            }

            bool comfyUiReachable;
            try
            {
                using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
                timeoutCts.CancelAfter(TimeSpan.FromSeconds(2));
                comfyUiReachable = await imageGenerator.IsHealthyAsync(timeoutCts.Token);
            }
            catch
            {
                comfyUiReachable = false;
            }

            return Results.Ok(new SystemHealthDto
            {
                Status = "ok",
                DatabaseStatus = "ready",
                LlmReachable = llmReachable,
                LlmProvider = cfg.LlmProvider,
                LlmBaseUrl = cfg.LlmBaseUrl,
                DefaultModel = cfg.DefaultModel,
                ComfyUiReachable = comfyUiReachable,
                ComfyUiBaseUrl = cfg.ComfyUiBaseUrl,
                CurrentWorkload = coordinator.CurrentWorkload.ToString(),
                CharacterCount = characters.Count,
                ProtagonistCount = characters.Count(c => c.IsProtagonist),
                LocationCount = locations.Count,
                StoryCount = stories.Count
            });
        });

        return api;
    }
}
