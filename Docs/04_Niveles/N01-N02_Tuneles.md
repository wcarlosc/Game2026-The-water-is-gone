---
tags: [hasta-el-ultimo-barrio, niveles, 2-5d]
estado: implementado
---
# Niveles 1-2 · Túneles en 2.5D

> **Estado: implementados.** Esta nota conserva el diseño. Cómo quedaron (posiciones, colisiones, jerarquía): [Niveles 1-2 · Implementación](../06_Unity/N01-N02_Implementacion.md).

![Niveles 1-2](../Referencias/Niveles_01-02.png)

Las reglas de vuelo, combustible y choques están en [Idea central](../01_Concepto/Idea_central.md), y su implementación en [Reglas de juego](../05_Sistemas/Reglas_de_juego.md). Esta nota explica **cómo se construye el mapa**.

## Cómo funciona el 2.5D

- La escena es 3D, pero el juego ocurre solo en el **plano X-Y (Z = 0)**.
- El dron usa un Rigidbody con *Freeze Position Z* y *Freeze Rotation X, Y, Z*.
- **Cámara en perspectiva** con FOV vertical de 35°, colocada en Z = −15. Muestra unos **9,5 m de alto por 17 m de ancho** (en 16:9). La profundidad real da paralaje sin trabajo extra.

## Medidas

- **Largo del corredor:** unos 8 anchos de cámara, es decir **≈ 135 m**
- **Alto jugable:** 8 a 10 m
- **Pasos estrechos:** al inicio, no menos de 1,5 m (2,5 veces el dron). Se ajustan al probar.
- **Tramos:** el corredor se divide en 8 tramos de ~17 m, cada uno guardado como prefab (`Tramo_01` … `Tramo_08`). En la lámina, la franja superior corresponde a los tramos 1-4 y la inferior a los tramos 5-8.

## Capas de profundidad

| Capa | Z | Contenido | Collider |
|---|---|---|---|
| Primer plano | −1,5 a −3 | Columnas o marcos ocasionales | No |
| **Juego** | **0** | Piso, techo, obstáculos, plataformas, baterías | **Sí** |
| Fondo cercano | +2 a +4 | Arcos, tuberías de fondo, lámparas | No |
| Fondo lejano | +10 o más | Pueblo y volcán vistos por las aberturas (nivel 1) | No |

> [!WARNING]
> El primer plano nunca debe tapar al dron.

## Colliders y layers

- Solo la capa de juego lleva colliders, y viajan **dentro del prefab de cada pieza**: `BoxCollider` en los bloques y `MeshCollider` convexo en los obstáculos. El diseño inicial pedía cajas separadas y más pequeñas; se cambió porque en piezas irregulares chocaban sin tocarse.
- Layers:
  - `Seguro`: plataformas ámbar
  - `Peligro`: piso, techo, residuos y piezas rotas
  - `Recolectable`: baterías (trigger)

## Cámara

- **Cinemachine Camera + Position Composer:** Lookahead Time ~0,4 s, Damping ~0,5 y Screen Position X ≈ 0,4, para dejar espacio por delante del dron
- **Cinemachine Confiner 3D**, con un Box Collider que envuelve el corredor, para que la cámara no salga del túnel
- **Cinemachine Impulse Source** en el dron, para la sacudida al chocar

## Pasos para construir un nivel

1. **Gris:** perfil de piso y techo con cubos grises, plataformas y montones de obstáculos hechos con cajas
2. **Prueba de vuelo:** ajustar los huecos y el combustible hasta que el recorrido sea posible con margen
3. **Baterías:** colocarlas, dejando algunas fuera de la ruta directa
4. **Vestido:** reemplazar el blockout por el kit del túnel y los obstáculos (prefabs). Si los colliders del blockout funcionan, se conservan.
5. **Fondo, luces y haces de luz** (ver [Iluminación](../03_Arte_y_sonido/Iluminacion.md))
6. **Plataforma de llegada** con el trigger de fin de nivel

## Nivel 1 · Galería de captación

- **Ambiente:** acueducto de piedra clara, arcos, haces de luz y tuberías al fondo
- **Obstáculos:** bolsas de basura, cajas rotas, neumáticos y escombros en montones de distintas alturas, más rejillas colgantes
- **Ritmo:** ascensos y descensos encadenados, pasando por encima de los residuos y por debajo de las rejillas
- **Final:** un paso bajo, luego frenar y aterrizar

## Nivel 2 · Túnel de presión

- **Ambiente:** tonos pizarra y azul petróleo, más oscuro que el nivel 1
- **Obstáculos:** tuberías partidas, bidones aplastados, rejillas dobladas y bombas averiadas
- **Ritmo:** obstáculos fijos que se alternan entre piso y techo, formando varios zigzags seguidos
- **Final:** bajar por una abertura y frenar antes del muro de llegada, donde el dron se acopla a la central
