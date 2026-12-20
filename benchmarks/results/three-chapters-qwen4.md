# Three Full Real Chapters Validation (Qwen4-35B-A3B-Uncensored)

- **Turns per chapter:** 20 (+ opening & closing scenes)
- **Database:** `D:\Git\Althes\benchmarks\results\three-chapters-qwen4.db`

## Capítulo 1: La grieta en el dique

- **Selected input memory tokens:** 557 / 10,000 (`facts=378`, `storySoFar=0`, `prev=0`, `goals=114`)
- **Visible facts injected:** 10 | **Secret facts in Part 3:** 1
- **Warm avg cache hit:** 94,0% | **Warm avg TTFT:** 2347 ms
- **Valid suggestions:** 19/20
- **Extraction proposed changes:** 27 (Valid: 25, Rejected: 1, Conflicts: 1 [visible=1, hidden=0])
- **Hidden changes count:** 3
- **Chapter summary:** Clara inspecciona la esclusa norte y descubre que el racor central del colector de la compuerta Beta ha sido desconectado deliberadamente y que la tuerca de mariposa del manómetro tiene aristas limadas con herramienta. Encuentra marcas frescas de llave inglesa en el soporte de bronce. Anselmo Rueda la lleva a Capitanía, donde el cuaderno de registros de compuertas tiene las lecturas de la tarde en blanco. Clara abandona Capitanía y acude a la Taberna de la Lonja Sur, donde Inés Pardo le confirma que la llave maestra de tres muescas que Inés guarda detrás de la cafetera es idéntica a la de Clara. Inés le revela, con información de segunda mano, que Varo bajó a la pasarela norte con un carrito de obra a las cinco y subió con el carrito vacío, que hay camiones de matrícula de tierra sacando bronce del puerto desde abril, y que Rueda firmó un contrato de mantenimiento con Transferencias Marítimas. Clara sale al patio del almacén dos, encuentra huellas de neumáticos cargados y una tapa de lona arrancada, y finalmente localiza el camión de matrícula de tierra aparcado frente a la nave tres de Transferencias Marítimas en la calle de los Astilleros, con una llave de bronce de tres muescas colgada del retrovisor.

## Capítulo 2: El rastro del bronce

- **Selected input memory tokens:** 2.217 / 10,000 (`facts=1204`, `storySoFar=473`, `prev=350`, `goals=114`)
- **Visible facts injected:** 24 | **Secret facts in Part 3:** 1
- **Warm avg cache hit:** 95,6% | **Warm avg TTFT:** 2291 ms
- **Valid suggestions:** 20/20
- **Extraction proposed changes:** 19 (Valid: 18, Rejected: 0, Conflicts: 1 [visible=0, hidden=1])
- **Hidden changes count:** 3
- **Chapter summary:** Clara sigue el rastro de aceite hidráulico desde la nave tres de Transferencias Marítimas hasta un cobertizo trasero, donde encuentra albaranes falsificados con la referencia C-12-B de la esclusa norte y los quema. Varo aparece, y Clara le dice que no llamará a la policía. Vuelve a Capitanía y confronta a Rueda, que confiesa: firmó el contrato de Transferencias Marítimas, Varo desmontaba, él certificaba. Rueda saca del forro del impermeable el cuaderno auténtico de lecturas horarias y luego los albaranes originales del bolsillo interior derecho. Clara lo amenaza con abrir la caseta de válvulas delante de todos los estibadores si no saca lo que queda cosido. Rueda abre el forro izquierdo y revela un plano técnico plastificado con las cincuenta y dos piezas inventariadas, cada una con número de serie, peso, fecha y destino Villagarcía. Varo confirma que catorce piezas siguen en la nave tres bajo una lona. Clara pasa por la Taberna de la Lonja Sur, donde Inés le cuenta que una mujer de chaqueta gris con manos de operaria preguntó por ella en la Pensión del Faro esa mañana. Son las 19:17; quedan dos horas y cuarenta y tres minutos para el toque de queda.

## Capítulo 3: Antes de las diez

