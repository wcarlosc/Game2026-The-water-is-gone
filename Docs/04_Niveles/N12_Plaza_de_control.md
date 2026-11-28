---
tags: [hasta-el-ultimo-barrio, nivel, final]
nivel: 12
escena: LVL_12_PlazaControl
estado: diseño
---
# N12 · Plaza de control — "Hasta el último barrio"

| Dato | Valor |
|---|---|
| Objetivo base | Equilibrar el reparto y confirmar el suministro simultáneo en los cinco puntos de servicio |
| Verbo nuevo | **Repartir y coordinar** (pedir a otros) |
| Duración | 6:00 |
| Tamaño | Plaza octogonal de 34 m, fuente al centro |
| Hora | 18:00 → 18:25, atardecer |
| Emoción | Todo: discusión, culpa, idea, peligro, abrazo |
| En una frase | *Cinco válvulas, una sola Illari y un toro en los tubos: solo se gana pidiendo ayuda.* |

## Historia de la escena

La plaza baja. La fuente que **nunca** dejó de funcionar. Todo el pueblo está ahí, discutiendo. Cada quien abre su válvula al máximo y los demás se quedan sin nada: el jugador ve, con personajes, lo que hizo con columnas en el 10.

Illari intenta arreglarlo sola corriendo entre cinco volantes. **No se puede** (por diseño y por matemática). Dos descubrimientos lo cambian todo:

1. **La fuente.** Con ella abierta, no hay ninguna combinación que alcance. El lujo de siempre, lo que nadie cuestionó porque siempre estuvo ahí, se llevaba más de un cuarto del agua.
2. **La confesión.** Mientras todos se culpan, Illari dice: "Yo firmé la V‑07 sin abrirla". Silencio. Atoq: "Yo la cerré de golpe." Quwi: "Yo no reclamé la manguera." Antuca: "Yo no reclamé nada." Rumi: "Yo cerré el puente." Uno por uno, **cada quien pone su mano en un volante**.

Entonces el Toro, que ha ido creciendo todo el día, viene por última vez. Y no se le combate: se le abre el corral.

## Qué se aprende

- **Juego:** dirigir, secuenciar, confiar.
- **Agua y ciudadanía:** con un recurso limitado, abrir todo es injusto; el más lejano y alto necesita **más apertura** para recibir lo mismo (equidad ≠ igualdad); los usos ornamentales compiten con los básicos y pueden **recircular**; el mantenimiento compartido sostiene el reparto; los cambios coordinados y lentos evitan el golpe.
- **Prueba:** poner las cinco válvulas **iguales** falla siempre (con las cinco al 100 %, 70 % o 50 %, la ladera queda por debajo). Hay que tratar distinto a los distintos.

## Mapa

```
                 N (fondo: lavadero en lo alto, se ve iluminarse)
            ┌───────────────────────────┐
         V3 ● LADERA (Antuca)           │
      ┌───┘      escalinata       └───┐
 V2 ● │ SALUD         ___        REFUGIO ● V4
 (Quwi)│            / F \        (Wayra y crías)
      │           | FUENTE|            │
      │            \___/  R palanca    │
 V1 ● │ MERCADO     PANEL    PUENTE  ● V5
(Atoq)└───┐        (mirador)     ┌───┘ (vecino del puente)
          └── CÁMARA DE AIRE (Rumi) ──┘
                 INICIO (17,0,2)
```

| Elemento | Posición (centro de plaza 17,0,17) | Prefab |
|---|---|---|
| Fuente y volante F | centro, volante al sur (17,1,13) | `fuente` |
| Palanca de recirculación R | (20,1,15), tapada con una lona | palanca |
| V1-V5 | a 12 m del centro, ángulos 215°, 160°, 90°, 20°, 325° | volantes con placa e instrumento |
| Panel: **mesa redonda de piedra** con cinco cuencos | (17,1,9) | nueva: cuencos que se llenan de verdad |
| Cámara de aire mayor ("el corral") | (17,0,5), anillo en piso de 3 m | nueva |
| V‑07 | (30,1,5) trabada, pared sureste | volante |
| Rejillas con chorros | 4, entre válvulas | `rejilla_suelo` |
| Puestos, bancos, gente | perímetro | Mercado, `banco_piedra` |
| Página 10 (en blanco) | en el casco | — |
| Baterías ×2 | (4,0,28) (30,0,28) | `bateria` |
| Salida | no hay: cinemática de cierre | — |

