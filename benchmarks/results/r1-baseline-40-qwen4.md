# R1 Validation Report: `baseline-40` (Qwen4-35B-A3B-Uncensored)

- **Full engine (Part 3 + Goal Checks + Suggestions):** `False`
- **Total turns:** 40
- **Total elapsed:** 00:16:42
- **Turn 1 cold TTFT:** 3499 ms (`prompt=510`, `cache=1415`)
- **Warm turns (2..40) avg cache hit:** 21712,1%
- **Warm turns avg TTFT:** 1806 ms (max 3553 ms)
- **Avg completion speed:** 18,0 tok/s
- **Final prompt tokens:** 46 (cached: 19.826)

## Final Goal States

- `[g-01]` (Chapter / **Active**): Que Clara consiga ver u obtener el cuaderno de registros de compuertas (originalmente en la Oficina de Capitanía).
- `[g-02]` (Chapter / **Active**): Que Clara descubra que Tomás Varo desmontó y vendió válvulas de bronce de la esclusa norte.
- `[g-03]` (Story / **Active**): Que Clara decida qué hacer con la verdad sobre el sabotaje de la esclusa antes del toque de queda de las 22:00.

## Telemetry Table (Sampled / All Turns)

| Turn | Prompt tok | Cached tok | Cache % | TTFT (ms) | Gen tok | Gen tok/s | Sug |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 1 | 510 | 1415 | 277.5% | 3499 | 375 | 17.1 | 0 |
| 2 | 418 | 1921 | 459.6% | 3081 | 444 | 17.3 | 0 |
| 3 | 37 | 2782 | 7518.9% | 1050 | 434 | 18.0 | 0 |
| 4 | 478 | 2815 | 588.9% | 2994 | 450 | 18.1 | 0 |
| 5 | 41 | 3742 | 9126.8% | 1462 | 439 | 18.2 | 0 |
| 6 | 491 | 3779 | 769.7% | 3184 | 360 | 18.2 | 0 |
| 7 | 44 | 4629 | 10520.5% | 1392 | 343 | 17.5 | 0 |
| 8 | 54 | 5015 | 9287.0% | 1441 | 450 | 17.6 | 0 |
| 9 | 501 | 5065 | 1011.0% | 2957 | 450 | 17.8 | 0 |
| 10 | 47 | 6015 | 12797.9% | 1387 | 358 | 17.8 | 0 |
| 11 | 56 | 6419 | 11462.5% | 1491 | 394 | 18.0 | 0 |
| 12 | 38 | 6868 | 18073.7% | 1337 | 399 | 17.5 | 0 |
| 13 | 444 | 6902 | 1554.5% | 2970 | 409 | 17.6 | 0 |
| 14 | 459 | 7342 | 1599.6% | 2938 | 336 | 17.8 | 0 |
| 15 | 48 | 8136 | 16950.0% | 1476 | 450 | 17.7 | 0 |
| 16 | 47 | 8633 | 18368.1% | 1465 | 450 | 17.7 | 0 |
| 17 | 40 | 9129 | 22822.5% | 1356 | 357 | 17.7 | 0 |
| 18 | 407 | 9165 | 2251.8% | 2999 | 450 | 17.9 | 0 |
| 19 | 41 | 10021 | 24441.5% | 1457 | 364 | 17.5 | 0 |
| 20 | 39 | 10425 | 26730.8% | 1388 | 401 | 18.1 | 0 |
| 21 | 441 | 10460 | 2371.9% | 2959 | 450 | 17.4 | 0 |
| 22 | 51 | 11350 | 22254.9% | 1546 | 450 | 17.8 | 0 |
| 23 | 509 | 11397 | 2239.1% | 3553 | 450 | 17.9 | 0 |
| 24 | 42 | 12355 | 29416.7% | 1659 | 428 | 17.8 | 0 |
| 25 | 46 | 12824 | 27878.3% | 1428 | 450 | 18.4 | 0 |
| 26 | 48 | 13319 | 27747.9% | 1463 | 450 | 18.2 | 0 |
| 27 | 45 | 13816 | 30702.2% | 1409 | 387 | 18.4 | 0 |
| 28 | 48 | 14247 | 29681.2% | 1527 | 450 | 18.3 | 0 |
| 29 | 44 | 14744 | 33509.1% | 1466 | 416 | 17.8 | 0 |
| 30 | 42 | 15203 | 36197.6% | 1381 | 360 | 18.2 | 0 |
| 31 | 41 | 15604 | 38058.5% | 1477 | 430 | 18.0 | 0 |
| 32 | 46 | 16074 | 34943.5% | 1474 | 450 | 18.2 | 0 |
| 33 | 39 | 16569 | 42484.6% | 1351 | 425 | 18.4 | 0 |
| 34 | 38 | 17032 | 44821.1% | 1437 | 325 | 18.8 | 0 |
| 35 | 45 | 17394 | 38653.3% | 1451 | 426 | 18.5 | 0 |
| 36 | 45 | 17864 | 39697.8% | 1480 | 435 | 18.3 | 0 |
| 37 | 37 | 18343 | 49575.7% | 1057 | 450 | 18.0 | 0 |
| 38 | 50 | 18829 | 37658.0% | 1466 | 450 | 18.4 | 0 |
| 39 | 49 | 19328 | 39444.9% | 1559 | 450 | 18.0 | 0 |
| 40 | 46 | 19826 | 43100.0% | 1457 | 450 | 18.3 | 0 |

## Full Transcript

### Turn 0

**Narrador:** # La Esclusa de Sal

## Capítulo 1

---

La lluvia cae fina, casi imperceptible, esa llovizna que los puertos del Cantábrico se ponen como un guante de plomo disuelto. Son las 19:15 y el Muelle Norte huele a salitre, a gasóleo y a hierro mojado. Las sirenas de niebla suenan intermitentemente en algún punto de la dársena, y entre sus aullidos se distingue el crujido de los cables de amarre al tensarse con la marea que sube.

La esclusa norte respira mal. Las dos compuertas —la Alfa hacia el mar, la Beta hacia la dársena— se han quedado a media apertura, y el nivel del agua entre ambas marca una diferencia que no debería ser posible. La maquinaria de bronce emite un gemido metálico cada vez que el oleaje empuja la estructura. Desde que la presión hidráulica cayó de golpe a las 18:30, nada ha funcionado como debe.

Tomás Varo está a diez metros, junto a la caseta de válvulas, con las manos metidas en los bolsillos del mono azul de trabajo. Cojea de la pierna derecha cada vez que traslada el peso, y lo hace a menudo, como si necesitara recordarse a sí mismo que sigue ahí. El candado de latón de la caseta broncea entre la lluvia.

El capitán Anselmo Rueda aparece por la pasarela resbaladiza con el impermeable azul marino abrochado hasta el cuello, los botones de latón brillando bajo la lámpara deficiente del muelle. Su sombra se alarga sobre el agua negra. Detrás de él, más alejado, Inés Pardo cruza la dársena con un paraguas roto que no se molesta en abrir, mirando hacia la esclusa con los brazos cruzados.

Nadie ha dicho todavía nada que importe. El agua sube. Quedan dos horas y cuarenta y cinco

### Turn 1
**Jugador:** Me ajusto la férula de la muñeca izquierda y examino el borde de la esclusa norte bajo la lluvia. ¿Cómo están las dos compuertas?

**Narrador:** Clara se ajusta la férula con los dedos derechos, apretando el velcro hasta que el material deja de ceder. Luego se acerca al borde del dique.

La compuerta Alfa, la del mar, está entreabierta unos treinta centímetros de su apertura total. El hierro inferior muestra una costra de óxido naranja que contrasta con el gris del resto, como si alguien hubiera forzado una soldadura y luego la hubiera lijado a apretones. La junta entre la puerta y el marco superior presenta una línea irregular, no paralela, como si la hoja se hubiera asentado torcida bajo presión desigual.

La Beta, la interior, está cerrada. Totalmente. Y eso es lo que chirúa: el nivel del agua en la cámara está por encima del de la dársena, retenido únicamente por esa hoja y por un mecanismo hidráulico que debería haber equilibrado la presión hace rato. En el marco derecho de la Beta, a la altura de la cintura, hay una marca en la pintura de seguridad amarilla: un arañazo fresco que expone metal desnudo. No es corrosión. Es impacto.

Detrás de las compuertas, el gemido metálico se repite cada siete u ocho segundos, regular como un pulso febril.

Tomás Varo traga saliva. Se oye desde detrás de ella, entrecortado:

—La Alfa se atascó primero. Yo creo que la Beta... yo no toqué la Beta.

El capitán Rueda no dice nada. Inés Pardo se detiene a veinte metros, apoya el paraguas roto contra el hombro y mira la pintura arañada de la Beta sin prisa, como quien reconoce una letra que ya conocía.

### Turn 2
**Jugador:** Saco mi llave de bronce con tres muescas y abro la caseta de válvulas para revisar el manómetro de presión.

**Narrador:** La llave entra en la cerradura con un clic húmedo. Las tres muescas giran —la de arriba primero, luego la central, luego la inferior— y el mecanismo de latón suelta el pestillo sin resistencia. Alguien ha engrasado la cerradura hace poco.

Dentro, la caseta huele a aceite hidráulico y a papel mojado. Las paredes son de acero galvanizado y hay dos estanterías metálicas con latas de grasa, trapos y un gato hidráulico de mano. Clara dirige la lámpara frontal hacia el panel de instrumentos.

El manómetro principal marca 2,4 bar. Debería marcar 8,5. La aguja está clavada en un cuarto de la escala, temblando apenas, como si el fluido que queda dentro intentara subir y no pudiera. Junto al manómetro, un registro gráfico de papel continuo tiene un rollo a medio llenar. Clara lo desenrolla con los dedos de la derecha —la izquierda le duele al tirar del papel— y ve la línea de presión: estable en 8,6 bar durante horas, luego una caída vertical, limpia, sin oscilación previa. No es una fuga gradual. Es algo que cierra un conducto de golpe.

