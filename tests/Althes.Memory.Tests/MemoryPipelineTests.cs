using System.Text.Json;
using Althes.Domain;
using Althes.Memory;
using Althes.Persistence;

namespace Althes.Memory.Tests;

public sealed class MemoryPipelineTests : IDisposable
{
    private static readonly JsonSerializerOptions JsonOpts = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
    private readonly string _dbPath;
    private readonly string _connStr;

    public MemoryPipelineTests()
    {
        _dbPath = Path.Combine(Path.GetTempPath(), $"althes-test-{Guid.NewGuid():N}.db");
        _connStr = SqliteDatabaseInitializer.BuildConnectionString(_dbPath);
    }

    public void Dispose()
    {
        Microsoft.Data.Sqlite.SqliteConnection.ClearAllPools();
        try { if (File.Exists(_dbPath)) File.Delete(_dbPath); } catch { }
        try { if (File.Exists(_dbPath + "-wal")) File.Delete(_dbPath + "-wal"); } catch { }
        try { if (File.Exists(_dbPath + "-shm")) File.Delete(_dbPath + "-shm"); } catch { }
    }

    private async Task<SqliteStoryRepository> CreateInitializedRepoAsync()
    {
        var init = new SqliteDatabaseInitializer(_connStr);
        await init.InitializeAsync();
        return new SqliteStoryRepository(_connStr);
    }

    [Fact]
    public async Task Migrations_And_M2Hooks_WorkCleanly()
    {
        var repo = await CreateInitializedRepoAsync();
        // Idempotent re-run
        await new SqliteDatabaseInitializer(_connStr).InitializeAsync();

        var c = new Character { Id = "c1", Name = "Nadia", IsProtagonist = true, PhysicalAppearance = "Short black hair" };
        await repo.SaveCharacterAsync(c);

        var portraitPath = ImagePathConvention.GetPortraitRelativePath("c1", "p1");
        Assert.Equal("images/portraits/c1/p1.png", portraitPath);

        await repo.SavePortraitAsync(new Portrait { Id = "p1", CharacterId = "c1", VisualStyle = "Realistic", FilePath = portraitPath, IsPrimary = true });
        var portraits = await repo.ListPortraitsAsync("c1");
        Assert.Single(portraits);
        Assert.Equal(portraitPath, portraits[0].FilePath);

        await repo.SaveStoryAsync(new Story { Id = "s1", Title = "Test", VisualStyle = "Realistic" });
        await repo.SaveChapterAsync(new Chapter { Id = "ch1", StoryId = "s1", Number = 1, Title = "Ch 1" });
        await repo.SaveTurnAsync(new Turn { Id = "t1", ChapterId = "ch1", TurnNumber = 1, PlayerText = "Hi", NarratorText = "Hello" });

        var imgPath = ImagePathConvention.GetSceneImageRelativePath("s1", 1, "img1");
        Assert.Equal("images/stories/s1/chapters/001/img1.png", imgPath);
        await repo.SaveImageAsync(new StoryImage { Id = "img1", StoryId = "s1", TurnId = "t1", FilePath = imgPath, Status = ImageStatus.Pending });
        Assert.Single(await repo.ListImagesAsync("s1"));
    }

