using System.Text.Json;
using Althes.Domain;
using Althes.Inference;

namespace Althes.Session;

public sealed class GoalCheckEngine
{
    public const string GoalCheckJsonSchema = """
        {
          "type": "object",
          "additionalProperties": false,
          "required": ["updates"],
          "properties": {
            "updates": {
              "type": "array",
              "items": {
                "type": "object",
                "additionalProperties": false,
                "required": ["goalId", "action", "reason", "resumeHint", "replacementGoalText"],
                "properties": {
                  "goalId": { "type": "string" },
                  "action": {
                    "type": "string",
                    "enum": ["keep", "progress", "activate", "achieve", "postpone", "replace"]
                  },
                  "reason": { "type": "string" },
                  "resumeHint": { "type": ["string", "null"] },
                  "replacementGoalText": { "type": ["string", "null"] }
                }
              }
            }
          }
        }
        """;

    private readonly IInferenceCoordinator _coordinator;
    private readonly ChapterPromptBuilder _promptBuilder;
    private readonly IStoryRepository _repo;

    public GoalCheckEngine(
        IInferenceCoordinator coordinator,
        ChapterPromptBuilder promptBuilder,
        IStoryRepository repo)
    {
        _coordinator = coordinator;
        _promptBuilder = promptBuilder;
        _repo = repo;
    }

    public async Task<GoalCheckResult?> RunCheckAsync(
        ChapterSessionState session,
        int atTurnNumber,
        InferencePriority priority = InferencePriority.Background,
        CancellationToken ct = default)
    {
        var openGoals = session.Goals
            .Where(g => g.Status is GoalStatus.Pending or GoalStatus.Active or GoalStatus.Postponed)
            .ToList();

        if (openGoals.Count == 0)
            return null;

        var messages = _promptBuilder.BuildGoalCheckMessages(
            session.FixedSystemPrefix,
            session.ActiveTurns,
            session.Goals,
            session.Chapter.Number,
            session.Story.Language);

        var request = new LlmChatRequest
        {
            Model = session.Options.Model,
            Messages = messages,
            Temperature = 0.2,
            MaxTokens = 768,
            JsonSchema = GoalCheckJsonSchema,
            JsonSchemaName = "goal_check",
            EnableThinking = session.Options.EnableThinkingForStructured
        };

        LlmChatResponse response;
        try
        {
            response = await _coordinator.CompleteTextAsync(request, priority, ct);
        }
        catch (OperationCanceledException)
        {
            return null;
        }

        var rawUpdates = ParseUpdates(response.Content);
        var applied = new List<GoalCheckUpdate>();
        var goalsById = session.Goals.ToDictionary(g => g.Id, StringComparer.OrdinalIgnoreCase);
        var now = DateTimeOffset.UtcNow;

        foreach (var upd in rawUpdates)
        {
            if (!goalsById.TryGetValue(upd.GoalId, out var existing))
                continue;

            // Terminal goals cannot be modified
            if (existing.Status is GoalStatus.Achieved or GoalStatus.Replaced)
                continue;

            switch (upd.Action)
            {
                case "keep":
                case "progress":
                    applied.Add(upd);
                    break;

                case "activate":
                    if (existing.Status is GoalStatus.Pending or GoalStatus.Postponed)
                    {
                        var updated = existing with
                        {
                            Status = GoalStatus.Active,
                            UpdatedAt = now
                        };
                        await _repo.SaveGoalAsync(updated, ct);
                        goalsById[updated.Id] = updated;
                        applied.Add(upd);
                    }
                    break;

                case "achieve":
                    {
                        var updated = existing with
                        {
                            Status = GoalStatus.Achieved,
                            CloseReason = string.IsNullOrWhiteSpace(upd.Reason) ? existing.CloseReason : upd.Reason,
                            UpdatedAt = now
                        };
                        await _repo.SaveGoalAsync(updated, ct);
                        goalsById[updated.Id] = updated;
                        applied.Add(upd);
                    }
                    break;

                case "postpone":
                    if (existing.Status == GoalStatus.Active)
                    {
                        var updated = existing with
                        {
                            Status = GoalStatus.Postponed,
                            PostponeReason = string.IsNullOrWhiteSpace(upd.Reason) ? "Player chose a different path." : upd.Reason,
                            ResumeHint = string.IsNullOrWhiteSpace(upd.ResumeHint) ? "Reintroduce naturally when a related thread appears." : upd.ResumeHint,
                            PostponedAtChapter = session.Chapter.Number,
                            UpdatedAt = now
                        };
                        await _repo.SaveGoalAsync(updated, ct);
                        goalsById[updated.Id] = updated;
                        applied.Add(upd);
                    }
                    break;

                case "replace":
                    {
                        string? createdReplacementId = null;
                        if (!string.IsNullOrWhiteSpace(upd.ReplacementGoalText))
                        {
                            createdReplacementId = $"g-{Guid.NewGuid():N}"[..10];
                            var replacement = new Goal
                            {
                                Id = createdReplacementId,
                                StoryId = existing.StoryId,
                                Level = existing.Level,
                                ParentGoalId = existing.ParentGoalId ?? (existing.Level == GoalLevel.Story ? existing.Id : null),
                                Text = upd.ReplacementGoalText.Trim(),
                                Status = GoalStatus.Active,
                                CreatedAt = now,
                                UpdatedAt = now
                            };
                            await _repo.SaveGoalAsync(replacement, ct);
                            goalsById[replacement.Id] = replacement;
                        }

                        var updated = existing with
                        {
                            Status = GoalStatus.Replaced,
                            CloseReason = string.IsNullOrWhiteSpace(upd.Reason) ? "Made impossible by player choices." : upd.Reason,
                            ReplacedByGoalId = createdReplacementId,
                            UpdatedAt = now
                        };
                        await _repo.SaveGoalAsync(updated, ct);
                        goalsById[updated.Id] = updated;
                        applied.Add(upd with { CreatedReplacementGoalId = createdReplacementId });
                    }
                    break;
            }
        }

        // Refresh in-memory goal list from repository
        session.Goals = (await _repo.ListGoalsAsync(session.Story.Id, ct)).ToList();

        return new GoalCheckResult
        {
            AtTurnNumber = atTurnNumber,
            Updates = applied,
            Metrics = response.Metrics
        };
    }

