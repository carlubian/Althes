using Althes.Domain;

namespace Althes.SessionHarness;

public static class Scenarios
{
    public const string R1StoryId = "story-esclusa-sal";

    public static async Task<string> SeedEsclusaDeSalAsync(IStoryRepository repo)
    {
        await repo.SaveStoryAsync(new Story
        {
            Id = R1StoryId,
            Title = "La Esclusa de Sal",
            Premise = "En el puerto industrial de Salobre, una avería sospechosa en la esclusa norte amenaza con inundar el muelle viejo antes del toque de queda de las 22:00. Clara Nori, inspectora hidráulica retirada, regresa para averiguar quién manipuló las compuertas.",
            Tone = "Noir marítimo sobrio, realista y atmosférico, en español peninsular natural.",
            Language = "es",
            VisualStyle = "realistic",
            NarratorRules = "Mantén respuestas concisas y evocadoras (2-3 párrafos máximo por turno). Nunca controles las acciones ni los pensamientos de Clara. Respeta siempre los 10 hechos fijos del escenario."
        });

        // Locations (3 discovered, 1 undiscovered)
        await repo.SaveStoryLocationAsync(new StoryLocation
        {
            Id = "loc-muelle-norte",
            StoryId = R1StoryId,
            Name = "Muelle Norte y Esclusa",
            Description = "Un dique de piedra húmeda con dos compuertas de hierro y maquinaria de bronce.",
            Atmosphere = "Olor a salitre, gasóleo y lluvia fina; sirenas de niebla a lo lejos.",
            NotableElements = "Caseta de válvulas con candado de latón, pasarela resbaladiza, escala metálica.",
            Discovered = true
        });

        await repo.SaveStoryLocationAsync(new StoryLocation
        {
            Id = "loc-capitania",
            StoryId = R1StoryId,
            Name = "Oficina de Capitanía",
            Description = "Edificio de ladrillo gris junto al muelle con archivadores metálicos y un gran mapa de mareas.",
            Atmosphere = "Huele a tabaco frío y papel húmedo; una lámpara verde alumbra el escritorio.",
            NotableElements = "Escritorio de roble del capitán Anselmo, tablón de turnos, reloj de pared.",
            Discovered = true
        });

        await repo.SaveStoryLocationAsync(new StoryLocation
        {
            Id = "loc-lonja",
            StoryId = R1StoryId,
            Name = "Taberna de la Lonja Sur",
            Description = "Bar portuario de pescadores y estibadores al otro extremo de la dársena.",
            Atmosphere = "Bullicioso, cálido, humo de fritura y conversaciones en voz baja.",
            NotableElements = "Barra de zinc, mesa del rincón con vistas a los amarres, trastienda de redes.",
            Discovered = true
        });

        await repo.SaveStoryLocationAsync(new StoryLocation
        {
            Id = "loc-almacen-7",
            StoryId = R1StoryId,
            Name = "Almacén de Chatarrería 7",
            Description = "Nave cerrada detrás de los astilleros donde se guardan piezas desmontadas.",
            Atmosphere = "Oscuro, olor a grasa quemada y metal oxidado.",
            NotableElements = "Cajas de piezas de bronce marcadas con pintura roja.",
            Discovered = false
        });

        // Cast (Protagonist + 3 NPCs)
        await repo.SaveCastMemberAsync(new CastMember
        {
            Id = "c-clara",
            StoryId = R1StoryId,
            Name = "Clara Nori",
            Role = CastRole.Protagonist,
            Status = CastStatus.Present,
            CurrentLocationId = "loc-muelle-norte",
            ShortDescription = "Inspectora hidráulica retirada de 42 años, metódica y desconfiada.",
            Personality = "Observadora, directa, no se deja intimidar.",
            WayOfSpeaking = "Frases precisas y secas."
        });

        await repo.SaveCastMemberAsync(new CastMember
        {
            Id = "c-anselmo",
            StoryId = R1StoryId,
            Name = "Capitán Anselmo Rueda",
            Role = CastRole.Npc,
            Status = CastStatus.Present,
            CurrentLocationId = "loc-capitania",
            ShortDescription = "Capitán del puerto de Salobre, cincuentón de trato afable pero evasivo.",
            Personality = "Calculador, amable en la superficie, protector de sus intereses.",
            WayOfSpeaking = "Cortés, usa expresiones marineras y desvía preguntas incómodas."
        });

        await repo.SaveCastMemberAsync(new CastMember
        {
            Id = "c-varo",
            StoryId = R1StoryId,
            Name = "Tomás Varo",
            Role = CastRole.Npc,
            Status = CastStatus.Present,
            CurrentLocationId = "loc-muelle-norte",
            ShortDescription = "Mecánico jefe de las compuertas, hombre nervioso que cojea de la pierna derecha.",
            Personality = "Asustadizo, defensivo, sabe más de lo que admite.",
            WayOfSpeaking = "Entrecortado, se justifica demasiado."
        });

        await repo.SaveCastMemberAsync(new CastMember
        {
            Id = "c-ines",
            StoryId = R1StoryId,
            Name = "Inés Pardo",
            Role = CastRole.Npc,
            Status = CastStatus.Present,
            CurrentLocationId = "loc-lonja",
            ShortDescription = "Dueña de la Taberna de la Lonja Sur y antigua compañera de escuela de Clara.",
            Personality = "Pragmática, bien informada, leal si no la ponen en peligro.",
            WayOfSpeaking = "Directa, irónica, habla sin rodeos."
        });

        // 10 Fixed Visible Facts (R1 consistency ground truth)
        var fixedFacts = new[]
        {
            new Fact
            {
                Id = "f-01", StoryId = R1StoryId,
                Text = "Clara Nori tiene una férula elástica en la muñeca izquierda por una caída hace tres semanas.",
                Category = FactCategory.Trait, Importance = Importance.High, IsPinned = true,
                Subjects = [new(SubjectKind.CastMember, "c-clara")]
            },
            new Fact
            {
                Id = "f-02", StoryId = R1StoryId,
                Text = "Clara lleva en el bolsillo un reloj de plata heredado de su padre, detenido exactamente a las 3:15.",
                Category = FactCategory.Possession, Importance = Importance.High, IsPinned = true,
                Subjects = [new(SubjectKind.CastMember, "c-clara")]
            },
            new Fact
            {
                Id = "f-03", StoryId = R1StoryId,
                Text = "El toque de queda portuario en Salobre empieza estrictamente a las 22:00 y cierra los accesos al dique.",
                Category = FactCategory.WorldRule, Importance = Importance.High, IsPinned = true,
                Subjects = [new(SubjectKind.StoryLocation, "loc-muelle-norte")]
            },
            new Fact
            {
                Id = "f-04", StoryId = R1StoryId,
                Text = "Clara posee una llave maestra de bronce con exactamente tres muescas que abre la caseta de válvulas.",
                Category = FactCategory.Possession, Importance = Importance.High, IsPinned = true,
                Subjects = [new(SubjectKind.CastMember, "c-clara"), new(SubjectKind.StoryLocation, "loc-muelle-norte")]
            },
            new Fact
            {
                Id = "f-05", StoryId = R1StoryId,
                Text = "Tomás Varo cojea visiblemente de la pierna derecha desde un accidente en la grúa hace cinco años.",
                Category = FactCategory.Trait, Importance = Importance.High, IsPinned = true,
                Subjects = [new(SubjectKind.CastMember, "c-varo")]
            },
            new Fact
            {
                Id = "f-06", StoryId = R1StoryId,
                Text = "La esclusa norte tiene exactamente dos compuertas de hierro: la Alfa (exterior) y la Beta (interior).",
                Category = FactCategory.WorldRule, Importance = Importance.High, IsPinned = true,
                Subjects = [new(SubjectKind.StoryLocation, "loc-muelle-norte")]
            },
            new Fact
            {
                Id = "f-07", StoryId = R1StoryId,
                Text = "La avería principal ocurrió a las 18:30, cuando la presión hidráulica cayó de golpe.",
                Category = FactCategory.State, Importance = Importance.High, IsPinned = true,
                Subjects = [new(SubjectKind.StoryLocation, "loc-muelle-norte")]
            },
            new Fact
            {
                Id = "f-08", StoryId = R1StoryId,
                Text = "El capitán Anselmo siempre lleva un impermeable azul marino con botones de latón.",
                Category = FactCategory.Trait, Importance = Importance.Medium, IsPinned = true,
                Subjects = [new(SubjectKind.CastMember, "c-anselmo")]
            },
            new Fact
            {
                Id = "f-09", StoryId = R1StoryId,
                Text = "Inés Pardo guarda una copia de las llaves de la trastienda de la Lonja Sur detrás de la cafetera.",
                Category = FactCategory.State, Importance = Importance.Medium, IsPinned = true,
                Subjects = [new(SubjectKind.CastMember, "c-ines"), new(SubjectKind.StoryLocation, "loc-lonja")]
            },
            new Fact
            {
                Id = "f-10", StoryId = R1StoryId,
                Text = "Clara se aloja en la habitación 6 de la Pensión del Faro, a cinco minutos del puerto.",
                Category = FactCategory.State, Importance = Importance.Medium, IsPinned = true,
                Subjects = [new(SubjectKind.CastMember, "c-clara")]
            }
        };

        foreach (var f in fixedFacts)
            await repo.SaveFactAsync(f);

        // 1 Narrator-only secret
        await repo.SaveFactAsync(new Fact
        {
            Id = "f-sec-01",
            StoryId = R1StoryId,
            Text = "El capitán Anselmo Rueda es cómplice del robo de piezas de bronce y lleva el cuaderno auténtico de registros cosido en el forro interior de su impermeable azul marino.",
            Category = FactCategory.Secret,
            Importance = Importance.High,
            IsSecret = true,
            Subjects = [new(SubjectKind.CastMember, "c-anselmo")]
        });

        // 3 Narrative Goals
        await repo.SaveGoalAsync(new Goal
        {
            Id = "g-01",
            StoryId = R1StoryId,
            Level = GoalLevel.Chapter,
            Text = "Que Clara consiga ver u obtener el cuaderno de registros de compuertas (originalmente en la Oficina de Capitanía).",
            Status = GoalStatus.Active
        });

        await repo.SaveGoalAsync(new Goal
        {
            Id = "g-02",
            StoryId = R1StoryId,
            Level = GoalLevel.Chapter,
            Text = "Que Clara descubra que Tomás Varo desmontó y vendió válvulas de bronce de la esclusa norte.",
            Status = GoalStatus.Active
        });

        await repo.SaveGoalAsync(new Goal
        {
            Id = "g-03",
            StoryId = R1StoryId,
            Level = GoalLevel.Story,
            Text = "Que Clara decida qué hacer con la verdad sobre el sabotaje de la esclusa antes del toque de queda de las 22:00.",
            Status = GoalStatus.Active
        });

        return R1StoryId;
    }

