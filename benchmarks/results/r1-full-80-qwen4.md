# R1 Validation Report: `full-80` (Qwen4-35B-A3B-Uncensored)

- **Full engine (Part 3 + Goal Checks + Suggestions):** `True`
- **Total turns:** 80
- **Total elapsed:** 00:42:22
- **Turn 1 cold TTFT:** 5364 ms (`prompt=2172`, `cache=1415`)
- **Warm turns (2..80) avg cache hit:** 97,2%
- **Warm turns avg TTFT:** 2355 ms (max 2680 ms)
- **Avg completion speed:** 18,2 tok/s
- **Final prompt tokens:** 31.415 (cached: 31.153)
- **Suggestions valid (2-3 items):** 79/80

## Final Goal States

- `[g-01]` (Chapter / **Achieved**): Que Clara consiga ver u obtener el cuaderno de registros de compuertas (originalmente en la Oficina de Capitanía).
  - Postpone reason: Clara ha evitado deliberadamente pisar la Oficina de Capitanía y no ha preguntado por el cuaderno original. En su lugar, ha optado por investigar por vías indirectas (testimonios, chatarreros, estibadores). El cuaderno sigue en posesión de Anselmo Rueda, accesible solo si Clara cambia de rumbo. | Resume hint: Clara puede conseguir el cuaderno de registros de Capitanía si convence a Anselmo, si lo roba, si Tomás le entrega su fotocopia, o si el capitán lo saca para controlar la narrativa.
  - Close reason: Anselmo ha desabrochado el impermeable, roto la costura del forro y entregado a Clara el cuaderno auténtico de registros cosido en el interior. Clara lo tiene en la mano, goteando bajo la lluvia. El objetivo —obtener el cuaderno de registros— se ha cumplido claramente.
- `[g-02]` (Chapter / **Achieved**): Que Clara descubra que Tomás Varo desmontó y vendió válvulas de bronce de la esclusa norte.
  - Close reason: Nini Sáez confirma explícitamente que Tomás desmontó las válvulas V-200 de bronce, que Darío (sobrino de Fermín) las cargó en un camión, y que Anselmo las vendió a través del almacén del Polígono de Marea Baja. El albarán falsificado fue encontrado y leído. La verdad sobre el desmontaje y la venta está clara.
- `[g-03]` (Story / **Achieved**): Que Clara decida qué hacer con la verdad sobre el sabotaje de la esclusa antes del toque de queda de las 22:00.
  - Close reason: Clara ha reunido todas las piezas: el cuaderno auténtico, la confesión de Tomás sobre las válvulas, la admisión de Anselmo sobre la venta del bronce, la ubicación del almacén de Fermín, y la firma duplicada con las iniciales C.R. Ha estabilizado la esclusa (presión en 4,5), ha cerrado la caseta con su llave maestra, y ha impuesto una condición clara a Anselmo: dimisión sobre la mesa de Capitanía antes del amanecer o el registro se hace público. Se aleja del Muelle Norte mientras suena la sirena de las diez, con las pruebas a buen recaudo y una decisión tomada. El objetivo narrativo de decidir qué hacer con la verdad antes del toque de queda se ha cumplido.

## Periodic Goal Checks

### At Turn 10 (cache=5944/312, TTFT=2508 ms)
- `g-01` -> **progress**: Clara ha inspeccionado la caseta de válvulas y confirmado la manipulación física del tramo de tubería, pero aún no ha accedido al cuaderno de registros original en Capitanía. Anselmo lo menciona y lo lleva encima (forro del impermeable), lo que abre una nueva vía de acceso sin necesidad de entrar a la oficina. El objetivo sigue activo: falta obtener el documento. (resume: Retomar cuando Clara encuentre una forma de conseguir el cuaderno: confrontar a Anselmo en la taberna, robarlo en Capitanía, o convencer a Tomás de que saque la copia o el original.)
- `g-02` -> **progress**: Tomás ha admitido que el tramo de tubería faltaba y que la presión ya estaba baja antes de su revisión de las 18:15. Se han confirmado marcas de llave inglesa fina (no suya) en los pernos. Tomás sabe más de lo que admite pero aún no se ha confirmado que sea él quien desmontó y vendió las válvulas; podría ser un cómplice o el único culpable. Falta la revelación concreta del motivo y la venta. (resume: Retomar cuando aparezca evidencia directa (testimonio de un chatarrero, facturas, el tramo robado) o cuando Tomás confiese bajo presión.)
- `g-03` -> **keep**: El toque de queda a las 22:00 sigue vigente como límite temporal. Son las 19:23 aproximadamente. Clara aún no ha reunido información suficiente para tomar una decisión final. El objetivo sigue activo y pendiente de cumplirse en los últimos compases del capítulo.
### At Turn 20 (cache=9846/312, TTFT=2514 ms)
- `g-01` -> **postpone**: Clara ha evitado deliberadamente pisar la Oficina de Capitanía y no ha preguntado por el cuaderno original. En su lugar, ha optado por investigar por vías indirectas (testimonios, chatarreros, estibadores). El cuaderno sigue en posesión de Anselmo Rueda, accesible solo si Clara cambia de rumbo. (resume: Clara puede conseguir el cuaderno de registros de Capitanía si convence a Anselmo, si lo roba, si Tomás le entrega su fotocopia, o si el capitán lo saca para controlar la narrativa.)
- `g-02` -> **progress**: Clara ha reunido fuerte evidencia indirecta: el tramo de tubería desenroscado, las marcas finas de llave inglesa, las llaves de bronce compradas por Tomás, el Renault gris con cajas de bronce, el camión blanco hacia la Marea Baja, y el almacén de Fermín. La conexión con Tomás es casi concluyente pero aún no hay confesión ni prueba material directa (como el cuaderno de registros o una confesión).
- `g-03` -> **progress**: Clara ha definido su estrategia de investigación (ir por los estibadores, no por Capitanía) y ha salido hacia los astilleros para hablar con Nini Sáez. La decisión final sobre qué hacer con la verdad sigue pendiente, pero el reloj corre: queda algo más de una hora antes del toque de queda.
### At Turn 30 (cache=13957/314, TTFT=2568 ms)
- `g-01` -> **activate**: Nini confirma que Anselmo lleva el cuaderno original cosido en el forro del impermeable. Clara ya no necesita entrar en la Oficina de Capitanía: el cuaderno está en el cuerpo del capitán, frente a ella en el muelle. El objetivo se reactiva con un nuevo enfoque: obtener el cuaderno de las manos de Anselmo Rueda. (resume: Clara puede exigir a Anselmo que saque el cuaderno cosido en el forro, o encontrar una forma de arrebatárselo o convencerle de entregarlo antes del toque de queda.) (new goal: Que Clara consiga ver u obtener el cuaderno de registros cosido en el forro del impermeable de Anselmo Rueda.)
- `g-02` -> **achieve**: Nini Sáez confirma explícitamente que Tomás desmontó las válvulas V-200 de bronce, que Darío (sobrino de Fermín) las cargó en un camión, y que Anselmo las vendió a través del almacén del Polígono de Marea Baja. El albarán falsificado fue encontrado y leído. La verdad sobre el desmontaje y la venta está clara.
- `g-03` -> **progress**: Clara ha confrontado a Anselmo directamente, le ha mencionado las piezas de bronce y la discrepancia de los registros. Anselmo ha admitido parcialmente ('el agua miente menos que el papel') y ha mencionado a su padre, revelando que conoce el pasado de Clara. La decisión final de Clara sobre qué hacer con la verdad sigue pendiente, pero la conversación con Anselmo está en curso y la presión temporal avanza (8:05, quedan 1h55m).
### At Turn 40 (cache=17632/271, TTFT=2382 ms)
- `g-01` -> **achieve**: Anselmo ha desabrochado el impermeable, roto la costura del forro y entregado a Clara el cuaderno auténtico de registros cosido en el interior. Clara lo tiene en la mano, goteando bajo la lluvia. El objetivo —obtener el cuaderno de registros— se ha cumplido claramente.
- `g-03` -> **progress**: Clara ha reunido piezas clave: el cuaderno auténtico, la confesión de Tomás sobre las válvulas escondidas, la admisión de Anselmo sobre el robo y la venta, y la ubicación de las copias amañadas en Capitanía. Sin embargo, la decisión final de qué hacer con toda esa verdad —denunciar, negociar, reconstruir la esclusa, exponer públicamente— sigue sin tomarse. Queda menos de dos horas para el toque de queda y Anselmo acaba de revelar que hay más pruebas en su despacho. El objetivo sigue Active con avance sustancial.
### At Turn 50 (cache=21173/229, TTFT=2435 ms)
- `g-03` -> **progress**: Clara ha reunido casi toda la evidencia: cuaderno auténtico, confesión de Tomás, admisión de Anselmo, válvulas localizadas en la escala, tubería sumergida, purga manipulada, quinta marca sin fecha en la Alfa, herramientas bajo la rejilla. Sabe que la inundación amenazaría el muelle viejo y la Lonja Sur. Sabe que Anselmo tiene la llave del cajón con las copias amañadas y fotos. Sabe que quedan menos de dos horas. Pero aún no ha tomado una decisión final sobre qué hacer con toda la verdad: si cerrar la válvula, si ir a por el cajón de Capitanía, si confrontar a Fermín, si llamar a los estibadores, o alguna combinación. El objetivo sigue activo y con avance sustancial. (resume: Retomar cuando Clara decida el curso de acción final: cerrar la válvula manualmente, ir al cajón de Capitanía, confrontar a Fermín en la Marea Baja, o alguna combinación antes de las 22:00.)
### At Turn 60 (cache=24855/229, TTFT=2461 ms)
- `g-03` -> **progress**: Clara ha reunido casi toda la evidencia (cuaderno auténtico, confesión de Tomás, albarán quemado, válvulas localizadas, complicidad de Anselmo admitida, Fermín en el almacén) y ha ofrecido a Tomás una salida con su nombre en segundo plano. Sin embargo, la decisión final sobre qué hacer con toda la verdad —reinstalar las válvulas, qué hacer con Anselmo, si hay o no autoridad portuaria— aún no se ha tomado. Queda menos de una hora y dos minutos para el toque de queda. La presión sigue cayendo y la pleamar sube. El objetivo sigue activo con avance sustancial. (resume: Clara debe decidir el curso de acción final: reinstalar las válvulas, gestionar el cuaderno, y determinar el papel de cada implicado antes de las 22:00.)
### At Turn 70 (cache=28505/229, TTFT=2440 ms)
- `g-03` -> **progress**: Clara ha reunido toda la evidencia (cuaderno auténtico, confesión de Tomás, admisión de Anselmo, válvulas V-200 localizadas e inspeccionadas, presión estabilizada a 4,5) y ha obtenido la condición de dimisión de Anselmo para mañana por la mañana. Sin embargo, la decisión final sobre qué hacer con la verdad —dimita o se hace pública— aún no se ha sellado de forma explícita, y faltan 41 minutos para el toque de queda. El objetivo sigue activo pero con avance sustancial. (resume: Retomar cuando el toque de queda cierre los accesos al dique y Clara tenga que decidir si acepta la dimisión de Anselmo, la hace pública, o negocia un término intermedio antes de las 22:00.)
### At Turn 80 (cache=31492/229, TTFT=2512 ms)
- `g-03` -> **achieve**: Clara ha reunido todas las piezas: el cuaderno auténtico, la confesión de Tomás sobre las válvulas, la admisión de Anselmo sobre la venta del bronce, la ubicación del almacén de Fermín, y la firma duplicada con las iniciales C.R. Ha estabilizado la esclusa (presión en 4,5), ha cerrado la caseta con su llave maestra, y ha impuesto una condición clara a Anselmo: dimisión sobre la mesa de Capitanía antes del amanecer o el registro se hace público. Se aleja del Muelle Norte mientras suena la sirena de las diez, con las pruebas a buen recaudo y una decisión tomada. El objetivo narrativo de decidir qué hacer con la verdad antes del toque de queda se ha cumplido.

## Telemetry Table (Sampled / All Turns)

| Turn | Prompt tok | Cached tok | Cache % | TTFT (ms) | Gen tok | Gen tok/s | Sug |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 1 | 2172 | 1415 | 65.1% | 5364 | 392 | 17.7 | 2 |
| 2 | 2604 | 2269 | 87.1% | 2471 | 371 | 17.7 | 3 |
| 3 | 3010 | 2679 | 89.0% | 2232 | 423 | 18.1 | 3 |
| 4 | 3473 | 3137 | 90.3% | 2279 | 381 | 18.0 | 3 |
| 5 | 3891 | 3557 | 91.4% | 2450 | 331 | 18.4 | 3 |
| 6 | 4271 | 3927 | 91.9% | 2196 | 353 | 18.2 | 3 |
| 7 | 4667 | 4329 | 92.8% | 2501 | 330 | 18.5 | 3 |
| 8 | 5050 | 4702 | 93.1% | 2214 | 320 | 18.3 | 0 |
| 9 | 5418 | 5075 | 93.7% | 2308 | 444 | 17.8 | 3 |
| 10 | 5908 | 5567 | 94.2% | 2300 | 330 | 18.3 | 3 |
| 11 | 6294 | 5944 | 94.4% | 2302 | 406 | 18.0 | 3 |
| 12 | 6735 | 6403 | 95.1% | 2289 | 383 | 18.0 | 3 |
| 13 | 7161 | 6824 | 95.3% | 2248 | 347 | 18.0 | 3 |
| 14 | 7555 | 7213 | 95.5% | 2265 | 313 | 18.2 | 3 |
| 15 | 7915 | 7573 | 95.7% | 2296 | 386 | 18.0 | 3 |
| 16 | 8346 | 8006 | 95.9% | 2300 | 309 | 18.4 | 3 |
| 17 | 8693 | 8360 | 96.2% | 2248 | 376 | 18.0 | 3 |
| 18 | 9114 | 8774 | 96.3% | 2287 | 309 | 18.3 | 3 |
| 19 | 9462 | 9128 | 96.5% | 2333 | 310 | 18.5 | 3 |
| 20 | 9809 | 9476 | 96.6% | 2427 | 332 | 18.0 | 2 |
| 21 | 10308 | 9846 | 95.5% | 2419 | 305 | 18.5 | 3 |
| 22 | 10662 | 10188 | 95.6% | 2508 | 510 | 18.0 | 3 |
| 23 | 11225 | 10747 | 95.7% | 2376 | 380 | 18.0 | 3 |
| 24 | 11645 | 11180 | 96.0% | 2610 | 379 | 18.2 | 3 |
| 25 | 12069 | 11599 | 96.1% | 2483 | 425 | 18.6 | 3 |
| 26 | 12540 | 12069 | 96.2% | 2385 | 438 | 18.5 | 3 |
| 27 | 13022 | 12553 | 96.4% | 2397 | 300 | 18.3 | 3 |
| 28 | 13369 | 12897 | 96.5% | 2436 | 366 | 18.6 | 3 |
| 29 | 13777 | 13310 | 96.6% | 2477 | 291 | 18.9 | 3 |
| 30 | 14109 | 13643 | 96.7% | 2453 | 273 | 18.5 | 3 |
| 31 | 14254 | 13957 | 97.9% | 2318 | 300 | 18.1 | 3 |
| 32 | 14599 | 14297 | 97.9% | 2215 | 319 | 18.3 | 3 |
| 33 | 14955 | 14661 | 98.0% | 2266 | 340 | 18.1 | 2 |
| 34 | 15332 | 15038 | 98.1% | 2374 | 238 | 17.8 | 3 |
| 35 | 15614 | 15313 | 98.1% | 2356 | 311 | 18.3 | 3 |
| 36 | 15969 | 15668 | 98.1% | 2356 | 362 | 18.3 | 3 |
| 37 | 16367 | 16074 | 98.2% | 2253 | 310 | 18.0 | 3 |
| 38 | 16725 | 16420 | 98.2% | 2300 | 305 | 18.1 | 3 |
| 39 | 17077 | 16773 | 98.2% | 2344 | 353 | 18.3 | 3 |
| 40 | 17473 | 17172 | 98.3% | 2406 | 416 | 18.2 | 3 |
| 41 | 17892 | 17632 | 98.5% | 2230 | 297 | 18.2 | 3 |
| 42 | 18229 | 17971 | 98.6% | 2313 | 375 | 17.8 | 3 |
| 43 | 18641 | 18386 | 98.6% | 2490 | 293 | 18.3 | 3 |
| 44 | 18975 | 18716 | 98.6% | 2306 | 302 | 18.0 | 3 |
| 45 | 19310 | 19059 | 98.7% | 2268 | 262 | 17.2 | 3 |
| 46 | 19615 | 19354 | 98.7% | 2394 | 343 | 18.4 | 3 |
| 47 | 19993 | 19740 | 98.7% | 2304 | 275 | 18.4 | 2 |
| 48 | 20306 | 20050 | 98.7% | 2301 | 330 | 17.9 | 3 |
| 49 | 20670 | 20418 | 98.8% | 2341 | 353 | 18.0 | 3 |
| 50 | 21066 | 20805 | 98.8% | 2318 | 325 | 18.0 | 3 |
| 51 | 21429 | 21173 | 98.8% | 2325 | 486 | 18.1 | 3 |
| 52 | 21952 | 21697 | 98.8% | 2318 | 244 | 17.7 | 3 |
| 53 | 22239 | 21978 | 98.8% | 2382 | 335 | 18.2 | 3 |
| 54 | 22611 | 22356 | 98.9% | 2476 | 335 | 18.1 | 3 |
| 55 | 22985 | 22728 | 98.9% | 2358 | 316 | 18.2 | 3 |
| 56 | 23338 | 23083 | 98.9% | 2296 | 359 | 18.0 | 3 |
| 57 | 23736 | 23479 | 98.9% | 2311 | 327 | 17.7 | 3 |
| 58 | 24103 | 23845 | 98.9% | 2315 | 293 | 18.6 | 3 |
| 59 | 24430 | 24178 | 99.0% | 2316 | 258 | 16.5 | 3 |
| 60 | 24725 | 24470 | 99.0% | 2310 | 348 | 18.4 | 3 |
| 61 | 25108 | 24855 | 99.0% | 2420 | 470 | 18.3 | 3 |
| 62 | 25616 | 25360 | 99.0% | 2466 | 359 | 18.1 | 3 |
| 63 | 26014 | 25757 | 99.0% | 2297 | 349 | 18.2 | 3 |
| 64 | 26403 | 26145 | 99.0% | 2306 | 233 | 18.2 | 3 |
| 65 | 26672 | 26418 | 99.0% | 2384 | 329 | 18.1 | 3 |
| 66 | 27043 | 26783 | 99.0% | 2340 | 297 | 18.3 | 3 |
| 67 | 27373 | 27122 | 99.1% | 2276 | 345 | 18.1 | 3 |
| 68 | 27752 | 27500 | 99.1% | 2584 | 352 | 17.8 | 3 |
| 69 | 28137 | 27886 | 99.1% | 2373 | 272 | 18.1 | 3 |
| 70 | 28451 | 28191 | 99.1% | 2342 | 272 | 18.6 | 3 |
| 71 | 28758 | 28505 | 99.1% | 2311 | 303 | 18.2 | 3 |
| 72 | 29097 | 28843 | 99.1% | 2545 | 283 | 18.3 | 3 |
| 73 | 29411 | 29162 | 99.2% | 2393 | 228 | 18.4 | 3 |
| 74 | 29675 | 29421 | 99.1% | 2316 | 246 | 18.5 | 3 |
| 75 | 29956 | 29703 | 99.2% | 2343 | 333 | 18.6 | 3 |
| 76 | 30328 | 30071 | 99.2% | 2342 | 249 | 18.6 | 3 |
| 77 | 30615 | 30359 | 99.2% | 2368 | 171 | 18.4 | 3 |
| 78 | 30824 | 30568 | 99.2% | 2310 | 293 | 18.2 | 3 |
| 79 | 31152 | 30899 | 99.2% | 2285 | 219 | 18.4 | 3 |
| 80 | 31415 | 31153 | 99.2% | 2680 | 295 | 18.5 | 3 |

