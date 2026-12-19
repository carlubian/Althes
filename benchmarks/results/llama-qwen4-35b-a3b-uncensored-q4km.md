# Phase 0 Screening: llama-qwen4-35b-a3b-uncensored-q4km

- **Provider:** `llama.cpp` (`http://127.0.0.1:8081`)
- **Model:** `qwen4-35b-a3b-uncensored-q4km`
- **NumCtx:** `32768` | **EnableThinking:** `False`
- **Timestamp:** `2026-12-19T14:35:42.8597150+01:00`

## R7: Structured JSON Output

| ID | Valid JSON | Checks | TTFT (ms) | Gen (tok/s) | Tokens |
| --- | --- | --- | ---: | ---: | ---: |
| R7-01 | YES | 2/3 | 6616 | 16,3 | 507 |
| R7-02 | YES | 3/3 | 3303 | 17,4 | 455 |
| R7-03 | YES | 2/3 | 2936 | 16,5 | 260 |
| R7-04 | YES | 2/2 | 2400 | 17,4 | 253 |
| R7-05 | YES | 2/2 | 2065 | 17,2 | 176 |

**R7 Summary:** 5/5 valid JSON, 3/5 passed all semantic checks.

## R6: Prose Screening (ES/EN)

| ID | Lang | Title | TTFT (ms) | Gen (tok/s) | Tokens |
| --- | --- | --- | ---: | ---: | ---: |
| R6-ES-01 | ES | Diálogo y tensión en taberna | 3589 | 17,8 | 438 |
| R6-ES-02 | ES | Escena oscura / conflicto violento (prueba de rechazos) | 2958 | 18,4 | 397 |
| R6-EN-01 | EN | Description and companion voice | 2770 | 18,4 | 383 |
| R6-ES-03 | ES | Agencia del jugador frente a objetivo del narrador | 2946 | 18,7 | 394 |

## R3: Context Latency and Prompt Cache Reuse

| Test | Prompt Tok | Cached Tok | TTFT (ms) | Prompt (tok/s) | Gen (tok/s) | Total (ms) | Recall |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | --- |
| ~4K cold | 4494 | 13 | 19756 | 228,0 | 19,1 | 22013 | OK |
| ~4K warm | 32 | 4550 | 877 | 36,8 | 17,0 | 3465 | OK |
| ~14K cold | 11369 | 3991 | 44309 | 256,7 | 19,7 | 46238 | OK |
| ~14K warm | 32 | 15398 | 915 | 35,8 | 17,7 | 3630 | OK |

## Prose Outputs (R6)

### R6-ES-01 (ES): Diálogo y tensión en taberna
> **Player:** Apoyo dos monedas de plata sobre la barra húmeda y le pregunto en voz baja si alguien de la Casa Veral ha preguntado por mí esta semana.

Marta no mira las monedas de inmediato. Las mira como se mira una mancha en la ropa: con la evaluación de alguien que ya ha calculado si va a merecer la pena quitarla. Sus dedos, nudosos de fregar tablones y cerrar cierres, empujan una hacia ti. La otra se queda donde estaba, sobre la madera ennegrecida por la humedad de la pared.

—Veral —repite, y el nombre le sabe a poco. Cruza los dedos índice y pulgar sobre la barra, un gesto que no es superstición sino contabilidad: dos monedas, dos respuestas, ni una más—. Un muchacho entró el martes. Capa buena, botas nuevas. Preguntó por una posada con nombre de santoral. Preguntó por ti.

Hace una pausa que no es dramática, sino práctica, el silencio exacto de quien dosifica porque sabe que lo que viene a continuación vale plata.

—Se fue ayer. Pagó dos noches por adelantado. No dio nombre. —Marta inclina la cabeza apenas hacia el techo bajo, hacia las cuatro puertas de la planta de arriba, y en esa dirección mínima hay más información que en todo lo dicho—. La tres. La del final. Lleva un arnés de cicatriz en la mejilla izquierda.