    [Fact]
    public async Task ApplyChapterChanges_And_ReopenLatestChapter_RestoresExactState()
    {
        var repo = await CreateInitializedRepoAsync();
        await repo.SaveStoryAsync(new Story { Id = "s1", Title = "Dam" });
        await repo.SaveCastMemberAsync(new CastMember { Id = "nadia", StoryId = "s1", Name = "Nadia", Role = CastRole.Protagonist, Status = CastStatus.Present });
        await repo.SaveCastMemberAsync(new CastMember { Id = "joss", StoryId = "s1", Name = "Joss", Role = CastRole.Npc, Status = CastStatus.Present });
        await repo.SaveCastMemberAsync(new CastMember { Id = "vey", StoryId = "s1", Name = "Lucan Vey", Role = CastRole.Npc, Status = CastStatus.Absent });

        await repo.SaveFactAsync(new Fact
        {
            Id = "f-water-19",
            StoryId = "s1",
            Text = "Water level is 19 marks",
            Category = FactCategory.State,
            Importance = Importance.High,
            Subjects = [new FactSubject(SubjectKind.CastMember, "joss")]
        });

        await repo.SaveChapterAsync(new Chapter { Id = "ch1", StoryId = "s1", Number = 1, Title = "Ch 1", Status = ChapterStatus.Open });

        var changes = new List<ProposedChange>
        {
            new()
            {
                Id = "chg1",
                ChapterId = "ch1",
                SourceTurnNumber = 2,
                ChangeType = ProposedChangeType.ReplaceFact,
                PayloadJson = JsonSerializer.Serialize(new ReplaceFactPayload
                {
                    TargetFactId = "f-water-19",
                    NewText = "Water level is 16 marks",
                    Category = FactCategory.State,
                    Importance = Importance.High,
                    ExplicitId = "f-water-16",
                    Subjects = [new FactSubject(SubjectKind.CastMember, "joss")]
                }, JsonOpts),
                ReviewStatus = ReviewStatus.Accepted
            },
            new()
            {
                Id = "chg2",
                ChapterId = "ch1",
                SourceTurnNumber = 3,
                ChangeType = ProposedChangeType.MergeCharacters,
                PayloadJson = JsonSerializer.Serialize(new MergeCharactersPayload
                {
                    SourceCastMemberId = "joss",
                    TargetCastMemberId = "vey",
                    Reason = "Joss is Lucan Vey"
                }, JsonOpts),
                ReviewStatus = ReviewStatus.Accepted
            }
        };

        await repo.ApplyChapterChangesAsync("s1", "ch1", "Water dropped and Joss revealed as Vey.", changes, []);

        var activeAfter = await repo.ListFactsAsync("s1", activeOnly: true);
        Assert.Single(activeAfter);
        Assert.Equal("f-water-16", activeAfter[0].Id);
        // Fact subject was reassigned from joss -> vey
        Assert.Contains(activeAfter[0].Subjects, s => s.Kind == SubjectKind.CastMember && s.SubjectId == "vey");
        var activeCast = await repo.ListCastMembersAsync("s1", includeMerged: false);
        Assert.DoesNotContain(activeCast, c => c.Id == "joss");

        // Now reopen latest chapter: must restore f-water-19 as Active and unmerge joss!
        await repo.ReopenLatestChapterAsync("s1");

        var activeRestored = await repo.ListFactsAsync("s1", activeOnly: true);
        Assert.Single(activeRestored);
        Assert.Equal("f-water-19", activeRestored[0].Id);
        Assert.Contains(activeRestored[0].Subjects, s => s.Kind == SubjectKind.CastMember && s.SubjectId == "joss");

        var castRestored = await repo.ListCastMembersAsync("s1", includeMerged: false);
        Assert.Contains(castRestored, c => c.Id == "joss");
        var ch1 = await repo.GetChapterAsync("ch1");
        Assert.Equal(ChapterStatus.Open, ch1!.Status);
    }

    [Fact]
    public void Validator_RejectsInvalidReferences_And_ProtectsSecretsFromClaims()
    {
        var validator = new ChangeValidator();
        var secretFact = new Fact
        {
            Id = "F08a",
            StoryId = "s1",
            Text = "Lucan Vey is alive as Joss",
            Category = FactCategory.Secret,
            IsSecret = true
        };

        var proposed = new List<ProposedChange>
        {
            // Invalid turn number
            new()
            {
                Id = "c1",
                ChapterId = "ch10",
                SourceTurnNumber = 99,
                ChangeType = ProposedChangeType.AddFact,
                PayloadJson = JsonSerializer.Serialize(new AddFactPayload { Text = "Bad turn" }, JsonOpts)
            },
            // Missing target fact
            new()
            {
                Id = "c2",
                ChapterId = "ch10",
                SourceTurnNumber = 2,
                ChangeType = ProposedChangeType.ReplaceFact,
                PayloadJson = JsonSerializer.Serialize(new ReplaceFactPayload { TargetFactId = "missing", NewText = "Nope" }, JsonOpts)
            },
            // Visible claim attempting to replace a narrator secret
            new()
            {
                Id = "c3",
                ChapterId = "ch10",
                SourceTurnNumber = 3,
                ChangeType = ProposedChangeType.ReplaceFact,
                PayloadJson = JsonSerializer.Serialize(new ReplaceFactPayload
                {
                    TargetFactId = "F08a",
                    NewText = "Odile says Lucan Vey drowned",
                    Category = FactCategory.Claim,
                    IsSecret = false
                }, JsonOpts)
            }
        };

        var result = validator.ValidateDeterministic("s1", "ch10", 8, proposed, [], [], [], [secretFact]);
        Assert.Equal(ValidationStatus.Rejected, result.ValidatedChanges[0].ValidationStatus);
        Assert.Equal(ValidationStatus.Rejected, result.ValidatedChanges[1].ValidationStatus);
        Assert.Equal(ValidationStatus.Conflict, result.ValidatedChanges[2].ValidationStatus);
        Assert.Equal(1, result.HiddenConflictCount);
        Assert.Equal(0, result.VisibleConflictCount);
    }

