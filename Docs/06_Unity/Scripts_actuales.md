---
tags: [the-water-is-gone, unity, scripts]
estado: implementado
---
# Scripts y sistemas (código actual)

Lo que **ya existe** en `Assets/Scripts`. Implementa [Reglas de juego](../05_Sistemas/Reglas_de_juego.md) para los niveles 1-2 y el prototipo de la vizcacha. Los valores se cambian en el Inspector. Lo que falta: [Niveles 3-12 · Implementación](N03-N12_Implementacion.md).

## `GameManager` (Core)

- Persistente (`DontDestroyOnLoad`). Se crea solo la primera vez que se pide.
- Guarda `EnergiaSobrante`, `NivelActual` y el puntaje de cada nivel.

## `LevelManager` (Core)

Uno por escena, en `Sistemas/LevelManager`.

| Campo | Valor | Regla |
|---|---|---|
| `energiaBase` | 10 | Energía inicial = base + sobrante del nivel anterior |
| `puntajeInicial` | 100 | |
| `puntosPorChoque` | 20 | |
| `choquesParaReiniciar` | 5 | El quinto choque reinicia |
| `objetivo` | texto | Se muestra al empezar |
| `siguienteEscena` | vacío | Vacío = siguiente índice en Build Profiles |

- **Reinicio** (5 choques o sin energía): mensaje, espera 2,5 s y recarga la escena con la energía con que se empezó.
- **Fin**: guarda energía sobrante y puntaje, muestra la tarjeta 4 s y carga el siguiente nivel.

## `DronController` (Dron)

| Campo | Valor | Notas |
|---|---|---|
| `fuerzaImpulso` | 3 | `AddForce(dir * 3, Impulse)` por pulsación |
| `gravedad` | 2,5 m/s² | Gravedad leve (decisión tomada) |
| `dampingLineal` | 0,3 | Inercia; para frenar hay que dar un impulso contrario |
| `velocidadMaxima` | 7 m/s | |
| `consumoVuelo` / `consumoPosado` | 0,25 / 0,05 u/s | |
| `umbralPocoCombustible` | 3 | Activa la animación `LowFuel` |
| `velocidadAterrizaje` | 4,5 m/s | Velocidad **vertical** máxima al tocar; más rápido = choque |
| `tiempoDespegue` | 0,25 s | Tras un impulso no se vuelve a posar, para poder despegar |

- **Controles:** WASD o flechas, cruceta del mando. Dos teclas a la vez dan la diagonal (cuenta lo que está pulsado en el momento del impulso).
- **Posarse:** contacto con layer `Seguro`, normal con Y > 0,6 y bajada ≤ 4,5 m/s (moverse de lado no cuenta). La plataforma pasa a ser el punto de reaparición. Si es `Finish`, completa el nivel.
- **Choque:** contacto con layer `Peligro`. −20 puntos, sacudida de cámara, animación `Crash`, 0,6 s congelado y reaparece en la última plataforma con velocidad 0. 1 s de invulnerabilidad. No devuelve combustible.
- **Visual:** el hijo `Visual` se inclina según la velocidad y gira ±35° hacia donde avanza (mira a cámara).

## `Bateria` (Dron)

- Trigger. Al tocarla el dron suma `energia` y desaparece. El prefab usa **2,5** (el valor por defecto del script es 3). Solo reacciona a `DronController`.
- Gira y flota para que se note.

## `HUDTunel` (UI)

- Sus paneles están en la escena, en `Sistemas/HUD/HUD_Canvas` (textos legacy, no necesita TextMeshPro).
- Muestra barra de energía (parpadea en rojo con ≤ 3), puntaje, choques x/5, objetivo con fundido, avisos de choque y batería, y la tarjeta de resultado.
