---
tags: [the-water-is-gone, nivel]
nivel: 3
escena: LVL_03_PatioCentral
estado: implementado (primera versión)
---
# N03 · Patio de la central — "Primera gota"

| Dato | Valor |
|---|---|
| Objetivo base | Abrir una válvula de prueba y seguir el tramo que se activa para aprender a leer la red |
| Verbo nuevo | **Seguir el agua** (correr, saltar, pulso) |
| Duración | 3:20 |
| Tamaño | 28 × 24 m, dos alturas (0 y 2 m) |
| Hora en la historia | 7:30, mañana fresca |
| Emoción | Asombro y juego: "ah, ¡el agua va para allá!" |
| En una frase | *Abres una válvula y sales corriendo detrás del agua… hasta que hay que ganarle.* |

## Historia de la escena

Tras la cinemática de transición, Illari sale al patio. El diagnóstico marcó la fuga, pero antes de cerrar nada hay que saber **qué tubo va adónde**: los planos son viejos. Chaski, ahora en la tableta, propone abrir la válvula de prueba y mirar. Illari quiere irse ya (prisa); Chaski insiste: "Primero mirar. Luego correr". Al final correrá igual.

En el muro hay tres placas: **MERCADO · SALUD · LADERA**. La de LADERA está torcida y despintada: nadie la lee hace años. Es la primera pista del tema.

## Qué se aprende

- **Juego:** moverse, correr, saltar 0,5 m, interactuar, pulso, seguir el cian, zona de salida.
- **Agua:** una red tiene un sentido; si un tramo anterior no tiene agua, el siguiente tampoco; donde el agua se divide, llega con menos fuerza.
- **Prueba de que se aprendió:** para ganar hay que señalar el **ramal mudo** (el que no recibe agua) y el tapón que lo bloquea. No se puede adivinar: el orden cambia en cada partida (3 variantes).

## Mapa

```
Z
24 ################################   muro norte (sillar, 3 m)
22 #  [P1]====V1====[Y]====[P2]   #   tubería alta con válvula y la Y
20 #   ||           |        ||   #
18 # T1 (2m) ~~~~   |         ||  #   T1 terraza oeste
16 # ######escal.   |   [M3]  ||  #   M = manómetro-regadera
14 # #              |         ||  #
12 #    [M1]    banco  carret. || #
10 #          (patio)         ||  #
 8 #  muro bajo  0,5 m    [M2]   T2#   T2 terraza este (2 m)
 6 #                    plataformas#
 4 #        INICIO (14,0,3)        #
 2 ########[puerta central]####>S##   S salida (25,0,1) arco al sureste
   X 0    4    8   12   16   20   24  28
```

| Elemento | Posición (x, y, z) | Prefab |
|---|---|---|
| `PlayerStart` | 14, 0, 3 | vacío |
| Válvula de prueba V1 | 12, 1, 21,6 | `acople` + volante (falta volante propio) |
| Bifurcación Y | 16, 2,2, 21,6 | `y` |
| Manómetro-regadera M1 / M2 / M3 | 6,0,12 · 22,0,8 · 18,0,16 | `tubo_corto`+`tapa` |
| Terraza T1 | 2-8, 2, 14-20 | `plataforma_2n` ×9, `escalera_recta_2n` |
| Terraza T2 | 24-28, 2, 4-12 | `plataforma_2n`, acceso por `plataforma_media` de 0,5 en 0,5 |
| Muro bajo saltable | 4-12, 0, 8 | `plataforma_media` |
| Placas | muro norte, sobre cada ramal | texto TMP en `muro_panel_azul` |
| Página 1 *El casco* | 3, 2, 19 (detrás del ichu en T1) | nuevo |
| Fuga opcional F1 | 27, 2,6, 10 (en T2) | `tubo_corto` + partículas |
| Batería | 20, 0,5, 6 (sobre banco) | `bateria` |
| Zona de salida | 25, 0, 1 | `PF_ZonaSalida` |

Fondo: campanario al NO, volcán al NE (a 200 m), techos del Mercado más abajo.

## Misión paso a paso

| Tiempo | Qué ocurre | Qué hace el jugador |
|---|---|---|
| 0:00 | La cámara baja detrás de Illari. *"Aísla la fuga y devuelve el agua a los sectores afectados."* | Mira |
| 0:05 | El patio está en silencio: se oye **una gota** cada 2 s desde V1 | Sigue el sonido. WASD aparece dibujado en el polvo del piso, no en ventana |
| 0:20 | Muro bajo en el camino | Salta (ícono Espacio sobre el muro) |
| 0:35 | V1, baliza ámbar | E: un gesto, sin tensión. El volante salpica |
| 0:40 | **Frente de agua 1** (2 m/s) corre por el muro hacia la Y y se divide en dos | Lo sigue. Las orejas apuntan a donde va |
| 1:00 | M1 y M2 arrancan como regaderas (juguete: mojan a Illari). **M3 no** | Nota que falta una |
| 1:10 | Chaski: "Tres placas. Dos regaderas. Algo no cuadra." Primer pulso gratis | Q: la tubería de M3 se ve gris desde un `codo_90` en adelante |
| 1:30 | **Giro:** el ramal mudo está tapado por una tapa atascada en T1 o T2 (según variante) | Sube, la saca con E |
| 1:45 | **La tapa sale disparada** (O01), da tres botes y cae en un balde. El chorro empapa a Illari | Ríe. Se sacude |
| 1:55 | Al abrir el ramal, la presión llega a la **compuerta de salida**: se abrirá si el agua llena su contrapeso, pero la cisterna pierde por un desagüe abierto al otro lado del patio | Entiende: hay que cerrar el desagüe **antes** de que llegue el agua |
| 2:05 | **Clímax: Carrera contra el frente.** Cuenta *tac, tac, TAC* y el agua parte a 3,6 m/s por 34 m de tubería | Corre 34 m: muro bajo, escalera, T1, salto de 1 m, bajada, palanca del desagüe |
| 2:20 | Si gana: compuerta se levanta, el contrapeso cae, la puerta hace *¡tong!* Si pierde: el agua se escurre, la cisterna gorgotea burlona; otra vuelta en 3 s (**sin choque**) | Reintenta o gana |
| 2:35 | Se oye un golpe lejano en los tubos. Illari pone las orejas atrás. Chaski: "Eso no soy yo." | Primer aviso del Toro |
| 2:45 | Zona de salida encendida | Explora lo opcional o sale |
| 3:00 | Regalo: el patio se colorea, una planta seca se endereza | Mira |