    [Fact]
    public async Task MemorySelector_Respects10KBudget_SeparatesSecrets_And_ResurfacesPostponedGoals()
    {
        var repo = await CreateInitializedRepoAsync();
        await repo.SaveStoryAsync(new Story { Id = "s1", Title = "Dam" });
        await repo.SaveCastMemberAsync(new CastMember { Id = "nadia", StoryId = "s1", Name = "Nadia", Role = CastRole.Protagonist, Status = CastStatus.Present });
        await repo.SaveGoalAsync(new Goal
        {
            Id = "G2",
            StoryId = "s1",
            Level = GoalLevel.Story,
            Text = "Find what happened to Vey",
            Status = GoalStatus.Postponed,
            PostponedAtChapter = 11,
            PostponeReason = "Player followed Krol",
            ResumeHint = "Bring up Vey when the bell rings"
        });

        await repo.SaveFactAsync(new Fact
        {
            Id = "F-pin",
            StoryId = "s1",
            Text = "Pinned crucial fact about Nadia",
            IsPinned = true,
            IsSecret = false,
            Importance = Importance.Low
        });
        await repo.SaveFactAsync(new Fact
        {
            Id = "F-sec",
            StoryId = "s1",
            Text = "Secret fact for narrator only",
            IsSecret = true,
            Importance = Importance.High,
            Subjects = [new FactSubject(SubjectKind.CastMember, "nadia")]
        });

        // Add many events to verify StorySoFar budget cap
        for (int i = 1; i <= 100; i++)
        {
            await repo.SaveEventAsync(new StoryEvent
            {
                Id = $"e-{i:D3}",
                StoryId = "s1",
                Text = $"Event {i}: something notable happened near the Tarrow dam inspection gallery and village road.",
                Importance = i % 5 == 0 ? Importance.High : Importance.Low,
                IsSecret = false,
                SourceChapterNumber = (i % 40) + 1,
                SourceTurnNumber = 1
            });
        }

        var selector = new MemorySelector(repo);
        var budget = new MemoryBudget();
        var selection = await selector.SelectForChapterAsync("s1", targetChapterNumber: 13, budget: budget);

        Assert.True(selection.TokenUsage.TotalTokens <= budget.TotalTokens);
        Assert.True(selection.TokenUsage.StorySoFarTokens <= budget.StorySoFarTokens);
        Assert.Contains(selection.VisibleFacts, f => f.Id == "F-pin");
        Assert.DoesNotContain(selection.VisibleFacts, f => f.IsSecret);
        Assert.Contains(selection.SecretFacts, f => f.Id == "F-sec");
        Assert.Contains(selection.PrivateGoals, g => g.Goal.Id == "G2" && g.RequiresResurfacing);
    }

    [Fact]
    public void ChapterMarkdownParser_ParsesTurnsCleanly()
    {
        const string sample = """
            ---
            chapter: 1
            language: es
            ---

            # Capítulo 1

            ## Turno 1

            **Jugador:** Hola.

            **Narrador:** Buenas tardes.

            ## Turno 2

            **Jugador:** ¿Qué tal?

            **Narrador:** Todo tranquilo.
            """;

        var parsed = ChapterMarkdownParser.Parse(sample, "ch-01");
        Assert.Equal(1, parsed.Number);
        Assert.Equal("Capítulo 1", parsed.Title);
        Assert.Equal(2, parsed.Turns.Count);
        Assert.Equal("Hola.", parsed.Turns[0].PlayerText);
        Assert.Equal("Buenas tardes.", parsed.Turns[0].NarratorText);
    }

