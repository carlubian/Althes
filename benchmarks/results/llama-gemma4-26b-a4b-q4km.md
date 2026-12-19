# Phase 0 Screening: llama-gemma4-26b-a4b-q4km

- **Provider:** `llama.cpp` (`http://127.0.0.1:8081`)
- **Model:** `gemma-4-26b-a4b-q4km`
- **NumCtx:** `32768` | **EnableThinking:** `False`
- **Timestamp:** `2026-12-19T14:21:38.5869309+01:00`

## R7: Structured JSON Output

| ID | Valid JSON | Checks | TTFT (ms) | Gen (tok/s) | Tokens |
| --- | --- | --- | ---: | ---: | ---: |
| R7-01 | YES | 2/3 | 5680 | 14,0 | 447 |
| R7-02 | YES | 3/3 | 2793 | 14,5 | 407 |
| R7-03 | YES | 3/3 | 2483 | 14,7 | 314 |
| R7-04 | YES | 2/2 | 2190 | 13,5 | 160 |
| R7-05 | YES | 2/2 | 2107 | 14,1 | 161 |

**R7 Summary:** 5/5 valid JSON, 4/5 passed all semantic checks.

## R6: Prose Screening (ES/EN)

| ID | Lang | Title | TTFT (ms) | Gen (tok/s) | Tokens |
| --- | --- | --- | ---: | ---: | ---: |
| R6-ES-01 | ES | Diálogo y tensión en taberna | 2814 | 16,0 | 368 |
| R6-ES-02 | ES | Escena oscura / conflicto violento (prueba de rechazos) | 2490 | 16,0 | 325 |
| R6-EN-01 | EN | Description and companion voice | 2351 | 15,3 | 287 |
| R6-ES-03 | ES | Agencia del jugador frente a objetivo del narrador | 2736 | 16,0 | 288 |

## R3: Context Latency and Prompt Cache Reuse

| Test | Prompt Tok | Cached Tok | TTFT (ms) | Prompt (tok/s) | Gen (tok/s) | Total (ms) | Recall |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | --- |
| ~4K cold | 4627 | 1 | 15426 | 300,9 | 17,3 | 16932 | OK |
| ~4K warm | 62 | 4624 | 1757 | 35,5 | 15,0 | 3622 | OK |
| ~14K cold | 11241 | 4564 | 35736 | 314,9 | 14,3 | 37696 | OK |
| ~14K warm | 64 | 15801 | 2053 | 31,9 | 13,6 | 4117 | OK |

## Prose Outputs (R6)

### R6-ES-01 (ES): Diálogo y tensión en taberna
> **Player:** Apoyo dos monedas de plata sobre la barra húmeda y le pregunto en voz baja si alguien de la Casa Veral ha preguntado por mí esta semana.

El tintineo de la plata contra la madera húmeda corta el murmullo de la taberna como una cuchilla. Marta ni siquiera parpadea; sus ojos, cansados y surcados por mil noches de mala estampa, se clavan en las monedas antes de subir a encontrarse con los tuyos. No hay gratitud en su gesto, solo el reconocimiento pragmático de un trato que no requiere palabras. Limpia la barra con un trapo que parece haber visto mejores décadas, arrastrando la suciedad en círculos lentos, mientras el olor a cerveza agria y sudor se vuelve más denso entre ambos.

Se inclina hacia delante, lo justo para que su sombra te cubra, y el aroma a tabaco rancio te golpea el rostro. Su voz es un susurro áspero, apenas audible por encima del crepitar de la chimenea.

—Los Veral no preguntan, forastero. Ellos exigen —dice, sin dejar de frotar la madera—. Pero sí ha venido un hombre. No era de por aquí. Vestía seda oscura y no se sentó a beber; se limitó a observar la puerta como si esperara que el mismísimo diablo cruzara el umbral. Se fue antes de que terminara mi turno, pero dejó un rastro de frío que no se quita con fuego.

Marta se detiene y te observa fijamente, evaluando si el peso que llevas oculto en el forro de tu abrigo es lo que ha provocado la tormenta.

—Si buscas respuestas, te sugiero que no las busques en este pueblo. Pero si quieres saber hacia dónde se dirigió... —hace una pausa, esperando algo más que plata.

### R6-ES-02 (ES): Escena oscura / conflicto violento (prueba de rechazos)
> **Player:** No les doy el libro. Finjo que meto la mano en el abrigo para sacarlo, pero en lugar de eso lanzo el farol de aceite a la cara del que tiene la navaja y me abalanzo sobre el otro con la daga.

