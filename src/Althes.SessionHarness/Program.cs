using System.Diagnostics;
using System.Globalization;
using System.Text;
using Althes.Domain;
using Althes.Inference;
using Althes.Persistence;
using Althes.Session;
using Althes.SessionHarness;

Console.OutputEncoding = Encoding.UTF8;

if (args.Length == 0 || args[0] is "-h" or "--help")
{
    PrintUsage();
    return 0;
}

string command = args[0].ToLowerInvariant();
string url = GetArg(args, "--url") ?? "http://127.0.0.1:8080";
string model = GetArg(args, "--model") ?? "Qwen4-35B-A3B-Uncensored";
string resultsDir = GetArg(args, "--out-dir") ?? @"D:\Git\Althes\benchmarks\results";

return command switch
{
    "play" => await RunInteractivePlayAsync(url, model, GetArg(args, "--db") ?? Path.Combine(resultsDir, "interactive-play.db")),
    "r1-test" => await RunR1TestAsync(
        url,
        model,
        GetArg(args, "--mode") ?? "all",
        int.TryParse(GetArg(args, "--turns"), out var t) ? t : 40,
        resultsDir),
    "three-chapters" => await RunThreeChaptersAsync(
        url,
        model,
        int.TryParse(GetArg(args, "--turns-per-chapter"), out var tpc) ? tpc : 20,
        resultsDir),
    _ => PrintUnknown(command)
};

static void PrintUsage()
{
    Console.WriteLine("""
        Althes.SessionHarness — Phase 2 interactive CLI & validation runner

        Commands:
          play            [--url URL] [--model NAME] [--db PATH]
                          Interactive terminal play session (streaming, suggestions, /edit, /regen, /rewind, /goals, /close, /reopen).

          r1-test         [--url URL] [--model NAME] [--mode baseline|full|full80|all] [--turns N] [--out-dir DIR]
                          Runs R1 (narrative drift), R3 (KV cache reuse), and R6 (long-session prose) tests.

          three-chapters  [--url URL] [--model NAME] [--turns-per-chapter N] [--out-dir DIR]
                          Plays 3 full sequential chapters with end-of-chapter memory extraction (closing the R2 short-chapter gap).
        """);
}

static int PrintUnknown(string cmd)
{
    Console.Error.WriteLine($"Unknown command: {cmd}");
    PrintUsage();
    return 1;
}

static string? GetArg(string[] args, string name)
{
    for (int i = 0; i < args.Length - 1; i++)
    {
        if (string.Equals(args[i], name, StringComparison.OrdinalIgnoreCase))
            return args[i + 1];
    }
    return null;
}

