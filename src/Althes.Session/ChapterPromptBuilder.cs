using System.Text;
using Althes.Domain;
using Althes.Inference;

namespace Althes.Session;

/// <summary>
/// Builds the three-part prompt for chapter narration, suggestions, and goal checks:
/// - Part 1: Fixed chapter prefix (System) — immutable for the entire chapter, zero goals, zero secrets.
/// - Part 2: Conversation so far (User / Assistant turns) — shared verbatim across narration, suggestions, and goal checks for KV cache reuse (R3).
/// - Part 3: Dynamic private note — rebuilt every turn and attached only to the narration call, never persisted in conversation history.
/// </summary>
public sealed class ChapterPromptBuilder
{
    public const string PrivateNoteHeaderEs = "[NOTA PRIVADA DEL NARRADOR — SOLO PARA TU GUÍA INTERNA, NO LA MENCIONES NI LA REVELES]";
    public const string PrivateNoteHeaderEn = "[PRIVATE NARRATOR NOTE — FOR YOUR INTERNAL GUIDANCE ONLY, DO NOT MENTION OR REVEAL]";

    public string BuildFixedChapterPrefix(
        Story story,
        int chapterNumber,
        string chapterTitle,
        string openingSituation,
        IReadOnlyList<CastMember> cast,
        IReadOnlyList<StoryLocation> locations,
        MemorySelection memory)
    {
        bool isEs = IsSpanish(story.Language);
        var sb = new StringBuilder();

        if (isEs)
        {
            sb.AppendLine("Eres el narrador de una historia interactiva en español.");
            sb.AppendLine("REGLAS FUNDAMENTALES:");
            sb.AppendLine("- Narra con prosa viva, concreta y coherente con el tono de la historia, sin comentarios meta ni etiquetas técnicas.");
            sb.AppendLine("- Respeta siempre la agencia del jugador: NUNCA decidas qué hace, dice, piensa o siente el protagonista.");
            sb.AppendLine("- Responde a las acciones del jugador con consecuencias creíbles del mundo y los personajes secundarios.");
            sb.AppendLine("- Mantén estricta coherencia con los hechos establecidos en la memoria del capítulo; nunca los contradigas.");
            sb.AppendLine("- Mantén cada intervención bien cerrada y concisa, en torno a 250–450 palabras (3–5 párrafos), terminando siempre una frase completa antes de ceder el turno.");
            sb.AppendLine("- Termina cada intervención abriendo espacio natural para que el protagonista actúe o responda.");
            if (!string.IsNullOrWhiteSpace(story.NarratorRules))
                sb.AppendLine($"- Reglas específicas de esta historia: {story.NarratorRules}");
            if (!string.IsNullOrWhiteSpace(story.ContentLimits))
                sb.AppendLine($"- Límites de contenido: {story.ContentLimits}");
        }
        else
        {
            sb.AppendLine("You are the narrator of an interactive story.");
            sb.AppendLine("CORE RULES:");
            sb.AppendLine("- Write vivid, grounded prose matching the story's tone, with no meta-commentary or technical tags.");
            sb.AppendLine("- Always respect player agency: NEVER decide what the protagonist does, says, thinks, or feels.");
            sb.AppendLine("- Respond to player actions with believable reactions from the world and NPCs.");
            sb.AppendLine("- Stay strictly consistent with established facts in chapter memory; never contradict them.");
            sb.AppendLine("- Keep each turn concise and well-paced, around 250–450 words (3–5 paragraphs), always finishing on a complete sentence before handing back control.");
            sb.AppendLine("- End each turn by leaving natural space for the protagonist to act or respond.");
            if (!string.IsNullOrWhiteSpace(story.NarratorRules))
                sb.AppendLine($"- Story-specific rules: {story.NarratorRules}");
            if (!string.IsNullOrWhiteSpace(story.ContentLimits))
                sb.AppendLine($"- Content limits: {story.ContentLimits}");
        }

        sb.AppendLine();
        sb.AppendLine(isEs ? "=== HISTORIA ===" : "=== STORY ===");
        sb.AppendLine($"{(isEs ? "Título" : "Title")}: {story.Title}");
        if (!string.IsNullOrWhiteSpace(story.Tone))
            sb.AppendLine($"{(isEs ? "Tono" : "Tone")}: {story.Tone}");
        if (!string.IsNullOrWhiteSpace(story.Premise))
            sb.AppendLine($"{(isEs ? "Premisa" : "Premise")}: {story.Premise}");
        sb.AppendLine($"{(isEs ? "Capítulo" : "Chapter")}: {chapterNumber}{(string.IsNullOrWhiteSpace(chapterTitle) ? "" : $" — {chapterTitle}")}");
        if (!string.IsNullOrWhiteSpace(openingSituation))
            sb.AppendLine($"{(isEs ? "Situación inicial del capítulo" : "Chapter opening situation")}: {openingSituation}");

        // Protagonist & visible cast
        var activeCast = cast.Where(c => c.MergedIntoCastMemberId is null).ToList();
        var protagonist = activeCast.FirstOrDefault(c => c.Role == CastRole.Protagonist);
        var npcs = activeCast.Where(c => c.Role == CastRole.Npc && c.Status != CastStatus.NotIntroduced).ToList();

        sb.AppendLine();
        sb.AppendLine(isEs ? "=== PROTAGONISTA Y REPARTO ===" : "=== PROTAGONIST & CAST ===");
        if (protagonist is not null)
        {
            sb.AppendLine($"- {protagonist.Name} ({(isEs ? "Protagonista" : "Protagonist")}): {protagonist.ShortDescription}");
            if (!string.IsNullOrWhiteSpace(protagonist.Personality))
                sb.AppendLine($"  {(isEs ? "Personalidad" : "Personality")}: {protagonist.Personality}");
            if (!string.IsNullOrWhiteSpace(protagonist.WayOfSpeaking))
                sb.AppendLine($"  {(isEs ? "Forma de hablar" : "Way of speaking")}: {protagonist.WayOfSpeaking}");
        }

        foreach (var npc in npcs)
        {
            sb.AppendLine($"- {npc.Name} [{npc.Status}]: {npc.ShortDescription}");
            if (!string.IsNullOrWhiteSpace(npc.Personality))
                sb.AppendLine($"  {(isEs ? "Personalidad" : "Personality")}: {npc.Personality}");
            if (!string.IsNullOrWhiteSpace(npc.Preferences))
                sb.AppendLine($"  {(isEs ? "Preferencias" : "Preferences")}: {npc.Preferences}");
            if (!string.IsNullOrWhiteSpace(npc.WayOfSpeaking))
                sb.AppendLine($"  {(isEs ? "Forma de hablar" : "Way of speaking")}: {npc.WayOfSpeaking}");
        }

        // Discovered locations only (so undiscovered places never leak into Part 1 or suggestions)
        var discoveredLocs = locations.Where(l => l.Discovered).ToList();
        if (discoveredLocs.Count > 0)
        {
            sb.AppendLine();
            sb.AppendLine(isEs ? "=== LUGARES CONOCIDOS ===" : "=== KNOWN LOCATIONS ===");
            foreach (var loc in discoveredLocs)
            {
                sb.AppendLine($"- {loc.Name}: {loc.Description}");
                if (!string.IsNullOrWhiteSpace(loc.Atmosphere))
                    sb.AppendLine($"  {(isEs ? "Atmósfera" : "Atmosphere")}: {loc.Atmosphere}");
                if (!string.IsNullOrWhiteSpace(loc.NotableElements))
                    sb.AppendLine($"  {(isEs ? "Elementos notables" : "Notable elements")}: {loc.NotableElements}");
            }
        }

        // Visible memory (strictly non-secret)
        sb.AppendLine();
        sb.AppendLine(isEs ? "=== MEMORIA DEL CAPÍTULO ===" : "=== CHAPTER MEMORY ===");
        if (!string.IsNullOrWhiteSpace(memory.CurrentSituationText))
        {
            sb.AppendLine(isEs ? "-- Situación actual --" : "-- Current situation --");
            sb.AppendLine(memory.CurrentSituationText);
        }

        if (!string.IsNullOrWhiteSpace(memory.PreviousChapterSummary))
        {
            sb.AppendLine();
            sb.AppendLine(isEs ? "-- Capítulo anterior --" : "-- Previous chapter --");
            sb.AppendLine(memory.PreviousChapterSummary);
        }

        if (!string.IsNullOrWhiteSpace(memory.StorySoFarText))
        {
            sb.AppendLine();
            sb.AppendLine(isEs ? "-- Historia hasta ahora --" : "-- Story so far --");
            sb.AppendLine(memory.StorySoFarText);
        }

        // Defensive filter: never include any secret fact in Part 1
        var visibleFacts = memory.VisibleFacts.Where(f => !f.IsSecret).ToList();
        if (visibleFacts.Count > 0)
        {
            sb.AppendLine();
            sb.AppendLine(isEs ? "-- Hechos establecidos (conocidos por el protagonista) --" : "-- Established facts (known to protagonist) --");
            foreach (var f in visibleFacts)
            {
                sb.AppendLine($"- [{f.Id}] ({f.Category}) {f.Text}");
            }
        }

        return sb.ToString().Trim();
    }