    [Fact]
    public void ChangeValidator_DeduplicatesIntroduceLocation_AgainstExistingStoryLocations()
    {
        var validator = new ChangeValidator();
        var existingLocations = new List<StoryLocation>
        {
            new()
            {
                Id = "sloc-acad",
                StoryId = "s-1",
                Name = "Academia de Las Banderas",
                Description = "Universidad militar.",
                Discovered = false
            },
            new()
            {
                Id = "sloc-titan",
                StoryId = "s-1",
                Name = "Titán",
                Description = "Satélite de Saturno.",
                Discovered = true
            }
        };

        var proposed = new List<ProposedChange>
        {
            new()
            {
                Id = "chg-1",
                ChapterId = "ch-1",
                SourceTurnNumber = 1,
                ChangeType = ProposedChangeType.IntroduceLocation,
                PayloadJson = """{"name":"academia de las banderas","description":"Versión inventada"}"""
            },
            new()
            {
                Id = "chg-2",
                ChapterId = "ch-1",
                SourceTurnNumber = 2,
                ChangeType = ProposedChangeType.IntroduceLocation,
                PayloadJson = """{"name":"Titan","description":"Duplicado sin tilde"}"""
            },
            new()
            {
                Id = "chg-3",
                ChapterId = "ch-1",
                SourceTurnNumber = 3,
                ChangeType = ProposedChangeType.IntroduceLocation,
                PayloadJson = """{"name":"Módulo E","description":"Zona de alojamiento"}"""
            }
        };

        var result = validator.ValidateDeterministic("s-1", "ch-1", 5, proposed, [], existingLocations, [], []);

        // Undiscovered existing location -> auto-converted to DiscoverLocation
        Assert.Equal(ProposedChangeType.DiscoverLocation, result.ValidatedChanges[0].ChangeType);
        Assert.Equal(ValidationStatus.Valid, result.ValidatedChanges[0].ValidationStatus);
        Assert.Contains("sloc-acad", result.ValidatedChanges[0].PayloadJson);

        // Already discovered existing location (even without accent) -> rejected as duplicate
        Assert.Equal(ValidationStatus.Rejected, result.ValidatedChanges[1].ValidationStatus);

        // Truly new location -> kept as valid IntroduceLocation
        Assert.Equal(ProposedChangeType.IntroduceLocation, result.ValidatedChanges[2].ChangeType);
        Assert.Equal(ValidationStatus.Valid, result.ValidatedChanges[2].ValidationStatus);
    }

    [Fact]
    public void ChangeValidator_DeduplicatesIntroduceCharacter_AgainstExistingCast()
    {
        var validator = new ChangeValidator();
        var existingCast = new List<CastMember>
        {
            new()
            {
                Id = "cast-ana",
                StoryId = "s-1",
                Name = "Ana Miranda",
                Role = CastRole.Npc,
                Status = CastStatus.NotIntroduced,
                ShortDescription = "Cadete de primer año de la Luna."
            },
            new()
            {
                Id = "cast-marta",
                StoryId = "s-1",
                Name = "Marta Apellániz",
                Role = CastRole.Npc,
                Status = CastStatus.Present,
                ShortDescription = "Cadete becaria de Io."
            }
        };

        var proposed = new List<ProposedChange>
        {
            new()
            {
                Id = "chg-1",
                ChapterId = "ch-1",
                SourceTurnNumber = 1,
                ChangeType = ProposedChangeType.IntroduceCharacter,
                PayloadJson = """{"name":"ana miranda","shortDescription":"Versión inventada","status":1}"""
            },
            new()
            {
                Id = "chg-2",
                ChapterId = "ch-1",
                SourceTurnNumber = 2,
                ChangeType = ProposedChangeType.IntroduceCharacter,
                PayloadJson = """{"name":"Marta Apellaniz","shortDescription":"Duplicado sin tilde","status":1}"""
            },
            new()
            {
                Id = "chg-3",
                ChapterId = "ch-1",
                SourceTurnNumber = 3,
                ChangeType = ProposedChangeType.IntroduceCharacter,
                PayloadJson = """{"name":"Nayara","shortDescription":"Cadete de Ceres","status":1}"""
            }
        };

        var result = validator.ValidateDeterministic("s-1", "ch-1", 5, proposed, existingCast, [], [], []);

        // NotIntroduced existing cast member -> auto-converted to UpdateCastStatus(Present)
        Assert.Equal(ProposedChangeType.UpdateCastStatus, result.ValidatedChanges[0].ChangeType);
        Assert.Equal(ValidationStatus.Valid, result.ValidatedChanges[0].ValidationStatus);
        Assert.Contains("cast-ana", result.ValidatedChanges[0].PayloadJson);

        // Already Present cast member (even without accent) -> rejected as duplicate
        Assert.Equal(ValidationStatus.Rejected, result.ValidatedChanges[1].ValidationStatus);

        // Truly new NPC -> kept as valid IntroduceCharacter
        Assert.Equal(ProposedChangeType.IntroduceCharacter, result.ValidatedChanges[2].ChangeType);
        Assert.Equal(ValidationStatus.Valid, result.ValidatedChanges[2].ValidationStatus);
    }
}