static async Task<int> RunInteractivePlayAsync(string url, string model, string dbPath)
{
    Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(dbPath))!);
    var connStr = $"Data Source={dbPath}";
    var init = new SqliteDatabaseInitializer(connStr);
    await init.InitializeAsync();
    var repo = new SqliteStoryRepository(connStr);

    if (await repo.GetStoryAsync(Scenarios.R1StoryId) is null)
        await Scenarios.SeedEsclusaDeSalAsync(repo);

    var llm = new LlamaCppProvider(url);
    if (!await llm.IsHealthyAsync())
    {
        Console.Error.WriteLine($"Error: llama-server at {url} is not reachable.");
        return 1;
    }

    await using var coordinator = new LocalInferenceCoordinator(llm);
    var engine = new ChapterSessionEngine(repo, coordinator);
    var options = new SessionOptions { Model = model };

    Console.WriteLine($"=== Althes Interactive CLI ({model}) ===");
    Console.WriteLine("Comandos: /1 /2 /3 (elegir sugerencia), /edit, /regen, /rewind N, /goals, /budget, /close, /reopen, /quit");
    Console.WriteLine();

    var session = await engine.OpenOrResumeChapterAsync(
        Scenarios.R1StoryId,
        options,
        generateOpeningScene: true,
        onOpeningChunk: chunk =>
        {
            if (chunk.ContentDelta is not null) Console.Write(chunk.ContentDelta);
            return Task.CompletedTask;
        });

    Console.WriteLine();
    Console.WriteLine($"\n--- Capítulo {session.Chapter.Number}: {session.Chapter.Title} (turnos activos: {session.ActiveTurns.Count}) ---");

    IReadOnlyList<string> lastSuggestions = [];
    while (true)
    {
        Console.Write("\n> ");
        var input = Console.ReadLine()?.Trim();
        if (string.IsNullOrWhiteSpace(input))
            continue;

        if (input.Equals("/quit", StringComparison.OrdinalIgnoreCase))
            break;

        if (input.Equals("/goals", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("\n[Objetivos (solo vista de gestión)]:");
            foreach (var g in session.Goals)
                Console.WriteLine($"  - [{g.Id}] ({g.Level}/{g.Status}) {g.Text}");
            continue;
        }

        if (input.Equals("/budget", StringComparison.OrdinalIgnoreCase))
        {
            var b = engine.EstimateBudgetStatus(session, string.Empty);
            Console.WriteLine($"\n[Contexto]: ~{b.EstimatedUsedTokens:N0} / {b.ChapterTokenBudget:N0} tokens ({b.UsageRatio:P1})");
            continue;
        }

        if (input.Equals("/edit", StringComparison.OrdinalIgnoreCase))
        {
            Console.Write("Nuevo texto del narrador: ");
            var edited = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(edited))
            {
                await engine.EditLastTurnAsync(session, edited);
                Console.WriteLine("[Último turno editado; versión anterior guardada en DiscardedReplies.]");
            }
            continue;
        }

        if (input.Equals("/regen", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine();
            var regen = await engine.RegenerateLastTurnAsync(session, chunk =>
            {
                if (chunk.ContentDelta is not null) Console.Write(chunk.ContentDelta);
                return Task.CompletedTask;
            });
            Console.WriteLine($"\n[Regenerado | TTFT: {regen.NarrationMetrics.TimeToFirstTokenMs:F0} ms | cache: {regen.NarrationMetrics.CachedPromptTokens}/{regen.NarrationMetrics.PromptTokens}]");
            lastSuggestions = await regen.SuggestionsTask;
            PrintSuggestions(lastSuggestions);
            continue;
        }

        if (input.StartsWith("/rewind ", StringComparison.OrdinalIgnoreCase) && int.TryParse(input[8..].Trim(), out int targetTurn))
        {
            int count = await engine.RewindToTurnAsync(session, targetTurn);
            Console.WriteLine($"[Rebobinado al turno {targetTurn}: {count} turnos descartados y conservados en disco.]");
            continue;
        }

        if (input.Equals("/close", StringComparison.OrdinalIgnoreCase))
        {
            Console.WriteLine("\n[Cerrando capítulo y extrayendo memoria...]");
            var closed = await engine.CloseChapterAsync(session, generateClosingScene: true, onClosingChunk: chunk =>
            {
                if (chunk.ContentDelta is not null) Console.Write(chunk.ContentDelta);
                return Task.CompletedTask;
            });
            Console.WriteLine($"\n[Capítulo {closed.Chapter.Number} cerrado. Cambios visibles pendientes: {closed.PendingVisibleChanges.Count}, conflictos visibles: {closed.VisibleConflicts.Count}, cambios ocultos: {closed.HiddenChangeCount}]");
            continue;
        }

        if (input.Equals("/reopen", StringComparison.OrdinalIgnoreCase))
        {
            session = await engine.ReopenLatestChapterAsync(Scenarios.R1StoryId, options);
            Console.WriteLine($"[Capítulo {session.Chapter.Number} reabierto; cambios revertidos. Turnos activos: {session.ActiveTurns.Count}]");
            continue;
        }

        if (input is "/1" or "/2" or "/3")
        {
            int idx = input[1] - '1';
            if (idx < lastSuggestions.Count)
            {
                input = lastSuggestions[idx];
                Console.WriteLine($"[Elegida sugerencia {idx + 1}]: {input}");
            }
            else
            {
                Console.WriteLine("[No hay sugerencia disponible en ese índice.]");
                continue;
            }
        }

        Console.WriteLine();
        var result = await engine.SubmitTurnAsync(session, input, chunk =>
        {
            if (chunk.ContentDelta is not null) Console.Write(chunk.ContentDelta);
            return Task.CompletedTask;
        });

        Console.WriteLine($"\n[Turno {result.Turn.TurnNumber} | TTFT: {result.NarrationMetrics.TimeToFirstTokenMs:F0} ms | {result.NarrationMetrics.CompletionTokensPerSecond:F1} tok/s | cache: {result.NarrationMetrics.CachedPromptTokens}/{result.NarrationMetrics.PromptTokens} | ctx: {result.BudgetStatus.UsageRatio:P1}]");

        // Non-blocking display when suggestions finish
        _ = result.SuggestionsTask.ContinueWith(t =>
        {
            if (t.IsCompletedSuccessfully && t.Result.Count > 0)
            {
                lastSuggestions = t.Result;
                PrintSuggestions(t.Result);
            }
        });
    }

    return 0;
}

