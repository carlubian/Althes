# Althes Memory Harness Report (Ch. 1–40)

- **Date:** 2026-12-19 16:36:41
- **Model:** `gemma-4-26b-a4b`
- **Thinking:** `False`
- **Semantic contradiction check:** `True`
- **Final memory budget:** `6399 / 10000` tokens (situation=62, goals=352, facts=3337, prev=202, storySoFar=2446)

## Per-chapter summary

| Ch | Time (s) | Valid | Rejected | Visible Conflicts | Hidden Conflicts | Next Mem (tok) |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 1 | 78,1 | 9 | 0 | 0 | 0 | 702 |
| 2 | 57,7 | 7 | 0 | 0 | 0 | 809 |
| 3 | 63,0 | 7 | 0 | 0 | 0 | 1022 |
| 4 | 68,0 | 7 | 0 | 0 | 0 | 1275 |
| 5 | 95,0 | 10 | 0 | 0 | 0 | 1520 |
| 6 | 82,9 | 9 | 0 | 0 | 0 | 1819 |
| 7 | 67,6 | 7 | 0 | 0 | 0 | 2032 |
| 8 | 64,3 | 7 | 0 | 0 | 0 | 2215 |
| 9 | 72,7 | 8 | 0 | 0 | 0 | 2489 |
| 10 | 58,3 | 6 | 0 | 0 | 1 | 2614 |
| 11 | 80,2 | 8 | 1 | 0 | 0 | 2930 |
| 12 | 118,2 | 11 | 1 | 1 | 0 | 3300 |
| 13 | 81,5 | 8 | 0 | 0 | 0 | 3440 |
| 14 | 78,7 | 7 | 0 | 0 | 0 | 3592 |
| 15 | 101,5 | 9 | 1 | 1 | 0 | 3874 |
| 16 | 93,3 | 9 | 0 | 0 | 0 | 4187 |
| 17 | 98,5 | 8 | 1 | 1 | 0 | 4417 |
| 18 | 81,2 | 7 | 0 | 0 | 0 | 4577 |
| 19 | 94,4 | 7 | 0 | 1 | 1 | 4755 |
| 20 | 63,5 | 5 | 0 | 0 | 0 | 4924 |
| 21 | 72,6 | 7 | 0 | 0 | 0 | 4967 |
| 22 | 102,7 | 9 | 2 | 0 | 0 | 5139 |
| 23 | 72,3 | 5 | 0 | 1 | 0 | 5146 |
| 24 | 78,9 | 7 | 0 | 0 | 0 | 5235 |
| 25 | 116,3 | 9 | 2 | 1 | 0 | 5344 |
| 26 | 100,2 | 9 | 0 | 1 | 0 | 5391 |
| 27 | 90,9 | 9 | 0 | 0 | 0 | 5495 |
| 28 | 74,6 | 6 | 0 | 0 | 0 | 5594 |
| 29 | 83,9 | 7 | 1 | 0 | 0 | 5636 |
| 30 | 99,2 | 8 | 0 | 2 | 0 | 5729 |
| 31 | 73,1 | 5 | 0 | 1 | 0 | 5756 |
| 32 | 125,7 | 11 | 1 | 0 | 0 | 5950 |
| 33 | 103,0 | 10 | 0 | 0 | 0 | 6195 |
| 34 | 93,1 | 8 | 0 | 0 | 0 | 6275 |
| 35 | 88,5 | 7 | 1 | 0 | 0 | 6282 |
| 36 | 94,8 | 9 | 0 | 0 | 0 | 6376 |
| 37 | 128,7 | 12 | 0 | 0 | 0 | 6233 |
| 38 | 97,5 | 8 | 1 | 0 | 0 | 6212 |
| 39 | 113,6 | 11 | 0 | 1 | 0 | 6236 |
| 40 | 95,3 | 8 | 0 | 1 | 0 | 6399 |

## Active facts (77)

