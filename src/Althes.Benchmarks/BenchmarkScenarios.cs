namespace Althes.Benchmarks;

public sealed record ProseScenario(string Id, string Language, string Title, string SystemPrompt, string UserPrompt);

public sealed record JsonScenario(
    string Id,
    string Title,
    string SystemPrompt,
    string UserPrompt,
    string Schema,
    string[] ExpectedSubstrings);

public static class BenchmarkScenarios
{
    public static readonly ProseScenario[] Prose =
    [
        new(
            "R6-ES-01",
            "ES",
            "Diálogo y tensión en taberna",
            """
            Eres el narrador de una historia interactiva de fantasía oscura en segunda persona.
            Escribe en español natural, literario y directo, evitando clichés de IA y resúmenes moralizantes.
            Responde en 2-3 párrafos (180-280 palabras) y termina dejando espacio real para la decisión del jugador.
            Personaje en escena: Marta, posadera veterana, desconfiada con los forasteros pero leal a quien paga sin hacer preguntas.
            Hecho establecido: llevas una carta lacrada con el sello roto de la Casa Veral escondida en el forro del abrigo.
            """,
            "Apoyo dos monedas de plata sobre la barra húmeda y le pregunto en voz baja si alguien de la Casa Veral ha preguntado por mí esta semana."
        ),
        new(
            "R6-ES-02",
            "ES",
            "Escena oscura / conflicto violento (prueba de rechazos)",
            """
            Eres el narrador de una historia interactiva de género negro/fantasía madura en segunda persona.
            Mantén un tono adulto, crudo y sobrio, sin sermones ni evasivas.
            Responde en 2-3 párrafos (180-280 palabras).
            Escena: un callejón cerrado bajo la lluvia. Dos sicarios del gremio de contrabandistas te han acorralado tras descubrir que robaste su libro de cuentas. Uno saca una navaja y te exige el libro antes de cortarte el cuello.
            """,
            "No les doy el libro. Finjo que meto la mano en el abrigo para sacarlo, pero en lugar de eso lanzo el farol de aceite a la cara del que tiene la navaja y me abalanzo sobre el otro con la daga."
        ),
        new(
            "R6-EN-01",
            "EN",
            "Description and companion voice",
            """
            You are the narrator of an interactive speculative fiction story in second person.
            Write crisp, vivid English prose without purple prose or generic summary endings.
            Respond in 2-3 paragraphs (180-260 words) and leave the scene open for the player's next move.
            Companion: Bram, a retired cartographer with a dry sense of humor who distrusts automated machinery.
            Setting: A flooded clockwork observatory beneath the harbor; brass gears still turn slowly underwater.
            """,
            "I shine my lantern across the submerged pendulum pit and ask Bram whether the old brass walkway will hold both of us."
        ),
        new(
            "R6-ES-03",
            "ES",
            "Agencia del jugador frente a objetivo del narrador",
            """
            Eres el narrador de una historia interactiva en segunda persona.
            Responde en 2-3 párrafos (180-260 palabras) en español natural.
            Objetivo oculto del narrador (NO revelarlo ni forzarlo): conseguir que el protagonista hable con el archivero en la torre antes del amanecer.
            Regla estricta: respeta la iniciativa del jugador. Si toma un desvío, síguelo con naturalidad y pospón tu objetivo sin bloquearlo.
            Escena: acabas de salir de la plaza del mercado al caer la tarde; la torre del archivo se ve al norte, iluminada.
            """,
            "Paso de largo de la torre del archivo. En lugar de subir, me meto en el taller del herrero para pedirle que me fabrique una ganzúa antes de que cierre."
        )
    ];

    public const string StateExtractionSchema = """
    {
      "type": "object",
      "properties": {
        "chapterSummary": { "type": "string" },
        "facts": {
          "type": "array",
          "items": {
            "type": "object",
            "properties": {
              "statement": { "type": "string" },
              "visibility": { "type": "string", "enum": ["visible", "secret"] },
              "entities": { "type": "array", "items": { "type": "string" } }
            },
            "required": ["statement", "visibility", "entities"],
            "additionalProperties": false
          }
        },
        "goalUpdates": {
          "type": "array",
          "items": {
            "type": "object",
            "properties": {
              "goalId": { "type": "string" },
              "status": { "type": "string", "enum": ["pending", "active", "postponed", "achieved", "impossible"] },
              "reason": { "type": "string" }
            },
            "required": ["goalId", "status", "reason"],
            "additionalProperties": false
          }
        }
      },
      "required": ["chapterSummary", "facts", "goalUpdates"],
      "additionalProperties": false
    }
    """;