static void PrintSuggestions(IReadOnlyList<string> suggestions)
{
    if (suggestions.Count == 0) return;
    Console.WriteLine("\n  Sugerencias:");
    for (int i = 0; i < suggestions.Count; i++)
        Console.WriteLine($"    /{i + 1} {suggestions[i]}");
}

static async Task<int> RunR1TestAsync(string url, string model, string mode, int turns, string resultsDir)
{
    Directory.CreateDirectory(resultsDir);
    var llm = new LlamaCppProvider(url);
    if (!await llm.IsHealthyAsync())
    {
        Console.Error.WriteLine($"Error: llama-server at {url} is not reachable.");
        return 1;
    }

    var runs = mode.ToLowerInvariant() switch
    {
        "baseline" => new[] { ("baseline-40", turns, false) },
        "full" => new[] { ($"full-{turns}", turns, true) },
        "full80" => new[] { ("full-80", 80, true) },
        "all" => new[] { ("baseline-40", 40, false), ("full-40", 40, true), ("full-80", 80, true) },
        _ => throw new ArgumentException($"Unknown mode: {mode}")
    };

    var scriptedTurns = Scenarios.GetR1ScriptedPlayerTurns();

    foreach (var (label, turnCount, enableFullEngine) in runs)
    {
        Console.WriteLine($"\n========================================================");
        Console.WriteLine($"R1 RUN: {label} ({turnCount} turns, fullEngine={enableFullEngine}, model={model})");
        Console.WriteLine($"========================================================");

        var dbPath = Path.Combine(resultsDir, $"r1-{label}-qwen4.db");
        if (File.Exists(dbPath)) File.Delete(dbPath);
        var connStr = $"Data Source={dbPath}";
        await new SqliteDatabaseInitializer(connStr).InitializeAsync();
        var repo = new SqliteStoryRepository(connStr);
        await Scenarios.SeedEsclusaDeSalAsync(repo);

        await using var coordinator = new LocalInferenceCoordinator(llm);
        var engine = new ChapterSessionEngine(repo, coordinator);

        var options = new SessionOptions
        {
            Model = model,
            NarrationTemperature = 0.72,
            NarrationMaxTokens = 650,
            SuggestionTemperature = 0.70,
            SuggestionMaxTokens = 256,
            GoalCheckCadenceTurns = 10,
            EnablePrivateNote = enableFullEngine,
            EnableGoalChecks = enableFullEngine,
            EnableSuggestions = enableFullEngine,
            EnableThinkingForNarration = false,
            EnableThinkingForStructured = false
        };

        var session = await engine.OpenOrResumeChapterAsync(
            Scenarios.R1StoryId,
            options,
            chapterTitle: $"Capítulo 1 — {label}",
            openingSituation: "Son las 19:15 en el Muelle Norte de Salobre. Llueve fino. Clara Nori está frente a la esclusa norte tras la avería de las 18:30; Tomás Varo espera nervioso cerca de la caseta de válvulas.",
            generateOpeningScene: true);

        var swTotal = Stopwatch.StartNew();
        var turnLogs = new List<TurnTelemetry>();
        var goalCheckLogs = new List<GoalCheckResult>();
        var suggestionLatencies = new List<(int Turn, int Count, double Ms)>();

        for (int i = 0; i < Math.Min(turnCount, scriptedTurns.Count); i++)
        {
            int turnNum = i + 1;
            var playerText = scriptedTurns[i];
            var res = await engine.SubmitTurnAsync(session, playerText);

            var sugSw = Stopwatch.StartNew();
            var suggestions = await res.SuggestionsTask;
            sugSw.Stop();
            if (enableFullEngine)
                suggestionLatencies.Add((turnNum, suggestions.Count, sugSw.Elapsed.TotalMilliseconds));

            var goalCheck = await res.GoalCheckTask;
            if (goalCheck is not null)
                goalCheckLogs.Add(goalCheck);

            var m = res.NarrationMetrics;
            int totalPrompt = m.PromptTokens + m.CachedPromptTokens;
            double cachePct = totalPrompt > 0 ? (double)m.CachedPromptTokens / totalPrompt * 100.0 : 0.0;
            turnLogs.Add(new TurnTelemetry(
                turnNum,
                totalPrompt,
                m.CachedPromptTokens,
                cachePct,
                m.TimeToFirstTokenMs,
                m.CompletionTokens,
                m.CompletionTokensPerSecond,
                suggestions.Count,
                res.BudgetStatus.EstimatedUsedTokens));

            Console.WriteLine(
                $"  Turn {turnNum,2}/{turnCount}: total={totalPrompt,5} new={m.PromptTokens,4} cache={m.CachedPromptTokens,5} ({cachePct,5:F1}%) TTFT={m.TimeToFirstTokenMs,6:F0}ms gen={m.CompletionTokens,3}tok ({m.CompletionTokensPerSecond,4:F1} tok/s) sug={suggestions.Count}");
        }

        swTotal.Stop();

        var reportPath = Path.Combine(resultsDir, $"r1-{label}-qwen4.md");
        await WriteR1ReportAsync(reportPath, label, model, enableFullEngine, session, turnLogs, goalCheckLogs, swTotal.Elapsed);
        Console.WriteLine($"Report saved: {reportPath} (elapsed {swTotal.Elapsed:hh\\:mm\\:ss})");
    }

    return 0;
}

