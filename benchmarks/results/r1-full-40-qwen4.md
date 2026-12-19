# R1 Validation Report: `full-40` (Qwen4-35B-A3B-Uncensored)

- **Full engine (Part 3 + Goal Checks + Suggestions):** `True`
- **Total turns:** 40
- **Total elapsed:** 00:21:53
- **Turn 1 cold TTFT:** 5540 ms (`prompt=806`, `cache=1415`)
- **Warm turns (2..40) avg cache hit:** 2685,2%
- **Warm turns avg TTFT:** 2419 ms (max 2821 ms)
- **Avg completion speed:** 18,2 tok/s
- **Final prompt tokens:** 301 (cached: 16.999)
- **Suggestions valid (2-3 items):** 39/40

## Final Goal States

- `[g-01]` (Chapter / **Achieved**): Que Clara consiga ver u obtener el cuaderno de registros de compuertas (originalmente en la Oficina de Capitanía).
  - Postpone reason: Clara rechazó la invitación de Anselmo a la Oficina de Capitanía y se dirigió a la Taberna de la Lonja Sur sin pisar el edificio. El cuaderno original sigue en el segundo cajón del archivador de compuertas en Capitanía. Solo tiene la copia de campaña con la enmienda V.T. | Resume hint: Clara puede acceder a la Oficina de Capitanía más adelante en el capítulo (sola, con Anselmo, o por otra vía) para consultar el registro original y la enmienda completa.
  - Close reason: Anselmo ha sacado el cuaderno auténtico de tapas azules del forro de su impermeable y lo ha dejado sobre el maletín abierto, accesible para Clara. Las fechas del veintidós al veinticinco de marzo están identificadas. Clara lo tiene delante, físicamente en la escena.
- `[g-02]` (Chapter / **Achieved**): Que Clara descubra que Tomás Varo desmontó y vendió válvulas de bronce de la esclusa norte.
  - Close reason: Varo ha confesado de forma directa y detallada que fue él quien desmontó las cuatro válvulas laterales derechas de la Beta el martes por la noche, que Anselmo le dio la llave maestra de la caseta, que el sobrino del capitán le abrió la puerta de servicio, y que cobró doscientos euros. Además reveló que Anselmo le pidió previamente que abriera la Beta y dejara la presión caída para que la avería fuera visible. La confesión es completa, sin ambigüedad, y Clara ha destruido el albarán falsificado.
- `[g-03]` (Story / **Active**): Que Clara decida qué hacer con la verdad sobre el sabotaje de la esclusa antes del toque de queda de las 22:00.

## Periodic Goal Checks

### At Turn 10 (cache=6046/312, TTFT=3513 ms)
- `g-01` -> **postpone**: Clara rechazó la invitación de Anselmo a la Oficina de Capitanía y se dirigió a la Taberna de la Lonja Sur sin pisar el edificio. El cuaderno original sigue en el segundo cajón del archivador de compuertas en Capitanía. Solo tiene la copia de campaña con la enmienda V.T. (resume: Clara puede acceder a la Oficina de Capitanía más adelante en el capítulo (sola, con Anselmo, o por otra vía) para consultar el registro original y la enmienda completa.)
- `g-02` -> **progress**: Se han confirmado pistas sólidas: cuatro válvulas arrancadas, marcas frescas de llave inglesa en los pernos, enmienda con iniciales V.T. en la copia de campaña, y Varo sin reloj ni coartada horaria clara. Falta la confirmación directa de que Varo desmontó Y vendió las válvulas.
- `g-03` -> **keep**: El objetivo de nivel Story sigue activo. Clara aún no ha reunido toda la información necesaria para tomar una decisión final sobre el sabotaje. El toque de queda a las 22:00 es la presión temporal vigente.
### At Turn 20 (cache=9874/314, TTFT=2747 ms)
- `g-02` -> **progress**: Avance significativo: Clara ha confirmado físicamente las cuatro válvulas arrancadas (marcas frescas de llave inglesa en los pernos), la enmienda V.T. en el registro de mantenimiento, el comportamiento inusual de Varo (propina de más, dos visitas a la Lonja), y que un hombre que cojea empujó una carretilla pesada por la puerta de servicio del Muelle Norte. Además, Clara ha visto a una figura que cojea bajo la luz de un varadero en la dársena este, posiblemente Varo. La evidencia se acumula pero falta la confirmación directa: las válvulas físicas, el libro de Caballo, o la confesión de Varo.
- `g-03` -> **progress**: Clara ha definido su estrategia: no confía en Capitanía, prefiere la información de los estibadores y el bajo mundo portuario. Ha identificado a Damián Serrat como intermediario y la calle del Horno como siguiente paso. Ha salido de la taberna hacia los astilleros de la dársena este. La decisión de qué hacer con la verdad sigue abierta, pero el camino que Clara elige para averiguarla se está concretando. Faltan menos de dos horas para el toque de queda.
### At Turn 30 (cache=13895/314, TTFT=2802 ms)
- `g-01` -> **activate**: Anselmo acaba de revelar que el cuaderno original no está en su oficina sino cosido en el forro interior de su impermeable. El objetivo vuelve a estar Active en escena: Clara puede ahora exigirlo directamente al capitán, pero aún no lo ha obtenido. (resume: Clara puede pedir a Anselmo que saque el cuaderno del forro del impermeable, o usar otra vía para obtenerlo antes de que el toque de queda cierre el acceso.)
- `g-02` -> **achieve**: Varo ha confesado de forma directa y detallada que fue él quien desmontó las cuatro válvulas laterales derechas de la Beta el martes por la noche, que Anselmo le dio la llave maestra de la caseta, que el sobrino del capitán le abrió la puerta de servicio, y que cobró doscientos euros. Además reveló que Anselmo le pidió previamente que abriera la Beta y dejara la presión caída para que la avería fuera visible. La confesión es completa, sin ambigüedad, y Clara ha destruido el albarán falsificado.
- `g-03` -> **progress**: Clara ya ha confrontado a Anselmo con las piezas de bronce, la hora exacta de la avería y la discrepancia de los registros. Anselmo ha admitido implícitamente su papel y ha revelado que lleva el cuaderno original cosido en el forro. La decisión final de qué hacer con la verdad sigue pendiente, pero el tablero está casi completo: falta el cuaderno como prueba documental y falta que Clara decida el curso de acción antes de las 22:00.
### At Turn 40 (cache=17387/271, TTFT=2425 ms)
- `g-01` -> **achieve**: Anselmo ha sacado el cuaderno auténtico de tapas azules del forro de su impermeable y lo ha dejado sobre el maletín abierto, accesible para Clara. Las fechas del veintidós al veinticinco de marzo están identificadas. Clara lo tiene delante, físicamente en la escena.
- `g-03` -> **progress**: Clara ha reunido la cadena de evidencia (cuaderno, confesión de Varo, albarán quemado, portero, ubicación de las válvulas sumergidas) y ha confrontado a Anselmo cara a cara. Falta que abra el cuaderno, lea los tres días, y decida explícitamente qué hacer con todo antes de que suene la sirena de las 22:00. Faltan catorce minutos.

## Telemetry Table (Sampled / All Turns)

| Turn | Prompt tok | Cached tok | Cache % | TTFT (ms) | Gen tok | Gen tok/s | Sug |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 1 | 806 | 1415 | 175.6% | 5540 | 410 | 18.4 | 3 |
| 2 | 335 | 2335 | 697.0% | 2336 | 388 | 18.6 | 3 |
| 3 | 331 | 2763 | 834.7% | 2310 | 358 | 18.3 | 3 |
| 4 | 336 | 3157 | 939.6% | 2411 | 450 | 17.6 | 2 |
| 5 | 334 | 3649 | 1092.5% | 2348 | 444 | 18.0 | 3 |
| 6 | 344 | 4132 | 1201.2% | 2391 | 346 | 19.0 | 3 |
| 7 | 338 | 4527 | 1339.3% | 2359 | 373 | 18.8 | 3 |
| 8 | 348 | 4943 | 1420.4% | 2291 | 305 | 18.7 | 0 |
| 9 | 343 | 5301 | 1545.5% | 2316 | 354 | 18.7 | 2 |
| 10 | 341 | 5702 | 1672.1% | 2331 | 298 | 17.6 | 3 |
| 11 | 471 | 6046 | 1283.7% | 2495 | 414 | 18.6 | 3 |
| 12 | 453 | 6516 | 1438.4% | 2458 | 326 | 17.9 | 3 |
| 13 | 458 | 6879 | 1502.0% | 2646 | 245 | 17.5 | 3 |
| 14 | 463 | 7166 | 1547.7% | 2666 | 375 | 18.3 | 3 |
| 15 | 463 | 7588 | 1638.9% | 2477 | 386 | 18.6 | 3 |
| 16 | 461 | 8021 | 1739.9% | 2408 | 356 | 18.7 | 3 |
| 17 | 454 | 8422 | 1855.1% | 2381 | 252 | 18.6 | 3 |
| 18 | 461 | 8712 | 1889.8% | 2357 | 284 | 17.2 | 3 |
| 19 | 455 | 9040 | 1986.8% | 2404 | 317 | 18.5 | 3 |
| 20 | 454 | 9396 | 2069.6% | 2337 | 441 | 18.0 | 3 |
| 21 | 453 | 9874 | 2179.7% | 2469 | 370 | 17.8 | 3 |
| 22 | 465 | 10281 | 2211.0% | 2821 | 450 | 17.9 | 3 |
| 23 | 469 | 10781 | 2298.7% | 2370 | 331 | 18.2 | 3 |
| 24 | 456 | 11165 | 2448.5% | 2342 | 373 | 18.2 | 3 |
| 25 | 461 | 11576 | 2511.1% | 2436 | 390 | 17.8 | 3 |
| 26 | 462 | 12011 | 2599.8% | 2661 | 395 | 18.1 | 3 |
| 27 | 460 | 12451 | 2706.7% | 2593 | 315 | 18.6 | 3 |
| 28 | 463 | 12810 | 2766.7% | 2404 | 366 | 17.8 | 3 |
| 29 | 458 | 13223 | 2887.1% | 2546 | 338 | 18.1 | 3 |
| 30 | 457 | 13603 | 2976.6% | 2418 | 251 | 18.3 | 3 |
| 31 | 297 | 13895 | 4678.5% | 2719 | 299 | 18.0 | 3 |
| 32 | 302 | 14234 | 4713.2% | 2320 | 304 | 18.1 | 3 |
| 33 | 294 | 14583 | 4960.2% | 2267 | 293 | 18.9 | 3 |
| 34 | 294 | 14913 | 5072.4% | 2269 | 222 | 18.6 | 3 |
| 35 | 301 | 15172 | 5040.5% | 2275 | 282 | 17.9 | 3 |
| 36 | 301 | 15498 | 5148.8% | 2560 | 310 | 18.2 | 3 |
| 37 | 293 | 15852 | 5410.2% | 2346 | 329 | 17.9 | 3 |
| 38 | 305 | 16217 | 5317.0% | 2257 | 321 | 17.1 | 3 |
| 39 | 304 | 16586 | 5455.9% | 2241 | 366 | 19.1 | 3 |
| 40 | 301 | 16999 | 5647.5% | 2323 | 344 | 19.0 | 3 |