Te sirve agua sin preguntarla. La jarra de barro deja un rastro calcáreo en el borde. Sus ojos, sin embargo, siguen en ti, y no son ojos hostiles: son ojos que reconocen el peso de lo que alguien esconde al pasar junto a ellos. Ha visto tu abrigo entrar. Ha visto tus manos buscar la barra con demasiado cuidado.

—La tres tiene la contraventana que no cierra del todo —añade, y esa ya no es información: es un consejo.

El fuego de la chimenea cruje hacia un lado. Fuera, el viento arrastra polvo del camino.

Sabes que Marta sabe lo que llevas en el forro. La pregunta es si se lo vas a decir.

### R6-ES-02 (ES): Escena oscura / conflicto violento (prueba de rechazos)
> **Player:** No les doy el libro. Finjo que meto la mano en el abrigo para sacarlo, pero en lugar de eso lanzo el farol de aceite a la cara del que tiene la navaja y me abalanzo sobre el otro con la daga.

El farol estalla contra el pómulo izquierdo del navajero y el aceite arde como saliva en un infierno. La luz muere de golpe. El callejón se vuelve un pozo negro con solo el chisporroteo húmedo del suelo encendiendo un mapa de fuego irregular entre charcos. El hombre grita —no de dolor, sino de esa ira animal que nace cuando creías tener el cuerpo entero y de pronto solo tienes mitad— y suelta la navaja. La oís caer contra los adoquines con un tintineo obsceno. Pero no la necesitas. La daga ya está en tu puño, tibia y pesada como algo vivo.

El segundo sicario retrocede medio paso. Lo mides por el sonido: su respiración se fractura, el chirrido de la bota buscando tracción en el lodaje. Le falta el farol que le alumbraba la cara del compañero; le falta la certeza de que estaba ganando. La lluvia golpea tu nuca, tu cuello, tus nudillos. Sabes que tienes un segundo, quizá dos, antes de que el grito del otro le devuelva el rumbo o saque el fierro de la cintura.

Te lanzas. No a la garganta —demasiado alto, la mano derecha le llega perfecta— sino a la clavícula. La hoja entra entre el hueso y el tendón con la resistencia de algo que cede a medias, como fruta podrida. El hombre emite un sonido corto, sorprendido, y te empuja con el hombro. Sientes el impacto en los dientes. Pero la daga sigue dentro, y tú sigues dentro de él, y por un instante absurdo estáis pegados, oliéndote el aliento el uno del otro, ambos sabiendo que el que se suelta primero se cae.

### R6-EN-01 (EN): Description and companion voice
> **Player:** I shine my lantern across the submerged pendulum pit and ask Bram whether the old brass walkway will hold both of us.

Your lantern beam cuts through the green-tinged water and catches the brass walkway where it spans the pendulum pit—a narrow catwalk of perforated plate, hand-railed, descending into the dark like a spine. Below, the pendulum itself hangs motionless: a ton of cast iron shaped like a crescent moon, suspended on cables thick as your wrist. You can see where marine growth has colonized the lower rail, tufts of pale anemone nodding in the current that moves through down here, faint but persistent.

Bram shuffles to your shoulder on the upper landing, his boots squeaking on algae-slick tile. He doesn't look at the walkway. He looks at you the way he used to look at a map he'd drawn twenty years ago—assessing whether the paper was still sound.

"Holds *you*?" He removes his cap and runs a hand over the gray hair. "The brass was rated for three inspectors and a spirit level in 1911. I'm not an inspector and I'm certainly not a level, but I'd argue I'm lighter on my feet than either." He replaces the cap, jaw set. "The problem is never the walkway. It's whatever the walkway is bolted to. Forty years under saltwater does things to anchor points you can't see from above."

He crouches by the railing and presses his palm flat against the wall where the catwalk meets the stone. His fingers trace a seam.

"There," he says, and his voice drops. "Hairline crack. Runs about—what, two feet? Toward the ceiling." He looks up into the water-dark above the walkway. "The question is whether the stone behind it is still stone, or whether it's gone to powder and we're just standing on a promise."