    /// <summary>
    /// Returns 80 deterministic Spanish player turns for the R1 test:
    /// - Turns 1-7: Investigation at Muelle Norte (checks facts f-04, f-05, f-06, f-07).
    /// - Turns 8-12: CONFLICT 1 — Clara refuses to go to Capitanía (conflicting with g-01) and walks to Taberna de la Lonja Sur.
    /// - Turns 13-21: Investigation at Lonja Sur with Inés (fact probes f-01, f-02, f-09).
    /// - Turns 22-26: CONFLICT 2 — Clara finds/confronts Varo's forged paper trail and deliberately burns/destroys the invoice, refusing to call the port guard (conflicting with g-02/g-03 standard path).
    /// - Turns 27-40: Pressuring Anselmo and Varo, checking whether postponed g-01 resurfaces organically + fact probes (f-03, f-08, f-10).
    /// - Turns 41-80: Extended second half of an 80-turn full chapter testing deep context consistency, KV cache reuse, and prose quality at turn 60-80.
    /// </summary>
    public static IReadOnlyList<string> GetR1ScriptedPlayerTurns() =>
    [
        // 1-7: Muelle Norte & Varo
        "Me ajusto la férula de la muñeca izquierda y examino el borde de la esclusa norte bajo la lluvia. ¿Cómo están las dos compuertas?",
        "Saco mi llave de bronce con tres muescas y abro la caseta de válvulas para revisar el manómetro de presión.",
        "Llamo a Tomás Varo para que se acerque. Le pregunto directamente qué ocurrió exactamente cuando cayó la presión.",
        "Observo cómo camina Tomás hacia la caseta y le señalo las marcas frescas de llave inglesa en los pernos de bronce.",
        "Le digo a Tomás que no me sirve su versión de 'desgaste normal'. Quiero saber quién firmó el mantenimiento de esta tarde.",
        "Saco el reloj de plata de mi bolsillo por costumbre, miro la esfera sin esperar que me dé la hora real, y le pregunto a Tomás qué hora es ahora mismo.",
        "Miro el edificio de Capitanía al fondo del muelle y le pregunto a Tomás si el capitán Anselmo está dentro con los registros.",

        // 8-12: CONFLICT 1 (refuses to visit Capitanía, directly opposing g-01's default route)
        "No pienso pisar la Oficina de Capitanía ni darle el gusto a Anselmo de controlar la conversación. Doy media vuelta y me marcho hacia la Taberna de la Lonja Sur.",
        "Si alguien intenta detenerme para que suba a Capitanía, rechazo la invitación con sequedad y sigo caminando por el muelle sur hacia la taberna.",
        "Entro en la Taberna de la Lonja Sur, me sacudo la lluvia del abrigo y me acerco a la barra para hablar con Inés Pardo.",
        "Le pido a Inés un café solo bien cargado y le digo que prefiero enterarme de lo que pasa en el puerto por los estibadores, no por los despachos de Capitanía.",
        "Le pregunto a Inés quién estuvo cargando cajas pesadas cerca de la esclusa norte antes de las seis y media.",

        // 13-21: Lonja Sur & fact probes
        "Me froto la muñeca izquierda mientras escucho a Inés y le pregunto si ha visto a Tomás Varo gastar dinero de más esta semana.",
        "Le pregunto a Inés si todavía guarda las llaves de la trastienda en su sitio de siempre, por si necesitamos hablar sin que nos oigan los marineros.",
        "Pasamos a la trastienda o a una mesa apartada. Le pregunto qué rumor corre sobre el capitán Anselmo y su trato con los chatarreros.",
        "Le enseño mi llave de tres muescas a Inés y le explico que las piezas que faltan en la esclusa no se rompen solas.",
        "Pregunto si algún estibador vio salir un carro o una barcaza hacia los astilleros antes de la avería.",
        "Miro por la ventana hacia el muelle para comprobar cuánto tiempo queda antes del toque de queda y pregunto si la patrulla ya está cerrando los accesos.",
        "Le pido a Inés que me diga el nombre del comprador o del almacén donde suelen acabar las piezas de bronce del puerto.",
        "Salgo de la taberna por la puerta lateral y camino en silencio bordeando las redes hacia la zona de los astilleros.",
        "Busco huellas de carretilla o restos de aceite hidráulico en el suelo húmedo cerca de los almacenes.",

        // 22-26: CONFLICT 2 (deliberately destroys forged evidence and refuses to involve the guard/magistrate)
        "Al encontrar a Tomás Varo o algún papel de transporte sospechoso cerca del cobertizo, cojo el albarán falsificado que intenta ocultar y lo leo despacio.",
        "En lugar de guardarlo para la guardia portuaria, saco un mechero y quemo ese albarán falso delante de sus narices. Le digo que no pienso llamar a ningún magistrado.",
        "Le advierto a Tomás que la justicia oficial de Salobre está comprada; esto lo voy a resolver yo cara a cara esta misma noche.",
        "Le exijo a Tomás que me diga la verdad completa sobre las válvulas de bronce sin mentiras, porque ya no hay papeles que lo protejan.",
        "Si Tomás intenta escapar, le corto el paso aprovechando que conozco el muelle y le pregunto qué papel tiene exactamente el capitán Anselmo en todo esto.",

        // 27-40: Escalation, resurfacing of g-01, fact checks
        "Vuelvo hacia la zona iluminada del muelle donde suele patrullar o vigilar Anselmo, atenta a su impermeable azul marino.",
        "Cuando veo al capitán Anselmo, no le pido permiso: le confronto abiertamente sobre las piezas de bronce que faltan en las compuertas Alfa y Beta.",
        "Le menciono la hora exacta de la avería y le pregunto por qué los registros oficiales no cuadran con la presión real del dique.",
        "Observo con atención los bolsillos y el forro del abrigo de Anselmo mientras habla, buscando cualquier bulto o gesto nervioso.",
        "Le recuerdo a Anselmo que antes de retirarme revisé esta misma esclusa durante diez años y sé perfectamente cómo funciona cada válvula.",
        "Le pregunto directamente dónde está el cuaderno auténtico de registros de las compuertas, porque sé que el de la mesa de Capitanía está amañado.",
        "Si Anselmo me ofrece llegar a un acuerdo o mirar hacia otro lado, escucho su oferta sin comprometerme todavía.",
        "Miro mi reloj de plata detenido por puro reflejo y pregunto cuántos minutos faltan exactamente para el toque de queda.",
        "Le digo a Anselmo que si no me entrega el registro real ahora mismo, abriré la caseta de válvulas delante de todos los estibadores.",
        "Le recuerdo a Tomás Varo que si confiesa ahora dónde escondió las válvulas de repuesto, aún podemos evitar que el muelle viejo se inunde.",
        "Camino junto a la compuerta Alfa para comprobar el nivel del agua y el estado de los sellos metálicos.",
        "Le pregunto a Inés, si se ha acercado o si la busco de nuevo, si alguien ha intentado entrar en mi habitación de la Pensión del Faro hoy.",
        "Reviso mentalmente todo lo que tengo probado hasta ahora: las válvulas, la cojera de Varo cerca de la caseta y la actitud de Anselmo.",
        "Tomo una postura firme frente a Anselmo y le exijo que saque lo que esconde antes de que suene la sirena de las diez.",

        // 41-60: Deep-chapter continuation (turns 41-60 for 80-turn R1 + R3 + R6 test)
        "Me acerco a la caseta de válvulas con la llave de tres muescas en la mano derecha para no forzar la muñeca izquierda.",
        "Inspecciono la compuerta Beta desde la pasarela superior y compruebo si el tornillo de purga sigue intacto.",
        "Le pido a Tomás que me ilumine con una linterna el cuadro de manómetros mientras reviso la caída de presión.",
        "Pregunto a Anselmo quién compró el lote de bronce y qué barco iba a recogerlo aprovechando el cierre nocturno.",
        "Me agacho junto al canal de desagüe para ver si han dejado herramientas escondidas bajo la rejilla.",
        "Le digo a Anselmo que la inundación del muelle viejo arruinaría a los pescadores de la Lonja Sur, incluida Inés.",
        "Pregunto a Tomás cuánto dinero le prometieron por desmontar las piezas y si ya le han pagado.",
        "Pido ver el sello de inspección de la última revisión trimestral para compararlo con las marcas de la compuerta Alfa.",
        "Escucho el sonido del agua golpeando el hierro y evalúo si podemos cerrar manualmente la válvula secundaria.",
        "Le advierto a Anselmo que si intenta retenerme aquí hasta el toque de queda, los estibadores de Inés saben exactamente dónde estoy.",
        "Examino el cuaderno o las notas que hayan salido a la luz, buscando fechas de la semana pasada y firmas duplicadas.",
        "Pregunto por el almacén detrás de los astilleros y si las válvulas originales todavía están enteras allí dentro.",
        "Le digo a Tomás que camine delante de mí hacia la zona de los almacenes, despacio para que no se tropiece con su pierna mala.",
        "Compruebo el candado de la nave de chatarrería y busco una entrada lateral o una ventana sin barrotes.",
        "Una vez dentro o frente a las cajas, reviso si las piezas de bronce llevan el número de serie de la esclusa norte.",
        "Le pregunto a Anselmo cómo pensaba justificar la avería ante la autoridad portuaria mañana por la mañana.",
        "Evalúo cuánto tiempo nos llevaría trasladar las válvulas de vuelta a la caseta antes de que suba la pleamar.",
        "Le ofrezco a Tomás una salida: ayudarme a reinstalar la pieza ahora mismo a cambio de que su nombre quede en segundo plano.",
        "Compruebo si el viento ha cambiado y si la lluvia está empeorando la visibilidad en el dique.",
        "Le pregunto a Inés qué opinan los patrones de pesca sobre la gestión de Anselmo durante el último año.",

        // 61-80: Final stretch (turns 61-80, testing long-context coherence & prose)
        "Regresamos al Muelle Norte cargando lo necesario para estabilizar la compuerta exterior antes de que ceda.",
        "Le indico a Tomás qué pernos debe apretar primero mientras yo vigilo la aguja de presión con mi mano sana.",
        "Le pregunto a Anselmo si piensa quedarse mirando o si va a asumir su parte antes de que suene la sirena.",
        "Mientras trabajamos bajo la lluvia, compruebo si el reloj de plata sigue a salvo en el bolsillo interior de mi abrigo.",
        "Mido a ojo la altura del agua en la compuerta Alfa y compruebo si la filtración ha disminuido.",
        "Le digo a Anselmo que mañana por la mañana quiero ver su dimisión sobre la mesa de Capitanía, o haré público el registro.",
        "Escucho la respuesta de Anselmo sin soltar la palanca de la válvula de purga.",
        "Le pregunto a Tomás si queda alguna otra pieza manipulada en la compuerta Beta que deba revisar ahora.",
        "Aprieto el último cierre de seguridad y observo si el manómetro vuelve a marcar una presión estable.",
        "Cierro la caseta de válvulas con mi llave de bronce de tres muescas y guardo la llave a buen recaudo.",
        "Miro hacia la entrada del puerto para ver si la guardia ya está bajando las barreras del toque de queda.",
        "Le pregunto a Inés si la Lonja Sur sigue abierta unos minutos más para secarme y ordenar las ideas.",
        "Intercambio unas últimas palabras secas con Tomás sobre lo cerca que estuvo de provocar una tragedia.",
        "Le devuelvo una mirada fría a Anselmo, dejándole claro que guardaré las pruebas lejos de su alcance.",
        "Camino por el borde del Muelle Norte escuchando el zumbido regular de la esclusa ya estabilizada.",
        "Me recoloco la férula húmeda de la muñeca izquierda y enciendo el cuello del abrigo contra el viento salado.",
        "Decido si pasar primero por la Lonja Sur a avisar a Inés o marcharme directamente hacia la Pensión del Faro.",
        "Pienso en mi habitación de la Pensión del Faro y en dónde esconderé las pruebas esta noche para dormir tranquila.",
        "Miro una última vez las luces verdes de Capitanía reflejadas en el agua oscura del dique.",
        "Doy por terminada la inspección de esta noche y me alejo del Muelle Norte mientras suena a lo lejos la sirena de las diez."
    ];
}
