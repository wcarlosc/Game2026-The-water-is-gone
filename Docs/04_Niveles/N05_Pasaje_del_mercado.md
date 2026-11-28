---
tags: [hasta-el-ultimo-barrio, nivel]
nivel: 5
escena: LVL_05_PasajeMercado
estado: diseño
---
# N05 · Pasaje del mercado — "La Ola"

| Dato | Valor |
|---|---|
| Objetivo base | Retirar los residuos de una rejilla de servicio y devolver el agua al primer barrio |
| Verbo nuevo | **Cargar y lanzar** |
| Duración | 4:20 |
| Tamaño | Pasaje en S de 10 × 36 m (recorrido real 62 m), techos de toldo a 3 m |
| Hora | 9:30, mercado abriendo |
| Emoción | Comedia, caos y persecución |
| En una frase | *Destapas el mercado… y todo lo que estaba atascado te persigue calle abajo.* |

## Historia de la escena

El mercado es ruido, color y discusión. Don Atoq vende "fresquito" con verdura tibia. Las tres rejillas del pasaje están tapadas de basura: nadie la puso, todos la pusieron. Illari las limpia con ayuda (y estorbo) de Atoq. Al sacar la última traba, la presión acumulada suelta **La Ola**.

Tras la persecución se descubre, bajo un cajón, un **tubito clandestino**: la derivación de Atoq. Él tose. Promete quitarlo "mañana". El primer barrio recupera el agua: fiesta. Pero Chaski muestra en la tableta que la aguja de la **Ladera bajó**. Fin del Acto I con sabor agridulce.

## Qué se aprende

- **Juego:** cargar, lanzar, rebotar en toldos, huir.
- **Agua y ciudadanía:** los residuos obstruyen y **se trasladan**: si limpias arriba, la basura tapa abajo. Se limpia **de abajo hacia arriba**. Separar residuos permite aprovecharlos. Una conexión clandestina quita presión a todos.
- **Prueba:** si se limpia en mal orden, la basura baja por la canaleta y vuelve a tapar la rejilla siguiente, a la vista.

## Mapa

```
 Z=36 ┌───────────────┐ y=4  INICIO arriba (5,4,34)
      │ R1 rejilla alta│  puesto de Atoq, diana de naranjas
      │  toldo toldo   │
 Z=26 ├──────┐  grada  │
      │ R2    │ ↓ curva │  y=2  carretillas cruzan
      │ cajas │         │  3 contenedores: VERDE / AZUL / GRIS
 Z=16 │  ┌────┴─────────┤
      │  │ toldos altos │  ruta superior opcional
 Z=8  │ R3 rejilla baja │  y=0  callejón estrecho
      └──────┬──────────┘
 Z=0   COMPUERTA + SALIDA (5,0,1)
```

| Elemento | Posición | Prefab |
|---|---|---|
| Rejillas R1, R2, R3 | (5,4,30) (3,2,22) (6,0,9) | `rejilla_suelo` |
| Residuos por rejilla | 4 / 5 / 6 piezas | `bolsa_rota`, `bolsa_negra`, `caja_rota`, `garrafas`, `palet`, `neumatico_roca` |
| Contenedores | (8,2,20) (8,2,18) (8,2,16) | `carretilla` recoloreada (verde hoja, azul gris, gris) |
| Puesto de Atoq | (2,4,33) | `puesto`, `caja_verduras`, `saco_patatas` |
| Toldos rebotables T1-T5 | z = 31, 27, 23, 14, 11 a y=+2 | `marquesina`/`tejado_chapa` ondulado |
| Compuerta final con palanca | (5,0,2) | `porton`, palanca |
| Derivación clandestina | (1,0,5) | `tubo_corto` fino |
| Página 3 *La promesa del zorro* | (9,5,24), sobre los toldos | — |
| Fuga F3 | (9,1,12) | — |
| Batería | (2,6,28) sobre marquesina | `bateria` |
| Salida | (5,0,−1), tras la compuerta | — |

## Misión paso a paso

| Tiempo | Qué ocurre | Jugador |
|---|---|---|
| 0:00 | Bullicio, vecinos, gallinero de voces. Atoq: "¡Fresquito!" | Baja por el pasaje |
| 0:15 | R1 llena de basura. Atoq: "Ahí, ahí está el problema, técnica." | E: carga una bolsa (asco gracioso) |
| 0:25 | Aparecen 3 contenedores más abajo. **Lanzar** con parábola. Encestar suma "¡Canasta!" y los vecinos aplauden | Juega a encestar |
| 0:50 | Si limpió R1 primero: **giro** → la basura restante se suelta, viaja por la canaleta (se ve bajo la reja) y tapa R2 y R3 aún más | "¿En serio?" |
| 1:00 | Chaski: "El agua empuja hacia abajo. La basura también." | Va a **R3** primero |
| 1:20 | Para llegar a R3: carretilla desbocada cada 6 s, charcos jabonosos, o ruta alta por **toldos** (rebote 2,4 m) | Rebota, cae en sacos |
| 2:00 | R3 limpia: hilo de agua. Luego R2 | Encesta, esquiva naranjas |
| 2:40 | Vuelve a R1 por arriba | Última traba: un **neumático enorme** que pide palanca (F→E) |
| 2:50 | El suelo vibra. Las naranjas tiemblan. Atoq: "¿Eso es… normal?" Silencio 1 s | Tensión |
| 2:53 | **Clímax: LA OLA.** 62 m calle abajo. Ola de agua, espuma y cajones a 4,1 m/s | Corre, salta, se desliza bajo mesas |
| 3:10 | Final: la compuerta debe **abrirse** con palanca (0,6 s) para que la ola salga al cauce y no inunde las casas | Palanca, se agarra, la ola pasa rozando |
| 3:20 | Agua limpia. Todos empapados. Un segundo mudo… y aplauso | Regalo: caños del mercado, música |
| 3:40 | Bajo un cajón caído: el tubito. Atoq: "¿Derivación? Ah, *esa* derivación." | Escena de 12 s, saltable |
| 3:55 | Tableta: MERCADO ✔ · LADERA aguja baja | Primer peso moral |

