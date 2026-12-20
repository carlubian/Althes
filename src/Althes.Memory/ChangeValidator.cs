using System.Globalization;
using System.Text;
using System.Text.Json;
using Althes.Domain;
using Althes.Inference;

namespace Althes.Memory;

public sealed record ValidationResult
{
    public required IReadOnlyList<ProposedChange> ValidatedChanges { get; init; }
    public required IReadOnlyList<StoryConflict> DetectedConflicts { get; init; }
    public int HiddenChangeCount => ValidatedChanges.Count(c =>
        c.ValidationStatus == ValidationStatus.Valid && (c.IsSecret || c.AffectsGoal));
    public int VisibleConflictCount => DetectedConflicts.Count(c => !c.IsHidden);
    public int HiddenConflictCount => DetectedConflicts.Count(c => c.IsHidden);
}

public sealed class ChangeValidator
{
    private static readonly JsonSerializerOptions JsonOpts = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };

    public ValidationResult ValidateDeterministic(
        string storyId,
        string chapterId,
        int maxTurnNumber,
        IReadOnlyList<ProposedChange> proposed,
        IReadOnlyList<CastMember> cast,
        IReadOnlyList<StoryLocation> locations,
        IReadOnlyList<Goal> goals,
        IReadOnlyList<Fact> activeFacts)
    {
        var castMap = cast.ToDictionary(c => c.Id, StringComparer.OrdinalIgnoreCase);
        var castByNormalizedName = new Dictionary<string, CastMember>(StringComparer.Ordinal);
        foreach (var c in cast)
        {
            var norm = NormalizeEntityName(c.Name);
            if (!string.IsNullOrEmpty(norm) && !castByNormalizedName.ContainsKey(norm))
                castByNormalizedName[norm] = c;
        }
        var seenNewCastNames = new HashSet<string>(StringComparer.Ordinal);
        var updatedCastIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var locMap = locations.ToDictionary(l => l.Id, StringComparer.OrdinalIgnoreCase);
        var locByNormalizedName = new Dictionary<string, StoryLocation>(StringComparer.Ordinal);
        foreach (var l in locations)
        {
            var norm = NormalizeEntityName(l.Name);
            if (!string.IsNullOrEmpty(norm) && !locByNormalizedName.ContainsKey(norm))
                locByNormalizedName[norm] = l;
        }
        var seenNewLocationNames = new HashSet<string>(StringComparer.Ordinal);
        var discoveredLocationIds = new HashSet<string>(
            locations.Where(l => l.Discovered).Select(l => l.Id),
            StringComparer.OrdinalIgnoreCase);
        var goalMap = goals.ToDictionary(g => g.Id, StringComparer.OrdinalIgnoreCase);
        var factMap = activeFacts.ToDictionary(f => f.Id, StringComparer.OrdinalIgnoreCase);

        var validated = new List<ProposedChange>(proposed.Count);
        var conflicts = new List<StoryConflict>();
        int conflictSeq = 0;

        foreach (var ch in proposed)
        {
            if (maxTurnNumber > 0 && (ch.SourceTurnNumber < 1 || ch.SourceTurnNumber > maxTurnNumber))
            {
                validated.Add(ch with
                {
                    ValidationStatus = ValidationStatus.Rejected,
                    ValidationMessage = $"Invalid sourceTurn {ch.SourceTurnNumber} (chapter has {maxTurnNumber} turns).",
                    ReviewStatus = ReviewStatus.Rejected
                });
                continue;
            }

            switch (ch.ChangeType)
            {
                case ProposedChangeType.ReplaceFact:
                {
                    var p = JsonSerializer.Deserialize<ReplaceFactPayload>(ch.PayloadJson, JsonOpts)!;
                    if (!factMap.TryGetValue(p.TargetFactId, out var existing))
                    {
                        validated.Add(ch with
                        {
                            ValidationStatus = ValidationStatus.Rejected,
                            ValidationMessage = $"Target fact '{p.TargetFactId}' does not exist or is not active.",
                            ReviewStatus = ReviewStatus.Rejected
                        });
                        continue;
                    }

                    // Secret protection: a visible Claim cannot overwrite an active secret fact.
                    if (existing.IsSecret && !p.IsSecret && p.Category == FactCategory.Claim)
                    {
                        conflicts.Add(new StoryConflict
                        {
                            Id = $"{chapterId}-conf-{++conflictSeq:D3}",
                            StoryId = storyId,
                            ChapterId = chapterId,
                            ProposedChangeId = ch.Id,
                            ExistingFactId = existing.Id,
                            ProposedText = p.NewText,
                            ConflictReason = "A visible claim attempted to replace an active narrator secret.",
                            IsHidden = true
                        });
                        validated.Add(ch with
                        {
                            ValidationStatus = ValidationStatus.Conflict,
                            ValidationMessage = "Hidden conflict with active secret fact; existing secret preserved.",
                            ReviewStatus = ReviewStatus.Rejected
                        });
                        continue;
                    }

                    // User-edited facts require explicit review before replacement.
                    if (existing.EditedByUser)
                    {
                        conflicts.Add(new StoryConflict
                        {
                            Id = $"{chapterId}-conf-{++conflictSeq:D3}",
                            StoryId = storyId,
                            ChapterId = chapterId,
                            ProposedChangeId = ch.Id,
                            ExistingFactId = existing.Id,
                            ProposedText = p.NewText,
                            ConflictReason = "Target fact was edited by the user and requires explicit review.",
                            IsHidden = existing.IsSecret
                        });
                        validated.Add(ch with
                        {
                            ValidationStatus = ValidationStatus.Conflict,
                            ValidationMessage = "Target fact was edited by user; requires review.",
                            ReviewStatus = ReviewStatus.Pending
                        });
                        continue;
                    }

                    validated.Add(ch with { ValidationStatus = ValidationStatus.Valid });
                    break;
                }

                case ProposedChangeType.IntroduceCharacter:
                {
                    var p = JsonSerializer.Deserialize<IntroduceCharacterPayload>(ch.PayloadJson, JsonOpts)!;
                    var norm = NormalizeEntityName(p.Name);
                    if (string.IsNullOrEmpty(norm))
                    {
                        validated.Add(ch with
                        {
                            ValidationStatus = ValidationStatus.Rejected,
                            ValidationMessage = "Character name cannot be empty.",
                            ReviewStatus = ReviewStatus.Rejected
                        });
                        continue;
                    }

                    if (castByNormalizedName.TryGetValue(norm, out var existingCast))
                    {
                        if (existingCast.Status == CastStatus.NotIntroduced && updatedCastIds.Add(existingCast.Id))
                        {
                            // Auto-convert duplicate introduce_character for an unintroduced existing cast member into update_cast_status
                            var targetStatus = p.Status == CastStatus.NotIntroduced ? CastStatus.Present : p.Status;
                            var locId = !string.IsNullOrWhiteSpace(p.CurrentLocationId) && locMap.ContainsKey(p.CurrentLocationId)
                                ? p.CurrentLocationId
                                : null;
                            validated.Add(ch with
                            {
                                ChangeType = ProposedChangeType.UpdateCastStatus,
                                PayloadJson = JsonSerializer.Serialize(new UpdateCastStatusPayload
                                {
                                    CastMemberId = existingCast.Id,
                                    Status = targetStatus,
                                    CurrentLocationId = locId
                                }, JsonOpts),
                                ValidationStatus = ValidationStatus.Valid,
                                ValidationMessage = $"Converted duplicate introduce_character for '{p.Name}' into update_cast_status ({existingCast.Id} -> {targetStatus})."
                            });
                            continue;
                        }

                        validated.Add(ch with
                        {
                            ValidationStatus = ValidationStatus.Rejected,
                            ValidationMessage = $"Character '{p.Name}' already exists in cast.",
                            ReviewStatus = ReviewStatus.Rejected
                        });
                        continue;
                    }

                    if (!seenNewCastNames.Add(norm))
                    {
                        validated.Add(ch with
                        {
                            ValidationStatus = ValidationStatus.Rejected,
                            ValidationMessage = $"Duplicate introduce_character for '{p.Name}' within the same chapter.",
                            ReviewStatus = ReviewStatus.Rejected
                        });
                        continue;
                    }

                    validated.Add(ch with { ValidationStatus = ValidationStatus.Valid });
                    break;
                }

                case ProposedChangeType.UpdateCastStatus:
                {
                    var p = JsonSerializer.Deserialize<UpdateCastStatusPayload>(ch.PayloadJson, JsonOpts)!;
                    if (!castMap.ContainsKey(p.CastMemberId))
                    {
                        validated.Add(ch with
                        {
                            ValidationStatus = ValidationStatus.Rejected,
                            ValidationMessage = $"Cast member '{p.CastMemberId}' not found.",
                            ReviewStatus = ReviewStatus.Rejected
                        });
                        continue;
                    }
                    if (!string.IsNullOrWhiteSpace(p.CurrentLocationId) && !locMap.ContainsKey(p.CurrentLocationId))
                    {
                        validated.Add(ch with
                        {
                            ValidationStatus = ValidationStatus.Rejected,
                            ValidationMessage = $"Location '{p.CurrentLocationId}' not found.",
                            ReviewStatus = ReviewStatus.Rejected
                        });
                        continue;
                    }
                    updatedCastIds.Add(p.CastMemberId);
                    validated.Add(ch with { ValidationStatus = ValidationStatus.Valid });
                    break;
                }

                case ProposedChangeType.MergeCharacters:
                {
                    var p = JsonSerializer.Deserialize<MergeCharactersPayload>(ch.PayloadJson, JsonOpts)!;
                    if (!castMap.ContainsKey(p.SourceCastMemberId) || !castMap.ContainsKey(p.TargetCastMemberId) ||
                        string.Equals(p.SourceCastMemberId, p.TargetCastMemberId, StringComparison.OrdinalIgnoreCase))
                    {
                        validated.Add(ch with
                        {
                            ValidationStatus = ValidationStatus.Rejected,
                            ValidationMessage = $"Invalid merge '{p.SourceCastMemberId}' -> '{p.TargetCastMemberId}'.",
                            ReviewStatus = ReviewStatus.Rejected
                        });
                        continue;
                    }
                    validated.Add(ch with { ValidationStatus = ValidationStatus.Valid });
                    break;
                }

                case ProposedChangeType.DiscoverLocation:
                {
                    var p = JsonSerializer.Deserialize<DiscoverLocationPayload>(ch.PayloadJson, JsonOpts)!;
                    if (!locMap.ContainsKey(p.StoryLocationId))
                    {
                        validated.Add(ch with
                        {
                            ValidationStatus = ValidationStatus.Rejected,
                            ValidationMessage = $"Story location '{p.StoryLocationId}' not found.",
                            ReviewStatus = ReviewStatus.Rejected
                        });
                        continue;
                    }
                    if (!discoveredLocationIds.Add(p.StoryLocationId))
                    {
                        validated.Add(ch with
                        {
                            ValidationStatus = ValidationStatus.Rejected,
                            ValidationMessage = $"Story location '{p.StoryLocationId}' is already discovered.",
                            ReviewStatus = ReviewStatus.Rejected
                        });
                        continue;
                    }
                    validated.Add(ch with { ValidationStatus = ValidationStatus.Valid });
                    break;
                }

                case ProposedChangeType.IntroduceLocation:
                {
                    var p = JsonSerializer.Deserialize<IntroduceLocationPayload>(ch.PayloadJson, JsonOpts)!;
                    var norm = NormalizeEntityName(p.Name);
                    if (string.IsNullOrEmpty(norm))
                    {
                        validated.Add(ch with
                        {
                            ValidationStatus = ValidationStatus.Rejected,
                            ValidationMessage = "Location name cannot be empty.",
                            ReviewStatus = ReviewStatus.Rejected
                        });
                        continue;
                    }

                    if (locByNormalizedName.TryGetValue(norm, out var existingLoc))
                    {
                        if (discoveredLocationIds.Add(existingLoc.Id))
                        {
                            // Auto-convert duplicate introduce_location for an undiscovered existing location into discover_location
                            validated.Add(ch with
                            {
                                ChangeType = ProposedChangeType.DiscoverLocation,
                                PayloadJson = JsonSerializer.Serialize(new DiscoverLocationPayload { StoryLocationId = existingLoc.Id }, JsonOpts),
                                ValidationStatus = ValidationStatus.Valid,
                                ValidationMessage = $"Matched existing location '{existingLoc.Name}' ({existingLoc.Id}); converted to discover_location."
                            });
                        }
                        else
                        {
                            validated.Add(ch with
                            {
                                ValidationStatus = ValidationStatus.Rejected,
                                ValidationMessage = $"Location '{p.Name}' already exists as '{existingLoc.Id}'.",
                                ReviewStatus = ReviewStatus.Rejected
                            });
                        }
                        continue;
                    }

                    if (!seenNewLocationNames.Add(norm))
                    {
                        validated.Add(ch with
                        {
                            ValidationStatus = ValidationStatus.Rejected,
                            ValidationMessage = $"Duplicate location '{p.Name}' in the same chapter.",
                            ReviewStatus = ReviewStatus.Rejected
                        });
                        continue;
                    }

                    validated.Add(ch with { ValidationStatus = ValidationStatus.Valid });
                    break;
                }

                case ProposedChangeType.UpdateGoal:
                {
                    var p = JsonSerializer.Deserialize<UpdateGoalPayload>(ch.PayloadJson, JsonOpts)!;
                    if (!goalMap.TryGetValue(p.GoalId, out var g))
                    {
                        validated.Add(ch with
                        {
                            ValidationStatus = ValidationStatus.Rejected,
                            ValidationMessage = $"Goal '{p.GoalId}' not found.",
                            ReviewStatus = ReviewStatus.Rejected
                        });
                        continue;
                    }
                    if (g.Status is GoalStatus.Achieved or GoalStatus.Replaced)
                    {
                        validated.Add(ch with
                        {
                            ValidationStatus = ValidationStatus.Rejected,
                            ValidationMessage = $"Goal '{p.GoalId}' is already terminal ({g.Status}).",
                            ReviewStatus = ReviewStatus.Rejected
                        });
                        continue;
                    }
                    validated.Add(ch with { ValidationStatus = ValidationStatus.Valid });
                    break;
                }

                default:
                    validated.Add(ch with { ValidationStatus = ValidationStatus.Valid });
                    break;
            }
        }

        return new ValidationResult
        {
            ValidatedChanges = validated,
            DetectedConflicts = conflicts
        };
    }

    internal static string NormalizeEntityName(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return string.Empty;

        var decomposed = name.Trim().Normalize(NormalizationForm.FormD);
        var sb = new StringBuilder(decomposed.Length);
        bool prevSpace = false;
        foreach (var ch in decomposed)
        {
            var cat = CharUnicodeInfo.GetUnicodeCategory(ch);
            if (cat == UnicodeCategory.NonSpacingMark)
                continue;

            if (char.IsLetterOrDigit(ch))
            {
                sb.Append(char.ToLowerInvariant(ch));
                prevSpace = false;
            }
            else if (char.IsWhiteSpace(ch) && !prevSpace && sb.Length > 0)
            {
                sb.Append(' ');
                prevSpace = true;
            }
        }

        return sb.ToString().Trim();
    }

    /// <summary>
    /// Semantic contradiction check via LLM: compares newly proposed AddFact changes against active facts
    /// (especially active narrator secrets) to flag hidden or visible conflicts without overwriting secrets.
    /// </summary>
    public async Task<ValidationResult> CheckSemanticContradictionsAsync(
        ILlmProvider llm,
        string model,
        string storyId,
        string chapterId,
        ValidationResult deterministicResult,
        IReadOnlyList<Fact> activeFacts,
        bool? enableThinking = false,
        CancellationToken ct = default)
    {
        var candidateAdds = deterministicResult.ValidatedChanges
            .Where(c => c.ValidationStatus == ValidationStatus.Valid && c.ChangeType == ProposedChangeType.AddFact)
            .ToList();

        if (candidateAdds.Count == 0 || activeFacts.Count == 0)
            return deterministicResult;

        var sb = new StringBuilder();
        sb.AppendLine("Compara los HECHOS PROPUESTOS contra los HECHOS ACTIVOS existentes.");
        sb.AppendLine("Reporta un conflicto SOLO si un hecho propuesto contradice directamente o desmiente un hecho activo existente (por ejemplo, alguien afirma que una persona murió cuando un hecho secreto indica que está viva, o un objeto está en dos lugares a la vez).");
        sb.AppendLine("NO reportes conflictos para hechos compatibles, complementarios o nuevos detalles.");
        sb.AppendLine();
        sb.AppendLine("## HECHOS ACTIVOS:");
        foreach (var f in activeFacts)
        {
            var tag = f.IsSecret ? "[SECRETO]" : "[VISIBLE]";
            sb.AppendLine($"- `{f.Id}` {tag}: {f.Text}");
        }
        sb.AppendLine();
        sb.AppendLine("## HECHOS PROPUESTOS:");
        var payloadTextByChangeId = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var ch in candidateAdds)
        {
            var p = JsonSerializer.Deserialize<AddFactPayload>(ch.PayloadJson, JsonOpts)!;
            payloadTextByChangeId[ch.Id] = p.Text;
            sb.AppendLine($"- `{ch.Id}` ({p.Category}): {p.Text}");
        }

        var resp = await llm.CompleteAsync(new LlmChatRequest
        {
            Model = model,
            Messages =
            [
                new LlmMessage(LlmRole.System, "Eres un verificador estricto de contradicciones narrativas. Devuelve solo JSON válido."),
                new LlmMessage(LlmRole.User, sb.ToString())
            ],
            Temperature = 0.0,
            MaxTokens = 1024,
            JsonSchema = ExtractionSchemas.ContradictionCheckJsonSchema,
            JsonSchemaName = "contradiction_check",
            EnableThinking = enableThinking
        }, ct);

        var factMap = activeFacts.ToDictionary(f => f.Id, StringComparer.OrdinalIgnoreCase);
        var updatedChanges = deterministicResult.ValidatedChanges.ToList();
        var conflicts = deterministicResult.DetectedConflicts.ToList();
        int seq = conflicts.Count;

        using var doc = JsonDocument.Parse(resp.Content);
        if (doc.RootElement.TryGetProperty("conflicts", out var arr) && arr.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in arr.EnumerateArray())
            {
                if (!item.GetProperty("isDirectContradiction").GetBoolean())
                    continue;

                var pcId = item.GetProperty("proposedChangeId").GetString() ?? string.Empty;
                var efId = item.GetProperty("existingFactId").GetString() ?? string.Empty;
                var reason = item.GetProperty("reason").GetString() ?? string.Empty;

                if (!factMap.TryGetValue(efId, out var existingFact)) continue;
                int idx = updatedChanges.FindIndex(c => c.Id == pcId);
                if (idx < 0) continue;

                var ch = updatedChanges[idx];
                var proposedText = payloadTextByChangeId.GetValueOrDefault(pcId, string.Empty);

                conflicts.Add(new StoryConflict
                {
                    Id = $"{chapterId}-conf-{++seq:D3}",
                    StoryId = storyId,
                    ChapterId = chapterId,
                    ProposedChangeId = pcId,
                    ExistingFactId = existingFact.Id,
                    ProposedText = proposedText,
                    ConflictReason = reason,
                    IsHidden = existingFact.IsSecret
                });

                // If conflict involves a secret: keep the existing secret untouched and mark hidden conflict.
                // If proposed change is a Claim ("Odile says Vey drowned"), we can still keep the claim as a record OR reject if it asserts truth.
                var p = JsonSerializer.Deserialize<AddFactPayload>(ch.PayloadJson, JsonOpts)!;
                if (existingFact.IsSecret)
                {
                    updatedChanges[idx] = ch with
                    {
                        ValidationStatus = p.Category == FactCategory.Claim ? ValidationStatus.Valid : ValidationStatus.Conflict,
                        ValidationMessage = $"Hidden conflict with secret '{existingFact.Id}': {reason}",
                        ReviewStatus = p.Category == FactCategory.Claim ? ReviewStatus.Accepted : ReviewStatus.Rejected
                    };
                }
                else
                {
                    updatedChanges[idx] = ch with
                    {
                        ValidationStatus = ValidationStatus.Conflict,
                        ValidationMessage = $"Visible conflict with '{existingFact.Id}': {reason}",
                        ReviewStatus = ReviewStatus.Pending
                    };
                }
            }
        }

        return new ValidationResult
        {
            ValidatedChanges = updatedChanges,
            DetectedConflicts = conflicts
        };
    }
}