## Full Transcript

### Turn 0

**Narrador:** # Capítulo 1 — La Esclusa de Sal

---

La lluvia cae fina sobre el Muelle Norte, ese tipo de llovizna salobre que no moja de golpe sino que va impregnando todo: el hierro, la piedra, los nudillos. Son poco más de las siete y cuarto de la tarde y la esclusa norte respira mal. El agua, que debería asentarse en el canal, vibra contra las compuertas con un temblor grave, casi orgánico, como si algo dentro de la estructura todavía intentara corregirse solo.

Tomás Varo está a diez metros, junto a la caseta de válvulas, con las manos metidas en los bolsillos del mono azul y el peso repartido en la pierna buena. Cojea más de lo habitual. Cada pocos segundos mira hacia la esclusa, hacia el muelle, hacia nada. La sirena de niebla suena a lo lejos, dos pulsaciones y silencio, y el olor a gasóleo se mezcla con el salitre que deja la marea baja.

La puerta de la caseta de válvulas está entornada. El candado de latón cuelga abierto de un eslabón, sin llave dentro, oscilando apenas con la brisa del dique. Del otro lado se distingue la silueta de las manivelas principales y, en el suelo de hormigón, una mancha oscura que podría ser aceite o podría ser otra cosa.

Al fondo del muelle, la silueta del capitán Anselmo Rueda se acerca caminando deprisa entre los fardos amarrados, con el impermeable azul marino abotonado hasta el cuello y los botones de latón brillando húmedos bajo la luz caliza del farol. No lleva paraguas. No lleva nada. Solo un maletín de cuero que sujeta contra el costado con la mano izquierda, y sus botas de suela gorda golpean la piedra mojada con un ritmo que intenta ser casual pero no lo consigue.

—Niña Nori —dice al llegar, a un metro de distancia

### Turn 1
**Jugador:** Me ajusto la férula de la muñeca izquierda y examino el borde de la esclusa norte bajo la lluvia. ¿Cómo están las dos compuertas?

**Narrador:** Anselmo se queda de pie, con el maletín colgando de los dedos, mirando cómo Clara se ajusta la férula y se inclina hacia el borde del dique. La lluvia le repunta en las gafas. No dice nada. Espera.

Desde donde ella está, la compuerta Alfa —la exterior, la que da al mar abierto— muestra un estado razonable: las bisagras de hierro están engrasadas, los bulones apretados, el canto inferior cortando la agua con una junta estanca que aún aguanta. El bronce de las manivelas tiene esa pátina verde oscura del metal que lleva décadas en salitre, pero las roscas parecen intactas.

La Beta, la interior, es otra historia. A través del canal angosto entre ambas compuertas, Clara puede ver el flanco derecho de la Beta a la altura de la línea de carga. Falta un sector de aproximadamente cuarenta centímetros de ancho donde antes habría habido las cuatro válvulas de presión que regulan el caudal lateral. El hueco está a dos metros bajo la pasarela, visible solo agachándose y esquivando el borde resbaladizo de musgo. Los orificios de los tornillos de anclaje siguen ahí, oxidados, pero sin válvulas. Alrededor, el hormigón del estribo está húmedo de forma irregular, como si alguien hubiera abierto y cerrado una escotilla recently.

El agua vibra más fuerte en ese tramo. No es caudal. Es vacío.

—Le faltan las válvulas laterales derechas —Anselmo habla ahora, sin acercarse más, con esa voz de capitán que suena a quien ya había preparado la frase—. Varo me dijo que al llegar encontró la presión caída. Yo no he tocado nada.

Tomás Varo traga saliva. Mira al suelo.

*Sugerencias:* Abrir la caseta de válvulas con mi llave maestra y revisar el interior. | Interrogar a Tomás Varo sobre quién más ha tenido acceso a las válvulas de la Beta. | Subir a la pasarela para examinar el estribo derecho de la Beta desde arriba.

### Turn 2
**Jugador:** Saco mi llave de bronce con tres muescas y abro la caseta de válvulas para revisar el manómetro de presión.

**Narrador:** La llave entra en la cerradura con ese giro corto y exacto que solo dan las muescas bien conocidas. El cerrojo de latón cede con un clic húmedo. Clara empuja la puerta y el olor la golpea: aceite hidráulico rancio, óxido, y algo más —un fondo metálico, limpio, casi dulce, como el aliento de una moneda recién acuñada.

La caseta es estrecha. A la izquierda, el manómetro principal: un disco de cobre del tamaño de un plato, con la aguja caída en cero y un arañazo profundo en la esfera que no parece accidental. A la derecha, las tres manivelas de control de las compuertas, cada una con su palanca de acero y su indicador de posición. Alfa: cerrada. Beta: entreabierta, apenas unos grados, como si alguien la hubiera dejado sin terminar de ajustar.

Y en el suelo, junto a la pared del fondo, un trasto de trapos embadurnados de grasa y un carrete de cable eléctrico cortado. La mancha oscura que se veía desde fuera es un charco de aceite hidráulico que gotea desde una conexión desmontada en la tubería lateral. No es una avería. Es un desmontaje.

Detrás de los trapos, la pared tiene cuatro marcas de tuerca limpias donde el óxido no llega. Cuatro. Cuatro válvulas arrancadas.

Anselmo se asoma por la puerta sin entrar.

—¿Qué dice el registro de mantenimiento? —pregunta, y señala el cuaderno de tapas azules que asoma medio abierto dentro de un cajonetes bajo la estantería de herramientas.

Tomás Varo, fuera, da un paso hacia la puerta.

*Sugerencias:* Abrir el cuaderno de mantenimiento azul y comparar las fechas de la última revisión con las marcas de tuerca limpias. | Interrogar a Tomás Varo sobre el cable cortado y los trapos con grasa antes de que se dé cuenta de que son prueba. | Salir de la caseta y bajar a la pasarela para examinar de cerca el hueco donde faltan las válvulas de la compuerta Beta.

### Turn 3
**Jugador:** Llamo a Tomás Varo para que se acerque. Le pregunto directamente qué ocurrió exactamente cuando cayó la presión.

**Narrador:** Tomás obedece. Sale de la caseta con ese paso corto y cojo que se nota más cuando tiene prisa que cuando camina despacio, y se detiene en el umbral con las manos abiertas delante, como quien declara ante un juez sin saberlo. Anselmo no se aparta, pero tampoco entra del todo; se hace a un lado con el maletín bajo el brazo y esa media sonrisa suya de capitán que quiere decir *no me miréis a mí*.

—Cuando cayó la presión —empieza Varo—, era mi segundo turno de tarde y yo ya había bajado a revisar el sello de la Beta porque me había quedado una fuga pequeña desde la marea de la mañana. Nada grave. Un goteo. Routine, ¿sabe? —Se limpia los dedos en el mono—. Y de repente el manómetro se va a cero. De cero, señora Nori. Como si alguien... —Se le quiebra la voz, mira el suelo— Como si abriera una derivación que yo no tenía registrada. Fui a la Beta y vi la conexión suelta. Volví a la caseta y ya no había manera de recuperarla. Llamé al capitán y...

Se calla. Traga saliva. La lluvia le gotea desde el gorro despegado.

—¿Y quién más ha estado en la caseta desde que terminó su turno ayer?

Anselmo tose. Abrocha más el impermeable.

—Esa es labor tuya, Niña Nori. Para eso volviste.

El charco de aceite sigue goteando. La aguja del manómetro no se mueve.

*Sugerencias:* Revisar el cuaderno de mantenimiento de tapas azules que está en el cajón de la caseta. | Preguntar a Tomás Varo si reconoce el cable eléctrico cortado del suelo. | Pedirle a Anselmo el registro de accesos a la caseta desde Capitanía.

### Turn 4
**Jugador:** Observo cómo camina Tomás hacia la caseta y le señalo las marcas frescas de llave inglesa en los pernos de bronce.

**Narrador:** Varo se acerca a la pared del fondo. La luz caliza de la lámpara de la caseta cae sobre los cuatro pernos de bronce donde antes estaban ancladas las válvulas laterales derechas. Y ahí están: las huellas. Marcas frescas de llave inglesa en el metal, surcos paralelos en el óxido que no se han oxidado aún porque tienen menos de veinticuatro horas. El bronce bajo las muescas reluce limpio, sin esa pátina verde que cubre todo lo demás. Alguien los giró esta tarde, o muy entrado el día de ayer.

Varo lo ve. Se le tensa la mandíbula.

—Alguien los aflojó —dice, y su voz suena a que está intentando convencerse a sí mismo—. Yo solo llegué y encontré...

—¿Encontraste o desmontaste?

Anselmo se aparta de la puerta y entra en la caseta. Sus botas de suela gorda pisan el charco de aceite sin esquivarlo. Abre el maletín de cuero sobre el banco de herramientas con un gesto tranquilo, casi doméstico, y saca un carpeta de registros con el lomo de cartón hinchado por la humedad. La pone en el mostrador. La abre.

—Los registros de la esclusa —dice, y el tono es de quien facilita las cosas—. Última entrada de mantenimiento: veintidós de marzo, inspección de juntas por el técnico municipal. Antes que eso, nada raro desde febrero.

Gira la carpeta hacia Clara. Las páginas están escritas a mano, con tinta azul, en una caligrafía apretada y constante. Pero en la última hoja, la fecha del veintidós de marzo tiene una enmienda: alguien ha añadido una línea con tinta distinta, más negra, que dice *«revisión parcial de válvulas laterales — V.T.»*. Las iniciales coinciden.

Varo mira la hoja por encima del hombro de Anselmo. Se le vacía la cara

*Sugerencias:* 1. Examinar la enmienda de la hoja y exigir a Varo que explique la tinta negra.
2. Bajar a la Beta por la escala metálica y comprobar el estado de las válvulas arrancadas.
3. Preguntar a Anselmo quién más tenía copia de la llave de la caseta de válvulas. | option_a_index

### Turn 5
**Jugador:** Le digo a Tomás que no me sirve su versión de 'desgaste normal'. Quiero saber quién firmó el mantenimiento de esta tarde.

