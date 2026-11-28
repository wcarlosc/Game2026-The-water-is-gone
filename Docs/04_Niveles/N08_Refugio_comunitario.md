---
tags: [hasta-el-ultimo-barrio, nivel]
nivel: 8
escena: LVL_08_Refugio
estado: diseño
---
# N08 · Refugio comunitario — "El tubo que no existe"

| Dato | Valor |
|---|---|
| Objetivo base | Abrir un ramal alternativo y comprobar que el agua llegue al refugio |
| Verbo nuevo | **Alumbrar** (linterna y faroles) y escuchar |
| Duración | 5:00 |
| Tamaño | 32 × 28 m, patios y pasillos bajo techo |
| Hora | 14:00, pero la polvareda oscurece todo |
| Emoción | Tensión, misterio, ternura |
| En una frase | *Una polvareda borra el mundo: encuentra el agua de oído y lleva a tres crías a casa.* |

## Historia de la escena

Cuando Illari llega al refugio, el viento levanta una **polvareda** que tapa el sol. El refugio no existe en los planos: hay que encontrar su ramal a ciegas. Mama Wayra cocina para cuarenta con dos baldes. Tres crías salieron a buscar agua y **no han vuelto**: están asustadas, cada una bajo un farol apagado, oyendo los cascos del Toro.

El nivel baja el ritmo. Es el más silencioso y el que más miedo da, y termina siendo el más tierno. Cierra el Acto II‑A con la pregunta de Uma: *"¿Por qué a nosotros siempre al último?"* Illari no contesta.

Los "cascos" resultan ser una **válvula suelta** golpeando. Uma la encuentra: "¡Era una tuerca!". Decepción y risa. Luego, lejos, suena **otro** golpe, de verdad.

## Qué se aprende

- **Juego:** orientarse por sonido y luz, proteger, orden de purga.
- **Agua:** que llegue agua no basta: tras un corte viene **turbia** y hay que **purgar** antes de conectar; lo que no está en el plano no se atiende; las zonas informales también necesitan red.
- **Prueba:** si se abre la válvula del refugio sin purgar, la cisterna se llena marrón y hay que vaciarla (−20 s). Se purga **de lo más cercano a la fuente a lo más lejano**, hasta ver agua clara.

## Mapa

```
 Z=28 ┌──────── REFUGIO (mesas, fogón) ────────┐
      │  cisterna (16,0,26)  válvula VR          │
 Z=22 ├──┐ farol F4 ┌────────┐ farol F5 ┌───────┤
      │  │  Pg3     │ patio C │  Pg4    │ UMA   │
 Z=16 │  └──────────┘ (Tito)  └─────────┘       │
      │ farol F2    muro roto   farol F3        │
 Z=10 ├──────┐   ┌──────────┐   ┌───────────────┤
      │ Pg1  │   │ CHASKA   │   │  Pg2          │
 Z=4  │      └───┘ farol F1 └───┘               │
      │ INICIO (4,0,2)                           │
      └──────────────────────────────────────────┘ X 0-32
```

| Elemento | Posición | Prefab |
|---|---|---|
| Refugio | 8-24, 0, 24-28 | `marquesina`, `viga`, `tejado_chapa`, `banco_madera` |
| Cisterna y válvula VR | (16,0,26) (19,1,25) | `tanque` chico, volante vertical (lámina) |
| Purgas Pg1-Pg4 | (3,0,9) (26,0,9) (6,0,19) (23,0,19) | `codo_90` + volante pequeño |
| Faroles F1-F5 | (14,0,5) (4,0,14) (26,0,14) (8,0,22) (22,0,22) | `puente_postes_farol` |
| Crías | Chaska (14,0,8) · Tito (16,0,18) · Uma (28,0,20) | alpaca ×0,55 |
| Tuerca golpeadora | (30,1,16) | `acople` |
| Muros de resguardo | junto a cada farol | `muro_bajo`, `muro_piedra` |
| Chapas voladoras | 4 orígenes al oeste | `chapa_colgante` |
| Página 6 *El tubo que no existe* | 1, 0, 20, dentro de un cuarto | — |
| Fuga F6 | 30, 0,5, 10 | — |
| Baterías ×2 | (12,0,14) (27,0,25) | `bateria` |
| Salida | 31, 0, 26 | — |