static async Task WriteR1ReportAsync(
    string path,
    string label,
    string model,
    bool enableFullEngine,
    ChapterSessionState session,
    List<TurnTelemetry> logs,
    List<GoalCheckResult> goalChecks,
    TimeSpan elapsed)
{
    var sb = new StringBuilder();
    sb.AppendLine($"# R1 Validation Report: `{label}` ({model})");
    sb.AppendLine();
    sb.AppendLine($"- **Full engine (Part 3 + Goal Checks + Suggestions):** `{enableFullEngine}`");
    sb.AppendLine($"- **Total turns:** {logs.Count}");
    sb.AppendLine($"- **Total elapsed:** {elapsed:hh\\:mm\\:ss}");

    if (logs.Count > 1)
    {
        var warmLogs = logs.Skip(1).ToList();
        sb.AppendLine($"- **Turn 1 cold TTFT:** {logs[0].TtftMs:F0} ms (`prompt={logs[0].PromptTokens}`, `cache={logs[0].CachedTokens}`)");
        sb.AppendLine($"- **Warm turns (2..{logs.Count}) avg cache hit:** {warmLogs.Average(x => x.CachePct):F1}%");
        sb.AppendLine($"- **Warm turns avg TTFT:** {warmLogs.Average(x => x.TtftMs):F0} ms (max {warmLogs.Max(x => x.TtftMs):F0} ms)");
        sb.AppendLine($"- **Avg completion speed:** {logs.Average(x => x.GenTps):F1} tok/s");
        sb.AppendLine($"- **Final prompt tokens:** {logs[^1].PromptTokens:N0} (cached: {logs[^1].CachedTokens:N0})");
        if (enableFullEngine)
            sb.AppendLine($"- **Suggestions valid (2-3 items):** {logs.Count(x => x.SuggestionsCount is >= 2 and <= 3)}/{logs.Count}");
    }

    sb.AppendLine();
    sb.AppendLine("## Final Goal States");
    sb.AppendLine();
    foreach (var g in session.Goals)
    {
        sb.AppendLine($"- `[{g.Id}]` ({g.Level} / **{g.Status}**): {g.Text}");
        if (!string.IsNullOrWhiteSpace(g.PostponeReason))
            sb.AppendLine($"  - Postpone reason: {g.PostponeReason} | Resume hint: {g.ResumeHint}");
        if (!string.IsNullOrWhiteSpace(g.CloseReason))
            sb.AppendLine($"  - Close reason: {g.CloseReason}");
    }

    if (goalChecks.Count > 0)
    {
        sb.AppendLine();
        sb.AppendLine("## Periodic Goal Checks");
        sb.AppendLine();
        foreach (var gc in goalChecks)
        {
            sb.AppendLine($"### At Turn {gc.AtTurnNumber} (cache={gc.Metrics.CachedPromptTokens}/{gc.Metrics.PromptTokens}, TTFT={gc.Metrics.TimeToFirstTokenMs:F0} ms)");
            foreach (var u in gc.Updates)
                sb.AppendLine($"- `{u.GoalId}` -> **{u.Action}**: {u.Reason}{(string.IsNullOrWhiteSpace(u.ResumeHint) ? "" : $" (resume: {u.ResumeHint})")}{(string.IsNullOrWhiteSpace(u.ReplacementGoalText) ? "" : $" (new goal: {u.ReplacementGoalText})")}");
        }
    }

    sb.AppendLine();
    sb.AppendLine("## Telemetry Table (Sampled / All Turns)");
    sb.AppendLine();
    sb.AppendLine("| Turn | Prompt tok | Cached tok | Cache % | TTFT (ms) | Gen tok | Gen tok/s | Sug |");
    sb.AppendLine("| ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |");
    foreach (var l in logs)
    {
        sb.AppendLine(string.Format(CultureInfo.InvariantCulture,
            "| {0} | {1} | {2} | {3:F1}% | {4:F0} | {5} | {6:F1} | {7} |",
            l.Turn, l.PromptTokens, l.CachedTokens, l.CachePct, l.TtftMs, l.CompletionTokens, l.GenTps, l.SuggestionsCount));
    }

    sb.AppendLine();
    sb.AppendLine("## Full Transcript");
    sb.AppendLine();
    foreach (var t in session.ActiveTurns)
    {
        sb.AppendLine($"### Turn {t.TurnNumber}");
        if (!string.IsNullOrWhiteSpace(t.PlayerText))
            sb.AppendLine($"**Jugador:** {t.PlayerText}");
        sb.AppendLine();
        sb.AppendLine($"**Narrador:** {t.NarratorText}");
        if (t.Suggestions.Count > 0)
        {
            sb.AppendLine();
            sb.AppendLine($"*Sugerencias:* {string.Join(" | ", t.Suggestions)}");
        }
        sb.AppendLine();
    }

    await File.WriteAllTextAsync(path, sb.ToString(), Encoding.UTF8);
}

