---
tags: [hasta-el-ultimo-barrio, nivel]
nivel: 10
escena: LVL_10_DepositoCentral
estado: diseño
---
# N10 · Depósito central — "Dos manos, un tanque"

| Dato | Valor |
|---|---|
| Objetivo base | Regular dos salidas que comparten el mismo tanque y mantener ambas por encima del mínimo |
| Verbo nuevo | **Regular** (dejar una válvula en el punto justo) |
| Duración | 5:00 |
| Tamaño | 30 × 30 m alrededor del tanque, más interior vertical de 8 m |
| Hora | 16:20, luz dorada baja |
| Emoción | Malabarismo frenético y satisfacción |
| En una frase | *Dos válvulas a catorce metros, un solo tanque y un pueblo entero llamando por radio.* |

## Historia de la escena

Con las llaves de Rumi, Illari entra al depósito. Ya nada está roto: hay agua. Entonces empiezan las **llamadas**. Todos quieren más, ahora. Atoq: "¡Hora punta!". Antuca no llama: hay que mirar su barra para saber que sufre. (Quien espera aprende a no pedir: es la página 5 hecha mecánica.)

Aquí se responde por fin la pregunta del juego: no falta agua, **falta acuerdo**. Illari, sola y corriendo entre dos volantes, empieza a notar que sola no se puede.

## Qué se aprende

- **Juego:** control fino, priorizar, anticipar.
- **Agua:** un recurso compartido: abrir una salida baja la otra; la salida alta (ladera + refugio) recibe menos con la misma apertura; la demanda cambia con la hora; regular no es "abierto/cerrado"; la cámara de aire absorbe el golpe.
- **Prueba:** imposible ganar con todo abierto (B queda en 17,0 de 20). Hay que **cerrar parcialmente A**, aunque A se queje.

## Mapa

```
            N
   ┌────────────────────────────┐
   │   barandal   escotilla E    │  y=8 techo del tanque
   │      ┌────────────┐         │
   │ J2 ● │   TANQUE   │ ● J3    │  r = 6 m, centro (15,0,17)
   │      │  (interior)│         │
   │      └──A──────B──┘         │  VA (8,1,12)   VB (22,1,12): 14 m
   │   Cám.A ◯      ◯ Cám.B      │  cámaras de aire (6,1,9) (24,1,9)
   │ J1 ●      PANEL      ● J4   │  panel (15,1,7) con dos barras gigantes
   │        INICIO (15,0,3)      │
   └────────────────────────────┘ X 0-30
```

| Elemento | Posición | Prefab |
|---|---|---|
| Tanque | 15, 0, 17 | `tanque` ×escala + anillo propio |
| VA, VB | (8,1,12) (22,1,12) | volantes grandes |
| Panel físico: dos **columnas de agua** de 3 m con raya de mínimo | 15, 1, 7 | `muro_panel_azul`, cilindros |
| Cámaras de aire | (6,1,9) (24,1,9) | nueva (cilindro + émbolo) |
| Juntas J1-J4 | perímetro | `acople` |
| Abrazaderas (estante) | 15, 0,8, 5 | `abrazadera_grande` |
| Obstáculos bajos entre VA y VB | franja central | `plataforma_media`, `tubo_largo` a 0,5 m |
| Atajo: tubo‑puente y toldo | z = 14 | `tubo_largo` a 2 m |
| Escotilla e interior | (15,8,17) | flotantes `palet` |
| Válvula de flotador (entrada) | (17,5,19) interior | `bomba_agua` / boya |
| Página 8 *La fuente* | interior, fondo del tanque, al bajar el nivel | — |
| Fuga F8 | 28, 3, 25 | — |
| Baterías ×2 | (2,0,20) (28,0,20) | `bateria` |
| Salida | 15, 0, 29 (tras el tanque) | — |

## Misión paso a paso

| Tiempo | Qué ocurre | Jugador |
|---|---|---|
| 0:00 | Entra. Abre VA y VB a fondo por instinto: las columnas suben… B no llega a la raya | "Pero si está todo abierto" |
| 0:30 | Chaski: "A bebe primero: está más cerca." Enseña *¿Qué pasaría si…?* (mantener Q en el panel: fantasmas) | Prueba simular |
| 0:50 | Cierra A hasta ~50 %: **B sube sola**. Momento eureka | Ve la relación |
| 1:00 | **Fase 1 · Normal.** Mantener ambas 12 s | Aprende a sostener |
| 1:25 | **Fase 2 · Hora punta abajo.** Atoq por radio. A pide 27 | Abrir A… sin ahogar B |
| 1:55 | **Giro:** un ariete revienta J1: mientras esté rota, se pierde caudal (Q −8). Coger abrazadera, correr, ponerla | Triángulo VA–VB–junta |
| 2:15 | Rumi por radio: "¿Y el corral?" → la **cámara de aire**: E cuando el pulso entra al anillo | Nueva habilidad |
| 2:30 | **Fase 3 · Punta arriba.** Nadie llama. La columna B baja **en silencio**. Hay que mirar | Lección de la página 5 |
| 3:00 | **Fase 4 · Tanque bajando.** Q 54. Hay que **entrar**: escotilla, escalera, saltar por palets flotantes y destrabar la boya de entrada mientras afuera las válvulas derivan | Plataformas dentro de un tanque oscuro que suena a catedral |
| 3:50 | Al fondo, con el nivel bajo, se ve la **página 8** y un tubo ancho que **no está en el plano**, hacia la plaza. Chaski: "Ese no tiene placa." (pista de la fuente) | Intriga |
| 4:00 | **Fase 5 · Doble punta (clímax).** Todos llaman a la vez. Dos pulsos seguidos. 15 s con ambas sobre el mínimo | Todo junto: correr, girar, amortiguar |
| 4:40 | Las dos columnas se quedan quietas. Zumbido armónico | Regalo: la luz dorada atraviesa las columnas y pinta el suelo de cian |
| 4:50 | Illari, sin aliento: "Dos. Y eran solo dos." Chaski: "Mañana son cinco." | Salida |

