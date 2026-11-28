---
tags: [the-water-is-gone, nivel]
nivel: 4
escena: LVL_04_CalleFuga
estado: implementado (primera versión)
---
# N04 · Calle de la fuga — "El tubo que brama"

| Dato | Valor |
|---|---|
| Objetivo base | Cerrar las válvulas a ambos lados de la rotura y abrir un desvío provisional |
| Verbo nuevo | **Girar con calma** (válvula táctil y golpe de ariete) |
| Duración | 4:00 |
| Tamaño | 12 × 40 m, cuesta que sube 6 m (tres rampas con rellanos) |
| Hora | 8:20 |
| Emoción | Urgencia que castiga la prisa |
| En una frase | *Una calle convertida en río, un tubo furioso y una válvula que no quiere que corras.* |

## Historia de la escena

Es aquí. La tubería principal está partida y la calle es un torrente: baja el agua que le falta a medio pueblo. Illari quiere cerrar todo de golpe. Al hacerlo por primera vez, el tubo **brama** y revienta otra junta. Es el mismo error que esta madrugada. Ella no lo sabe; el jugador que encuentre la página 2 empezará a sospechar.

Al final, sobre la pared, se ve la **válvula V‑07** con su tarjeta de revisión colgando: "Revisada". Illari la mira un segundo de más y sigue. (Semilla del misterio. No se comenta.)

## Qué se aprende

- **Juego:** tensión de válvula, cubrirse, moverse con corriente, orden de operaciones.
- **Agua:** para reparar hay que **aislar** (cerrar a ambos lados); primero aguas arriba; el agua puede **volver** por el otro lado; cerrar de golpe crea sobrepresión; un desvío mantiene el servicio mientras se repara.
- **Prueba:** si se abre el desvío C antes de cerrar B, el agua entra por detrás y sale por la rotura: se ve y se oye. El orden correcto es **A → B → C**.

## Mapa

```
        Z=40  ┌──────────────┐  y=6   rellano alto
              │ [A] V-07  S→ │        válvula A, salida al mercado por callejón
        Z=34  ├──rampa───────┤
              │  ≈≈ corriente │  barreras alternas
        Z=26  ├──────────────┤  y=4   rellano medio: ROTURA
              │ ===X=== chorro│        baliza, tubo partido
              │  nicho  [C]   │        desvío C (te + tubería de obra)
        Z=18  ├──rampa───────┤
              │  ≈≈ bidones   │
        Z=10  ├──────────────┤  y=2   rellano bajo
              │ [B]   carreta │        válvula B
        Z=4   ├──rampa───────┤
        Z=0   │ INICIO (6,0,2)│
              └──────────────┘  X 0-12
```

| Elemento | Posición | Prefab |
|---|---|---|
| `PlayerStart` | 6, 0, 2 | — |
| Válvula B (aguas abajo) | 1, 3, 11 | volante + `acople` |
| Rotura | 2, 5, 25 | `tubo_roto_base` + chorro |
| Desvío C | 10, 5, 20 → 10, 5, 30 | `te`, `tubo_largo` ×5, volante |
| Válvula A (aguas arriba) | 1, 7, 37 | volante |
| V‑07 | 1, 7,5, 39 | volante trabado, tarjeta |
| Baliza | 3, 7, 25 | `baliza` |
| Coberturas | 3 y 9 alternadas, z = 15, 19, 29, 32 | `barrera`, `carretilla`, `palet` |
| Juntas débiles J1, J2, J3 | z = 14, 22, 33 | `acople` con grieta |
| Página 2 *La mano lenta* | 11, 4, 18, dentro de un portal | — |
| Fuga opcional F2 | 0,5, 2,4, 6 | — |
| Batería | 10, 6,5, 36 sobre muro (llegar con chorro vertical) | `bateria` |
| Salida | 11, 6, 39 | `PF_ZonaSalida` |

## Misión paso a paso

| Tiempo | Qué ocurre | Jugador |
|---|---|---|
| 0:00 | Golpe visual: agua cian bajando por las gradas, baliza girando, chorro de 4 m | Mira, sonríe, se preocupa |
| 0:10 | Objetivo: *"Aísla la rotura: cierra A y B. Luego abre el desvío C."* En la tableta, el dibujo de la calle | Avanza contra corriente floja (1,5 m/s) |
| 0:25 | Primera válvula al alcance: **B**. Tutorial táctil: arco, A/D | La mayoría gira rápido |
| 0:30 | **Bramido → ariete.** Pulso rojo sube por el tubo y revienta J1: un chorro nuevo le corta el paso | "Ups." Aprende: suave |
| 0:45 | B cerrada. Pero el agua **sigue** viniendo de arriba: ahora la calle baja más fuerte (corriente 2,0) porque no tiene por dónde salir | Comprende: había que empezar por arriba |
| 1:00 | Chaski: "Cerraste la salida, no la entrada." B se puede reabrir | Decide: reabrir B (baja la corriente) o subir así |
| 1:10 | **Subida 1:** bidones rodantes cada 6 s y chorro barredor | Cubre, salta, avanza |
| 1:50 | Rellano medio: la rotura. Chorro intermitente vertical en J2 (secreto: ascensor a un balcón con vista y la página) | Explora |
| 2:10 | **Clímax: contra la corriente.** Corriente 3 m/s en la rampa superior; la presión sube en **latidos** (4 s: 2,5 s fuerte, 1,5 s débil) | Avanza en los débiles, se agarra (E) a argollas en los fuertes |
| 2:50 | Válvula A: girar suave con la cámara temblando. Cada ariete aquí revienta J3 y te devuelve un tramo | Alterna rápido/soltar |
| 3:10 | **El agua se apaga.** Silencio enorme. El chorro se vuelve goteo. La calle queda brillando | Respira |
| 3:20 | Baja **corriendo a favor**, seca y resbalosa: 10 s de placer, tobogán por la rampa mojada | Desliza |
| 3:30 | Cierra B (si la reabrió), abre C: el frente recorre el desvío y pasa de largo por la herida | Ve el by‑pass funcionar |
| 3:45 | En la pared, V‑07 con su tarjeta. La cámara la toma 1,5 s | Nota o no nota |
| 3:50 | Salida. Regalo: la calle seca, dos vecinos bajan con escobas y saludan | — |