## Full Transcript

### Turn 0

**Narrador:** # La Esclusa de Sal

## Capítulo 1

---

La lluvia cae fina y constante sobre el Muelle Norte, del tipo que no moja de golpe sino que va empapando la piedra, el hierro, la ropa, hasta que uno deja de notarlo. Son las 19:15 y la esclusa norte respira mal. Se oye el chapoteo irregular del agua retenida en la cámara, más pesado de lo que debería, como si el nivel subiera sin que ninguna válvula lo explicara.

Las dos compuertas de hierro se alzan a ambos lados del dique: la Alfa, al exterior, con la mar de levante empujando contra ella; la Beta, al interior, quieta y oscura. Entre ambas, la maquinaria de bronce brilla de óxido y salitre. Una de las manivelas de apertura cuelga en un ángulo que no encaja con el resto del mecanismo.

A veinte metros, junto a la caseta de válvulas —candado de latón, puerta entornada—, Tomás Varo pace con el peso echado sobre la pierna buena. Cojea más de lo habitual. Cada pocos segundos mira su reloj, luego la esclusa, luego el camino de gravilla por el que ha venido. Lleva las manos en los bolsillos del mono azul y las saca, las vuelve a guardar. Se limpia los dedos en el pantalón sin dejar de mirar de reojo hacia la caseta.

Un camión de estibadores pasa por la dársena sin acelerar. Sus faros barren la niebla baja y proyectan sombras largas sobre el agua. La sirena de niebla suena a lo lejos, tres pulsaciones, se detiene, vuelve a sonar.

El muelle huele a gasóleo, salitre y lluvia fría. No hay nadie más.

### Turn 1
**Jugador:** Me ajusto la férula de la muñeca izquierda y examino el borde de la esclusa norte bajo la lluvia. ¿Cómo están las dos compuertas?

**Narrador:** Clara se acerca al borde del dique. La piedra está viscosa de musgo y la lluvia le golpea la nuca. Desde ahí, ambas compuertas se despliegan con una claridad que solo da la distancia.

La **Alfa**, la exterior, aguanta bien. El hierro está picado de óxido en los bordes, pero las bisagras conservan su grosor y el nivel del mar de levante la empuja con regularidad. Se oye el crujido metálico del agua luchando contra los bulones. El sistema de cierre funciona; la junta inferior apenas pierde.

La **Beta**, la interior, es otra cosa. La manivela de apertura superior cuelga torcida, a unos quince grados del eje vertical, como si alguien hubiera forzado el mecanismo y no hubiera conseguido completarlo. La cadena de elevación está destensada en un lado. Y en la base, donde el hierro se encuentra con la piedra del fondo, la lluvia arrastra un hilo de agua más oscuro, más caudaloso de lo normal: hay una fuga, pero no parece de la compuerta en sí —parece de algo conectado a ella, como una tubería o una válvula de derivación montada en la pared del dique.

Detrás de la manivela torcida, medio oculto por la sombra del propio mecanismo, se distingue un tramo de tubería de bronce. Un tramo. Como si le faltara un trozo.

Tomás Varo se cleared la garganta a diez metros. El crujido de la gravilla bajo su bota derecha.

—No es... —Se detiene. Traga saliva—. Yo estuve revisando la Alfa a las seis. La Alfa estaba bien. La Beta...

No termina. Mira hacia la caseta de válvulas.

*Sugerencias:* 1. Preguntarle a Tomás Varo qué revisó exactamente en la Beta antes de las seis.
2. Sacar la llave maestra de bronce y abrir la caseta de válvulas.
3. Acercarme a la tubería de bronce oculta tras la manivela torcida. | options_count_18_words_max

### Turn 2
**Jugador:** Saco mi llave de bronce con tres muescas y abro la caseta de válvulas para revisar el manómetro de presión.

**Narrador:** El candado de latón cede con un chasquido húmedo. La puerta de la caseta cruje al abrirse y suelta un olor a aceite viejo y metal frío.

Dentro, las paredes están forradas de tuberías de bronce que convergen en un grupo de válvulas manual. El manómetro principal —un disco de latón del tamaño de un plato— marca 2,1 atmospheres. Clara lo conoce de memoria: en régimen normal, la presión debería sostenerse entre 4,5 y 5. Está a menos de la mitad. La aguja tiembla apenas, buscando algo a lo que agarrarse.

A la derecha del manómetro, una segunda serie de tuberías desciende hacia el nivel del agua. Pero una de las uniones está abierta. No rota, no aflojada: abierta, como si alguien hubiera desenroscado un tramo completo con intención. Los bordes del raccorder son limpios, sin corrosión en el interior recién expuesto. El bronce desnudo tiene un brillo diferente al resto, más claro, como si llevase horas al aire.

Detrás de esa unión, en la pared, queda un espacio vacío del largo de un antebrazo. Un tramo de tubería. Falta.

Tomás Varo está justo en la puerta. Se le ve la garganta moverse.

—Yo hice una revisión a las seis —dice, y la voz le sale más alta de lo necesario—. La presión ya estaba baja, pero yo pensé que era... que podía ser un purgado normal, o sea, a veces pasa con la marea...

Se calla. Mira el hueco en la tubería. Vuelve a mirar a Clara.

*Sugerencias:* Preguntar a Tomás quién más tuvo acceso a la caseta desde la revisión de las seis. | Bajar por la escala metálica hasta la fuga de la Beta para examinar el punto exacto. | Salir del muelle y cruzar a la Lonja Sur a buscar respuestas con Inés Pardo.

### Turn 3
**Jugador:** Llamo a Tomás Varo para que se acerque. Le pregunto directamente qué ocurrió exactamente cuando cayó la presión.

**Narrador:** Tomás obedece. Da dos pasos hacia dentro de la caseta, desplaza el peso a la pierna izquierda, y se apoya en el marco con el hombro derecho. La lluvia le empapa el mono pero no parece verlo.

—A las seis y cuarto —empieza, y se frota los dedos con el pulgar—, yo estaba en la pasarela de la Beta haciendo el engrase de las bisagras, que es lo que toco cada quince días, y de repente... oí un silbido. Un silbido raro, no el del agua, sino como cuando pierdes aire en una manguera. Miré hacia abajo y la tubería... —Se toca la garganta— ...ya no estaba. El tramo. Faltaba.

Silencio. La sirena de niebla vuelve a sonar, dos pulsaciones esta vez.

—Yo bajé por la escala. Me agaché. Y vi el raccorder, y vi que estaba limpio, y pensé... pensé que podía ser una rotura por fatiga del metal, porque ese bronce ya tiene sus años, y la salitre... —Se interrumpe. Mira a Clara de frente por primera vez. Los ojos le bailan—. Pero yo no lo había desenroscado. Yo no había bajado a esa tubería en cuatro meses.

Lo dice rápido, casi atropellado, como si llevara la frase ensayada. Luego añade, más bajo:

—Y el manómetro. Yo lo vi a las seis y cuarto y ya marcaba dos, dos y algo. O sea... la presión ya había caído *antes* de que yo mirara el tramo.

Se pasa la mano derecha por la cabeza, dejándole el pelo pegado al cráneo.

—¿Quién puede haber abierto eso? La caseta tiene candado. Solo... —Se detiene otra vez. Mira el candado de latón colgando de la puerta.

*Sugerencias:* Bajar por la escala a la pared del dique y examinar de cerca el raccorder abierto y el tramo desaparecido. | Preguntar a Tomás Varo quién más tiene llave de la caseta de válvulas además de Clara. | Ir a la Oficina de Capitanía a consultar el registro de mantenimiento y ver quién firmó la última revisión.

### Turn 4
**Jugador:** Observo cómo camina Tomás hacia la caseta y le señalo las marcas frescas de llave inglesa en los pernos de bronce.

**Narrador:** Tomás se gira hacia los pernos. Clara se los señala: cuatro marcas frescas en el borde de bronce, paralelas, regulares. Huellas de llave inglesa. No óxido desprendido, no corrosión forzada. Alguien apretó y aflojó esos pernos con herramienta, y el metal reciente conserva un tono más pálido que el resto.

Tomás se agacha —mal, con la rodilla derecha protestando— y acerca la mano. La retira antes de tocar.

—Eso... —Se aclara la voz— ...esas marcas pueden ser de la última revisión. Yo uso una llave de doce, pero a veces los chiquilines de Capitanía cogen la inglesa grande y...

Se detiene. Porque la llave de doce deja una huella más ancha. Esas marcas son finas. Precisas. De alguien que supo lo que hacía.

—Pueden ser de cualquiera —añade, pero ya no convence ni a él.

Desde el camino de gravilla se oye un motor diésel que se aproxima. Faros bajos entre la niebla. Un coche de Capitanía, azul oscuro, se detiene a treinta metros del acceso al dique. La puerta del conductor se abre y un hombre bajo, ancho, de cincuentón con un impermeable azul marino de botones de latón, baja pisando los charcos sin prisa.

El capitán Anselmo Rueda levanta la mano en un saludo vago y sonríe, como si llegara a una visita agradable.

—¿Inspectora Nori? —Su voz suena clara sobre la lluvia—. Tomás dice que hay una avería. Vengo a ver si puedo ayudar en algo.

*Sugerencias:* Responder al capitán con cortesía y preguntarle qué sabe de la avería. | Ignorar al capitán y pedirle a Tomás que explique las marcas de la llave. | Mostrarle al capitán el tramo de tubería faltante y las marcas frescas de los pernos.

### Turn 5
**Jugador:** Le digo a Tomás que no me sirve su versión de 'desgaste normal'. Quiero saber quién firmó el mantenimiento de esta tarde.

**Narrador:** Tomás se queda con la mirada fija en las marcas de los pernos. La frase de "desgaste normal" queda colgando en el aire húmedo como un trapo sucio.

—El mantenimiento... —Se pasa la mano por la nuca—. El cuaderno de registros está en Capitanía. Yo apunto cada revisión, pero el original lo guarda el capitán. Yo solo tengo... tengo una copia en el bolsillo del mono, a veces.

Saca doblado en cuatro un papel mojado con grafito borroso. Las letras apenas se distinguen.

—Última entrada: hoy, 16:00. Puesta a punto de la manivela Beta. Firmado... —Entrecierra los ojos—. Firmado por mí.

Anselmo ya ha llegado al borde del dique. Camina despacio, sin prisa, con las manos a los bolsillos del impermeable. Se quita el gorro de lana y se abanica la frente con la mano.

—Inspectora Nori. —Extiende la mano, guantes de cuero oscuros—. Anselmo Rueda. Sé que nos conocimos en una junta de mareas en Huelva, hace... —Se detiene, sonríe— ...poco o mucho. —Se le iluminan los ojos—. ¿Llueve o ya está aquí? Me parece que la niebla ha bajado más que en mi última visita.

No pregunta por la avería. No mira la esclusa. Mira a Clara.

*Sugerencias:* Exigir a Anselmo el cuaderno original de mantenimiento de Capitanía y revisar la firma de hoy. | Preguntar a Tomás directamente quién más tenía acceso a la caseta de válvulas además de él. | Salir al encuentro de Anselmo y preguntarle qué sabía él de la avería antes de llegar.

### Turn 6
**Jugador:** Saco el reloj de plata de mi bolsillo por costumbre, miro la esfera sin esperar que me dé la hora real, y le pregunto a Tomás qué hora es ahora mismo.

**Narrador:** Clara saca el reloj. La esfera dice las 3:15, como siempre. Lo guarda sin mirarlo más.

Tomás consulta su propio reloj con un gesto mecánico, levantando la muñeca bajo la lluvia.

—Las siete y veint... —Mira un segundo más— ...veintidós. Las siete y veintidós.

Anselmo escucha sin interrumpir. Se ha quedado a tres metros, los pies plantados en la gravilla húmeda, el impermeable goteando. No ha entrado en la caseta. No ha mirado las compuertas. Pero oye.

—Interesante —dice el capitán, con esa voz suya de puerto, redondeada y cálida—. Veintidós horas. Yo salí de Capitanía a las siete en punto y he venido caminando desde el edificio, que son... —Calcula con los ojos— ...cinco minutos. A esa velocidad, la avería lleva apenas una hora. Y ya tiene la mitad del puerto entero movilizado. —Sonríe—. Las esclusas piden mucho, ¿verdad, Tomás?

Tomás no responde. Mira el papel mojado de su bolsillo como si fuera a desaparecer.

Anselmo se acerca un paso. Baja la voz, casi confidencial.

—¿Y bien? ¿Qué necesita la inspectora? ¿Papeleo? Porque tengo el cuaderno de registros... —Se toca el forro interior del impermeable, un gesto rápido, casi imperceptible— ...yo siempre lo llevo encima.

La sirena de niebla suena tres veces. Larga.

*Sugerencias:* Exigirle a Anselmo el cuaderno de registros original y comparar las firmas con la copia de Tomás. | Pedirle a Tomás que explique quién más tiene acceso a la caseta y por qué el tramo de tubería falta. | Bajar por la escala metálica hasta la tubería ausente y examinar la fuga desde el nivel del agua.

### Turn 7
**Jugador:** Miro el edificio de Capitanía al fondo del muelle y le pregunto a Tomás si el capitán Anselmo está dentro con los registros.

**Narrador:** Tomás traga saliva. Mira a Anselmo, luego el edificio de ladrillo gris al fondo del muelle, luego de nuevo a Clara.

—Los registros... —Se le seca la garganta—. El cuaderno original lo guarda el capitán en su oficina. En el archivador metálico del fondo, el de la izquierda. Yo tengo fotocopias, pero... —Se detiene, y por primera vez parece no un hombre nervioso sino un hombre atrapado—. Yo nunca he entrado a coger el original. Solo para anotar las revisiones, pero el cuaderno no se mueve de Capitanía.

Anselmo no se altera. Mantiene la sonrisa, las manos en los bolsillos. Pero Clara ve algo: le ha dado la espalda al edificio. Un paso más hacia ella. Como si quisiera que la conversación siguiera aquí, en la gravilla, entre la lluvia, lejos de los archivadores.

—Claro que sí —confirma el capitán, con un tono de confirmación que no le pertenece del todo—. El cuaderno está donde siempre. En mi cajón. —Se toca el forro interior del impermeable con la punta de los dedos, un gesto tan rápido que podría ser casual—. Aunque para lo que se necesita esta noche... —Se encoge de hombros— ...ya lo dirá la inspectora.

La lluvia espesa. El agua de la esclusa sube un centímetro, o eso parece.

Tomás mira su reloj otra vez. Las 7:23.

*Sugerencias:* Pedirle a Anselmo que saque el cuaderno de su forro ahora mismo, delante de todos. | Decirle a Tomás que abra la Beta y baje por la escala a inspeccionar la tubería desde abajo. | Proponer ir a Capitanía entre los tres a consultar el registro original de mantenimiento de hoy.

### Turn 8
**Jugador:** No pienso pisar la Oficina de Capitanía ni darle el gusto a Anselmo de controlar la conversación. Doy media vuelta y me marcho hacia la Taberna de la Lonja Sur.

**Narrador:** Clara gira sobre los talones. La gravilla cruje bajo sus botas. No dice adiós.

Anselmo no la detiene. Solo ladea la cabeza, un milímetro, como un pájaro que observa algo que se aleja.

—La Lonja Sur —dice, sin ninguna pregunta—. Buenas conversaciones allí, inspector...

Tomás se queda detrás, a dos metros, cojeando levemente sobre la gravilla. No intenta hablar. No intenta retenerla. Pero Clara lo oye respirar mientras la sigue con la mirada.

El camino del Muelle Norte a la Lonja Sur son diez minutos a pie por el perímetro de la dársena. La lluvia sigue fina y constante. A la izquierda, los veleros de recreo y las barcazas de carga tiemblan amarrados bajo sus fundas. A la derecha, el muro de la aduana. Faros naranjas al ras del agua.

A trescientos metros, la fachada de la Taberna de la Lonja Sur se enciende: un rectángulo cálido de luz amarilla, olor a fritura y cerveza que llega antes que el edificio. Desde dentro se oye el murmullo de las conversaciones, el golpe sordo de una caña contra el zinc, la tele apagada con el volumen alto.

La puerta está entornada. Del cristal esmerilado se adivinan siluetas inclinadas sobre cañas y dados.

### Turn 9
**Jugador:** Si alguien intenta detenerme para que suba a Capitanía, rechazo la invitación con sequedad y sigo caminando por el muelle sur hacia la taberna.

**Narrador:** Clara camina sin mirar atrás. Pero a cuarenta metros, los pasos de Anselmo se aceleran sobre la gravilla. No la alcanza del todo —mantiene una distancia de unos quince metros, como un perro guía educado— pero la voz llega nítida por encima de la lluvia:

—Inspectora. No es por desconfiar de usted. Es por que el cuaderno...

Clara no se detiene. La voz se apaga. Los pasos también. Anselmo se queda donde está, en el charco del muelle norte, con las manos en los bolsillos del impermeable. A través de la niebla, Clara lo ve girar sobre sí mismo y volver hacia Capitanía.

El camino a la Lonja Sur transcurre sin interrupciones. La dársena se estrecha, los amarres cambian de barcas de carga a veleros pequeños y remolcadores. El olor a fritura se hace más denso. Desde el cristal esmerilado de la taberna, un destello de la calefacción de quemadores de gas.

Clara empuja la puerta. El calor la golpea la cara. Humo de chipirones, cerveza derramada, la tele con el volumen alto. Ocho mesas ocupadas. Pescadores con los abrigos colgados del respaldo, estibadores con las manos rojas de jabón. Y al fondo, junto a la barra de zinc, una mujer de mediana edad puliendo un vaso con un paño mientras habla con un cliente sobre la marea de mañana.

Inés Pardo levanta la vista. El paño se detiene. Reconoce a Clara en un segundo.

—Pero si la inspectora Nori —suelta el vaso, lo deja en la barra— . Llevaba media hora esperando a que vinieras.

Se seca las manos. Sonríe sin dientes, torcida, como siempre.

—¿Caña o café? Y dime que es café, porque si me pides caña es que vienes a huir de algo.

*Sugerencias:* 1. Pedir café y preguntarle a Inés quién hizo la última revisión de la esclusa antes de Tomás.
2. Ir directo a la trastienda y coger la copia de la llave de la cafetera.
3. Sacar el papel mojado de Tomás y mostrárselo a Inés para que lo lea. | suggestion_1_text | suggestion_2_text

### Turn 10
**Jugador:** Entro en la Taberna de la Lonja Sur, me sacudo la lluvia del abrigo y me acerco a la barra para hablar con Inés Pardo.

**Narrador:** Clara se sacude el abrigo en el umbral. Inés ya tiene una jarra de café en la barra, humeante, y la empuja hacia ella sin esperar pedido.

—Café solo, dos azúcares. Desde el segundo en que me miraste. —Inés apoya los codos en el zinc y la estudia—. Tienes cara de tormenta. O de tormenta y de alguien que te persigue por el muelle. ¿Qué ha pasado en la esclusa?

Detrás de la barra, la cafetera de tresquemados burbujea. Inés le da la espalda un instante para encenderla y, al hacerlo, descorche la tapa del depósito con el dorso de la mano. Detrás de la cafetera, en la pared revocada, se ve el borde de una llave colgada de un clavo. La llave de la trastienda.

—Me han dicho que la presión ha caído de golpe —Inés vuelve a girar, cruza los brazos—. Tomás me mandó un mensaje a las siete. Dice que le han llamado de Capitanía y que hay avería en la Beta. —Frunce el nariz—. Tomás no llama a nadie. Tomás habla con las paredes. Así que cuando Tomás llama es que algo gordo pasa.

Se inclina sobre la barra, baja la voz.

—¿Y quién está moviendo los hilos? ¿Capitanía? —Lo dice como una pregunta, pero Inés no pregunta. Afirma.

*Sugerencias:* Preguntar a Inés qué supo Tomás antes de que llegara Anselmo al muelle. | Pedirle a Inés la llave de la trastienda y revisar el cuaderno de registros en Capitanía. | Ir a hablar con Tomás Varo a solas y preguntarle quién más tuvo acceso a la caseta.