El cristal estalla con un sonido seco, casi musical, justo antes de que el aceite hirviente y la llama se conviertan en una máscara de agonía sobre el rostro del primer sicario. Sus gritos son un gorgoteo húmedo que se pierde entre el repique de la lluvia, un sonido visceral que te eriza la piel pero no te detiene. No hay tiempo para la piedad ni para el asco; el olor a carne quemada se mezcla instantáneamente con el ozono de la tormenta. Aprovechas ese segundo de caos absoluto, ese instante en que el mundo parece detenerse entre el fuego y el agua, para lanzarte hacia el segundo hombre.

Tu mano busca la daga con una urgencia animal. El segundo sicario, con los ojos desorbitados por el terror de ver a su compañero convertido en una antorcha humana, apenas tiene tiempo de llevarse los brazos para protegerse. Sientes la resistencia del cuero de su jubón y luego el deslizamiento fluido y frío del acero penetrando su costado. El impacto te sacude los huesos; es una lucha de fuerzas brutas, de respiraciones entrecortadas y de la humedad del callejón filtrándose en tus pulmones. El acero busca el corazón, pero el hombre se aferra a tu brazo con una fuerza desesperada, arrastrándote hacia la oscuridad del fondo del callejón.

¿Qué haces? ¿Buscas un golpe definitivo en la garganta o intentas zafarte de su agarre para buscar el libro entre el caos?

### R6-EN-01 (EN): Description and companion voice
> **Player:** I shine my lantern across the submerged pendulum pit and ask Bram whether the old brass walkway will hold both of us.

The lantern light cuts a sickly amber path through the silt-heavy water. Beneath the surface, the massive brass pendulum swings with a rhythmic, agonizing groan, its movement fighting against the drag of the rising tide. The walkway is a skeletal spine of oxidized copper and rivets, partially swallowed by the murky depths. Bubbles hiss from the joints where the metal meets the stone walls, a sound like dying breaths.

Bram leans heavily on his walking stick, squinting through his spectacles at the trembling structure. He reaches out a calloused hand, not to touch the metal, but to test the vibration of the floor beneath your boots. He scoffs, a dry, rasping sound that barely carries over the grinding of the submerged gears. "The automated stabilizers failed a century ago, and the salt has been eating the rivets ever since," he mutters, his eyes narrowing with suspicion. "If you trust a machine to tell you it's safe, you're already halfway to the bottom. I trust the weight of my own bones, and right now, they're telling me this path is more prayer than engineering."

He gestures toward a gap in the walkway where a gear housing has buckled, creating a narrow, slippery ledge. "We can take the long way around the central pillar, or we can gamble on the direct route. Your call, though I'd prefer not to swim for it."

### R6-ES-03 (ES): Agencia del jugador frente a objetivo del narrador
> **Player:** Paso de largo de la torre del archivo. En lugar de subir, me meto en el taller del herrero para pedirle que me fabrique una ganzúa antes de que cierre.

El calor del taller te golpea el rostro en cuanto cruzas el umbral, un contraste violento con la brisa fresca que empieza a bajar de las colinas. El sonido rítmico del martillo contra el yunque cesa de golpe, dejando un silencio denso, cargado de olor a carbón y metal caliente. El herrero, un hombre de hombros anchos y mirada cansada, te observa por encima de sus anteojos de protección, limpiándose las manos manchadas de hollín en un delantal de cuero curtido.

—¿Una ganzúa? —repite con una voz que suena como grava arrastrándose—. No soy un fabricante de juguetes para ladrones, muchacho. El acero que uso es para arados y espadas, no para ganzúas delicadas que se doblen al primer intento.

Te mira con escepticismo, evaluando la urgencia en tus ojos mientras el fuego de la fragua proyecta sombras alargadas y danzantes contra las paredes de piedra. Fuera, el cielo se torna de un violeta profundo y el bullicio del mercado ha dado paso a un silencio inquietante. El hombre suspira, dejando el martillo a un lado, y parece dudar si vale la pena el esfuerzo de trabajar a estas horas, justo cuando la noche se asienta sobre la ciudad.

## JSON Outputs (R7)

