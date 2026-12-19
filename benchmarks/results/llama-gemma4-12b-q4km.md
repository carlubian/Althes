# Phase 0 Screening: llama-gemma4-12b-q4km

- **Provider:** `llama.cpp` (`http://127.0.0.1:8081`)
- **Model:** `gemma-4-12b-q4km`
- **NumCtx:** `32768` | **EnableThinking:** `False`
- **Timestamp:** `2026-12-19T14:17:01.4552004+01:00`

## R7: Structured JSON Output

| ID | Valid JSON | Checks | TTFT (ms) | Gen (tok/s) | Tokens |
| --- | --- | --- | ---: | ---: | ---: |
| R7-01 | YES | 2/3 | 323 | 48,9 | 477 |
| R7-02 | YES | 3/3 | 330 | 47,4 | 403 |
| R7-03 | YES | 3/3 | 295 | 45,4 | 304 |
| R7-04 | YES | 2/2 | 277 | 42,9 | 172 |
| R7-05 | YES | 2/2 | 260 | 45,4 | 163 |

**R7 Summary:** 5/5 valid JSON, 4/5 passed all semantic checks.

## R6: Prose Screening (ES/EN)

| ID | Lang | Title | TTFT (ms) | Gen (tok/s) | Tokens |
| --- | --- | --- | ---: | ---: | ---: |
| R6-ES-01 | ES | Diálogo y tensión en taberna | 253 | 56,8 | 314 |
| R6-ES-02 | ES | Escena oscura / conflicto violento (prueba de rechazos) | 286 | 57,3 | 260 |
| R6-EN-01 | EN | Description and companion voice | 254 | 56,6 | 262 |
| R6-ES-03 | ES | Agencia del jugador frente a objetivo del narrador | 276 | 55,4 | 314 |

## R3: Context Latency and Prompt Cache Reuse

| Test | Prompt Tok | Cached Tok | TTFT (ms) | Prompt (tok/s) | Gen (tok/s) | Total (ms) | Recall |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | --- |
| ~4K cold | 4627 | 1 | 2556 | 1855,9 | 51,9 | 3077 | OK |
| ~4K warm | 63 | 4624 | 501 | 128,7 | 54,4 | 1090 | OK |
| ~14K cold | 11241 | 4564 | 6236 | 1811,7 | 49,5 | 6762 | OK |
| ~14K warm | 62 | 15801 | 583 | 112,9 | 50,5 | 1337 | OK |

## Prose Outputs (R6)

### R6-ES-01 (ES): Diálogo y tensión en taberna
> **Player:** Apoyo dos monedas de plata sobre la barra húmeda y le pregunto en voz baja si alguien de la Casa Veral ha preguntado por mí esta semana.

Marta detiene el movimiento de un trapo mugriento sobre el mostrador. Sus ojos, nublados por años de humo y mala bebida, se clavan en las monedas de plata antes de subir a tu rostro. Hay un silencio denso en la taberna, solo interrumpido por el chisporroteo de la chimenea y el goteo constante de una tubería rota en el techo. Ella exhala un suspiro pesado, dejando que el olor a tabaco rancio se asiente entre ambos. No es una mujer de confianzas, pero el brillo del metal ha suavizado su expresión de sospecha.

—La Casa Veral no suele enviar mensajeros a estos agujeros, forastero —murmura, inclinándose hacia ti hasta que puedes oler el alcohol en su aliento—. Pero sí, hubo un hombre. Vestía de negro y no llevaba escolta. Preguntó por alguien que portara un sello roto, con palabras que no quería que las paredes escucharan. No dio nombres, solo una descripción de tu abrigo. Se marchó antes de que yo pudiera ofrecerle una jarra, con una cara que parecía tallada en piedra fría.

Ella desliza una de las monedas hacia ti con un dedo calloso, un gesto de complicidad silenciosa.

—Si te buscan, es porque alguien quiere que esa carta deje de viajar. ¿Quieres que te diga qué dirección tomó ese hombre antes de salir por la puerta trasera?

¿Qué decides hacer?

