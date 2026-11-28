---
tags: [hasta-el-ultimo-barrio, nivel]
nivel: 11
escena: LVL_11_CruceDistribucion
estado: diseño
---
# N11 · Cruce de distribución — "Que aguante"

| Dato | Valor |
|---|---|
| Objetivo base | Conectar los ramales recuperados y habilitar una ruta de respaldo |
| Verbo nuevo | **Construir la red** (y deslizarse por ella) |
| Duración | 5:20 |
| Tamaño | 36 × 32 m en tres terrazas (0, 3 y 6 m) unidas por canaletas |
| Hora | 17:20, tarde dorada‑naranja |
| Emoción | Ingenio, velocidad, confesión |
| En una frase | *Armas tu propia red con tres tubos, y luego te la rompen a propósito mientras bajas en tobogán.* |

## Historia de la escena

Los ramales funcionan, pero cada barrio cuelga de **un solo tubo**. Si uno falla, vuelve a pasar lo de esta madrugada. Rumi dejó aquí tres piezas de respaldo y un reto: "Arma algo que aguante que le rompan cualquier cosa". Alcanza para tres enlaces, no para todos.

En el muro del fondo está la copia de los registros. Con la página 9 (o en la tableta, si no la halló) Illari ve su propia letra: *V‑07. Revisada. Illari.* Breve escena **jugable** y silenciosa: el jugador puede arrancar la hoja, guardarla o dejarla. **No cambia el final: cambia quién lo cuenta** (ver abajo). Se oyen los cascos. Illari: *"Fui yo."* Chaski tarda dos segundos en contestar: *"Fuiste una de varios. Pero sí."*

## Qué se aprende

- **Juego:** diseñar, predecir, reaccionar.
- **Agua / sistemas:** punto único de falla, redundancia, red en **anillo** frente a red en árbol; con recursos limitados, hay que elegir dónde poner el respaldo.
- **Prueba:** el juego rompe **cada uno** de los tubos (los 10). Solo 5 de las 20 combinaciones de 3 enlaces aguantan todo. Se puede ganar con una red que aguante las tres fallas sorteadas, pero solo las cinco dan la gota.

## Mapa

```
 y=6  TERRAZA ALTA (z 22-32):   L (6,6,28)    R (18,6,30)    U (30,6,28)
                                 │  canaleta C1 ↘      ↙ canaleta C2
 y=3  TERRAZA MEDIA (z 12-22):  J2 (20,3,18)   registro/muro (34,3,16)
                                 ↘ canaleta C3
 y=0  TERRAZA BAJA (z 0-12):    J1 (12,0,8)  M (4,0,6)  S (22,0,4)
       INICIO (2,0,2)           D depósito (34,0,10)    SALIDA (18,0,0)
```

| Elemento | Posición | Prefab |
|---|---|---|
| Nodos M, S, L, R, U | ver mapa | pilar con placa y ventanilla de agua |
| Uniones J1, J2 | (12,0,8) (20,3,18) | `y`, `te` (la Y con volante de la lámina es J2) |
| Huecos de enlace (6): M‑S, M‑L, S‑R, R‑U, L‑U, J1‑U | tubos a medias entre nodos | contorno ámbar |
| Piezas de respaldo ×3 | (2,0,10) (16,3,14) (33,6,24) | `tubo_largo` con `codo_45` |
| Canaletas C1, C2, C3 | 6→3, 6→3, 3→0 (22 m c/u) | nueva (semitubo) |
| Elevador por rueda | (10,0→6,20) | rueda hidráulica + `plataforma_1n` |
| Válvulas de cruce X1-X3 | una por pieza colocada | volante |
| Consola de prueba | 14, 3, 13 | `consola` |
| Registro V‑07 | 34, 3, 16 | `muro_panel_azul` + papeles |
| Página 9 *V‑07* | 34, 3, 16 | — |
| Fuga F9 | 1, 6, 30 | — |
| Baterías ×2 | (28,3,20) (18,6,26) | `bateria` |
| Salida | 18, 0, 0 | — |

## Misión paso a paso

