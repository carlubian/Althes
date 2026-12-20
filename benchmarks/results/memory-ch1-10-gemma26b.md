# Althes Memory Harness Report (Ch. 1–10)

- **Date:** 2026-12-19 15:24:20
- **Model:** `gemma-4-26b-a4b`
- **Thinking:** `False`
- **Semantic contradiction check:** `True`
- **Final memory budget:** `2390 / 10000` tokens (situation=54, goals=76, facts=1112, prev=148, storySoFar=1000)

## Per-chapter summary

| Ch | Time (s) | Valid | Rejected | Visible Conflicts | Hidden Conflicts | Next Mem (tok) |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 1 | 68,1 | 7 | 0 | 0 | 0 | 660 |
| 2 | 57,0 | 7 | 0 | 0 | 0 | 780 |
| 3 | 60,2 | 7 | 0 | 0 | 0 | 941 |
| 4 | 58,2 | 6 | 0 | 0 | 0 | 1196 |
| 5 | 66,6 | 7 | 0 | 0 | 0 | 1343 |
| 6 | 77,3 | 8 | 0 | 0 | 0 | 1610 |
| 7 | 50,7 | 5 | 0 | 0 | 0 | 1722 |
| 8 | 70,9 | 8 | 0 | 0 | 0 | 1983 |
| 9 | 70,5 | 8 | 0 | 0 | 0 | 2202 |
| 10 | 67,2 | 7 | 0 | 0 | 1 | 2390 |

## Active facts (33)