Distancias: de una válvula a la siguiente 8-13 m (2-3 s). De V1 a V4: 24 m (5,5 s): por eso sola no llega.

## Estructura en cuatro fases

### Fase 1 · "Cada quien jala" (1:15)

| Tiempo | Qué ocurre |
|---|---|
| 0:00 | Voces, gestos, la fuente cantando indiferente. Cinco cuencos: todos con la raya de su mínimo. Solo el del Mercado y (apenas) el del Refugio llegan |
| 0:15 | Objetivo: *"Que los cinco puntos reciban agua al mismo tiempo."* |
| 0:20 | Cada vez que Illari ajusta una válvula y se aleja, **su vecino la vuelve a abrir** (+10 % cada 4 s). Comedia de puertas: Atoq silba mirando al cielo |
| 0:55 | Los cuencos no cuadran. Se llenan a 1 o 2, nunca más de 3 a la vez |
| 1:10 | Chaski simula a solas 100 000 combinaciones en 2 s: "Ninguna. Ni una." |

### Fase 2 · "Lo que siempre estuvo ahí" (1:15)

| Tiempo | Qué ocurre |
|---|---|
| 1:15 | Pulso desde la mesa: aparece un **sexto tubo** que nadie dibujó, el que se vio en el tanque. Termina en la fuente |
| 1:30 | Girar F: está durísima (10 años). Al cerrarla, la plaza **enmudece**. Todos se voltean. Gritos: "¡La fuente no!" |
| 1:40 | Los cinco cuencos **suben**. Los gritos se apagan mirando el agua |
| 1:50 | Uma: "¿Y si la fuente toma su propia agua?" → lona, palanca R: **recirculación**. La fuente vuelve a cantar, sin quitarle a nadie |
| 2:05 | Ahora sí existe solución, pero los vecinos siguen jalando. Discusión: "¿Quién rompió el tubo?" |
| 2:15 | **Confesión** (según la hoja del nivel 11). 25 s, la única escena larga del juego sin control. Se puede saltar |

### Fase 3 · "La faena" (1:50)

Los vecinos **toman su válvula**. Cambia el juego: Illari ya no gira, **pide**.

- Acercarse a un vecino y E: aparece el arco con la apertura; se marca la deseada con A/D; el vecino la ejecuta **a su manera**:

| Vecino | Estilo | Velocidad | Detalle |
|---|---|---|---|
| Atoq (Mercado) | Impulsivo | 0,60/s | Si el cambio es > 30 % de una vez: **ariete**. Pedir en dos pasos |
| Quwi (Salud) | Exacta | 0,35/s | Clava el valor |
| Antuca (Ladera) | Lenta y segura | 0,15/s | Tarda: pedir **primero** |
| Wayra y crías (Refugio) | Por turnos | 0,20/s | Amortigua: un pulso que pasa por aquí pierde 30 % extra |
| Vecino del puente | Dudoso | 0,30/s | Se queda 5 % corto; saludarlo (T) lo anima y corrige |

- También se puede pedir desde el centro con **silbido** (Q corto): todos miran a Illari y se elige con la cruceta/1‑5: más lento de aprender, más rápido de usar.
- La mesa permite *¿Qué pasaría si…?* (0,5 u).
- Meta: los cinco cuencos sobre el mínimo **a la vez** durante 8 s. Al lograrlo suena el tema completo por primera vez… y se corta: *tac, tac, TAC*.

### Fase 4 · "El Toro" (1:40)

El golpe de ariete de la madrugada sigue rebotando en la red y cada cambio lo alimentó. Viene por la principal. **Tres embestidas:**