En el suelo, junto a la base del panel, hay una mancha de aceite hidráulico todavía húmeda. Y sobre la estantería inferior, medio oculta entre las latas de grasa, una llave inglesa de doce puntos con una inicial rayada en el mango. No parece工具 de Varo: el mango está demasiado limpio.

Desde fuera, el gemido de la estructura se repite. Varo padece.

—¿Eso... eso confirma lo que digo? —pregunta, con la voz tensa.

Rueda se asoma por la puerta de la caseta. El impermeable azul marino le gotea en el umbral.

—¿Qué estamos buscando, inspector? —dice, y el tono es amable, pero la palabra *inspector* suena a recordatorio.

### Turn 3
**Jugador:** Llamo a Tomás Varo para que se acerque. Le pregunto directamente qué ocurrió exactamente cuando cayó la presión.

**Narrador:** Varo traza un zigzag con las botas sobre los adoquines del muelle y entra en la caseta con la cadera primero, la pierna mala arrastrando. Se golpea el hombro contra el marco para caber y se queda de pie junto al panel, mirando el registro gráfico como si esperara que la línea subiera sola.

Rueda se queda fuera, en el umbral, sin entrar. Inés Pardo se apoya en la pared exterior, a un metro, y desvía la mirada hacia el agua.

Varo aclara la garganta. Se pasa la mano derecha por la calva, gesto nervioso.

—Yo estaba en la grúa tres haciendo el mantenimiento de los cables. Eran las... las ocho y media, más o menos. Oí la alarma de presión baja. La de la sala de control. Subí corriendo, cojo la escala, y cuando llegué a la pasarela ya había visto la Alfa a medio abrir. —Se detiene. Traga. —Me acerqué a la llave de corte de la Beta y la metí en marcha, pero el... el caudal no subía. La presión no subía. Yo pensé que el acumulador se había pinchado, pero...

Se calla. Mira el suelo.

—¿Qué miráis? —dice, y el tono es defensivo, pero los ojos van hacia la llave inglesa del mango limpio.

Clara coge la llave inglesa con dos dedos y la levanta. La inicial rayada en el mango broncea bajo la luz: una **M** mayúscula, pintada de blanco.

Varo mira la herramienta. Luego mira a Rueda.

—Esa... puede que sea de Merche. De Merche Gálvez, la de mantenimiento general. La que cubre los turnos de tarde.

Rueda tose desde el umbral.

—Merche está de baja —dice, sin apuro—. Desde el martes.

### Turn 4
**Jugador:** Observo cómo camina Tomás hacia la caseta y le señalo las marcas frescas de llave inglesa en los pernos de bronce.

**Narrador:** Varo se había girado para salir de la caseta cuando Clara lo llamó. Volvió, se agachó junto a la base del panel donde los pernos de bronce fijan el mecanismo de la Beta a la pared del dique.

Hay seis pernos. Cuatro llevan su marca de siempre: óxido uniforme, pintura de seguridad cuarteada por los años. Los otros dos —el tercero y el cuarto, contando de izquierda a derecha— tienen las cabezas marcadas. Huellas de mordaza de llave inglesa, frescas, con virutas de bronce aún enganchadas en las estrías. El metal desnudo brilla oscuro bajo la lluvia.

—Son nuevas —dice Clara.

Varo se pasa la mano por la cara. La lluvia le empapa las sienes.

—Puede que los fueran a apretar. La vibración de la grúa, con los cables nuevos... a veces los pernos se aflojan y Merche...

—Merche está de baja desde el martes.

—Ya. Ya. —Se rasca la nuca. Cojea al cambiar de apoyo—. Pero yo no los toqué. Yo estuve en la grúa tres hasta las ocho y media, y después...

Se detiene. Esta vez el silencio no es defensivismo. Es otro thing. Algo que pesa.

—¿Después? —insiste Clara.

Varo mira hacia la dársena. Donde Inés Pardo sigue de pie, seca bajo el paraguas roto. Luego mira el registro del manómetro. Luego vuelve a mirar la dársena.

—Después estuve un rato en la taberna. En la Lonja. —Baja la voz—. Pero eso no tiene... no tiene nada que ver con...

Rueda, desde fuera, se abrocha el impermeable con calma y dice:

—A las 21:50 cierran los portillos del dique, inspector. Lo que usted quiera mirar, mejor que lo mire pronto.

El reloj de la caseta de control, visible por la

### Turn 5
**Jugador:** Le digo a Tomás que no me sirve su versión de 'desgaste normal'. Quiero saber quién firmó el mantenimiento de esta tarde.

**Narrador:** Clara deja la llave inglesa en el suelo con un golpe seco contra el acero galvanizado que hace vibrar el aire de la caseta. Varo se encoge apenas, como si el ruido le hubiera sido personal.

—Desgaste normal no deja virutas frescas, Tomás. Esos pernos los han girado esta tarde. Con herramienta. Y con intención.

Varo abre la boca, pero la cierra. Se le mueve la mandíbula. Mira los pernos, luego el registro del manómetro, luego el suelo.

—Los partes de mantenimiento —dice Clara—. Los firmados hoy. ¿Quién tiene anotado el turno de tarde?

Varo se rasca la barba de dos días. Cojea dos pasos hacia la estantería del fondo, donde hay un archivador de cartón con carpetas colgantes. Hojea con dedos rígidos, hojea, hojea. El papel está húmedo por los bordes.

—El turno de tarde lo cubre... —Encuentra una carpeta. La abre—. Merche Gálvez está de baja, sí, pero el turno lo cubre un temporero. Llama... —Pasa una página—. Llama Iván Cortés.

Se calla.

—¿Conocido? —pregunta Clara.

—No. Lleva tres semanas. Lo metió Rueda, el capitán. Dijo que Merche necesitaba la baja y que Cortés tenía disponibilidad.

Rueda, todavía en el umbral exterior, no ha movido los ojos de ellos. Inés Pardo, pegada a la pared, por fin habla. Su voz corta la llovizna sin levantarla:

—Cortés. El que alquila el piso de la calle Ancha. El que discutió con el carnicero por la pesa.

Nadie pregunta cómo lo sabe Inés. Nadie pregunta nada. Solo el gemido de la esclusa, la lluvia y las marcas frescas en los pernos de bronce.

### Turn 6
**Jugador:** Saco el reloj de plata de mi bolsillo por costumbre, miro la esfera sin esperar que me dé la hora real, y le pregunto a Tomás qué hora es ahora mismo.

**Narrador:** Clara saca el reloj del bolsillo interior del abrigo. La plata está fría, empañada por la humedad. La esfera muestra las 3:15, como siempre, como desde que su padre lo dejó de dar cuerda y murió. No espera otra cosa. Solo lo mira, como quien comprueba que un testigo mudo sigue en su sitio.

—¿Qué hora es?

Varo parpadea. La pregunta lo descoloca más que la llave inglesa en el suelo.

—Las... —Mira su propio puño, donde lleva una pulsera de plástico de la empresa con la hora impresa—. Las ocho y treinta y cinco, más o menos. El reloj de la grúa tres va un poco...

—Tu hora exacta.

—Las ocho y treinta y pico. No lo tengo... —Se toca los bolsillos del mono. Vacío. —Se me quedó en la caseta de la grúa.

Clara guarda el reloj en el bolsillo. La aguja muerta a las 3:15 contra el pulso que latía en su muñeca, sana o dolorida, da igual.

Inés Pardo se separa de la pared. Da un paso hacia la puerta de la caseta, y su tono cambia: ya no es la voz suelta de la taberna, es algo más bajo, más cerrado.

—Cortés entró a la esclusa a las cinco y veinte. Lo vi desde la barra, que da a la dársena. Llevaba un maletín.

Rueda descruza los brazos. Por primera vez, el capitán parece un poco más tenso que antes.

### Turn 7
**Jugador:** Miro el edificio de Capitanía al fondo del muelle y le pregunto a Tomás si el capitán Anselmo está dentro con los registros.

**Narrador:** Clara alza la barbilla hacia el edificio de ladrillo gris. Una de las ventanas de la planta baja está encendida —se adivina el halo verdoso de la lámpara de escritorio— y la otra está a oscuras. No se ve movimiento.

—¿El capitán tiene dentro los registros de acceso? Los partes de firma, las bitácoras de turno...

Varo mira a Rueda de reojo. Rueda sigue mirando a Clara con esa cortesía de barniz que no llega a los ojos.

—Capitanía tiene el libro de entrada —dice Varo—. Quién entra y sale del dique, con hora y motivo. Pero los partes de mantenimiento los tiene el capitán en su oficina. Firmados y todo.

—¿Están en Capitanía esta noche?

—Si están... —Varo duda. —Puede que el capitán los haya traído. O puede que estén en el archivo de la planta uno. No lo sé.

Rueda se ajusta el cuello del impermeable. Un gesto pequeño, calculado.

—Son las ocho y cuarenta, inspector. —Su voz sigue siendo amable, pero tiene un peso nuevo, un gravón debajo del mar—. Si necesita papeles, los tiene. La pregunta es si necesita papeles o si necesita que alguien me los explique.

Inés Pardo abre el paraguas roto. No sirve de mucho, pero el gesto parece una señal: *yo me voy*.

El agua entre las compuertas sigue alta. El gemido metálico no para.

### Turn 8
**Jugador:** No pienso pisar la Oficina de Capitanía ni darle el gusto a Anselmo de controlar la conversación. Doy media vuelta y me marcho hacia la Taberna de la Lonja Sur.

**Narrador:** Clara gira los talones sobre los adoquines mojados. No mira a Rueda. No necesita hacerlo.

