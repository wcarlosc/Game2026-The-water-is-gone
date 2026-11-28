---
tags: [hasta-el-ultimo-barrio, unity, niveles, 2-5d]
estado: implementado
---
# Niveles 1-2 · Implementación

Cómo quedaron construidos los túneles de [Niveles 1-2](../04_Niveles/N01-N02_Tuneles.md).

## Medidas comunes

- Corredor de **136 m** (68 columnas de 2 m), juego en **Z = 0**.
- Piso y techo hechos con bloques `plataforma_2n` estirados en Z (de −1 a +5) para que tapen el fondo.
- Cámara: Cinemachine Camera con **Position Composer** (distancia 15, damping 0,5, lookahead 0,4 s, pantalla X = −0,1 para dejar espacio delante), **Confiner 3D** con la caja `Camaras/LimitesCamara` y **Impulse Listener** para la sacudida. FOV 35°.

## Jerarquía de cada escena

```
Nivel/
  Suelo, Techo     bloques (collider en el prefab)
  Fondo            muro trasero, pilares, arcos, tuberías, pueblo (N1)
  Obstaculos       residuos y piezas rotas (collider en el prefab)
  Plataformas      PF_PlataformaSegura y PF_PlataformaLlegada
  Baterias         PF_Bateria
  Luces            lámparas, luces puntuales, haces de luz
Sistemas/          LevelManager, HUD
Dron, PlayerStart
Camaras/           Main Camera (Brain), CM_Dron, LimitesCamara
Directional Light, Volumen_Global
```

## Colliders

- **Van dentro de cada pieza** de `Prefabs/Kit_Tunel/Piezas`, ya en layer `Peligro`. El antiguo objeto `Nivel/Colisiones` ya no existe.
- **Bloques** (`plataforma_*`): BoxCollider. **Obstáculos:** MeshCollider convexo con la malla real.
- Para cambiar la colisión de una pieza, edita su prefab: se actualiza en los dos niveles.

## Capas de profundidad usadas

| Capa | Z |
|---|---|
| Juego | 0 |
| Haces de luz | 1,6 |
| Pilares y arcos | 3,6 |
| Tuberías de fondo | 4,7 |
| Muro trasero | 5,4 |
| Pueblo y volcán (N1) | 26 a 70 |

No hay primer plano (Z negativa) para no tapar al dron.

## Nivel 1 · Galería de captación

- Piedra clara, arcos y pilares terracota, tuberías cian, lámparas ámbar. El primer tramo tiene el techo delgado y se ve el pueblo encima.
- **Plataformas seguras (x, y):** (3; 0) inicio, (41; 0,5), (65; 1), (93; 0,5). **Llegada:** (131; 1).
- **Baterías (8):** (9; 3,2) (25; 6,2) (46; 2,4) (58; 7,2) (84; 2,2) (101; 2) (116; 4,6) (125; 3,6). Las de x = 25 y 58 están arriba, fuera de la ruta.
- Recorrido: montón bajo → bloque con caja → techo bajo con rejilla → gran montón → colina con rejilla → techo bajo → tres montones con tubos colgantes → **paso bajo de 2 m** → sala de llegada con haz de luz.
- Paso libre mínimo medido el 21/11: **1,90 m** (volver a medir: los obstáculos se movieron después).

## Nivel 2 · Túnel de presión

- Pizarra y azul petróleo, más oscuro. Obstáculos alternos en piso (sobre bases de piedra) y techo para el zigzag.
- **Plataformas seguras (x, y):** (3; 0), (37; 0,5), (71; 0,5), (105; 0,5). **Llegada:** (133,5; −0,5), en una cámara baja (piso −0,5).
- **Baterías (9):** (7; 3,5) (18; 1,6) (33; 6,6) (51; 2) (68; 6,2) (86; 3,2) (102; 5,6) (121; 5,4) (131; 1,2).
- Final: repisa a 4 m, **abertura** en x = 128-130 para bajar, techo bajo sobre la llegada y muro final: hay que frenar.
- Paso libre mínimo medido el 21/11: **2,15 m** (volver a medir).

## Pendiente de ajuste

- Recorrer ambos niveles pilotando con teclado y ajustar combustible, energía por batería y huecos.
- Llama del propulsor como Particle System (ahora es la animación del modelo más una luz).
- Sonidos.