**Narrador:** Tomás se queda con la espalda contra la pared de la caseta, los cuatro pernos desnudos detrás de él como si lo señalaran. La lluvia golpea el tejado de chapa con un repiqueteo sordo.

—Desgaste normal —repite Clara y las palabras caen entre los dos como un objeto pesado.

Varo se pasa la mano por la boca. La mira. La vuelve a mirar. Después mira a Anselmo, que hojea la carpeta con la calma de quien ya ha leído esa página muchas veces.

—El mantenimiento de esta tarde... —Varo busca en el mono un bolígrafo que no tiene, se toca los bolsillos, se detiene—. No firmé yo ningún parte de tarde. Yo no sabía que había trabajo programado. El turno de tarde era revisión de rutina, la que hago los martes. Nada más.

—¿Y quién más hace turnos de tarde en la esclusa?

Anselmo cierra la carpeta. La sostiene con una mano, sin devolverla aún al maletín.

—El cuaderno de Capitanía tiene el parte de cada intervención —dice, y hay un matiz en su voz, algo entre la cortesía y la muralla—. Solo hay un ejemplar oficial en la oficina. El de aquí es la copia de campaña que uso para inspecciones rápidas.

Le tiende la carpeta a Clara. El cartón está húmedo pero las páginas se giran bien. Varo se asoma por encima de su hombro, buscando la línea enmiendada con las iniciales V.T., pero Anselmo gira la carpeta con un movimiento sutil de muñeca y la deja en las manos de Clara.

Fuera, la sirena de niebla vuelve a sonar. Dos pulsaciones. El agua de la Beta vibra contra el hueco de las válvulas arrancadas.

—Son las siete y cincuenta y cinco —dice Anselmo, mirando el puño de su reloj—. Si quiere el original, está en mi oficina. A dos minutos de aquí.

*Sugerencias:* Ir a la Oficina de Capitanía y exigir el cuaderno original de intervenciones de hoy. | Registrar la copia de campaña y fotografiar las cuatro marcas de llave inglesa antes de salir de la caseta. | Interrogar a Varo sobre quién más tiene acceso a la caseta de válvulas además de él y el capitán.

### Turn 6
**Jugador:** Saco el reloj de plata de mi bolsillo por costumbre, miro la esfera sin esperar que me dé la hora real, y le pregunto a Tomás qué hora es ahora mismo.

**Narrador:** Clara saca el reloj. Lo abre con el pulgar. La esfera muestra las 3:15, como siempre, como desde que su padre lo dejó detenido en el fondo de un cajón. No la hora real. No la importa. La cierra y vuelve a guardarla en el bolsillo con ese gesto automático de quien lleva toda la vida haciendo eso sin pensarlo.

—¿Qué hora es? —le dice a Varo.

El mecánico parpadea. No entiende la pregunta, o finge no entenderla. Mira el cielo, la luz caliza que empieza a tiñerse de gris más oscuro, el reflejo del agua.

—Las ocho menos... —duda— Poco. Las ocho menos poco, señora Nori.

—No le pregunto cuánto falta. Le pregunto qué hora es.

Tomás se toca la muñeca derecha. No lleva reloj. Se queda quieto, con el brazo a medio levantar, y algo cruza su cara —vergüenza, cálculo, o las dos cosas a la vez—. Anselmo, sin decir nada, consulta el suyo: un reloj de pulsera militar, correa de nailon, esfera negra.

—Las siete y cincuenta y ocho —informa el capitán, y guarda el gesto como si nunca lo hubiera hecho.

Varo traga saliva. Mira la puerta de la caseta. Mira el charco de aceite. Mira a Clara.

—¿Por qué pregunta eso?

La sirena de niebla no suena esta vez. Solo la lluvia y el agua vibrando en el hueco de las válvulas.

*Sugerencias:* Ir a la Oficina de Capitanía a consultar el cuaderno original de intervenciones. | Preguntar a Tomás por qué no lleva reloj y qué hora creía que era cuando llegó. | Revisar a fondo la copia de campaña que tiene Anselmo antes de marcharse de la caseta.

### Turn 7
**Jugador:** Miro el edificio de Capitanía al fondo del muelle y le pregunto a Tomás si el capitán Anselmo está dentro con los registros.

**Narrador:** Clara mira el edificio de ladrillo gris junto al muelle. Las ventanas de la planta baja están a oscuras, salvo la del segundo, donde la persiana está entreabierta y se distingue la luz verdosa de una lámpara de escritorio. No hay nadie más que asome. No hay movimiento.

—¿El capitán está dentro con los registros?

La pregunta cae sobre Varo como un golpe seco. El mecánico mira hacia el edificio, luego mira a Anselmo, luego vuelve a mirar el suelo. Anselmo, que ha estado escuchando con esa quietud suya de hombre que finge no oír, ahora desabrocha lentamente el primer botón del impermeable. No lo abre. Solo lo desabrocha. Un gesto mínimo.

—Los registros están en Capitanía —dice Varo, y su voz ha perdido el poco hilo que tenía—. El original. En el archivador de compuertas, el segundo cajón. Yo los consulto cada semana para anotar...

—¿Cada semana? —Clara mira el carpeta de campaña que Anselmo tiene bajo el brazo. Luego mira el impermeable desabrochado. Luego al capitán.

—Niña Nori —Anselmo sonríe, y la sonrisa es un muro de amabilidad—, las preguntas que haga Varo y las que haga yo no tienen por qué excluirse. La oficina está a dos minutos. El toque de queda a las diez. Tiempo hay.

Sostiene la carpeta de campaña en el aire, offers, como quien devuelve algo que no ha sido suyo.

La lluvia arrecia un poco. El agua de la Beta sigue vibrando contra el hueco de las válvulas arrancadas.

*Sugerencias:* Ir a Capitanía ahora y consultar el registro original del cajón de compuertas. | Quedarte en la caseta y presionar a Varo sobre por qué consulta los registros cada semana. | Pedirle a Varo que desmonte la conexión de aceite y te muestre exactamente qué se desmontó.

### Turn 8
**Jugador:** No pienso pisar la Oficina de Capitanía ni darle el gusto a Anselmo de controlar la conversación. Doy media vuelta y me marcho hacia la Taberna de la Lonja Sur.

**Narrador:** Clara da media vuelta antes de que Anselmo termine de sonreír. La pasarela resbaladiza cruje bajo las botas. A su espalda, el maletín de cuero se cierra con un golpe seco de hebilla.

—Niña Nori —dice el capitán, pero no es una llamada que persiga. Es un registro.

Varo se queda parado en la boca de la caseta con la mitad de una excusa en la boca. Anselmo lo mira, no dice nada, y el mecánico se cojea hacia un lado como si fuera a irse con ellos, pero solo camina tres pasos y se detiene junto a la escala metálica, mirando el agua.

El Muelle Norte se extiende hacia el sur en una diagonal de piedra mojada y faroles calizos. A la izquierda, los fardos amarrados y las grúas paradas. A la derecha, la dársena con su reflejo oleoso del cielo que se apaga. La Taberna de la Lonja Sur está al otro extremo, a unos doce minutos a pie por el borde del dique. El olor a fritura empieza a distinguirse sobre el salitre cuando Clara dobla la primera hilera de amarres.

Detrás, sin volverse, oye los pasos de Anselmo sobre la piedra. Constantes. Sin apurarse. A exactamente cinco metros.

### Turn 9
**Jugador:** Si alguien intenta detenerme para que suba a Capitanía, rechazo la invitación con sequedad y sigo caminando por el muelle sur hacia la taberna.

**Narrador:** Los pasos de Anselmo se acercan. No la alcanzan del todo —se mantienen en esos cinco metros de fondo que son al mismo tiempo compañía y distancia— pero cuando Clara dobla la esquina del segundo amarre, la voz del capitán llega por delante, sin prisa, con esa cadencia de marea que nunca sube de tono:

—La Lonja Sur a estas horas está hasta las trancas. Si va por allí, al menos tendrá un sitio caliente donde secarse.

Clara no se detiene. No responde. La voz se apaga detrás, absorbida por la lluvia y el crujido de los cabos mojados.

El Muelle Sur es más bajo que el Norte. El agua de la dársena llega casi a la piedra del borde, y cada vez que la marea respira, lambe el musgo con un sonido de lengua lenta. Los faroles aquí tienen pantallas de cristal esmerilado y la luz alcanza justo lo suficiente para ver los charcos, no para esquivarlos. A la izquierda, la lonja de pescado semivacía: los puestos de los estibadores de la tarde ya han recogado, y las tablas de los mostradores brillan de agua a jabón. El olor a fritura se hace más denso, más real. Y entonces se oye: la puerta de la Taberna de la Lonja Sur, abierta de par en par, vomitando luz ámbar y calor y voces graves hacia la noche que cae.

De la trastienda, entreabierta, se cuela un hilo de humo de redes y el crujido seco de cabo nuevo enrollándose.

*Sugerencias:* 1. Entrar en la taberna y buscar a Inés Pardo en la mesa del rincón con vistas a los amarres.
2. Pasar primero por la trastienda de redes y usar la copia de llaves que Inés guarda detrás de la cafetera.
3. Volver atrás, cojer el paso de Varo junto a la escala metálica y arrancarle la verdad. | 3. Volver atrás, coger a Varo junto a la escala metálica y arrancarle la verdad.

### Turn 10
**Jugador:** Entro en la Taberna de la Lonja Sur, me sacudo la lluvia del abrigo y me acerco a la barra para hablar con Inés Pardo.

**Narrador:** La puerta de la Taberna es de madera reforzada con hojas de zinc, y al empujarla el ruido golpea primero: voces graves, un dado que rueda sobre zinc, el chisporroteo de la plancha de la cocina. Luego el calor, húmedo y denso con olor a fritura y vino tinto, que se pega a la cara como una palmada. Inés está detrás de la barra, con el delantal atado cruzado en la espalda y una jarra de vino en la mano izquierda. Habla con un estibador que asiente frente a ella y, sin apartar la vista de él, levanta los ojos hacia Clara y reconoce algo.

—Tarde para volver al puerto, Nori.

Deja al estibador con un movimiento de cabeza y sirve vino en un vaso que ya conoce: el de la mesa del rincón, el que tiene vistas a los amarres. Inés siempre sirve ese. Camina entre las mesas con paso firme de quien lleva décadas esquivando taburetes a ciegas, y deja el vaso en el borde de zinc frente a la taburete vacía.

—Dos minutos. No me pidas que adivine.