| Tiempo | Qué ocurre | Jugador |
|---|---|---|
| 0:00 | Cinco fuentecitas fluyen, una por barrio. Bonito. Chaski: "¿Y si…?" y **apaga D‑J2 tres segundos**: tres barrios secos de golpe | Entiende la fragilidad |
| 0:25 | Objetivo: *"Tres piezas. Que ningún barrio dependa de un solo tubo."* La tableta muestra el grafo dibujado con crayón por Tito | Lee |
| 0:35 | Sube por el elevador y descubre las **canaletas**: 22 m de tobogán a 8-10 m/s con tres carriles | ¡Wiii! Es el medio de transporte del nivel |
| 1:00 | Recoge y coloca piezas (E, giro de 90° con A/D hasta encajar, clic metálico). Se pueden retirar y cambiar gratis | Diseña |
| 2:00 | Consola: **prueba en seco** (gratis): elige un tubo y ve quién se seca. Ilimitada | Experimenta |
| 2:40 | Registro V‑07. Escena | Silencio |
| 3:10 | **Giro:** "Prueba real". El Toro corre por la red y rompe **tres tubos, uno a la vez**. Cuando uno cae, hay 14 s para girar la válvula de cruce X que corresponde | Comprende que construir no basta: hay que **activar** |
| 3:20 | **Clímax · Falla 1** (terraza alta): corre y gira X | — |
| 3:45 | **Falla 2** (media): canaleta C1 con agua creciendo detrás (O09, 4,4 m/s), rejas altas/bajas, compuerta que baja | Persecución + decisión de carril |
| 4:15 | **Falla 3** (baja): C3, dos válvulas seguidas | Aterriza en el agua, gira, salta, gira |
| 4:45 | La red aguantó tres golpes sin que se apagara ninguna fuentecita. Los tres tubos, ya parchados por los vecinos, gotean inofensivos | Orgullo enorme |
| 5:00 | Los vecinos, desde arriba, aplauden. Antuca grita por primera vez en el juego: "¡Bieeen!" | Regalo |
| 5:10 | Illari: "Ahora la plaza. Y ahora lo cuento." | Salida |

## La red y sus soluciones ✔

Grafo y combinaciones en [Red de agua y energía § Red de respaldo (nivel 11)](../05_Sistemas/Red_de_agua_y_energia.md). Las cinco redes completas:

1. M‑S, M‑L, R‑U
2. M‑S, S‑R, L‑U
3. M‑L, S‑R, R‑U
4. M‑L, S‑R, L‑U
5. M‑L, S‑R, J1‑U

**Pista natural:** cada barrio tiene un solo tubo; con tres piezas que tienen dos puntas cada una hay seis puntas para cinco barrios: **cada barrio debe tocar al menos una pieza**. Chaski lo dice solo si se piden pistas.

### Sorteo de fallas

> **Importante ✔:** una red sin punto único de falla aguanta **cualquier rotura, pero una a la vez**. Se comprobó que ninguna de las cinco soporta tres roturas simultáneas en todos los sorteos. Por eso, mientras Illari corre hacia la siguiente, **los vecinos parchan el tubo anterior** (se les ve llegar con sogas y abrazaderas; tardan 6 s) y la falla nueva solo empieza cuando el anterior está reparado. También es el primer ensayo de la faena del 12.

Tres tubos de los 7 originales, uno por terraza (alta: J2‑L, J2‑R o J2‑U; media: D‑J2; baja: J1‑M, J1‑S o D‑J1), semilla fija por partida. Si la red del jugador no lo soporta, el barrio afectado se seca: −20 y se repite esa falla **tras poder reacomodar una pieza**. Nunca bloquea.

Con válvulas de cruce: la pieza colocada está **en reserva** (cerrada) hasta girar su X. Regla para saber cuál: la X del enlace que reconecta el barrio seco **parpadea y suena** en Paseo; en Técnica, hay que deducirla del plano.

## Escena de la hoja (V‑07)

| Acción del jugador | Consecuencia en el nivel 12 |
|---|---|
| Se lleva la hoja (E) | Illari la muestra y confiesa antes de que nadie pregunte |
| La deja | Uma la encuentra y pregunta en voz alta: "¿Esto qué dice?"; Illari confiesa |
| La arranca y la guarda sin leer (mantener E) | En la plaza se le cae del casco. Rumi la recoge. Silencio. Illari confiesa |

Las tres llegan a la confesión: el juego cree en ella. Lo que cambia es el coraje. El logro *De frente* es para la primera.

## Obstáculos

