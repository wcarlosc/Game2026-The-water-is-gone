---
tags: [hasta-el-ultimo-barrio, nivel]
nivel: 6
escena: LVL_06_CentroSalud
estado: diseño
---
# N06 · Centro de salud — "Respira. Ahora corre."

| Dato | Valor |
|---|---|
| Objetivo base | Conectar el tanque de reserva y cruzar el patio evitando los carros de mantenimiento |
| Verbo nuevo | **Arrastrar la manguera** |
| Duración | 4:30 |
| Tamaño | 30 × 26 m, patio con 3 carriles |
| Hora | 11:00, sol duro |
| Emoción | Coordinación bajo presión, con humor de hospital |
| En una frase | *Cruza un patio de carros locos arrastrando una manguera de 36 metros que se enreda en todo.* |

## Historia de la escena

El centro de salud tiene un tanque de reserva lleno… y **sin manguera**: la prestaron hace un año. Quwi, diminuta y mandona, encontró tres pedazos viejos en el depósito. Los carros automáticos de mantenimiento siguen su rutina porque "el técnico que los programaba se jubiló" y nadie sabe apagarlos. El esterilizador necesita agua **antes** de la próxima atención.

Humor: los carros son muy educados. Dicen *"con permiso"* justo antes de atropellarte.

Nadie muere ni corre peligro en pantalla: la tensión es que **Quwi no puede trabajar**. Importa, pero no es morboso.

## Qué se aprende

- **Juego:** planificar una ruta, leer ciclos, prioridades.
- **Agua:** un servicio esencial necesita **reserva y prioridad**; una reserva que nadie revisa no es reserva; la longitud y los quiebres de una manguera reducen el caudal.
- **Prueba:** hay tres rutas; la corta tiene 4 quiebres y entrega menos que el mínimo. La que funciona es **más larga, pero con menos quiebres**.

## Mapa

```
 Z=26 ┌──────[ CLÍNICA ]──────┬─TANQUE─┐
      │  puerta E1 (esteriliz.)│ (26,1,22)
 Z=20 │ o poste    o poste     │ ||tubo │
      │========= carril 3 =====│========│  → 4,0 m/s
 Z=14 │   jardinera   semáforo │        │
      │========= carril 2 =====│========│  ← 3,0 m/s
 Z=9  │ banco   o poste        │ ||  depósito (28,0,8)
      │========= carril 1 =====│========│  → 2,5 m/s
 Z=3  │ INICIO (4,0,2)  palanca P1        S (1,0,24) al oeste
      │                      B0 (26,0.8,4) │  Salida: (1,0,24), al oeste
      └────────────────────────┘ X 0-30
```

| Elemento | Posición | Prefab |
|---|---|---|
| Clínica | 8-20, 0, 24 | `clinica` |
| Tanque (como en la lámina) | 26, 1, 22 | `tanque` |
| Bajante del tanque y **boca B0**, al sur, del otro lado de los carriles | 26, 0,8, 4 | `tubo_largo` ×9, `codo_90` |
| Toma E1 (esterilizador) | 9, 1, 22 | `acople` + foco |
| Postes (doblan manguera) | (6,20) (14,20) (10,10) (18,16) | `pilar` |
| Tramos de manguera H1, H2, H3 (12 m cada uno) | depósito (28,0,8) · banco (4,0,10) · jardinera (12,0,14) | nuevo |
| Palancas semáforo P1, P2 | (14,0,3), (20,0,14) | palanca + `barrera` |
| Carros ×3 (+1 en alarma) | carriles | `carretilla` + `caja_herramientas` |
| Rampa del carro lento | carril 1 | `rampa_media` |
| Página 4 *La manguera* | 20, 3,5, 25 (techo, por carro y toldo) | — |
| Fuga F4 | 29, 1, 14 | — |
| Batería | 22, 0,5, 11 entre carriles | `bateria` |
| Salida | 1, 0, 24 | — |

## Misión paso a paso

| Tiempo | Qué ocurre | Jugador |
|---|---|---|
| 0:00 | Quwi desde la puerta con reloj: "Cuatro minutos. Yo tengo tres." | Observa 3 carriles |
| 0:15 | Carril 1, lento | Cruza; primer "con permiso" |
| 0:35 | **H1** en el depósito. Se engancha a la cintura: peso y cuerda real | Aprende a arrastrar |
| 1:00 | Conecta H1 a B0 y camina: un carro **pisa** la manguera, se infla como globo detrás y suelta un eructo de agua | Ríe, aprende a pasarla cuando no hay carro |
| 1:20 | H2 y H3: acoples con **giro** (válvula táctil corta de 0,8 s) mientras viene un carro | Riesgo/tiempo |
| 1:50 | **Giro:** con H1+H2+H3 por el camino corto, E1 recibe un hilito: 4 quiebres. Quwi: "¿Eso es agua o es una promesa?" | Debe deshacer quiebres: rodear postes al revés |
| 2:30 | Palancas-semáforo: P1 **detiene el carril 2, pero acelera el 3** (comparten motor). P2 al revés | Decide cuál le conviene. Primer reparto del juego: *lo que le quitas a uno se lo das a otro* |
| 3:10 | **Clímax: alarma.** Luz, sirena suave, los carros entran en "modo prioridad": +40 % de velocidad y un cuarto carro en diagonal. 45 s para conectar el último acople | Cruza los 3 carriles con la manguera, usa el techo del carro lento como plataforma |
| 3:50 | Conecta E1 y abre: el agua viaja por la manguera **bulto a bulto**, como serpiente que tragó una pelota | Mira con gusto |
| 4:00 | Esterilizador: lucecita verde, *ding*. Quwi se quita el reloj | Regalo: los carros forman fila y tocan campanitas |
| 4:15 | SALUD ✔. Quwi promete revisar la reserva cada mes: lo anota en la pared | Salida |