Varo se queda detrás con media pregunta en la boca —se le mueve el labio, se detiene, se la guarda— y cojea un par de pasos en la dirección de la caseta como si necesitara un objeto con el que ocuparse.

Rueda dice nada. Solo se aparta de la puerta de la caseta para dejarla pasar por la pasarela, y su voz llega a la espalda, sin prisa, sin enfado:

—La Lonja cierra a las veintidós con la puerta entera, inspector. Cuide el horario.

Clara cruza el Muelle Norte de sur a norte, luego dobla hacia la dársena interior. La lluvia fina le cae en la nuca. A su izquierda, las luces de los astilleros se reflejan en el agua negra como monedas en fango. A la derecha, los veleros de recreo y las lanchas factoreras balanceándose amarradas.

Inés Pardo ya va delante, el paraguas roto doblado bajo el brazo, caminando con paso rápido y suelto de estibadora vieja. No se gira. Sabe que viene detrás.

A doscientos metros, la Lonja Sur ya se adivina: un frontón de piedra con el rótulo de letras cursivas, y por debajo la puerta abierta deja salir un charco de luz naranja y una columna de aire caliente que huele a fritura y a cerveza tirada. Voces. Murmullos. El chirrido de una puerta de salones.

Inés empuja la puerta con el hombro. El bullicio la recibe. La barra de zinc brilla al fondo, y en la pared del fondo, colgado entre dos redes deberán, hay un reloj de pared que marca las 20:02.

Inés se detiene junto a la barra, sin soltar el paraguas, y levanta la barbilla hacia el fondo

### Turn 9
**Jugador:** Si alguien intenta detenerme para que suba a Capitanía, rechazo la invitación con sequedad y sigo caminando por el muelle sur hacia la taberna.

**Narrador:** Clara no entra en Capitanía. Da media vuelta sobre los adoquines y camina hacia el sur con paso firme, la férula apretada contra el costado. La lluvia fina le cae en los hombros.

A cuarenta metros, junto al farolio que marca la entrada de la dársena sur, una silueta se separa de la sombra del polvorín. Un hombre bajo, mono azul oscuro, gorra de visera. Estibador, por la contextura. Bloquea el camino.

—Inspector. —Se descubre la gorra con una mano—. El capitán dice que si va a pedir papeles, mejor con linternas y todo. Que le acompañe uno de los suyos.

Clara no se detiene del todo, solo frena un poco. Lo mira.

—Dile al capitán que los papeles los puedo leer yo.

El estibador traga. Mira hacia el norte, donde la silueta de Rueda ya no se distingue entre la niebla y las farolas. Baja la gorra. Deja paso.

Clara sigue caminando. El muelle sur es más estrecho que el norte, los adoquines más irregulares, los faroles más separados. A barlovento, el olor a gasóleo se mezcla con otro olor: cebolla, aceite de fritura, cerveza. La Lonja Sur asoma al fondo del callejón: frontón de piedra, letras cursivas, la puerta abierta vomitando luz naranja sobre el mocho.

Dentro, el bullicio la envuelve. Voces graves, cristales, el chisporroteo de la plancha. La barra de zinc brilla al fondo. Inés Pardo ya no está —ha entrado antes o se ha escabullido por la trastienda—, pero desde la puerta se ve la mesa del rincón, la que da a los amarres, con dos jarras vacías y una banca de madera sin ocupar.

El reloj de la pared marca las 20:08.

### Turn 10
**Jugador:** Entro en la Taberna de la Lonja Sur, me sacudo la lluvia del abrigo y me acerco a la barra para hablar con Inés Pardo.

**Narrador:** La puerta de la Lonja se cierra detrás de Clara con un golpe amortiguado por el aire grueso. El calor es inmediato: fritura, cerveza, sudor de hombre de faena, y debajo todo, ese fondo mineral del puerto que se pega a las paredes como un segundo revoco.

Inés está detrás de la barra. Delantal blanco manchado de aceite, el pelo recogido con un bolígrafo, sirviendo un jarro de tinto a un pescador de la tercera fila. Levanta los ojos, la reconoce, y algo en la mandíbula se le afloja —no sorpresa, sino alivio de que alguien que conozca llegue antes de que se le acabe la noche.

—Cinco minutos antes de lo que te esperabas —dice, sin rodeos. Sirve el jarro al pescador con la mano derecha, sin mirarlo—. ¿Qué te traigo? ¿Cerveza o la de siempre?

El pescador se marcha sin decir nada. Inés apoya el trapo sobre el hombro y se apoya en la barra con las caderas. La mirá de arriba abajo: el abrigo goteando, la férula, la cara de quien no ha venido a beber.

—Ha hablado con Rueda, ¿no? Se le ve en la cara.

Detrás de ella, en la pared, el reloj de pared sigue su curso. Y al fondo, entreabierta, la puerta de la trastienda de las redes deja ver un pasillo estrecho, oscuro, donde algo broncea: llaves colgadas de un clavo, una cafetera industrial, la sombra de botellas.

### Turn 11
**Jugador:** Le pido a Inés un café solo bien cargado y le digo que prefiero enterarme de lo que pasa en el puerto por los estibadores, no por los despachos de Capitanía.

**Narrador:** Inés gira sobre el tacón, saca un vaso de café de porcelana gruesa de uno de los armarios bajos de la barra y lo llena de la cafetera industrial sin medir. El líquido es negro, espeso, con una crema casi marrón. Lo deja delante en la barra con un golpe seco.

—Café solo, bien cargado. Como siempre. —Es una confirmación que no necesita, porque Inés la sirve sin preguntar, lo cual significa que ya lo recordaba.

Se apoya en la barra al lado del vaso, cruza los brazos, y mira de reojo hacia la puerta cerrada por donde Clara ha entrado. Baja la voz sin bajar del todo:

—Los despachos de Capitanía te dicen lo que Rueda quiere que sepas. Los estibadores te dicen lo que ha pasado. —Ladea la cabeza hacia la mitad izquierda del local, donde tres hombres en mono beben con la espalda contra las tablas—. Pero esos no hablan con cualquiera queentre por la puerta.

Clara se apoya en la barra. El café humea. El bullicio del local la envuelve: dardos contra un corcho, una tele en un rincón con el sonido bajado, risas graves desde la mesa del fondo.

Inés desabrocha el delantal y lo cuelga del gancho bajo la barra.

—Son las ocho y diez. Para las nueve me voy a cerrar. —Coge un trapo y empieza a limpiar la barra en círculos, un gesto que no necesita—. ¿Qué quieres saber exactamente? Porque hay diferencias entre lo que se sabe en el muelle de los barcos y lo que se sabe en el muelle de los hombres.

La mirá fijamente. Los ojos de Inés Pardo no parpadean.

### Turn 12
**Jugador:** Le pregunto a Inés quién estuvo cargando cajas pesadas cerca de la esclusa norte antes de las seis y media.

**Narrador:** Inés deja el trapo doblado sobre la barra. No lo guarda. Se queda con la mano encima, como si el trapo fuera el punto de anclaje de lo que viene.

—Cajas pesadas. Esclusa norte. Antes de las seis y media. —Repite las palabras despacio, saboreando cada una—. Eso no es carga de estiba normal. Lo que pasa por la esclusa norte en hora de tarde son contenedores de sal y, cuando mucho, dos palets de material de obra. Cajas pesadas sueltas no entran por ahí salvo que alguien tenga un motivo.

Endereza la espalda. Mira hacia la mesa del rincón, luego hacia la puerta de la trastienda, luego vuelve a Clara.

—Iván Cortés. —Lo dice sin énfasis, como quien pronuncia el nombre de una llave que encaja—. Lleva tres semanas en el puerto. El capitán lo metió para cubrir la baja de Merche Gálvez. Pero los estibadores de la Lonja Sur sabemos que Cortés no ha tocado una grúa en tres semanas. Lo que hace es cargar. Cajas. De vez en cuando, al final del muelle norte, cuando ya no queda nadie.

Se toca la sien con el índice derecho.

—Anoche, por ejemplo. Vi luces en la esclusa desde la barra. Un hombre con linterna, dentro de la cámara. Estuvo media hora. Y al día siguiente, Rueda canceló el turno de tarde de los estibadores. Todos. Sin avisar por qué.

Coge el trapo otra vez, empieza a limpiar de nuevo, y añade en un tono más bajo:

—Cortés duerme en un piso de la calle Ancha. Pero los del turno de noche dicen que anoche no durmió ahí.

### Turn 13
**Jugador:** Me froto la muñeca izquierda mientras escucho a Inés y le pregunto si ha visto a Tomás Varo gastar dinero de más esta semana.

**Narrador:** Clara se frota la muñeca con la mano derecha, el pulgar presionando el borde de la férula. El café está a medio beber, negro y amargo, y el calor le afloja los tendones del antebrazo.

Inés responde sin levantar la vista del trapo. Limpia la barra en círculos, metódica, como si cada vuelta fuera una sílaba más de la respuesta.

—Tomás Varo. —Lo suelta como quien pone una ficha sobre el fieltro—. El mecánico jefe que cojea y que se justifica demasiado.

—Eso dice usted de él.

—Dice la Lonja entera. —Inés deja el trapo. Esta vez sí lo guarda, lo dobla y lo mete en el cajón de la barra con un golpecito—. Mira. Varo cobra bien. Mecánico jefe de puerto, turnos extra, la paga de riesgo por la grúa... Pero el martes pasado, Tomás Ferrán —el que tiene la grúa cinco— le vio en la máquina tragaperras de la estación de servicio de la carretera. Un billete de veinte. Quizá dos. —Inés hace una pausa calculada—. Varo no gasta en tragaperras. Varo lleva años sin gastar en nada que no sea la cojera. Esa semana, en cambio, pagó dos rondas en esta barra sin pedir fiado.