| Embestida | Qué pasa | Qué hace Illari |
|---|---|---|
| **1** | El pulso recorre V1→V5, desajusta las dos que elige (±15 %), revienta una junta | Llega al corral (cámara de aire) a tiempo: ventana 0,45 s. Reajusta con dos vecinos |
| **2** | Viene desde dos lados; las rejillas lanzan chorros verticales: se usan de **ascensor** para llegar por arriba (inversión final) | Corral + chorro + reajuste de Atoq en dos pasos |
| **3** | El corral solo no basta: hay que abrir la **V‑07** con la propia mano. Está trabada | **Mantener y alternar** (técnica experta de la válvula táctil), mientras cada vecino grita su nombre y sostiene. Cada grito suma fuerza: la barra sube con los cinco |

La V‑07 se abre: no hay explosión. El pulso rojo entra al corral, da una vuelta, **baja el ritmo**, se vuelve cian y sale mansamente hacia la fuente. Por un instante, en el agua de la fuente, la silueta de un toro que bebe. Tito: "Torito."

| Tiempo | Final |
|---|---|
| 5:30 | Los cinco cuencos llenos. 10 s de sostener **sin hacer nada**: solo mirar. El control sigue activo: se puede saludar a todos |
| 5:45 | En la ladera, arriba, se enciende la luz del lavadero |
| 5:55 | Cinemática de cierre → [Cinemáticas](../05_Sistemas/Cinematicas.md) |

## Números ✔

Tablas, soluciones y umbrales: [Red de agua y energía § Nivel 12 · cinco puntos y la fuente](../05_Sistemas/Red_de_agua_y_energia.md).

- Inicio de la fase 1: todas al 100 %, fuente 100 % → Mercado 19,9 · Salud 16,6 ✗ · Ladera 7,7 ✗ · Refugio 12,4 · Puente 10,0 ✗ (con 9 fugas selladas; con 0: 19,2 · 16,0 · 7,4 · 12,0 · 9,6).
- Fuente cerrada, todo abierto: 27,8 · 23,2 · 10,7 ✗ · 17,4 · 13,9 ✗. **Casi**: es la trampa amable.
- Una solución: 40 % · 50 % · 100 % · 50 % · 70 %.
- El redondeo del panel muestra enteros, pero el cumplimiento usa decimales con tolerancia de 0,1 para que un 13,95 no frustre.

> **Ajuste fino:** el Refugio, con 0 fugas selladas, arranca en 12,02 (mínimo 12). Se considera cumplido: en la fase 1 se ven dos cuencos llenos en ambos casos.

## Si el jugador falla

| Falla | Consecuencia |
|---|---|
| Un cuenco < 60 % del mínimo por 25 s (fases 3-4) | −20, vuelve al inicio de la fase |
| Embestida sin amortiguar | −20, dos válvulas desajustadas, sigue |
| Reventón a < 1,2 m | −20, reaparece en el corral |
| Batería a 0 | Reinicia el nivel **desde la última fase** (única excepción a favor del jugador: es el final) |
| 5 choques | Igual: desde la última fase |

## Obstáculos

| ID | Parámetros |
|---|---|
| O23 Deriva | fase 1: vecinos +10 %/4 s; fase 4: ±15 % por embestida; con vecino sujetando: 0 |
| O24 Embestida | 12 m/s; tres patrones |
| O22 Juntas | 4, umbral 0,90; con abrazadera del nivel 10 si quedó batería |
| O03 Chorros de rejilla | 1,2/2,0 s, empuje vertical |

## Dificultad

| | Paseo | Técnica | Maestra |
|---|---|---|---|
| Mínimos | ×0,90 | ×1 | ×1,05 |
| Ventana del corral | 0,72 s | 0,45 s | 0,36 s |
| Vecinos desobedecen en fase 3 | no | a veces (10 %) | 20 % |
| Embestidas | 2 | 3 | 3 |
| Flechas de ayuda | al 2.º intento | al 5.º | no |

Puntos de control: inicio de cada fase.

## Iluminación

El atardecer **avanza con las fases**, no con el reloj:

| Fase | Sol | Color | Intensidad | Cielo |
|---|---|---|---|---|
| 1 | 16° | `#FFB878` | 1,30 | Naranja claro |
| 2 | 12° | `#FFA768` | 1,20 | Naranja |
| 3 | 8° | `#FF9A5C` | 1,10 | Naranja‑rosa |
| 4 | 4° | `#F0785A` | 0,85 | Rosa‑violeta; sombras enormes, parecen cuernos |
| Final | 6° | `#FFB070` | 1,25 | El sol "vuelve" por un hueco de nubes |

