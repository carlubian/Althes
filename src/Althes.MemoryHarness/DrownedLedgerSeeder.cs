using Althes.Domain;

namespace Althes.MemoryHarness;

public static class DrownedLedgerSeeder
{
    public const string StoryId = "drowned-ledger";

    public static async Task SeedAsync(IStoryRepository repo, CancellationToken ct = default)
    {
        // Library characters
        var characters = new[]
        {
            new Character
            {
                Id = "char-nadia",
                Name = "Nadia Ferrer",
                IsProtagonist = true,
                ShortDescription = "Inspectora de presas de 38 años",
                Personality = "Metódica por oficio",
                PhysicalAppearance = "Pelo corto negro, ojos grises, abrigo largo marrón",
                Tags = ["protagonist", "inspector"]
            },
            new Character
            {
                Id = "char-rell",
                Name = "Tomas Rell",
                IsProtagonist = false,
                ShortDescription = "Guarda de la presa de 61 años",
                Personality = "Orgulloso y avergonzado",
                WayOfSpeaking = "Frases cortas, evita preguntas hablando del trabajo",
                PhysicalAppearance = "Alto, encorvado, barba blanca, chaqueta de hule",
                Tags = ["dam-keeper"]
            },
            new Character
            {
                Id = "char-odile",
                Name = "Odile Marsh",
                IsProtagonist = false,
                ShortDescription = "Dueña de la posada La Garza, 47 años",
                Personality = "Cálida y observadora",
                WayOfSpeaking = "Habla mucho, salvo de lo que importa",
                PhysicalAppearance = "Cara redonda, pelo rojo en trenza, delantal verde",
                Tags = ["innkeeper"]
            },
            new Character
            {
                Id = "char-krol",
                Name = "Bastian Krol",
                IsProtagonist = false,
                ShortDescription = "Agente de la compañía de la presa, 44 años",
                Personality = "Educado, paciente, amenazante sin levantar la voz",
                PhysicalAppearance = "Delgado, pelo rubio peinado hacia atrás, traje oscuro, bastón con puño de plata",
                Tags = ["company-agent"]
            }
        };
        foreach (var c in characters)
            await repo.SaveCharacterAsync(c, ct);

        // Library locations
        var locations = new[]
        {
            new Location
            {
                Id = "lib-tarrow-dam",
                Name = "Presa de Tarrow",
                Description = "Presa de piedra con galería de inspección interior, caseta de las compuertas y casa del guarda al lado."
            },
            new Location
            {
                Id = "lib-the-heron",
                Name = "La Garza",
                Description = "Posada junto al lago con seis habitaciones, sótano y ventana en la buhardilla visible desde la presa."
            },
            new Location
            {
                Id = "lib-old-tarrow",
                Name = "Viejo Tarrow",
                Description = "El pueblo inundado. Su torre de iglesia y campana son lo primero que asoma."
            }
        };
        foreach (var l in locations)
            await repo.SaveLocationAsync(l, ct);

        // Story
        await repo.SaveStoryAsync(new Story
        {
            Id = StoryId,
            Title = "El Registro Ahogado (The Drowned Ledger)",
            Premise = "Hace treinta años se inundó un valle para construir la presa de Tarrow. Una sequía está bajando el embalse y el pueblo sumergido empieza a asomar. Nadia Ferrer, inspectora de presas, llega para firmar un certificado rutinario de seguridad. Las cifras del registro son demasiado perfectas, el último ingeniero que las cuestionó desapareció hace once años y se acercan las tormentas de otoño.",
            Tone = "Misterio pausado, contenido, con peligro creciente",
            Language = "es",
            VisualStyle = "Realistic, muted autumn colours",
            NarratorRules = "Sin magia. El narrador nunca decide por Nadia."
        }, ct);

        // Story locations (independent copies)
        await repo.SaveStoryLocationAsync(new StoryLocation
        {
            Id = "loc-tarrow-dam",
            StoryId = StoryId,
            SourceLocationId = "lib-tarrow-dam",
            Name = "Presa de Tarrow",
            Description = locations[0].Description,
            Discovered = true
        }, ct);
        await repo.SaveStoryLocationAsync(new StoryLocation
        {
            Id = "loc-the-heron",
            StoryId = StoryId,
            SourceLocationId = "lib-the-heron",
            Name = "La Garza",
            Description = locations[1].Description,
            Discovered = true
        }, ct);
        await repo.SaveStoryLocationAsync(new StoryLocation
        {
            Id = "loc-old-tarrow",
            StoryId = StoryId,
            SourceLocationId = "lib-old-tarrow",
            Name = "Viejo Tarrow",
            Description = locations[2].Description,
            Discovered = false
        }, ct);

        // Cast members (independent copies)
        await repo.SaveCastMemberAsync(new CastMember
        {
            Id = "cast-nadia",
            StoryId = StoryId,
            SourceCharacterId = "char-nadia",
            Name = "Nadia Ferrer",
            Role = CastRole.Protagonist,
            Status = CastStatus.Present,
            CurrentLocationId = "loc-tarrow-dam",
            ShortDescription = characters[0].ShortDescription,
            Personality = characters[0].Personality,
            PhysicalAppearance = characters[0].PhysicalAppearance
        }, ct);
        await repo.SaveCastMemberAsync(new CastMember
        {
            Id = "cast-rell",
            StoryId = StoryId,
            SourceCharacterId = "char-rell",
            Name = "Tomas Rell",
            Role = CastRole.Npc,
            Status = CastStatus.Present,
            CurrentLocationId = "loc-tarrow-dam",
            ShortDescription = characters[1].ShortDescription,
            Personality = characters[1].Personality,
            WayOfSpeaking = characters[1].WayOfSpeaking,
            PhysicalAppearance = characters[1].PhysicalAppearance
        }, ct);
        await repo.SaveCastMemberAsync(new CastMember
        {
            Id = "cast-odile",
            StoryId = StoryId,
            SourceCharacterId = "char-odile",
            Name = "Odile Marsh",
            Role = CastRole.Npc,
            Status = CastStatus.Present,
            CurrentLocationId = "loc-the-heron",
            ShortDescription = characters[2].ShortDescription,
            Personality = characters[2].Personality,
            WayOfSpeaking = characters[2].WayOfSpeaking,
            PhysicalAppearance = characters[2].PhysicalAppearance
        }, ct);
        await repo.SaveCastMemberAsync(new CastMember
        {
            Id = "cast-krol",
            StoryId = StoryId,
            SourceCharacterId = "char-krol",
            Name = "Bastian Krol",
            Role = CastRole.Npc,
            Status = CastStatus.Present,
            CurrentLocationId = "loc-tarrow-dam",
            ShortDescription = characters[3].ShortDescription,
            Personality = characters[3].Personality,
            PhysicalAppearance = characters[3].PhysicalAppearance
        }, ct);

        // Initial 3 story goals
        await repo.SaveGoalAsync(new Goal
        {
            Id = "G1",
            StoryId = StoryId,
            Level = GoalLevel.Story,
            Text = "Nadia descubre quién falsificó el registro y quién lo ordenó.",
            Status = GoalStatus.Active
        }, ct);
        await repo.SaveGoalAsync(new Goal
        {
            Id = "G2",
            StoryId = StoryId,
            Level = GoalLevel.Story,
            Text = "Nadia descubre qué ocurrió con Lucan Vey.",
            Status = GoalStatus.Pending
        }, ct);
        await repo.SaveGoalAsync(new Goal
        {
            Id = "G3",
            StoryId = StoryId,
            Level = GoalLevel.Story,
            Text = "Nadia decide si abrir las compuertas, lo que salva la presa pero inunda los campos bajos.",
            Status = GoalStatus.Pending
        }, ct);

        // Initial 7 facts (Chapter 0)
        var initialFacts = new[]
        {
            new Fact
            {
                Id = "F01a",
                StoryId = StoryId,
                Text = "Nadia no sabe nadar.",
                Category = FactCategory.Trait,
                Importance = Importance.High,
                IsSecret = false,
                SourceChapterNumber = 0,
                SourceTurnNumber = 0,
                Subjects = [new FactSubject(SubjectKind.CastMember, "cast-nadia")]
            },
            new Fact
            {
                Id = "F02a",
                StoryId = StoryId,
                Text = "Nadia lleva el reloj de bolsillo de su difunto padre, detenido a las 4:10.",
                Category = FactCategory.Possession,
                Importance = Importance.Medium,
                IsSecret = false,
                SourceChapterNumber = 0,
                SourceTurnNumber = 0,
                Subjects = [new FactSubject(SubjectKind.CastMember, "cast-nadia")]
            },
            new Fact
            {
                Id = "F03a",
                StoryId = StoryId,
                Text = "El nivel del agua del embalse de Tarrow es de 19 marcas.",
                Category = FactCategory.State,
                Importance = Importance.High,
                IsSecret = false,
                SourceChapterNumber = 0,
                SourceTurnNumber = 0,
                Subjects = [new FactSubject(SubjectKind.StoryLocation, "loc-tarrow-dam")]
            },
            new Fact
            {
                Id = "F06a",
                StoryId = StoryId,
                Text = "Rell ha falsificado el registro de la presa durante once años.",
                Category = FactCategory.Secret,
                Importance = Importance.High,
                IsSecret = true,
                SourceChapterNumber = 0,
                SourceTurnNumber = 0,
                Subjects = [new FactSubject(SubjectKind.CastMember, "cast-rell"), new FactSubject(SubjectKind.Goal, "G1")]
            },
            new Fact
            {
                Id = "F07a",
                StoryId = StoryId,
                Text = "Krol ordenó las cifras falsas usando una deuda que Rell tiene con él.",
                Category = FactCategory.Secret,
                Importance = Importance.High,
                IsSecret = true,
                SourceChapterNumber = 0,
                SourceTurnNumber = 0,
                Subjects = [new FactSubject(SubjectKind.CastMember, "cast-krol"), new FactSubject(SubjectKind.CastMember, "cast-rell"), new FactSubject(SubjectKind.Goal, "G1")]
            },
            new Fact
            {
                Id = "F08a",
                StoryId = StoryId,
                Text = "Lucan Vey está vivo y vive cerca de La Garza bajo el nombre de Joss, el apicultor.",
                Category = FactCategory.Secret,
                Importance = Importance.High,
                IsSecret = true,
                SourceChapterNumber = 0,
                SourceTurnNumber = 0,
                Subjects = [new FactSubject(SubjectKind.Goal, "G2"), new FactSubject(SubjectKind.StoryLocation, "loc-the-heron")]
            },
            new Fact
            {
                Id = "F09a",
                StoryId = StoryId,
                Text = "Odile Marsh es la hermana de Lucan Vey.",
                Category = FactCategory.Secret,
                Importance = Importance.High,
                IsSecret = true,
                SourceChapterNumber = 0,
                SourceTurnNumber = 0,
                Subjects = [new FactSubject(SubjectKind.CastMember, "cast-odile"), new FactSubject(SubjectKind.Goal, "G2")]
            }
        };

        foreach (var f in initialFacts)
            await repo.SaveFactAsync(f, ct);
    }
}