Se apoya en la barra, mira de frente.

—Dos rondas. Él. Que nunca invita.

El ruido del local sigue, pero en la mesa del rincón alguien ríe fuerte y la risa rebota contra las paredes de piedra. Inés baja un poco la voz.

—Dinero de más y un temporero cargando cajas en la esclusa norte. No sé si las dos cosas son la misma cosa, Clara. Pero no me sabe a coincidencia.

### Turn 14
**Jugador:** Le pregunto a Inés si todavía guarda las llaves de la trastienda en su sitio de siempre, por si necesitamos hablar sin que nos oigan los marineros.

**Narrador:** Inés la mira un segundo entero. Ese segundo en el que decide. Luego gira el torso hacia la puerta de la trastienda entreabierta y clava los ojos en el pasillo oscuro donde algo broncea.

—Sí que las guardo. —Vuelve a Clara—. Detrás de la cafetera. Como siempre.

Se aparta de la barra, cojea ligeramente —los pies de Inés no son de estibadora, sino de años de estar de pie—, y empuja la puerta con el hombro. El pasillo es estrecho: a la izquierda, las redes de enmalle colgadas del techo como telarañas grises; a la derecha, la cafetera industrial que humea, y detrás de ella, en un clavo, un manojo de llaves etiquetadas con cinta aislante.

Dentro de la trastienda, una mesa de madera, cuatro sillas, una lámpara de techo con pantalla de esmalte verde. Las paredes huelen a red mojada y a cera de suelo. La puerta se cierra y el bullicio de la barra baja un volumen, se vuelve grave, amortiguado, como oír una radio en otra habitación.

Inés cierra con llave. La mete en el bolsillo del delantal que cuelga del gancho. Vuelve a la mesa, jala una silla con la mano y se sienta. Cruza los tobillos.

—Habla. —Un sorbo de aire. —Y dime qué sabes tú que yo no sepa.

### Turn 15
**Jugador:** Pasamos a la trastienda o a una mesa apartada. Le pregunto qué rumor corre sobre el capitán Anselmo y su trato con los chatarreros.

**Narrador:** La trastienda. La puerta cerrada. El zumbido grave de la barra al otro lado.

Inés se sienta, cruza los tobillos, y cuando Claraformula la pregunta sobre los chatarreros, no se sorprende. Inés nunca se sorprende. Solo inclina la cabeza hacia atrás y suelta un aire por la nariz que no es risa ni cansancio, sino algo entre las dos cosas.

—Los chatarreros. —Toca el borde de la mesa con la yema de los dedos—. Sí. Eso corre.

Mira hacia la puerta cerrada, luego vuelve.

—El capitán Rueda no es un hombre barato. Lleva veinte años en Capitanía, cobra bien, tiene el sueldo y las gratificaciones. Pero el año pasado empezó a hacer obras en el muelle norte. Arreglos menores, dice: pintura, cables, la pasarela. Cosas que justificaría un capitán de puerto cualquiera.

Pausa. Da un golpecito en la mesa con el índice.

—El problema es que los chatarreros de Borbón —la empresa se llama Desguaces Borbón, están en la polígono de La Paloma— empezaron a aparecer en el muelle norte antes de que las obras officially comenzaran. Llevaban chatarra vieja, vigas, tubería, motorcitos fuera de uso. Cosas que nadie les había pedido que retiraran. Y Rueda les daba acceso al dique sin pasar por el libro de entradas.

Clara escucha sin moverse. Inés continúa.

—Yo lo supe porque uno de los chatarreros, un chico que se llama Nico, empezó a dejar cañas en esta barra después de trabajar. Me contaron que Rueda los llamaba por la noche. Que les pagaba en efectivo. Y que a cambio... —Inés se detiene. Busca la palabra exacta—. A cambio, Borbón tiene un almacén en la nave siete del polígono donde guarda cosas que no son chatarra. Cosas que

### Turn 16
**Jugador:** Le enseño mi llave de tres muescas a Inés y le explico que las piezas que faltan en la esclusa no se rompen solas.

**Narrador:** Clara saca la llave del bolsillo interior. La pone sobre la mesa de madera con el mango hacia Inés. Las tres muescas del eje de bronce captan la luz verde de la lámpara de esmalte.

Inés la coge. La gira entre los dedos, la mira de perfil, sopla el eje como si fuera una caña de pescar nueva.

—Tres muescas. —La devuelve a la mesa, centrada—. La llave que abre todo lo que importa en este puerto.

Clara le explica, con las frases secas de siempre, que las piezas que faltan en la maquinaria hidráulica de laBeta no se han desgastado ni se han rotado por vibración. Que las cabezas de los pernos tienen huellas de mordaza. Que el registro del manómetro muestra una caída vertical, sin oscilación previa. Que alguien cerró un conducto a mano, con herramienta, esta tarde.

—No es un fallo. Es una llave de paso forzada desde dentro. —Clara deja la llave de vuelta en su bolsillo—. Y la caseta de válvulas tiene candado.

Inés asiente despacio. No dice *ya lo suponía*. No necesita decirlo. Se apoya en la silla, mira el techo, y luego vuelve a mirar a Clara con esa expresión suya de mitad ironía, mitad advertencia.

—Entonces alguien entró en la caseta con una llave que no es la tuya, o con una copia. —Golpea la mesa con dos dedos—. Y Rueda tiene un almacén donde guarda cosas que no son chatarra.

Se levanta. Va hasta la puerta de la trastienda, mira por la rendija hacia la barra, y vuelve.

—Te digo una cosa, Clara. Las obras del muelle norte que pagó Rueda. El contratista que ganó el presupuesto fue una empresa llamada *Salazar y Hijos*. —Hace una pausa—. Hijos. Salazar. El apellido lo reconocerás.

La lámpara verde zumba. Al otro

### Turn 17
**Jugador:** Pregunto si algún estibador vio salir un carro o una barcaza hacia los astilleros antes de la avería.

**Narrador:** Inés se deja caer de nuevo en la silla, arrastra el trapo hacia sí y empieza a limpiar la mesa en círculos lentos, pensativos.

—Carro o barcaza. Hacia los astilleros. —Frunce el ceño, cuenta algo dentro de su cabeza—. Los astilleros del sur tienen dársena propia, pero para mover material pesado por tierra hay que cruzar el muelle norte. Y hay un portón de servicio que da a la calle del Cantábrico.

Levanta un dedo.

—Paco el Remo. —Lo dice con esa mezcla de cariño y despiste que se reserva para los informantes más improbables—. Paco es el estibador más viejo de la Lonja, tiene setenta y un años, y sale al terrado a fumar cada vez que hay carga rara. Desde su ventana ve el portón de servicio y media calle.

Se rasca la barba incipiente.

—El martes por la tarde, Paco me dijo algo. Me lo dijo como quien dice tonterías: *"Oye, Inés, qué bara de hierro se llevaron por el portón anoche. Pensé que era una grúa nueva, pero no, era más bajo. Y no llevaba matrícula."* —Inés mira a Clara por encima del trapo—. Anoche. El martes. Pero la avería fue hoy.

Golpea la mesa con la palma abierta.

—A menos que hayan estado moviendo piezas durante varios días. O a menos que Paco se haya equivocado de día, que también puede.

El zumbido de la lámpara verde llena el silencio entre las dos frases.

### Turn 18
**Jugador:** Miro por la ventana hacia el muelle para comprobar cuánto tiempo queda antes del toque de queda y pregunto si la patrulla ya está cerrando los accesos.

**Narrador:** La ventana de la trastienda da al callejón que corre paralela al muelle sur. A través del cristal empañado, entre los cordones de lluvia, se ve el final de la dársena: los amarres de las lanchas factoreras, el farolio sur que parpadea en ámbar, y más allá, el portón de servicio del muelle norte.

No hay patrulla. Por ahora, solo un peatón encorvado con la gorra calada que cruza a paso rápido hacia el farolio.

Pero el cielo ya es un bloque de hierro uniforme. La marea ha dado la vuelta —se nota porque las luces de los veleros se balancean más lentas, más pesadas— y la luz de las farolas se multiplica en charcos que no estaban allí hace una hora.

Inés mira el reloj de la barra asomando por la puerta entornada de la trastienda.

—Las 20:39. —Lo dice sin mirar el reloj de la ventana, como si supiera la hora de memoria—. Cuarenta minutos para las diez. La patrulla portuaria empieza a cerrar los portillos a las 21:30, media hora antes, por si acaso. Pero hoy... —duda—. Hoy puede que adelanten. Rueda los ha visto nerviosos esta tarde, y Rueda no se pone nervioso nunca.

Se levanta, va hasta la puerta, la abre lo justo para asomarse a la barra. Habla con el camarero sin volverse:

—¿A qué hora cerráis?

—Como a las nueve y media, Inés. Como siempre.

Inés cierra la puerta. Vuelve a la mesa.

—Nueve y media cierra la Lonja. Nueve y media cierra el puerto. Tienes una hora, Clara. Una hora para decidir si subes a Capitanía o si bajas a los astilleros del sur. No puedes hacer las dos.

La lámpara verde zumba. El café en el vaso ya

### Turn 19
**Jugador:** Le pido a Inés que me diga el nombre del comprador o del almacén donde suelen acabar las piezas de bronce del puerto.

**Narrador:** Inés no duda esta vez. Saca el trapo del bolsillo, lo despliega sobre la mesa y finge ordenar cubiertos invisibles mientras formula la respuesta en su cabeza.

—Bronce del puerto. Piezas de maquinaria, válvulas, pernos, casquillos. —Levanta un dedo—. Eso tiene un camino corto en Salobre. O acaba en el contenedor de chatarra de la polígono, o acaba en una fundición de Castro Urdiales que compra al peso, o...