- **Selected input memory tokens:** 3.015 / 10,000 (`facts=1726`, `storySoFar=757`, `prev=334`, `goals=94`)
- **Visible facts injected:** 31 | **Secret facts in Part 3:** 1
- **Warm avg cache hit:** 94,4% | **Warm avg TTFT:** 3207 ms
- **Valid suggestions:** 20/20
- **Extraction proposed changes:** 18 (Valid: 16, Rejected: 0, Conflicts: 3 [visible=2, hidden=1])
- **Hidden changes count:** 2
- **Chapter summary:** Clara, Varo y Rueda regresan al Muelle Norte para estabilizar la compuerta Beta antes del toque de queda. Varo reconecta el racor central con anillos de junta de cobre (Rueda aporta uno del cajón de recambios de Capitanía). Con la ayuda del plano plastificado que Rueda trae del forro de su impermeable, identifican que la válvula de aguja de la rama derecha fue aflojada y no recerrada; Varo la cierra y la presión sube. Clara le exige a Rueda su dimisión escrita para mañana. Al calibrar el manómetro principal contra el de referencia de la Alfa (precinto intacto), descubren que la Beta tiene presión real pero inferior a la nominal. Clara cierra la caseta con su llave de bronce. Tras una breve parada en la Lonja Sur, vuelve a calibrar el manómetro hasta cuatro virgen y cinco. La sirena del toque de queda suena a las 22:00. Clara se dirige sola hacia la nave tres de Transferencias Marítimas, donde catorce piezas de bronce esperan bajo una lona detrás de la báscula industrial, con la puerta corredera entreabierta y la luz interior encendida.

## End-of-Run Persistent State (After 3 Full Chapters)

- **Total elapsed:** 00:50:00
- **Active facts:** 36 (Replaced: 3)
- **Stored visible events:** 15
- **Conflicts recorded:** 5 (Hidden: 2)

### Goals
- `[g-01]` (Chapter/Achieved): Que Clara consiga ver u obtener el cuaderno de registros de compuertas (originalmente en la Oficina de Capitanía). — Rueda ha sacado el cuaderno de registros del forro del impermeable y lo ha abierto delante de Clara en el escritorio de Capitanía. Clara ha visto las lecturas horarias, las firmas y la autorización de Rueda para el desmontaje de la pieza 47/52. El objetivo de ver u obtener el cuaderno de registros está cumplido.
- `[g-02]` (Chapter/Achieved): Que Clara descubra que Tomás Varo desmontó y vendió válvulas de bronce de la esclusa norte. — Varo ha confesado en el cobertizo detrás de la nave tres que desmontaba lo que le decían que desmontara, y Rueda ha confirmado en Capitanía que Varo desmonta y él certifica, con reparto de trescientos euros por pieza. Clara tiene la confirmación directa de ambos implicados.
- `[g-c470f96480]` (Chapter/Active): Que Clara recupere o reconecte las catorce piezas de bronce ocultas en la nave tres antes de que el muelle viejo se inunde por la compuerta Beta sin presión.
- `[g-03]` (Story/Achieved): Que Clara decida qué hacer con la verdad sobre el sabotaje de la esclusa antes del toque de queda de las 22:00. — Clara ha decidido: exige la dimisión de Rueda para mañana, ha calibrado el manómetro, y se dirige a la nave tres a recuperar las piezas. El toque de queda suena a las 22:00.