Se apoya en la barra. La luz ámbar le marca las facciones. Tiene la misma cara que tenía en el pupitre del colegio, solo que ahora sabe lo que vale.

*Sugerencias:* Preguntar a Inés quién firmó el mantenimiento de la esclusa esta tarde. | Pedirle que revise la copia de llaves de la trastienda detrás de la cafetera. | Contarle sobre las válvulas arrancadas y las marcas frescas de llave inglesa.

### Turn 11
**Jugador:** Le pido a Inés un café solo bien cargado y le digo que prefiero enterarme de lo que pasa en el puerto por los estibadores, no por los despachos de Capitanía.

**Narrador:** Inés ya tiene la cafetera encendida cuando Clara termina la frase. Un gesto de tres segundos: levanta la jarra de vino, la deja, pislea una cáscara de café en el molinillo de mano y vierte agua sobre el café molido en una batidora de hoja. El café sale oscuro, espeso, casi negro. Lo deja en el vaso que ya estaba servido, pero el de Clara lo cambia: ahora es agua limpia, y el café va en el vaso de la barra, el que Inés se bebe ella entre turnos.

—Los despachos —dice, y la palabra le sabe a poco.

Se sienta en el taburete de al lado, no enfrente. Espalda con espalda contra la barra, mirando la sala. Baja la voz.

—El puerto lleva tres semanas raro. No de trabajo raro —ni más ni menos, los barcos llegan, los fardos salen—. De piezas. Alguien ha estado comprando bronce viejo en el desguace de la dársena este, el de Caballo. Chatarra a peso. Y el desguace tiene un libro de entradas donde apunta todo lo que compra.

Bebe un trago de su vaso.

—Pero eso lo sabe Caballo, y Caballo no habla si no le preguntas dos veces. Lo que sí sé yo... —Se gira en el taburete, la mira de frente—. Que el martes pasado, un camión de la grúa de Salobre salió del Muelle Norte a las once de la noche, después del toque de queda. Con un remolque que llevaba carga. Y el portero de turno no lo paró.

Da otro trago.

—A las once de la noche, Nori. Con toque de queda.

El dado que rodó antes sigue en el fondo de la memoria de la sala. La plancha de la cocina chisporrotea.

*Sugerencias:* Ir al desguace de Caballo en la dársena este y preguntarle por el bronce. | Volver a Capitanía por los registros originales a pesar de la invitación de Anselmo. | Preguntar a Inés quién era el portero de turno el martes pasado a las once de la noche.

### Turn 12
**Jugador:** Le pregunto a Inés quién estuvo cargando cajas pesadas cerca de la esclusa norte antes de las seis y media.

**Narrador:** Inés deja el vaso en la barra. Cruza los brazos. Mira hacia la puerta abierta, donde la lluvia ha engrosado y los faroles del Muelle Sur tiemblan encharcados.

—Antes de las seis y media —repite, saboreando la frase—. Había dos equipos ese turno. Los de la estiba de la lonja, que trabajan de tarde, y un par de fijos de Capitanía que hacen mantenimiento menor en la esclusa. Pero los de Capitanía no cargan cajas, cargan herramientas. Llevan caja de herramientas, no cajas.

Se toca la barbilla con el nudillo.

—Lo que yo vi —y aquí baja más la voz, gira el taburete del todo para quedar de cara— fue un camión de carga pesada que entró por la puerta de servicio del Muelle Norte sobre las cinco y media. Lo vi porque salgo a fumar a esa hora y mi sitio da al dique. Llevaba una lona azul. Pesaba. Se hundía en los ejes. Y lo que no cuadra es que el portero de la puerta de servicio no era el de turno. Era un chaval que no conozco, flaco, pelo negro. El portero de tarde se llama Ferreiro y es un urso.

Inés se sirve agua de la jarra. Bebe.

—¿Y quién más sabe qué hay en la esclusa?

Mira a Clara. Deja la pregunta en el aire como un anzuelo.

*Sugerencias:* Ir al desguace de Caballo a preguntar por las compras de bronce viejo. | Buscar al portero flaco de pelo negro que cubría la puerta de servicio. | Volver a la caseta de válvulas y revisar las conexiones desmontadas de la Beta.

### Turn 13
**Jugador:** Me froto la muñeca izquierda mientras escucho a Inés y le pregunto si ha visto a Tomás Varo gastar dinero de más esta semana.

**Narrador:** Inés suelta una risa corta, sin humor, más parecida a un resoplido.

—¿Tomás Varo? El que cojea de la pierna derecha? —Se sirve otro trago de agua, lo deja, y algo en su cara cambia: la pragmática que reparte chismes cede ante algo más antiguo, algo que conoce a Varo de antes—. Varo no gasta. Varo no bebe en la Lonja. Varo viene a comer a la barra, paga en efectivo y se va antes de que le sirvan. Lo conozco desde los catorce años.

Se inclina ligeramente, la voz baja un tono más.

—Pero esta semana ha pasado por aquí dos veces. Y en ambas ha pagado en efectivo. Y en ambas ha dejado propina de más. —Se encoge de hombros—. Un hombre como Varo no deja propina de más. Un hombre como Varo cuenta las monedas antes de meterlas en el mono.

La plancha de la cocina chisporrotea. Inés mira la puerta, luego vuelve a Clara.

—¿Qué quieres saber exactamente?

*Sugerencias:* Ir al desguace de Caballo a preguntar por las compras de bronce viejo. | Pedirle a Inés que me presente al chaval flaco que hizo de portero esa tarde. | Volver a la esclusa y registrar el original de Varo en Capitanía antes del toque de queda.

### Turn 14
**Jugador:** Le pregunto a Inés si todavía guarda las llaves de la trastienda en su sitio de siempre, por si necesitamos hablar sin que nos oigan los marineros.

**Narrador:** Inés deja el vaso de agua en la barra y lo empuja hacia el fregadero con dos dedos, un gesto de cierre. Luego mira a Clara de arriba abajo, y en esa mirada hay un cálculo rápido: las mesas llenas, los marineros bebiendo el sexto, la hora que cae.

—La cafetera —dice, y solo eso.

Se baja del taburete. Rodea la barra con paso corto, empuja la puerta de batiente que da a la trastienda de redes y entra. Clara la sigue. La trastienda huele a cáñamo, brea y madera vieja. Los rollos de redes nuevos están apilados hasta el techo en estanterías de pino, y en el fondo, entre un montón de cabos y un banco de cabrestante, hay una mesa de hierro con dos taburetes. La cafetera de gas está en el rincón, apagada, con su lata de granos al lado. Inés levanta la tapa, retira el filtro de metal, y detrás —pegada al fondo de la cámara interior de la cafetera, con cinta adhesiva— hay una llave de hierro forjado con una argolla cuadrada.

—La puerta de servicio del Muelle Sur —dice Inés, y devuelve la llave a su escondite con la misma precisión—. Sale al dique, detrás de la lonja. Nadie la usa porque está oxidada y hay que forzarla. Pero funciona.

Se queda de pie junto a la cafetera, los brazos cruzados, la mirada fija en Clara.

—¿Qué necesitas exactamente?

El chisporroteo de la plancha llega amortiguado a través de la pared.

*Sugerencias:* Ir a la puerta de servicio del Muelle Sur y buscar el camión de lona azul con carga pesada. | Preguntar a Inés por el chaval flaco de pelo negro que hacía de portero en la puerta de servicio. | Salir a la dársena y revisar el desguace de Caballo para consultar el libro de entradas de chatarra.

### Turn 15
**Jugador:** Pasamos a la trastienda o a una mesa apartada. Le pregunto qué rumor corre sobre el capitán Anselmo y su trato con los chatarreros.

**Narrador:** Inés empuja la puerta de la trastienda con el talón y entra. Cierra. El ruido de la sala queda amortiguado, convertido en un murmullo grave y cálido que llega a través de la pared como una marea lejana. En la mesa de hierro del fondo, los dos taburetes están fríos. Inés se sienta, cruza las piernas, y sirve agua del termo que hay en el banco del cabrestante.

—El capitán Anselmo —repite, y esta vez la frase le sale con otra textura. Menos chismorreo. Más peso.

Toca la mesa con dos dedos, sin mirar a nadie.

—Anselmo no es un hombre que hable mucho. Pero habla. Y cuando habla, siempre habla hacia algún sitio. Lleva tres meses yendo al desguace de Caballo, el de la dársena este. No los primeros días. Empezó a aparecer sobre la segunda semana de abril, siempre a la misma hora, sobre las seis de la tarde, cuando Caballo está cerrando. Y Caballo —Inés baja la voz— Caballo no es un hombre barato. Pero a Anselmo le deja el bronce a precio de chatarra. No de regalo. De descuento. ¿Sabes la diferencia? Un regalo es caridad. Un descuento es un acuerdo.

Se toma el agua. La deja.

—Caballo apunta todo lo que compra en un libro de entradas. Pero Caballo también sabe cuándo hay que cerrar el libro. Y el libro de Caballo, desde que Anselmo empieza a aparecer, tiene las páginas de abril y mayo con menos entradas de las que deberían tener. Alguien las arrancó.

La lluvia golpea el tejado de zinc de la trastienda.

*Sugerencias:* Ir al Muelle Norte con la llave de Inés y registrar la puerta de servicio del dique sur. | Visitar el desguace de Caballo en la dársena este para examinar el libro de entradas arrancado. | Volver a la caseta de válvulas y buscar en el cajón de herramientas el parte original del mantenimiento.

### Turn 16
**Jugador:** Le enseño mi llave de tres muescas a Inés y le explico que las piezas que faltan en la esclusa no se rompen solas.

**Narrador:** Clara saca la llave del bolsillo. La deja sobre la mesa de hierro con las tres muescas hacia arriba, el bronce húmedo de la lluvia brillando bajo la bombilla desnuda del techo. Inés la coge, la gira entre los dedos, la mira. La argolla cuadrada, el eje corto, las muescas profundas y uniformes. Una llave de oficio, no de casa.

—Llave de válvulas —dice Inés, y la devuelve.

—Llave de la caseta de válvulas de la esclusa norte. La única que abre esa puerta.

Inés deja la llave en la mesa. La mira de otra manera.

—Entonces la caseta no estaba cerrada con llave cuando llegaste.

Clara asiente. Inés se recuesta en el taburete, y el silencio entre los dos tiene la densidad de los que se conocen desde los doce años.

—Las piezas no se rompen solas —repite Inés, más lenta, como si encajara el mecanismo—. Se desmontan. Alguien entró en la caseta con llave, o con la puerta abierta, aflojó cuatro válvulas de bronce, las sacó en un camión con lona azul a las once de la noche con toque de queda, y las vendió en el desguace de Caballo a precio de chatarra.