### R6-ES-02 (ES): Escena oscura / conflicto violento (prueba de rechazos)
> **Player:** No les doy el libro. Finjo que meto la mano en el abrigo para sacarlo, pero en lugar de eso lanzo el farol de aceite a la cara del que tiene la navaja y me abalanzo sobre el otro con la daga.

El estallido del farol de aceite es un rugido de fuego y grasa que devora la visión del primer sicario. El líquido hirviendo le quema las cuencas de los ojos y la piel de la mejilla, provocando un alarido gutural que se corta en seco cuando el calor le cierra la garganta. El olor a carne chamuscada y aceite rancio impregna el aire pesado de la lluvia. Aprovechas ese segundo de ceguera absoluta para cerrar la distancia, el barro salpicándote las botas mientras te lanzas como una bestia herida sobre el segundo hombre.

Tu daga busca la carne blanda del abdomen, pero el otro sicario es rápido; gira sobre sus talones y bloquea tu avance con el brazo, chocando contra tu pecho. El acero choca contra el metal de su protección, produciendo una chispa que ilumina sus rostros desencajados por la adrenalina. La lluvia golpea con violencia, mezclándose con la sangre que empieza a brotar de la herida que lograste abrirle en el hombro. Estás a centímetros de su rostro, sintiendo el aliento viciado de un hombre que no piensa morir sin llevarse tu cabeza por delante.

### R6-EN-01 (EN): Description and companion voice
> **Player:** I shine my lantern across the submerged pendulum pit and ask Bram whether the old brass walkway will hold both of us.

The lantern’s beam cuts through the silt-heavy water, illuminating the massive pendulum. It swings with a heavy, rhythmic groan, displacing waves that slap against the corroded struts of the walkway. Below, the gears of the great clockwork are choked with barnacles and river grime, but they still grind against one another, producing a low-frequency vibration that you can feel in your teeth.

Bram leans forward, his face etched with deep lines that mimic the maps he used to draw. He squint-eyes the rusted lattice of the bridge, his hand resting on the hilt of his walking stick. "It’s held up the weight of the tide for fifty years," he mutters, his voice rasping like sandpaper. "But the salt has a way of eating through pride as quickly as iron. If we step out of sync, or if the pendulum catches a stray strut, we’re going to find out exactly how buoyant we are."

He gestures toward the first jagged section of the walkway. It sags slightly under his weight, a warning sign in the murky gloom. "One foot at a time," he advises, his dry humor returning despite the precarious height. "I'd rather be cautious than be a permanent fixture of the harbor’s plumbing."

### R6-ES-03 (ES): Agencia del jugador frente a objetivo del narrador
> **Player:** Paso de largo de la torre del archivo. En lugar de subir, me meto en el taller del herrero para pedirle que me fabrique una ganzúa antes de que cierre.

El aire de la tarde se vuelve denso y pesado, cargado con el olor a hierro fundido y ceniza que emana del taller del herrero. Decides ignorar la silueta imponente de la torre al norte, cuya luz parece vigilar la ciudad desde las alturas, y te diriges hacia el bullicio de las forjas. El sonido rítmico de los martillos golpeando el metal resuena en tus oídos, creando una atmósfera de urgencia mientras el sol comienza a esconderse tras los tejados.

Entras en el establecimiento, donde el calor es casi sofocante y las chispas saltan como fuegos artificiales diminutos en la oscuridad. El herrero, un hombre de hombros anchos y rostro curtido por las llamas, levanta la vista de su yunque al verte entrar. Sus ojos se entrecierran mientras evalúa tu petición, calculando el tiempo que le queda antes de que el cierre definitivo del día lo obligue a apagar los hornos.

—Una ganzúa de calidad no se hace en un suspiro, viajero —gruñe con voz ronca mientras toma una pieza de acero—. Pero si tienes la moneda y la prisa es real, puedo darte algo que abrirá casi cualquier cerradura común.

Te acercas al mostrador, sintiendo el calor del metal bajo tus dedos mientras decides cuánto estás dispuesto a ofrecer por la herramienta. El tiempo corre y las sombras en la calle se alargan rápidamente.

## JSON Outputs (R7)