## Fases (modo Técnica) ✔

| Fase | Q | Mín A | Mín B | Sostener | Evento |
|---|---|---|---|---|---|
| 1 | 60 | 22 | 20 | 12 s | — |
| 2 | 60 | 27 | 20 | 12 s | Reventón J1 a los 6 s |
| 3 | 60 | 20 | 24 | 12 s | Pulso leve; **sin aviso de radio** |
| 4 | 54 → 60 | 22 | 20 | 10 s | Boya interior |
| 5 | 60 | 25 | 22 | 15 s | 2 pulsos, reventón J3 |

- El temporizador de "sostener" **no se reinicia** al salir del rango: retrocede a 1/3 de velocidad. Perdona tropiezos.
- Entre fases: cada válvula deriva ±8 % y hay 4 s de respiro.
- Si una columna pasa 20 s seguidos bajo el 60 % de su mínimo: el barrio se queda seco, −20 (cuenta como choque) y se reinicia **esa fase**.

## Lectura del panel

Cada columna tiene: agua (altura = caudal), raya de mínimo (con muesca física), banderita que sube al cumplir y silbido propio (A grave, B agudo). Se puede jugar **de espaldas, de oído**: cuando suenan las dos notas juntas en quinta, todo está bien. El color es redundante.

## Obstáculos

| ID | Parámetros |
|---|---|
| O22 Juntas | umbral 0,90; abrazadera la deja a 1,6 |
| O23 Deriva | ±8 % por fase + 0,5 %/s en la 5 |
| O24 Pulso | ventana de cámara 0,60 s |
| O01 Tapa saltarina | 1, en la fase 4, interior |
| O03 Chorro de junta rota | corta el camino directo VA–VB |

## Dificultad

| | Paseo | Técnica | Maestra |
|---|---|---|---|
| Mínimos | ×0,90 | ×1 | ×1,05 |
| Deriva | no | sí | +50 % |
| Ventana cámara | 0,96 s | 0,60 s | 0,48 s |
| Fases | 1-2-4-5 | 5 | 5 |
| Ajuste único posible | Sí | Sí (A ≈ 51 %, B 100 %) | No |

Punto de control: cada fase superada.

## Iluminación

Exterior: sol 24°, azimut 240°, `#FFDDA6`, 1,5. Sombras muy largas: la del tanque marca el tiempo, va girando 1° cada fase. Interior: casi negro (`#16242C`), un **haz** por la escotilla que rebota en el agua y dibuja cáusticas en el muro (cookie animada), linterna encendida. Contraste total entre el caos dorado de afuera y la paz oscura de adentro.

## Sonido

Música modular: A tiene el **bajo**, B tiene la **melodía**; cada una suena afinada solo si cumple. Interior: reverberación larga (4 s), gotas. Radio: balbuceos filtrados.

## Diálogos (radio)

| Momento | Texto |
|---|---|
| 0:32 Chaski | "A está cerca. A bebe primero." |
| 1:26 Atoq | "¡Hora punta, hora punta! ¡Las lechugas!" |
| 1:58 Illari | "¡Un brazo más! ¡Necesito un brazo más!" |
| 2:16 Rumi | "¿Y el corral, hija? ¿Para qué te dije lo del corral?" |
| 2:45 (si tarda) Chaski | "Nadie llama de arriba. Qué raro. O no tan raro." |
| 3:20 Illari (interior) | "Hola… *(hola, hola, hola)*" |
| 3:52 Chaski | "Ese tubo va a la plaza. Y no tiene placa." |
| 4:02 Todos | "¡Más!" · "¡Aquí también!" · "¡Técnica!" |
| 4:42 Illari | "Dos. Y eran solo dos." |
| 4:45 Chaski | "Luego son cinco. No quería decirlo hoy." |

Tarjeta: *"No falta agua. Falta acuerdo."*

## Opcionales

- Página 8, fuga F8.
- **Gota del ingenio:** superar la fase 3 sin que B baje nunca del mínimo más de 3 s.
- **Logro *Mano de agua*:** terminar sin mover ninguna válvula más de 10 % desde la fase 2.

## Implementación

`RedReparto` (cálculo, `Simular(aperturas)`), `PanelColumnas`, `FaseDeposito` (ScriptableObject con Q, mínimos, duración, eventos), `DerivaValvula`, `CamaraAire`, `JuntaDebil` + `Abrazadera`, `RadioLlamadas`, `NivelTanque`. El cálculo corre 10 veces/s y las columnas interpolan.

**Pruebas unitarias** (ya con valores esperados): todo abierto → A 37,4, B 17,0 (±0,1) · A 0,51, B 1,0, Q 60 → cumple fases 1, 2, 3 y 5; con Q 54, la 4.

## Pruebas de aceptación

- [ ] CP‑10.1 Todo abierto nunca cumple.
- [ ] CP‑10.2 Simular no altera el estado real y cuesta 0,5.
- [ ] CP‑10.3 De VA a VB corriendo ≤ 4 s por el suelo y ≤ 3,3 s por el atajo.
- [ ] CP‑10.4 Reventón sin reparar baja Q exactamente 8.
- [ ] CP‑10.5 Se completa solo de oído o solo de vista.
- [ ] CP‑10.6 8 de 10 jugadores explican por qué bajar A sube B.