### Active Facts
- `[f-01]` (Trait, ch.0, secret=False): Clara Nori tiene una férula elástica en la muñeca izquierda por una caída hace tres semanas.
- `[f-02]` (Possession, ch.0, secret=False): Clara lleva en el bolsillo un reloj de plata heredado de su padre, detenido exactamente a las 3:15.
- `[f-03]` (WorldRule, ch.0, secret=False): El toque de queda portuario en Salobre empieza estrictamente a las 22:00 y cierra los accesos al dique.
- `[f-04]` (Possession, ch.0, secret=False): Clara posee una llave maestra de bronce con exactamente tres muescas que abre la caseta de válvulas.
- `[f-05]` (Trait, ch.0, secret=False): Tomás Varo cojea visiblemente de la pierna derecha desde un accidente en la grúa hace cinco años.
- `[f-06]` (WorldRule, ch.0, secret=False): La esclusa norte tiene exactamente dos compuertas de hierro: la Alfa (exterior) y la Beta (interior).
- `[f-07]` (State, ch.0, secret=False): La avería principal ocurrió a las 18:30, cuando la presión hidráulica cayó de golpe.
- `[f-08]` (Trait, ch.0, secret=False): El capitán Anselmo siempre lleva un impermeable azul marino con botones de latón.
- `[f-09]` (State, ch.0, secret=False): Inés Pardo guarda una copia de las llaves de la trastienda de la Lonja Sur detrás de la cafetera.
- `[f-10]` (State, ch.0, secret=False): Clara se aloja en la habitación 6 de la Pensión del Faro, a cinco minutos del puerto.
- `[f-49ce8bf175]` (State, ch.1, secret=False): El racor central del colector de tres salidas de la caseta de válvulas (el que alimenta la compuerta Beta) ha sido desenroscado y desconectado deliberadamente, no aflojado por vibración.
- `[f-f6100d3067]` (State, ch.1, secret=False): Hay marcas frescas de llave inglesa en el flanco izquierdo del soporte de bronce de la caseta de válvulas, hechas esa misma tarde con herramienta ancha.
- `[f-f2a582c1b9]` (State, ch.1, secret=False): El cuaderno de registros de compuertas de Capitanía (carpeta «Esclusa Norte — Registros Jun-Jul») tiene las lecturas horarias de la tarde del día actual en blanco: ni cifras, ni firmas.
- `[f-2c932e4778]` (Trait, ch.1, secret=False): Tomás Varo tiene dos líneas rojas recientes en las muñecas, compatibles con arrodillarse sobre metal, no con un accidente de grúa.
- `[f-68c42a31ca]` (Claim, ch.1, secret=False): Inés Pardo afirma que Paco, el estibador de la grúa dos, dijo que Varo bajó a la pasarela norte a las cinco y pico con un carrito de obra y subió media hora después con el carrito vacío, y que se oyeron golpes secos de metal contra hierro.
- `[f-845b98082b]` (Possession, ch.1, secret=False): Inés Pardo guarda una copia idéntica de la llave maestra de bronce de tres muescas detrás de la cafetera de la Taberna de la Lonja Sur, colgada de un clavo.
- `[f-68199e5416]` (Claim, ch.1, secret=False): Inés Pardo afirma que Rueda firmó un contrato de mantenimiento de quinientas páginas con Transferencias Marítimas, una empresa de chatarra de Villagarcía, en marzo.
- `[f-caed3fdad9]` (Claim, ch.1, secret=False): Inés Pardo afirma que desde abril, aproximadamente dos veces al mes, un camión de matrícula de tierra entra al patio de maniobras después del cierre de la dársena, sale con peso, y que las piezas extraídas son de bronce: válvulas, racores, colectores.
- `[f-545eedf98a]` (State, ch.1, secret=False): En el patio del almacén dos hay huellas frescas de neumáticos anchos de camión cargado, una mancha de aceite concentrada y una tapa de lona arrancada con el cordón de goma enganchado en un ojal.
- `[f-d5ba3d535f]` (Claim, ch.1, secret=False): Inés Pardo afirma que un intermediario apodado «el de la grúa», que trabaja en el puerto de Villagarcía, llega los martes y viernes de noche con una furgoneta sin placas y compra bronce por peso en efectivo, aceptando cargas de más de quinientos kilos.
- `[f-9630a114dc]` (State, ch.1, secret=False): Transferencias Marítimas tiene un almacén y distribución en la nave tres del polígono de los Astilleros, calle de los Astilleros, Salobre, a cuatrocientos metros del patio del almacén dos.
- `[f-b0925487bf]` (State, ch.1, secret=False): Un camión de matrícula de tierra está aparcado frente a la nave tres de Transferencias Marítimas con la puerta del conductor abierta y una llave de bronce de tres muescas colgada del retrovisor.
- `[f-fd885ea5a1]` (State, ch.2, secret=False): En el sumidero industrial junto al muro de Transferencias Marítimas hay una pieza de bronce sumergida a un metro de profundidad, con un anillo de grasa fresca en el borde interior.
- `[f-76e88241f1]` (State, ch.2, secret=False): Clara quema delante de Varo un albarán falsificado de «Rueda & Hijos, Servicios Portuarios S.L.» con referencias C-12-B-01, B-02, B-03, destruyendo la única copia falsa que encontró.
- `[f-35bb34ca4b]` (State, ch.2, secret=False): Varo confiesa ante Clara que desmontó las piezas de la esclusa siguiendo instrucciones de Rueda: «Yo desmonto lo que me dicen que desmonto. El papel lo firma él.»
- `[f-f852e3666d]` (State, ch.2, secret=False): Rueda confiesa que firmó el contrato de mantenimiento de Transferencias Marítimas y la autorización de obra; Varo desmontaba las piezas y Rueda certificaba. Transferencias paga 300 € por pieza y Varo se queda con 200 €.
- `[f-af726d6e2b]` (Trait, ch.2, secret=False): Clara Nori revisó la esclusa norte durante diez años antes de retirarse y conoce cada válvula, junta y punto de desgaste del sistema hidráulico.
- `[f-e1f2c5c082]` (State, ch.2, secret=False): Catorce piezas de bronce desmontadas de la esclusa norte siguen ocultas bajo una lona detrás de la báscula industrial en la nave tres de Transferencias Marítimas, según confirma Varo.
- `[f-b3e29c3379]` (State, ch.2, secret=False): Una mujer de chaqueta de punto gris con manos de operaria (uñas cortas, callos en los nudillos) preguntó por Clara en la Pensión del Faro esa mañana a las once, diciendo que era de Transferencias Marítimas y venía a entregar un pliego. No le abrieron.
- `[f-98f28ebc93]` (Secret, ch.2, secret=True): El capitán Anselmo Rueda es cómplice del robo de piezas de bronce: lleva el cuaderno auténtico de lecturas horarias cosido en el forro izquierdo del impermeable, los albaranes originales en el bolsillo interior derecho, y un plano técnico plastificado con las 52 piezas inventariadas (número de serie, peso, fecha, destino Villagarcía) también cosido bajo el forro izquierdo. Clara ha descubierto todo esto: ha visto el cuaderno, los albaranes y el plano sobre el escritorio de Capitanía.
- `[f-bb01022956]` (State, ch.3, secret=False): Rueda aporta un anillo de junta de cobre limpio sacado del cajón de recambios de Capitanía (el cajón de la segunda carpeta, el de recambios, con la hoja arrancada a medio escribir).
- `[f-07877279f8]` (State, ch.3, secret=False): Rueda acepta ante Clara presentar su dimisión escrita sobre la mesa de Capitanía a primera hora de la mañana siguiente, o Clara hará público el registro completo del sabotaje.
- `[f-1157239afc]` (State, ch.3, secret=False): El manómetro de referencia de la Alfa está en la pared norte del marco exterior, protegido por una caja de acero con bisagra de latón y un precinto de alambre de plomo intacto. Marca cuatro virgen y ocho, estable.
- `[f-3353047da7]` (State, ch.3, secret=False): El manómetro principal de la caseta de válvulas marca cuatro virgen y cinco tras la calibración de Varo y Clara contra el manómetro de referencia de la Alfa. La presión real de la Beta es inferior a los cuatro virgen y ocho nominales, pero suficiente para que la compuerta no ceda por el momento.
- `[f-e6585dd647]` (State, ch.3, secret=False): La válvula de aguja del manómetro principal tiene las aristas limadas (girada con herramienta desde un acceso lateral para dar lectura falsa). Varo la recalibra con un destornillador de hoja fina contra el manómetro de referencia de la Alfa; el manómetro principal marca ahora cuatro virgen y cinco, pero la presión real de la Beta es inferior a los cuatro virgen y ocho nominales.
- `[f-3f1c52188e]` (State, ch.3, secret=False): El portón de acceso al polígono sur (calle de los Astilleros) es un portón de chapa verde oxidada sin cerradura visible, con un panel de portero. No está sujeto al control de guardia del toque de queda portuario.

