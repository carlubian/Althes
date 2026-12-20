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

            return Results.Ok(new SystemHealthDto
            {
                Status = "ok",
                DatabaseStatus = "ready",
                LlmReachable = llmReachable,
                LlmProvider = cfg.LlmProvider,
                LlmBaseUrl = cfg.LlmBaseUrl,
                DefaultModel = cfg.DefaultModel,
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