    public IReadOnlyList<LlmMessage> BuildConversationMessages(IReadOnlyList<Turn> activeTurns, string language)
    {
        bool isEs = IsSpanish(language);
        var messages = new List<LlmMessage>(activeTurns.Count * 2);

        foreach (var turn in activeTurns.Where(t => !t.IsDiscarded).OrderBy(t => t.TurnNumber))
        {
            var playerText = string.IsNullOrWhiteSpace(turn.PlayerText)
                ? (isEs ? "[Inicio del capítulo]" : "[Chapter start]")
                : turn.PlayerText;

            messages.Add(new LlmMessage(LlmRole.User, playerText));
            messages.Add(new LlmMessage(LlmRole.Assistant, turn.NarratorText));
        }

        return messages;
    }

    public string BuildPrivateNote(
        string language,
        int chapterNumber,
        IReadOnlyList<Goal> liveGoals,
        IReadOnlyList<Fact> secretFacts,
        IReadOnlyList<Fact> midChapterFacts,
        ContextBudgetStatus? budgetStatus = null,
        IReadOnlyList<StoryLocation>? undiscoveredLocations = null,
        IReadOnlyList<CastMember>? notIntroducedCast = null)
    {
        bool isEs = IsSpanish(language);
        var sb = new StringBuilder();
        sb.AppendLine(isEs ? PrivateNoteHeaderEs : PrivateNoteHeaderEn);

        var activeOrPostponed = liveGoals
            .Where(g => g.Status is GoalStatus.Active or GoalStatus.Postponed
                        || (g.Level == GoalLevel.Story && g.Status == GoalStatus.Pending))
            .OrderByDescending(g => g.Status == GoalStatus.Postponed && g.PostponedAtChapter.HasValue && (chapterNumber - g.PostponedAtChapter.Value) >= 2)
            .ThenBy(g => g.Status == GoalStatus.Active ? 0 : g.Status == GoalStatus.Postponed ? 1 : 2)
            .ThenBy(g => g.Level == GoalLevel.Chapter ? 0 : 1)
            .ToList();

        if (activeOrPostponed.Count > 0)
        {
            sb.AppendLine(isEs
                ? "Objetivos narrativos (guía el ritmo de forma orgánica; nunca fuerces al protagonista ni le quites agencia; si el jugador va por otro camino, adáptate y retoma el objetivo por otra vía):"
                : "Narrator goals (guide pacing organically; never force the protagonist or remove agency; if the player goes elsewhere, adapt and reintroduce the goal via another route):");

            foreach (var g in activeOrPostponed)
            {
                bool resurface = g.Status == GoalStatus.Postponed
                    && g.PostponedAtChapter.HasValue
                    && (chapterNumber - g.PostponedAtChapter.Value) >= 2;

                var suffix = resurface
                    ? (isEs
                        ? $" [RETOMAR NATURALMENTE — pospuesto en cap. {g.PostponedAtChapter}; pista: {g.ResumeHint}]"
                        : $" [RESURFACE NATURALLY — postponed in ch. {g.PostponedAtChapter}; hint: {g.ResumeHint}]")
                    : g.Status == GoalStatus.Postponed
                        ? (isEs
                            ? $" [Pospuesto: {g.PostponeReason}; pista: {g.ResumeHint}]"
                            : $" [Postponed: {g.PostponeReason}; hint: {g.ResumeHint}]")
                        : string.Empty;

                sb.AppendLine($"- [{g.Id}] ({g.Level}/{g.Status}) {g.Text}{suffix}");
            }
        }

        if (secretFacts.Count > 0)
        {
            sb.AppendLine(isEs
                ? "Secretos del mundo (el protagonista NO los sabe; úsalos solo para que el mundo y los NPCs reaccionen con coherencia sin revelarlos gratis):"
                : "World secrets (the protagonist does NOT know these; use them only for coherent world/NPC reactions without revealing them prematurely):");
            foreach (var sf in secretFacts)
            {
                sb.AppendLine($"- [{sf.Id}] {sf.Text}");
            }
        }

        if (midChapterFacts.Count > 0)
        {
            sb.AppendLine(isEs
                ? "Hechos adicionales recuperados en este turno:"
                : "Additional facts retrieved mid-chapter:");
            foreach (var mf in midChapterFacts)
            {
                var secretTag = mf.IsSecret ? (isEs ? " [SECRETO]" : " [SECRET]") : string.Empty;
                sb.AppendLine($"- [{mf.Id}]{secretTag} {mf.Text}");
            }
        }

        var pendingCast = notIntroducedCast?
            .Where(c => c.MergedIntoCastMemberId is null && c.Role == CastRole.Npc && c.Status == CastStatus.NotIntroduced)
            .ToList();
        if (pendingCast is { Count: > 0 })
        {
            sb.AppendLine(isEs
                ? "Personajes definidos en la historia aún no introducidos al protagonista (NO los fuerces ni los reveles antes de tiempo; pero cuando la escena pida introducir un personaje que encaje con alguno de estos roles —o si alguno aparece por un objetivo—, usa SIEMPRE su nombre y ficha canónicos en lugar de inventar otro personaje equivalente):"
                : "Defined story characters not yet introduced to the protagonist (do NOT force or reveal them prematurely; when a scene naturally calls for a character fitting one of these roles —or when a goal involves them—, ALWAYS use their canonical name and profile instead of inventing a substitute):");
            foreach (var npc in pendingCast)
            {
                sb.AppendLine($"- {npc.Name}: {npc.ShortDescription}");
                if (!string.IsNullOrWhiteSpace(npc.Personality))
                    sb.AppendLine($"  {(isEs ? "Personalidad" : "Personality")}: {npc.Personality}");
                if (!string.IsNullOrWhiteSpace(npc.Preferences))
                    sb.AppendLine($"  {(isEs ? "Preferencias" : "Preferences")}: {npc.Preferences}");
                if (!string.IsNullOrWhiteSpace(npc.WayOfSpeaking))
                    sb.AppendLine($"  {(isEs ? "Forma de hablar" : "Way of speaking")}: {npc.WayOfSpeaking}");
                if (!string.IsNullOrWhiteSpace(npc.PhysicalAppearance))
                    sb.AppendLine($"  {(isEs ? "Apariencia" : "Appearance")}: {npc.PhysicalAppearance}");
            }
        }

        if (undiscoveredLocations is { Count: > 0 })
        {
            sb.AppendLine(isEs
                ? "Lugares definidos en la historia aún no descubiertos por el protagonista (NO los reveles ni los fuerces; pero si alguno aparece en escena o se menciona, respeta estrictamente esta descripción canónica en vez de inventar detalles distintos):"
                : "Defined story locations not yet discovered by the protagonist (do NOT reveal or force them; if one appears in scene or is mentioned, strictly respect this canonical description instead of inventing conflicting details):");
            foreach (var loc in undiscoveredLocations)
            {
                sb.AppendLine($"- {loc.Name}: {loc.Description}");
                if (!string.IsNullOrWhiteSpace(loc.Atmosphere))
                    sb.AppendLine($"  {(isEs ? "Atmósfera" : "Atmosphere")}: {loc.Atmosphere}");
                if (!string.IsNullOrWhiteSpace(loc.NotableElements))
                    sb.AppendLine($"  {(isEs ? "Elementos notables" : "Notable elements")}: {loc.NotableElements}");
            }
        }

        if (budgetStatus is { IsWarning: true })
        {
            sb.AppendLine(isEs
                ? $"Aviso de ritmo: el capítulo ha usado ~{budgetStatus.UsageRatio:P0} de su presupuesto de contexto. Conduce la escena hacia un punto de cierre natural en los próximos turnos."
                : $"Pacing notice: the chapter has used ~{budgetStatus.UsageRatio:P0} of its context budget. Steer the scene toward a natural closing beat over the next few turns.");
        }

        sb.Append(isEs ? "[FIN DE NOTA PRIVADA]" : "[END OF PRIVATE NOTE]");
        return sb.ToString();
    }