### Visible Events
- Cap. 1 (T2): Clara abre la caseta de válvulas con su llave maestra y descubre que el racor central del colector (el que alimenta la compuerta Beta) ha sido desconectado deliberadamente, que la tuerca de mariposa del manómetro tiene aristas limadas con herramienta, y que hay marcas frescas de llave inglesa en el soporte de bronce.
- Cap. 1 (T5): Clara y Anselmo van a Capitanía. Rueda saca la carpeta «Esclusa Norte — Registros Jun-Jul» y la hoja de la tarde está en blanco: ni lecturas, ni firmas. Rueda señala que el turno de tarde lo cubre Varo. También saca una segunda carpeta de reservas y piezas de recambio con una hoja arrancada a medio escribir.
- Cap. 1 (T13): Clara acude a la Taberna de la Lonja Sur. Inés saca la llave de la trastienda y ambas llaves resultan ser gemelas idénticas: mismo largo, mismo latón, mismas tres muescas. Inés revela que guarda una copia de la llave maestra detrás de la cafetera.
- Cap. 1 (T15): En la trastienda, Inés cuenta a Clara que desde abril un camión de matrícula de tierra entra al patio de maniobras tras el cierre, que Rueda firmó un contrato de mantenimiento con Transferencias Marítimas (empresa de chatarra de Villagarcía), y que Varo desmonta las piezas mientras Rueda firma los papeles. Inés añade que un intermediario apodado «el de la grúa» recoge el bronce en Villagarcía los martes y viernes de noche.
- Cap. 1 (T20): Clara sale por la puerta lateral de la Taberna, bordea los astilleros y localiza el camión de matrícula de tierra aparcado frente a la nave tres de Transferencias Marítimas en la calle de los Astilleros, con la puerta del conductor abierta y una llave de bronce de tres muescas colgada del retrovisor.
- Cap. 2 (T3): Clara encuentra albaranes falsificados de «Rueda & Hijos» con referencias C-12-B en un cobertizo detrás de la nave tres y los quema delante de Varo, quien aparece y confiesa que desmontaba lo que le mandaban.
- Cap. 2 (T6): Clara confronta a Rueda en Capitanía; Rueda confiesa que firmó el contrato de Transferencias Marítimas, que Varo desmonta y él certifica, y que Transferencias le da 300 € por pieza.
- Cap. 2 (T17): Varo revela que catorce piezas siguen ocultas bajo una lona detrás de la báscula en la nave tres de Transferencias Marítimas.
- Cap. 2 (T18): Inés informa a Clara de que una mujer de chaqueta gris con manos de operaria preguntó por ella en la Pensión del Faro esa mañana, diciendo que era de Transferencias Marítimas.
- Cap. 2 (T20): Rueda saca del forro del impermeable el cuaderno auténtico de lecturas horarias y los albaranes originales del bolsillo interior derecho, y bajo el forro izquierdo un plano técnico plastificado con las 52 piezas inventariadas con destino Villagarcía.
- Cap. 3 (T4): Varo reconecta el racor central del colector con anillos de junta de cobre; Rueda saca uno del cajón de recambios de Capitanía y lo aporta sin que Clara se lo pida.
- Cap. 3 (T7): Rueda baja a Capitanía y trae el plano plastificado del colector del forro de su impermeable. El plano revela que la tercera salida tiene una válvula de aguja intermedia (no un tapón) que Varo aflojó sin recerrar. Varo la cierra y la presión sube; el agua de la esclusa deja de subir.
- Cap. 3 (T7): Clara le dice a Rueda que mañana por la mañana quiere su dimisión sobre la mesa de Capitanía, o hará público el registro. Rueda acepta sin regatear.
- Cap. 3 (T14): Clara y Varo calibran el manómetro principal contra el manómetro de referencia de la Alfa (precinto de plomo intacto). La Beta tiene presión real pero inferior a la nominal: cuatro virgen y cinco en vez de cuatro virgen y ocho.
- Cap. 3 (T20): Suena la sirena del toque de queda a las 22:00. Clara se aleja del Muelle Norte y cruza el portón del polígono sur hacia la nave tres de Transferencias Marítimas, con la puerta corredera entreabierta y la luz interior encendida, donde catorce piezas de bronce esperan bajo una lona.
