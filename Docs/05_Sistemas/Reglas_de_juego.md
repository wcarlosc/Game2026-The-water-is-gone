---
tags: [hasta-el-ultimo-barrio, sistemas]
estado: túneles implementados, superficie en diseño
---
# Sistemas de juego

Reglas generales y del dron. El resto está separado para no repetir: movimiento y válvulas en [Mecánicas y controles](Mecanicas_y_controles.md); red, reparto, batería y puntaje de la superficie en [Red de agua y energía](Red_de_agua_y_energia.md). Los valores del código real están en [Scripts actuales](../06_Unity/Scripts_actuales.md).

## Gestión

- **`GameManager`** persistente (DontDestroyOnLoad): nivel actual, energía sobrante, puntaje por nivel. En los niveles 3-12 se amplía con fugas, páginas, gotas y guardado.
- **`LevelManager`**, uno por escena: inicio, fin y reinicio. Al reiniciar se restaura la energía con que se empezó.

## Puntaje y energía

- **Puntaje:** cada nivel empieza en 100 y cada choque resta 20. El **quinto choque reinicia** el nivel.
- **Energía:** cada nivel da 10 unidades base más el sobrante anterior. **Agotarla reinicia**.
  - Niveles 1-2: combustible del dron
  - Niveles 3-12: batería del equipo portátil ([Red de agua y energía](Red_de_agua_y_energia.md))

## Dron (niveles 1-2)

| Elemento | Regla | Valor en código |
|---|---|---|
| Impulso | Cada pulsación (WASD, flechas o cruceta) da un empuje. Dos teclas a la vez dan la diagonal | fuerza 3 |
| Inercia | Para frenar hay que dar un impulso contrario | damping 0,3 |
| Gravedad | Leve | 2,5 m/s² |
| Velocidad máxima | | 7 m/s |
| Combustible | Rápido en vuelo, lento posado | 0,25 y 0,05 u/s |
| Posarse | Contacto desde arriba con layer `Seguro`. Esa plataforma pasa a ser el punto de reaparición. Solo cuenta la velocidad de bajada | hasta 4,5 m/s |
| Choque | Contacto con `Peligro`: −20, sacudida y reaparición. **No devuelve combustible** | 1 s de invulnerabilidad |
| Batería | Trigger que suma energía y desaparece | 2,5 |
| Llegada | Posarse en la plataforma `Finish` | — |

## Progresión

- **Túneles:** terminan en la plataforma de llegada.
- **Niveles a pie:** terminan en la zona de salida, que aparece al cumplir la misión.
- **Nivel 12:** cuando los 5 puntos cumplen, se carga `CIN_Cierre` sin zona de salida.
- **Menú:** ver [Interfaz y textos](Interfaz_y_textos.md). Los créditos llevan los nombres completos del equipo.

**Flujo de fin (niveles 3-11):** `PuntoServicio` recibe agua → avisa al `LevelManager` → activa `PF_ZonaSalida` (trigger, malla ámbar emisiva y partículas; empieza desactivado) → el jugador entra → se bloquea el control, unos pasos automáticos, fundido, tarjeta, se guarda la energía sobrante → siguiente escena.

## Sonido mínimo por evento

| Evento | Sonido |
|---|---|
| Recoger batería | Recarga |
| Choque | Golpe |
| Movimiento | Propulsor en los túneles, pasos en la superficie |
| Fin de nivel | Llegada |
| Punto de servicio activo | Agua corriendo (AudioSource 3D) |

Lista completa: [Sonido y música](../03_Arte_y_sonido/Sonido_y_musica.md).