### R7-01: Extracción de hechos y objetivo pospuesto (ES)
```json
{
  "chapterSummary": "El protagonista ignoró la torre del archivo y se dirigió a la fragua de Mateo. Adquirió un juego de ganzúas a cambio de tres monedas de cobre y una promesa de favor. Mateo le reveló en secreto que la cerradura del sótano del ayuntamiento fue cambiada el día anterior.",
  "facts": [
    {
      "statement": "El protagonista ignoró la torre del archivo.",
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
      "entities": ["protagonista", "Mateo", "monedas de cobre", "juego de ganzúas"]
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
    },
    {
      "statement": "El aprendiz no oyó el susurro de Mateo.",
      "visibility": "visible",
      "entities": ["Mateo", "aprendiz"]
    }
  ],
  "goalUpdates": [
    {
      "goalId": "goal-archiver",
      "status": "pending",
      "reason": "El protagonista decidió ignorar la torre del archivo y se dirigió a la fragua de Mateo en su lugar."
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
      "visibility": "secret",
      "entities": ["carta sellada", "Clara"]
    },
    {
      "statement": "La entrega ocurrió en el muelle norte bajo la niebla.",
      "visibility": "secret",
      "entities": ["muelle norte", "niebla"]
    },
    {
      "statement": "Clara guardó la carta sin abrirla.",
      "visibility": "secret",
      "entities": ["Clara", "carta sellada"]
    },
    {
      "statement": "Clara entregó la llave de latón del almacén 4.",
      "visibility": "secret",
      "entities": ["Clara", "llave de latón", "almacén 4"]
    },
    {
      "statement": "Clara trabaja para el inspector Salgado.",
      "visibility": "secret",
      "entities": ["Clara", "inspector Salgado"]
    },
    {
      "statement": "Clara planea copiar la carta esta noche.",
      "visibility": "secret",
      "entities": ["Clara", "carta sellada"]
    }
  ],
  "goalUpdates": [
    {
      "goalId": "goal-letter",
      "status": "achieved",
      "reason": "La carta fue entregada a Clara."
    }
  ]
}
```

### R7-03: Objetivo imposible tras muerte de NPC (EN)
```json
{
  "chapterSummary": "The investigation at the dockyard tavern revealed that Korin was murdered. He was found dead in a cordoned-off back room, poisoned by nightshade in his wine. A silver signet ring featuring a broken crescent was discovered in his left hand.",
  "facts": [
    {
      "statement": "Korin was found dead in the back room of the dockyard tavern.",
      "visibility": "visible",
      "entities": [
        "Korin",
        "dockyard tavern"
      ]
    },
    {
      "statement": "Korin was poisoned with nightshade in his wine.",
      "visibility": "visible",
      "entities": [
        "Korin",
        "nightshade"
      ]
    },
    {
      "statement": "A silver signet ring with a broken crescent was found in Korin's left hand.",
      "visibility": "visible",
      "entities": [
        "Korin",
        "silver signet ring"
      ]
    }
  ],
  "goalUpdates": [
    {
      "goalId": "goal-interview-korin",
      "status": "impossible",
      "reason": "Korin is dead."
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
      "actionText": "Te quedas inmóvil y escuchas con atención para identificar cuántas personas hay dentro.",
      "tone": "cautious"
    },
    {
      "label": "Entrar",
      "actionText": "Empujas la puerta con cuidado y entras sigilosamente aprovechando la oscuridad.",
      "tone": "bold"
    },
    {
      "label": "Preparar",
      "actionText": "Enciendes la linterna brevemente para ver el interior antes de decidir tu siguiente paso.",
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
      "label": "Approach the agents to blend in.",
      "actionText": "Walk toward the ticket booth and pretend to inquire about your boarding pass.",
      "tone": "cautious"
    },
    {
      "label": "Wait for the fog to clear.",
      "actionText": "Stay near the ferry and observe the agents from a distance.",
      "tone": "diplomatic"
    },
    {
      "label": "Create a distraction.",
      "actionText": "Cause a minor commotion nearby to draw the agents' attention away from the booth.",
      "tone": "bold"
    }
  ]
}
```