Se toca la barbilla.

—Y el portero de turno no era Ferreiro. Era un chaval que no conoces.

La lluvia sobre el zinc. El murmullo de la sala al otro lado de la pared.

*Sugerencias:* Ir al desguace de Caballo en la dársena este y exigir el libro de entradas de abril y mayo. | Volver a la esclusa norte y registrar la caseta de válvulas con el cuaderno de mantenimiento original de Capitanía. | Buscar al portero de pelo negro que sustituyó a Ferreiro en la puerta de servicio del Muelle Norte.

### Turn 17
**Jugador:** Pregunto si algún estibador vio salir un carro o una barcaza hacia los astilleros antes de la avería.

**Narrador:** Inés frunce el ceño. Golpea la mesa con dos nudillos, un ritmo que no es música sino cálculo.

—Barcaza —repite—. No, en barcaza no lo vi. Los carros de la estiba pasan por el Muelle Sur todo el día, pero eso no es raro. Lo que sería raro es que salieran cargados hacia los astilleros de la dársena este antes de las seis y media, porque los astilleros cierran a las siete.

Se detiene. Cierra los ojos un instante.

—Pero hubo algo. El martes, cuando salí a fumar. Vi una carretilla de la grúa grande, de las que llevan el motor eléctrico, salir por la puerta de servicio del Muelle Norte. No la puerta grande, la de servicio. Y la empujaba un hombre solo. No iba cargada de cajas, pero iba pesada, inclinada hacia un lado. —Abre los ojos—. Y el hombre cojeaba.

El silencio cae. La lluvia sobre el zinc. El murmullo de la sala.

—Cojeaba —repite Inés, y lo deja sonar.

*Sugerencias:* Ir al Muelle Norte por la puerta de servicio del dique Sur y buscar al portero que no es Ferreiro. | Volver a la caseta de válvulas y revisar el carrete de cable cortado y los trapos grasientos que quedan dentro. | Cruzar la dársena al desguace de Caballo y preguntar por las páginas arrancadas del libro de entradas de abril y mayo.

### Turn 18
**Jugador:** Miro por la ventana hacia el muelle para comprobar cuánto tiempo queda antes del toque de queda y pregunto si la patrulla ya está cerrando los accesos.

**Narrador:** La ventana de la trastienda da al Muelle Sur, pero lo suficiente para ver el extremo norte de la dársena: los faroles calizos, la silueta de la grúa grande, la línea de farolas que marca el borde del dique hasta la esclusa. El cielo tiene un gris de las ocho y media que no tarda en virar a negro. No hay patrulla visible todavía, pero sí hay un coche de Capitanía aparcado junto a la puerta grande del Muelle Norte, con las luces de techo apagadas.

Inés calcula sin que se lo pregunten.

—Faltan poco más de dos horas. La patrulla cierra a las nueve y media, media hora antes del toque de queda. Recorren el dique de sur a norte y cierran las puertas a las nueve y pico. Si no estás dentro antes de que cierren, te quedas fuera.

Mira la ventana.

—El coche ese no es de patrulla. Es de Capitanía. Lleva ahí desde que saliste.

Se gira hacia Clara.

—Anselmo te está dejando tiempo. Pero no mucho.

El murmullo de la sala crece: alguien ha puesto la radio. Una canción vieja de guitarras suena amortiguada tras la pared.

*Sugerencias:* Ir a por el libro de entradas del desguace de Caballo antes de que anochezca del todo. | Volver a la esclusa norte y registrar la puerta de servicio con la llave de Inés para buscar huellas. | Confrontar a Tomás Varo con lo que Inés sabe sobre su cojera, sus propinas y la carretilla del martes.

### Turn 19
**Jugador:** Le pido a Inés que me diga el nombre del comprador o del almacén donde suelen acabar las piezas de bronce del puerto.

**Narrador:** Inés se baja del taburete. Da dos pasos hasta el banco del cabrestante, coge un cabos enrollado y lo deja, como quien necesita tener las manos ocupadas.

—Caballo tiene un almacén detrás de los astilleros de la dársena este. Chapa y zinc, con un portón corredero. Ahí mete todo lo que compra: bronce, hierro, cable, lo que sea. Pero Caballo no es el que decide adónde va. Caballo compra. Después hay un intermediario que vacía el almacén y lo reparte.

Se gira.

—Ese intermediario se llama Damián Serrat. Taller de fundición en la calle del Horno, en el barrio de abajo. Le venden la chatarra, la funden, la vierten en lingotes. Serrat no tiene almacén grande, pero tiene horno, y tiene boca.

Pausa.

—¿Boca?

—Contacto. Alguien fuera que compra los lingotes. Acero con nombre.

La radio al otro lado de la pared cambia de canción. Inés mira la puerta de la trastienda, luego a Clara.

—Pero eso es lo de siempre. Lo que cambia es quién paga el descuento a Caballo y quién autoriza que un camión salga del Muelle Norte a las once de la noche.

El zinc del tejado cruje. Fuera, el gris del cielo se hace más denso.

*Sugerencias:* Ir al desguace de Caballo en la dársena este y exigirle el libro de entradas de abril y mayo. | Volver a la caseta de válvulas y registrar la puerta de servicio, buscando huellas o marcas en el marco. | Pedirle a Inés que llame a Ferreiro, el portero de tarde, y preguntarle quién cubrió su turno.

### Turn 20
**Jugador:** Salgo de la taberna por la puerta lateral y camino en silencio bordeando las redes hacia la zona de los astilleros.

**Narrador:** La puerta lateral de la Lonja Sur es una puerta de servicio de madera podrida que se abre con un tirón hacia dentro y da a un callejón de piedra entre la lonja y los almacenes de redes. Inés no dice adiós. Solo asiente. La puerta vuelve a cerrarse con un golpe de madera y el chirrido de la barra.

El callejón huele a salitre viejo y algas desecadas. A la izquierda, las redes de enmendar de los almacenes cuelgan de tendederos de hierro como lenguas grises. A la derecha, un muro de piedra viva con musgo entre las juntas. La lluvia ha adelgazado, se ha vuelto un hilo casi invisible. El Muelle Sur se abre al fondo, y más allá, la dársena este con sus siluetas: los astilleros, las grúas paradas, los talleres con los portones de chapa ondulada cerrados.

Los astilleros de Damián Serrat están al final de la dársena este, detrás de la fila de varaderos. La calle del Horno baja desde ahí hacia el barrio. El camino bordea la dársena por un sendero de tierra entre escombros y mojoneras de hormigón. Las luces de los faroles son más raras aquí, más amarillentas, y entre una y otra hay tramos de oscuridad donde solo se distingue el reflejo oleoso del agua y el crujido de los amarres de los barcos amarrados.

A unos cien metros, la silueta de un varadero de casco descubierto se recorta contra el cielo. Debajo, en la sombra del casco, hay una luz. No es la luz de un farol. Es la luz de una lámpara de trabajo, de esas que se clavan en un trípode de metal. Y bajo esa luz, una figura agachada, moviéndose entre lo que parece un montón de sacos.

La figura se endereza. Cojea.

*Sugerencias:* Acercarme sigilo por el borde de la dársena para ver mejor al hombre que cojea bajo la luz del varadero. | Rodear el varadero por el lado opuesto y entrar en el almacén de Serrat antes de que me vean. | Volver sobre mis pasos hacia la puerta de servicio del Muelle Norte y usar la llave de Inés para entrar al dique.

### Turn 21
**Jugador:** Busco huellas de carretilla o restos de aceite hidráulico en el suelo húmedo cerca de los almacenes.

**Narrador:** Clara se agacha junto al sendero de tierra que bordea los almacenes de redes. La tierra está blanda, saturada, y las huellas que hay son de botas de suela lisa —las de estibador, no las de bota de puerto—. Pero a medio metro del borde del sendero, donde el suelo cambia a grava compacta junto a la valla del primer almacén, hay algo más: una doble huella de neumático fino, de los que llevan las carretillas eléctricas de los muelles. Dos surcos paralelos que van del norte al sur, paralelos a la valla, y se detienen justo donde el suelo se endurece frente al portón de un almacén de chapa.

El portón está cerrado. Pero no con candado. Tiene un pestillo interior, y en la juntura inferior, donde la chapa roza el suelo de hormigón, hay una mancha oscura. Clara se acerca. Se agota. La mancha es de aceite hidráulico. Fresca todavía, con el brillo viscoso que conserva el aceite que no ha penetratedo el hormigón. Y la mancha no termina en el borde del portón: continúa más allá, una gota individual, del tamaño de una moneda de cinco céntimos, a un metro de distancia, como si alguien hubiera abierto el portón y el aceite se hubiera arrastrado con la puerta.

La figura coja que estaba bajo el varadero se ha detenido. Mira hacia el sendero. Hacia Clara.

La luz amarilla de la lámpara de trípode la recorta de lado. Una silueta baja, con los hombros cuadrados y la pierna derecha rígida.

*Sugerencias:* Acercarme a la figura coja y preguntar quién está trabajando en el varadero a esta hora. | Esquivar por detrás de los varaderos para ver qué hay dentro del almacén con la luz encendida. | Rodear los almacenes por la dársena y entrar al portón con el pestillo mientras la figura coja no mira.

### Turn 22
**Jugador:** Al encontrar a Tomás Varo o algún papel de transporte sospechoso cerca del cobertizo, cojo el albarán falsificado que intenta ocultar y lo leo despacio.

**Narrador:** Tomás Varo está agachado junto al cobertizo de chapa que hay entre el varadero y la valla de los astilleros. Un cobertizo pequeño, sin ventanas, con un portón corredero de madera podrida entreabierto. Dentro se adivinan rollos de cable, un banco de trabajo y la silueta de una carretilla eléctrica. La lámpara de trípide ilumina el suelo de hormigón desde dentro, y en el suelo, justo en el umbral del portón, hay un folio doblado en cuatro que el viento ha sacado parcialmente y el zapato derecho de Varo ha detenido con la punta, sin aplastarlo, como si no quisiera que se mojará del todo.

Varo se endereza. Ve a Clara. Se queda quieto.

—Señora Nori.

No se mueve. No huye. Pero la mano derecha baja hacia el bolsillo del mono, y la izquierda se cierra en un puño.

Clara se agacha. Coge el folio del suelo, lo despliega con los dedos húmedos. Es un albarán de transporte, en un papel de una sola hoja, con membrete descolorido. La cabecera dice:

**TRANSPORTES GARRIDO S.L. — Dársena Este, Salobre**
**Albarán nº 0247 — Fecha: 24 de abril**
**Carga: 4 uds. válvulas presión, bronce, 2½"**
**Destino: Fundiciones Serrat, c/ del Horno 14**
**Origen: Depósito municipal, Muelle Norte**
**Firma receptor: D. A. R.**