    public static IReadOnlyList<GoalCheckUpdate> ParseUpdates(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return [];

        try
        {
            using var doc = JsonDocument.Parse(json);
            if (!doc.RootElement.TryGetProperty("updates", out var arr) || arr.ValueKind != JsonValueKind.Array)
                return [];

            var list = new List<GoalCheckUpdate>();
            foreach (var el in arr.EnumerateArray())
            {
                if (el.ValueKind != JsonValueKind.Object)
                    continue;

                var goalId = el.TryGetProperty("goalId", out var gid) && gid.ValueKind == JsonValueKind.String
                    ? gid.GetString() ?? string.Empty
                    : string.Empty;
                var action = el.TryGetProperty("action", out var act) && act.ValueKind == JsonValueKind.String
                    ? (act.GetString() ?? "keep").Trim().ToLowerInvariant()
                    : "keep";
                var reason = el.TryGetProperty("reason", out var rsn) && rsn.ValueKind == JsonValueKind.String
                    ? rsn.GetString() ?? string.Empty
                    : string.Empty;
                var resumeHint = el.TryGetProperty("resumeHint", out var rh) && rh.ValueKind == JsonValueKind.String
                    ? rh.GetString()
                    : null;
                var replacement = el.TryGetProperty("replacementGoalText", out var rep) && rep.ValueKind == JsonValueKind.String
                    ? rep.GetString()
                    : null;

                if (!string.IsNullOrWhiteSpace(goalId))
                {
                    list.Add(new GoalCheckUpdate
                    {
                        GoalId = goalId.Trim(),
                        Action = action,
                        Reason = reason.Trim(),
                        ResumeHint = string.IsNullOrWhiteSpace(resumeHint) ? null : resumeHint.Trim(),
                        ReplacementGoalText = string.IsNullOrWhiteSpace(replacement) ? null : replacement.Trim()
                    });
                }
            }

            return list;
        }
        catch (JsonException)
        {
            return [];
        }
    }
}