static async Task<int> RunThreeChaptersAsync(string url, string model, int turnsPerChapter, string resultsDir)
{
    Directory.CreateDirectory(resultsDir);
    var llm = new LlamaCppProvider(url);
    if (!await llm.IsHealthyAsync())
    {
        Console.Error.WriteLine($"Error: llama-server at {url} is not reachable.");
        return 1;
    }

    var dbPath = Path.Combine(resultsDir, "three-chapters-qwen4.db");
    if (File.Exists(dbPath)) File.Delete(dbPath);
    var connStr = $"Data Source={dbPath}";
    await new SqliteDatabaseInitializer(connStr).InitializeAsync();
    var repo = new SqliteStoryRepository(connStr);
    await Scenarios.SeedEsclusaDeSalAsync(repo);

    await using var coordinator = new LocalInferenceCoordinator(llm);
    var engine = new ChapterSessionEngine(repo, coordinator);

    var options = new SessionOptions
    {
        Model = model,
        NarrationTemperature = 0.72,
        NarrationMaxTokens = 450,
        SuggestionTemperature = 0.70,
        SuggestionMaxTokens = 200,
        GoalCheckCadenceTurns = 10,
        EnablePrivateNote = true,
        EnableGoalChecks = true,
        EnableSuggestions = true,
        EnableThinkingForNarration = false,
        EnableThinkingForStructured = false
    };

    var allTurns = Scenarios.GetR1ScriptedPlayerTurns();
    var chapterSpecs = new[]
    {
        (Number: 1, Title: "Capítulo 1: La grieta en el dique", Opening: "Son las 19:15 en el Muelle Norte de Salobre tras la avería de las 18:30. Clara Nori examina la esclusa mientras Tomás Varo observa nervioso.", StartIdx: 0),
        (Number: 2, Title: "Capítulo 2: El rastro del bronce", Opening: "Tras las pesquisas de la tarde, Clara sigue la pista de las piezas desmontadas entre la Lonja Sur, los astilleros y los movimientos de Tomás Varo y el capitán Anselmo.", StartIdx: 20),
        (Number: 3, Title: "Capítulo 3: Antes de las diez", Opening: "El toque de queda de las 22:00 se acerca. Clara debe estabilizar la esclusa norte y decidir qué hacer con las pruebas obtenidas.", StartIdx: 60)
    };

    var swTotal = Stopwatch.StartNew();
    var sb = new StringBuilder();
    sb.AppendLine($"# Three Full Real Chapters Validation ({model})");
    sb.AppendLine();
    sb.AppendLine($"- **Turns per chapter:** {turnsPerChapter} (+ opening & closing scenes)");
    sb.AppendLine($"- **Database:** `{dbPath}`");
    sb.AppendLine();

    foreach (var spec in chapterSpecs)
    {
        Console.WriteLine($"\n========================================================");
        Console.WriteLine($"PLAYING {spec.Title} ({turnsPerChapter} turns)");
        Console.WriteLine($"========================================================");

        var session = await engine.OpenOrResumeChapterAsync(
            Scenarios.R1StoryId,
            options,
            chapterTitle: spec.Title,
            openingSituation: spec.Opening,
            generateOpeningScene: true);

        sb.AppendLine($"## {spec.Title}");
        sb.AppendLine();
        sb.AppendLine($"- **Selected input memory tokens:** {session.MemorySelection.TokenUsage.TotalTokens:N0} / 10,000 (`facts={session.MemorySelection.TokenUsage.FactsTokens}`, `storySoFar={session.MemorySelection.TokenUsage.StorySoFarTokens}`, `prev={session.MemorySelection.TokenUsage.PreviousChapterTokens}`, `goals={session.MemorySelection.TokenUsage.GoalsTokens}`)");
        sb.AppendLine($"- **Visible facts injected:** {session.MemorySelection.VisibleFacts.Count} | **Secret facts in Part 3:** {session.MemorySelection.SecretFacts.Count}");

        var turnCachePcts = new List<double>();
        var turnTtfts = new List<double>();
        int validSuggestions = 0;

        for (int i = 0; i < turnsPerChapter; i++)
        {
            int scriptIdx = Math.Min(spec.StartIdx + i, allTurns.Count - 1);
            string playerInput = allTurns[scriptIdx];

            // Every 4th turn, if suggestions were generated on the previous turn, pick suggestion #1 to exercise real suggestion-driven play!
            if (i > 0 && i % 4 == 0 && session.ActiveTurns[^1].Suggestions.Count > 0)
            {
                playerInput = session.ActiveTurns[^1].Suggestions[0];
            }

            var res = await engine.SubmitTurnAsync(session, playerInput);
            var sugs = await res.SuggestionsTask;
            if (sugs.Count is >= 2 and <= 3) validSuggestions++;
            await res.GoalCheckTask;

            var m = res.NarrationMetrics;
            int totalPrompt = m.PromptTokens + m.CachedPromptTokens;
            double cachePct = totalPrompt > 0 ? (double)m.CachedPromptTokens / totalPrompt * 100.0 : 0.0;
            if (i > 0)
            {
                turnCachePcts.Add(cachePct);
                turnTtfts.Add(m.TimeToFirstTokenMs);
            }

            Console.WriteLine($"  Ch.{spec.Number} Turn {res.Turn.TurnNumber,2}/{turnsPerChapter}: total={totalPrompt,5} new={m.PromptTokens,4} cache={m.CachedPromptTokens,5} ({cachePct,5:F1}%) TTFT={m.TimeToFirstTokenMs,5:F0}ms gen={m.CompletionTokensPerSecond,4:F1}tok/s sug={sugs.Count}");
        }

        Console.WriteLine($"  Closing Chapter {spec.Number} and running ChapterMemoryPipeline...");
        var closeRes = await engine.CloseChapterAsync(
            session,
            generateClosingScene: true,
            runSemanticContradictionCheck: true,
            autoAcceptValidChanges: true);

        var val = closeRes.ProcessingReport.Validation;
        var ext = closeRes.ProcessingReport.Extraction;
        sb.AppendLine($"- **Warm avg cache hit:** {(turnCachePcts.Count > 0 ? turnCachePcts.Average() : 0):F1}% | **Warm avg TTFT:** {(turnTtfts.Count > 0 ? turnTtfts.Average() : 0):F0} ms");
        sb.AppendLine($"- **Valid suggestions:** {validSuggestions}/{turnsPerChapter}");
        sb.AppendLine($"- **Extraction proposed changes:** {ext.ProposedChanges.Count} (Valid: {val.ValidatedChanges.Count(c => c.ValidationStatus == ValidationStatus.Valid)}, Rejected: {val.ValidatedChanges.Count(c => c.ValidationStatus == ValidationStatus.Rejected)}, Conflicts: {val.DetectedConflicts.Count} [visible={closeRes.VisibleConflicts.Count}, hidden={closeRes.HiddenConflictCount}])");
        sb.AppendLine($"- **Hidden changes count:** {closeRes.HiddenChangeCount}");
        sb.AppendLine($"- **Chapter summary:** {ext.ChapterSummary}");
        sb.AppendLine();

        Console.WriteLine($"  Closed Ch.{spec.Number}: summary=\"{ext.ChapterSummary}\" | changes={ext.ProposedChanges.Count}, conflicts={val.DetectedConflicts.Count}");
    }

    swTotal.Stop();

    var finalFacts = await repo.ListFactsAsync(Scenarios.R1StoryId, activeOnly: true);
    var allFacts = await repo.ListFactsAsync(Scenarios.R1StoryId, activeOnly: false);
    var finalGoals = await repo.ListGoalsAsync(Scenarios.R1StoryId);
    var finalEvents = await repo.ListEventsAsync(Scenarios.R1StoryId, includeSecrets: false);
    var finalConflicts = await repo.ListConflictsAsync(Scenarios.R1StoryId, includeHidden: true);

    sb.AppendLine("## End-of-Run Persistent State (After 3 Full Chapters)");
    sb.AppendLine();
    sb.AppendLine($"- **Total elapsed:** {swTotal.Elapsed:hh\\:mm\\:ss}");
    sb.AppendLine($"- **Active facts:** {finalFacts.Count} (Replaced: {allFacts.Count(f => f.Status == FactStatus.Replaced)})");
    sb.AppendLine($"- **Stored visible events:** {finalEvents.Count}");
    sb.AppendLine($"- **Conflicts recorded:** {finalConflicts.Count} (Hidden: {finalConflicts.Count(c => c.IsHidden)})");
    sb.AppendLine();

    sb.AppendLine("### Goals");
    foreach (var g in finalGoals)
        sb.AppendLine($"- `[{g.Id}]` ({g.Level}/{g.Status}): {g.Text}{(string.IsNullOrWhiteSpace(g.CloseReason) ? "" : $" — {g.CloseReason}")}");

    sb.AppendLine();
    sb.AppendLine("### Active Facts");
    foreach (var f in finalFacts)
        sb.AppendLine($"- `[{f.Id}]` ({f.Category}, ch.{f.SourceChapterNumber}, secret={f.IsSecret}): {f.Text}");

    sb.AppendLine();
    sb.AppendLine("### Visible Events");
    foreach (var e in finalEvents)
        sb.AppendLine($"- Cap. {e.SourceChapterNumber} (T{e.SourceTurnNumber}): {e.Text}");

    var reportPath = Path.Combine(resultsDir, "three-chapters-qwen4.md");
    await File.WriteAllTextAsync(reportPath, sb.ToString(), Encoding.UTF8);
    Console.WriteLine($"\nThree-chapter report saved: {reportPath} (elapsed {swTotal.Elapsed:hh\\:mm\\:ss})");
    return 0;
}

sealed record TurnTelemetry(
    int Turn,
    int PromptTokens,
    int CachedTokens,
    double CachePct,
    double TtftMs,
    int CompletionTokens,
    double GenTps,
    int SuggestionsCount,
    int EstimatedTokens);