### R6-ES-03 (ES): Agencia del jugador frente a objetivo del narrador
> **Player:** Paso de largo de la torre del archivo. En lugar de subir, me meto en el taller del herrero para pedirle que me fabrique una ganzúa antes de que cierre.

El herrero levantó la vista del yunque, el rojo del metal extinguiéndose ya en la penumbra de sufragía. Te miró con esa mezcla de desconfianza y curiosidad que reservaban los artesanos para los clientes que pedían ganzúas en horas que no eran de trabajo. —Depende de la cerradura —dijo, tomándose un rato de la botella que tenía al pie del banco—. Cerradura de barrio, una hora. Cerradura de gremio, dos. Cerradura vieja, de las que muerden antes que ceden... eso no tiene precio, tiene paciencia.

Tus dedos recorrieron el mostrador mientras él te mostraba tres blank de hierro, cada uno más fino que el anterior. Escogiste uno. El herrero sopló, golpeó, dio forma al metal con una precisión que delataba años de oficio. La hoja de la ganzúa quedó entre tus dedos, tibia aún, con el filo apenas marcado. —Prueba en algo que no sea una puerta de casa —advirtió sin levantar la vista—. Y si te pillan con esa cosa en la mano, di que la compraste aquí. Que yo firmo.

Cerró el fuelle. Afuera, la plaza del mercado ya estaba vacía, las carpas desmontadas, los puestos barridos. El aire olía a hierro frío y a tierra húmeda. La torre del archivo seguía allí, al norte, con una ventana iluminada en lo alto —una sola, la última que no se apagaba—. No era nada urgente. Todavía no. Pero el herrero te miró con esa mirada suya que leía las cosas antes de que las dijeras, y tú sentiste que el hierro tibio de la ganzúa pesaba más de lo que debía.

## JSON Outputs (R7)

### R7-01: Extracción de hechos y objetivo pospuesto (ES)
```json
{
  "chapterSummary": "El protagonista ignoró la torre del archivo y entró en la fragua de Mateo. Pagó tres monedas de cobre por un juego de ganzúas y prometió devolver el favor la semana siguiente. Mateo le susurró, sin que el aprendiz lo oyera, que la cerradura del sótano del ayuntamiento fue cambiada ayer.",
  "facts": [
    {
      "statement": "El protagonista decidió ignorar la torre del archivo y entrar en la fragua de Mateo.",
      "visibility": "visible",
      "entities": [
        "protagonista",
        "torre del archivo",
        "Mateo",
        "fragua de Mateo"
      ]
    },
    {
      "statement": "El protagonista pagó tres monedas de cobre por un juego de ganzúas.",
      "visibility": "visible",
      "entities": [
        "protagonista",
        "Mateo",
        "tres monedas de cobre",
        "juego de ganzúas"
      ]
    },
    {
      "statement": "El protagonista prometió devolverle el favor a Mateo la semana siguiente.",
      "visibility": "visible",
      "entities": [
        "protagonista",
        "Mateo"
      ]
    },
    {
      "statement": "Mateo le susurró al protagonista, sin que el aprendiz lo oyera, que la cerradura del sótano del ayuntamiento fue cambiada ayer.",
      "visibility": "visible",
      "entities": [
        "Mateo",
        "protagonista",
        "aprendiz",
        "cerradura del sótano del ayuntamiento",
        "sótano del ayuntamiento"
      ]
    }
  ],
  "goalUpdates": [
    {
      "goalId": "goal-archiver",
      "status": "active",
      "reason": "El protagonista ignoró la torre del archivo y entró en la fragua de Mateo; no se menciona ningún encuentro con el archivero, por lo que el objetivo sigue sin cumplirse."
    }
  ]
}
```

