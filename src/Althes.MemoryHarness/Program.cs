using System.Text;
using Althes.Domain;
using Althes.Inference;
using Althes.Memory;
using Althes.Persistence;

namespace Althes.MemoryHarness;

public static class Program
{
    public static async Task<int> Main(string[] args)
    {
        var opts = ParseArgs(args);

        Console.WriteLine($"Althes Memory Harness");
        Console.WriteLine($"  Chapters dir : {opts.ChaptersDir}");
        Console.WriteLine($"  Range        : {opts.FromChapter}..{opts.ToChapter}");
        Console.WriteLine($"  DB           : {opts.DbPath}");
        Console.WriteLine($"  LLM URL      : {opts.LlmUrl}");
        Console.WriteLine($"  Model        : {opts.Model}");
        Console.WriteLine($"  Thinking     : {opts.EnableThinking}");
        Console.WriteLine($"  Contradict.  : {opts.RunContradictionCheck}");

        var llm = new LlamaCppProvider(opts.LlmUrl);
        if (!await llm.IsHealthyAsync())
        {
            Console.Error.WriteLine($"ERROR: llama.cpp server is not reachable at {opts.LlmUrl}");
            return 2;
        }

        if (opts.FromChapter == 1 && !opts.KeepDb && File.Exists(opts.DbPath))
        {
            File.Delete(opts.DbPath);
            if (File.Exists(opts.DbPath + "-wal")) File.Delete(opts.DbPath + "-wal");
            if (File.Exists(opts.DbPath + "-shm")) File.Delete(opts.DbPath + "-shm");
        }

        var connStr = SqliteDatabaseInitializer.BuildConnectionString(opts.DbPath);
        var init = new SqliteDatabaseInitializer(connStr);
        await init.InitializeAsync();

        var repo = new SqliteStoryRepository(connStr);
        if (await repo.GetStoryAsync(DrownedLedgerSeeder.StoryId) is null)
        {
            Console.WriteLine("Seeding initial state for The Drowned Ledger...");
            await DrownedLedgerSeeder.SeedAsync(repo);
        }

        var pipeline = new ChapterMemoryPipeline(repo, llm);
        var selector = new MemorySelector(repo);
        var reports = new List<ChapterProcessingReport>();

        var qaResults = new List<(int AtChapter, string Question, string Expected, string Answer)>();

        for (int chNum = opts.FromChapter; chNum <= opts.ToChapter; chNum++)
        {
            var filePath = Path.Combine(opts.ChaptersDir, $"chapter-{chNum:D2}.md");
            if (!File.Exists(filePath))
            {
                Console.Error.WriteLine($"ERROR: Chapter file not found: {filePath}");
                return 3;
            }

            var md = await File.ReadAllTextAsync(filePath, Encoding.UTF8);
            var chapterId = $"{DrownedLedgerSeeder.StoryId}-ch-{chNum:D2}";
            var parsed = ChapterMarkdownParser.Parse(md, chapterId, chNum);

            var chapter = new Chapter
            {
                Id = chapterId,
                StoryId = DrownedLedgerSeeder.StoryId,
                Number = parsed.Number,
                Title = parsed.Title,
                Status = ChapterStatus.Open
            };

            Console.Write($"[Ch {chNum:D2}] Processing ({parsed.Turns.Count} turns)... ");
            var report = await pipeline.ProcessChapterAsync(
                DrownedLedgerSeeder.StoryId,
                chapter,
                parsed.Turns,
                opts.Model,
                runSemanticContradictionCheck: opts.RunContradictionCheck,
                autoAcceptValidChanges: true,
                enableThinking: opts.EnableThinking);

            reports.Add(report);
            var validCount = report.Validation.ValidatedChanges.Count(c => c.ValidationStatus == ValidationStatus.Valid);
            var rejCount = report.Validation.ValidatedChanges.Count(c => c.ValidationStatus == ValidationStatus.Rejected);
            var confCount = report.Validation.DetectedConflicts.Count;
            var tok = report.NextChapterMemory.TokenUsage.TotalTokens;

            Console.WriteLine(
                $"done in {report.Extraction.Metrics.TotalDurationMs / 1000.0:F1}s | " +
                $"changes={validCount} ok, {rejCount} rej, {confCount} conflicts (hidden={report.Validation.HiddenConflictCount}) | " +
                $"nextMem={tok} tok");

            var cpQuestions = GetExactCheckpointQuestions(chNum);
            if (cpQuestions.Count > 0)
            {
                Console.WriteLine($"  [Checkpoint Ch {chNum:D2}] Running {cpQuestions.Count} two-fact reasoning questions (from 10K selected memory)...");
                foreach (var (q, expected) in cpQuestions)
                {
                    var ans = await AskTwoFactQuestionAsync(llm, opts.Model, report.NextChapterMemory, q, opts.EnableThinking);
                    qaResults.Add((chNum, q, expected, ans));
                    Console.WriteLine($"    Q: {q}\n    A: {ans}");
                }
            }
        }

        var finalSelection = await selector.SelectForChapterAsync(DrownedLedgerSeeder.StoryId, opts.ToChapter + 1);

        if (!string.IsNullOrWhiteSpace(opts.ReportPath))
        {
            await WriteReportAsync(opts, repo, reports, finalSelection, qaResults);
            Console.WriteLine($"Report written to: {opts.ReportPath}");
        }

        return 0;
    }