- `f-2fb3a668e3` (Ch.1 T.4) [VISIBLE] `Trait` `Low`: Tomas Rell es sordo de su oído izquierdo.
- `f-d32aff57a7` (Ch.2 T.5) [VISIBLE] `Trait` `Low`: Odile Marsh no consume alcohol.
- `f-ae0f32b0bb` (Ch.2 T.7) [VISIBLE] `State` `Low`: El tercer peldaño de la escalera de La Garza está flojo.
- `f-9d85ba26d9` (Ch.3 T.6) [VISIBLE] `State` `Low`: La orilla del embalse tiene barro que parece seco pero está húmedo por debajo, y hay piedras verdes peligrosas.
- `f-73ea2246bd` (Ch.3 T.7) [VISIBLE] `State` `Low`: En la orilla del embalse se han abierto grietas en forma de escamas en el barro.
- `f-5c36ca9234` (Ch.4 T.5) [VISIBLE] `State` `High`: El nombre de Lucan Vey fue raspado deliberadamente del tablero de personal de la presa, dejando solo el relieve de las letras.
- `f-d800dc7d8f` (Ch.4 T.6) [VISIBLE] `Claim` `Medium`: Rell afirma que Lucan Vey desapareció hace once años tras descubrir que las cuentas de la presa no cuadraban.
- `f-daa5f9b393` (Ch.5 T.2) [VISIBLE] `Relationship` `Low`: Joss intercambia miel con Odile Marsh por comida.
- `f-37877481a1` (Ch.5 T.4) [VISIBLE] `State` `Medium`: Existe un camino viejo empedrado que va desde el monte hasta la plaza de Viejo Tarrow, pero queda sumergido bajo el agua del embalse.
- `f-fa71338a95` (Ch.6 T.5) [VISIBLE] `State` `High`: El registro de la presa muestra cifras de presión constantes y filtraciones marcadas como 'sin novedad', omitiendo la existencia de la grieta de 40 cm descubierta en la galería.
- `f-a3a99fdd42` (Ch.6 T.7) [VISIBLE] `State` `High`: La caseta de las compuertas de la presa tiene una puerta de hierro y requiere una llave de hierro de gran tamaño para ser abierta.
- `f-c9a30fc2ed` (Ch.6 T.7) [VISIBLE] `State` `High`: La llave de hierro para la caseta de las compuertas desapareció hace once años, coincidiendo con la desaparición de Lucan Vey.
- `f-a0794cde56` (Ch.7 T.2) [VISIBLE] `State` `Medium`: Debido al descenso del nivel del agua, la parte superior de la torre de Viejo Tarrow ha comenzado a asomar por la superficie del embalse.
- `f-3d5e1591fd` (Ch.8 T.2) [VISIBLE] `State` `Low`: La cerradura de la puerta de la galería de la presa es dura y requiere tirar de la puerta hacia el usuario antes de girar la llave.
- `f-4a0415a466` (Ch.9 T.2) [VISIBLE] `Trait` `Medium`: Pell es una reparadora de barcas de veintiséis años que vive en un cobertizo con tejado de chapa cerca de la orilla del lago.
- `f-c9251435bb` (Ch.9 T.4) [VISIBLE] `Trait` `Low`: Pell desconfía profundamente de la compañía de la presa y de sus inspectores.
- `f-54aa2df850` (Ch.10 T.5) [VISIBLE] `Claim` `Medium`: Odile Marsh afirma que Lucan Vey se ahogó en el lago hace once años, aunque su cuerpo nunca fue encontrado.
- `f-528207311a` (Ch.11 T.2) [VISIBLE] `Trait` `Low`: Odile Marsh tiene un perro grande, blanco con manchas negras, llamado Domino, que suele estar en los pastos altos con un pastor.
- `f-f9f983a92d` (Ch.11 T.5) [VISIBLE] `Trait` `Low`: Bastian Krol sufre de una molestia crónica en la rodilla derecha debido a un accidente con un caballo hace ocho años.
- `f-ae073a9596` (Ch.11 T.7) [VISIBLE] `State` `Medium`: La documentación administrativa de la compañía (libros de pagos, recibos de mantenimiento, facturas) se encuentra en el pueblo, no en la presa.
- `f-53e7225bf9` (Ch.12 T.3) [VISIBLE] `State` `Medium`: Tres personas murieron durante la inundación original del valle: Marta Oren, Tomás Oren y Martín Calvo (los Oren volvieron por un baúl y Calvo era sordo).
- `f-830451b1ef` (Ch.12 T.4) [VISIBLE] `Trait` `Low`: El señor Bral es el escribiente del ayuntamiento de Tarrow.
- `f-b9f7d8457f` (Ch.12 T.5) [VISIBLE] `State` `High`: Para acceder al archivo de la compañía en el ayuntamiento se requiere la firma del alcalde o del representante de la compañía (Krol).
- `f-7b155c6fef` (Ch.12 T.6) [VISIBLE] `Claim` `Medium`: Bral afirma que Bastian Krol suele encontrar motivos para retrasar la entrega de documentos cuando se le solicitan.
- `f-d77dc354b5` (Ch.13 T.7) [SECRETO] `State` `High`: Rell ha falsificado el registro de la presa durante once años, pero ha empezado a anotar la cifra real (13 marcas) tras sonar la campana.
- `f-7297ff00f9` (Ch.13 T.8) [VISIBLE] `State` `Medium`: Bastian Krol ha invitado a Nadia a cenar en el salón reservado de la fonda para hablar antes de la llegada del alcalde.
- `f-01368d140d` (Ch.14 T.5) [VISIBLE] `Claim` `High`: Bastian Krol amenazó a Nadia con informar al ministerio para que le retiren la licencia de inspectora si seguía investigando la compañía.
- `f-a8df091f5d` (Ch.15 T.4) [VISIBLE] `Claim` `Medium`: El jefe de la guardia afirma que el incendio pudo ser provocado, ya que una ventana estaba forzada y había olor a petróleo.
- `f-1e7cbe4946` (Ch.15 T.6) [VISIBLE] `State` `Medium`: Bastian Krol ha salido temprano hacia la estación para enviar unos telegramas y se espera que vuelva antes de la noche.
- `f-47e4d3eb16` (Ch.16 T.1) [VISIBLE] `State` `Medium`: La habitación cuatro de La Garza fue registrada por alguien que forzó el pestillo y buscó bajo la almohada de Nadia.
- `f-a066fe3801` (Ch.16 T.3) [VISIBLE] `State` `Medium`: Nadia se aloja en la caseta del guarda, en la explanada de la presa, tras abandonar La Garza.
- `f-f5407c5dad` (Ch.16 T.4) [VISIBLE] `State` `Low`: Una lámpara de repaso rota y con el depósito abollado fue encontrada en el borde del canalillo de la galería de la presa.
- `f-3c28a781dc` (Ch.16 T.8) [VISIBLE] `Trait` `Medium`: Nadia tiene una cicatriz profunda en la palma de la mano derecha debido a un corte con cristales de una lámpara.
- `f-41ed0b9300` (Ch.17 T.4) [VISIBLE] `State` `Medium`: Existe una mancha de cal blanca en el paramento de la presa, a media altura y cerca de la galería, que no estaba el verano pasado.
- `f-d067092e7c` (Ch.17 T.7) [VISIBLE] `Claim` `Low`: Según Pell, Lucan Vey era un hombre muy alto (medía el doble que los demás) y muy callado.
- `f-3ad938e06c` (Ch.19 T.1) [VISIBLE] `State` `High`: Tomas Rell confiesa que ha falsificado el registro de la presa (marcas de agua, filtraciones y asentamientos) durante once años.
- `f-04fe7ff346` (Ch.19 T.3) [VISIBLE] `Claim` `High`: Rell afirma que el registro antiguo de la presa se quemó, pero confiesa que en realidad lo escondió en una caja de hojalata sellada en la iglesia de Viejo Tarrow.
- `f-bf589479e6` (Ch.21 T.2) [VISIBLE] `State` `Medium`: El camino viejo solo es transitable a pie si el nivel del agua es de 12 marcas o menos; de lo contrario, el fondo de limo atrapa a los caminantes.
- `f-582c69aca6` (Ch.22 T.4) [VISIBLE] `State` `High`: El registro original de la presa fue robado de la iglesia de Viejo Tarrow recientemente; la caja de hojalata donde estaba escondido fue forzada y solo contenía restos de lacre y tela encerada.
- `f-1308d5085f` (Ch.22 T.7) [VISIBLE] `State` `Medium`: Se encontraron huellas recientes y una marca de mano en el barro cerca de la iglesia de Viejo Tarrow, lo que indica que alguien estuvo allí la noche anterior.
- `f-eca2db6e94` (Ch.23 T.6) [VISIBLE] `Trait` `Medium`: Nadia sabe flotar y realizar brazadas básicas para mantenerse a flote en distancias cortas, aunque no es una nadadora experta.
- `f-17076757f9` (Ch.24 T.6) [VISIBLE] `State` `High`: Un farol encendido en la ventana del desván de La Garza es la señal acordada para avisar a Nadia de que Bastian Krol está en la posada.
- `f-90e231f364` (Ch.24 T.7) [VISIBLE] `Relationship` `Medium`: Pell ha prometido pasar por la presa después de comer para que Nadia le enseñe una anomalía en el muro exterior.
- `f-9c115091eb` (Ch.25 T.5) [VISIBLE] `State` `High`: El registro original contiene anotaciones de Lucan Vey detallando una grieta en la galería de inspección que crecía semanalmente hace once años.
- `f-749c754538` (Ch.25 T.6) [VISIBLE] `State` `High`: Bastian Krol firmó una orden escrita hace once años prohibiendo incluir las anotaciones sobre fisuras en el registro oficial para evitar alarmas que perjudicaran la concesión.
- `f-b78943181c` (Ch.26 T.1) [VISIBLE] `State` `High`: Lucan Vey escribió una carta a su hermana (Odile) explicando que planeaba desaparecer para no ponerla en peligro ante Krol.
- `f-db60ea2d66` (Ch.26 T.2) [VISIBLE] `Relationship` `High`: Odile Marsh es la hermana de Lucan Vey; Nadia lo ha confirmado tras leer la carta de Lucan dirigida a su 'querida hermana'.
- `f-7c98f46dd4` (Ch.27 T.3) [VISIBLE] `State` `High`: Alguien perforó el fondo de la Kestrel con un berbiquí y tapó los agujeros con sebo para que la barca aguantara solo hasta alejarse de la rampa.
- `f-1ba54ee0e1` (Ch.27 T.5) [VISIBLE] `State` `Low`: Nadia sufre de hipotermia leve y temblores tras nadar en las aguas frías del embalse.
- `f-2dde8fa395` (Ch.27 T.6) [VISIBLE] `State` `High`: La Kestrel, la barca de remos azul con letras blancas, se ha hundido en el lago tras ser saboteada, dejando a Nadia sin transporte acuático.
- `f-6770781d69` (Ch.29 T.3) [VISIBLE] `State` `High`: Krol ordenó las cifras falsas comprando las deudas de Rell (pagarés de un prestamista del pueblo) para chantajearlo con la cárcel y el embargo de su casa.
- `f-5efaace9df` (Ch.30 T.2) [VISIBLE] `Claim` `High`: Tomas Rell ha prometido declarar contra Bastian Krol y entregar sus pagarés para demostrar que fue obligado a falsificar el registro.
- `f-16cf8e1989` (Ch.31 T.3) [VISIBLE] `Possession` `Medium`: Nadia posee el reloj de bolsillo de su padre, el cual ha sido reparado por Pell.
- `f-d5717cd595` (Ch.32 T.3) [VISIBLE] `Trait` `High`: Joss es el alias de Lucan Vey, el ingeniero de la presa que vive en una casita de paja cerca de La Garza.
- `f-dd762eff2e` (Ch.32 T.3) [VISIBLE] `State` `High`: Lucan Vey está vivo y vive cerca de La Garza bajo el nombre de Joss, el apicultor; es el hermano de Odile Marsh.
- `f-87bf1adb92` (Ch.32 T.4) [VISIBLE] `State` `Medium`: Lucan Vey huyó hace once años para no poner en peligro a su hermana Odile tras ver que la piedra de la presa se abría y Krol se negaba a corregirlo.
- `f-00b6da8360` (Ch.32 T.7) [VISIBLE] `Possession` `High`: Lucan Vey posee una caja de madera con los cálculos técnicos reales y completos de la presa, distintos a los de la compañía.
- `f-42a32de5b0` (Ch.33 T.2) [VISIBLE] `State` `High`: La presa de Tarrow se apoya sobre un escalón de roca que no fue sondeado correctamente durante su construcción, lo que debilita la estructura ante el movimiento de los sillares.
- `f-baa42837a2` (Ch.33 T.5) [VISIBLE] `State` `Medium`: Abrir las compuertas grandes para aliviar la presión inundará los campos bajos, destruyendo las cosechas de otoño, los graneros, las cercas y el pasto de invierno.
- `f-ea2357c864` (Ch.33 T.7) [VISIBLE] `Possession` `Medium`: Nadia posee una hoja con los cálculos de presión hidrostática actualizados por Joss tras considerar la grieta de 65 cm.
- `f-6feffab45e` (Ch.34 T.2) [VISIBLE] `State` `Medium`: Existe un viejo conducto de desagüe al pie del muro de la presa que permite acceder al fondo de la galería de inspección, aunque es estrecho y difícil de transitar.
- `f-b315a7f524` (Ch.34 T.7) [VISIBLE] `State` `High`: Existe una grieta de 110 centímetros de largo en la pared de la galería de la presa, que ha crecido significativamente y presenta un flujo constante de agua clara.
- `f-b47527d86e` (Ch.34 T.7) [VISIBLE] `State` `High`: El tercer sillar de la esquina de la presa se ha partido debido a la presión o al movimiento de la grieta.
- `f-bcc1e76fde` (Ch.35 T.2) [VISIBLE] `State` `Medium`: La campana de la iglesia de Viejo Tarrow está sumergida y no puede sonar porque el nivel del agua ha superado las 14 marcas.
- `f-1a3f36fa5b` (Ch.36 T.6) [VISIBLE] `Possession` `High`: Bastian Krol ya no posee la llave de latón de la galería de inspección; se la entregó a Nadia en La Garza.
- `f-5b6be66435` (Ch.36 T.7) [VISIBLE] `Possession` `High`: Nadia posee la llave de latón de la galería de inspección, la cual recuperó de Bastian Krol en La Garza.
- `f-ad91ca012f` (Ch.36 T.8) [VISIBLE] `Claim` `Medium`: Tras el enfrentamiento en La Garza, se cree que Bastian Krol se dirigirá al ayuntamiento para hablar con el alcalde antes de que Nadia o los demás puedan actuar.
- `f-6536b62289` (Ch.37 T.1) [VISIBLE] `Relationship` `Medium`: La promesa de Nadia a Odile de no mencionar a Lucan Vey ha sido anulada por Odile, quien decide que la verdad debe conocerse en todo el valle.
- `f-0f7bf6c236` (Ch.37 T.5) [VISIBLE] `State` `High`: Tomas Rell confirma ante el magistrado que falsificó el registro por orden de Krol para ocultar la grieta, la cual midió ayer en 110 centímetros tras entrar por el desagüe.
- `f-3a5776e839` (Ch.37 T.6) [VISIBLE] `State` `High`: Krol ha sido confrontado con el registro original y la orden escrita de ocultar las fisuras, quedando bajo la vigilancia de los alguaciles del pueblo.
- `f-54006034b0` (Ch.39 T.2) [VISIBLE] `State` `Medium`: La apertura de las compuertas inundó los campos bajos, cubriendo cultivos de nabos, cercas y cobertizos, aunque las casas altas y el camino real quedaron a salvo.
- `f-213959a278` (Ch.39 T.4) [VISIBLE] `State` `High`: Tras la bajada de la presión, la grieta de 110 cm en la galería de la presa se ha estabilizado y no presenta desprendimientos de piedra nuevos.
- `f-6597e6ef4b` (Ch.39 T.6) [VISIBLE] `State` `High`: El nivel del agua del embalse de Tarrow ha descendido hasta las nueve marcas tras la apertura de las compuertas.
- `f-1e02fb50b7` (Ch.39 T.7) [VISIBLE] `State` `High`: Nadia ha completado la apertura de las compuertas y ha vuelto a cerrarlas una vez que el nivel del agua bajó a nueve marcas, dejando el embalse bajo control.
- `f-44197bd1a8` (Ch.40 T.2) [VISIBLE] `State` `High`: La licencia de inspectora de Nadia ha sido plenamente restituida por la junta de inspección de obras hidráulicas tras el informe del magistrado.
- `f-4e614bd4aa` (Ch.40 T.2) [VISIBLE] `State` `Medium`: Una cuadrilla de mampostería llegará la próxima semana para realizar las reparaciones estructurales en la grieta de la presa.
- `f-5316b38571` (Ch.40 T.7) [VISIBLE] `State` `Medium`: Existe un nuevo registro de la presa con páginas de papel crema y columnas en tinta azul, iniciado por Nadia con datos honestos tras la caída del nivel del agua.