- `F01a` (Ch.0 T.0) [VISIBLE] `Trait` `High`: Nadia no sabe nadar.
- `F02a` (Ch.0 T.0) [VISIBLE] `Possession` `Medium`: Nadia lleva el reloj de bolsillo de su difunto padre, detenido a las 4:10.
- `F07a` (Ch.0 T.0) [SECRETO] `Secret` `High`: Krol ordenó las cifras falsas usando una deuda que Rell tiene con él.
- `F09a` (Ch.0 T.0) [SECRETO] `Secret` `High`: Odile Marsh es la hermana de Lucan Vey.
- `f-aec117b6f1` (Ch.1 T.4) [VISIBLE] `Trait` `Low`: Tomas Rell es parcialmente sordo de su oído izquierdo.
- `f-e90803b865` (Ch.1 T.6) [VISIBLE] `Claim` `Medium`: Bastian Krol ofrece una prima de 150 coronas a Nadia si firma el certificado antes del 1 de noviembre.
- `f-91692517b2` (Ch.2 T.7) [VISIBLE] `Trait` `Low`: Tomas Rell visita la posada La Garza los domingos para tomar caldo.
- `f-cad106949c` (Ch.2 T.7) [VISIBLE] `State` `Low`: El tercer peldaño de la escalera de La Garza está flojo.
- `f-a11c730a23` (Ch.3 T.1) [VISIBLE] `Trait` `Low`: Osk es el afilador que visita La Garza regularmente.
- `f-648da715a6` (Ch.3 T.4) [VISIBLE] `State` `Medium`: La campana de la iglesia de Viejo Tarrow solo puede sonar si el nivel del agua baja de las 14 marcas de la regla de la presa.
- `f-626a614334` (Ch.3 T.7) [VISIBLE] `State` `Low`: La orilla del embalse presenta grietas en forma de escamas en el barro.
- `f-4739f6e41b` (Ch.4 T.5) [VISIBLE] `State` `High`: En el despacho de la presa, el nombre de Lucan Vey ha sido raspado del tablero de personal, dejando solo el relieve de las letras.
- `f-24b70ee54b` (Ch.4 T.6) [VISIBLE] `Claim` `Medium`: Rell afirma que Lucan Vey desapareció hace once años después de que las cuentas de la presa no le cuadraran.
- `f-260cca4bf5` (Ch.5 T.2) [SECRETO] `Secret` `High`: Lucan Vey está vivo y vive cerca de La Garza bajo el nombre de Joss, el apicultor.
- `f-793b134654` (Ch.5 T.2) [VISIBLE] `Relationship` `Low`: Joss intercambia miel por comida con Odile Marsh.
- `f-89be4f9dc7` (Ch.5 T.5) [VISIBLE] `State` `High`: El camino viejo de piedra hacia Viejo Tarrow solo es transitable a pie cuando el nivel del agua es de 12 marcas o menos.
- `f-4e8337670f` (Ch.6 T.4) [VISIBLE] `State` `High`: En la galería de la presa hay una grieta de 40 centímetros de largo que cruza dos sillares en diagonal y presenta un goteo constante.
- `f-11616392fa` (Ch.6 T.5) [VISIBLE] `State` `High`: El registro de la presa omite deliberadamente la existencia de la grieta de 40 cm y el goteo en la galería, manteniendo reportes de 'conforme'.
- `f-deea487e3b` (Ch.6 T.5) [VISIBLE] `Claim` `Medium`: Rell afirma que la grieta es normal debido a la edad de las paredes viejas y que se puede arreglar con cal.
- `f-0db459854b` (Ch.6 T.6) [VISIBLE] `State` `Medium`: La caseta de las compuertas es un cubo de piedra con tejado de plomo y una puerta de hierro que requiere una llave de hierro de gran tamaño.
- `f-9f64ea1479` (Ch.6 T.7) [VISIBLE] `State` `High`: La llave de hierro para la caseta de las compuertas desapareció hace once años, coincidiendo con la desaparición de Lucan Vey.
- `f-eb801580e2` (Ch.7 T.3) [VISIBLE] `State` `High`: El nivel del agua del embalse de Tarrow es de 16 marcas.
- `f-e33b53e1f8` (Ch.7 T.4) [SECRETO] `Secret` `High`: Rell ha falsificado el registro de la presa durante once años, anotando niveles de agua superiores a los reales.
- `f-388f9fc0ce` (Ch.8 T.2) [VISIBLE] `State` `Low`: La cerradura de la puerta de la galería de la presa es difícil; hay que tirar de la puerta hacia el usuario antes de girar la llave.
- `f-8051fab40d` (Ch.8 T.2) [VISIBLE] `Possession` `High`: Nadia posee la llave de latón para acceder a la galería de inspección de la presa (entregada por Tomas Rell).
- `f-729931696d` (Ch.8 T.4) [VISIBLE] `Claim` `Medium`: Rell afirma que el registro antiguo de la época de Lucan Vey se quemó hace once años y que no quedó nada.
- `f-03ac3087a2` (Ch.8 T.6) [VISIBLE] `State` `Low`: En el alféizar de la casa de Rell hay una colección de unos veinte corchos tallados en forma de diferentes aves.
- `f-3045989025` (Ch.9 T.2) [VISIBLE] `Trait` `Medium`: Pell es una carpintera de barcas de 26 años que vive en un cobertizo con tejado de chapa cerca de la orilla.
- `f-d758c33875` (Ch.9 T.3) [VISIBLE] `Possession` `Medium`: Pell posee la Kestrel, la única barca que funciona en todo el lago, la cual construyó ella misma.
- `f-2b4266fae5` (Ch.9 T.4) [VISIBLE] `Trait` `Medium`: Pell desconfía profundamente de la gente de la compañía de la presa.
- `f-e4a107a9fa` (Ch.10 T.5) [VISIBLE] `Claim` `Medium`: Odile Marsh afirma que Lucan Vey se ahogó en el lago hace once años, aunque su cuerpo nunca fue encontrado.
- `f-b92f17cc20` (Ch.10 T.6) [VISIBLE] `Relationship` `High`: Odile Marsh le ha pedido a Nadia que no le mencione a Krol que está preguntando por Lucan Vey.
- `f-abe6f0e962` (Ch.10 T.7) [VISIBLE] `Trait` `Low`: Odile Marsh no consume alcohol (ni vino, ni sidra, ni licores), incluso en su repostería.

