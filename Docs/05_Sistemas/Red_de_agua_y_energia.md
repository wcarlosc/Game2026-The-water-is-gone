---
tags: [hasta-el-ultimo-barrio, sistemas]
---
# Red de agua, energía y puntaje

Complementa [Reglas de juego](Reglas_de_juego.md). Todas las cifras marcadas ✔ se comprobaron por simulación (fuerza bruta sobre las aperturas o cálculo directo).

## La red como grafo

Cada nivel tiene un `RedAgua` con **nodos** (fuente, unión, válvula, punto de servicio, fuga) y **tramos** (aristas con longitud, altura y estado).

```
Cada cambio de válvula:
  1. BFS desde las fuentes por tramos abiertos y no rotos → conectados
  2. Los tramos que pasan a conectados lanzan un FrenteAgua
  3. Cuando el frente llega a un PuntoServicio → activado
  4. Si el nivel reparte, se calcula el caudal
```

- **Niveles 3-9:** conectividad (BFS) + reglas propias.
- **Nivel 10:** reparto de 2. **Nivel 12:** reparto de 5 + fuente.
- **Nivel 11:** conectividad con **prueba de fallas** (puentes del grafo).

## Reparto de caudal

La primera fórmula del proyecto fue `caudal_i = Q·(aᵢ/rᵢ)/Σ(aⱼ/rⱼ)`. Tenía un defecto que el jugador notaría: si cierras **todas** las válvulas al 1 %, todos reciben lo mismo que abiertas al 100 % (solo importan las proporciones). Se corrige con un término de **pérdidas** `g0`:

```
g_i      = a_i / r_i
caudal_i = Q × g_i / (g0 + Σ g_j)
cumple   = caudal_i ≥ mínimo_i  para todos a la vez
```

Con `g0 = 0` es la fórmula original. Con `g0 > 0`, cerrar de más hace que el agua se vaya en pérdidas: hay que abrir lo suficiente **y** repartir. Y `g0` tiene significado en la historia: **son las fugas del pueblo**.

> **g0 = 0,43 − 0,02 × (fugas opcionales selladas entre los niveles 3 y 11; máximo 9)**

Sellar fugas pequeñas a lo largo del juego **hace más fácil el final**: mantener es repartir.

### Nivel 10 · dos salidas ✔

`Q = 60`, `r = (1,0 ; 2,2)`, `g0 = 0,15` (propio del depósito).

| Fase | Q | Mínimo A (baja) | Mínimo B (alta) | Rango de A con B = 100 % | Combinaciones válidas (malla 2 %) |
|---|---|---|---|---|---|
| 1 Normal | 60 | 22 | 20 | 36-74 % | 335 de 2601 |
| 2 Punta abajo | 60 | 27 | 20 | 50-74 % | 170 |
| 3 Punta arriba | 60 | 20 | 24 | 32-52 % | 151 |
| 4 Tanque bajando | 54 | 22 | 20 | 42-62 % | 123 |
| 5 Doble punta | 60 | 25 | 22 | 44-62 % | 117 |

Todo abierto: A 37,4 · **B 17,0** → B falla. En Paseo y Técnica hay un ajuste que sirve para las cinco fases (A ≈ 51 %, B = 100 %): descubrirlo da el logro *Mano de agua*. Para que no trivialice, cada cambio de fase **mueve** cada válvula ±8 % por vibración.

### Nivel 12 · cinco puntos y la fuente ✔

`Q = 100`.

| Punto | r | Mínimo | Todo abierto, **fuente abierta** (n=9) | Todo abierto, **fuente cerrada** (n=9) | Solución ejemplo: apertura | Caudal (n=9) | Caudal (n=0) |
|---|---|---|---|---|---|---|---|
| Mercado | 1,0 | 16 | 19,9 | 27,8 | 40 % | 18,9 | 17,4 |
| Salud | 1,2 | 18 | 16,6 ✗ | 23,2 | 50 % | 19,7 | 18,2 |
| Ladera | 2,6 | 15 | **7,7 ✗** | 10,7 ✗ | 100 % | 18,2 | 16,8 |
| Refugio | 1,6 | 12 | 12,4 | 17,4 | 50 % | 14,8 | 13,6 |
| Puente | 2,0 | 14 | 10,0 ✗ | 13,9 ✗ | 70 % | 16,6 | 15,3 |
| *Fuente* | 0,7 | — | 28,4 | 0 | 0 % | 0 | 0 |

- Con la fuente al 100 % o al 50 % **no existe ninguna solución** (0 de 161 051 combinaciones en malla del 10 %).
- Solo hay solución si la fuente baja de **27 %** (con 9 fugas selladas) o de **15 %** (sin sellar ninguna).
- La solución ejemplo funciona **en todos los casos**, se hayan sellado o no fugas.

| Fugas selladas | g0 | Combinaciones válidas (malla 5 %, fuente cerrada) | Margen del mejor ajuste |
|---|---|---|---|
| 0 | 0,43 | 236 | 8,9 % |
| 3 | 0,37 | 760 | 11,8 % |
| 6 | 0,31 | 1 955 | 14,8 % |
| 9 | 0,25 | 4 242 | 18,0 % |

### "¿Qué pasaría si…?" (niveles 10 y 12)

Mantener Q mirando el panel: las barras muestran en **fantasma** el resultado de mover la válvula antes de confirmar. Cuesta 0,5 unidades por simulación. Es el mismo cálculo con una copia de las aperturas.