### Turn 11
**Jugador:** Le pido a Inés un café solo bien cargado y le digo que prefiero enterarme de lo que pasa en el puerto por los estibadores, no por los despachos de Capitanía.

**Narrador:** Inés sirve el café. Se apoya en la barra y le dedica una sonrisa de oreja a oreja, satisfecha de que le hayan hecho la pregunta correcta.

—Pues le han dado bien. —Saca el paño y limpia un charco imaginario en el zinc—. Los estibadores son mis ojos. Te cuentan lo que ven, los capitanes te cuentan lo que les conviene.

Da una vuelta a la jarra con el índice. El café tiembla.

—Te van a gustar dos cosas. Primero: esta tarde, sobre las cinco, dos tipos que no son de aquí han estado en el Muelle Norte. Uno bajito, moreno, con chaqueta de cuero. El otro flaco, mayor, que fumaba como una chimenea. Preguntaban por la esclusa. Por el mantenimiento. —Inés frunce el nariz—. Ninguno de los dos es estibador. Ninguno tiene amarre en la dársena.

Sirve otra ronda para un cliente sin mirarlo. Sigue hablando con la voz baja, compinchera.

—Segundo: hace tres semanas, un chatarrero de la Ría Alta me compró como ochocientos kilos de bronce. Me lo dijo subiendo la caña, como quien no quiere la cosa. Ochocientos kilos de válvulas, tubos, racores. Bronce limpio, sin picar. —Mira a Clara de reojo—. Ochocientos kilos, Inés. ¿De dónde sacas ochocientos kilos de bronce de una esclusa industrial sin que se note?

Se seca las manos en el delantal.

—Yo lo digo porque la cafetera tiene una memoria horrible y yo no. Pero tú lo sabes mejor que yo. —Ladea la cabeza hacia el ventanal que da a los amarres—. ¿Vas a preguntar o me vas a dejar hablar?

*Sugerencias:* Preguntar a Inés por los nombres de los dos hombres que buscaron la esclusa. | Salir hacia el Muelle Norte a comprobar si falta bronce en las tuberías de la Beta. | Cruzar a Capitanía a por el cuaderno de registros antes de las 22:00.

### Turn 12
**Jugador:** Le pregunto a Inés quién estuvo cargando cajas pesadas cerca de la esclusa norte antes de las seis y media.

**Narrador:** Inés deja el paño sobre el hombro. Cruza los brazos. Piensa.

—Cajas pesadas... cerca de la esclusa norte... antes de las seis y media. —Golpea la barra con la uña—. Hay una cosa. El martes pasado, un camión sin matrícula trasera —un Renault gris, de esos de empresa— entró por la rampa de servicio del Muelle Norte. Yo lo vi porque estaba sentada justo donde hay mesa con vistas a los amarres, y la rampa se ve. Eran las cuatro y algo, luz todavía.

Se inclina hacia Clara. Baja la voz.

—Descargaron dos cajas. Pesadas, de las que dejan huella en la gravilla. Las subieron a la furgoneta y se fueron por la rampa en cinco minutos. Yo salí a por ellas porque pensaba que era material de la esclusa, y Tomás Varo estaba allí. Solo. Cargando una caja en la parte de atrás con cara de... —Inés imita una expresión de culpa— ...de quien le han pillado el chocolate. Me dijo que era material de mantenimiento nuevo. Me enseñó una etiqueta. Yo lo dejé estar.

Se pasa la mano por el pelo, cortísimo.

—Pero lo que cargó Tomás no eran cajas de repuesto. Eran piezas de bronce. Pesadas, limpias, con grasa nueva. Y el Renault gris... —Entrecierra los ojos— ...lo he visto otra vez esta tarde. Saliendo del Muelle Norte. A las siete, más o menos.

El ventanal tembla con la lluvia. Un trueno sordo, lejano.

—Eso es lo que sé yo —dice Inés, y bebe su propio café de un trago.

*Sugerencias:* Ir a por el Renault gris: pedir a Inés la matrícula o la descripción del camión y salir a buscarlo. | Interrogar a Tomás Varo sobre las cajas: sacarlo de la taberna y preguntarle directamente qué cargó en la furgoneta. | Entrar en la trastienda: usar la llave de la cafetera para revisar los registros de chatarra y el comprador del bronce.

### Turn 13
**Jugador:** Me froto la muñeca izquierda mientras escucho a Inés y le pregunto si ha visto a Tomás Varo gastar dinero de más esta semana.

**Narrador:** Inés suelta una carcajada corta, seca, sin sonido. Golpea el zinc con los nudillos.

—¿Gastar dinero? La mujer que te cagas. —Se rié otra vez, más baja—. Tomás Varo se gasta hasta el sudor. Pero esta semana... sí. Hay cosas.

Se aparta de la barra, mira hacia la trastienda, y vuelve con una servilleta arrugada que saca del delantal.

—El jueves pagó la ronda entera. Los estibadores me lo contaron porque yo estaba cobrando y no le vi la cara. Ni cinco euros. Pero Tomás no paga rondas. Tomás paga con "te lo debo del martes" y "la próxima me invitas tú". —Despliega la servilleta—. Y el viernes, Juan el Remolcador me dijo que Tomás le compró un juego de llaves nuevas en la ferretería de Laínez. Llaves de bronce, de las gruesas, de las que se usan para válvulas industriales. Me las enseñó en la mano como si fuera un juguete.

Inés deja la servilleta sobre la barra. Clara la mira: unas anotaciones con lápiz, números y palabras apenas legibles. Inés no se da cuenta de que las ha dejado ahí.

—Ocho euros cincuenta la unidad —dice Inés, y vuelve a su barra—. Para lo que cojea y para lo que gana, Tomás Varo no es hombre de comprar juguetes.

La cafetera vuelve a burbujear. El café de Clara se enfría.

*Sugerencias:* Ir a por el Renault gris: salir al muelle y buscar el camión antes del toque de queda. | Volver a la esclusa norte y revisar la fuga bajo la Beta con la llave maestra. | Preguntar a Inés por el chatarrero de la Ría Alta y el comprador del bronce.

### Turn 14
**Jugador:** Le pregunto a Inés si todavía guarda las llaves de la trastienda en su sitio de siempre, por si necesitamos hablar sin que nos oigan los marineros.

**Narrador:** Inés levanta la ceja. Mira hacia los clientes, que hablan bajo entre cañas y dados. Nadie les presta atención.

—Sí, sigo ahí. Detrás de la cafetera, como siempre. —Da un golpecito con el pulgar sobre el hombro—. La última vez que la usamos fue hace... dos años, cuando aquel tipo de la aduana vino a preguntarme por los amparos de la Lonja. Tú tenías la llave maestra de la esclusa en el bolsillo y yo la otra en el pelo. Éramos dos señoras rarísimas.

Se aparta de la barra. Coge la jarra de Clara, la vacía, y vuelve a servir. El movimiento es fluido, calculado.

—Son las siete y media, más o menos. Quedan dos horas y media para el toque de queda. —Inés lo dice sin dramatismo, como quien anota una hora de tren—. Si vamos a hablar de lo de Tomás y de Capitanía y de lo que sea, mejor ahora que no quede nadie en la barra.

Ya camina hacia la puerta de la trastienda. La abre. Detrás, un pasillo estrecho entre stacks de redes enrolladas, un cajón de madera y una mesa de hierro con dos sillas. Huele a sargazo seco y cera de地板.

—Pasa tú —dice, sujetando la puerta con el pie.

*Sugerencias:* Seguir a Inés a la trastienda y preguntarle qué sabe sobre el chatarrero de la Ría Alta y el bronce. | Salir de la taberna y volver al Muelle Norte a buscar el tramo de tubería que falta en la caseta. | Pedirle a Inés el nombre del estibador que vio al Renault gris salir del muelle a las siete.

### Turn 15
**Jugador:** Pasamos a la trastienda o a una mesa apartada. Le pregunto qué rumor corre sobre el capitán Anselmo y su trato con los chatarreros.

**Narrador:** La trastienda es un cubo de seis metros con una mesa de hierro y dos sillas de paja. Inés cierra la puerta, mete el cerrojo, y se sienta enfrente. Cruza las piernas. La luz de la barra entra por una rendija bajo la puerta.

—El capitán Anselmo y los chatarreros —repite Inés, y le da la vuelta a la frase como quien prueba una moneda—. A eso vas.

Bebe. Pone la jarra en la mesa.

—Anselmo es así de arriba: sonríe, te llama "inspectora", te ofrece café. Pero tiene un punto. Le gusta el bronce. —Inés se inclina sobre la mesa y baja la voz—. El año pasado, un chatarrero de Cádiz —el de la chabola azul, el que tiene el perro tuerto— me dijo que Anselmo le compraba material de desguace del puerto a precio de chatarra sucia. Válvulas, racores, tubería. Lo revendía en la costa de Portugal, me dijo él, que habla mucho cuando le pagan. Yo no le creí del todo. Pero lo que sí sé...

Le da un golpecito al borde de la mesa con el índice.

—...es que Anselmo no necesita chatarrero. Anselmo tiene el puerto. Tiene las llaves. Tiene los registros. Tiene a Tomás que le mira como un perro a su dueño. —Inés entrecierra los ojos—. Y el día que el bronce del puerto empieza a faltar, ¿quién firma el inventario?

El silencio en la trastienda es total. Solo se oye la tele de la barra, amortiguada por la puerta, y la lluvia contra el cristale.

*Sugerencias:* Ir a por el cuaderno de registros original a la Oficina de Capitanía, ahora que sé que Anselmo lo lleva encima. | Salir al Muelle Norte a inspeccionar la tubería de bronce que falta antes de que el agua nos gane. | Buscar a los dos tipos que vi Inés esta tarde: preguntar a los estibadores por el moreno de chaqueta de cuero.

### Turn 16
**Jugador:** Le enseño mi llave de tres muescas a Inés y le explico que las piezas que faltan en la esclusa no se rompen solas.

**Narrador:** Clara saca la llave del bolsillo. La deja sobre la mesa de hierro. El bronce de las muescas brilla débilmente bajo la rendija de luz.

—Tres muescas —dice Inés, cogiéndola, girándola entre los dedos—. Exactamente como la de la trastienda, pero más corta.

Clara le explica. Breve. Sin rodeos: el tramo de tubería que falta en la Beta, la unión recién desenroscada, el bronce limpio. Las piezas no se rompen solas. Alguien las desmontó con herramienta y se las llevó.

Inés deja la llave en la mesa. No la suelta. La mantiene con dos dedos, como si pesara más de lo que debería.

—Entonces Tomás no solo cojea —dice, y no hay burla en la voz, sino algo más duro—. Y el chatarrero del jueves no pagó ochocientos kilos por adorno.

Se levanta. Pone la llave de vuelta en el bolsillo del delantal. Mira la puerta de la trastienda.

—Quedan dos horas y media, Clara. —No la llama "inspectora". La llama Clara—. Tomás tiene el cuaderno de fotocopias. Anselmo tiene el original. Y los dos están en el Muelle Norte ahora mismo, o volviendo. —Se gira— ¿Qué quieres hacer?

*Sugerencias:* Ir a por el cuaderno original en la Oficina de Capitanía antes del toque de queda. | Buscar a Tomás Varo ahora, en el Muelle Norte, y confrontarle con lo del bronce. | Seguir a Anselmo y ver adónde va con el cuaderno en el forro del impermeable.

### Turn 17
**Jugador:** Pregunto si algún estibador vio salir un carro o una barcaza hacia los astilleros antes de la avería.

**Narrador:** Inés se apoya en la mesa de hierro. Golpea el borde con las yemas de los dedos, dos veces, como contando.

—Carros, barcazas, astilleros... —Cierra los ojos un instante. Los abre—. El muelle norte tiene una salida por la rampa de servicio y otra por el portillón de popa, que da al canal de los Astilleros Viejos. El portillón lo usan los barcos de arrastre, pero los estibadores de la Lonja Sur también lo cruzan a veces para ir a la taberna por atajo.

Se muerde el labio. Piensa.

—Hay uno. Paco "el Remolcador", no, ese es el que me habló de las llaves. Es otro: **Nini Sáez**, el que empuja la carretilla eléctrica más vieja del puerto. Nini está siempre en el Muelle Norte desde las cuatro y media porque coge el turno de tarde y luego viene aquí a por su caña. —Inés mira a Clara de frente—. Nini vio todo. Nini lo ve todo y no habla con nadie porque habla con la tele. Pero Nini no miente.

Se endereza.

—El jueves, cuando cargaron las cajas, Nini dijo que el Renault gris salió por la rampa de servicio. Pero hoy... —Vacila—. Hoy no lo sé. Podría haber salido por el portillón. Podría haber salido en cualquier cosa.

Mira el reloj de pulsera. Las 7:38.

—Nini está en su caseta del Muelle Norte, junto al portillón. O ha estado. No sé si ha salido ya hacia aquí.

*Sugerencias:* Ir a la caseta de Nini Sáez en el portillón y preguntarle qué vio salir antes de la avería. | Volver al Muelle Norte y pedirle a Anselmo el cuaderno original de registros de Capitanía. | Buscar a Tomás Varo a solas y confrontarle con lo del bronce, las llaves y el Renault gris.

### Turn 18
**Jugador:** Miro por la ventana hacia el muelle para comprobar cuánto tiempo queda antes del toque de queda y pregunto si la patrulla ya está cerrando los accesos.

**Narrador:** Inés se levanta y se asoma por la ventana de la trastienda. El cristal está empañado. La limpia con la manga del delantal y mira hacia la dársena.

La luz es más azul que naranja. Las farolas del Muelle Sur parpadean. En el extremo occidental de la dársena, donde el canal se estrecha hacia los astilleros viejos, se ve un haz de luz barrer el agua: la patrulla portuaria, la lancha blanca con la franja reflectante, recorriendo el perímetro.

—La patrulla ya está dando la vuelta —dice Inés, sin apartar los ojos de la ventana—. Cada hora y media. La pasada sonó a las siete y poco. La próxima... —Calcula— ...a las ocho y media, más o menos. Y a las ocho menos cuarto empiezan a cerrar los portillones uno a uno. El primero que cierran es el de los Astilleros Viejos. —Se gira— Queda una hora y veinte para que todo quede cerrado.

Fuera, la sirena de niebla suena. Dos pulsaciones. Se apaga.

Inés mira el reloj de la barra que se ve por la puerta entreabierta.

—Siete y cuarenta. —Vuelve a sentarse. Apoya los codos en la mesa—. Una hora y veinte, Clara. ¿Qué quieres hacer?

*Sugerencias:* Ir a la caseta de Nini Sáez junto al portillón para preguntarle qué vio salir. | Volver al Muelle Norte y confrontar a Anselmo y Tomás con lo que Inés sabe. | Pedirle a Inés que me consiga el cuaderno de registros original de Capitanía.

### Turn 19
**Jugador:** Le pido a Inés que me diga el nombre del comprador o del almacén donde suelen acabar las piezas de bronce del puerto.

**Narrador:** Inés se queda quieta. Mira la puerta de la trastienda, luego a Clara. Baja la voz hasta un susurro.

—El comprador, ¿dices? —Se pasa la mano por la nuca—. Yo no le he visto la cara. Pero sé a dónde va el bronce. —Se inclina—. El chatarrero de Cádiz, el del perro tuerto, tiene un almacén en el Polígono de la Marea Baja, nave siete. Lo regenta un sobrino suyo, un tipo mudo que se llama Fermín. No habla con nadie. Pero paga en efectivo y recoge en cajas de madera sin etiqueta.

Inés deja correr un instante.

—El jueves, cuando Tomás pagó la ronda, uno de los estibadores —Nini, el de la carretilla— dijo que vio un camión blanco entrar en el Polígono de la Marea Baja esa tarde. Camión blanco, sin logotipo. Del Muelle Norte a la Marea Baja son doce minutos.

Se calla. Mira a Clara con una expresión que no es miedo sino advertencia.

—Eso es lo que yo sé. Lo que yo he visto. —Traga saliva—. Pero si tú vas a llamar a la puerta de Fermín a las ocho de la noche con una llave maestra en el bolsillo... —Entrecierra los ojos— ...asegúrate de saber qué hay al otro lado.

*Sugerencias:* Ir al Muelle Norte a por Nini Sáez antes de que la patrulla cierre los portillones. | Conducir al Polígono de la Marea Baja y confrontar a Fermín en la nave siete. | Volver a Capitanía y exigirle a Anselmo el cuaderno original de registros.

### Turn 20
**Jugador:** Salgo de la taberna por la puerta lateral y camino en silencio bordeando las redes hacia la zona de los astilleros.

**Narrador:** La puerta lateral de la Lonja Sur da a un callejón entre redes y cajas de isopor. Clara la empuja y sale. El aire huele a sargazo y diésel. La lluvia ha engordado pero sigue beinga.

Bordea las pilas de redes hacia el sur. A la derecha, los astilleros viejos: tres naves de chapa con los portillos abiertos, dentro la silueta inmóvil de un pesquero cascarón. El canal se estrecha. El agua está negra, sin reflejos. La patrulla portuaria ya no se ve, pero se oye su motor lejano, un rugido que se apaga.

El camino bordea la dársena por el muro de piedra. A cada veinte metros, una farola parpadea. Las sombras de Clara se estiran y encogen sobre los charcos.

A trescientos metros, el portillón de los Astilleros Viejos: una verja de hierro con una cadenilla y un candado. Está cerrado. La patrulla ha pasado ya por aquí. Pero junto al portillón, aparcada de costado bajo un toldo de lona, hay una carretilla eléctrica de la que cuelga un casco de pintura verde desportillada.

Nini Sáez está sentado en la carretilla, con la espalda contra el mango, mirando el agua. Fuma. El cigarro es una brasa naranja en la penumbra.

No ha visto a Clara todavía.

*Sugerencias:* 1. Acercarme a Nini Sáez y preguntarle directamente qué vio salir del Muelle Norte hoy.
2. Abrir la cadenilla del portillón y comprobar si el canal de los Astilleros Viejos tiene marcas de paso reciente.
3. Volver al Muelle Norte por la dársena y buscar a Tomás Varo antes de que Capitanía cierre los accesos. | 1. Interpelar a Nini Sáez desde la sombra y preguntarle qué vio salir por el portillón hoy.
2. Forzar la cadenilla del portillón y cruzar al canal de los Astilleros Viejos a pie.
3. Regresar al Muelle Norte a pie por el muro para interceptar a Tomás Varo o al capitán antes del toque de queda.

### Turn 21
**Jugador:** Busco huellas de carretilla o restos de aceite hidráulico en el suelo húmedo cerca de los almacenes.

**Narrador:** Clara se agacha junto al portillón. La lluvia empapa el suelo de hormigón, pero bajo la carretilla de Nini el hormigón está más seco que el resto: alguien ha parado ahí hacía poco.

En la gravilla junto a la rampa de acceso a los astilleros, las huellas. No son de botas. Son de neumático: dos estrías paralelas, finas, de carretilla eléctrica. Van del portillón hacia el muro, luego giran hacia el sur, siguiendo la dársena. Están húmedas en el fondo, secas en los bordes. Recientes. Menos de una hora.

Y junto a la segunda huella, un charco pequeño. Clara se acerca. Toca el charco con la punta de la bota. Denso, viscoso. Aceite hidráulico. No de la carretilla —esa tiene fuga de batería, no de hidráulico—, sino de una pieza desmontada. De una válvula.

El charco tiene un brillo irisado, aceitoso, que la lluvia no ha conseguido dispersar.

Nini Sáez, a tres metros, se quita el cigarro de la boca. Ve la carretilla. Ve a Clara agachada junto a las huellas.

—¿Quién anda ahí? —La voz sale rasposa, como si no la usara desde la mañana.

*Sugerencias:* Hablar con Nini y preguntarle qué vio salir por el portillón esta tarde. | Seguir las huellas de aceite hidráulico hacia el sur, dirección al Polígono de la Marea Baja. | Volver al Muelle Norte y pedirle cuentas a Tomás Varo frente a testigos.