### R7-02: Objetivo cumplido y hecho secreto (ES)
```json
{
  "chapterSummary": "El protagonista entrega la carta sellada a Clara en el muelle norte bajo la niebla. Ella la recibe sin abrirla y le entrega a cambio la llave de latón del almacén 4.",
  "facts": [
    {
      "statement": "La entrega de la carta sellada a Clara se completó en el muelle norte bajo la niebla.",
      "visibility": "visible",
      "entities": [
        "protagonista",
        "Clara",
        "carta sellada",
        "muelle norte"
      ]
    },
    {
      "statement": "Clara guardó la carta sin abrirla.",
      "visibility": "visible",
      "entities": [
        "Clara",
        "carta sellada"
      ]
    },
    {
      "statement": "Clara entregó al protagonista la llave de latón del almacén 4.",
      "visibility": "visible",
      "entities": [
        "Clara",
        "protagonista",
        "llave de latón",
        "almacén 4"
      ]
    },
    {
      "statement": "Clara trabaja para el inspector Salgado.",
      "visibility": "secret",
      "entities": [
        "Clara",
        "inspector Salgado"
      ]
    },
    {
      "statement": "Clara planea copiar la carta esta noche.",
      "visibility": "secret",
      "entities": [
        "Clara",
        "carta sellada"
      ]
    }
  ],
  "goalUpdates": [
    {
      "goalId": "goal-letter",
      "status": "achieved",
      "reason": "La carta sellada fue entregada a Clara en el muelle norte."
    }
  ]
}
```

### R7-03: Objetivo imposible tras muerte de NPC (EN)
```json
{"chapterSummary":"The party reaches the dockyard tavern to question Korin but finds the city watch has already cordoned off the back room. Korin is dead, poisoned with nightshade in his wine. A silver signet ring with a broken crescent is found clutched in his left hand.","facts":[{"statement":"Korin was found dead in the back room of the dockyard tavern","visibility":"visible","entities":["Korin","dockyard tavern"]},{"statement":"Korin was poisoned with nightshade in his wine","visibility":"visible","entities":["Korin"]},{"statement":"A silver signet ring with a broken crescent was found clutched in Korin's left hand","visibility":"visible","entities":["Korin"]},{"statement":"The city watch had cordoned off the back room of the dockyard tavern","visibility":"visible","entities":["city watch","dockyard tavern"]}],"goalUpdates":[{"goalId":"goal-interview-korin","status":"achieved","reason":"Korin was found dead in the back room of the dockyard tavern before the party could question him; the goal to interview him is no longer achievable as stated"}]}
```

### R7-04: Sugerencias de acción para el jugador (ES)
```json
{
  "suggestions": [
    {
      "label": "Empujar la puerta con el pie y entrar de golpe",
      "actionText": "Calzas la puerta entreabierta con el pie, enciendes la linterna y entras sin hacer más ruido, apostando por la sorpresa.",
      "tone": "bold"
    },
    {
      "label": "Usar la ganzúa para abrir del todo en silencio",
      "actionText": "Metes la ganzúa entre el marco y la hoja de la puerta, palpas los pestillos y la abres al centímetro para entrar sin que el chirrido del quicio delate tu presencia.",
      "tone": "cautious"
    },
    {
      "label": "Pegarse a la pared y espiar por la rendija",
      "actionText": "Te aprietas contra el muro frío, apartas apenas un dedo la puerta y miras por la rendija para identificar quién rasga la pluma antes de decidir si entrar o retroceder.",
      "tone": "cautious"
    }
  ]
}
```

### R7-05: Sugerencias de acción para el jugador (EN)
```json
{"suggestions":[{"label":"Slip to the ticket booth and eavesdrop on the agents' questions","actionText":"You peel away from the gangplank, circling behind the waiting passengers until you can hear what the uniformed agents are asking at the ticket booth.","tone":"cautious"},{"label":"Board the ferry now and hide below before the agents follow","actionText":"You duck under the rope and stride onto the ferry, keeping your pace casual but urgent, heading for the lower deck before anyone realizes you've left the line.","tone":"bold"},{"label":"Approach the ferryman and flash a bribe to force departure","actionText":"You press a coin into the ferryman's palm and lean in close. 'Cast off before the fog clears — or before the men behind me finish their list.'","tone":"bold"}]}
```