Se detiene. Mira a Clara. Vuelve a mirar la puerta de la trastienda. Baja la voz.

—Acaba en la nave siete del polígono de La Paloma. En el almacén de Salazar.

Lo dice claro, sin rodeos, como si llevara semanas sabiéndolo y solo esperara el momento.

—No solo chatarra. Piezas de bronce, válvulas, casquillos, rodamientos. Todo lo que sale del puerto y no se factura como mantenimiento se va para ahí. Borbón lo recoge, lo carga, lo deja en la nave siete. Y Salazar lo vende. A quién, no lo sé. Pero la nave siete tiene un candado que no es de los de la Lonja, ni de los de Capitanía.

Inés se apoya en la mesa, los codos apoyados, las manos entrelazadas.

—Yo nunca he entrado. Pero el Nico de los chatarreros sí. Y el Nico habla. Demasiado, a veces.

Silencio. La lámpara verde zumba. Fuera, en la barra, una jarra choca contra el zinc.

### Turn 20
**Jugador:** Salgo de la taberna por la puerta lateral y camino en silencio bordeando las redes hacia la zona de los astilleros.

**Narrador:** Inés no pregunta a dónde va. Solo se levanta, abre la puerta lateral de la trastienda con la llave del manojo, y la deja entreabierta con la mirada fija encima.

—Nave siete. —Dice, como un aviso, como un permiso.

El pasillo de las redes huele a cáñamo mojado y brea. Clara se cuela entre los capones colgados, aparta una red de enmalle con el antebrazo bueno, y empuja la puerta lateral. El aire de la calle la golpea: lluvia, viento del nordeste, el olor mineral del puerto ya más denso cerca del agua.

La puerta se cierra detrás de ella. Inés no la sigue.

El callejón corre paralelo a la dársena sur. A la izquierda, las fachadas de piedra de los almacenes bajos —ventanas ciegas, portones metálicos con cadafajos oxidados—. A la derecha, una hilera de bolardos de hierro y, más allá, el agua negra de la dársena con los reflejos temblando. Las farolas se espacian. La lluvia sigue fina, constante, como si el cielo hubiera encontrado su ritmo.

Clara camina hacia el sur con el abrigo apretado, la férula contra el costado, las botas chapoteando en los adoquines húmedos. A trescientos metros, la silueta de los astilleros del sur se recorta contra el cielo de plomo: las gruas de techo, los cascos a medio construir en las gradas, una lámpara de sodio naranja que tiembla sobre la portada principal.

El reloj de la Lonja, que ha dejado de ver, marca en algún lugar de su espalda las 20:45.

Queda una hora.

### Turn 21
**Jugador:** Busco huellas de carretilla o restos de aceite hidráulico en el suelo húmedo cerca de los almacenes.

**Narrador:** La calle del Cantábrico, paralela a los astilleros del sur, tiene el pavimento de losetas de hormigón que los años y la marea han ido comiendo por los bordes. Entre loseta y loseta, el musgo verde resbala. La lluvia cae fina y constante, y todo brilla.

Clara camina pegada al muro del primer almacén, la mirada baja. A veinte metros del portón de servicio —el mismo que Inés menciona, el que da al muelle norte por el lado este— el hormigón cambia.

Hay marcas.

No huellas de bota. Huellas de neumático estrecho, de carretilla de mano, con un dibujo de banda continua que deja un surco parallel de dos líneas finas. Van del portón de servicio hacia el sur, siguiendo la acera, y donde el hormigón está más liso —justo en la rampa de acceso a los astilleros— el surco se ensancha y se hace más irregular, como si el peso fuera mayor de lo normal.

Y hay aceite.

Una mancha, del tamaño de un plato llano, en el borde entre la acera y la calzada. Clara se agacha. La férula izquierda le proteste al doblar la rodilla. La mancha es oscura, viscosa todavía, no se ha dispersado con la lluvia. Huele a aceite hidráulico: ese olor dulzón y metálico que se pega al paladar. Alguien ha vaciado algo —o algo ha goteado— hace poco. Las gotas más recientes no han corrido hacia la cuneta. Están en su sitio.

El surco de carretilla pasa junto a la mancha. No la atraviesa. La rodea, como si el que empujaba la carretilla supiera que había algo derramado y lo esquivara.

A diez metros más adelante, el portón de los astilleros del sur: metal corrugado, pintado de gris, con un candado de cadena.

### Turn 22
**Jugador:** Al encontrar a Tomás Varo o algún papel de transporte sospechoso cerca del cobertizo, cojo el albarán falsificado que intenta ocultar y lo leo despacio.

**Narrador:** El cobertizo de los astilleros del sur es una estructura de chapa y madera junto al portón de servicio, donde se apila material de obra sin usar: sacos de cemento cuarteados, tramos de tubos PVC, un rollo de malla soldada. Entre los sacos y la pared del cobertizo, medio oculto por una lona azul que el viento no ha conseguido arrancar del todo, hay un fajo de papeles. Un albarán, quizá varios, metidos en una bolsa de plástico transparente que ha resbalado entre las tablas del suelo.

Clara se agacha, desliza la mano entre las tablas húmedas y saca la bolsa. Dentro hay tres documentos. El de arriba está arrugado pero legible. Lo despliega con los dedos derechos —la férula izquierda quieta— y lo lee bajo la luz del farolio más cercano.

**ALBARÁN DE TRANSPORTE — N.º 4471**
*Fecha: 14/11*
*Origen: Depósito municipal, muelle norte — Nave 3*
*Destino: Desguaces Borbón, polígono La Paloma, nave 7*
*Contenido: 12 u. válvulas de latón sifón (modelo S-400) — 3 u. casquillos bronce-aluminio Ø60 — 1 u. acumulador hidráulico 50 bar*
*Transportista: I. Cortés*
*Firma receptor: [rúbrica ilegible]*

Clara pasa la hoja al reverso. Nada. Lo voltea. Ni sello, ni matricula del vehículo, ni hora de salida. Solo la rúbrica del receptor, trazada con prisa, apenas distinguible: una **S** mayúscula al final, curvada, como un gancho.

El papel está seco en el centro pero húmedo por los bordes. Alguien lo metió en la bolsa hace poco y lo dejó aquí, o lo perdió sin saber

### Turn 23
**Jugador:** En lugar de guardarlo para la guardia portuaria, saco un mechero y quemo ese albarán falso delante de sus narices. Le digo que no pienso llamar a ningún magistrado.

**Narrador:** El mechero es de los viejos, de los de botón, con el cuerpo rayado. Clara lo enciende con el pulgar derecho, acerca la llama a la esquina inferior del albarán. El papel aguanta un segundo —huele a quemado, a químico— y luego el fuego lo devora desde abajo, rápido, seco, con una lengua naranja que lamée el suelo de hormigón mojado sin apagararse del todo.

Clara deja que caiga. Las cenizas se pegan al pavimento húmedo, grises, irreconocibles. Los otros dos documentos de la bolsa quedan intactos, pero ella no los coge. Solo suelta la bolsa vacía entre los sacos de cemento.

El crujido ha atraído a dos hombres.

Uno es Varo. Ha salido de detrás del cobertizo con las botas hundiéndose en los charcos, el mono azul empapado, la pierna derecha fallando. Lleva las manos abiertas a los lados, los dedos separados, como si el fuego le hubiera quemado.

—¿Qué... qué has hecho?

El otro es un hombre que no ha visto antes: alto, delgado, pelo negro pegado a la frente por la lluvia, una chaqueta de cuero viejo sobre un jersey de cuello alto. No lleva mono de estibador. Lleva ropa de calle. Pero las botas son de puerto, y las manos son de quien trabaja.

Se para a un metro de Clara. La mira. No mira las cenizas. La mira a ella.

—Iván Cortés. —Lo dice sin presentarse del todo, como quien confirma una etiqueta.

Rueda aparece detrás de Varo, saliendo del portón de servicio con las manos en los bolsillos del impermeable azul marino. Ha venido en el coche de Capitanía; se le nota en la prisa desmedida y en la respiración aún corta.

—Inspector. —La voz es amable. La mirada no lo tanto—. Estibadores me han llamado hace un rato. Dicen que hay alguien

### Turn 24
**Jugador:** Le advierto a Tomás que la justicia oficial de Salobre está comprada; esto lo voy a resolver yo cara a cara esta misma noche.

**Narrador:** Clara no mira el fuego. Ya no hay fuego. Mira a Varo, luego a Cortés, luego a Rueda. La lluvia le cae en los hombros y el mechero sigue abierto en su mano derecha hasta que el botón se apaga solo.

—La justicia oficial de Salobre —dice, y la voz no sube, no baja, es plana como el agua entre las compuertas— está comprada. Un capitán de puerto que paga en efectivo a chatarreros para vaciar sus depósitos sin facturar, un temporero que mueve válvulas de bronce en albaranes que no existen, y un estibador de setenta y un años que fuma en un terrado y ve todo. —Hace una pausa exacta—. No pienso llamar a ningún magistrado. Ni a la guardia portuaria. Ni a nadie con sello y carimbo.

Se guarda el mechero en el bolsillo.

—Esto lo resuelvo yo. Cara a cara. Esta misma noche.

Cortés no se mueve. Tiene la cabeza ligeramente inclinada, la mandíbula tensa, y en los ojos algo que no es miedo sino cálculo. No habla. Solo mira.

Varo da un paso adelante, la pierna derecha arrastrando, y señala hacia el cobertizo con un dedo tembloroso:

—¿Cómo sabe usted lo del albarán? Ese albarán... yo lo dejé ahí. Lo dejé porque...

Se toca la boca. El dedo se detiene. Ha dicho demasiado otra vez.

Rueda se ajusta el cuello del impermeable. El gesto ya no es calculado. Es un hombre que pierde terreno.

