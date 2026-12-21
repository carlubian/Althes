using System.Text;
using System.Text.Json;
using Althes.Domain;
using Althes.Inference;
using Microsoft.Extensions.Logging;

namespace Althes.Memory;

public sealed record ChapterExtractionOutput
{
    public required string ChapterSummary { get; init; }
    public required IReadOnlyList<ProposedChange> ProposedChanges { get; init; }
    public required string RawJson { get; init; }
    public required LlmMetrics Metrics { get; init; }
}

public sealed class ChapterExtractor
{
    private static readonly JsonSerializerOptions JsonOpts = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };

    private readonly ILlmProvider _llm;
    private readonly ILogger<ChapterExtractor>? _logger;

    public ChapterExtractor(ILlmProvider llm, ILogger<ChapterExtractor>? logger = null)
    {
        _llm = llm;
        _logger = logger;
    }

    public async Task<ChapterExtractionOutput> ExtractAsync(
        Story story,
        Chapter chapter,
        IReadOnlyList<Turn> turns,
        IReadOnlyList<CastMember> cast,
        IReadOnlyList<StoryLocation> locations,
        IReadOnlyList<Goal> goals,
        IReadOnlyList<Fact> activeFacts,
        string model,
        bool? enableThinking = false,
        CancellationToken ct = default)
    {
        var systemPrompt = BuildSystemPrompt(story);
        var userPrompt = BuildUserPrompt(chapter, turns, cast, locations, goals, activeFacts);

        var request = new LlmChatRequest
        {
            Model = model,
            Messages =
            [
                new LlmMessage(LlmRole.System, systemPrompt),
                new LlmMessage(LlmRole.User, userPrompt)
            ],
            Temperature = 0.1,
            MaxTokens = 6144,
            JsonSchema = ExtractionSchemas.ChapterExtractionJsonSchema,
            JsonSchemaName = "chapter_extraction",
            EnableThinking = enableThinking
        };

        var response = await _llm.CompleteAsync(request, ct);
        (string Summary, IReadOnlyList<ProposedChange> Changes) parsed;
        try
        {
            parsed = ParseExtractionResponse(
                response.Content,
                chapter.Id,
                cast,
                locations,
                goals);
        }
        catch (JsonException ex)
        {
            var snippet = BuildDiagnosticSnippet(response.Content);
            _logger?.LogError(
                ex,
                "ChapterExtractor JSON parse failed for chapter {ChapterId} (#{ChapterNumber}). finish_reason={FinishReason}, prompt_tokens={PromptTokens}, completion_tokens={CompletionTokens}, raw_length={RawLength}, raw_snippet={RawSnippet}",
                chapter.Id,
                chapter.Number,
                response.FinishReason ?? "unknown",
                response.Metrics.PromptTokens,
                response.Metrics.CompletionTokens,
                response.Content.Length,
                snippet);

            var reasonHint = string.Equals(response.FinishReason, "length", StringComparison.OrdinalIgnoreCase)
                ? "La salida del modelo se truncó por límite de tokens (finish_reason=length)."
                : $"finish_reason={response.FinishReason ?? "unknown"}.";

            throw new InvalidOperationException(
                $"No se pudo parsear el JSON de extracción del capítulo {chapter.Number} ({reasonHint}): {ex.Message}",
                ex);
        }

        return new ChapterExtractionOutput
        {
            ChapterSummary = parsed.Summary,
            ProposedChanges = parsed.Changes,
            RawJson = response.Content,
            Metrics = response.Metrics
        };
    }

    private static string BuildDiagnosticSnippet(string raw)
    {
        if (string.IsNullOrEmpty(raw))
            return "<empty>";
        if (raw.Length <= 800)
            return raw;
        return $"{raw[..400]} ...[truncated {raw.Length - 800} chars]... {raw[^400..]}";
    }

    private static string BuildSystemPrompt(Story story) => $"""
        Eres el motor de extracción de memoria de Althes para la historia "{story.Title}".
        Tu trabajo es leer la transcripción de un capítulo cerrado y proponer cambios estructurados y precisos al estado persistente de la historia.

        REGLAS ESTRICTAS:
        1. Usa EXCLUSIVAMENTE los IDs existentes para referenciar personajes, lugares, objetivos y hechos que ya existen. No inventes IDs para entidades existentes.
        2. Cuando un hecho existente cambia (por ejemplo: nivel del agua, quién tiene una llave, longitud de una grieta, alojamiento, confianza, oferta rechazada, promesa anulada, o un secreto que la protagonista descubre), usa `replace_fact` indicando el `targetFactId` exacto del hecho anterior.
           - Si un hecho marcado como [SECRETO] es descubierto por la protagonista, usa `replace_fact` con `isSecret: false` y explica claramente que la protagonista ahora lo sabe.
           - NUNCA reemplaces un hecho [SECRETO] por una mentira o rumor que diga un personaje.
        3. Distingue hechos verificados de afirmaciones no probadas:
           - Si un personaje hace una afirmación no comprobada o posiblemente falsa (p. ej., "el registro se quemó" o "Vey se ahogó"), regístrala con `category: "claim"` y redáctala explícitamente como afirmación ("Rell afirma que...", "Odile dice que..."), nunca como verdad absoluta.
        4. NO guardes sueños, pesadillas, suposiciones ni errores del jugador (como intentar usar una llave que ya no tiene) como hechos reales ni como eventos ocurridos.
        5. Usa `add_fact` solo para hechos duraderos y relevantes: rasgos físicos/de salud, posesiones, dónde se aloja la protagonista, reglas del entorno, promesas y acuerdos, relaciones, estado de objetos/lugares clave. NO guardes detalles meramente ambientales o triviales (clima pasajero, barro, peldaños flojos, adornos sin uso).
        6. Personajes nuevos (`introduce_character`): añade SOLO personajes con nombre que conversan directamente con la protagonista o tienen un papel activo en la trama. NO añadas figurantes de fondo ni menciones pasajeras que no interactúan con la protagonista (p. ej. un afilador ambulante trabajando en la cocina).
        7. Si se revela que dos personajes del reparto son la misma persona, usa `merge_characters` (`castMemberId` = alias secundario, `targetCastMemberId` = identidad canónica o principal).
        8. Lugares (`locationUpdates`):
           - Revisa SIEMPRE la lista de lugares existentes antes de proponer uno nuevo.
           - Si un lugar de la lista con `descubierto=False` aparece realmente en escena (la protagonista lo visita o la acción transcurre allí), usa `discover_location` indicando su `locationId` exacto. NUNCA uses `introduce_location` con el nombre de un lugar que ya figura en la lista.
           - NO marques como descubierto ni introduzcas un lugar que solo se menciona de pasada o en el estado inicial sin aparición directa en el capítulo.
           - Usa `introduce_location` únicamente para lugares verdaderamente nuevos con peso narrativo que no existan ya en la lista.
        9. Objetivos (`goalUpdates`): revisa SIEMPRE los objetivos existentes. Cambia un objetivo `pending` a `active` cuando la protagonista empieza a investigarlo o involucrarse; pásalo a `postponed` (con `postponeReason` y `resumeHint`) si la protagonista se desvía a otro asunto; pásalo a `achieved` cuando se cumple; o a `replaced` si se vuelve imposible y crea el nuevo objetivo si procede.
        10. En `events`, registra entre 2 y 5 eventos clave ocurridos en el capítulo (en orden cronológico). No incluyas secretos no revelados en `chapterSummary` ni en eventos visibles (`isSecret: false`).
        11. En `sourceTurn`, indica el número de turno exacto donde aparece la evidencia en la transcripción.
        12. Responde ÚNICAMENTE con el objeto JSON que cumple el esquema.
        """;

    private static string BuildUserPrompt(
        Chapter chapter,
        IReadOnlyList<Turn> turns,
        IReadOnlyList<CastMember> cast,
        IReadOnlyList<StoryLocation> locations,
        IReadOnlyList<Goal> goals,
        IReadOnlyList<Fact> activeFacts)
    {
        var sb = new StringBuilder();
        sb.AppendLine("=== ESTADO ACTUAL DE LA HISTORIA ===");
        sb.AppendLine();

        sb.AppendLine("## Reparto activo (castMemberId | Nombre | Rol | Estado)");
        foreach (var c in cast)
            sb.AppendLine($"- `{c.Id}` | {c.Name} | {c.Role} | {c.Status} | {c.ShortDescription}");
        sb.AppendLine();

        sb.AppendLine("## Lugares (locationId | Nombre | Descubierto)");
        foreach (var l in locations)
            sb.AppendLine($"- `{l.Id}` | {l.Name} | descubierto={l.Discovered}");
        sb.AppendLine();

        sb.AppendLine("## Objetivos (goalId | Nivel | Estado | Texto)");
        foreach (var g in goals)
            sb.AppendLine($"- `{g.Id}` | {g.Level} | {g.Status} | {g.Text}");
        sb.AppendLine();

        sb.AppendLine("## Hechos activos (factId | Visibilidad | Categoría | Texto)");
        foreach (var f in activeFacts)
        {
            var vis = f.IsSecret ? "[SECRETO]" : "[VISIBLE]";
            sb.AppendLine($"- `{f.Id}` | {vis} | {f.Category} | {f.Text}");
        }
        sb.AppendLine();

        sb.AppendLine($"=== TRANSCRIPCIÓN DEL CAPÍTULO {chapter.Number}: {chapter.Title} ===");
        foreach (var t in turns.OrderBy(x => x.TurnNumber))
        {
            sb.AppendLine($"--- Turno {t.TurnNumber} ---");
            if (!string.IsNullOrWhiteSpace(t.PlayerText))
                sb.AppendLine($"Jugador: {t.PlayerText}");
            sb.AppendLine($"Narrador: {t.NarratorText}");
            sb.AppendLine();
        }

        return sb.ToString();
    }

    internal static (string Summary, IReadOnlyList<ProposedChange> Changes) ParseExtractionResponse(
        string json,
        string chapterId,
        IReadOnlyList<CastMember> cast,
        IReadOnlyList<StoryLocation> locations,
        IReadOnlyList<Goal> goals)
    {
        var castIds = new HashSet<string>(cast.Select(c => c.Id), StringComparer.OrdinalIgnoreCase);
        var locIds = new HashSet<string>(locations.Select(l => l.Id), StringComparer.OrdinalIgnoreCase);
        var goalIds = new HashSet<string>(goals.Select(g => g.Id), StringComparer.OrdinalIgnoreCase);

        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;

        var summary = root.TryGetProperty("chapterSummary", out var sumEl) ? sumEl.GetString() ?? string.Empty : string.Empty;
        var changes = new List<ProposedChange>();
        int seq = 0;

        string NextId() => $"{chapterId}-chg-{++seq:D3}";

        IReadOnlyList<FactSubject> MapSubjects(JsonElement arr)
        {
            var list = new List<FactSubject>();
            if (arr.ValueKind != JsonValueKind.Array) return list;
            foreach (var item in arr.EnumerateArray())
            {
                var raw = item.GetString()?.Trim();
                if (string.IsNullOrWhiteSpace(raw)) continue;
                if (castIds.Contains(raw)) list.Add(new FactSubject(SubjectKind.CastMember, raw));
                else if (locIds.Contains(raw)) list.Add(new FactSubject(SubjectKind.StoryLocation, raw));
                else if (goalIds.Contains(raw)) list.Add(new FactSubject(SubjectKind.Goal, raw));
                else list.Add(new FactSubject(SubjectKind.Keyword, raw));
            }
            return list;
        }

        // 1. Cast updates first (so newly introduced characters exist before facts/events if referenced)
        if (root.TryGetProperty("castUpdates", out var castArr) && castArr.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in castArr.EnumerateArray())
            {
                var action = item.GetProperty("action").GetString() ?? string.Empty;
                int turn = item.GetProperty("sourceTurn").GetInt32();

                if (action == "introduce_character")
                {
                    var name = GetNullableString(item, "name");
                    if (string.IsNullOrWhiteSpace(name)) continue;
                    var payload = new IntroduceCharacterPayload
                    {
                        Name = name,
                        ShortDescription = GetNullableString(item, "shortDescription") ?? string.Empty,
                        Status = ParseCastStatus(GetNullableString(item, "status")),
                        CurrentLocationId = GetNullableString(item, "currentLocationId")
                    };
                    changes.Add(new ProposedChange
                    {
                        Id = NextId(),
                        ChapterId = chapterId,
                        SourceTurnNumber = turn,
                        ChangeType = ProposedChangeType.IntroduceCharacter,
                        PayloadJson = JsonSerializer.Serialize(payload, JsonOpts)
                    });
                }
                else if (action == "update_cast_status")
                {
                    var cid = GetNullableString(item, "castMemberId");
                    if (string.IsNullOrWhiteSpace(cid)) continue;
                    var payload = new UpdateCastStatusPayload
                    {
                        CastMemberId = cid,
                        Status = ParseCastStatus(GetNullableString(item, "status")),
                        CurrentLocationId = GetNullableString(item, "currentLocationId")
                    };
                    changes.Add(new ProposedChange
                    {
                        Id = NextId(),
                        ChapterId = chapterId,
                        SourceTurnNumber = turn,
                        ChangeType = ProposedChangeType.UpdateCastStatus,
                        PayloadJson = JsonSerializer.Serialize(payload, JsonOpts)
                    });
                }
                else if (action == "merge_characters")
                {
                    var src = GetNullableString(item, "castMemberId");
                    var tgt = GetNullableString(item, "targetCastMemberId");
                    if (string.IsNullOrWhiteSpace(src) || string.IsNullOrWhiteSpace(tgt)) continue;
                    var payload = new MergeCharactersPayload
                    {
                        SourceCastMemberId = src,
                        TargetCastMemberId = tgt,
                        Reason = GetNullableString(item, "reason")
                    };
                    changes.Add(new ProposedChange
                    {
                        Id = NextId(),
                        ChapterId = chapterId,
                        SourceTurnNumber = turn,
                        ChangeType = ProposedChangeType.MergeCharacters,
                        PayloadJson = JsonSerializer.Serialize(payload, JsonOpts)
                    });
                }
            }
        }

        // 2. Location updates
        if (root.TryGetProperty("locationUpdates", out var locArr) && locArr.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in locArr.EnumerateArray())
            {
                var action = item.GetProperty("action").GetString() ?? string.Empty;
                int turn = item.GetProperty("sourceTurn").GetInt32();

                if (action == "discover_location")
                {
                    var lid = GetNullableString(item, "locationId");
                    if (string.IsNullOrWhiteSpace(lid)) continue;
                    changes.Add(new ProposedChange
                    {
                        Id = NextId(),
                        ChapterId = chapterId,
                        SourceTurnNumber = turn,
                        ChangeType = ProposedChangeType.DiscoverLocation,
                        PayloadJson = JsonSerializer.Serialize(new DiscoverLocationPayload { StoryLocationId = lid }, JsonOpts)
                    });
                }
                else if (action == "introduce_location")
                {
                    var name = GetNullableString(item, "name");
                    if (string.IsNullOrWhiteSpace(name)) continue;
                    changes.Add(new ProposedChange
                    {
                        Id = NextId(),
                        ChapterId = chapterId,
                        SourceTurnNumber = turn,
                        ChangeType = ProposedChangeType.IntroduceLocation,
                        PayloadJson = JsonSerializer.Serialize(new IntroduceLocationPayload
                        {
                            Name = name,
                            Description = GetNullableString(item, "description") ?? string.Empty
                        }, JsonOpts)
                    });
                }
            }
        }

        // 3. Events
        if (root.TryGetProperty("events", out var evArr) && evArr.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in evArr.EnumerateArray())
            {
                var text = item.GetProperty("text").GetString()?.Trim();
                if (string.IsNullOrWhiteSpace(text)) continue;
                bool isSecret = item.GetProperty("isSecret").GetBoolean();
                int turn = item.GetProperty("sourceTurn").GetInt32();
                var payload = new AddEventPayload
                {
                    Text = text,
                    Importance = ParseImportance(item.GetProperty("importance").GetString()),
                    IsSecret = isSecret,
                    Subjects = MapSubjects(item.GetProperty("subjectIds"))
                };
                changes.Add(new ProposedChange
                {
                    Id = NextId(),
                    ChapterId = chapterId,
                    SourceTurnNumber = turn,
                    ChangeType = ProposedChangeType.AddEvent,
                    PayloadJson = JsonSerializer.Serialize(payload, JsonOpts),
                    IsSecret = isSecret
                });
            }
        }

        // 4. Fact changes
        if (root.TryGetProperty("factChanges", out var factArr) && factArr.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in factArr.EnumerateArray())
            {
                var action = item.GetProperty("action").GetString() ?? string.Empty;
                var text = item.GetProperty("text").GetString()?.Trim();
                if (string.IsNullOrWhiteSpace(text)) continue;
                var category = ParseFactCategory(item.GetProperty("category").GetString());
                var importance = ParseImportance(item.GetProperty("importance").GetString());
                bool isSecret = item.GetProperty("isSecret").GetBoolean() || category == FactCategory.Secret;
                int turn = item.GetProperty("sourceTurn").GetInt32();
                var subjects = MapSubjects(item.GetProperty("subjectIds"));

                if (action == "replace_fact")
                {
                    var targetId = GetNullableString(item, "targetFactId");
                    if (string.IsNullOrWhiteSpace(targetId))
                    {
                        // Downgrade to add_fact if model omitted targetFactId
                        action = "add_fact";
                    }
                    else
                    {
                        var payload = new ReplaceFactPayload
                        {
                            TargetFactId = targetId,
                            NewText = text,
                            Category = category,
                            Importance = importance,
                            IsSecret = isSecret,
                            Subjects = subjects
                        };
                        changes.Add(new ProposedChange
                        {
                            Id = NextId(),
                            ChapterId = chapterId,
                            SourceTurnNumber = turn,
                            ChangeType = ProposedChangeType.ReplaceFact,
                            PayloadJson = JsonSerializer.Serialize(payload, JsonOpts),
                            IsSecret = isSecret
                        });
                        continue;
                    }
                }

                if (action == "add_fact")
                {
                    var payload = new AddFactPayload
                    {
                        Text = text,
                        Category = category,
                        Importance = importance,
                        IsSecret = isSecret,
                        Subjects = subjects
                    };
                    changes.Add(new ProposedChange
                    {
                        Id = NextId(),
                        ChapterId = chapterId,
                        SourceTurnNumber = turn,
                        ChangeType = ProposedChangeType.AddFact,
                        PayloadJson = JsonSerializer.Serialize(payload, JsonOpts),
                        IsSecret = isSecret
                    });
                }
            }
        }

        // 5. Goal updates
        if (root.TryGetProperty("goalUpdates", out var goalArr) && goalArr.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in goalArr.EnumerateArray())
            {
                var action = item.GetProperty("action").GetString() ?? string.Empty;
                int turn = item.GetProperty("sourceTurn").GetInt32();

                if (action == "add_goal")
                {
                    var text = GetNullableString(item, "text");
                    if (string.IsNullOrWhiteSpace(text)) continue;
                    var payload = new AddGoalPayload
                    {
                        Level = ParseGoalLevel(GetNullableString(item, "level")),
                        ParentGoalId = GetNullableString(item, "parentGoalId"),
                        Text = text,
                        Status = ParseGoalStatus(GetNullableString(item, "status"))
                    };
                    changes.Add(new ProposedChange
                    {
                        Id = NextId(),
                        ChapterId = chapterId,
                        SourceTurnNumber = turn,
                        ChangeType = ProposedChangeType.AddGoal,
                        PayloadJson = JsonSerializer.Serialize(payload, JsonOpts),
                        AffectsGoal = true
                    });
                }
                else if (action == "update_goal")
                {
                    var gid = GetNullableString(item, "goalId");
                    if (string.IsNullOrWhiteSpace(gid)) continue;
                    var payload = new UpdateGoalPayload
                    {
                        GoalId = gid,
                        NewStatus = ParseGoalStatus(GetNullableString(item, "status")),
                        PostponeReason = GetNullableString(item, "postponeReason"),
                        ResumeHint = GetNullableString(item, "resumeHint"),
                        CloseReason = GetNullableString(item, "closeReason")
                    };
                    changes.Add(new ProposedChange
                    {
                        Id = NextId(),
                        ChapterId = chapterId,
                        SourceTurnNumber = turn,
                        ChangeType = ProposedChangeType.UpdateGoal,
                        PayloadJson = JsonSerializer.Serialize(payload, JsonOpts),
                        AffectsGoal = true
                    });
                }
            }
        }

        return (summary, changes);
    }

    private static string? GetNullableString(JsonElement el, string prop)
        => el.TryGetProperty(prop, out var p) && p.ValueKind == JsonValueKind.String ? p.GetString() : null;

    private static Importance ParseImportance(string? s) => s?.ToLowerInvariant() switch
    {
        "high" => Importance.High,
        "low" => Importance.Low,
        _ => Importance.Medium
    };

    private static FactCategory ParseFactCategory(string? s) => s?.ToLowerInvariant() switch
    {
        "trait" => FactCategory.Trait,
        "relationship" => FactCategory.Relationship,
        "possession" => FactCategory.Possession,
        "secret" => FactCategory.Secret,
        "world_rule" => FactCategory.WorldRule,
        "claim" => FactCategory.Claim,
        _ => FactCategory.State
    };

    private static CastStatus ParseCastStatus(string? s) => s?.ToLowerInvariant() switch
    {
        "not_introduced" => CastStatus.NotIntroduced,
        "absent" => CastStatus.Absent,
        "gone" => CastStatus.Gone,
        _ => CastStatus.Present
    };

    private static GoalLevel ParseGoalLevel(string? s) => s?.ToLowerInvariant() == "story" ? GoalLevel.Story : GoalLevel.Chapter;

    private static GoalStatus ParseGoalStatus(string? s) => s?.ToLowerInvariant() switch
    {
        "pending" => GoalStatus.Pending,
        "postponed" => GoalStatus.Postponed,
        "achieved" => GoalStatus.Achieved,
        "replaced" => GoalStatus.Replaced,
        _ => GoalStatus.Active
    };
}