### Turn 22
**Jugador:** Al encontrar a Tomás Varo o algún papel de transporte sospechoso cerca del cobertizo, cojo el albarán falsificado que intenta ocultar y lo leo despacio.

**Narrador:** Nini Sáez se queda mirando a Clara desde la carretilla. El cigarro le tiembla entre los dedos. Pero antes de que Clara responda, baja la vista hacia el suelo. Entre la gravilla y el muro del cobertizo de los astilleros, medio oculto por una lámina de chapa que el viento ha desprendido, hay un trozo de papel. Un albarán. El agua de la lluvia le da de lado, pero el papel está protegido bajo la chapa.

Clara se agacha. Lo desliza. El papel es un tiquet de impresión térmica, esos que se borran con la humedad. Pero este está plastificado —envuelto en un plástico fino de encuadernador, como los que usa la oficina para guardar facturas— y aún se lee.

Clara lo despliega. La letra es pequeña, mecánica, de impresora. Dice:

**TRANSPORTES MAREA BAJA S.L.**
Albarán nº 0047 — 22/03
Remitente: T. Varo (Mantenimiento Puerto Salobre)
Destinatario: Fermín (Almacén Nave 7, Polígono Marea Baja)
Contenido: 6 válvulas de dilatación tipo V-200, bronce, 140 kg
Fecha emisión: 18:05

Clara lo lee dos veces. La hora de emisión: 18:05. Veinticinco minutos antes de la avería oficial de las 18:30.

Nini se ha puesto de pie. Cojea —no como Tomás, sino peor, como si el hierro le hubiera entrado en la rodilla— y da dos pasos.

—Eso lo vi yo salir de la papelera de Capitanía —dice Nini, y la voz le sale más clara de lo que esperaba—. El jueves. Lo tiró un tipo. No Tomás. El moreno de la chaqueta de cuero. —Se toca la barbilla, barba de tres días—. Pero la firma del albarán... —Se inclina— ...esa T. Varo es la misma letra que la de los cuadernos de mantenimiento. La he visto mil veces.

Son las 7:52. La sirena de niebla no suena.

*Sugerencias:* Ir al Polígono de la Marea Baja, nave siete, y confrontar a Fermín con el albarán falsificado. | Volver al Muelle Norte y buscar a Anselmo Rueda para exigirle el cuaderno original de registros. | Interrogar a Nini Sáez sobre el camión blanco, los dos tipos y la ruta de salida de las piezas.

### Turn 23
**Jugador:** En lugar de guardarlo para la guardia portuaria, saco un mechero y quemo ese albarán falso delante de sus narices. Le digo que no pienso llamar a ningún magistrado.

**Narrador:** Clara saca el mechero. Nini abre la boca para algo, pero Clara ya ha encendido el fuego.

El papel plástico se encoge primero. burbujea. Huele a quemado y a químico. La llama lame el albarán y las letras se derriten una a una: la T, el 0047, la hora 18:05, el nombre Fermín. El plástico se derrama sobre la gravilla como cera negra y la lluvia apaga la última llama con un siseo.

Nini no se mueve. Mira el charco de papel quemado. Luego mira a Clara.

—¿Eso...? —Se pasa la mano por la barba—. ¿Has quemado el papel?

Clara le dice que no piensa llamar a ningún magistrado. Que no quiere una guardia portuaria rebuscando en un almacén. Que quiere saber.

Nini se sienta de nuevo en la carretilla. Se quita el casco. Los ojos le brillan de otra manera. Ya no es el viejo adormilado que empuja una carretilla.

—Entonces quieres saber —dice, y no pregunta.

Se inclina hacia Clara. Baja la voz.

—El moreno de la chaqueta de cuero. El del jueves. No es un cualquiera. Lo vi entrar en Capitanía esa tarde con una carpeta. Habló con Anselmo. Diez minutos, a puerta cerrada. Salió con la carpeta. —Se toca la sien—. Y dos días después, el albarán.

Son las 7:54. La lluvia espesa. El canal negro.

—¿A dónde vas? —Nini se levanta, cojeando.

*Sugerencias:* Ir al Polígono de la Marea Baja, nave siete, y confrontar a Fermín antes del toque de queda. | Volver al Muelle Norte y pedirle a Anselmo el cuaderno original de registros de Capitanía. | Buscar al moreno de la chaqueta de cuero, preguntando a los estibadores de la Lonja Sur quién es.

### Turn 24
**Jugador:** Le advierto a Tomás que la justicia oficial de Salobre está comprada; esto lo voy a resolver yo cara a cara esta misma noche.

**Narrador:** Clara se gira hacia Nini. La mira de arriba abajo. Le habla sin levantar la voz, sin rodeos, como se le da a un hombre que ya sabe que no tiene a dónde ir.

—La justicia oficial de Salobre está comprada. El capitán tiene el cuaderno original. Y el moreno de la chaqueta de cuero entró en Capitanía con una carpeta a puerta cerrada. —Pausa—. No voy a llamar a nadie. Voy a hablar cara a cara con él esta misma noche.

Nini la escucha. Se quita el cigarro de la boca. Lo mira un instante. Lo tira al charco.

—Cara a cara —repite Nini. No es pregunta—. Anselmo no es un hombre que se leave pillar las manos en la masa. Pero tampoco huye. —Se rasca la barba—. Anselmo te invita a un café. Te sonríe. Te dice que el puerto es una familia. Y mientras te toma el café, ya ha cerrado la puerta con llave.

Se acerca. La voz baja, casi un susurro:

—Si vas a hablar con él, ve a por él. No dejes que te espere. —Mira hacia el Muelle Norte, donde la niebla devora las farolas—. Anselmo vuelve a Capitanía en cualquier momento. Y cuando vuelve, se pone cómodo.

Son las 7:56. El canal negro. La lluvia cae.

Nini coge el mango de la carretilla. Cojea hacia la dársena. Sin mirar atrás dice:

—Yo sigo en la caseta. Si necesitas algo antes de las diez... —Se toca la nariz— ...toca la carretilla tres veces.

*Sugerencias:* Ir directamente a la Oficina de Capitanía a exigirle cuentas a Anselmo con el albarán quemado en la memoria. | Buscar a Tomás Varo en el Muelle Norte antes de que Anselmo lo silencie o él huya. | Conducir al Polígono de la Marea Baja, nave siete, y hablar cara a cara con Fermín el mudO.

### Turn 25
**Jugador:** Le exijo a Tomás que me diga la verdad completa sobre las válvulas de bronce sin mentiras, porque ya no hay papeles que lo protejan.

**Narrador:** Nini se ha detenido. Se ha girado. Clara le habla sin rodeos: no hay papeles, no hay magistrados, no hay guardias. Solo la verdad.

Nini se rasca la barba. El agua le gotea de la punta de la nariz.

—La verdad completa... —Exhala—. Vale. Pero que sepa que no la voy a dar gratis. Yo llevo cinco años aguantando la cojera de Tomás y las noches en que se queda mirando el techo sin dormir. —Se acerca. La voz le tiembla—. Pero el bronce no se cae del cielo. Alguien lo desmontó. Alguien lo cargó en una furgoneta. Y yo lo vi.

Se queda callado. La lluvia repiqueta el toldo de lona.

—Las válvulas V-200 son de bronce. Cuatro en la Beta, dos en la Alfa. Pesadas, caras. Pero en una esclusa industrial no se miran tanto como se miran en un museo. —Se toca la sien—. Anselmo lleva años vendiendo material de desguace. Válvulas viejas, racores, tubería. Lo manda a Portugal. Pero esto no era desguace. Esto era bronce nuevo. Limpio. —Mira a Clara—. Y el moreno de la chaqueta de cuero... se llama Darío. Darío es el sobrino de Fermín. Fermín es el del almacén. Fermín trabaja para Anselmo.

Nini se calla. Traga saliva.

—Tomás desmontó las válvulas. Darío las cargó. Anselmo las vendió. —Lo dice como quien lee una lista—. Y Tomás... —Se toca el pecho— ...Tomás firmó el cuaderno para que existiera un registro. Para que la cosa tuviera papeleo.

Son las 7:58. El canal negro. La lluvia cae.

*Sugerencias:* Ir a Capitanía ahora y exigirle cuentas a Anselmo cara a cara antes de las 22:00. | Cruzar al Polígono de Marea Baja y confrontar a Fermín en la nave siete. | Buscar a Tomás Varo antes que a Anselmo y arrancarle la verdad completa aquí y ahora.

### Turn 26
**Jugador:** Si Tomás intenta escapar, le corto el paso aprovechando que conozco el muelle y le pregunto qué papel tiene exactamente el capitán Anselmo en todo esto.

**Narrador:** Nini no responde a la pregunta de inmediato. Camina despacio hacia el muro de la dársena, cojeando, y se apoya con el hombro. La lluvia le empapa el mono. Mira hacia el Muelle Norte, donde la niebla devora las farolas.

—Tomás no escapa —dice Nini, y lo suelta como quien suelta un lastre—. Tomás no tiene adónde ir. Su mujer lo dejó en marzo. Duerme en la caseta de válvulas. Y su pierna... —Se toca la rodilla— ...su pierna se la puso Anselmo.

Clara levanta la vista.

—¿Cómo que se la puso? —Nini se gira. Tiene los ojos rojos, no de lluvia.

—El accidente en la grúa. Hace cinco años. Tomás cayó desde tres metros. Se destrozó la rodilla derecha. Los médicos del puerto dijeron que necesitaba una operación en la clínica de la Bahía, y la compañía del seguro dijo que era preexistente, que él había cojeado antes, y que no cubría. —Nini respira hondo—. Anselmo pagó la operación. De su bolsillo. O eso dijo.

Se golpea la rodilla con el puño.

—Pero la operación la pagó con condiciones. Tomás le debía algo a Anselmo. Y Anselmo cobra sus deudas en bronce.

Son las 7:59. La sirena de niebla no suena. Solo la lluvia y el chapoteo del canal negro.

Nini mira a Clara de frente.

—Anselmo no es el que desmonta. Anselmo es el que organiza. El que tiene las llaves, el que tiene los registros, el que tiene a Tomás con la garganta apretada. —Pausa—. Y el cuaderno original no está en el archivador. Lo he visto tocarlo. Lo lleva encima. Cosido en el forro del impermeable, como un contrabandista.

*Sugerencias:* Ir a Capitanía y exigirle a Anselmo el cuaderno original que lleva cosido. | Ir al Polígono de la Marea Baja y hablar cara a cara con Fermín en la nave 7. | Volver al Muelle Norte y confrontar a Tomás Varo en la caseta de válvulas.

### Turn 27
**Jugador:** Vuelvo hacia la zona iluminada del muelle donde suele patrullar o vigilar Anselmo, atenta a su impermeable azul marino.

**Narrador:** Clara vuelve a caminar. Del portillón de los Astilleros Viejos hacia el Muelle Norte, bordeando la dársena por el muro. La lluvia sigue cayendo. Las farolas parpadean. El agua del canal choca contra los pilotes con un ritmo sordo.

A cuatrocientos metros del acceso al Muelle Norte, la silueta aparece.

Anselmo Rueda está de pie junto al borde del dique, con las manos en los bolsillos del impermeable azul marino. No ha entrado en Capitanía. Ha vuelto. O nunca se fue del todo. Mira la esclusa en la penumbra, con la cabeza ladeada, como quien examina una obra que ha costado esfuerzo.

No lleva gorro. El pelo le gotea. A su lado, apoyada en la barandilla, la escala metálica baja hacia el agua negra.

Tomás Varo no está.

Anselmo oye los pasos antes de que Clara llegue. Se gira. La sonrisa le llega a los ojos, lenta, cálida, como siempre.

—Inspectora Nori. —Saca las manos de los bolsillos. Tiene las manos abiertas, visibles, pacíficas—. ¿Se ha perdido la lluvia?

La sirena de niebla suena. Una pulsación. Larga. Son las 8:01.

*Sugerencias:* Ir directo al grano: preguntarle por Darío y el almacén de la Marea Baja. | Pedirle que abra el cuaderno original y cotejar la firma de Tomás Varo. | Decirle que knows lo de las válvulas y ver si huye, negocia o sonríe.

### Turn 28
**Jugador:** Cuando veo al capitán Anselmo, no le pido permiso: le confronto abiertamente sobre las piezas de bronce que faltan en las compuertas Alfa y Beta.

**Narrador:** Clara no saluda. No se detiene. Camina hacia Anselmo con la lluvia cayéndole en la cara y le suelta las piezas de bronce sin más: las válvulas que faltan en la Beta, el tramo de tubería desenroscado, el albarán plastificado que quemó, el moreno de la chaqueta de cuero, el almacén del sobrino. Lo dice todo, seco, sin pausa, como quien vuelca un cajón sobre una mesa.

Anselmo no se mueve. La sonrisa no se borra, pero se le queda pequeña. Como un guante que ya no le queda bien.

Escucha. No interrumpe. No parpadea. Cuando Clara termina, Anselmo se queda mirando el agua negra del canal un largo instante. Luego se gira. Mira a Clara de verdad, por primera vez, sin la cortesía de perfil.

—La esclusa va a aguantar hasta mañana —dice, y la voz le ha cambiado. Sigue siendo cálida, pero debajo hay algo de hierro—. La Beta pierde presión, pero no cede. La Alfa aguanta la marea. Tengo hasta las seis de la mañana para que el agua baje y las cosas... —Se detiene. Se toca el forro interior del impermeable, ese gesto que Clara ya ha visto tres veces— ...se reorganicen.

Silencio. La lluvia repiqueta los botones de latón.

—Pero eso es lo que yo digo —añade, y abre los brazos, el impermeable casi se abre como alas—. Y usted es la inspectora. ¿Qué opina usted, inspectora Nori?

Son las 8:03.

*Sugerencias:* Ir al almacén nave 7 del Polígono de la Marea Baja y exigir cuentas a Fermín antes del toque de queda. | Buscar a Tomás Varo en la caseta de válvulas y arrancarle la versión completa frente a Anselmo. | Pedirle a Anselmo que abra el forro de su impermeable y saque el cuaderno de registros original.

### Turn 29
**Jugador:** Le menciono la hora exacta de la avería y le pregunto por qué los registros oficiales no cuadran con la presión real del dique.

**Narrador:** Clara le suelta la hora. Las 18:30, cuando la presión cayó de golpe. Y le pregunta por qué los registros oficiales no cuadran con la presión real del dique: el manómetro marca 2,1, debería marcar 4,5 como mínimo. Alguien falsificó la lectura. Alguien anotó en el cuaderno una revisión que no ocurrió, o una presión que no correspondía, para que el papel dijera una cosa y el hierro dijera otra.

Anselmo no se altera. Se apoya en la barandilla. La lluvia le cae por el cuello del impermeable. Pero Clara ve que le ha dado la espalda al agua, que ha girado el cuerpo hacia ella, como si necesitara mirar de frente para sostener la siguiente frase.

—Los registros los firma el mecánico jefe —dice Anselmo, y la voz sigue siendo cálida, pero más lenta—. Tomás anota lo que ve. Yo sello. Eso es lo que dice el papel. —Pausa—. Pero el papel no es el agua.

Se toca el forro interior del impermeable. El mismo gesto. La misma puntada de dedos.

—El agua miente menos que el papel —añade.

Son las 8:04. La sirena de niebla no suena. Solo la lluvia.

*Sugerencias:* Exigirle que saque el cuaderno original del forro del impermeable aquí y ahora, ante la lluvia. | Ir a por Nini Sáez para que confirme de primera mano lo del moreno Darío y la operación de Tomás. | Cruzar al Muelle Sur y llamar a la puerta del almacén nave 7 de Fermín en la Marea Baja.

### Turn 30
**Jugador:** Observo con atención los bolsillos y el forro del abrigo de Anselmo mientras habla, buscando cualquier bulto o gesto nervioso.

**Narrador:** Clara no aparta la vista de Anselmo. Lo mira hablar, lo mira respirar, lo mira moverse.

El impermeable azul marino cuelga recto, sin arrugas anómalas. Pero el forro interior —ese que Anselmo ha tocado tres veces en cinco minutos— tiene un bulto. No grande. Un rectángulo de unos veinte por treinta centímetros, cosido al forro, que se nota bajo el tejido. Un cuaderno. Cosido como un contrabandista.

Y los bolsillos: el derecho, plano, con la forma de un bolígrafo. El izquierdo, también plano. Pero el forro interior tiene peso.

Anselmo nota que Clara lo mira. Baja la vista hacia su propio pecho. Se toca el forro, una cuarta vez, esta vez más lenta, más consciente. No se sobresalta. No se cierra en banda. Solo asiente, como quien reconoce un viento que ya sabía que soplaba.

—Su padre también miraba las cosas antes de hablar —dice Anselmo, y la voz ha bajado un tono. Ya no hay cortesía. Hay algo más viejo—. O después. No recuerdo.

La lluvia cae. El canal negro. Las 8:05.

*Sugerencias:* 1. Pedirle a Anselmo que abra el impermeable y saque el cuaderno cosido en el forro.
2. Ir a por el cuaderno original en la Oficina de Capitanía mientras Anselmo sigue en el muelle.
3. Llamar a Inés y enviarla a la nave siete del Polígono de Marea Baja a buscar a Fermín. | 1. Pedirle a Anselmo que abra el impermeable y saque el cuaderno cosido en el forro. | 2. Ir a por el cuaderno original en la Oficina de Capitanía mientras Anselmo sigue en el muelle.

### Turn 31
**Jugador:** Le recuerdo a Anselmo que antes de retirarme revisé esta misma esclusa durante diez años y sé perfectamente cómo funciona cada válvula.

**Narrador:** Anselmo la escucha. Diez años. La misma esclusa. Cada válvula, cada racor, cada manivela. Clara se lo dice sin levantar la voz, y Anselmo lo recibe como recibe todo: sin precipitarse, dejándolo caer sobre la mesa como una carta que ya tenía echada.

—Diez años —repite. Lo prueba en la boca—. Yo firmé sus informes. Los leía. —Se toca el forro del impermeable, una quinta vez, pero esta vez no es un gesto nervioso. Es un gesto de rendición—. Sabía que usted sabía.

Se aparta de la barandilla. Da un paso. La lluvia le cae por el cuello.

—Los registros del archivador son fotocopias —dice, y lo suelta como quien deja un fardo—. Las auténticas están... —Se toca el pecho— ...aquí. Diez años de anotaciones, de presiones, de revisiones. Si se las quedaba, quedaba el papel. Si el papel desaparecía, quedaba solo su palabra contra la mía.

Son las 8:06. Anselmo la mira de frente. Por primera vez, la sonrisa ha desaparecido del todo.

—Pero su palabra no basta, inspectora. Ni siquiera para usted. —Se pasa la mano por la cara, como quitándose una máscara—. ¿Qué necesita?

*Sugerencias:* Ir con Anselmo a Capitanía y exigirle el cuaderno original cosido en el impermeable. | Ir a por Nini y Tomás para confrontarlos juntos aquí, en el muelle, antes de las 22:00. | Cruzar la dársena a pie hasta el almacén del sobrino Fermín en la Marea Baja y ver las válvulas robadas.

### Turn 32
**Jugador:** Le pregunto directamente dónde está el cuaderno auténtico de registros de las compuertas, porque sé que el de la mesa de Capitanía está amañado.

**Narrador:** Anselmo no desvía la mirada. No busca una excusa. Clara le pregunta directamente dónde está el cuaderno auténtico, y Anselmo lo sabe. Lo ha sabido desde que ella lo miró.

Se toca el forro interior del impermeable. La mano se detiene sobre el bulto. Lo aprieta un instante, como quien comprueba que sigue ahí.

—Aquí —dice. Una sola palabra. Sin adorno. Sin marinera. Sin evasiva.

La lluvia le cae por el cuello. Sus botas están hundidas en la gravilla del muelle. Tiene las manos a los lados, abiertas, y por primera vez desde que llegó no hay guantes.

—Diez años de registros auténticos —dice, y la voz le sale más baja, más rasposa, como si le costara—. Los del archivador son copias. Firmadas, selladas, con la fecha que convenía. Pero las auténticas... —Respira— ...las auténticas están cosidas aquí. Desde el día que empecé a llevarlas encima.