### Variantes del ramal mudo

| Variante | Ramal sin agua | Tapón en |
|---|---|---|
| A | M3 | T1 |
| B | M1 | T2 (hay que cruzar al otro lado) |
| C | M2 | debajo de la escalera |

## Red de agua del nivel

```
Central ─ V1 ─ Y ─┬─ M1 (MERCADO)
                  ├─ M2 (SALUD)
                  └─ M3 (LADERA) ─ cisterna ─ compuerta
                                     └─ desagüe (palanca)
```

## Obstáculos

| ID | Dónde | Parámetros |
|---|---|---|
| O01 Tapa saltarina | Tapón del ramal mudo | Aviso 1,2 s, sombra de 1 m, cae a 2 m del origen. Golpear = choque (único del nivel) |
| Muro bajo | Ruta | 0,5 m |
| Hueco T1 → bajada | Carrera | 1,0 m |

## Dificultad

| | Paseo | Técnica | Maestra |
|---|---|---|---|
| Frente de la carrera | 2,9 m/s | 3,6 m/s | 3,9 m/s |
| Tiempo del agua | 11,7 s | 9,4 s | 8,7 s |
| Illari ideal (4,5 m/s) | 7,6 s | 7,6 s | 7,6 s |
| Margen | 4,1 s | 1,8 s + 0,7 s de cuenta | 1,1 s + 0,7 s |

Cámara de la carrera: distancia 5, FOV 60, sesgo hacia la palanca.

## Iluminación

Mañana: sol 35°, azimut 120°, `#FFE9C9`, 1,45. Sombra larga del muro norte cruza el patio en diagonal: **M3 queda en sombra** hasta que recibe agua y el reflejo cian la ilumina. Detalle completo en [Iluminación](../03_Arte_y_sonido/Iluminacion.md).

## Sonido

Silencio casi total → gota → primera capa de música (**charango suelto, 2 notas**) cuando corre el frente. Cada regadera es una nota (do, sol, mi): con las tres suena un acorde.

## Diálogos

| Momento | Texto |
|---|---|
| 0:08 Chaski | "Ya no vuelo, pero opino." |
| 0:30 Chaski | "Primero mirar. Luego correr." |
| 1:10 Chaski | "Tres placas. Dos regaderas. Algo no cuadra." |
| 1:46 Illari | "¡Estoy… fresquita!" |
| 2:03 Chaski | "Corrige: ahora sí, correr." |
| 2:30 (si perdió 2 veces) Chaski | "El agua no se cansa. Corta por la terraza." |
| 2:36 Chaski | "Eso no soy yo." |
| 2:50 Illari | "¿Quién despintó LADERA?" |

Texto final de tarjeta: *"La red habla. Solo hay que seguirla."*

## Opcionales

- **Página 1** (T1) y **fuga F1** (T2, 2 u de batería).
- **Gota del ingenio:** ganar la carrera al primer intento.
- **Secreto:** si te paras sobre la tapa saltarina justo antes de que salga, sube 3 m y ves toda la red desde arriba. Chaski: "Eso no estaba en el manual." (logro *Corcho*)

## Implementación

- Componentes: `RedAgua`, `FrenteAgua`, `ValvulaSimple`, `TapaSaltarina`, `PuertaContrapeso`, `CarreraAgua` (meta, tiempo, reintento), `ZonaSalida`, `ZonaCamara`.
- La cinemática de transición vive en esta escena ([Cinemáticas](../05_Sistemas/Cinematicas.md)).
- Semilla de variante en `LevelManager` (guardar en telemetría `variante`).

## Pruebas de aceptación

- [ ] CP‑03.1 Un jugador nuevo mueve, salta y abre V1 en menos de 60 s sin leer instrucciones.
- [ ] CP‑03.2 El frente nunca activa M3 si el tapón sigue puesto.
- [ ] CP‑03.3 Perder la carrera no resta puntaje y reinicia en ≤ 3 s.
- [ ] CP‑03.4 Las tres variantes son completables.
- [ ] CP‑03.5 La salida no se activa antes de abrir la compuerta.
- [ ] CP‑03.6 8 de 10 jugadores dicen correctamente qué ramal no recibía agua.