## Manguera: reglas

```
caudal = 100 − 15 × quiebres − 2 × (metros − 30, si > 30) − 30 × carros_encima
mínimo de E1 = 60
```

Quiebre = ángulo menor de 100° alrededor de un poste. Ruta corta en diagonal (25 m, entre los postes): 4 quiebres → 40 ✗. Ruta oeste (33 m): 2 quiebres → **64** ✔. Ruta perfecta (28 m, por el este y frente a la clínica): 1 quiebre → 85 ✔ (gota del ingenio). Se muestra como grosor de la manguera, no como número.

## Obstáculos

| ID | Carro | Vel. | Ciclo | Aviso |
|---|---|---|---|---|
| O10a | Lento con rampa (te puedes subir) | 2,5 | 9 s | campanilla |
| O10b | Medio | 3,0 | 7 s | "con permiso" 0,9 s |
| O10c | Rápido | 4,0 | 6 s | luz + línea en piso |
| O10d | Diagonal (alarma) | 3,5 | 8 s | sirena corta |
| O06 | Charco de jabón junto a la clínica | — | — | burbujas |

En alarma: ×1,4. Si P1 está activa: carril 2 parado, carril 3 ×1,3.

## Dificultad

| | Paseo | Técnica | Maestra |
|---|---|---|---|
| Velocidad de carros | ×0,75 | ×1 | ×1,1 |
| Tiempo de alarma | sin límite | 45 s | 38 s |
| Mínimo E1 | 50 | 60 | 70 |
| Agotar la alarma | — | Se repite la alarma, sin choque | −20 |

Puntos de control: inicio, B0, acople H2.

## Iluminación

Mediodía: sol 62°, `#FFF6E2`, intensidad 1,75; sombras cortas y duras. El patio blanco **deslumbra** (exposición +0,1); la sombra bajo los toldos es refugio visual de los espacios seguros. En la alarma: dos luces ámbar giratorias (nunca rojas a pantalla completa) y el ambiente baja −0,2.

## Sonido

Capa musical: **bajo y reloj** (tic‑tac en negras). Cada carro tiene su nota de campanilla: se pueden esquivar **de oído**. El caudal en la manguera suena como gorgoteo cuya altura sube con el porcentaje.

## Diálogos

| Momento | Texto |
|---|---|
| 0:02 Quwi | "Tienes cuatro minutos. Yo tengo tres." |
| 0:16 Carro | "Con permiso." *(choque)* "Gracias." |
| 0:40 Illari | "¿Quién se llevó la manguera?" · Quwi: "Una fiesta. Buenísima, dicen." |
| 1:55 Quwi | "¿Eso es agua o es una promesa?" |
| 2:32 Chaski | "Si frenas a uno, corre el otro. Es casi filosofía." |
| 3:10 Quwi | "Respira. Ahora corre." |
| 4:02 Quwi | "Sin agua no puedo esterilizar el instrumental. Ahora sí. Siguiente." |
| 4:10 Illari | "Gracias." · Quwi: "No me agradezcas. Revísala cada mes." |

Tarjeta: *"Una reserva que nadie revisa es solo un adorno."*

## Opcionales

- Página 4, fuga F4.
- **Gota del ingenio:** manguera con un solo quiebre.
- **Secreto:** viajar 20 s sin bajar del carro lento (logro *Pasajera frecuente*).

## Implementación

`MangueraVerlet` (24 nudos, 8 iteraciones, colisión por esferas contra postes), `CarroSpline` (SplineAnimate + `PeligroMovil`), `SemaforoCruzado`, `TomaServicio`, `AlarmaNivel`. Los carros detectan a Illari con trigger propio delantero (CharacterController quieto no dispara hit). Los carros **empujan** si chocan por el lado (no choque) y golpean solo de frente.

## Pruebas de aceptación

- [ ] CP‑06.1 La manguera no atraviesa postes ni vibra en reposo.
- [ ] CP‑06.2 Con 4 quiebres el caudal es < 60; con 2 quiebres y ≤ 33 m es ≥ 60.
- [ ] CP‑06.3 P1 detiene el carril 2 y acelera el 3; P2 a la inversa.
- [ ] CP‑06.4 Siempre existe ventana ≥ 1,4 s para cruzar cada carril, incluso en alarma.
- [ ] CP‑06.5 Illari quieta es golpeada por un carro de frente.
- [ ] CP‑06.6 La alarma agotada no deja el nivel bloqueado.