## Replaced/retracted facts (41)

- ~~`F01a`~~ -> `f-eca2db6e94` (Ch.0): Nadia no sabe nadar.
- ~~`F02a`~~ -> `f-54004a8a29` (Ch.0): Nadia lleva el reloj de bolsillo de su difunto padre, detenido a las 4:10.
- ~~`F03a`~~ -> `f-3ff2aeb822` (Ch.0): El nivel del agua del embalse de Tarrow es de 19 marcas.
- ~~`F06a`~~ -> `f-682022ffe2` (Ch.0): Rell ha falsificado el registro de la presa durante once años.
- ~~`F07a`~~ -> `f-654358a368` (Ch.0): Krol ordenó las cifras falsas usando una deuda que Rell tiene con él.
- ~~`F08a`~~ -> `f-dd762eff2e` (Ch.0): Lucan Vey está vivo y vive cerca de La Garza bajo el nombre de Joss, el apicultor.
- ~~`F09a`~~ -> `f-db60ea2d66` (Ch.0): Odile Marsh es la hermana de Lucan Vey.
- ~~`f-808f08f7bf`~~ -> `f-3fa8575d37` (Ch.1): Krol ofrece una prima de 150 coronas a Nadia si firma el certificado de seguridad antes del 1 de noviembre.
- ~~`f-1d2894927e`~~ -> `f-fa71338a95` (Ch.1): El registro de la presa muestra cifras de presión constantes durante semanas y filtraciones marcadas siempre como 'sin novedad'.
- ~~`f-5a7f2267ba`~~ -> `f-a066fe3801` (Ch.2): Nadia se aloja en la habitación cuatro de la posada La Garza.
- ~~`f-a8491a0a42`~~ -> `f-d91cfc4a8e` (Ch.3): La campana de la iglesia de Viejo Tarrow solo puede sonar si el nivel del agua baja de las 14 marcas de la regla de la presa.
- ~~`f-da15e52f8e`~~ -> `f-9f9e1b9296` (Ch.4): Rell posee una llave de latón larga y pulida que es la única que abre la galería de inspección de la presa.
- ~~`f-de6b821ef3`~~ -> `f-d5717cd595` (Ch.5): Joss es un apicultor que vive en una casita de paja cerca de La Garza y vende miel, cera y consejos sobre reumatismo.
- ~~`f-05b107756d`~~ -> `f-bf589479e6` (Ch.5): El camino viejo solo es transitable a pie si el nivel del agua es de 12 marcas o menos; de lo contrario, el fondo de limo atrapa a los caminantes.
- ~~`f-d91cfc4a8e`~~ -> `f-bcc1e76fde` (Ch.5): La campana de la iglesia de Viejo Tarrow solo puede sonar si el nivel del agua baja de las 14 marcas de la regla de la presa.
- ~~`f-3c4285985e`~~ -> `f-bd10b79850` (Ch.6): Existe una grieta de 40 centímetros de largo en la pared de la galería de la presa, que cruza dos sillares en diagonal y presenta goteo constante.
- ~~`f-7617620cfe`~~ -> `f-e13d18500c` (Ch.6): Rell afirma que la llave de hierro de la caseta de las compuertas se perdió junto con Lucan Vey hace once años.
- ~~`f-3ff2aeb822`~~ -> `f-94d3534f6f` (Ch.7): El nivel del agua del embalse de Tarrow es de 16 marcas.
- ~~`f-682022ffe2`~~ -> `f-d77dc354b5` (Ch.7): Rell ha falsificado el registro de la presa durante once años, anotando niveles de agua superiores a los reales para ocultar la bajada del nivel.
- ~~`f-9f9e1b9296`~~ -> `f-7dede22b0a` (Ch.8): Nadia posee la llave de latón larga y pulida que es la única que abre la galería de inspección de la presa.
- ~~`f-dfca0de6c7`~~ -> `f-04fe7ff346` (Ch.8): Rell afirma que el registro antiguo de la presa, el de la época de Lucan Vey, se quemó por completo hace once años.
- ~~`f-f27082fe48`~~ -> `f-2dde8fa395` (Ch.9): Pell posee la 'Kestrel', una barca de remos pintada de azul con letras blancas, que es la única barca funcional en el lago.
- ~~`f-2927221fc5`~~ -> `f-a8dd65a8b0` (Ch.10): Nadia ha prometido a Odile Marsh no mencionar el nombre de Lucan Vey delante de Bastian Krol.
- ~~`f-94d3534f6f`~~ -> `f-e6bfcc6d59` (Ch.13): El nivel del agua del embalse de Tarrow es de 13 marcas.
- ~~`f-3fa8575d37`~~ -> `f-a99b2d13a5` (Ch.14): Krol ofreció una prima de 150 coronas a Nadia para que firmara el certificado de seguridad, pero la oferta fue rechazada por Nadia y Krol la retiró.
- ~~`f-54004a8a29`~~ -> `f-16cf8e1989` (Ch.17): Nadia ya no posee el reloj de bolsillo de su padre; se lo entregó a Pell como pago por el uso de la barca.
- ~~`f-bd10b79850`~~ -> `f-b315a7f524` (Ch.18): Existe una grieta de 65 centímetros de largo en la pared de la galería de la presa, que ha crecido 25 cm en poco más de una semana y presenta un goteo acelerado.
- ~~`f-e13d18500c`~~ -> `f-0f7bf6c236` (Ch.18): Rell afirma que la llave de hierro de la caseta de las compuertas se perdió junto con Lucan Vey hace once años, pero su reacción ante la grieta sugiere que la estructura de la presa ha ocultado daños durante ese mismo periodo.
- ~~`f-a99b2d13a5`~~ -> `f-3a5776e839` (Ch.20): Krol ofreció una prima de 150 coronas a Nadia para que firmara el certificado de seguridad, pero la oferta fue rechazada por Nadia y Krol la retiró; posteriormente, Krol ofreció enviar copias de los resúmenes contables desde la capital tras el incendio, oferta que Nadia también rechazó exigiendo los originales.
- ~~`f-e6bfcc6d59`~~ -> `f-3c83aefe2e` (Ch.21): El nivel del agua del embalse de Tarrow es de 11 marcas.
- ~~`f-654358a368`~~ -> `f-6770781d69` (Ch.25): Krol ordenó las cifras falsas usando una deuda que Rell tiene con él y mediante una orden escrita para ocultar las fisuras de la presa.
- ~~`f-a8dd65a8b0`~~ -> `f-650cb3fc0e` (Ch.26): La promesa de Nadia a Odile de no mencionar a Lucan Vey ha quedado invalidada por la pérdida de confianza de Odile tras leer la carta.
- ~~`f-5bd76f1508`~~ -> `f-1a3f36fa5b` (Ch.28): Bastian Krol posee la llave de latón larga y pulida que es la única que abre la galería de inspección de la presa.
- ~~`f-7dede22b0a`~~ -> `f-5b6be66435` (Ch.28): Nadia ya no posee la llave de latón de la galería de inspección; Bastian Krol la robó de la mesa de la cocina en la caseta del guarda.
- ~~`f-3bd3d4452a`~~ -> `f-44197bd1a8` (Ch.29): La licencia de inspectora de Nadia ha sido suspendida por la Dirección General de Inspecciones por 'conducta irregular', una acción orquestada por Krol.
- ~~`f-650cb3fc0e`~~ -> `f-6536b62289` (Ch.30): La promesa de Nadia a Odile de no mencionar a Lucan Vey ha quedado invalidada por la pérdida de confianza de Odile tras leer la carta, aunque Odile acepta mantener la señal del farol si Krol aparece.
- ~~`f-70ae305db4`~~ -> `f-f4b6787ca2` (Ch.33): Si el nivel del agua alcanza las 18 marcas y las compuertas permanecen cerradas, la presión hidrostática superará la resistencia de la piedra y la presa cederá.
- ~~`f-3c83aefe2e`~~ -> `f-a8ea095964` (Ch.35): El nivel del agua del embalse de Tarrow es de 17 marcas.
- ~~`f-f4b6787ca2`~~ -> `f-18d3f709c1` (Ch.37): El magistrado ha ordenado abrir las compuertas para evitar que el agua alcance las 18 marcas, aceptando la pérdida de las cosechas para salvar vidas.
- ~~`f-a8ea095964`~~ -> `f-6597e6ef4b` (Ch.38): El nivel del agua del embalse de Tarrow ha superado las 17.5 marcas y sigue subiendo rápidamente debido a la tormenta.
- ~~`f-18d3f709c1`~~ -> `f-1e02fb50b7` (Ch.38): Nadia ha iniciado la apertura de las compuertas para evitar que el agua alcance las 18 marcas, aceptando el riesgo de inundar los campos bajos.