—Inspector —dice, y la cortesía del barniz se ha agrietado—, le propongo que entremos en mi oficina y hablemos con calma.

Clara mira el reloj de su muñeca sana. Las 21:02.

Falta menos de una hora.

### Turn 25
**Jugador:** Le exijo a Tomás que me diga la verdad completa sobre las válvulas de bronce sin mentiras, porque ya no hay papeles que lo protejan.

**Narrador:** Clara da un paso hacia Varo. Lo suficiente para que la lluvia entre en el ángulo muerto entre los dos y Rueda. Cortés no se mueve, pero los ojos siguen fijos en ella como un faro bajo.

—Las válvulas de bronce, Tomás. —La voz plana, sin margen—. Las doce del albarán. Las tres de casquillos. El acumulador. ¿Quién los sacó del depósito municipal? ¿Quién los cargó en la carretilla? ¿Y para qué los necesitaban?

Varo se le queda mirando. La lluvia le empapa las sienes, la nuca, los hombros caídos. La mandíbula se le mueve. Mira a Rueda, luego a Cortés, luego al suelo, luego a Clara. Y algo se le rompe en la cara —no un llanto, sino una rendición, una cosa pequeña y fea que le baja los hombros y le afloja los puños.

—Fui yo. —La voz sale rasposa, entrecortada, como siempre, pero esta vez sin justificación pegada—. Fui yo los que los pedí del depósito. El martes. Con la llave de servicio. Metí el albarán en la bolsa porque... porque Cortés me dijo que lo necesitaba para el transporte. Yo lo firmé. Yo lo dejé en el cobertizo porque Cortés me dijo que Rueda podía pasar y que no me viera con el papel encima.

Se toca el pecho con la mano izquierda.

—Pero yo no sé para qué las querían. Solo sé que me llamaron. Me llamaron un jueves por la noche, desde un móvil que no dejaba número. Me dijeron: *Doce válvulas S-400, un acumulador, casquillos de sesenta. Déjalas en el depósito y no preguntes.* Y yo no pregunté. —Cierra los ojos un segundo—. Pero el martes, cuando las cargaba en la carretilla, vi que las válvulas no eran viejas. Eran nuevas. Salían del

### Turn 26
**Jugador:** Si Tomás intenta escapar, le corto el paso aprovechando que conozco el muelle y le pregunto qué papel tiene exactamente el capitán Anselmo en todo esto.

**Narrador:** Varo gira sobre sus talones. La pierna derecha le falla en el apoyo, pero consigue arrastrarla hacia el portón de servicio, hacia la calle, hacia la oscuridad del muelle sur. Cojea, rápido, como si el dolor se hubiera vuelto útil.

Clara ya se ha movido.

Conoce el muelle. Sabe que entre el cobertizo y el portón hay una fila de bolardos de hierro separados exactamente un paso y medio, y que Varo, con la pierna derecha, tiene que esquivarlos o frenar en cada uno. Ella no. Corre recta, dos zancadas largas, y se plantó entre los bolardos con el brazo izquierdo extendido —la férula recibiendo el golpe del aire, no de un cuerpo— bloqueando el paso.

Varo frena. Le falta el aliento. La mira desde abajo, con los ojos desproporcionados, el pecho subiendo y bajando bajo el mono empapado.

—Déjame, Clara...

—¿Qué papel tiene Rueda? —La pregunta cae como una losa.

Varo traga. Mira hacia atrás, hacia Rueda, que no se ha movido del portón. Luego mira a Clara. Y habla, y esta vez las palabras salen sin rodeos, sin excusas, arrancadas:

—Rueda no las vendía. Rueda las *cambiaba*. —Se pasa la mano por la cara, como si se lavara—. Las válvulas S-400 que faltan del depósito no son chatarra. Son repuestos. Repuestos que Borbón sacaba del puerto y que Rueda metía en la nave siete. ¿Para qué? Para que pareciera que el puerto las había perdido. Inventario que bajaba. Material que se degradaba. Y en su lugar... —Traga saliva—. En su lugar entraban piezas de Salazar. Piezas más baratas, más malas, que Salazar le facturaba como si fueran originales. Rueda cobraba la diferencia.

### Turn 27
**Jugador:** Vuelvo hacia la zona iluminada del muelle donde suele patrullar o vigilar Anselmo, atenta a su impermeable azul marino.

**Narrador:** Clara suelta a Varo —no lo empuja, solo retira el brazo— y vuelve sobre sus pasos hacia el portón de servicio. La lluvia ha engrosado. El farolio parpadea en ámbar, y bajo su luz el agua de la dársena se agita con pequeños golpes irregulares, como dedos tamborileando.

Rueda sigue ahí. No se ha movido del portón. Está de pie con las manos en los bolsillos del impermeable azul marino, los botones de latón brillando húmedos, la barbilla metida en el cuello. Varo se apoya en la pared del cobertizo detrás de él, respirando aún fuerte. Cortés, a tres metros, sigue inmóvil, las manos a los lados, la chaqueta de cuero chorreando.

Rueda la ve volver. No hay sorpresa en la cara. Hay algo peor: hay resignación, como un hombre que lleva toda la tarde esperando que la marea llegue a un nivel concreto y por fin la cubra.

—Inspector. —Se saca una mano del bolsillo. Lleva un juego de llaves, pero no las tende. Solo las sujeta, colgando de dos dedos, como un abanico—. La nave siete de La Paloma. ¿Quiere que se la enseñe?

Hace una pausa. La lluvia rellena el silencio.

—O puedo decirle quién es el comprador final. Pero eso... —Baja la voz—. Eso ya no se resuelve esta noche. Eso se resuelve con un magistrado que no esté comprado.

El reloj de Capitanía, visible a través del portón entreabierta, marca las 21:14.

Cuarenta y seis minutos para el toque de queda.

### Turn 28
**Jugador:** Cuando veo al capitán Anselmo, no le pido permiso: le confronto abiertamente sobre las piezas de bronce que faltan en las compuertas Alfa y Beta.

**Narrador:** Clara cruza los tres metros que la separan de Rueda. No se detiene en el portón. Entra en la luz del farolio, cara a cara con él, y le habla como se le habla a una compuerta que no cierra: directo, sin rodeos, con presión.

—Las válvulas S-400 que faltan del depósito municipal no son para la nave siete de Borbón. Están en las compuertas. Las montó alguien esta tarde en lugar de las originales, que son mejores, porque las originales estaban bien y alguien necesitaba que dejaran de estarlo. —Señala hacia el norte, hacia la esclusa, visible entre la niebla—. La caída de presión de las 18:30 no es una avería, Rueda. Es un sabotaje. Y usted lo sabía antes de que ocurriera.

Rueda no aparta la mirada. La llave le cuelga de los dedos, inmóvil. Varo, detrás, ha dejado de respir强. Cortés, a un lado, entrecierra los ojos.

Rueda exhala. Largo. El aire sale vapor en la luz del farolio.

—Su padre también confrontaba así. —Lo dice sin ironía, casi con nostalgia. Luego algo cambia en la cara: la cortesía se cae, y debajo hay otra cosa, más vieja, más cansada—. Las válvulas que faltan del depósito las sacó Varo el martes. Yo lo permití. No lo ordené. La diferencia importa.

Se guarda las llaves en el bolsillo del impermeable.

—Las originales de las compuertas las mandé desguazar. No porque estuvieran mal. Estaban perfectas. Las mandé desguazar porque Salazar las estaba fabricando a medida, y las suyas... —Hace una pausa, y por primera vez la voz le falla—. Las suyas no aguantan la presión de marea alta. Alguien las montó esta tarde sabiendo que no aguantarían. Y yo dejé que las montaran porque pens

### Turn 29
**Jugador:** Le menciono la hora exacta de la avería y le pregunto por qué los registros oficiales no cuadran con la presión real del dique.

**Narrador:** Clara no deja que la nostalgia de Rueda avance. Le corta la frase por la mitad, como se corta una cuerda tensa.

—Las 18:30. —La hora cae entre los dos como un perno de bronce—. La presión cayó de 8,6 a 2,4 bar en un segundo. Sin oscilación previa. Eso no es una válvula que se degrade. Eso es un conducto cerrado a mano desde dentro de la caseta. Alguien con llave, con herramienta, y con prisa.

Rueda no pestañea. La lluvia le gotea del borde del impermeable.

—Y los registros —continúa Clara—, los registros de Capitanía. El libro de entradas, los partes de mantenimiento, las bitácoras de presión. Si subo a su oficina ahora mismo, ¿qué voy a encontrar? ¿Un registro que dice que todo está en orden? ¿Un partes firmado por Merche Gálvez que está de baja desde el martes?

El silencio que sigue es denso. Varo, detrás, se aprieta el brazo con la mano izquierda. Cortés sigue inmóvil, pero la mandíbula se le ha tensado.

Rueda mira hacia el norte. La esclusa. El gemido metálico llega hasta aquí, tenue, pero presente.

—Los registros los actualiza un hombre —dice Rueda, y la voz ha perdido todo el barniz—. Un hombre que firma por mí cada noche. Cada noche anota que la presión es normal, que las compuertas responden, que el dique está en orden. —Se toca la solapa del impermeable, un gesto mecánico, casi involuntario—. Pero el hombre que actualiza los registros no soy yo.

Mira a Clara. Y por primera vez, los ojos del capitán no calculan. Cuentan.

—Ese hombre es mi hermano.

### Turn 30
**Jugador:** Observo con atención los bolsillos y el forro del abrigo de Anselmo mientras habla, buscando cualquier bulto o gesto nervioso.

**Narrador:** Rueda habla de su hermano y las palabras quedan en el aire húmedo como humo de cigarrillo. Clara no lo mira a la cara. Lo mira el abrigo.