## Misión paso a paso

| Tiempo | Qué ocurre | Jugador |
|---|---|---|
| 0:00 | El cielo se vuelve ocre. La visibilidad cae de 60 a 8 m en 6 s. Chaski: "Ya no veo. Tú tampoco. Estamos empatados." | F: linterna (cono de 10 m) |
| 0:20 | **Ráfagas** cada 7 s. Primer muro de resguardo | Aprende el ritmo: avanza en calma, se cubre en ráfaga |
| 0:40 | Farol F1 apagado + **Chaska** debajo. Encenderlo (E) crea una burbuja de luz de 7 m y punto de control | La cría se agarra de la **cola** de Illari |
| 1:00 | Wayra por la ventana, lejos: canta para guiar (sonido 3D real) | Se orienta de oído |
| 1:15 | Ramal enterrado: los tubos no se ven, **se oyen**. Cuatro tonos: grave = aire, gorgoteo = turbio, limpio = agua | Pulso o escucha pegada al suelo (E) |
| 1:40 | Pg1: **girar de oído** (el arco no se ve en el polvo): el chorro sale marrón, hay que esperar el cambio de tono y cerrar | Purga 1 |
| 2:10 | Tito bajo F3… no: en el patio C, temblando. *"Yo no tengo miedo. Es mi panza."* | Dos crías en fila |
| 2:30 | **Giro:** el chorro de Pg3 sale hacia donde está el camino de las crías: hay que girar el codo (palanca) antes de abrir, o las empapa y salen corriendo al farol anterior | Pensar en los demás antes de abrir |
| 3:10 | Uma no está bajo su farol: está **dándole de comer pan a la tuerca** | Humor. "¡Era una tuerca!" |
| 3:30 | **Clímax: la polvareda grande.** 60 s. Visibilidad 4 m, ráfagas cada 5 s, los faroles se apagan **uno por uno desde el inicio** (cada 9 s). Hay que llevar a las tres al refugio saltando de luz en luz, y purgar Pg4 por el camino | Fila de cuatro, linterna, coros de Wayra cada vez más cerca |
| 4:30 | Puerta. Silencio. VR: abrir despacio. La cisterna se llena… clara | Las crías pegan la cara al agua |
| 4:40 | Uma: *"¿Por qué a nosotros siempre al último?"* Illari baja las orejas. Wayra: "Come algo, técnica." | REFUGIO ✔ |
| 4:50 | Tito dibuja el tubo del refugio en el plano de la tableta con crayón: **el ramal aparece en el mapa para siempre** | Regalo. Lejos: *tac, tac, TAC* |

## Reglas de las crías

- Siguen en fila a 0,8 m (cadena de posiciones pasadas). **No mueren, no tienen vida, no se pierden**: en ráfaga se acurrucan solas si hay muro a ≤ 2 m; si no, corren al último farol encendido y hay que pasar por ellas (≤ 6 s).
- Si Illari se detiene, tararean. El tarareo sirve de sonar: más agudo = más cerca del agua.
- Saludar (T) hace que las tres saluden.

## Red de agua

```
Depósito (ramal alterno) ─ Pg1 ─ Pg2 ─ Pg3 ─ Pg4 ─ VR ─ Cisterna (punto 3)
Cada purga limpia su tramo si el anterior está limpio: turbidez_i = max(turbidez_{i-1}, sucio_i)
```

## Obstáculos