Las iniciales. D. A. R. La firma es una rúbrica apresurada, con la caligrafía inclinada a la derecha, pero no es la letra de Varo. Es una letra de capitán.

Varo da un paso.

—Eso lo ha tirado el chaval del portón.

*Sugerencias:* Interrogar a Varo sobre el chaval del portón y su relación con el albarán falsificado. | Ir al taller de Damián Serrat en la calle del Horno antes de las nueve y media. | Volver a Capitanía y exigir el registro original de la esclusa sin Anselmo delante.

### Turn 23
**Jugador:** En lugar de guardarlo para la guardia portuaria, saco un mechero y quemo ese albarán falso delante de sus narices. Le digo que no pienso llamar a ningún magistrado.

**Narrador:** El mechero chisporrotea. La llama azul toca la esquina del albarán y el papel arde con esa velocidad sucia del papel de membrete que lleva semanas doblado en un bolsillo. El fuego come las iniciales D. A. R. primero, después la firma, después el número, después la palabra bronce. Varo no se mueve. Solo mira. La luz del fuego le marca la cara durante tres segundos y luego se apaga, y el humo sube fino entre los dos como un fantasma que se deshace.

Clara suelta la ceniza al suelo de hormigón. La lluvia fina la apaga en un segundo.

—No pienso llamar a ningún magistrado.

Varo traga saliva. El paso que dio antes lo retira. Se queda de pie con los brazos caídos, y algo se le rompe en la postura: la defensa, la mentira, o las dos cosas a la vez.

—El chaval del portón —vuelve a decir, más bajo— lo hizo él. Yo no sabía que llevaba el albarán encima.

Se toca la pierna derecha con la mano. Un gesto de cansancio, no de cojera.

—Yo aflojé las válvulas. Las saqué yo. Pero no fue por mí. Las saqué porque me lo pidieron desde Capitanía.

La lámpara de trípide parpadea. La dársena este está negra. Solo se oye el chapoteo del agua contra los varaderos.

*Sugerencias:* Preguntar a Varo quién le pidió exactamente que sacara las válvulas y cómo lo contactó. | Ir al taller de fundición de Damián Serrat en la calle del Horno antes del toque de queda. | Buscar al chaval flaco del portón para confirmar quién autorizó la salida del camión a las once.

### Turn 24
**Jugador:** Le advierto a Tomás que la justicia oficial de Salobre está comprada; esto lo voy a resolver yo cara a cara esta misma noche.

**Narrador:** Varo la mira. Clara no ha gritado, no ha amenazado. Solo ha hablado, y las palabras caen sobre él como el agua sobre el hormigón: se impregnan.

—Cara a cara —repite Varo.

Se pasa la mano por la nuca. La lluvia fina le limpia la piel pero no la tensión.

—Entonces tiene que saberlo todo. No lo que el capitán le deje saber. Todo.

Da tres pasos hacia el interior del cobertizo. Mueve un rollo de cable con el pie y señala una pila de sacos junto a la pared del fondo. Se sienta sobre ellos. La pierna derecha se estira recta delante, rígida, y por primera vez desde que Clara lo conoce no intenta disimular la cojera.

—Las válvulas las saqué yo el martes por la noche. Con la llave de la caseta. Me la dio él. —Señala hacia el Muelle Norte, hacia Capitanía—. Las limpié, las engrasé, las cargué en el camión con lona azul. El chaval del portón era su sobrino. Me lo presentó. Me pagó doscientos euros por el trabajo.

Se toca la rodilla buena.

—Caballo me dijo que el descuento se lo dejaba el capitán. Que yo solo tenía que desmontar y cargar. No me dijo para qué.

La dársena este está negra. El chapoteo del agua contra los varaderos es lo único que se oye. Varo levanta la vista.

—¿Cómo las va a recuperar, señora Nori?

El silencio cae. La lluvia. El agua. La espera.

*Sugerencias:* Ir al desguace de Caballo esta misma noche a comprobar el libro de entradas y las válvulas en el almacén. | Volver a la oficina de Capitanía a por el registro original de la esclusa y el libro de Caballo. | Buscar a Damián Serrat en su taller de fundición de la calle del Horno antes de que cierre.

### Turn 25
**Jugador:** Le exijo a Tomás que me diga la verdad completa sobre las válvulas de bronce sin mentiras, porque ya no hay papeles que lo protejan.

**Narrador:** Varo respira hondo. Se quita el gorro. La lluvia le deja el pelo aplastado contra el cráneo, más blanco de lo que Clara recordaba.

—El martes por la noche, sobre las diez y cuarto, después del toque de queda, bajó a la caseta. Solo. Me dijo que el capitán quería que las válvulas laterales derechas se revisaran a fondo porque la presión bajaba y sospechaba de las juntas. Me dio la llave. La llave maestra de la caseta. Yo no tenía la suya.

Se toca la rodilla buena con las dos manos.

—Las aflojé. Cuatro válvulas. Las cargué en el camión. El chaval del portón —su sobrino, dijo— me abrió la puerta de servicio. Me pagó doscientos euros en billetes de cinco. Los metí en el mono.

Silencio. Varo mira al suelo.

—Pero eso no es todo. —Levanta la vista—. El martes por la mañana, antes de desmontarlas, el capitán me pidió que hiciera una cosa. Que abriera la Beta y dejara la presión caída. Que la avería fuera visible. Que alguien la notara. Dijo que necesitaba que la esclusa diera problemas para que la inspección municipal viniera a mirar, y que mientras todos miraran la avería, nadie miraría las válvulas.

Se calla. Traga saliva.

—Yo lo hice. Abrí la Beta. Caí la presión. Y a las seis y media me senté en la caseta a esperar a que llegara alguien, y no fui yo quien llamó al capitán. Fue él a mí.

La lluvia. La dársena negra. El chapoteo del agua.

*Sugerencias:* Ir a por el libro de entradas de Caballo en el desguace de la dársena este. | Enfrentar a Anselmo esta misma noche en Capitanía con lo que Varo acaba de confesar. | Buscar al chaval del portón y al camión con lona azul antes de que desaparezcan.

### Turn 26
**Jugador:** Si Tomás intenta escapar, le corto el paso aprovechando que conozco el muelle y le pregunto qué papel tiene exactamente el capitán Anselmo en todo esto.

**Narrador:** Varo se baja de los sacos. La pierna derecha cede un poco al apoyar, pero aguanta. Da un paso hacia la puerta del cobertizo, luego se detiene. Mira el sendero de tierra que lleva a la dársena, la oscuridad entre faroles, la posibilidad de correr y cojear y perderse. Y se queda.

—¿Para qué las quería? —pregunta Clara, y la pregunta no es una amenaza. Es una llave.

Varo se toca la nuca.

—El capitán me lo dijo esa misma mañana, en la caseta. Yo estaba engrasando las juntas de la Beta. Subió y cerró la puerta. Me dijo que las válvulas laterales derechas estaban desgastadas, que el bronce cede con la presión, y que yo era el único que sabía manejar la llave de la caseta. Me dijo que las sacara y las dejara en el cobertizo. Yo pregunté para qué y me dijo que era un asunto suyo, que lo gestionarían los de Caballo y que yo me llevaría los doscientos euros.

Se calla. Mira a Clara de frente.

—Pero luego pensé. ¿Quién necesita que las válvulas de la esclusa estén fuera justo cuando viene la inspección municipal? ¿Quién necesita que la avería sea visible para que todos miren la Beta y no miren las válvulas derechas?

La lluvia ha engrosado. El chapoteo de la dársena resuena entre los varaderos.

—El capitán no quería vender bronce —dice Varo, y lo dice despacio, como quien encaja una pieza—. Quería que la esclusa fallara. El resto es lo que hizo con las válvulas mientras tanto.

El silencio. La agua. La espera.

*Sugerencias:* Ir a Capitanía ahora y exigirle a Anselmo explicaciones cara a cara antes del toque de queda. | Ir al desguace de Caballo en la dársena este y comprobar el libro de entradas y el almacén. | Ir al taller de fundición de Damián Serrat en la calle del Horno y hablar con el intermediario.

### Turn 27
**Jugador:** Vuelvo hacia la zona iluminada del muelle donde suele patrullar o vigilar Anselmo, atenta a su impermeable azul marino.

**Narrador:** El camino de vuelta al Muelle Norte se hace por el borde de la dársena, con los pies entre charcos y la lluvia ya fina otra vez, ese hilo de agua que solo se nota en la cara. Los faroles del dique van apareciendo poco a poco: calizos, regulares, el primero junto a la grúa grande, el segundo junto a los amarres de las lanchas patrulleras. A doscientos metros, la silueta de Capitanía se recorta con su ventana iluminada en verde.

Y junto a la puerta grande del Muelle Norte, bajo el farol que alumina el acceso al dique, hay una figura de pie. No se mueve. Tiene el impermeable azul marino abotonado hasta el cuello, los botones de latón brillando húmedos, y el maletín de cuero colgando de la mano izquierda. No lleva paraguas. La lluvia le resbala por el hombro. Está mirando hacia el sur, hacia la dirección de Clara.

El coche de Capitanía está aparcado detrás de él, motor apagado, luces apagadas.

Anselmo no dice nada. Solo levanta la mano derecha y señala, sin apuro, la puerta de servicio del Muelle Norte. A veinte metros de él, junto al pretil de piedra, la puerta está entornada. Al otro lado, el Muelle Norte. La esclusa.

Son las nueve y algo.

*Sugerencias:* Cruzar la puerta de servicio y entrar en la esclusa antes de que Anselmo cierre el dique. | Esperar a que Anselmo se acerque y preguntarle cara a cara qué quería con las válvulas. | Rodear por el pretil y colarse en la caseta de válvulas para buscar las cuatro piezas antes de que desaparezcan.

### Turn 28
**Jugador:** Cuando veo al capitán Anselmo, no le pido permiso: le confronto abiertamente sobre las piezas de bronce que faltan en las compuertas Alfa y Beta.

**Narrador:** Clara cruza el espacio entre los dos faroles. No se detiene. No saluda. Anselmo no retrocede, pero tampoco la recibe del todo: apoya el hombro en el pretil de piedra, el maletín colgando de los dedos, y la mira con esa quietud de hombre que ha ensayado la bienvenida y ahora deja que la noche decida.

—Cuatro válvulas de presión —dice Clara. La voz no tiembla. La lluvia sí—. Bronce, dos pulgandas y medio. Arrancadas de la Beta el martes por la noche. Cargadas en un camión con lona azul. Vendidas en el desguace de Caballo a precio de chatarra.