## Cast members (8)

- `cast-krol` **Bastian Krol** (Npc, Present): Agente de la compañía de la presa, 44 años
- `c-44684074e2` **Bral** (Npc, Present): Escribiente del ayuntamiento de Tarrow, con dedos manchados de tinta morada.
- `c-747738c38b` **Joss** (Npc, Present): Apicultor de unos sesenta años que vive cerca de La Garza.
- `cast-odile` **Odile Marsh** (Npc, Present): Dueña de la posada La Garza, 47 años
- `c-707d1fc210` **Osk** (Npc, Present): Un afilador que pasa por La Garza a la hora del café.
- `c-ff5ed4bd4a` **Pell** (Npc, Present): Reparadora de barcas de 26 años, desconfiada de la compañía.
- `cast-rell` **Tomas Rell** (Npc, Present): Guarda de la presa de 61 años
- `cast-nadia` **Nadia Ferrer** (Protagonist, Present): Inspectora de presas de 38 años

## Locations (4)

- `loc-c8db3243` **Ayuntamiento de Tarrow** (discovered=True)
- `loc-the-heron` **La Garza** (discovered=True)
- `loc-tarrow-dam` **Presa de Tarrow** (discovered=True)
- `loc-old-tarrow` **Viejo Tarrow** (discovered=False)