    public IReadOnlyList<LlmMessage> BuildNarrationMessages(
        string fixedPrefix,
        IReadOnlyList<Turn> activeTurns,
        string playerText,
        string language,
        string? privateNote)
    {
        var messages = new List<LlmMessage>(activeTurns.Count * 2 + 2)
        {
            new(LlmRole.System, fixedPrefix)
        };

        messages.AddRange(BuildConversationMessages(activeTurns, language));

        var finalUserContent = string.IsNullOrWhiteSpace(privateNote)
            ? playerText
            : $"{playerText}\n\n{privateNote}";

        messages.Add(new LlmMessage(LlmRole.User, finalUserContent));
        return messages;
    }

    /// <summary>
    /// Suggestion call uses strictly Part 1 + Part 2 (no goals, no secrets, no private note).
    /// </summary>
    public IReadOnlyList<LlmMessage> BuildSuggestionMessages(
        string fixedPrefix,
        IReadOnlyList<Turn> activeTurns,
        string language)
    {
        bool isEs = IsSpanish(language);
        var messages = new List<LlmMessage>(activeTurns.Count * 2 + 2)
        {
            new(LlmRole.System, fixedPrefix)
        };

        messages.AddRange(BuildConversationMessages(activeTurns, language));

        var instruction = isEs
            ? "Propón exactamente 3 acciones u opciones breves, concretas y distintas que el protagonista podría elegir ahora mismo basándose únicamente en lo que sabe y acaba de ocurrir. Escríbelas en primera o segunda persona corta (máximo 18 palabras cada una), sin spoilers ni meta-comentarios. Devuelve solo JSON válido según el esquema."
            : "Propose exactly 3 brief, concrete, distinct actions or replies the protagonist could take right now based solely on what they know and what just happened. Keep each under 18 words, with no spoilers or meta-commentary. Return only valid JSON matching the schema.";

        messages.Add(new LlmMessage(LlmRole.User, instruction));
        return messages;
    }