### Qué pasa con cada orden

| Orden | Resultado visible |
|---|---|
| A → B → C | Limpio. Gota del ingenio posible |
| B → A → C | Funciona; la subida es más dura |
| C antes de B | El agua **retorna**: la rotura escupe por el otro lado y empuja a Illari. Chaski: "Le abriste la puerta de atrás." |
| A → C sin B | Igual: retorno |
| Nada perfecto | Siempre recuperable, nunca bloquea |

## Red de agua

```
Principal ─ A ─ J3 ─ ROTURA ─ J2 ─ J1 ─ B ─ Mercado…
              └──────── C (desvío) ────────┘
```

Retorno = `C abierta && B abierta && (A cerrada o abierta)` → flujo hacia ROTURA desde B.

## Obstáculos

| ID | Parámetros Técnica |
|---|---|
| O02 Chorro barredor | 90° en 4 s, empuje 5 m/s, aviso 1,0 s |
| O04 Corriente | 1,5 → 2,0 → 3,0 m/s con latidos 2,5/1,5 s |
| O05 Bidón rodante | cada 6 s, 4 m/s, salto de 0,5 m |
| O03 Chorro vertical | 1,5 on / 2,0 off, sube 3 m |
| O22 Juntas | umbral 1,0; reventón 6 s; choque a < 1,2 m |

## Dificultad

| | Paseo | Técnica | Maestra |
|---|---|---|---|
| Corriente máxima | 2,2 | 3,0 | 3,3 |
| Bidones cada | 8 s | 6 s | 5 s |
| Umbral T | 1,2 | 1,0 | 0,9 |
| Argollas para agarrarse | 5 | 3 | 2 |

Puntos de control: (6,2,8), (6,4,17), (6,6,35).

## Iluminación

Sol 42°, azimut 150°. Calle mitad sol, mitad sombra: el **agua brilla** en la mitad soleada y sirve de guía. La baliza ámbar gira y barre los muros de ladrillo cada 1,2 s. Al cerrar A, la baliza se apaga y sube la exposición +0,15.

## Sonido

Agua fuerte como cortina (–6 dB de música). Bramido grave de la válvula (60-110 Hz) con la tensión. Al cerrar A: **corte a silencio** de 1,5 s, luego gotas y pájaros. Capa musical: **bombo** al ritmo de los latidos.

## Diálogos

| Momento | Texto |
|---|---|
| 0:05 Illari | "Ay, mamita. Es un río." |
| 0:22 Chaski | "Gira. Yo miro. Trabajo en equipo." |
| 0:31 Chaski | "Detecto un toro. Corrijo: detecto presión. Corrijo: ¡corre!" |
| 0:46 Chaski | "Cerraste la salida, no la entrada." |
| 2:12 Illari | "Espero… espero… ¡ahora!" |
| 3:12 Illari | "…Qué silencio." |
| 3:33 Chaski | "Desvío estable. Feo, pero estable." |
| 3:46 Illari | *(mira V‑07)* "…" |

Tarjeta: *"Cerrar rápido también rompe."*

## Opcionales

- Página 2 y fuga F2.
- **Gota del ingenio:** sin reventar ninguna junta.
- **Secreto:** montar el bidón y bajar toda la calle sobre él (logro *Rodeo*).

## Implementación

`ValvulaTactil`, `PulsoAriete`, `JuntaDebil`, `Corriente` (volumen con vector y latido), `ChorroBarredor`, `SpawnerRodante`, `Argolla`, `SecuenciaOrden` (para telemetría del orden elegido). Suelo mojado: `PhysicMaterial` no aplica a CharacterController → multiplicador de aceleración 0,45 dentro del volumen.

## Pruebas de aceptación

- [ ] CP‑04.1 Girar B a fondo rápido revienta J1; girar suave no.
- [ ] CP‑04.2 C antes de B produce retorno visible en ≤ 1 s.
- [ ] CP‑04.3 Con cualquier orden se puede terminar sin reiniciar.
- [ ] CP‑04.4 La corriente nunca empuja fuera del mapa ni contra la cámara.
- [ ] CP‑04.5 A cerrada ⇒ corriente 0 en ≤ 2 s.
- [ ] CP‑04.6 8 de 10 jugadores explican por qué hay que girar despacio.