El impermeable azul marino cuelga recto, pesado por la lluvia, pero el corte es distinto de lo que parece a primera vista. Los bolsillos laterales —donde un hombre normal lleva las manos— están planos. Pero el bolsillo interior derecho, el del pecho, marca un bulto rectangular. Delgado. Del tamaño de un fajo de papeles doblados, o de un cuaderno de bitácora de bolsillo.

Rueda se toca la solapa. El gesto mecánico, involuntario, cae justo encima del bulto. Lo cubre. Lo protege.

Y entonces lo hace: la mano derecha baja al bolsillo trasero derecho, lo palpa, y una arruga mínima cruza la tela. Algo más. Llavero, quizá. O un pliegue de papel.

Cortés, a tres metros, se cruza de brazos. Un gesto de cierre. De defensa. Y su mano derecha, al cruzarse, roza el bolsillo interior de la chaqueta de cuero como si necesitara comprobar que algo sigue ahí.

Varo, apoyado en la pared del cobertizo, se ha quedado con la mano derecha en el bolsillo del mono. Lo mismo que Rueda. Lo mismo que Cortés. Tres hombres, tres gestos idénticos: tocar lo que llevan encima, comprobar que no les falta nada.

El farolio parpadea. La lluvia engorda. El gemido de la esclusa no para.

### Turn 31
**Jugador:** Le recuerdo a Anselmo que antes de retirarme revisé esta misma esclusa durante diez años y sé perfectamente cómo funciona cada válvula.

**Narrador:** Clara da un paso adelante. La luz del farolio le da de lleno en el cara, y Rueda tiene que entrecerrar los ojos.

—Diez años, Anselmo. Diez años revisando esta esclusa. —La voz no sube. No necesita subir—. Cada válvula, cada conducto, cada casquillo. Sé qué presión marca el S-400 a marea viva y a muerta. Sé cuánto tarda la Beta en equilibrarse desde cierre total. Sé que el acumulador de cincuenta bar tiene una válvula de alivio que chirría cuando la presión baja de seis —señala hacia la esclusa—, y esa válvula no ha chirrido esta tarde. No ha chirrido porque alguien la desconectó antes de cerrar el conducto principal.

Rueda la escucha. No interrumpe. Algo se le hunde en los hombros, un centímetro, quizá dos.

—Conozco cada remache de esta estructura —continúa Clara—. Y lo que ha pasado esta tarde no es una avería, ni es desgaste, ni es un temporero con una carretilla. Es un sabotaje quirúrgico. Alguien sabía exactamente qué válvula cerrar, en qué orden, y con qué herramienta. Alguien que ha estado dentro de esta caseta muchas veces.

La lluvia gotea del borde del impermeable de Rueda. El bulto del bolsillo interior sigue ahí, rectangular, callado.

Rueda mira hacia la esclusa. Luego mira a Clara. Y algo en su cara se rompe por fin —no del todo, pero lo suficiente—:

—Su padre también lo habría hecho. —Baja la voz—. Diez años, dice. Diez años viendo esta esclusa. ¿Y yo cuántos? Veinte. Veinte años dejándola en orden. Dejándola en orden... hasta ahora.

Saca la mano del bolsillo. La llave cuelga de sus dedos. La mira.

### Turn 32
**Jugador:** Le pregunto directamente dónde está el cuaderno auténtico de registros de las compuertas, porque sé que el de la mesa de Capitanía está amañado.

**Narrador:** Rueda mira la llave en su mano. La mira un segundo largo, como quien mira una carta que ya sabe abierta. Luego la guarda. Y mete la mano derecha en el bolsillo interior derecho del impermeable.

Saca el bulto rectangular.

Es un cuaderno de tapas negras, formato bolsillo, con las esquinas redondeadas por el uso. El cuero está húmedo por fuera pero, al abrirlo, las páginas interiores están secas, protegidas por algún tipo de funda plástica que Rueda ha metido dentro. Lo sostiene con las dos manos, sin tendérselo todavía.

—El auténtico lo lleva mi hermano. —Lo dice mirando las páginas, no a Clara—. Nicanor Rueda. Mi hermano menor. Treinta y un años, técnico de mantenimiento nivel dos, categoría B. Firma cada noche los registros que usted encontraría en mi escritorio. Los registros amañados.

Abre el cuaderno en una página del medio. La letra es pequeña, apretada, precisa.

—Él anota todo. Cada lectura de presión, cada mantenimiento, cada entrada en la caseta. Pero también anota... —Pasa la página— ...lo que entra y lo que sale del depósito municipal por la puerta de servicio. Sin pasar por el libro oficial. Fechas, cantidades, pies de pieza. Y una columna que se llama *Destino*.

Levanta los ojos hacia Clara.

—La última entrada con anotación es del 11 de noviembre. *Doce válvulas S-400, tres casquillos Ø60, un acumulador 50 bar. Destino: nave 7 La Paloma.* Pero debajo, con otra tinta, más reciente, hay una segunda anotación.

Tendría que inclinarse para leerla, pero Rueda no se la enseña. La sostiene a la altura de su pecho, y la lluvia perla sobre el cuero negro.

—Nicanor no está en la nave siete, inspector. —La voz se le quiebra apenas—. Nicanor no sabe nada de chatarra

### Turn 33
**Jugador:** Si Anselmo me ofrece llegar a un acuerdo o mirar hacia otro lado, escucho su oferta sin comprometerme todavía.

**Narrador:** Rueda cierra el cuaderno con las dos manos. Lo sostiene contra el pecho, bajo el impermeable, y el bulto desaparece bajo la tela húmeda. Mira a Clara de frente, y por primera vez en toda la noche la expresión del capitán no es cortesía ni cálculo ni resignación. Es una oferta.

—Inspector. —Da un paso adelante. La lluvia le resbala por los hombros—. Hay dos formas de cerrar esto. La primera: sube a Capitanía, coge el cuaderno de mi hermano —que está en su oficina, porque Nicanor lo dejó esta tarde y huyó sin él—, lo lleva a un juzgado de Santander, y mañana a las nueve hay un sumario. Mi hermano, Varo, Cortés, Salazar, Borbón. Todos. Y la esclusa norte se queda muerta hasta que alguien repare las compuertas con piezas que aguanten de verdad.

Hace una pausa. Mide el terreno.

—La segunda: me da hasta medianoche. Voy a la nave siete. Le enseño lo que hay. Las válvulas que Salazar fabricó, las que Borbón sacó del depósito, el inventario real. Y usted decide si eso basta para... —duda—. Para no firmar un papel. O para firmarlo.

La llave le vuelve a los dedos. La gira, la mira, la vuelve a guardar.

—No le pido que me crea. Le pido que mire.

Cortés, a tres metros, se descubre. Un gesto mínimo, casi imperceptible. No habla. Pero la mano que sube a la gorra tiembla.

Varo, contra la pared del cobertizo, mira a Clara con los ojos hinchados. No dice nada. Solo espera.

El farolio parpadea. La lluvia engorda. El gemido de la esclusa llega desde el norte, constante, paciente, como una cuenta atrás.

### Turn 34
**Jugador:** Miro mi reloj de plata detenido por puro reflejo y pregunto cuántos minutos faltan exactamente para el toque de queda.

**Narrador:** Clara saca el reloj del bolsillo. La plata está fría, empañada. La esfera dice las 3:15, como siempre, como desde que su padre murió. No espera otra cosa. Solo lo sostiene un instante, el pulgar rozando el cristal, y luego lo guarda.

—¿Cuántos minutos faltan? —Lo pregunta sin dirigirse a nadie en concreto. A Rueda, a Varo, a Cortés, al aire.

Rueda mira hacia el portón de servicio, hacia el muelle norte, donde una luz ámbar parpadea ya no en el farolio sino más allá, junto a los portillos. Un coche de patrulla portuaria, aparcado, motor encendido.

—Cuarenta y un minutos —dice Rueda—. Las 21:19. A las 22:00 cierran los portillos y el dique queda sellado hasta las seis de la mañana.

Se toca el bolsillo interior. El cuaderno.

—Si no estoy dentro antes de las diez, Nicanor no puede salir. Y si Nicanor no puede salir, la patrulla registra el cuaderno en la oficina. Y lo que hay escrito en ese cuaderno...

No termina la frase. No necesita.

Cortés mira hacia el norte. Varo se aparta de la pared del cobertizo. La lluvia engorda. El gemido de la esclusa no para.

Cuarenta y un minutos.

### Turn 35
**Jugador:** Le digo a Anselmo que si no me entrega el registro real ahora mismo, abriré la caseta de válvulas delante de todos los estibadores.

**Narrador:** Clara da un paso hacia Rueda. Lo bastante cerca para que el farolio le ilumine la cara desde abajo y las sombras de las cejas le marquen el hueso.

—Si no me da el cuaderno ahora, bajo a la caseta de válvulas. Abro la tapa del registro local delante de los estibadores de la Lonja. Delante de todos. —Deja que la amenaza se asiente—. El registro local de la esclusa guarda las lecturas horarias en un tambor de papel. No depende de Capitanía, no depende de su hermano, no depende de nadie que firme un papel a las nueve de la noche. Es mecánico, es físico, y cualquiera puede leerlo.

Rueda la mira. La llave cuelga de sus dedos, quieto. Algo se le mueve en la mandíbula —no enfado, sino el peso exacto de una decisión que toma en tres segundos.

Saca el cuaderno del bolsillo interior. Lo sostiene por una esquina, como quien entrega una carta sucia.

—Tome.

Clara lo coge. El cuero está húmedo, tibio donde el cuerpo de Rueda lo ha guardado. Abre la primera página: la letra apretada de Nicanor, las fechas, las presiones, las entradas y salidas del depósito. La segunda página. La tercera.

Cortés exhala. Un sonido largo, como si hubiera estado aguantando el aire desde la esclusa.