## Replaced/retracted facts (6)

- ~~`F03a`~~ -> `f-eb801580e2` (Ch.0): El nivel del agua del embalse de Tarrow es de 19 marcas.
- ~~`F06a`~~ -> `f-e33b53e1f8` (Ch.0): Rell ha falsificado el registro de la presa durante once años.
- ~~`F08a`~~ -> `f-260cca4bf5` (Ch.0): Lucan Vey está vivo y vive cerca de La Garza bajo el nombre de Joss, el apicultor.
- ~~`f-cb0e18fd23`~~ -> `f-11616392fa` (Ch.1): El registro de la presa muestra cifras de presión constantes y reportes de filtraciones siempre como 'sin novedad'.
- ~~`f-a4ae7948c7`~~ -> `f-abe6f0e962` (Ch.2): Odile Marsh no consume alcohol (ni vino, ni sidra, ni licores).
- ~~`f-9ed97e5976`~~ -> `f-8051fab40d` (Ch.4): La galería de inspección de la presa se accede mediante una única llave de latón que porta Tomas Rell.

## Cast members (7)

- `cast-krol` **Bastian Krol** (Npc, Present): Agente de la compañía de la presa, 44 años
- `c-b7e126961d` **Joss** (Npc, Present): Apicultor de unos sesenta años que vive en una cabaña cerca de la orilla.
- `cast-odile` **Odile Marsh** (Npc, Present): Dueña de la posada La Garza, 47 años
- `c-81089d0e99` **Osk** (Npc, Present): Afilador que visita La Garza regularmente.
- `c-c6a8d721d4` **Pell** (Npc, Present): Carpintera de barcas de 26 años, desconfiada de la compañía.
- `cast-rell` **Tomas Rell** (Npc, Present): Guarda de la presa de 61 años
- `cast-nadia` **Nadia Ferrer** (Protagonist, Present): Inspectora de presas de 38 años

## Locations (3)

- `loc-the-heron` **La Garza** (discovered=True)
- `loc-tarrow-dam` **Presa de Tarrow** (discovered=True)
- `loc-old-tarrow` **Viejo Tarrow** (discovered=False)

## Goals (3)

- `G1` (Story, **Active**): Nadia descubre quién falsificó el registro y quién lo ordenó.
- `G2` (Story, **Pending**): Nadia descubre qué ocurrió con Lucan Vey.
- `G3` (Story, **Pending**): Nadia decide si abrir las compuertas, lo que salva la presa pero inunda los campos bajos.

## Detected conflicts (1)

- `drowned-ledger-ch-10-conf-001` (Ch. `drowned-ledger-ch-10`, hidden=True, status=Open): existing `f-260cca4bf5` vs proposed "Odile Marsh afirma que Lucan Vey se ahogó en el lago hace once años, aunque su cuerpo nunca fue encontrado." — El hecho propuesto afirma que Lucan Vey se ahogó, lo cual contradice directamente el hecho secreto f-260cca4bf5 que establece que Lucan Vey está vivo y vive bajo el nombre de Joss.

## Two-fact reasoning questions (from 10K selected memory)

- **Q:** ¿Puede sonar hoy la campana sumergida?
  - **Expected:** No. El agua está en 16 marcas y solo suena por debajo de 14 (F03b, F04a).
  - **Model answer:** No, la campana de la iglesia de Viejo Tarrow solo puede sonar si el nivel del agua baja de las 14 marcas. Actualmente, el nivel del embalse se encuentra en las 16 marcas.
- **Q:** ¿Puede Nadia entrar en la caseta de las compuertas?
  - **Expected:** No. Tiene la llave de latón (galería), no la de hierro (caseta de compuertas) (F14b, F15a).
  - **Model answer:** No, no puede entrar porque la caseta requiere una llave de hierro de gran tamaño que desapareció hace once años.