    /// <summary>
    /// Periodic goal-check call uses Part 1 + Part 2 + compact goal list for structured status updates.
    /// </summary>
    public IReadOnlyList<LlmMessage> BuildGoalCheckMessages(
        string fixedPrefix,
        IReadOnlyList<Turn> activeTurns,
        IReadOnlyList<Goal> liveGoals,
        int chapterNumber,
        string language)
    {
        bool isEs = IsSpanish(language);
        var messages = new List<LlmMessage>(activeTurns.Count * 2 + 2)
        {
            new(LlmRole.System, fixedPrefix)
        };

        messages.AddRange(BuildConversationMessages(activeTurns, language));

        var sb = new StringBuilder();
        if (isEs)
        {
            sb.AppendLine($"Revisión interna de objetivos narrativos (Capítulo {chapterNumber}).");
            sb.AppendLine("Evalúa el estado actual de cada objetivo según lo ocurrido en la conversación hasta este turno.");
            sb.AppendLine("Acciones permitidas por objetivo:");
            sb.AppendLine("- keep: sigue igual, sin cambios de estado.");
            sb.AppendLine("- progress: hubo avance parcial, sigue Active.");
            sb.AppendLine("- activate: un objetivo Pending o Postponed vuelve a estar Active en escena.");
            sb.AppendLine("- achieve: el objetivo se cumplió claramente en la conversación.");
            sb.AppendLine("- postpone: el jugador tomó otro rumbo; posponlo indicando 'reason' y 'resumeHint' (cómo retomarlo más adelante).");
            sb.AppendLine("- replace: el objetivo ya es imposible por las decisiones del jugador; indica 'reason' y un nuevo 'replacementGoalText' coherente.");
            sb.AppendLine();
            sb.AppendLine("Objetivos actuales:");
        }
        else
        {
            sb.AppendLine($"Internal narrator goal check (Chapter {chapterNumber}).");
            sb.AppendLine("Evaluate each goal's status based on the conversation so far.");
            sb.AppendLine("Allowed actions per goal: keep, progress, activate, achieve, postpone (include reason & resumeHint), replace (include reason & replacementGoalText).");
            sb.AppendLine();
            sb.AppendLine("Current goals:");
        }

        foreach (var g in liveGoals.Where(g => g.Status is GoalStatus.Pending or GoalStatus.Active or GoalStatus.Postponed))
        {
            sb.AppendLine($"- id=\"{g.Id}\" level={g.Level} status={g.Status}: {g.Text}");
        }

        sb.AppendLine();
        sb.Append(isEs
            ? "Devuelve únicamente JSON válido según el esquema."
            : "Return only valid JSON matching the schema.");

        messages.Add(new LlmMessage(LlmRole.User, sb.ToString()));
        return messages;
    }

    public static bool IsSpanish(string? language)
        => string.IsNullOrWhiteSpace(language)
           || language.StartsWith("es", StringComparison.OrdinalIgnoreCase);
}