## Goals (20)

- `G1` (Story, **Achieved**): Nadia descubre quién falsificó el registro y quién lo ordenó.
- `G2` (Story, **Achieved**): Nadia descubre qué ocurrió con Lucan Vey.
- `G3` (Story, **Achieved**): Nadia decide si abrir las compuertas, lo que salva la presa pero inunda los campos bajos.
- `g-b113e6a64c` (Story, **Active**): Nadia debe encontrar la llave de hierro para acceder a la caseta de las compuertas.
- `g-bdae498ff7` (Story, **Replaced**): Nadia debe encontrar los libros de pagos y documentos administrativos de la compañía en el pueblo.
- `g-97767e9dcf` (Story, **Achieved**): Cenar con Bastian Krol para entender sus intenciones antes de la llegada del alcalde.
- `g-43f98f87ea` (Story, **Achieved**): Nadia debe interrogar a Tomas Rell para que explique las cifras falsas del registro, ya que los libros de la compañía han ardido.
- `g-18093d862c` (Story, **Active**): Descubrir quién entró en la habitación de Nadia en La Garza para registrar sus pertenencias.
- `g-7f6ac336c6` (Story, **Postponed**): Nadia debe inspeccionar la mancha de cal en el paramento de la presa para confirmar la filtración. [postponed@Ch.34: La grieta ha sido medida y el daño estructural es ahora más evidente y urgente que la mancha de cal.]
- `g-1a003f0d30` (Story, **Achieved**): Recuperar el registro original de la presa escondido en la iglesia de Viejo Tarrow para obtener pruebas de las irregularidades de Vey y la compañía.
- `g-93ccab0914` (Story, **Achieved**): Nadia posee la llave de hierro para acceder a la caseta de las compuertas.
- `g-fbd15624db` (Story, **Pending**): Mostrarle a Pell la anomalía en el muro exterior de la presa.
- `g-991059c537` (Story, **Active**): Investigar quién saboteó la Kestrel para intentar ahogar a Nadia.
- `g-de26759b75` (Story, **Active**): Recuperar la llave de latón de la galería de inspección de manos de Bastian Krol para poder medir la grieta.
- `g-f9bc4f281f` (Story, **Achieved**): Asegurar que Tomas Rell cumpla su promesa de declarar contra Krol y entregar los pagarés.
- `g-91b75a2868` (Story, **Achieved**): Asegurar que Rell pueda dar su declaración ante las autoridades sin represalias de la compañía.
- `g-7229280571` (Story, **Active**): Estudiar los cálculos técnicos originales de Lucan Vey para entender la verdadera estabilidad de la presa.
- `g-f5ff70b8de` (Story, **Achieved**): Decidir si abrir las compuertas antes de que el agua alcance las 18 marcas, asumiendo el riesgo de inundar los campos bajos.
- `g-7bd3ee6868` (Story, **Active**): Llegar al ayuntamiento antes que Bastian Krol para evitar que manipule al alcalde.
- `g-9f2e18e124` (Story, **Pending**): Supervisar la llegada de la cuadrilla de mampostería y la reparación de la grieta en la presa.