| ID | Parámetros |
|---|---|
| O26 Canaleta con rejas | 8-10 m/s, 3 carriles, una reja cada 3 m, aviso 0,7 s |
| O09 Agua que persigue | 4,4 m/s en pasarela, 9,5 en canaleta |
| O25 Compuerta | 4 s |
| O02 Chorro barredor | terraza media |
| O05 Bidón | canaleta C2, 1 cada 5 s |
| O24 Pulso | 3 guiados; ventana 0,50 s si hay cámara cerca |

## Dificultad

| | Paseo | Técnica | Maestra |
|---|---|---|---|
| Tiempo por falla | 22 s | 14 s | 11 s |
| Pista de X correcta | Sí | No | No |
| Fallas | 2 | 3 | 3 + una cuarta sorpresa |
| Rejas en canaleta | 3 | 5 | 7 |

Puntos de control: consola, inicio de cada falla.

## Iluminación

Tarde (valor base de [Iluminación](../03_Arte_y_sonido/Iluminacion.md)): sol 30°→22° durante el nivel, azimut 255°, `#FFD7A0`→`#FFC27E`, 1,4. Muro de ladrillo encendido en naranja frente a sillar rosado, como en la lámina. La escena de V‑07 ocurre en **sombra azul**, el único lugar frío del nivel: Illari queda a contraluz. En las canaletas, franjas de sol alternadas a 4 Hz como máximo reducidas por velocidad (fotosensibilidad: sombras suaves, sin parpadeo duro).

## Sonido

Capa: **todas las anteriores** por primera vez, pero sin melodía principal. Cada barrio vivo toca su instrumento (charango, bombo, quena, voces, zampoña). Al romper un tubo **se calla el instrumento de los barrios secos**: se oye la falla. Escena V‑07: todo se apaga, solo gotas.

| Barrio | Instrumento |
|---|---|
| Mercado | Quena y palmas |
| Salud | Bajo y reloj |
| Ladera | Bombo |
| Refugio | Voces |
| Puente | Zampoñas |

## Diálogos

| Momento | Texto |
|---|---|
| 0:06 Chaski | "Todo funciona. Permiso." *(apaga)* "Ya no." |
| 0:27 Rumi (radio) | "Arma algo que aguante que le rompan lo que sea." |
| 0:40 Illari | "¿Esto es… un tobogán?" · Chaski: "Es una canaleta. ¡Pero sí!" |
| 2:05 Chaski | "Prueba en seco: gratis. Prueba en mojado: cara." |
| 2:42 Illari | "Es mi letra." |
| 2:50 Illari | "Fui yo." · *(2 s)* · Chaski: "Fuiste una de varios. Pero sí." |
| 3:12 Chaski | "Viene. Y esta vez lo invitamos." |
| 4:47 Antuca | "¡Bieeen!" · Illari: "¿Esa fue doña Antuca?" |
| 5:10 Illari | "Ahora la plaza. Y ahora lo cuento." |

Tarjeta: *"Una red no es fuerte por no romperse. Es fuerte porque rota, sigue."*

## Opcionales

- Página 9, fuga F9.
- **Gota del ingenio:** construir una de las cinco redes completas.
- **Reto:** bajar C1, C2 y C3 sin tocar una reja (logro *Vizcacha voladora*).

## Implementación

`GrafoRed` (BFS y búsqueda de puentes), `HuecoEnlace`, `PiezaRespaldo`, `ConsolaPrueba`, `GestorFallas`, `Canaleta` (spline con 3 carriles, estado `Deslizando` del jugador), `ValvulaCruce`, `EscenaV07`.

**Pruebas unitarias:** red base → 7 puentes; con cada una de las 5 soluciones → 0 puentes; las otras 15 combinaciones de 3 → ≥ 1 puente.

## Pruebas de aceptación

- [ ] CP‑11.1 Los resultados de la consola coinciden con el BFS para las 20 combinaciones.
- [ ] CP‑11.2 Toda falla es superable con cualquiera de las 5 redes en ≤ 14 s.
- [ ] CP‑11.3 Retirar una pieza no pierde batería ni puntaje.
- [ ] CP‑11.4 No se puede salir de la canaleta ni caer del mundo.
- [ ] CP‑11.5 Las tres variantes de V‑07 guardan su estado para el nivel 12.
- [ ] CP‑11.6 8 de 10 jugadores explican por qué un anillo aguanta más que un árbol.