Son las 8:07. La sirena de niebla no suena. Solo la lluvia y el chapoteo del canal negro.

Anselmo no extiende el brazo. No ofrece el cuaderno. Solo lo confirma. Y la mirada que le lanza a Clara no es la de un hombre acorralado. Es la de un hombre que sabe que la conversación importante acaba de empezar.

*Sugerencias:* Pedirle a Anselmo que saque el cuaderno cosido y dejar que hable por escrito. | Ir sola al almacén del Polígono de la Marea Baja, nave siete, antes del toque de queda. | Buscar a Tomás Varo en la caseta de válvulas y exigirle la verdad sin testigos.

### Turn 33
**Jugador:** Si Anselmo me ofrece llegar a un acuerdo o mirar hacia otro lado, escucho su oferta sin comprometerme todavía.

**Narrador:** Anselmo da un paso más. La lluvia le repiqueta los hombros. Se cruza de brazos, se descubre, vuelve a descruzarse. Como quien sopesa.

—Inspectora. —Lo dice bajo, sin la cortesía de antes. Sin "inspectora" como tratamiento, sino como un nombre que le queda grande—. Diez años de puerto. Diez años de mareas. Y usted vuelve y me encuentra en el borde del dique con la lluvia en la cara. —Respira—. No voy a mentirle. No voy a decirle que el cuaderno se quedó en el cajón.

Se toca el forro. El bulto.

—Las válvulas V-200 que faltan en la Beta, las que se llevaron, valen más que mi sueldo anual. Tomás las desmontó porque yo se lo pedí. Darío las cargó. Fermín las guardó. Y yo las vendí. —Lo dice sin bajar la voz, como quien lee una sentencia propia—. Pero la esclusa no se rompió por eso. La presión cayó porque alguien cerró la válvula de derivación desde dentro de la caseta. Y eso no lo hizo Tomás.

Son las 8:08. Anselmo la mira de frente.

—Lo que le ofrezco, inspectora, es lo único que tengo: el cuaderno auténtico. Diez años de registros. Si me lo quita de las manos, se lo lleva. Lo lee. Y decide usted.

La lluvia cae. El canal negro. No hay más.