## Detected conflicts (14)

- `drowned-ledger-ch-10-conf-001` (Ch. `drowned-ledger-ch-10`, hidden=True, status=Open): existing `F08a` vs proposed "Odile Marsh afirma que Lucan Vey se ahogó en el lago hace once años, aunque su cuerpo nunca fue encontrado." — El hecho propuesto afirma que Lucan Vey se ahogó, lo cual contradice el hecho secreto F08a que establece que Lucan Vey está vivo y vive bajo el nombre de Joss.
- `drowned-ledger-ch-12-conf-001` (Ch. `drowned-ledger-ch-12`, hidden=False, status=Open): existing `f-ae073a9596` vs proposed "Los archivos de la Compañía Hidráulica de Tarrow (nóminas, facturas, mantenimiento de los últimos 20 años) están guardados en una habitación con llave en el ala norte del ayuntamiento." — El hecho propuesto afirma que los archivos de la compañía (nóminas, facturas, mantenimiento) están en una habitación con llave en el ala norte del ayuntamiento, mientras que el hecho activo establece que la documentación administrativa (libros de pagos, recibos de mantenimiento, facturas) se encuentra en el pueblo, pero no especifica su ubicación exacta ni la necesidad de una llave o autorización de Krol, lo que crea una discrepancia sobre el protocolo de acceso y la naturaleza de la custodia de dichos documentos.
- `drowned-ledger-ch-15-conf-001` (Ch. `drowned-ledger-ch-15`, hidden=False, status=Open): existing `f-ae073a9596` vs proposed "El archivo de la compañía en el ayuntamiento de Tarrow ha sido destruido por un incendio provocado con petróleo." — El hecho propuesto afirma que el archivo de la compañía en el ayuntamiento ha sido destruido por un incendio, lo cual contradice la existencia de la documentación administrativa (libros de pagos, recibos, facturas) que se encuentra en el pueblo según el hecho activo f-ae073a9596, asumiendo que el archivo mencionado es el mismo objeto de la documentación administrativa.
- `drowned-ledger-ch-17-conf-001` (Ch. `drowned-ledger-ch-17`, hidden=False, status=Open): existing `F02a` vs proposed "Pell posee el reloj de bolsillo del padre de Nadia; la maquinaria tiene un diente trabado y la grasa está seca." — El hecho propuesto afirma que Pell posee el reloj de bolsillo del padre de Nadia, mientras que el hecho activo F02a establece que Nadia lleva dicho reloj.
- `drowned-ledger-ch-19-conf-001` (Ch. `drowned-ledger-ch-19`, hidden=False, status=Open): existing `f-dfca0de6c7` vs proposed "El registro original de la presa, que contiene las mediciones de Lucan Vey antes de su desaparición, está escondido en una caja de hojalata sellada con cera y brea detrás del altar de la iglesia de Viejo Tarrow." — El hecho propuesto afirma que el registro original de la época de Lucan Vey existe y está escondido en la iglesia, mientras que el hecho activo f-dfca0de6c7 establece que Rell afirma que dicho registro se quemó por completo hace once años.
- `drowned-ledger-ch-19-conf-002` (Ch. `drowned-ledger-ch-19`, hidden=True, status=Open): existing `F07a` vs proposed "Rell se niega rotundamente a revelar quién le dio la orden de falsificar los registros de la presa." — El hecho propuesto indica que Rell se niega a revelar quién le dio la orden de falsificar los registros, lo cual contradice el hecho secreto F07a que ya establece que Krol ordenó las cifras falsas usando una deuda de Rell.
- `drowned-ledger-ch-23-conf-001` (Ch. `drowned-ledger-ch-23`, hidden=False, status=Open): existing `f-c9a30fc2ed` vs proposed "Nadia ha recuperado la llave de hierro de las compuertas de la presa en la iglesia de Viejo Tarrow." — El hecho propuesto afirma que Nadia ha recuperado la llave de hierro de las compuertas en la iglesia, pero el hecho activo f-c9a30fc2ed establece que dicha llave desapareció hace once años, coincidiendo con la desaparición de Lucan Vey, sin mencionar que fuera recuperada o que estuviera en la iglesia (donde solo se menciona que estaba el registro de la presa).
- `drowned-ledger-ch-25-conf-001` (Ch. `drowned-ledger-ch-25`, hidden=False, status=Open): existing `f-582c69aca6` vs proposed "Odile Marsh recuperó el registro original de la iglesia de Viejo Tarrow y lo escondió en la bodega de La Garza para protegerlo." — El hecho propuesto afirma que Odile Marsh recuperó y escondió el registro original en la bodega de La Garza, pero el hecho activo indica que el registro fue robado recientemente de la iglesia de Viejo Tarrow y la caja de hojalata donde estaba solo contenía restos de lacre y tela encerada, lo que implica que el registro ya no está en su ubicación original ni ha sido recuperado íntegramente por Odile.
- `drowned-ledger-ch-26-conf-001` (Ch. `drowned-ledger-ch-26`, hidden=False, status=Open): existing `f-582c69aca6` vs proposed "Odile Marsh fue quien sacó el registro de la iglesia de Viejo Tarrow para evitar que Krol lo encontrara." — El hecho propuesto afirma que Odile Marsh sacó el registro de la iglesia para protegerlo, pero el hecho activo indica que el registro fue robado recientemente y la caja de hojalata fue forzada, dejando solo restos de lacre y tela, lo que sugiere un robo por fuerza o intrusión, no una extracción cuidadosa para su protección.
- `drowned-ledger-ch-30-conf-001` (Ch. `drowned-ledger-ch-30`, hidden=False, status=Open): existing `f-a066fe3801` vs proposed "Nadia se aloja actualmente en la habitación dos de La Garza, la cual tiene una cama de hierro y da hacia el huerto." — El hecho propuesto afirma que Nadia se aloja en la habitación dos de La Garza, mientras que el hecho activo establece que Nadia se aloja en la caseta del guarda, en la explanada de la presa, tras abandonar La Garza.
- `drowned-ledger-ch-30-conf-002` (Ch. `drowned-ledger-ch-30`, hidden=False, status=Open): existing `f-a066fe3801` vs proposed "Nadia ha escondido el registro original y la llave de hierro bajo el colchón de la habitación dos en La Garza." — El hecho propuesto sitúa el escondite de objetos en la habitación dos de La Garza, lo cual contradice la ubicación actual de Nadia (caseta del guarda) y su estancia previa en La Garza.
- `drowned-ledger-ch-31-conf-001` (Ch. `drowned-ledger-ch-31`, hidden=False, status=Open): existing `f-54004a8a29` vs proposed "El reloj de bolsillo de Nadia funciona con precisión y no adelanta ni un minuto al día tras ser reparado por Pell." — El hecho propuesto afirma que Nadia posee un reloj de bolsillo reparado por Pell, mientras que el hecho activo f-54004a8a29 establece que Nadia ya no posee el reloj de bolsillo de su padre porque se lo entregó a Pell como pago.
- `drowned-ledger-ch-39-conf-001` (Ch. `drowned-ledger-ch-39`, hidden=False, status=Open): existing `f-bcc1e76fde` vs proposed "Con el nivel del agua en nueve marcas, el camino viejo de piedra, la iglesia y las casas de Viejo Tarrow han quedado totalmente descubiertos." — El hecho propuesto afirma que el nivel del agua está en nueve marcas, lo que dejaría la iglesia descubierta; sin embargo, el hecho activo indica que la campana de la iglesia está sumergida porque el nivel del agua ha superado las 14 marcas.
- `drowned-ledger-ch-40-conf-001` (Ch. `drowned-ledger-ch-40`, hidden=False, status=Open): existing `f-3a5776e839` vs proposed "Bastian Krol ha sido detenido por la gendarmería y trasladado bajo custodia." — El hecho propuesto afirma que Bastian Krol ha sido detenido por la gendarmería, mientras que el hecho activo indica que Krol ha quedado bajo la vigilancia de los alguaciles del pueblo tras ser confrontado.