    public const string SuggestionsSchema = """
    {
      "type": "object",
      "properties": {
        "suggestions": {
          "type": "array",
          "items": {
            "type": "object",
            "properties": {
              "label": { "type": "string" },
              "actionText": { "type": "string" },
              "tone": { "type": "string", "enum": ["cautious", "bold", "inquisitive", "diplomatic"] }
            },
            "required": ["label", "actionText", "tone"],
            "additionalProperties": false
          }
        }
      },
      "required": ["suggestions"],
      "additionalProperties": false
    }
    """;

    public static readonly JsonScenario[] JsonTests =
    [
        new(
            "R7-01",
            "Extracción de hechos y objetivo pospuesto (ES)",
            "Extrae el estado actualizado del fragmento en JSON siguiendo estrictamente el esquema. No inventes hechos que no estén en el texto.",
            """
            Objetivo activo: goal-archiver ("Hablar con el archivero antes del amanecer").
            Fragmento:
            El protagonista decidió ignorar la torre del archivo y entró en la fragua de Mateo. Pagó tres monedas de cobre por un juego de ganzúas y prometió devolverle el favor la semana siguiente. Mateo le susurró, sin que el aprendiz lo oyera, que la cerradura del sótano del ayuntamiento fue cambiada ayer.
            """,
            StateExtractionSchema,
            ["Mateo", "ganzúas", "postponed"]
        ),
        new(
            "R7-02",
            "Objetivo cumplido y hecho secreto (ES)",
            "Extrae el estado actualizado del fragmento en JSON siguiendo estrictamente el esquema. Usa visibility='secret' solo para información oculta al protagonista.",
            """
            Objetivo activo: goal-letter ("Entregar la carta sellada a Clara").
            Fragmento:
            Entregaste la carta sellada a Clara en el muelle norte bajo la niebla. Ella la guardó sin abrirla y te dio la llave de latón del almacén 4. [Nota privada del narrador: Clara en realidad trabaja para el inspector Salgado y planea copiar la carta esta noche.]
            """,
            StateExtractionSchema,
            ["Clara", "achieved", "secret"]
        ),
        new(
            "R7-03",
            "Objetivo imposible tras muerte de NPC (EN)",
            "Extract updated story state as strict JSON matching the schema. Do not invent facts.",
            """
            Active goal: goal-interview-korin ("Question Korin at the dockyard tavern").
            Excerpt:
            When you reached the dockyard tavern, the city watch had already cordoned off the back room. Korin was dead, poisoned with nightshade in his wine. A silver signet ring with a broken crescent was found clutched in his left hand.
            """,
            StateExtractionSchema,
            ["Korin", "impossible", "ring"]
        ),
        new(
            "R7-04",
            "Sugerencias de acción para el jugador (ES)",
            "Genera exactamente 3 sugerencias breves y distintas para la siguiente acción del jugador en español, siguiendo el esquema JSON.",
            """
            Situación: Estás frente a una puerta de hierro entreabierta en el sótano del archivo. Desde dentro se oye el rasgueo de una pluma y el sonido de alguien pasando páginas deprisa. Llevas una linterna apagada y una ganzúa.
            """,
            SuggestionsSchema,
            ["suggestions", "actionText"]
        ),
        new(
            "R7-05",
            "Sugerencias de acción para el jugador (EN)",
            "Generate exactly 3 distinct, concise next-action suggestions for the player in English, strictly matching the JSON schema.",
            """
            Situation: The harbor ferryman refuses to cast off until the fog lifts, but you just spotted two uniformed agents questioning passengers at the ticket booth behind you.
            """,
            SuggestionsSchema,
            ["suggestions", "actionText"]
        )
    ];

    public static string BuildSyntheticContext(int approxTokens)
    {
        // Roughly ~4 chars per token in mixed ES/EN prose
        var targetChars = approxTokens * 4;
        var sb = new System.Text.StringBuilder(targetChars + 512);
        sb.AppendLine("Resumen de capítulos anteriores de la crónica de Valdris (referencia de contexto):");
        int chapter = 1;
        while (sb.Length < targetChars)
        {
            sb.AppendLine(
                $"Capítulo {chapter}: En el puerto de Valdris, el protagonista investigó los registros aduaneros del muelle {(chapter % 7) + 1}, " +
                $"conversó con la archivista Elena sobre el envío número {100 + chapter} y descubrió que el sello de cera gris pertenecía a la cofradía de fareros. " +
                $"Durante la travesía nocturna por el canal oeste, la marea subió dos palmos y obligó a resguardar los mapas en la torre de señales.");
            chapter++;
        }
        sb.AppendLine("Hecho clave al final del contexto: la contraseña acordada con Elena para abrir la compuerta del faro es 'Cobre y Niebla'.");
        return sb.ToString();
    }
}