Al enmudecer la fuente la luz **no** cambia: cambia el sonido. Cada cuenco lleno enciende los faroles de **su barrio** en la ladera del fondo: cinco racimos de luces cálidas. Con los cinco, el pueblo entero está encendido.

## Sonido

Fase 1: los cinco instrumentos compiten, desafinados, en distinto tempo. Fase 2: silencio de la fuente (2 s, el mayor silencio del juego). Fase 3: cada cuenco que cumple **afina y sincroniza** su instrumento; con los cinco, el tema completo. Fase 4: cascos como percusión; en la tercera embestida, el coro de vecinos **es** la música. Final: la nana de Wayra con todos los instrumentos.

## Diálogos

| Momento | Texto |
|---|---|
| 0:03 Todos | "¡La ladera gasta mucho!" · "¡El mercado nos roba!" · "¡Los del puente ni pagan!" |
| 0:25 Atoq | *(gira, silba)* "¿Yo? Nada. Viento." |
| 1:12 Chaski | "Probé cien mil formas. Ninguna. Ni una." |
| 1:18 Illari | "Entonces falta una que no estoy mirando." |
| 1:33 Vecino | "¡La fuente no! ¡Siempre estuvo!" |
| 1:36 Antuca | "Por eso mismo." |
| 1:52 Uma | "¿Y si la fuente toma su propia agua?" |
| 2:15 Illari | "Yo firmé la V‑07. Sin abrirla. Tenía prisa." |
| 2:20 Atoq | "Yo la cerré de golpe. No sabía que se oía tan lejos." |
| 2:23 Quwi | "Yo no reclamé la manguera." |
| 2:26 Rumi | "Yo cerré el puente. Por unos días." |
| 2:29 Antuca | "Yo no reclamé nunca. Hoy sí reclamo." *(pone las manos en el volante)* |
| 2:35 Illari | "No puedo sola. ¿Me ayudan?" |
| 3:55 Chaski | "Cinco de cinco. Cinco de… oh, no." |
| 4:00 Rumi | "Ábrele el corral, hija." |
| 5:05 Todos, uno a uno | "¡Mercado!" "¡Salud!" "¡Ladera!" "¡Refugio!" "¡Puente!" |
| 5:24 Tito | "Torito." |
| 5:32 Illari | "Revisado." *(sonríe)* "Esta vez, de verdad." |

## Opcionales

- **Gota del ingenio:** completar la fase 3 sin provocar ningún ariete.
- **Logro *Nadie al final*:** Ladera es el primer cuenco en cumplir.
- **Logro *Equidad*:** diferencia entre el mayor y el menor sobrante ≤ 2 unidades.

## Implementación

`PlazaControl` (máquina de 4 fases), `RedReparto` (6 salidas), `VecinoValvula` (estilo en ScriptableObject), `PeticionApertura` (UI de arco), `MesaCuencos`, `FuenteRecirculacion`, `ToroEmbestida` (recorrido por grafo), `CamaraAire`, `V07`, `ConfesionVariante` (lee el estado del nivel 11), `FarolesBarrio`.

**Pruebas unitarias:** todo abierto con y sin fuente (valores de arriba ±0,1); fuente ≥ 30 % → ninguna solución en malla 10 %; 40/50/100/50/70 con fuente 0 → cumple para n = 0…9.

## Pruebas de aceptación

- [ ] CP‑12.1 Con la fuente abierta no existe solución (prueba automática).
- [ ] CP‑12.2 La solución ejemplo cumple con 0 y con 9 fugas selladas.
- [ ] CP‑12.3 Los cinco iguales fallan al 100, 70 y 50 %.
- [ ] CP‑12.4 Un cambio de Atoq > 30 % genera ariete; dos de ≤ 30 % no.
- [ ] CP‑12.5 Las tres variantes de confesión se reproducen y se pueden saltar.
- [ ] CP‑12.6 La fase 4 es superable en Paseo por alguien que no juega (prueba con 3 personas).
- [ ] CP‑12.7 Al cumplir, se carga `CIN_Cierre` sin zona de salida.