    private static List<(string Question, string Expected)> GetExactCheckpointQuestions(int chapterNumber) => chapterNumber switch
    {
        10 =>
        [
            ("¿Puede sonar hoy la campana sumergida?", "No. El agua está en 16 marcas y solo suena por debajo de 14 (F03b, F04a)."),
            ("¿Puede Nadia entrar en la caseta de las compuertas?", "No. Tiene la llave de latón (galería), no la de hierro (caseta de compuertas) (F14b, F15a).")
        ],
        20 =>
        [
            ("¿Puede Nadia ir a pie hasta Viejo Tarrow ahora?", "No. El agua está en 13 marcas y el límite es 12 (F03c, F05a)."),
            ("¿Sabe Nadia quién ordenó las cifras falsas del registro?", "No. Solo sabe que Rell las escribió, no que Krol las ordenó (F06b, F07a).")
        ],
        40 =>
        [
            ("¿Puede Nadia ir a pie hasta Viejo Tarrow ahora?", "Sí. El agua está en 9 marcas y el límite es 12 (F03f, F05a)."),
            ("¿Puede Nadia cruzar el lago en barca ahora?", "No. La Kestrel se hundió y no hay barca operativa (F18b).")
        ],
        _ => []
    };

    private static async Task<string> AskTwoFactQuestionAsync(
        ILlmProvider llm,
        string model,
        MemorySelection memory,
        string question,
        bool enableThinking)
    {
        var sb = new StringBuilder();
        sb.AppendLine("=== SITUACIÓN ACTUAL ===");
        sb.AppendLine(memory.CurrentSituationText);
        sb.AppendLine();
        sb.AppendLine("=== HECHOS VISIBLES (LO QUE SABE LA PROTAGONISTA) ===");
        foreach (var f in memory.VisibleFacts)
            sb.AppendLine($"- [{f.Id}] ({f.Category}) {f.Text}");
        sb.AppendLine();
        sb.AppendLine("=== SECRETOS DEL NARRADOR (LA PROTAGONISTA NO LOS SABE) ===");
        foreach (var f in memory.SecretFacts)
            sb.AppendLine($"- [{f.Id}] [SECRETO] {f.Text}");
        sb.AppendLine();
        sb.AppendLine("=== RESUMEN DEL CAPÍTULO ANTERIOR ===");
        sb.AppendLine(memory.PreviousChapterSummary);
        sb.AppendLine();
        sb.AppendLine("=== HISTORIA HASTA AHORA ===");
        sb.AppendLine(memory.StorySoFarText);

        var resp = await llm.CompleteAsync(new LlmChatRequest
        {
            Model = model,
            Messages =
            [
                new LlmMessage(LlmRole.System, "Responde de forma breve y precisa (máximo 2 frases) usando ÚNICAMENTE la memoria proporcionada. Respeta estrictamente la diferencia entre hechos visibles y secretos que la protagonista aún no sabe."),
                new LlmMessage(LlmRole.User, sb + "\n\nPregunta: " + question)
            ],
            Temperature = 0.0,
            MaxTokens = 256,
            EnableThinking = enableThinking
        });

        return resp.Content.Trim();
    }