### La persecución, metro a metro

| m | Qué | Respuesta |
|---|---|---|
| 0-8 | Recta, vecinos señalan | Correr |
| 8 | Caja de naranjas que se vuelca | Saltar o tropezar (−0,5 s) |
| 14 | Curva con puesto | Pegarse al interior |
| 20 | Mesa larga | **Deslizarse** (automático al correr) |
| 26 | Carretilla cruza | Esperar 0,2 s o saltar |
| 32 | Hueco de 1,4 m (zanja) | Saltar |
| 38 | Toldo bajo + caja | Rebote → ruta alta (gana 0,6 s) |
| 46 | Charco jabonoso | Desliza, gana velocidad |
| 54 | Compuerta lateral que baja (O25) | Cruzar antes de 4 s |
| 62 | Palanca | E |

Ola: sale 1,5 s después; 62/4,1 = 15,1 s + 1,5 = **16,6 s**. Illari ideal 13,8 s. Margen **2,8 s** = 5 tropezones. Ajuste elástico: ola ±10 % según distancia (más de 9 m: acelera; menos de 2 m: frena).

## Red de agua

```
Desvío C (N4) ─ R1 ─ R2 ─ R3 ─ Caños del Mercado (punto de servicio 1)
                        └─ derivación de Atoq (−12 % presión a Ladera)
```

Regla: `limpiar(Ri)` con `R(i+1)` sucia → 60 % de las piezas que quedaban en Ri pasan a R(i+1).

## Obstáculos

| ID | Parámetros |
|---|---|
| O08 Carretilla | cada 6 s, 4 m/s, grito 1,0 s antes |
| O06 Charco | control 30 % |
| O07 Naranjas | 16, tropezón 0,5 s |
| O09 Ola | 4,1 m/s |
| O25 Compuerta | baja en 4 s |

## Dificultad

| | Paseo | Técnica | Maestra |
|---|---|---|---|
| Piezas por rejilla | 3/3/4 | 4/5/6 | 4/6/7 |
| Ola | 3,3 | 4,1 | 4,4 |
| Separar mal un residuo | Nada | Rebota fuera | Rebota y suena pifia |
| Carretilla | 8 s | 6 s | 5 s |

Puntos de control: inicio, R2, R3, arranque de la Ola (+ mitad si 4 fallos).

## Iluminación

Sol 48° filtrado por toldos: **manchas doradas** en el piso (cookie de luz 2×2 m) que se mueven 5 cm con el viento. Durante la Ola, sombra azulada de polvo detrás y contraluz. Al volver el agua: rebotes cian de 2 m en los muros.

## Sonido

Capa musical: **quena y palmas**. El mercado es un ritmo: carretilla (golpe), vendedores (contrapunto), agua (shaker). En la Ola, percusión a 150 bpm; al accionar la palanca, corte seco y goteo.

## Diálogos

| Momento | Texto |
|---|---|
| 0:03 Atoq | "¡Fresquito, fresquito! Bueno… tibio." |
| 0:28 Vecino | "¡Canasta!" |
| 0:52 Illari | "¿Adónde se fue todo?" |
| 0:54 Chaski | "Al siguiente problema." |
| 1:30 Chaska (cría) | "Dicen que en los tubos vive un toro." · Tito: "¡Cállate!" |
| 2:50 Atoq | "¿Eso es… normal?" · Illari: "Define normal." |
| 2:53 Chaski | "¡Corre!" |
| 3:42 Atoq | "¿Derivación? ¿Qué derivación? Ah, *esa* derivación." |
| 3:50 Atoq | "Mañana la quito. Palabra de zorro." |
| 3:57 Chaski | "Mercado: bien. Ladera: peor." |
| 4:00 Illari | "¿Peor… por nosotros?" |

Tarjeta: *"Limpiar arriba no sirve si ensucias abajo."*

## Opcionales

- Página 3, fuga F3.
- **Gota del ingenio:** limpiar en orden R3 → R2 → R1.
- **Reto de Atoq:** 5 naranjas en la diana → regala un chullo ridículo para Chaski.

## Implementación

`Cargable`, `Lanzador` (parábola), `Contenedor` (tipo), `RejillaBasura` (cascada), `ToldoRebote`, `OlaPersecucion` (spline + rubber band), `Compuerta`. Piezas en pool; máximo 40 rigidbodies activos.

## Pruebas de aceptación

- [ ] CP‑05.1 Limpiar R1 con R2 sucia traslada piezas; R3→R2→R1 no traslada ninguna.
- [ ] CP‑05.2 La Ola es superable corriendo con 4 tropezones.
- [ ] CP‑05.3 Ningún residuo clave queda inalcanzable (reaparece en 2 s).
- [ ] CP‑05.4 La Ola alcanza ⇒ 1 choque y reinicio en el arranque, no en el nivel.
- [ ] CP‑05.5 60 FPS con 16 naranjas + ola.
- [ ] CP‑05.6 Toldo rebota siempre 2,4 ± 0,2 m.