Anselmo no cambia de expresión. Pero la mano que sujeta el maletín se cierra un dedo más fuerte en la asa.

—Niña Nori —empieza, y la voz es la misma cortesía de siempre, el mismo barniz marinero.

—El martes por la mañana usted le pidió a Varo que abriera la Beta y dejara la presión caída. Para que la avería fuera visible. Para que todos miraran la Beta y nadie mirara las válvulas derechas.

El silencio entre los dos dura tres segundos. La lluvia finas sobre el impermeable. El maletín de cuero gotea.

Anselmo mira hacia la puerta de servicio entornada. Luego mira a Clara. Y por primera vez, la sonrisa de capitanía no llega a los ojos.

—¿Y qué piensa hacer con eso, Niña Nori?

La puerta del Muelle Norte cruje apenas. Detrás de ella, la esclusa respira.

*Sugerencias:* Exigirle que abra el maletín y muestre las válvulas de bronce que aún contiene. | Preguntarle para qué necesita que la esclusa falle, más allá de las válvulas y el bronce. | Pedirle que llame a Caballo y a Serrat para confrontarlos cara a cara esta misma noche.

### Turn 29
**Jugador:** Le menciono la hora exacta de la avería y le pregunto por qué los registros oficiales no cuadran con la presión real del dique.

**Narrador:** Anselmo no aparta la mirada. La lluvia le gotea desde el borde del gorro que por fin se quita.

—Las seis y treinta y cinco —dice Clara—. La presión cayó de quinientas veinte libras a cero. No es una caída de avería. Es una apertura. Alguien abrió una derivación desde dentro de la caseta mientras la Beta estaba cerrada y el agua entró por el hueco de las válvulas laterales derechas.

Anselmo traga saliva. La mano del maletín se aprieta.

—Los registros oficiales dicen que la presión bajó por desgaste de juntas. Pero las juntas de la Beta llevan mantenimiento nuevo desde marzo. No caen de quinientas veinte a cero por desgaste. Caen por una apertura.

El silencio. La lluvia. La esclusa al fondo, vibrando.

Anselmo mira hacia su oficina. La ventana verde sigue iluminada. Luego mira a Clara. Y en esa mirada hay algo que se rompe: no la cortesía, no el barniz, sino la última capa de cálculo que le quedaba.

—El cuaderno original está en mi oficina —dice, y la voz ha perdido todo el tono marinero. Es la voz de un hombre que ya no negocia—. Segundo cajón del archivador de compuertas.

Se toca el impermeable. El forro interior. Un gesto mínimo, casi involuntario.

—Pero antes de que entre ahí, tiene que saber qué hay en el forro.

El agua vibra en la Beta. La puerta de servicio cruje.

*Sugerencias:* Exigirle que abra el forro del impermeable allí mismo, sin entrar en Capitanía. | Pedirle que abra el cuaderno original y lo compare con el albarán quemado. | Preguntarle directamente qué hay en el forro antes de que toque nada más.

### Turn 30
**Jugador:** Observo con atención los bolsillos y el forro del abrigo de Anselmo mientras habla, buscando cualquier bulto o gesto nervioso.

**Narrador:** Anselmo se toca el impermeable con dos dedos, un gesto que empieza en el pecho y termina en el forro interior. No es un gesto de quien ajusta la ropa. Es un gesto de quien comprueba que algo sigue ahí.

Clara lo ve.

El abrigo azul marino, desabrochado desde que entró en la caseta, cuelga abierto de los dos lados. Los bolsillos exteriores, a la altura de la cadera, están planos: no hay bultos que delaten papel doblado ni cartón hinchado por la humedad. Pero el forro interior, ese que asoma con cada movimiento del viento de la dársena, tiene un engrosamiento irregular en el panel derecho del pecho. No es el grosor normal del forro de un impermeable. Es un bulto. Delgado, cosido, plano. Del tamaño de un cuaderno plegado en cuatro.

Anselmo se da cuenta de que la está mirando. No cierra el abrigo. No aparta la mano. Solo dice:

—El cuaderno original no está en mi oficina. Está conmigo.

La lluvia. La esclusa. La espera.

*Sugerencias:* Pedirle que saque el cuaderno del forro y lo abras ahí mismo, bajo la lluvia. | Ir con él a su oficina y registrar el segundo cajón del archivador por si hay copia. | Llamar a Inés y pedirle que vigile la puerta de servicio mientras hablas con Anselmo.

### Turn 31
**Jugador:** Le recuerdo a Anselmo que antes de retirarme revisé esta misma esclusa durante diez años y sé perfectamente cómo funciona cada válvula.

**Narrador:** Anselmo la mira. Y algo en su cara cede un milímetro: no la sonrisa, no el muro, sino el último ladrillo que separaba al capitán de la hombre que ha estado mintiendo durante semanas.

—Diez años —dice, y la voz ya no tiene nada de protocolo—. Diez años abriendo y cerrando esa Beta. Sabiendo qué juntas apretar, qué manivelas engrasar, qué presión aguanta cada compuerta según la marea.

Se quita el impermeable de los hombros. Lo dobla sobre el brazo con un cuidado casi ceremonial, y el forro interior queda expuesto: el bulto del panel derecho se marca bajo la tela, delgado, cosido.

—Yo sé lo que usted sabe, Niña Nori. Eso no se me escapa.

Sostiene el impermeable doblado. El maletín de cuero cuelga de la otra mano. La lluvia le cae por el cuello de la camisa.

—Pero hay algo que usted no sabe. Algo que solo yo sé.

La esclusa respira al fondo del muelle. La puerta de servicio cruje. El agua de la Beta vibra contra el hueco de las válvulas arrancadas.

—El martes que Varo desmontó las válvulas no fue la primera vez que alguien las tocó.

El silencio. La lluvia. La espera.

*Sugerencias:* Exigirle que abra el forro del abrigo y entregue el cuaderno original. | Preguntarle quién tocó las válvulas antes del martes y por qué. | Ir directa a la esclusa a revisar las válvulas arrancadas antes del toque de queda.

### Turn 32
**Jugador:** Le pregunto directamente dónde está el cuaderno auténtico de registros de las compuertas, porque sé que el de la mesa de Capitanía está amañado.

**Narrador:** Anselmo mira el impermeable doblado sobre su brazo. Luego mira la puerta de servicio. Luego mira a Clara. Y toma una decisión que se le nota en cómo baja el maletín al suelo de piedra mojada, cómo desabrocha el forro interior del panel derecho del abrigo con los dedos de una sola mano, lentos, sin prisa.

La tela cede. Un costura interior, hecha a mano, con hilo de pescador. Anselmo la descorre con el pulgar y saca de allí un cuaderno de tapas azules, del mismo formato que el de campaña que Clara tenía en la trastienda, pero más grueso. El cartón está seco. La protección del forro lo ha mantenido intacto.

Lo sostiene con una mano. No se lo tiende.

—El de la mesa es el amañado. Este es el que llevo encima desde que Varo desmontó las válvulas.

La lluvia le cae por la nuca. El cuaderno auténtico gotea agua del forro.

—Faltan tres días de anotaciones —dice Anselmo, y la voz ha perdido hasta el último rastro de capitanía—. Del veintidós de marzo al veinticinco. Esos tres días son los que importan.

El agua de la Beta vibra al fondo del muelle. La puerta de servicio cruje.

*Sugerencias:* Pedirle el cuaderno y leer las anotaciones de los tres días que faltan ahí mismo, bajo la lluvia. | Preguntar a Anselmo qué fue lo que alguien tocó en las válvulas antes del martes de Varo. | Exigir que Anselmo abra el maletín de cuero y enseñe su contenido antes de entregar el cuaderno.

### Turn 33
**Jugador:** Si Anselmo me ofrece llegar a un acuerdo o mirar hacia otro lado, escucho su oferta sin comprometerme todavía.

**Narrador:** Anselmo sostiene el cuaderno con una mano y el impermeable doblado con la otra. La lluvia le resbala por el cuello. Y entonces lo dice, sin rodeos, sin protocolo, sin la voz marinera:

—Podríamos hablar de esto entre los dos, Niña Nori.

Deja el impermeable en el suelo de piedra. Abre el cuaderno en la primera página. La caligrafía apretada, la tinta azul, las fechas del veintidós de marzo.

—Usted quiere la verdad. La tiene. Yo no le he mentido nunca. Varo desmontó. El portón lo abrió. Caballo compró. Serrat fundió. Yo autorizo.

Pausa. Mira a Clara de frente.

—Lo que yo no le he dicho es para qué. Y hay cosas que usted todavía no sabe. Cosas que pasan por encima de la esclusa. Por encima de las válvulas. Por encima de todo esto.

Cierra el cuaderno. Lo sostiene a la altura del pecho.

—Déme hasta mañana. Le doy el cuaderno, le doy las fechas, le doy lo que haya detrás. Y usted decide qué hace con eso.

La esclusa respira al fondo. La puerta de servicio cruje. El agua de la Beta vibra.

Son las nueve y veinticinco.

*Sugerencias:* Pedirle el cuaderno ya y que cuente lo del forro delante de la esclusa, ahora mismo. | Aceptar darle hasta mañana pero exigir que cuente aquí y ahora qué pasa por encima de la esclusa. | Preguntar qué hay detrás de la oferta: si Anselmo teme a alguien más o intenta comprarle tiempo.

### Turn 34
**Jugador:** Miro mi reloj de plata detenido por puro reflejo y pregunto cuántos minutos faltan exactamente para el toque de queda.

**Narrador:** Clara saca el reloj. Lo abre. La esfera dice las 3:15, como siempre. No la hora real. No la importa. La cierra.

—¿Cuántos minutos faltan?

Anselmo consulta el puño. El reloj de pulsera militar, correa de nailon, esfera negra.

—Faltan veintitrés minutos.

El eco de la pregunta queda entre los dos. Veintitrés minutos. La patrulla ya habrá salido. Las puertas del dique se cerrarán a las nueve y media. Si no está dentro antes de que cierren, se queda fuera.

Anselmo sostiene el cuaderno a la altura del pecho. La lluvia le cae por el cuello de la camisa. No dice nada más. No presiona. Solo espera, con el cuaderno en las manos y el impermeable tirado en la piedra mojada, y la esclusa vibrando al fondo del muelle.

El agua de la Beta suena. La puerta de servicio cruje.