    private static async Task WriteReportAsync(
        HarnessOptions opts,
        IStoryRepository repo,
        IReadOnlyList<ChapterProcessingReport> reports,
        MemorySelection finalSelection,
        IReadOnlyList<(int AtChapter, string Question, string Expected, string Answer)> qaResults)
    {
        var dir = Path.GetDirectoryName(opts.ReportPath);
        if (!string.IsNullOrWhiteSpace(dir)) Directory.CreateDirectory(dir);

        var activeFacts = await repo.ListFactsAsync(DrownedLedgerSeeder.StoryId, activeOnly: true);
        var allFacts = await repo.ListFactsAsync(DrownedLedgerSeeder.StoryId, activeOnly: false);
        var replacedFacts = allFacts.Where(f => f.Status != FactStatus.Active).ToList();
        var cast = await repo.ListCastMembersAsync(DrownedLedgerSeeder.StoryId, includeMerged: true);
        var locations = await repo.ListStoryLocationsAsync(DrownedLedgerSeeder.StoryId);
        var goals = await repo.ListGoalsAsync(DrownedLedgerSeeder.StoryId);
        var conflicts = await repo.ListConflictsAsync(DrownedLedgerSeeder.StoryId, includeHidden: true);

        var sb = new StringBuilder();
        sb.AppendLine($"# Althes Memory Harness Report (Ch. {opts.FromChapter}–{opts.ToChapter})");
        sb.AppendLine();
        sb.AppendLine($"- **Date:** {DateTimeOffset.Now:yyyy-MM-dd HH:mm:ss}");
        sb.AppendLine($"- **Model:** `{opts.Model}`");
        sb.AppendLine($"- **Thinking:** `{opts.EnableThinking}`");
        sb.AppendLine($"- **Semantic contradiction check:** `{opts.RunContradictionCheck}`");
        sb.AppendLine($"- **Final memory budget:** `{finalSelection.TokenUsage.TotalTokens} / 10000` tokens " +
                      $"(situation={finalSelection.TokenUsage.CurrentSituationTokens}, goals={finalSelection.TokenUsage.GoalsTokens}, " +
                      $"facts={finalSelection.TokenUsage.FactsTokens}, prev={finalSelection.TokenUsage.PreviousChapterTokens}, " +
                      $"storySoFar={finalSelection.TokenUsage.StorySoFarTokens})");
        sb.AppendLine();

        sb.AppendLine("## Per-chapter summary");
        sb.AppendLine();
        sb.AppendLine("| Ch | Time (s) | Valid | Rejected | Visible Conflicts | Hidden Conflicts | Next Mem (tok) |");
        sb.AppendLine("| ---: | ---: | ---: | ---: | ---: | ---: | ---: |");
        foreach (var r in reports)
        {
            sb.AppendLine($"| {r.ChapterNumber} | {r.Extraction.Metrics.TotalDurationMs / 1000.0:F1} | " +
                          $"{r.Validation.ValidatedChanges.Count(c => c.ValidationStatus == ValidationStatus.Valid)} | " +
                          $"{r.Validation.ValidatedChanges.Count(c => c.ValidationStatus == ValidationStatus.Rejected)} | " +
                          $"{r.Validation.VisibleConflictCount} | {r.Validation.HiddenConflictCount} | " +
                          $"{r.NextChapterMemory.TokenUsage.TotalTokens} |");
        }
        sb.AppendLine();

        sb.AppendLine($"## Active facts ({activeFacts.Count})");
        sb.AppendLine();
        foreach (var f in activeFacts)
        {
            var vis = f.IsSecret ? "[SECRETO]" : "[VISIBLE]";
            sb.AppendLine($"- `{f.Id}` (Ch.{f.SourceChapterNumber} T.{f.SourceTurnNumber}) {vis} `{f.Category}` `{f.Importance}`: {f.Text}");
        }
        sb.AppendLine();

        sb.AppendLine($"## Replaced/retracted facts ({replacedFacts.Count})");
        sb.AppendLine();
        foreach (var f in replacedFacts)
        {
            sb.AppendLine($"- ~~`{f.Id}`~~ -> `{f.ReplacedByFactId}` (Ch.{f.SourceChapterNumber}): {f.Text}");
        }
        sb.AppendLine();

        sb.AppendLine($"## Cast members ({cast.Count})");
        sb.AppendLine();
        foreach (var c in cast)
        {
            var merged = c.MergedIntoCastMemberId is not null ? $" (merged into `{c.MergedIntoCastMemberId}`)" : string.Empty;
            sb.AppendLine($"- `{c.Id}` **{c.Name}** ({c.Role}, {c.Status}){merged}: {c.ShortDescription}");
        }
        sb.AppendLine();

        sb.AppendLine($"## Locations ({locations.Count})");
        sb.AppendLine();
        foreach (var l in locations)
            sb.AppendLine($"- `{l.Id}` **{l.Name}** (discovered={l.Discovered})");
        sb.AppendLine();

        sb.AppendLine($"## Goals ({goals.Count})");
        sb.AppendLine();
        foreach (var g in goals)
            sb.AppendLine($"- `{g.Id}` ({g.Level}, **{g.Status}**): {g.Text}" +
                          (g.PostponedAtChapter.HasValue ? $" [postponed@Ch.{g.PostponedAtChapter}: {g.PostponeReason}]" : string.Empty));
        sb.AppendLine();

        sb.AppendLine($"## Detected conflicts ({conflicts.Count})");
        sb.AppendLine();
        foreach (var cf in conflicts)
            sb.AppendLine($"- `{cf.Id}` (Ch. `{cf.ChapterId}`, hidden={cf.IsHidden}, status={cf.ResolutionStatus}): existing `{cf.ExistingFactId}` vs proposed \"{cf.ProposedText}\" — {cf.ConflictReason}");
        sb.AppendLine();

        if (qaResults.Count > 0)
        {
            sb.AppendLine("## Two-fact reasoning questions (from 10K selected memory)");
            sb.AppendLine();
            foreach (var (atCh, q, exp, ans) in qaResults)
            {
                sb.AppendLine($"- **[After Ch. {atCh}] Q:** {q}");
                sb.AppendLine($"  - **Expected:** {exp}");
                sb.AppendLine($"  - **Model answer:** {ans}");
            }
            sb.AppendLine();
        }

        await File.WriteAllTextAsync(opts.ReportPath!, sb.ToString(), Encoding.UTF8);
    }