*Sugerencias:* 1. Pedirle el cuaderno cosido y leerlo ahí mismo, bajo la lluvia, antes de las 22:00.
2. Exigir que abra la válvula de derivación de la caseta y comprobar la presión real ahora.
3. Ir al almacén de Fermín en la Nave 7 del Polígono de Marea Baja a recuperar las válvulas. | suggestionLabels [

### Turn 34
**Jugador:** Miro mi reloj de plata detenido por puro reflejo y pregunto cuántos minutos faltan exactamente para el toque de queda.

**Narrador:** Clara saca el reloj de plata. La esfera dice las 3:15, como siempre. Lo guarda.

Anselmo mira el reloj de pared de Capitanía, que se ve al fondo del muelle a través de la niebla. Las agujas están quietas, pero la silueta del edificio es un punto de referencia. Anselmo consulta su propia muñeca, un reloj de pulsera de acero, y lo levanta bajo la lluvia.

—Faltan cincuenta minutos —dice. —Casi. —Se toca el forro del impermeable—. A las diez cierran los portillones. El último que cierran es el de los Astilleros Viejos. Después de las diez, nadie entra ni sale.

La sirena de niebla suena. Dos pulsaciones. Larga.

—Cincuenta minutos —repite Anselmo—. Para lo que usted quiera hacer con lo que yo tengo aquí. —Se toca el pecho. El bulto—. O con lo que yo quiera hacer con lo que usted sabe.

Son las 8:10.

*Sugerencias:* Pedirle el cuaderno auténtico ahora mismo y leerlo antes de que el toque de queda cierre los accesos. | Ir a por Tomás Varo, que está solo en la caseta de válvulas, y arrancarle la versión completa sin Anselmo delante. | Conducir al Polígono de la Marea Baja, nave siete, a buscar las válvulas robadas en el almacén de Fermín.

### Turn 35
**Jugador:** Le digo a Anselmo que si no me entrega el registro real ahora mismo, abriré la caseta de válvulas delante de todos los estibadores.

**Narrador:** Clara le suelta la amenaza sin subir la voz: la caseta de válvulas, delante de todos los estibadores, la llave maestra en el candado de latón. Y si el cuaderno no sale del forro ahora, se abre la caseta y se enseña lo que hay dentro delante de los que cargaron las cajas, delante de los que vieron la carretilla, delante de Nini Sáez y de la mitad de la Lonja Sur.

Anselmo no se sobresalta. Pero se le mueve algo en la cara. No es miedo. Es el cálculo de un hombre que ha pesado todas las salidas y no le queda ninguna.

Se desabrocha el impermeable. Los botones de latón ceden uno a uno. El abrigo se abre. Clara ve el forro: el rectángulo cosido, el hilo grueso, el papel asomando apenas por el borde de la costura.

Anselmo mete la mano en el forro. Tensa el hilo con los dedos. Lo rompe. Uno. Dos. Tres. El papel cae. Un cuaderno de tapas marrones, mojado en los bordes, más viejo que el impermeable.

Anselmo lo sostiene en la palma de la mano desnuda. Se lo extiende a Clara.

—Diez años —dice.

Son las 8:11. La lluvia cae. El cuaderno gotea.

*Sugerencias:* Coger el cuaderno y leerlo allí mismo, bajo la lluvia, delante de Anselmo. | Pedirle a Anselmo que abra el cuaderno y le muestre las páginas de las últimas semanas. | Ir a por Nini y Tomás y confrontarles a los tres con el cuaderno abierto en la caseta.

### Turn 36
**Jugador:** Le recuerdo a Tomás Varo que si confiesa ahora dónde escondió las válvulas de repuesto, aún podemos evitar que el muelle viejo se inunde.

**Narrador:** Clara no necesita que Anselmo confirme. Ya tiene el cuaderno en la mano. Lo que falta es Tomás.

Se gira hacia el camino de gravilla por el que vino. A cuarenta metros, la silueta de Tomás Varo emerge de la niebla. Cojea. Lleva las manos en los bolsillos del mono azul. Ha estado escuchando. Siempre han estado escuchando.

Clara le habla sin rodeos: las válvulas de repuesto que Tomás desmontó, las que faltan en la Beta, las que Anselmo vendió. Y le recuerda que si confiesa ahora dónde las escondió, aún pueden evitar que el muelle viejo se inunde. Que la presión sigue cayendo. Que la esclusa aguanta hasta las seis, pero no más.

Tomás se detiene. La lluvia le cae por la cara. Mira a Anselmo, que tiene el impermeable abierto y el cuaderno en la mano desnuda. Mira a Clara. Mira el suelo.

—Las válvulas... —Se le quiebra la voz. Traga saliva—. No las vendí todas. Quedan dos. Las metí... —Cierra los ojos. Respira— ...las metí en el hueco de la escala metálica de la esclusa Beta, bajo el peldaño cuarto. Envueltas en un trapo de grasa. Las puse ahí para que no las viera la patrulla. Para poder volver... —Se le quiebra más la voz— ...para poder volver a montarlas.

Anselmo no dice nada. Clara sostiene el cuaderno goteando bajo la lluvia.

Son las 8:13.

*Sugerencias:* Bajar a la escala Beta, buscar bajo el peldaño cuarto y montar las válvulas antes de las seis de la mañana. | Ir al almacén de Fermín en la Nave 7 del Polígono de Marea Baja y recuperar las válvulas vendidas. | Abrir el cuaderno auténtico en la caseta de válvulas y cotejar los registros reales contra los del archivador de Capitanía.

### Turn 37
**Jugador:** Camino junto a la compuerta Alfa para comprobar el nivel del agua y el estado de los sellos metálicos.

**Narrador:** Clara se acerca a la compuerta Alfa. La lluvia le golpea la cara. La deja caer sobre la piedra del dique y se asoma.

El nivel del agua en la cámara es más alto de lo que debería. La marea de levante empuja, pero la esclusa no descarga. La línea de flotación marca un punto en el hierro que Clara reconoce: el remache número catorce, a un palmo por encima del borde inferior del sello. En régimen normal, el agua debería quedar dos dedos por debajo de ese remache. Ahora la cubre.

Los sellos metálicos de la Alfa están intactos. La junta inferior no pierde. El hierro aguanta, los bulones no ceden. Pero en la pared del dique, justo donde la tubería de bronce desaparece bajo la superficie del agua, se ve un hilo de burbujas. Un burbujeo fino, constante, como si algo respirara debajo.

No es la Alfa la que falla. Es lo que hay detrás.

Clara se endereza. A través del agua turbia, a un metro de profundidad, se distingue la sombra de un tramo de tubería. Un tramo entero. De bronce. Sumergido.

Detrás de ella, los pasos de Tomás en la gravilla. Cojea más fuerte.

—¿Qué ve? —La voz le sale apagada.

Son las 8:16.

*Sugerencias:* Bajar a la escala metálica y meter la mano en el agua para recuperar el tramo de tubería sumergida. | Volver a la caseta de válvulas y buscar la llave de derivación que alguien cerró desde dentro para provocar la caída de presión. | Ir directamente al hueco bajo el peldaño cuarto de la escala Beta y recuperar las dos válvulas de repuesto que escondió Tomás.

### Turn 38
**Jugador:** Le pregunto a Inés, si se ha acercado o si la busco de nuevo, si alguien ha intentado entrar en mi habitación de la Pensión del Faro hoy.

**Narrador:** Clara se aparta de la compuerta Alfa. Le habla a Tomás sin girarse: Inés. ¿Ha venido a la taberna? ¿O tiene que buscarla?

Tomás se encoge de hombros.

—Inés no ha venido. No la he visto desde que salí de la caseta a las seis y media. —Se rasca la nuca—. Pero la Pensión del Faro... —Vacila—. La llave de su habitación, la seis, ¿no la lleva usted encima?

Clara lo sabe. La llave de la habitación 6 está en su bolsillo, junto al reloj de plata. Pero la pregunta de fondo es otra: si alguien ha intentado entrar.

Tomás da un paso. Baja la voz.

—El jueves, después de la carga, yo volví a la pensión a las nueve. Mi habitación es la tres, al fondo del pasillo. Y vi... —Se toca la barbilla— ...vi que la puerta de la seis estaba entornada. Un dedo. No abierta del todo. Solo un dedo. —Traga saliva—. Yo no le di importancia. Pensé que sería usted, que ya había vuelto. Pero usted no había vuelto, ¿verdad?

Son las 8:18. La lluvia espesa. El canal negro.

Nini, a treinta metros, toca la carretilla tres veces. El metal resuena contra el muro.

*Sugerencias:* Ir a la Pensión del Faro, habitación 6, y comprobar si alguien registró mi equipaje. | Bajar a la esclusa Beta, peldaño cuarto de la escala, y recuperar las dos válvulas escondidas. | Ir a por Nini y pedirle que me acompañe al Polígono de la Marea Baja, nave siete.

### Turn 39
**Jugador:** Reviso mentalmente todo lo que tengo probado hasta ahora: las válvulas, la cojera de Varo cerca de la caseta y la actitud de Anselmo.

**Narrador:** Clara se queda de pie junto a la compuerta Alfa. La lluvia le cae en la cara. Y repasa.

Lo que tiene: el cuaderno auténtico, cosido en el forro, ya en su mano. Tomás Varo, cojo, nervioso, que ha confesado dónde están las válvulas de repuesto bajo el peldaño cuarto de la escala Beta. Anselmo Rueda, que ha admitido el robo, que ha admitido que Tomás desmontó, que ha admitido que Darío cargó, que Fermín guardó, que él vendió. El tramo de tubería sumergido en la cámara. La presión a 2,1. La válvula de derivación cerrada desde dentro de la caseta.

Lo que falta: una decisión.

Las 8:19. El toque de queda a las 22:00. Una hora y cuarenta y un minutos.

Tomás espera. Anselmo espera. La lluvia cae. El canal negro.

Tomás da un paso. Mira a Anselmo. Mira a Clara. Mira el suelo.

—Las válvulas están en la escala —vuelve a decir, y la voz le tiembla—. Bajo el peldaño cuarto. Envueltas en un trapo. —Mira a Clara—. Si las volvemos a montar... la presión sube. La esclusa aguanta. ¿Verdad?

Anselmo no dice nada. Tiene el impermeable abierto, las manos desnudas, el forro roto.

La sirena de niebla suena. Tres pulsaciones. Larga.

*Sugerencias:* Bajar a la escala Beta, recuperar las válvulas bajo el peldaño cuarto y montarlas antes del toque de queda. | Ir con Tomás y Anselmo a la caseta de válvulas, abrir la tubería cerrada desde dentro y comprobar quién intervino. | Enfrentar a Anselmo con el cuaderno auténtico en la mano y exigirle que reconstruya la verdad completa delante de Tomás.

### Turn 40
**Jugador:** Tomo una postura firme frente a Anselmo y le exijo que saque lo que esconde antes de que suene la sirena de las diez.

**Narrador:** Clara se planta frente a Anselmo. El cuaderno ya está en su mano, goteando, pero lo exige de nuevo: que saque todo lo que esconde antes de que suene la sirena de las diez. No el cuaderno cosido —eso ya lo tiene—. Lo demás. Lo que Anselmo lleva encima desde que llegó al muelle. Los registros del archivador. Las copias amañadas. Las pruebas de que supo, de que firmó, de que tapó.

Anselmo la mira. La lluvia le cae por el cuello abierto del impermeable. Y por primera vez, algo se quiebra en esa cara de piedra pulida: no se rompe, pero se ablanda. Como metal que pierde la forma y la recupera en otra.

—Las copias del archivador están en mi despacho —dice, y la voz le sale rasposa—. En el cajón de abajo, el que tiene el cierre atascado. Son las versiones limpias. Las que yo firmé para que el papel dijera lo que yo necesitaba que dijera.

Se toca el forro roto. El bulto que ya no está.

—Y hay más. —Respira—. En el cajón del mapa de mareas. Una carpeta. Fotos del almacén de Fermín. Las válvulas V-200 alineadas, con la fecha del día que salieron del puerto. Darío las fotografió. Se las mandó a Fermín. Fermín se las mandó a mí. —Se toca la sien—. Y yo las guardé. Por si acaso.

Son las 8:21. La sirena de niebla no suena.

—Quedan menos de dos horas —dice Anselmo—. El cajón del mapa tiene una llave. La llevo... —Se toca el bolsillo del impermeable— ...aquí.

La mano desaparece en el bolsillo.

*Sugerencias:* Ir a por las válvulas de repuesto en la escala Beta y montarlas antes de las 22:00. | Pedirle a Anselmo la llave del cajón del mapa y registrarlo ahora mismo en Capitanía. | Buscar a Nini Sáez y usar la carretilla para bajar al hueco de la escala y recuperar las válvulas.

### Turn 41
**Jugador:** Me acerco a la caseta de válvulas con la llave de tres muescas en la mano derecha para no forzar la muñeca izquierda.

**Narrador:** Clara camina hacia la caseta de válvulas. La llave de tres muescas en la mano derecha, la muñeca izquierda colgando recta, sin peso. La gravilla cruje bajo sus botas. A su lado, la esclusa respira: el agua sube, el chapoteo es más pesado, más oscuro.

Dentro de la caseta, el manómetro sigue marcando 2,1. La aguja tiembla. La tubería abierta, el raccorder desnudo, el hueco de un antebrazo en la pared.

Y la escala metálica.

Clara se agacha. La escala baja por la pared del dique hacia el agua. Peldaño a peldaño, el hierro oxidado, la salitre en las uniones. Cuenta. El peldaño primero, segundo, tercero...

El cuarto.

Bajo el peldaño cuarto, encajado entre el hierro y la pared, hay un bulto envuelto en un trapo de grasa. No grande. Dos cilindros. El bronce asoma apenas por el borde del trapo, pálido, limpio, sin picar. Dos válvulas V-200.

Clara las toca. Frías. Pesadas. Reales.

Tomás Varo está a diez metros. Cojea. Mira.

Son las 8:23.

*Sugerencias:* Bajar las válvulas de la escala y montarlas en la tubería de la Beta ahora mismo. | Ir a Capitanía a por la carpeta de fotos del cajón del mapa de mareas. | Llamar a Nini y a los estibadores para que testifiquen ante la esclusa antes de las diez.

### Turn 42
**Jugador:** Inspecciono la compuerta Beta desde la pasarela superior y compruebo si el tornillo de purga sigue intacto.

**Narrador:** Clara sube a la pasarela superior de la Beta. El hierro suena bajo sus botas, pero aguanta. La pasarela cruza la cámara de un lado a otro, a un metro sobre el agua. Desde aquí se ve la compuerta entera: los bulones, las bisagras, la manivela torcida.

El tornillo de purga está en el lateral derecho, a la altura de la cintura de Clara. Un cilindro de bronce con una empuñadura en cruz. Lo revisa con la mano derecha, sin apoyar peso en la muñeca izquierda.

Intacto. La rosca no muestra marcas de herramienta. No ha sido forzado. Pero la empuñadura en cruz está girada. No en la posición de cierre total, que es la que corresponde a régimen normal, sino a media vuelta. Alguien lo abrió. Parcialmente. Suficiente para que la presión caiga, no suficiente para que la aguas se desbordara.

Clara mira la manivela torcida de la apertura superior. Y el tornillo de purga a media vuelta. Y la tubería de bronce sumergida en la cámara, con el tramo que falta.

No fue un descuido. Fue un mecanismo. Alguien cerró la tubería, abrió el purgo a media vuelta, y dejó que la presión cayera lo justo para que la avería fuera visible pero no catastrófica. Para que se activara el protocolo. Para que Tomás viniera. Para que Anselmo viniera.

Tomás está abajo, cojeando sobre la gravilla.

—¿Qué ve? —repite, y la voz le sale más fina.

Son las 8:25.

*Sugerencias:* Bajar a la caseta, cerrar el purgo y montar las válvulas para recuperar la presión antes de las diez. | Ir a Capitanía con la llave de Anselmo y abrir el cajón del mapa de mareas para ver la carpeta de fotos. | Caminar a la Marea Baja y confrontar a Fermín en la nave siete antes de que el toque de queda lo todo.

### Turn 43
**Jugador:** Le pido a Tomás que me ilumine con una linterna el cuadro de manómetros mientras reviso la caída de presión.

**Narrador:** Tomás saca una linterna del bolsillo trasero del mono. Una Maglite grande, de esas de estibador, con la carcasa rayada. La enciende y el haz de luz blanca corta la niebla.

Clara se agacha junto al cuadro de manómetros en la pared de la caseta. El cuadro tiene tres discos: presión principal, caudal, nivel de cámara. La linterna de Tomás ilumina los tres a la vez.

El manómetro principal sigue clavado en 2,1. Pero el de caudal marca algo raro: no está a cero, no está a vacío. Marca 3,8 litros por segundo. Debería marcar menos de 1,5 con la tubería abierta. Alguien está alimentando la cámara con un caudal mayor del normal. Como si una bomba auxiliar estuviera activa, empujando agua hacia dentro mientras la tubería de bronce falta.

Y el nivel de cámara: sube. No por la marea. Por la bomba.

Clara mira el tercer disco. El nivel marca 4,7 metros. Debería estar en 3,9.

—La cámara se está llenando más rápido de lo que la marea sola lo haría —dice Tomás, y la linterna le tiembla en la mano.

Son las 8:27.

*Sugerencias:* Bajar a la escala Beta y recuperar las dos válvulas V-200 para montarlas antes del toque de queda. | Ir a por la llave que Anselmo ofrece y registrar el despacho de Capitanía antes de las 22:00. | Llamar a Nini Sáez y a los estibadores de la Lonja Sur para que testifiquen la descarga del jueves.

### Turn 44
**Jugador:** Pregunto a Anselmo quién compró el lote de bronce y qué barco iba a recogerlo aprovechando el cierre nocturno.

**Narrador:** Anselmo no ha retrocedido. Está de pie junto al borde del dique, el impermeable abierto, las manos desnudas a los lados. La linterna de Tomás le da de lado, y la sombra del haz le proyecta sobre el muro del dique una silueta más alta que su cuerpo.

—¿Quién lo compró? —repite Anselmo. Lo prueba. Luego responde, y la voz le sale más rasposa que antes, como si el agua le entrara por dentro—: Fermín. El sobrino. El del almacén de la Marea Baja. Fermín lo vende a un comprador de Lisboa. Un intermediario que no sé el nombre. Solo sé que paga en efectivo y que recoge en barco.

Se toca el forro roto del impermeable. El gesto vacío, el gesto de quien ya no tiene nada cosido ahí.

—El barco... —Vacila. Mira el canal negro, hacia los astilleros viejos—. Sale del portillón de popa. A las once de la noche, después del cierre. Le dan permiso por teléfono. Fermín me lo confirma cada vez. —Respira—. Pero no es solo el bronce. Es la válvula de derivación. La que cierran desde dentro de la caseta. Esa es la que vale.

Son las 8:28. La lluvia espesa. El agua de la cámara sube.

*Sugerencias:* Bajar a la escala Beta y recuperar las válvulas V-200 antes de que el barco salga. | Ir al portillón de los Astilleros Viejos y tender una emboscada al barco del comprador. | Abrir el purgador a media vuelta y subir la presión para sellar la fuga de la cámara.

### Turn 45
**Jugador:** Me agacho junto al canal de desagüe para ver si han dejado herramientas escondidas bajo la rejilla.

**Narrador:** Clara se agacha junto al canal de desagüe. Una rejilla de hierro fundido, de esas con barras paralelas, medio tapada por hojas y limo. La luz de la linterna de Tomás cae sobre el metal.

Las barras están húmedas, cubiertas de limo verde. Pero en el borde inferior derecho, donde la rejilla encaja en la piedra del canal, hay marcas. Dos arañazos frescos en el hierro, paralelos, como si alguien hubiera metido una palanca para levantarla. Y en la piedra, junto a la rejilla, un rastreo de grasa: una estria de aceite hidráulico que baja por la pendiente hacia el agua.

Clara mira el canal. El agua corre. Negra, lenta. Y bajo la superficie, a medio metro de profundidad, se ve un haz de luz reflejada: algo metálico.

Tomás se agacha a su lado. La linterna le tiembla.

—Bajo la rejilla... —Traga saliva—. Ahí abajo hay...

No termina. Porque la rejilla se mueve. Un centímetro. Dos. Alguien la ha tocado desde abajo.

Son las 8:29.

*Sugerencias:* Levantar la rejilla y bajar al canal de desagüe a ver qué hay debajo. | Correr al portillón de los Astilleros Viejos antes del cierre para interceptar el barco. | Volver a Capitanía a por la carpeta de fotos del cajón del mapa de mareas.

### Turn 46
**Jugador:** Le digo a Anselmo que la inundación del muelle viejo arruinaría a los pescadores de la Lonja Sur, incluida Inés.

**Narrador:** Clara no se levanta de la rejilla. Se queda agachada, con la luz de Tomás sobre el hierro, y le habla a Anselmo sin girarse. Le dice que si la cámara se desborda, el agua entra en el canal de desagüe y sube hacia el muelle viejo. Que el muelle viejo es donde están los amarres de los arrastreros, la rampa de carga, los depósitos de hielo. Y que al otro lado de la dársena, en la Lonja Sur, están las mesas de los pescadores, los depósitos de red, la trastienda de Inés.

—Inés Pardo —dice Anselmo, y lo pronuncia como quien prueba un nombre viejo. —La conozco. La vi en la junta de mareas de Huelva. —Se toca el forro roto—. Inés es pragmática. Inés no miente. Inés... —Se detiene.

La rejilla se mueve otra vez. Dos centímetros. Algo metálico roza el hierro desde abajo.

Tomás aprieta la linterna. El haz tiembla.

—¿Qué hay ahí abajo? —Clara lo pregunta a Tomás.

Tomás traga saliva. Mira a Anselmo. Mira la rejilla.

—Herramientas —dice, y la voz le sale un hilo—. Las metí yo. El jueves. Para poder volver. —Mira a Clara—. Para poder volver a montarlas.

Son las 8:30. La lluvia espesa. El agua de la cámara sube.

*Sugerencias:* Levanto la rejilla y bajo la mano al canal para recuperar las herramientas y las válvulas sumergidas. | Corro a la escala Beta, bajo al peldaño cuarto y saco las dos válvulas V-200 antes de que la presión caiga más. | Exijo a Anselmo la llave del cajón del mapa de mareas y voy a por la carpeta con las fotos del almacén.

### Turn 47
**Jugador:** Pregunto a Tomás cuánto dinero le prometieron por desmontar las piezas y si ya le han pagado.

**Narrador:** Tomás no responde enseguida. Se queda de pie junto a la rejilla, la linterna en la mano, el haz de luz apuntando al suelo. La lluvia le empapa el mono. Cojea. Mira a Anselmo, luego a Clara, luego el charco.

—¿Cuánto? —Repite. Se pasa la mano por la cabeza—. Seiscientos euros. Por las seis válvulas. —Traga saliva—. Y los otros dos... los que quedan en la escala, los que no montó... seiscientos más. Mil doscientos en total.

Clara espera.

—Me pagó Darío el jueves, en el Muelle Norte. Efectivo. Billetes de cincuenta. —Se toca el bolsillo del mono, un gesto vacío—. Los gasté. La mitad en la operación de la pierna, que el seguro... —Se le quiebra la voz— ...y la otra mitad en...

No termina. Porque sabe que lo que gastó en la otra mitad no lo va a decir.

Anselmo no dice nada. Tiene el impermeable abierto, las manos desnudas, el forro roto.

La rejilla se mueve. Un centímetro. Dos.

Son las 8:31.

*Sugerencias:* 1. Bajar a la rejilla y comprobar qué hay bajo la compuerta Beta.
2. Ir al portillón de los Astilleros Viejos y esperar al barco de Fermín.
3. Abrir el cajón del mapa de mareas en Capitanía con la llave de Anselmo. | 1. Bajar a la rejilla y comprobar qué hay bajo la compuerta Beta.
2. Ir al portillón de los Astilleros Viejos y esperar al barco de Fermín.
3. Abrir el cajón del mapa de mareas en Capitanía con la llave de Anselmo.

### Turn 48
**Jugador:** Pido ver el sello de inspección de la última revisión trimestral para compararlo con las marcas de la compuerta Alfa.

**Narrador:** Clara se dirige a la compuerta Alfa. Tomás la sigue con la linterna. El hierro está frío, húmedo, cubierto de una costra de salitre.

El sello de inspección está en la parte superior derecha de la compuerta, a la altura del hombro: una placa de latón del tamaño de una palma, remachada al hierro, con la fecha de la última revisión trimestral grabada a punzón. Clara pasa el dedo sobre el relieve. Las letras están limpias, sin corrosión. La fecha dice: **15/03 — TRIMESTRAL — V. T.**

Debajo de la placa, en el propio hierro, hay marcas de inspección: cuatro líneas verticales, una por cada trimestre, hechas con punzón fino. La cuarta línea es reciente. El metal alrededor tiene un brillo diferente, más pálido, como si se hubiera marcado hace pocas semanas.

Clara compara. La fecha del sello, 15 de marzo. La cuarta marca, reciente. Coinciden.

Pero junto a la cuarta marca hay una quinta. Una línea vertical más, más fina, más superficial. Alguien marcó otra revisión. Sin fecha en el sello. Sin autor visible.

Tomás sigue la luz de su propia linterna. Ve la quinta línea. Se le seca la garganta.

—Esa no la hice yo —dice, y la voz le sale un hilo.

Son las 8:33. La lluvia espesa. El agua de la cámara sube.

*Sugerencias:* Bajar por la rejilla del canal de desagüe y recuperar las herramientas y lo que haya escondido Tomás bajo la rejilla. | Ir al portillón de los Astilleros Viejos y montar las válvulas V-200 de la escala Beta antes de que salga el barco de Fermín. | Registrar el despacho de Capitanía: cajón del mapa de mareas, carpeta de fotos, llave de Anselmo y copias amañadas.

### Turn 49
**Jugador:** Escucho el sonido del agua golpeando el hierro y evalúo si podemos cerrar manualmente la válvula secundaria.

**Narrador:** Clara se acerca al borde de la pasarela. El agua golpea el hierro de la Beta con un ritmo sordo, grave, como un pulso. Más fuerte que antes. Más pesado. El nivel ha subido otro palmo desde que bajó.

La válvula secundaria está en la pared del dique, a la derecha de la caseta de válvulas: un cilindro de bronce con una manivela en forma de T, medio oculto por la tubería que baja al agua. La manivela está girada. Cerrada. Alguien la cerró desde dentro, o desde fuera con la puerta abierta, y el agua dejó de circular.

Clara evalúa. La manivela en T tiene dos posiciones: abierta, perpendicular a la tubería; cerrada, paralela. Ahora está paralela. Cerrada. Si la giran noventa grados, el agua vuelve a circular, la presión sube, la cámara descarga.

Pero la manivela está oxidada. La corrosión del salitre la ha pegado al eje. No se abre con la mano.

—Necesita fuerza —dice Tomás, y la linterna le tiembla sobre el bronce—. O una llave. O algo.

Anselmo, a diez metros, con el impermeable abierto y las manos desnudas, mira la válvula.

—Yo la revisé en enero —dice, y la voz le sale baja—. Yo la giré. Estaba dura. Le puse aceite. Pero en enero se abría.

Son las 8:34. La lluvia espesa. El agua de la cámara sube.

*Sugerencias:* Bajar a la rejilla del canal de desagüe y ver qué la empuja desde abajo. | Ir a por la llave del cajón del mapa de mareas que Anselmo lleva en el bolsillo. | Pedir a Tomás que baje a la escala Beta y busque una palanca para forzar la válvula.

### Turn 50
**Jugador:** Le advierto a Anselmo que si intenta retenerme aquí hasta el toque de queda, los estibadores de Inés saben exactamente dónde estoy.

**Narrador:** Clara se gira hacia Anselmo. Le habla sin levantar la voz, sin dramatismo, como quien enuncia un dato hidrométrico: los estibadores de Inés saben exactamente dónde está. Nini Sáez está en la caseta junto al portillón. La carretilla verde desportillada. Tres toques de metal contra el muro. Y la Lonja Sur, al otro extremo de la dársena, tiene la barra llena de hombres que beben y miran y recuerdan. Si Anselmo intenta retenerla aquí hasta el cierre, no la retiene a ella. Se retiene a sí mismo.

Anselmo la escucha. No se mueve. La lluvia le cae por el cuello abierto. Y asiente. Un solo movimiento, corto, casi imperceptible.

—Los estibadores de Inés —repite, y lo dice como quien prueba una llave que no es la suya—. Inés sabe. —Mira hacia el sur, donde la dársena se estrecha y las farolas naranjas se pierden en la niebla—. Inés siempre sabe.

Se toca el bolsillo del impermeable. La llave del cajón del mapa de mareas, la que lleva encima. La saca. Una llave de acero, pequeña, con una cabeza redonda. La mira un instante.

—Quedan menos de dos horas —dice.

Son las 8:35. La lluvia espesa. El agua de la cámara sube.

*Sugerencias:* Bajar a la rejilla del canal de desagüe y recuperar las herramientas que Tomás escondió debajo. | Girar la manivela de la válvula secundaria con la llave inglesa del cobertizo para reabrir el flujo. | Ir a por la llave de Anselmo y registrar el despacho de Capitanía antes del cierre.

### Turn 51
**Jugador:** Examino el cuaderno o las notas que hayan salido a la luz, buscando fechas de la semana pasada y firmas duplicadas.

**Narrador:** Clara abre el cuaderno bajo la lluvia. Las tapas de cartón marrón están hinchadas de humedad, las páginas se pegan entre sí. La luz de la linterna de Tomás cae sobre el papel y Clara pasa las páginas.

Letra apretada, de mecánico. Fechas, presiones, revisiones. Y luego, la última semana.

**Lunes 17/03** — Presión 4,6. Normal. Firma: T.V.
**Martes 18/03** — Presión 4,5. Engrase bisagras Beta. Firma: T.V.
**Miércoles 19/03** — Presión 4,6. Firma: T.V.
**Jueves 20/03** — Presión 4,4. "Purga de test." Firma: T.V.

Clara se detiene. La purga de test. Martes 20. El mismo día que el Renault gris descargó las cajas.

Pasa la página.

**Jueves 20/03** — Presión 4,4. "Purga de test." Firma: T.V.

Y debajo, con otra tinta, más oscura, la misma fecha. La misma hora. La misma entrada. Pero firmada de otra manera. No con las iniciales T.V. sino con una firma completa: **Tomás Varo**. Duplicada. La misma anotación, dos veces, con dos firmas distintas.

Y más abajo, una línea que Clara no ha visto antes:

**20/03 — Anotación: "Válvula derivación cerrada. Purga a media vuelta. Confirmar con C.R."**

C.R. Las iniciales. ¿Quién es C.R.?

Tomás mira por encima del hombro de Clara. Ve la página. Se le seca la garganta.

—La purga de test —dice, y la voz le sale un hilo— . La hice yo. Pero la firma... —Traga saliva— ...yo firmé con las iniciales. ¿Quién firmó la otra?

Son las 8:36. La lluvia espesa. El agua de la cámara sube.

*Sugerencias:* Ir a Capitanía, abrir el cajón del mapa de mareas con la llave de Anselmo y buscar la carpeta con fotos de Fermín. | Bajar a la escala Beta, recuperar las dos válvulas V-200 bajo el peldaño cuarto y montarlas para recuperar la presión antes del cierre. | Buscar a Nini Sáez en la caseta del portillón y preguntarle quién es C.R. y qué vio salir por el canal de los Astilleros Viejos.

### Turn 52
**Jugador:** Pregunto por el almacén detrás de los astilleros y si las válvulas originales todavía están enteras allí dentro.

**Narrador:** Anselmo responde antes que Tomás. La voz le sale plana, sin adorno, como quien lee un inventario.

—El almacén detrás de los astilleros viejos. La nave cuatro. Fermín la usa para el material del puerto. —Se toca el forro roto del impermeable—. Las válvulas originales... las del desguace... sí, siguen ahí. En las cajas de madera sin etiqueta. No las ha movido. —Respira— ...pero no están todas. Fermín ya empezó a mover el bronce. Parte lo manda a Lisboa en el barco. Parte lo guarda.

Tomás mira hacia los astilleros. La niebla los devora.

—La nave cuatro tiene un portón de chapa —dice Tomás, y la voz le sale un hilo—. Con candado. Fermín tiene la llave. Pero el portón de atrás... —Vacila— ...el portón de atrás da al canal. Y tiene una bisagra que se abre desde fuera. La he visto. La vi el jueves.

Son las 8:37. La lluvia espesa. El agua de la cámara sube.

*Sugerencias:* Ir al almacén de la nave cuatro por el portón de atrás y comprobar si las válvulas siguen allí. | Volver a la caseta de válvulas y forzar la manivela de la válvula secundaria para recuperar la presión antes del cierre. | Buscar a Nini Sáez en la carretilla y usar la patrulla portuaria para cerrar el portillón antes de que salga el barco.

### Turn 53
**Jugador:** Le digo a Tomás que camine delante de mí hacia la zona de los almacenes, despacio para que no se tropiece con su pierna mala.

**Narrador:** Clara le dice a Tomás que camine delante. Despacio. Que no se tropiece con la pierna mala.

Tomás asiente. Da un paso. Cojea. Luego otro. El mono azul le gotea. La linterna en la mano derecha, el haz de luz temblando sobre la gravilla.

Anselmo no los detiene. No dice nada. Solo mira cómo las dos siluetas se alejan por el muro de la dársena, hacia los astilleros viejos, hacia la nave cuatro.

El camino es de trescientos metros. Tomás camina despacio, los hombros caídos, el peso en la pierna izquierda. La lluvia le cae por la nuca. A veces se detiene, se toca la rodilla derecha con la mano libre, y sigue.

Los astilleros viejos emergen de la niebla. Tres naves de chapa, los portillos abiertos, dentro el pesquero cascarón. La nave cuatro está al fondo, pegada al muro del canal. El portón de chapa, oxidado en los bordes, con un candado de acero. Y detrás, a la vista, el portón de atrás: más bajo, más estrecho, con dos bisagras expuestas.

Tomás se detiene junto al portón de atrás. Respira hondo.

—La bisagra —dice, y la voz le sale firme por primera vez en toda la noche— . Se abre desde fuera. Pero hace falta palanca.

Son las 8:41.

*Sugerencias:* Pedir a Tomás la palanca y forzar la bisagra del portón de atrás para entrar al almacén de Fermín. | Volver hacia Anselmo y exigirle la llave del cajón del mapa de mareas antes de que las copias amañadas desaparezcan. | Tocar la carretilla de Nini tres veces para que los estibadores de la Lonja Sur acudan al Muelle Norte.

### Turn 54
**Jugador:** Compruebo el candado de la nave de chatarrería y busco una entrada lateral o una ventana sin barrotes.

**Narrador:** Clara se acerca al portón de chapa de la nave cuatro. El candado de acero es grande, de los que se usan en puertas de almacén, con una chaina gruesa. Lo examination: sin óxido, sin marcas de sierra. Cerrado, pero no forzado. Fermín lo cierra cada noche.

El portón de atrás —el que da al canal— está a dos metros, oculto por un seto de zarzas secas. Más bajo, más estrecho. Las dos bisagras expuestas, como dijo Tomás. Y junto al portón, en el lateral de la nave, una ventana. Una ventana pequeña, a la altura del pecho, sin barrotes. El cristal está roto en una esquina, con un agujero de unos treinta centímetros. Alguien entró por ahí.

Tomás se acerca. La linterna le tiembla sobre el cristal roto.

—Esa ventana... —Vacila— ...yo la vi el jueves. Estaba tapada con una lona. La quité yo. Para que Darío pudiera pasar la caja. —Se toca la barbilla— . Pero la lona la dejé enrollada en el alféizar.

Clara mira dentro. A través del agujero, la penumbra. Dos cajas de madera sin etiqueta, alineadas contra la pared. Y más al fondo, bajo la luz de una bombilla que aún no se ha apagado, una silueta agachada. Un hombre. De espaldas.

Son las 8:43.

*Sugerencias:* Trepamos por la ventana rota y entramos en la nave antes de que Fermín nos vea. | Rodeamos la nave cuatro por el canal y esperamos a que Fermín salga del portón de atrás. | Llamamos a Nini Sáez para que nos haga de tercero y tengamos testigos de todo.

### Turn 55
**Jugador:** Una vez dentro o frente a las cajas, reviso si las piezas de bronce llevan el número de serie de la esclusa norte.

**Narrador:** Clara entra por la ventana rota. El alféizar de hormigón está mojado, la lona enrollada en una esquina, el cristal roto gotea. Tomás se queda fuera, cojeando, sujetando el borde del alféizar con la mano libre. La linterna le ilumina el interior desde abajo.

Dentro, la nave huele a aceite viejo y metal. Dos cajas de madera sin etiqueta, alineadas contra la pared del fondo. Una bombilla desnuda, colgada del techo, aún encendida. Y más al fondo, junto a la tercera caja, la silueta agachada de un hombre. Fermín. De espaldas. Una llave inglesa en la mano, trabajando sobre algo que Clara no ve.

Clara se acerca a la caja más cercana. Levanta la tapa. Bronce. Válvulas V-200, alineadas, envueltas en trapo de grasa. Y en el lateral de cada válvula, grabado a punzón, un número de serie.

Clara lo lee.

**EN-B-001**
**EN-B-002**
**EN-B-003**

Esclusa Norte, Beta. Las tres primeras válvulas. Las que faltan en la compuerta Beta.

Fermín se gira. La llave inglesa en la mano. Lo mira. No grita. No huye. Solo mira.

Son las 8:45.

*Sugerencias:* Abordar a Fermín con la llave maestra en la mano y exigirle que hable antes de que use la llave inglesa. | Salir de la nave y cerrar el portón de atrás con la llave inglesa de Fermín para atraparle dentro. | Pedirle a Fermín que monte las válvulas V-200 en la Beta ahora mismo, antes de que la cámara se desborde.

### Turn 56
**Jugador:** Le pregunto a Anselmo cómo pensaba justificar la avería ante la autoridad portuaria mañana por la mañana.

**Narrador:** Clara no está en la nave cuatro. Está de vuelta en el Muelle Norte, junto al borde del dique, con el cuaderno goteando en la mano derecha y la lluvia cayéndole en la cara. Le pregunta a Anselmo cómo pensaba justificar la avería ante la autoridad portuaria mañana por la mañana.

Anselmo no se sorprende de que ella haya vuelto. O maybe no ha ido. Quizás nunca se fue del todo. La niebla y la lluvia borran los caminos.

—Mañana por la mañana —repite, y lo prueba en la boca. Luego responde, y la voz le sale plana, como quien repite un guion que ya conoce de memoria—: La patrulla de las seis de la mañana hace la ronda. Yo estaré en el Muelle Norte. Diré que la presión cayó por fatiga del bronce, que el purgo se abrió solo con la marea, que el tramo de tubería cedió por corrosión. —Mira a Clara— . Y mostraré el cuaderno. El de las copias. El del archivador. Diez años de revisiones limpias, y una avería más.

Se toca el forro roto.

—Pero usted tiene el auténtico. —Lo dice sin amargura, casi con respeto—. Y el auténtico dice otra cosa. El auténtico dice que la purga se abrió a media vuelta, que la válvula de derivación se cerró desde dentro, y que alguien anotó una firma duplicada con otras iniciales. C.R.

Son las 8:47. La lluvia espesa. El agua de la cámara sube.

*Sugerencias:* Ir a la nave cuatro y confrontar a Fermín con las válvulas EN-B en la mano. | Abrir el cajón del mapa de mareas en Capitanía y recuperar la carpeta de fotos. | Bajar a la cámara y cerrar manualmente la válvula de derivación con la llave inglesa de Fermín.

### Turn 57
**Jugador:** Evalúo cuánto tiempo nos llevaría trasladar las válvulas de vuelta a la caseta antes de que suba la pleamar.

**Narrador:** Clara se queda de pie junto al borde del dique. Mira la escala metálica de la Beta, el peldaño cuarto, el trapo de grasa con las dos válvulas V-200. Luego mira la caseta de válvulas. Son cincuenta metros de gravilla, una rampa de acceso, la pasarela resbaladiza.

El cálculo que hace en la cabeza:

Las válvulas pesan. Bronce macizo, unas cuarenta kilos cada una. Dos hombres las cargan, o un hombre con paciencia. Del peldaño cuarto a la caseta: veinte metros. De la caseta a la tubería de derivación: otros veinte. Subir la rampa de la caseta hasta la válvula de cierre manual: cinco metros más. Tiempo total con cuidado, en la oscuridad, con la lluvia: veinte minutos.

Pero la pleamar sube. El agua de la cámara ya marca 4,9 metros —lo ha visto en el manómetro— y sube medio metro por hora. A las nueve y media, el nivel de cámara llegará a la línea de flotación de la pasarela. A las diez, la pasarela estará bajo el agua.

Quedan una hora y trece minutos.

Tomás cojea a su lado. Anselmo, a diez metros. La lluvia cae.

—Una hora —dice Tomás, y la voz le sale un hilo—. Con cuidado. Si no resbalo.

Son las 8:48.

*Sugerencias:* Volver a la nave cuatro con Tomás, abrir el portón de atrás y recuperar las válvulas antes de que suba la pleamar. | Bajar al peldaño cuarto de la escala Beta y montar las dos válvulas V-200 en la tubería de derivación ahora mismo. | Abrir el cajón del mapa de mareas en Capitanía con la llave de Anselmo y ver las fotos y la carpeta antes de decidir.

### Turn 58
**Jugador:** Le ofrezco a Tomás una salida: ayudarme a reinstalar la pieza ahora mismo a cambio de que su nombre quede en segundo plano.

**Narrador:** Clara se gira hacia Tomás. Le habla bajo, sin rodeos, como se le da a un hombre que lleva toda la noche cojeando entre la culpa y el miedo: que las válvulas V-200 están bajo el peldaño cuarto, que la tubería de derivación necesita el tramo de vuelta, que la purga se reabre y la presión sube. Y que si lo hace ahora, esta misma noche, su nombre queda en segundo plano. No en primera línea. No en el albarán. No en el cuaderno. En segundo plano.

Tomás la mira. La lluvia le cae por la cara. Los ojos le brillan de otra manera. No es alivio. Es algo más difícil: la aceptación de que la salida que le ofrecen tiene precio, y que el precio es no ser el primero.

—En segundo plano —repite. Lo prueba. Traga saliva—. ¿Y en primer plano...?

No termina. Porque sabe la respuesta.

Anselmo, a diez metros, no dice nada. Tiene las manos desnudas a los lados. Mira a Tomás. No con hostilidad. Con algo parecido a la paciencia de un hombre que ha esperado cinco años.

Tomás se toca la rodilla derecha con la mano libre. Respira hondo.

—Voy —dice.

Son las 8:50.

*Sugerencias:* Subo a la caseta y guío a Tomás para reinstalar las válvulas antes de que suba la pleamar. | Voy a la nave cuatro y confronto a Fermín con las válvulas numeradas antes de que salga el barco. | Abro el cajón del mapa de mareas en Capitanía con la llave de Anselmo y busco la carpeta de fotos.

### Turn 59
**Jugador:** Compruebo si el viento ha cambiado y si la lluvia está empeorando la visibilidad en el dique.

**Narrador:** Clara levanta la vista. El viento ha cambiado. Sopa del nordeste, más frío que el de antes, empujando las gotas de lluvia casi horizontales contra el muro del dique. La niebla que cubría la dársena se ha espesado. Las farolas del Muelle Norte son halos naranja difusos, sin definición. A cincuenta metros, la silueta de la caseta de válvulas es apenas un recorte oscuro. A cien, la nave cuatro de los astilleros ha desaparecido.

El agua del canal choca contra los pilotes con más violencia. El chapoteo es más grave, más denso. La lluvia ya no es fina: son gotas gruesas que repiquetean el hierro de la pasarela, el cuaderno, el hombro de Tomás. La visibilidad en el dique no baja de veinte metros.

Tomás se ajusta el mono. Anselmo, a diez metros, se abrocha el impermeable con los dedos torpes, los botones de latón resbalando.

La sirena de niebla suena. Dos pulsaciones. Larga.

Son las 8:52.

*Sugerencias:* Bajar al peldaño cuarto, recuperar las dos válvulas y reinstalarlas con Tomás antes de que la pleamar cubra la pasarela. | Ir a por Anselmo al cajón del mapa de mareas, abrirlo y confrontar con las fotos de Fermín y el cuaderno auténtico. | Cruzar la dársena a pie hasta la Lonja Sur y preguntar a Inés si Nini vio salir el barco de Fermín hacia Lisboa.

### Turn 60
**Jugador:** Le pregunto a Inés qué opinan los patrones de pesca sobre la gestión de Anselmo durante el último año.

**Narrador:** Clara necesita a Inés. No por las llaves, no por la trastienda. Por lo que los patrones de pesca dicen cuando beben y no ven.

Vuelve a la Lonja Sur. El camino es de diez minutos bajo la lluvia gruesa, el viento de nordeste empujando las gotas casi horizontales. La fachada de la taberna sigue encendida, el rectángulo cálido de luz amarilla entre la niebla.

Clara empuja la puerta. El calor la golpea. Ocho mesas, todas ocupadas. Pescadores con los abrigos colgados, estibadores con las manos rojas de jabón. La tele apagada con el volumen alto. Y en la barra, Inés puliendo un vaso.

—¿Caña o café? —Pregunta sin levantar la vista.

—Café —dice Clara—. Y quiero saber qué opinan los patrones de Anselmo.

Inés deja el vaso. Sonríe torcida, sin dientes.

—Pues ya me ha hecho la pregunta buena. —Se apoya en el zinc—. Los patrones no hablan de Anselmo cuando hay clientes. Hablan cuando ya van en la tercera y creen que el puerto es una isla. —Se gira hacia la mesa del rincón, donde tres arrastreros beben en silencio—. Pero les basta con una mención.

Se acerca a la mesa. Dice algo al oído del patrón mayor. El hombre levanta la vista. Inés vuelve a la barra.

—Que le cuenten.

Son las 8:58.

*Sugerencias:* Bajar a la caseta de válvulas con Tomás y reinstalar las cuatro válvulas V-200 antes de la pleamar. | Ir a por Anselmo al Muelle Norte y exigirle la llave del cajón con las copias amañadas y las fotos de Fermín. | Cruzar la dársena a la nave cuatro y abrir el portón de atrás para recuperar el bronce antes del cierre.

### Turn 61
**Jugador:** Regresamos al Muelle Norte cargando lo necesario para estabilizar la compuerta exterior antes de que ceda.

**Narrador:** Clara y Tomás vuelven al Muelle Norte. Tomás carga las dos válvulas V-200 en una carretilla de mano —la del estibador, la que siempre está junto a la caseta—, envueltas en el trapo de grasa. Clara lleva el cuaderno bajo el abrigo, la llave maestra en el bolsillo derecho, la muñeca izquierda colgando recta.

El camino de trescientos metros es un borrón de agua y farolas naranjas. El viento de nordeste empuja las gotas contra el muro. La visibilidad no pasa de veinte metros. La sirena de niebla suena cada pocos minutos, dos pulsaciones, y se apaga.

Llegan a la caseta de válvulas. Tomás deja la carretilla junto a la puerta. Las válvulas pesan: cuarenta kilos cada una, el bronce frío bajo el trapo.

Y entonces lo ven.

Anselmo está dentro de la caseta. De pie, junto al cuadro de manómetros. No ha huido. No se ha escondido. Está de espaldas a la puerta, mirando la tubería abierta, el raccorder desnudo, el hueco de un antebrazo en la pared. La linterna de Tomás proyecta su sombra sobre el muro, enorme, temblorosa.

Anselmo se gira. Tiene las manos abiertas. El impermeable abrochado hasta el cuello, los botones de latón brillando en la penumbra.

—La válvula de derivación —dice, y la voz le sale rasposa, sin cortesía, sin marinera—. Está a cuatro metros bajo el nivel de cámara. Sin el tramo de tubería no hay forma de reinstalarla por dentro. —Mira a Clara— . Pero hay una llave de paso manual en la pared del dique. Justo encima de la tubería. La he usado yo mismo, en enero.

Se toca el forro roto. El gesto vacío.

—Si la abren, la presión sube. La cámara descarga.

Son las 9:02. La lluvia repiqueta el techo de la caseta.

*Sugerencias:* Subir a la pasarela superior de la Beta y localizar la llave de paso manual sobre la tubería sumergida. | Exigir a Anselmo que baje a la caseta con la linterna y me muestre exactamente dónde está la llave de paso. | Pedir a Tomás que instale las válvulas V-200 en la Beta mientras Anselmo localiza la llave de paso bajo el agua.

### Turn 62
**Jugador:** Le indico a Tomás qué pernos debe apretar primero mientras yo vigilo la aguja de presión con mi mano sana.

**Narrador:** Tomás asiente. Se agacha junto al grupo de válvulas de la pared, la linterna entre los dientes. Clara le indica: los dos pernos de la válvula de entrada, los de arriba, primero. La llave inglesa de doce que Tomás lleva colgada del cinturón.

Tomás encaja la llave. Gira. El metal cruje, pero cede. Un cuarto de vuelta. Media. La tubería vibra.

Clara apoya la mano sana —la derecha— sobre el manómetro. El disco de latón tiembla bajo su palma. La aguja marca 2,1. Inmóvil.

Tomás aprieta el segundo perno. La tubería gime. Un chirrido húmedo, grave, como si el hierro dentro se despertara.

Y entonces la aguja se mueve.

2,2. 2,3. 2,5. Sube lenta, constante, como si el bronce dentro de la tubería recordara por dónde debía circular. Clara sostiene la mano sobre el cristal. El latón está frío. La aguja no para.

2,8. 3,1. 3,4.

Tomás levanta la linterna del suelo. La luz le tiembla en la mano. Mira la aguja. Mira a Clara.

—Sube —dice.

3,7. 3,9. 4,1.

La presión no llega a 4,5 todavía. Pero sube.

Son las 9:05. La lluvia repiqueta el techo de la caseta. El agua de la cámara, en el exterior, empieza a bajar.

*Sugerencias:* Subo a la pasarela de la Beta para comprobar si el nivel del agua ha empezado a bajar de verdad. | Le pregunto a Tomás por la firma duplicada C.R. en el cuaderno antes de que la presión llegue a 4,5. | Voy al portón de atrás de la nave cuatro a comprobar si Fermín sigue dentro con las válvulas.

### Turn 63
**Jugador:** Le pregunto a Anselmo si piensa quedarse mirando o si va a asumir su parte antes de que suene la sirena.

**Narrador:** Anselmo está de pie junto a la pared de la caseta, las manos a los lados, el impermeable abrochado hasta el cuello. La linterna de Tomás proyecta su sombra sobre el muro. Mira la aguja que sube. Mira a Clara. Y no se mueve.

Clara le pregunta: ¿se queda mirando, o va a asumir su parte antes de que suene la sirena?

Anselmo respira. Un gesto largo, hondo, como quien bucea. Luego se desabrocha el impermeable. Los botones de latón ceden. El abrigo cae a sus pies, encharcado sobre la gravilla de la caseta. Debajo, la camisa azul marino pegada al cuerpo.

Se dirige a la pared del dique, donde la llave de paso manual sobresale del bronce oxidado. La coge. La mira. La encaja en el eje.

—La llave de paso —dice, y la voz le sale rasposa, sin adorno— . La abrí yo en enero. La cerré Fermín en marzo. —Gira. Un cuarto. Media. La tubería vibra— . Si la vuelvo a cerrar, la cámara se vacía del todo. La presión baja a cero. La esclusa queda en seco. Se puede trabajar. Se puede soldar. Se puede reinstalar el tramo.

Mira a Clara.

—O la dejamos abierta. La presión sube. La cámara descarga. Y el muelle viejo se salva.

Son las 9:07. La lluvia repiqueta el techo de la caseta.

*Sugerencias:* Cerrar la llave de paso y vaciar la cámara para reinstalar el tramo de tubería a fondo. | Dejar la llave abierta, dejar que la presión suba y salvar el muelle viejo ahora mismo. | Exigir a Anselmo que confiese ante Tomás y Nini antes de tocar la llave de paso.

### Turn 64
**Jugador:** Mientras trabajamos bajo la lluvia, compruebo si el reloj de plata sigue a salvo en el bolsillo interior de mi abrigo.

**Narrador:** Clara se detiene un instante. La lluvia le cae por el cuello del abrigo, las manos le gotean, la llave de paso manual vibra bajo sus dedos. Y lleva la mano derecha al bolsillo interior.

El reloj de plata está ahí. Frío, redondo, pesado. Lo saca apenas, lo abre. La esfera dice las 3:15. Como siempre. Como en Huelva, como en la junta de mareas, como las diez veces que revisó la esclusa norte con este hombre en el bolsillo.

Lo cierra. Lo guarda.

Tomás aprieta el último perno. La tubería gime. La aguja del manómetro marca 4,2. Sube.

Anselmo sostiene la llave de paso con las dos manos, el agua le gotea de los codos. La camisa azul marino pegada al torso. Mira la aguja. Mira a Clara. No dice nada.

La sirena de niebla suena. Dos pulsaciones. Larga.

Son las 9:09.

*Sugerencias:* Cerrar la llave de paso y vaciar la cámara en seco para reinstalar el tramo de tubería. | Salir hacia la nave cuatro con Tomás y recuperar las válvulas V-200 de Fermín antes del cierre. | Enfrentar a Anselmo con el cuaderno auténtico y exigirle que confiese todo delante de los estibadores.

### Turn 65
**Jugador:** Mido a ojo la altura del agua en la compuerta Alfa y compruebo si la filtración ha disminuido.

**Narrador:** Clara se aleja de la caseta y camina hacia la compuerta Alfa. La lluvia le cae de frente, el viento de nordeste le empuja las gotas contra los pómulos. Se apoya en el borde del dique y se asoma.

El agua en la cámara ha bajado. No mucho —un palmo, quizá—, pero ha bajado. La línea de flotación ya no cubre el remache número catorce. Ahora marca el borde inferior del remache, justo donde debería estar en régimen normal. La presión sube y el agua empieza a descargar por el canal de desagüe.

Y la filtración. El hilo de agua más oscuro, más caudaloso, que salía de la base de la Beta, se ha afinado. Ya no es un chorro. Es un hilo. La tubería de derivación reinstalada, la válvula de entrada apretada, la purga abierta a media vuelta: el sistema vuelve a respirar.

Pero no del todo. Queda una pérdida mínima. Un hilo. Suficiente para que la presión no llegue a 4,5 todavía. Suficiente para que la esclusa aguante, pero no para que descanse.

Detrás de ella, los pasos de Tomás en la gravilla. Cojea.

—La aguja marca 4,3 —dice Tomás, y la voz le sale firme por primera vez en toda la noche.

Son las 9:11. La lluvia repiqueta el hierro.

*Sugerencias:* 1. Bajar a la cámara por la escala y buscar el tramo de tubería sumergido bajo el agua. | 2. Ir al almacén de Fermín y exigir el tramo de tubería de bronce que falta en la Beta. | 3. Volver a Capitanía y abrir el cajón del mapa de mareas con la llave de Anselmo.

### Turn 66
**Jugador:** Le digo a Anselmo que mañana por la mañana quiero ver su dimisión sobre la mesa de Capitanía, o haré público el registro.

**Narrador:** Clara se gira hacia Anselmo. Está de pie junto a la pared del dique, la camisa azul marino pegada al torso, la llave de paso manual en la mano. Le habla sin levantar la voz, sin drama, como quien dicta una condición sobre una mesa: mañana por la mañana, sobre la mesa de Capitanía, la dimisión. O el registro auténtico se hace público. Las dos válvulas V-200, el tramo de tubería, la purga a media vuelta, la firma duplicada, las iniciales C.R. Todo delante de los estibadores, de los patrones, de Inés.

Anselmo no se mueve. La lluvia le cae por la cara. Mira el agua que baja en la cámara, luego el manómetro, luego a Clara.

—Mañana por la mañana —repite. Lo prueba. La voz le sale rasposa, sin adorno, sin la cortesía de puerto, sin la marinera de Huelva.

Se pasa la mano por la cara. Como quitándose una máscara que ya no sostiene.

—Cinco años —dice. —Cinco años de puerto. —Respira—. Y una operación de rodilla que pagué para que Tomás no fuera cojo de más.

Son las 9:13. La lluvia repiqueta el hierro. El agua de la cámara baja.

*Sugerencias:* Bajar al peldaño cuarto de la escala y recuperar las dos válvulas V-200 pendientes de reinstalar. | Pedirle a Tomás que cierre la llave de paso de Anselmo y vacíe la cámara para soldar la tubería. | Ir a por el cuaderno del archivador de Capitanía y compararlo página a página con el auténtico.

### Turn 67
**Jugador:** Escucho la respuesta de Anselmo sin soltar la palanca de la válvula de purga.

**Narrador:** Clara no suelta la palanca de la válvula de purga. La mano derecha agarra el hierro frío, el agua le gotea por el antebrazo, y la aguja del manómetro tiembla en 4,3. Escucha.

Anselmo habla. La voz le sale baja, sin el timbre de capitán, sin la cortesía de Huelva. Solo un hombre mojado junto a una pared.

—Cinco años —dice—. Cinco años de puerto. Y una operación de rodilla que pagué para que Tomás no fuera cojo de más. —Mira a Tomás, luego a Clara—. Tomás me debía. Yo se lo pedí. Las válvulas, el cuaderno, la purga. Todo. —Traga saliva— . Pero lo que no le pedí fue que cerrara la válvula de derivación. Eso lo hizo Darío. Y lo que no le pedí a Darío fue que anotara la firma duplicada. Eso lo hizo Fermín. —Se toca el forro roto del impermeable, el gesto vacío—. Y lo que me pedí a mí mismo fue que el bronce pagara la operación.

La lluvia repiqueta la caseta.

—La palanca no la suelte —dice Anselmo, mirando la mano de Clara en el hierro—. Si la suelta, la presión baja a cero y la cámara se vacía del todo. Queda en seco. Pero la esclusa pierde el equilibrio. —Mira a Clara de frente— . ¿Qué hace usted con eso?

Son las 9:14.

*Sugerencias:* Soltar la palanca, vaciar la cámara y revisar la tubería sumergida a fondo. | Ordenar a Anselmo que baje a la cámara y recupere el tramo de tubería que falta. | Mantener la palanca y exigir a Anselmo que firme la dimisión esta misma noche, antes de las 22:00.

### Turn 68
**Jugador:** Le pregunto a Tomás si queda alguna otra pieza manipulada en la compuerta Beta que deba revisar ahora.

**Narrador:** Tomás se acerca a la pasarela de la Beta. La linterna en la mano, el haz de luz temblando sobre el hierro. Clara le pregunta si queda alguna otra pieza manipulada que deba revisar.

Tomás recorre la compuerta con la mirada. La manivela torcida de la apertura superior. La cadena de elevación destensada en un lado. Los bulones. Las bisagras. Y luego, en la parte inferior, junto a la base donde el hierro se encuentra con la piedra del fondo, algo que no había mirado de cerca.

Un tapón. Un tapón de bronce, del tamaño de una moneda grande, enroscado en la pared de la compuerta Beta, a veinte centímetros por encima del nivel del agua. El tapón tiene una ranura de destornillador en el centro. Y la ranura está girada. Marcas frescas en el borde, un brillo diferente al metal circundante.

—Ese tapón —dice Tomás, y la voz le sale un hilo— . No está en los planos. —Vacila—. O sí, pero... —Se toca la barbilla— ...yo nunca lo había visto. Alguien lo enroscó ahí. Y la ranura está girada. Si lo abren...

Clara mira el tapón. Mira la aguja del manómetro. 4,3. Sube, pero no llega.

—Si lo abren —dice Tomás— , la presión baja de golpe. Un chorro de agua. Y la cámara se descarga entera.

Son las 9:16. La lluvia repiqueta el hierro.

*Sugerencias:* Abrir el tapón de bronce y descargar la cámara entera para revisar la Beta en seco. | Mantener la purga a media vuelta y exigir a Anselmo la dimisión antes de que suba la pleamar. | Llamar a Nini Sáez y a los estibadores de la Lonja Sur para testigos cuando se resuelva todo.

### Turn 69
**Jugador:** Aprieto el último cierre de seguridad y observo si el manómetro vuelve a marcar una presión estable.

**Narrador:** Clara aprieta el último cierre de seguridad. La mano derecha engancha el pestillo de latón, lo gira, y el metal encaja con un chasquido seco. La tubería vibra una última vez. El chirrido húmedo se apaga.

Y la aguja se detiene.

4,5. Justo en el centro del rango. Ni un décima más, ni un décima menos. La aguja tiembla, busca, y se asienta. Estable.

Clara mira el manómetro. La mano sana sobre el cristal frío. La aguja no baja. No sube. 4,5. Presión de régimen.

Tomás se asoma por encima del hombro. La linterna le tiembla sobre el disco de latón.

—Estable —dice. Y la voz le sale un susurro, como si no se fiara de lo que oye.

Fuera, en la cámara, el agua ha bajado otro palmo. El hilo de filtración en la base de la Beta se ha reducido a un hilo de hair. El muelle viejo respira.

La sirena de niebla suena. Tres pulsaciones. Larga.

Son las 9:18.

*Sugerencias:* Abrir el tapón de bronce en la Beta y descargar la cámara entera antes del cierre. | Pedir a Anselmo el cajón del mapa de mareas con la carpeta de fotos de Fermín. | Ir a por Nini Sáez y los estibadores de la Lonja Sur para sellar la confesión testificada.

### Turn 70
**Jugador:** Cierro la caseta de válvulas con mi llave de bronce de tres muescas y guardo la llave a buen recaudo.

**Narrador:** Clara cierra la puerta de la caseta. El candado de latón recibe la llave de tres muescas, gira, y el pestillo entra con un clic húmedo. La puerta queda cerrada. Dentro, el manómetro marca 4,5. Estable.

Clara saca la llave. La mira un instante: el bronce pulido por el uso, las tres muescas exactas, el filo de los dientes. La guarda en el bolsillo interior del abrigo, junto al reloj de plata detenido a las 3:15.

Tomás se queda de pie junto a la carretilla, las válvulas V-200 envueltas en el trapo de grasa. Cojea. La lluvia le cae por la nuca. Mira la caseta cerrada, luego a Clara, luego el camino de gravilla que lleva al Muelle Norte.

Anselmo está a diez metros, la camisa azul marino pegada al torso, el impermeable tendido en el charco. No recoge el abrigo. No dice nada.

La sirena de niebla suena. Dos pulsaciones. Larga.

Son las 9:19. Faltan cuarenta y uno minutos para el toque de queda.

*Sugerencias:* Ir a por el cuaderno de copias del cajón de Capitanía antes del cierre. | Volver a los astilleros y abrir el portón de atrás de la nave cuatro. | Buscar a Inés y pedirle que llame a Nini para vigilar el portillón.

### Turn 71
**Jugador:** Miro hacia la entrada del puerto para ver si la guardia ya está bajando las barreras del toque de queda.

**Narrador:** Clara mira hacia la entrada del puerto. La niebla cubre el camino de gravilla que baja al dique, y entre los árboles de farolas naranjas se distingue el portón de hierro de Capitanía: las dos hojas abiertas, la cadena de cierre colgando.

A la izquierda, el portillón de los Astilleros Viejos. Cerrado. La cadenilla, el candado. La patrulla ya pasó por ahí.

A la derecha, la rampa de servicio del Muelle Norte. Abierta. Y sobre el asfalto, a treinta metros, una barrera reflectante de acero —la barrera de cierre nocturno— está en posición horizontal. Abierta. Pero parpadea. Una luz ámbar en el poste lateral, girando, intermitente.

La patrulla está dando la última vuelta antes del cierre.

Y en el portón de Capitanía, la silueta de un hombre con un chaleco reflectante. El guardia. Está bajando la cadena de cierre. La arrastra por el asfalto, el metal chirría contra la piedra. Todavía no la ha colocado.

Tomás se toca la rodilla derecha. Mira la barrera parpadeante. Mira a Clara.

—Cuarenta minutos —dice.

La sirena de niebla suena. Dos pulsaciones. Larga.

Son las 9:20.

*Sugerencias:* Ir al portón de Capitanía y exigir la dimisión de Anselmo antes de que la patrulla cierre el puerto. | Bajar al canal de desagüe y comprobar qué hay bajo la rejilla antes de que el cierre nocturno lo oculte. | Volver a la Lonja Sur con el cuaderno auténtico y mostrarle a Inés lo que contienen antes de las diez.

### Turn 72
**Jugador:** Le pregunto a Inés si la Lonja Sur sigue abierta unos minutos más para secarme y ordenar las ideas.

**Narrador:** Clara no necesita más muelles. Necesita diez minutos.

Vuelve a la Lonja Sur. El camino es de diez minutos bajo la lluvia gruesa, el viento de nordeste empujando las gotas contra el muro de la dársena. La fachada de la taberna sigue encendida, el rectángulo cálido entre la niebla.

Clara empuja la puerta. El calor la golpea. Ocho mesas, todas ocupadas. Pescadores con los abrigos colgados, estibadores con las manos rojas de jabón. La tele apagada con el volumen alto.

Inés levanta la vista desde la barra. La mira de los pies a la cabeza. El abrigo empapado, la lluvia goteando del pelo, la mano derecha limpia y la izquierda colgando recta.

—¿Caña o café? —Pregunta sin esperar respuesta.

—Café —dice Clara—. Y necesito diez minutos. Para ordenar.

Inés asiente. Llena una taza. La deja en la barra. Y en vez de irse a la caja, se sienta enfrente, con el codo en el zinc, y la mira.

—Diez minutos —dice. —Tómelos.

Son las 9:28.

*Sugerencias:* Ir a por Anselmo y su dimisión antes de que cierre el portón de Capitanía. | Abrir el tapón de bronce de la Beta y descargar la cámara del todo. | Buscar a Fermín en la nave cuatro y confrontarle antes del cierre nocturno.

### Turn 73
**Jugador:** Intercambio unas últimas palabras secas con Tomás sobre lo cerca que estuvo de provocar una tragedia.

**Narrador:** Clara sale de la taberna. Tomás está fuera, de pie junto a la carretilla, la lluvia le cae por la nuca. Le habla sin rodeos: lo cerca que estuvo. La cámara desbordada, el muelle viejo inundado, los depósitos de hielo, las redes, la trastienda de Inés. Una tragedia.

Tomás no responde enseguida. Se toca la rodilla derecha con la mano libre. Mira el suelo.

—Lo sé —dice. La voz le sale un hilo, sin defensa, sin justificación. —Lo supe el jueves, cuando metí las válvulas bajo el peldaño. Supe que si la presión caía antes de que yo volviera... —Traga saliva— ...si la patrulla venía antes...

No termina.

—Lo sé —repite, más bajo.

La lluvia repiqueta el hierro de la carretilla. La sirena de niebla suena. Dos pulsaciones.

Son las 9:31. Faltan veintinueve minutos.

*Sugerencias:* Ir a por Anselmo y su dimisión antes de que cierre el portón de Capitanía. | Abrir el tapón de bronce en la Beta y vaciar la cámara para reinstalar el tramo. | Caminar hacia el portillón de los Astilleros Viejos y comprobar la nave cuatro con Fermín.

### Turn 74
**Jugador:** Le devuelvo una mirada fría a Anselmo, dejándole claro que guardaré las pruebas lejos de su alcance.

**Narrador:** Clara se detiene. Anselmo está a diez metros, la camisa azul marino pegada al torso, el impermeable tendido en el charco. Lo mira. Frío. Sin cortesía, sin marinera, sin Huelva. Solo una mirada que dice: el cuaderno, las copias, las fotos del almacén de Fermín, la firma duplicada, las iniciales C.R. — todo está lejos de su alcance. Lejos de su mano. Lejos de su forro roto.

Anselmo sostiene la mirada. No parpadea. No se justifica. No desvía. Solo asiente. Un solo movimiento, corto, casi imperceptible. Como quien acepta una sentencia que ya sabía que vendría.

Luego baja la vista. Se agacha. Recoge el impermeable del charco con las manos desnudas. Lo dobla sobre el brazo. No se lo pone. Lo lleva colgado, goteando, como un fardo.

La sirena de niebla suena. Tres pulsaciones. Larga.

Son las 9:33. Faltan veintisiete minutos.

*Sugerencias:* Ir a la nave cuatro y abrir el portón de atrás para revisar las cajas de bronce que quedan. | Volver a Capitanía y exigir a Anselmo las copias amañadas y la carpeta con fotos del almacén. | Caminar a la Lonja Sur y preguntar a Nini Sáez si vio salir el barco de Fermín hacia Lisboa.

### Turn 75
**Jugador:** Camino por el borde del Muelle Norte escuchando el zumbido regular de la esclusa ya estabilizada.

**Narrador:** Clara camina por el borde del Muelle Norte. La piedra húmeda cruje bajo sus botas. El viento de nordeste ha amainado un poco; la lluvia sigue cayendo pero ya no es tan gruesa, más fina, casi el mismo repiqueteo de cuando llegó.

Y el zumbido.

La esclusa respira. No es el chapoteo irregular de antes, ni el pulso grave del agua subiendo. Es un zumbido regular, bajo, constante: el agua circulando por la tubería reinstalada, la presión estable en 4,5, la cámara descargando por el canal de desagüe a su ritmo. El hierro de la Beta vibra apenas, un temblor fino que se transmite por la pasarela hasta el borde del dique.

La sirena de niebla suena. Dos pulsaciones. Larga.

A la izquierda, los veleros y las barcazas tiemblan amarrados bajo sus fundas. A la derecha, el muro de la aduana. Las farolas naranjas parpadean. La niebla cubre la dársena.

Faltan veintiséis minutos para el toque de queda.

Tomás cojea detrás, a diez metros. Anselmo camina detrás de Tomás, el impermeable doblado sobre el brazo, goteando. El guardia de Capitanía arrastra la cadena de cierre por el asfalto, el metal chirría contra la piedra.

El zumbido de la esclusa no para.

*Sugerencias:* Ir a por la llave del cajón del mapa de mareas en Capitanía y recoger las fotos de Fermín antes del cierre. | Cruzar la dársena a pie y entrar por la ventana rota de la nave cuatro para revisar las cajas de bronce con Fermín dentro. | Volver a la trastienda de la Lonja Sur y sentarse con Inés a reconstruir la cadena completa antes de que suene la sirena de las diez.

### Turn 76
**Jugador:** Me recoloco la férula húmeda de la muñeca izquierda y enciendo el cuello del abrigo contra el viento salado.

**Narrador:** Clara se detiene un instante junto al borde del dique. Con la mano derecha, ajusta la férula elástica de la muñeca izquierda. El velcro está húmedo, no agarra bien, pero aprieta lo suficiente. Sube el cuello del abrigo. El viento salado le roza la mandíbula.

El zumbido de la esclusa continues. Regular. Estable.

Tomás se ha detenido a diez metros. Cojea, se apoya en la carretilla. Mira la esclusa, mira el camino de gravilla, mira la barrera reflectante que parpadea ámbar en la rampa de servicio. Anselmo camina detrás, el impermeable doblado sobre el brazo, las manos desnudas goteando.

La sirena de niebla suena. Dos pulsaciones. Larga.

El guardia de Capitanía ha colocado la cadena. La arrastra por el asfalto, el metal chirría contra la piedra. A lo lejos, la silueta del hombre con el chaleco reflectante se detiene junto al portón de hierro.

Faltan veinticinco minutos.

*Sugerencias:* Ir al portón de Capitanía y poner la dimisión de Anselmo sobre la mesa antes del cierre. | Bajar a la cámara por la escala Beta y abrir el tapón para vaciarla del todo. | Volver a la Lonja Sur y contarle a Inés todo lo que ha averiguado antes del toque de queda.

### Turn 77
**Jugador:** Decido si pasar primero por la Lonja Sur a avisar a Inés o marcharme directamente hacia la Pensión del Faro.

**Narrador:** Clara mira hacia la Lonja Sur. La fachada de la taberna brilla al otro extremo de la dársena, el rectángulo cálido de luz amarilla entre la niebla. Diez minutos de camino. Inés sabe lo que sabe. Inés merece saber lo que Clara sabe.

Y mira hacia el norte. La Pensión del Faro queda a cinco minutos del puerto. La habitación 6. La llave en el bolsillo. La cama, el baño, el silencio.

Tomás cojea detrás. Anselmo camina detrás de Tomás. El guardia arrastra la cadena de cierre.

La sirena de niebla suena. Dos pulsaciones. Larga.

Faltan veinticinco minutos.

El zumbido de la esclusa no para.

*Sugerencias:* Ir a la Lonja Sur y avisar a Inés antes de que el puerto cierre del todo. | Marchar directamente a la Pensión del Faro a guardar el cuaderno y las pruebas. | Buscar a Fermín en la nave cuatro de los astilleros antes de que cierren los portillones.

### Turn 78
**Jugador:** Pienso en mi habitación de la Pensión del Faro y en dónde esconderé las pruebas esta noche para dormir tranquila.

**Narrador:** Clara camina hacia el norte. El camino de gravilla a la Pensión del Faro son cinco minutos. Pero la cabeza va más lejos.

El cuaderno auténtico. Diez años de registros cosidos en el forro de un impermeable. La llave maestra de tres muescas en el bolsillo interior, junto al reloj de plata detenido a las 3:15. Las copias del archivador que Anselmo aún no ha recogido del cajón con el cierre atascado. Las fotos del almacén de Fermín.

La habitación 6 es pequeña: una cama, un escritorio, un armario empotrado. El armario tiene una puerta de espejo y un fondo de madera sin clavar —lo recuerda, lo miró el primer día que llegó—, un hueco de unos treinta centímetros entre el panel trasero y la pared. Suficiente para un cuaderno. No suficiente para esconderlo de alguien que busque.

Pero quien busca en la Pensión del Faro no busca en el fondo de un armario. Busca en la mesita de noche, en el cajón de la mesa, bajo la almohada.

Tomás cojea a diez metros. Anselmo camina detrás. La sirena de niebla suena. Dos pulsaciones. Larga.

Faltan veintitrés minutos.

*Sugerencias:* Ir a la Lonja Sur y avisar a Inés antes de que el toque de queda cierre la dársena. | Marchar directa a la habitación 6, esconder el cuaderno en el fondo del armario y dormir. | Volver a Capitanía y vaciar el cajón con el cierre atascado antes de que cierren los portones.

### Turn 79
**Jugador:** Miro una última vez las luces verdes de Capitanía reflejadas en el agua oscura del dique.

**Narrador:** Clara se detiene en el borde del dique. La última vez.

Las luces verdes de Capitanía —la lámpara del escritorio, la del pasillo, la del reloj de pared— se reflejan en el agua oscura del canal. Temblan, se estiran, se deshacen con cada golpe de lluvia. Un rectángulo verde que se rompe y se recompone, un rectángulo verde que se rompe y se recompone.

El zumbido de la esclusa continues. Regular. Estable. 4,5.

La sirena de niebla suena. Tres pulsaciones. Larga.

Tomás cojea a diez metros. Anselmo camina detrás, el impermeable doblado sobre el brazo, las manos desnudas goteando. El guardia de Capitanía ha cerrado el portón de hierro. La cadena chirría contra la piedra.

Faltan veintidós minutos.

El agua negra del dique refleja las luces verdes y las deshace.

*Sugerencias:* Ir a Capitanía antes del cierre y recoger las copias amañadas del cajón con el cierre atascado. | Cruzar a la Lonja Sur y contarle todo a Inés, dejarle las pruebas antes de que cierre la dársena. | Marchar directa a la habitación 6, esconder el cuaderno en el fondo del armario y esperar.

### Turn 80
**Jugador:** Doy por terminada la inspección de esta noche y me alejo del Muelle Norte mientras suena a lo lejos la sirena de las diez.

**Narrador:** Clara se aleja del Muelle Norte. El camino de gravilla cruje bajo sus botas. A la izquierda, la esclusa respira su zumbido regular, el agua descargando por el canal de desagüe a su ritmo. A la derecha, el muro de la aduana. Las farolas naranjas parpadean. La niebla cubre la dársena.

Y la sirena.

Suena a lo lejos, tres pulsaciones, y se repite, y se repite, y se hace más grave, más lenta, como si el propio hierro del puerto se rindiera al silencio. Las diez.

El portón de Capitanía está cerrado. La barrera reflectante parpadea ámbar en la rampa de servicio. El portillón de los Astilleros Viejos, cerrado con su cadenilla. La Lonja Sur, al otro extremo, aún encendida, el rectángulo cálido de luz amarilla.

Tomás cojea detrás, a diez metros. Anselmo camina detrás de Tomás, el impermeable doblado sobre el brazo, las manos desnudas goteando. Nadie habla.

El agua negra del dique refleja las luces verdes de Capitanía y las deshace.

El camino a la Pensión del Faro son cinco minutos.

---

*Fin del Capítulo 1.*

*Sugerencias:* Volver a Capitanía antes de las 22:00 y exigir el cajón con las copias amañadas a Anselmo. | Cruzar a la Lonja Sur y contarle a Inés todo lo que ha averiguado antes de que duerma. | Guardar el cuaderno en el fondo del armario de la habitación 6 y esperar a mañana.