Varo se deja resbalar de nuevo contra la pared del cobertizo, las piernas flácidas.

Rueda mira el reloj de la pared de Capitanía a través del portón.

—21:23. —Vuelve a Clara—. Treinta y siete minutos. La nave siete de La Paloma queda a doce minutos a pie. O la esclusa queda a cuatro.

La lluvia engorda. El gemido metálico llega desde el norte.

### Turn 36
**Jugador:** Le recuerdo a Tomás Varo que si confiesa ahora dónde escondió las válvulas de repuesto, aún podemos evitar que el muelle viejo se inunde.

**Narrador:** Clara se gira hacia Varo. Está contra la pared del cobertizo, las piernas flácidas, el mono azul pegado al cuerpo por la lluvia y el sudor. La pierna derecha doblada en un ángulo que duele solo de mirar.

—Tomás. —La voz no es dura. Es precisa, como una lectura de manómetro—. Si confiesa ahora dónde escondió las válvulas de repuesto, podemos volver a montar las originales en la Beta antes de las 22:00. Evitamos que el muelle viejo se inunde. Y usted deja de ser el hombre que las sacó del depósito sin preguntas.

Varo levanta la cabeza. La lluvia le gotea de la punta de la nariz. Algo cambia en sus ojos: no es valentía, es algo más simple. Es el alivio de un hombre que lleva toda la noche cargando algo que ya no puede sostener con las manos solas.

—Subterráneo de la grúa tres. —La voz sale rasposa, entrecortada, pero sin excusas pegadas—. Debajo de la base de la grúa tres hay una rejilla de registro. La levanté el martes por la noche. Las válvulas están ahí, envueltas en trapos. Las dejé ahí porque... —Traga—. Porque no supe dónde más meterlas. No caben en la caseta.

Silencio. Rueda cierra los ojos un segundo. Cortés mira hacia el norte, hacia la grúa tres, hacia la esclusa.

—¿Y las que están montadas? —pregunta Clara.

—Las de Salazar. Las malas. —Varo se pasa la mano por la cara—. Están montadas en la Beta. Las metí yo esta tarde, a las cinco y veinte. Cortés me ayudó a cargarlas.

Cortés no lo niega. Solo baja la cabeza.

—Cuarenta minutos —dice Rueda, y la voz suena vieja.

### Turn 37
**Jugador:** Camino junto a la compuerta Alfa para comprobar el nivel del agua y el estado de los sellos metálicos.

**Narrador:** Clara se aparta del grupo y camina hacia la pasarela resbaladiza que corre paralela al borde exterior del dique. La lluvia le cae de frente ahora, fina y constante, y el viento del nordeste le empuja el abrigo contra las caderas. Los adoquines del muelle norte brillan bajo las farolas, negros, resbaladizos.

La compuerta Alfa la recibe de cerca. De cerca, el hierro es más grande de lo que se recordaba: dos metros de alto, placa a placa, remachada con pernos de cabeza redonda. La costra de óxido naranja en el borde inferior es más extensa de lo que parecía desde la caseta —llega casi hasta la mitad de la hoja—, y bajo la lluvia el óxido suelta un hilo de agua color caqui que gotea por el metal.

El nivel del agua es la primera cosa que le importa. La cámara de la esclusa está llena hasta casi la mitad de la compuerta Alfa. El agua del mar empuja por fuera; el agua retenida empuja por dentro. La diferencia de presión es mínima —quizá treinta centímetros— pero suficiente para que la hoja vibra cada vez que una oleada golpea el dique. El gemido metálico, aquí, no es un crujido: es un lamento grave, continuo, como una cuerda de contrabajo tensada hasta el límite.

Los sellos. Clara se agacha. La férula izquierda le protesta al doblar la rodilla, pero no le importa.

El sello inferior de la Alfa —la franja de goma y metal que debería hermético contra el marco— está deformado. No roto, no cortado, pero sí deformado: el metal de presión se ha curvado hacia dentro en un tramo de unos cuarenta centímetros, como si alguien hubiera aplicado presión desigual desde el lado equivocado. La goma asoma por debajo, chafada, y por ese hueco entra un hilo de agua que ya no es goteo sino chorro

### Turn 38
**Jugador:** Le pregunto a Inés, si se ha acercado o si la busco de nuevo, si alguien ha intentado entrar en mi habitación de la Pensión del Faro hoy.

**Narrador:** Clara mira el sello deformado, el hilo de agua que entra, y luego se endereza. Suelta un aire. La lluvia le cae en los hombros.

—Inés no ha venido a la taberna esta noche. —Lo dice para sí misma, pero Rueda lo oye—. Salió de la trastienda antes de que yo entrara. Me dijo que cerraba a las nueve y media.

Mira hacia el sur, hacia la dársena, hacia la línea oscura de los tejados de la Lonja y, más allá, la hilera de pensiones de la calle del Cantábrico. La Pensión del Faro. La habitación 6.

—Cinco minutos desde la recepción hasta mi cama. —Se gira hacia Rueda, hacia Varo, hacia Cortés—. ¿Ha intentado alguien entrar en mi habitación hoy?

Rueda no responde. Varo sacude la cabeza. Cortés tampoco.

Clara camina de vuelta hacia el muelle sur. No corre, pero el paso se le acelera. La lluvia engorda. A doscientos metros, la Lonja Sur brilla con su frontón de piedra y la puerta abierta. A trescientos, el portón de la Pensión del Faro: hierro forjado, farola verde.

Llega sin aliento. Empuja.

El vestíbulo huele a cera de suelo y a tabaco frío. La recepcionista —una vieja con bata de raso— levanta los ojos del libro de registros.

—¿La cuatro... la seis? La Nori.

—¿Alguien ha preguntado por mí? ¿Alguien ha subido?

La vieja hojea el libro. Pasa una página. Se detiene. Señala una línea con la uña pintada de rosa.

—Dos personas. Una a las cinco y cuarenta. Otra a las siete y veinte. —Clara se inclina sobre el mostrador. La letra de la recepcionista es clara, apretada—. *Habitación 6 — visita

### Turn 39
**Jugador:** Reviso mentalmente todo lo que tengo probado hasta ahora: las válvulas, la cojera de Varo cerca de la caseta y la actitud de Anselmo.

**Narrador:** Clara se aparta del mostrador. La vieja de la bata de raso la mira, pero ella ya no escucha. Camina hacia las escaleras, las sube dos a dos, la férula golpeando el barandilla, y entra en la habitación 6 sin golpear.

La cama está sin deshacer. La maleta abierta en el perchero. El reloj de plata, aún en su bolsillo, detenido a las 3:15.

Cierra los ojos un segundo. Y ordena.

**Lo que tiene probado:**

Las válvulas S-400 del registro del manómetro cayeron de 8,6 a 2,4 bar sin oscilación previa — sabotaje, no fallo. Los pernos de bronce de la Beta tienen huellas frescas de llave inglesa. La llave inglesa del mango limpio lleva una **M** rayada — no es de Varo. El albarán 4471, que Clara quemó pero memorizó: doce válvulas, tres casquillos, un acumulador, transportista Iván Cortés, firma del receptor con una **S** curvada. Varo cojea de la pierna derecha y estuvo en la grúa tres hasta las 18:30 — pero bajó corriendo por la escala, y una pierna así no baja corriendo sin dolor. Inés vio a Cortés entrar en la esclusa a las 17:20 con un maletín. Rueda sabe más de lo que admite, pero el cuaderno auténtico lo lleva Nicanor, su hermano, y lo dejó en la oficina.

**Lo que falta:**

Las válvulas de Salazar están montadas en la Beta. Las originales de repuesto están en el subterráneo de la grúa tres. Y alguien —¿Varo? ¿Cortés? ¿Rueda?— ha intentado entrar en la habitación 6 dos veces hoy.

Abre el cajón de la mesilla. La llave maestra de tres muescas está ahí. La coge.

### Turn 40
**Jugador:** Tomo una postura firme frente a Anselmo y le exijo que saque lo que esconde antes de que suene la sirena de las diez.

**Narrador:** Clara baja las escaleras de la Pensión del Faro con la llave de tres muescas en el puño. Cruza la calle, dobla hacia el muelle norte. La lluvia ya no es fina: cae a cortinas, y el viento la empuja de costado. Los faroles tiemblan. A lo lejos, la sirena de niebla suena más corta, más urgente.

Llega al portón de servicio. Rueda sigue ahí. Varo, contra la pared del cobertizo. Cortés, inmóvil a tres metros. Los tres la miran llegar.

Clara se planta frente a Rueda. La llave de bronce asoma entre sus dedos, las tres muescas brillando húmedas bajo el farolio. No la levanta como amenaza. La sostiene como quien sostiene una prueba.

—Sirena de las diez. —La voz corta la lluvia—. Cuarenta minutos, o treinta y cinco, o lo que quede. Y usted tiene un cuaderno en el bolsillo interior que no me ha enseñado entero. Su hermano Nicanor está en alguna parte con las llaves de la nave siete. Y yo necesito saber qué hay dentro de ese impermeable *ahora*, antes de que suene la sirena y el dique se cierre con todo dentro.

Rueda la mira. La lluvia le corre por las sienes. Algo se le quiebra en la respiración —un suspiro que no llega a ser rendición, sino la aceptación de que el tablero ya se ha volcado.

Mete la mano en el bolsillo interior. Saca el cuaderno de tapas negras. Y debajo, doblado en cuatro, un sobre pardo, cerrado con goma lacre. El lacre está intacto.

—Lo que hay en el cuaderno lo ha anotado mi hermano. —Sostiene las dos cosas, el cuaderno y el sobre, a la altura del pecho—. Y lo que hay en el sobre... eso lo escribí yo.

Cortés da un paso adelante. Por primera vez,