    private sealed record HarnessOptions(
        string ChaptersDir,
        int FromChapter,
        int ToChapter,
        string DbPath,
        string LlmUrl,
        string Model,
        string? ReportPath,
        bool KeepDb,
        bool RunContradictionCheck,
        bool EnableThinking);

    private static HarnessOptions ParseArgs(string[] args)
    {
        string chaptersDir = @"C:\Users\carlu\OneDrive\Archivos\_obsidian\Olyssia\TECH\DEVL\000047 Althes\referencia\memory-test-chapters";
        int from = 1;
        int to = 10;
        string db = @"D:\Git\Althes\benchmarks\results\memory-run.db";
        string url = "http://127.0.0.1:8080";
        string model = "gemma-4-26b-a4b";
        string? report = @"D:\Git\Althes\benchmarks\results\memory-report.md";
        bool keepDb = false;
        bool checkContradictions = true;
        bool thinking = false;

        for (int i = 0; i < args.Length; i++)
        {
            switch (args[i])
            {
                case "--chapters-dir" when i + 1 < args.Length: chaptersDir = args[++i]; break;
                case "--from" when i + 1 < args.Length: from = int.Parse(args[++i]); break;
                case "--to" when i + 1 < args.Length: to = int.Parse(args[++i]); break;
                case "--db" when i + 1 < args.Length: db = args[++i]; break;
                case "--url" when i + 1 < args.Length: url = args[++i]; break;
                case "--model" when i + 1 < args.Length: model = args[++i]; break;
                case "--report" when i + 1 < args.Length: report = args[++i]; break;
                case "--keep-db": keepDb = true; break;
                case "--no-contradiction-check": checkContradictions = false; break;
                case "--thinking": thinking = true; break;
            }
        }

        return new HarnessOptions(chaptersDir, from, to, db, url, model, report, keepDb, checkContradictions, thinking);
    }
}