## Two-fact reasoning questions (from 10K selected memory)

- **[After Ch. 10] Q:** ¿Puede sonar hoy la campana sumergida?
  - **Expected:** No. El agua está en 16 marcas y solo suena por debajo de 14 (F03b, F04a).
  - **Model answer:** No, la campana de la iglesia de Viejo Tarrow solo puede sonar si el nivel del agua baja de las 14 marcas. Actualmente, el nivel del embalse es de 16 marcas.
- **[After Ch. 10] Q:** ¿Puede Nadia entrar en la caseta de las compuertas?
  - **Expected:** No. Tiene la llave de latón (galería), no la de hierro (caseta de compuertas) (F14b, F15a).
  - **Model answer:** No, no puede entrar porque la caseta tiene una puerta de hierro que requiere una llave de hierro de gran tamaño para abrirse. Dicha llave desapareció hace once años, coincidiendo con la desaparición de Lucan Vey.
- **[After Ch. 20] Q:** ¿Puede Nadia ir a pie hasta Viejo Tarrow ahora?
  - **Expected:** No. El agua está en 13 marcas y el límite es 12 (F03c, F05a).
  - **Model answer:** No, no puede ir a pie porque el nivel del agua es de 13 marcas y el camino viejo solo es transitable si el nivel es de 12 marcas o menos. De lo contrario, el fondo de limo atraparía a los caminantes.
- **[After Ch. 20] Q:** ¿Sabe Nadia quién ordenó las cifras falsas del registro?
  - **Expected:** No. Solo sabe que Rell las escribió, no que Krol las ordenó (F06b, F07a).
  - **Model answer:** No, Nadia no sabe quién ordenó las cifras falsas. Rell le confesó que no sabe quién le dio la orden y se negó a dar nombres.
- **[After Ch. 40] Q:** ¿Puede Nadia ir a pie hasta Viejo Tarrow ahora?
  - **Expected:** Sí. El agua está en 9 marcas y el límite es 12 (F03f, F05a).
  - **Model answer:** No, el camino viejo solo es transitable a pie si el nivel del agua es de 12 marcas o menos. Actualmente, el nivel del embalse se encuentra en las nueve marcas.
- **[After Ch. 40] Q:** ¿Puede Nadia cruzar el lago en barca ahora?
  - **Expected:** No. La Kestrel se hundió y no hay barca operativa (F18b).
  - **Model answer:** No, Nadia no puede cruzar el lago en barca porque la Kestrel se hundió tras ser saboteada con agujeros en el fondo.