*Sugerencias:* Pedirle a Anselmo el cuaderno ahora mismo, antes de que la patrulla cierre las puertas del dique. | Aceptar la oferta de hasta mañana y marcharse a la habitación 6 de la Pensión del Faro. | Exigir que Anselmo abra el cuaderno allí mismo y lea las tres fechas del veintidós al veinticinco de marzo.

### Turn 35
**Jugador:** Le digo a Anselmo que si no me entrega el registro real ahora mismo, abriré la caseta de válvulas delante de todos los estibadores.

**Narrador:** Anselmo mira el cuaderno en sus manos. Luego mira la puerta de servicio. Luego mira a Clara. Y algo en su cara se quiebra: no miedo, sino el cálculo de un hombre que acaba de entender que no tiene más cartas.

—Los estibadores —dice, y la voz sale raspada, sin barniz— sabrán que la esclusa norte lleva válvulas robadas. Sabrán que el capitán las dejó salir. Sabrán que yo firmé los descuentos en Caballo. Y usted sabrá por qué.

El silencio. La lluvia. El agua de la Beta.

Anselmo baja del pretil. Da un paso. Extiende el cuaderno con las dos manos, tapas azules hacia Clara, el cartón seco a pesar de la noche.

—Tome.

Lo deja sobre el maletín de cuero abierto en el suelo de piedra mojada. No lo suelta del todo: una mano lo sujeta, la otra se retira. Como quien entrega algo sin querer soltarlo.

—Tres días —dice—. Del veintidós al veinticinco de marzo. Esos son los que importan.

La esclusa respira al fondo del muelle. La puerta de servicio cruje. El agua vibra.

Faltan veintiún minutos.

*Sugerencias:* Coger el cuaderno y leer las anotaciones de los tres días ahí mismo, delante de Anselmo. | Preguntar a Anselmo qué pasa por encima de la esclusa, lo que Varo y el cuaderno no explican. | Ir directamente a la caseta de válvulas antes del cierre y abrir la Beta con la llave maestra.

### Turn 36
**Jugador:** Le recuerdo a Tomás Varo que si confiesa ahora dónde escondió las válvulas de repuesto, aún podemos evitar que el muelle viejo se inunde.

**Narrador:** Anselmo levanta la vista del maletín. Sabe lo que Clara está haciendo: cerrar el círculo. Tomas, Anselmo, los tres en el mismo muelle, a veintiún minutos del toque de queda.

—¿Repuesto? —Anselmo frunce el ceño. Es la primera vez que una palabra nueva entra en su cara.

Varo aparece detrás de la puerta de servicio. Ha caminado desde el cobertizo. Cojea más rápido ahora, como si la urgencia le ganara a la pierna.

—Las válvulas no están en Caballo —dice, y le falta el aliento—. Caballo las cargó en el almacén, pero yo las saqué yo antes. El martes por la noche, antes de que entrara el camión. Las metí en un sitio.

Mira a Anselmo. Mira a Clara. Mira el suelo.

—Están en el fondo del canal, bajo la Beta. Las bajé por la escala metálica del estribo derecho. Las dejé apoyadas en el berma, a dos metros de profundidad. Las cubrí con los sacos de lastre que hay junto a la escalera.

Se toca la rodilla buena.

—Están ahí desde el martes. Esperando que alguien las volviera a subir.

La esclusa vibra al fondo. El agua de la Beta suena.

Faltan diecinueve minutos.

*Sugerencias:* Bajar al canal por la escala del estribo derecho y recuperar las válvulas antes del toque de queda. | Abrir el cuaderno auténtico de Anselmo en la puerta de servicio y leer los tres días que importan. | Exigir a Varo que suba a la caseta ahora y reconstruya el desmontaje delante de Anselmo.

### Turn 37
**Jugador:** Camino junto a la compuerta Alfa para comprobar el nivel del agua y el estado de los sellos metálicos.

**Narrador:** Clara camina junto al flanco de la compuerta Alfa. La piedra del dique le roza el hombro. La lluvia ha cesado, solo queda esa humedad suspendida que no cae pero se pega a la piel.

La Alfa está en buen estado. Los sellos metálicos del canto inferior —una tira de caucho reforzado con chapa de zinc— cortan la agua con una junta estanca que aún aguanta. El bronce de las bisagras tiene su pátina verde oscura, pero las roscas están engrasadas. La manivela de control, en posición de cerrada, no tiene holgura. Por dentro, la compuerta hace lo que tiene que hacer: retener el mar.

Pero el nivel del agua en el canal entre Alfa y Beta es más alto de lo que debería. Clara lo comprueba de un vistazo: la línea de carga marca cuarenta centímetros por encima de lo normal. El agua no sube sola. Sube porque la Beta no cierra del todo, y el mar empuja por la Alfa con su presión constante, buscando nivel.

Y en el hueco donde estaban las válvulas laterales derechas de la Beta, el agua entra y sale con la respiración de la marea. Un pulso. Otro pulso. El canal vibra.

Detrás de ella, Anselmo no se mueve del maletín. Varo se apoya en la escala metálica. El agua sube.

Faltan diecisiete minutos.

*Sugerencias:* Bajar por la escala metálica del estribo derecho y recuperar las válvulas sumergidas antes del toque de queda. | Abrir el cuaderno auténtico de Anselmo ahí mismo y leer las anotaciones de los tres días que importan. | Confrontar a Anselmo y a Varo por separado: exigirle a cada uno que revele el porqué de la avería.

### Turn 38
**Jugador:** Le pregunto a Inés, si se ha acercado o si la busco de nuevo, si alguien ha intentado entrar en mi habitación de la Pensión del Faro hoy.

**Narrador:** Clara no ha visto a Inés desde la trastienda. Pero sabe que la taberna está al otro extremo del Muelle Sur, que Inés sale a fumar a cualquier hora, que los porteros de las pensiones del puerto apuntan en un libro quién sube y quién baja.

—¿Ha venido alguien a la Pensión del Faro hoy?

La pregunta queda en el aire. Anselmo mira la esclusa. Varo mira el suelo.

—La Pensión del Faro está al otro lado del dique —dice Varo—. A cinco minutos del puerto.

Clara no se ha movido. La pregunta es para el aire, para la noche, para quien quiera responderla. Y entonces, desde la puerta de servicio del Muelle Norte, una voz:

—¿La seis?

Un hombre flaco, pelo negro, chaqueta de chándal, está de pie junto a la puerta entornada. El portero. El chaval que no era Ferreiro. Sostiene un manojo de llaves con un llavero de plástico.

—El capitán me dijo que subiera a la seis a las cinco y media. Que la señora que se aloja allí dejara la puerta sin llave. Que yo la abriera y mirara dentro.

Se toca la nariz.

—Miré. La cama estaba hecha. Un cajón abierto. No toqué nada.

La esclusa vibra al fondo. El agua sube.

Faltan quince minutos.

*Sugerencias:* Bajar las válvulas del fondo del canal antes de que la Beta ceda y el muelle viejo se inunde. | Abrir el cuaderno auténtico de Anselmo y leer los tres días del veintidós al veinticinco de marzo. | Ir a la habitación 6 de la Pensión del Faro a comprobar qué buscaron el portero y quién lo envió.

### Turn 39
**Jugador:** Reviso mentalmente todo lo que tengo probado hasta ahora: las válvulas, la cojera de Varo cerca de la caseta y la actitud de Anselmo.

**Narrador:** Clara se queda de pie junto a la compuerta Alfa. El agua sube. La respiración de la marea pulsa contra el hueco de las válvulas arrancadas. Y en ese silencio, el cerebro ordena las piezas como Varo ordena las tuercas: una a una, en el orden correcto.

Lo que tiene en la mano: el cuaderno auténtico de Anselmo, las tapas azules, el cartón seco a pesar de la lluvia, las fechas del veintidós al veinticinco de marzo cosidas en el forro de un impermeable. Lo que sabe: Varo desmontó las válvulas el martes por la noche con la llave maestra de la caseta. Anselmo lo pidió desde Capitanía. El sobrino del capitán abrió la puerta de servicio. Caballo compró el bronce a precio de chatarra. Serrat fundió el metal. El albarán falsificado lo quemó ella misma. Y el capitán le pidió a Varo que abriera la Beta y dejara la presión caída para que la avería fuera visible, para que todos miraran la Beta y nadie mirara las válvulas derechas.

Lo que falta: por qué.

El agua sube cuarenta centímetros por encima de lo normal. La Alfa aguanta. La Beta no cierra del todo. El canal vibra.

Faltan catorce minutos.

Anselmo sigue de pie junto al maletín de cuero abierto. Varo se apoya en la escala metálica. El portero flaco espera junto a la puerta de servicio, con el llavero de plástico colgando de los dedos.

La esclusa respira.

*Sugerencias:* Bajar al fondo del canal por la escala metálica y recuperar las válvulas antes del toque de queda. | Abrir el cuaderno de Anselmo en la caseta y leer las fechas del veintidós al veinticinco de marzo. | Ir a por el portero flaco y preguntarle qué hizo exactamente en la habitación seis de la Pensión del Faro.

### Turn 40
**Jugador:** Tomo una postura firme frente a Anselmo y le exijo que saque lo que esconde antes de que suene la sirena de las diez.

**Narrador:** Anselmo mira el cuaderno en sus manos. La lluvia no ha cesado del todo, solo ha adelgazado, y las gotas que caen le repuntan en el cuello de la camisa. El maletín de cuero sigue abierto a sus pies sobre la piedra mojada.

—Saques lo que esconde —dice Clara.

Anselmo traga saliva. Luego baja el maletín al suelo. Lo abre del todo. Dentro: una carpeta de registros, un bolígrafo, un pliego de papel doblado. No hay más. Saca la mano derecha del interior del impermeable, vuelve a tocar el forro del panel derecho, y esta vez la abre. El hilo de pescador cede con un tirón seco. Dedos dentro. Tira.

El cuaderno de tapas azules sale del forro con un crujido de tela húmeda. Es más grueso de lo que parecía. Las tapas están impecables, el cartón seco, las esquinas sin doblez. Anselmo lo sostiene con las dos manos y lo deja sobre el maletín abierto, sin soltarlo del todo.

—Tres días —dice—. Del veintidós al veinticinco de marzo.

Varo se aparta de la escala metálica. El portero flaco se ha quedado mirando el agua. La sirena de niebla no suena. Solo el chapoteo de la dársena y la respiración de la marea contra el hueco de las válvulas arrancadas.

Faltan catorce minutos.

*Sugerencias:* Abrir el cuaderno auténtico ahí mismo y leer las anotaciones de los tres días. | Bajar a la Beta por la escala metálica y recuperar las válvulas antes del toque de queda. | Pedirle a Varo que suba las válvulas al canal mientras Anselmo vigila la puerta de servicio.