| ID | Parámetros |
|---|---|
| O15 Ráfaga | 2,5 s cada 7 s (clímax 5 s), empuja 3 m/s; aviso: silbido 0,9 s |
| O16 Chapa | 1 por ráfaga, brillo al alumbrarla, choque |
| O17 Oscuridad | niebla 8 m / 4 m |
| O18 Agua turbia | mancha cámara 2 s |
| O02 Chorro | Pg3, orientable |

## Dificultad

| | Paseo | Técnica | Maestra |
|---|---|---|---|
| Visibilidad | 12 / 8 | 8 / 4 | 7 / 3,5 |
| Faroles se apagan cada | 13 s | 9 s | 7,5 s |
| Chapas | no golpean | sí | dos por ráfaga |
| Escuchar | con ondas visuales | con ondas al pulsar | solo sonido |

> **Accesibilidad:** con "Ver sonidos" activado, cada fuente muestra un arco en el borde de pantalla. Nadie queda fuera por no oír.

Puntos de control: F1, F2/F3, F4, puerta.

## Iluminación

Sol 45° tapado: `#D9A066`, 0,35. Niebla exponencial ocre `#B98A5A` densidad 0,09 (0,18 en el clímax). Linterna: Spot 10 m, 45°, `#FFE7B8`, intensidad 3, **única luz fría/cálida que recorta el polvo** (partículas lit). Faroles: Point 7 m `#FFC46B`. Interior del refugio: fogón `#FF9A4D` cálido: se ve desde fuera como un hogar. Es el nivel más contrastado.

## Sonido

Sin música hasta el clímax. Viento en tres bandas, la canción de Wayra (melodía de cuatro notas, la **nana** del juego, que volverá en los créditos), cascos rítmicos. En el clímax: la nana en percusión. Con VR: **capa de voces** (coro suave).

## Diálogos

| Momento | Texto |
|---|---|
| 0:06 Chaski | "Ya no veo. Tú tampoco. Empate." |
| 0:45 Chaska | "Yo no me perdí. Estaba cuidando el farol." |
| 1:05 Wayra (canta) | "Vuelve, vuelve, agua chiquita…" |
| 2:12 Tito | "Yo no tengo miedo. Es mi panza." |
| 3:12 Uma | "¿El toro toma agua o la trae?" |
| 3:20 Uma | "¡Era una tuerca!" · Tito: "Yo sabía." |
| 3:30 Chaski | "Los faroles… se van." |
| 4:32 Illari | "Despacito. Para ellas." |
| 4:40 Uma | "¿Por qué a nosotros siempre al último?" |
| 4:44 Wayra | "Come algo, técnica. Nadie piensa con hambre." |

Tarjeta: *"Lo que no está en el plano también tiene sed."*

## Opcionales

- Página 6, fuga F6.
- **Gota del ingenio:** ninguna cría vuelve al farol anterior.
- **Secreto:** quedarse en el fogón 20 s: Wayra sirve sopa, +1 batería y las crías cuentan el chiste del toro.

## Implementación

`Polvareda` (controla niebla, partículas, sonido y ráfagas con una curva), `Linterna`, `Farol`, `FilaCrias` (historial de posiciones), `Purga` (turbidez y tono), `EscuchaSuelo`, `AudioOclusion` simple (raycast → filtro paso bajo), `IndicadorSonido` (accesibilidad). Partículas de polvo: máx. 800, 1 material, sin sombras.

## Pruebas de aceptación

- [ ] CP‑08.1 Con "Ver sonidos" el nivel se completa sin audio.
- [ ] CP‑08.2 Las crías nunca quedan atascadas (teletransporte fuera de cámara si distancia > 12 m).
- [ ] CP‑08.3 Abrir VR sin purgar llena marrón y permite vaciar.
- [ ] CP‑08.4 Entre dos faroles hay ≤ 6 s corriendo.
- [ ] CP‑08.5 60 FPS con niebla, linterna con sombra y 800 partículas.
- [ ] CP‑08.6 Parpadeos de faroles < 3 Hz (fotosensibilidad).