## Red de respaldo (nivel 11) ✔

Nodos: Depósito D, uniones J1 y J2, Mercado M, Salud S, Ladera L, Refugio R, Puente U.
Tramos que ya existen: D‑J1, D‑J2, J1‑M, J1‑S, J2‑L, J2‑R, J2‑U. **Cada uno es un punto único de falla.**
Enlaces posibles (6): M‑S, M‑L, S‑R, R‑U, L‑U, J1‑U. Solo hay **3 piezas**.

| Enlaces colocados | Redes sin punto único de falla |
|---|---|
| 0, 1 o 2 | ninguna |
| **3** | **5 de 20**: {M‑S, M‑L, R‑U} · {M‑S, S‑R, L‑U} · {M‑L, S‑R, R‑U} · {M‑L, S‑R, L‑U} · {M‑L, S‑R, J1‑U} |

Algoritmo: por cada tramo, quitarlo y hacer BFS; si algún punto queda seco, ese tramo es un **puente** del grafo. (Optimización: Tarjan.)

## Golpe de ariete

- Se genera al cerrar/abrir con tensión ≥ 1, o por eventos guionizados.
- `PulsoAriete` recorre el grafo a 12 m/s, **rebota** en válvulas cerradas, pierde 30 % de fuerza por unión y muere bajo 0,25.
- En juntas débiles: fuerza > umbral → reventón (chorro 6 s). Junto al reventón (1,2 m): choque.
- **Cámara de aire** (desde el 10): accionar E cuando el pulso entra en el anillo (ventana en la tabla de dificultad) lo absorbe. Muy pronto o muy tarde: pasa.
- **Qué es real y qué no:** real → el cierre brusco de agua en movimiento crea una onda de presión; cerrar lento la reduce mucho; la cámara de aire la absorbe. Simplificado → velocidad (en la realidad viaja a cientos de metros por segundo), daño inmediato y la "tensión" como número.

## Economía de energía

Reglas de [Idea central](../01_Concepto/Idea_central.md): 10 unidades base + sobrante. Agotarla reinicia. Desde el nivel 3 es la **batería del equipo portátil**.

| Gasto o ingreso | Unidades |
|---|---|
| Por tiempo | según nivel (tabla) |
| Pulso (Q) | 1 (el primero de cada nivel es gratis) |
| Simular en el panel | 0,5 |
| Sellar una fuga opcional | 2 |
| Batería recogida | +2 |
| **Modo ahorro** (≤ 3 u) | el gasto por tiempo baja a la mitad y el pulso se bloquea |
| Diálogos, cinemáticas, pausa, tableta | no gastan |

| Nivel | Gasto u/s | Duración media | Baterías | Pulsos esperados |
|---|---|---|---|---|
| 3 | 0,014 | 3:20 | 1 | 2 |
| 4 | 0,017 | 4:00 | 1 | 3 |
| 5 | 0,019 | 4:20 | 1 | 2 |
| 6 | 0,021 | 4:30 | 1 | 2 |
| 7 | 0,022 | 5:00 | 2 | 2 |
| 8 | 0,025 | 5:00 | 2 | 3 |
| 9 | 0,025 | 5:00 | 2 | 3 |
| 10 | 0,027 | 5:00 | 2 | 6 simulaciones |
| 11 | 0,027 | 5:20 | 2 | 3 |
| 12 | 0,028 | 6:00 | 2 | 8 simulaciones |

**Total: unos 48 minutos** del 3 al 12.

Energía restante al final de cada nivel (simulada, empezando el 3 con sobrante 0): ✔

| Jugador | 3 | 4 | 5 | 6 | 7 | 8 | 9 | 10 | 11 | 12 |
|---|---|---|---|---|---|---|---|---|---|---|
| Medio, sella todas | 4,4 | 6,4 | 8,5 | 9,8 | 11,5 | 11,3 | 11,0 | 10,1 | 8,6 | 6,5 |
| Lento (1,5×), sin sellar | 5,2 | 7,3 | 9,3 | 10,2 | 11,5 | 10,2 | 9,0 | 6,8 | 3,9 | 0,3 |
| Lento (1,6×), sella todas | 3,1 | 3,0 | 2,8 | 2,2 | 2,1 | 0,8 | 0,1 | **reinicia** | — | — |
| Muy lento (1,9×) | 3,7 | 3,4 | 3,0 | 2,1 | 1,8 | 0,0 | **reinicia** | — | — | — |

Lectura: el jugador medio nunca sufre; el lento termina justo si no sella todo: **es una decisión real**. Para el muy lento están el modo Paseo y la ayuda adaptativa ([Dificultad progresiva](../04_Niveles/Dificultad.md)).

## Puntaje y gotas

- Cada nivel empieza en 100; choque −20; el quinto reinicia. Igual que en los túneles.
- **Qué cuenta como choque en la superficie:** carro, roca, objeto rodante, ola, caída al río, reventón a < 1,2 m, chapa voladora. **No** cuenta: mojarse, resbalar, caer de poca altura, ser empujado.
- **Tres gotas por nivel** (medallas, no bloquean nada):
  1. **Gota del trabajo:** completar.
  2. **Gota del cuidado:** terminar con 80 puntos o más.
  3. **Gota del ingenio:** el reto propio del nivel.
- **30 gotas** en total. Recompensas cosméticas: 8 → casco de lana (chullo), 16 → cola con cinta, 24 → casco dorado mate, 30 → Chaski con poncho.