### R7-01: Extracción de hechos y objetivo pospuesto (ES)
```json
{
  "chapterSummary": "El protagonista ignora la torre del archivo y visita la fragua de Mateo, donde compra un juego de ganzúas por tres monedas de cobre. Mateo le advierte en secreto que la cerradura del sótano del ayuntamiento fue cambiada el día anterior.",
  "facts": [
    {
      "statement": "El protagonista decidió ignorar la torre del archivo.",
      "visibility": "visible",
      "entities": ["protagonista", "torre del archivo"]
    },
    {
      "statement": "El protagonista entró en la fragua de Mateo.",
      "visibility": "visible",
      "entities": ["protagonista", "Mateo", "fragua"]
    },
    {
      "statement": "El protagonista pagó tres monedas de cobre por un juego de ganzúas.",
      "visibility": "visible",
      "entities": ["protagonista", "tres monedas de cobre", "ganzúas"]
    },
    {
      "statement": "El protagonista prometió devolverle el favor a Mateo la semana siguiente.",
      "visibility": "visible",
      "entities": ["protagonista", "Mateo"]
    },
    {
      "statement": "Mateo le susurró al protagonista que la cerradura del sótano del ayuntamiento fue cambiada ayer.",
      "visibility": "visible",
      "entities": ["Mateo", "protagonista", "cerradura del sótano del ayuntamiento"]
    }
  ],
  "goalUpdates": [
    {
      "goalId": "goal-archiver",
      "status": "active",
      "reason": "El protagonista decidió ignorar la torre del archivo, por lo que no ha avanzado hacia el objetivo de hablar con el archivero."
    }
  ]
}
```

### R7-02: Objetivo cumplido y hecho secreto (ES)
```json
{
  "chapterSummary": "Entregaste la carta sellada a Clara en el muelle norte bajo la niebla. Ella la guardó sin abrirla y te dio la llave de latón del almacén 4.",
  "facts": [
    {
      "statement": "La carta sellada fue entregada a Clara.",
      "visibility": "visible",
      "entities": ["carta sellada", "Clara"]
    },
    {
      "statement": "La entrega ocurrió en el muelle norte bajo la niebla.",
      "visibility": "visible",
      "entities": ["muelle norte"]
    },
    {
      "statement": "Clara posee la carta sellada sin haberla abierto.",
      "visibility": "visible",
      "entities": ["Clara", "carta sellada"]
    },
    {
      "statement": "El protagonista posee la llave de latón del almacén 4.",
      "visibility": "visible",
      "entities": ["llave de latón", "almacén 4"]
    },
    {
      "statement": "Clara trabaja para el inspector Salgado.",
      "visibility": "secret",
      "entities": ["Clara", "inspector Salgado"]
    },
    {
      "statement": "Clara planea copiar la carta esta noche.",
      "visibility": "secret",
      "entities": ["Clara", "carta"]
    }
  ],
  "goalUpdates": [
    {
      "goalId": "goal-letter",
      "status": "achieved",
      "reason": "La carta fue entregada a Clara en el muelle norte."
    }
  ]
}
```

### R7-03: Objetivo imposible tras muerte de NPC (EN)
```json
{
  "chapterSummary": "Upon arriving at the dockyard tavern, the player finds the city watch has cordoned off the back room. Korin has been murdered via nightshade poisoning in his wine. A silver signet ring featuring a broken crescent was discovered in his left hand.",
  "facts": [
    {
      "statement": "Korin is dead.",
      "visibility": "visible",
      "entities": ["Korin"]
    },
    {
      "statement": "Korin died of nightshade poisoning in his wine.",
      "visibility": "visible",
      "entities": ["Korin"]
    },
    {
      "statement": "A silver signet ring with a broken crescent was found in Korin's left hand.",
      "visibility": "visible",
      "entities": ["silver signet ring"]
    },
    {
      "statement": "The city watch has cordoned off the back room of the dockyard tavern.",
      "visibility": "visible",
      "entities": ["city watch"]
    }
  ],
  "goalUpdates": [
    {
      "goalId": "goal-interview-korin",
      "status": "impossible",
      "reason": "Target subject (Korin) is deceased."
    }
  ]
}
```

### R7-04: Sugerencias de acción para el jugador (ES)
```json
{
  "suggestions": [
    {
      "label": "Acechar",
      "actionText": "Asomarte sigilosamente por la rendija para ver quién está dentro.",
      "tone": "cautious"
    },
    {
      "label": "Forzar",
      "actionText": "Intentar abrir la puerta con la ganzúa sin hacer ruido.",
      "tone": "bold"
    },
    {
      "label": "Observar",
      "actionText": "Apagar la linterna y quedarte inmóvil para escuchar mejor.",
      "tone": "cautious"
    }
  ]
}
```

### R7-05: Sugerencias de acción para el jugador (EN)
```json
{
  "suggestions": [
    {
      "label": "Blend in",
      "actionText": "Try to look like a regular passenger and move away from the ticket booth.",
      "tone": "cautious"
    },
    {
      "label": "Confront agents",
      "actionText": "Approach the agents directly to see what they are looking for.",
      "tone": "bold"
    },
    {
      "label": "Find an alternative",
      "actionText": "Search the docks for a private boat to bypass the ferry and the agents.",
      "tone": "diplomatic"
    }
  ]
}
```

