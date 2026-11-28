---
tags: [hasta-el-ultimo-barrio, niveles, 3d]
estado: diseño
---
# Niveles 3-12 · Reglas comunes del pueblo en 3D

Mapas **pequeños**, con lo justo para la misión. Lo común a todos está aquí; lo propio de cada uno, en su ficha. Reglas de la red: [Red de agua y energía](../05_Sistemas/Red_de_agua_y_energia.md). Movimiento: [Mecánicas y controles](../05_Sistemas/Mecanicas_y_controles.md).

## Fichas

| Nivel | Objetivo | Piezas clave | Hora |
|---|---|---|---|
| [N03 Patio de la central](N03_Patio_de_la_central.md) | Abrir una válvula de prueba y seguir el tramo que se activa | Válvula de pared, escaleras, tuberías a la vista | 7:30 |
| [N04 Calle de la fuga](N04_Calle_de_la_fuga.md) | Cerrar las válvulas a ambos lados de la rotura y abrir un desvío | Tubería rota, baliza, 2 válvulas y desvío | 8:20 |
| [N05 Pasaje del mercado](N05_Pasaje_del_mercado.md) | Retirar los residuos y devolver el agua al primer barrio | Puesto del zorro, 3 rejillas | 9:30 |
| [N06 Centro de salud](N06_Centro_de_salud.md) | Conectar el tanque de reserva y cruzar evitando los carros | Fachada, tanque, carros por splines | 11:00 |
| [N07 Barrio de la ladera](N07_Barrio_de_la_ladera.md) | Subir a la estación de bombeo y activarla | Escaleras, bomba con interruptor | 12:40 |
| [N08 Refugio comunitario](N08_Refugio_comunitario.md) | Abrir un ramal alternativo y comprobar que llega agua | Refugio techado, válvula vertical | 14:00 |
| [N09 Barrio del puente](N09_Barrio_del_puente.md) | Cruzar el puente y habilitar la conexión secundaria | Puente con tubería, río | 15:20 |
| [N10 Depósito central](N10_Deposito_central.md) | Regular dos salidas del mismo tanque, ambas sobre el mínimo | Tanque grande con 2 válvulas | 16:20 |
| [N11 Cruce de distribución](N11_Cruce_de_distribucion.md) | Conectar los ramales y habilitar una ruta de respaldo | Tubería en Y con válvula | 17:20 |
| [N12 Plaza de control](N12_Plaza_de_control.md) | Equilibrar el reparto: los 5 puntos con agua a la vez | Fuente con válvula, panel | 18:00 |

## Formato del mapa

- **Área jugable orientativa:** de 20×20 m a 36×40 m, con desnivel.
- **Estructura:** inicio → aprender la acción nueva → giro → clímax → comprobar que el agua llega → **zona de salida señalizada**, que solo se activa al cumplir la misión
- **Límites:** muros, casas, desniveles y rocas del kit, con Box Colliders invisibles detrás
- **Fondo:** volcán, ladera y casas lejanas de baja resolución, sin colliders

## Inicio y fin

**Inicio.** La vizcacha aparece en `PlayerStart`, junto a una puerta, escalera o borde. El **objetivo** se muestra en el centro 2-3 s y después queda en la esquina del HUD. Opcional: plano corto de presentación, saltable. En el nivel 3, la cinemática de transición cumple esa función.

**Durante.** El objetivo principal se distingue por el **ámbar** (baliza o brillo). Al activar el flujo, las tuberías pasan a **cian** y suena el agua.

**Fin.**
1. El panel marca el punto de servicio y suena el agua en ese lugar.
2. Se activa la **zona de salida**: círculo ámbar en el suelo con haz suave, en el borde del mapa donde el camino "sigue".
3. Al entrar, la vizcacha camina sola 1-2 pasos y la pantalla se funde.
4. Tarjeta breve con puntaje, energía y gotas; se carga el siguiente nivel.

**Excepción:** en el nivel 12 no hay zona de salida; se pasa directo a la cinemática de cierre.

## Cámara

Cerca, detrás y ligeramente elevada. El prototipo usa `CamaraTerceraPersona` (distancia 3,5 m, colisión por esfera). Límites, zonas y FOV en [Mecánicas y controles](../05_Sistemas/Mecanicas_y_controles.md). Alternativa equivalente con Cinemachine: Orbital Follow (Sphere, radio 3,5) + Rotation Composer a la cabeza + Input Axis Controller + Deoccluder.

## Medidas

| Pieza o regla | Medida |
|---|---|
| Módulo de muro | 2 m ancho × 3 m alto × 0,5 m |
| Losa de suelo | 2 × 2 × 0,3 m, cara superior en Y = 0 |
| Puerta | 1 m × 2 m |
| Escalón | 0,25 m alto × 0,5 m huella (Step Offset 0,3) |
| Tubería | Ø 0,3 m |
| Volante de válvula | Ø 0,5 m, a ~1 m del suelo |
| Se salta | 0,5 m. **1 m no** |
| Hueco obligatorio máximo | 1,6 m |
| Pasillo mínimo | 2 m (3 m si hay peligro móvil) |

## Pasos para construir un nivel

1. **Gris:** suelo, desniveles, volúmenes y ruta con el kit o ProBuilder. Probar con la vizcacha y la cámara
2. **Red de agua:** tuberías, válvulas y punto de servicio con su script
3. **Peligros y puntos de control.** Jugar hasta que sea divertido; si no lo es, **no se viste**
4. **Kit modular** con snapping a 2 m
5. **Vida:** ichu, árboles, rocas y NPC
6. **Luz y Volume** de [Iluminación](../03_Arte_y_sonido/Iluminacion.md)
7. **Zona de salida**, opcionales y casos de prueba de la ficha

## Jerarquía de la escena

Igual en todos los niveles 3D. Guardarla como *Scene Template*.

```
--- GESTION          (LevelManager, UI del nivel)
--- CAMARA           (Main Camera, cámara en tercera persona)
--- ILUMINACION      (Sol, Global Volume)
--- JUGADOR          (Vizcacha, PlayerStart)
--- GEOMETRIA        (gris y luego kit)
--- RED_AGUA         (tuberías, válvulas, puntos de servicio)
--- INTERACTUABLES
--- PELIGROS
--- PUNTOS_CONTROL
--- OPCIONALES       (página, fuga, baterías)
--- ZONAS            (cámara, audio, saturación)
--- NPC
--- DECORACION       (ichu, rocas, props)
--- FONDO            (volcán, casas lejanas)
--- LIMITES          (colliders invisibles, zona de salida)
```

## Láminas

**Niveles 3-6** (patio, fuga, mercado, centro de salud)

![Niveles 3-6](../Referencias/Niveles_03-06.png)

**Niveles 7-10** (bombeo, refugio, puente, depósito)

![Niveles 7-10](../Referencias/Niveles_07-10.png)

**Niveles 11-12** (cruce, plaza)

![Niveles 11-12](../Referencias/Niveles_11-12.png)
