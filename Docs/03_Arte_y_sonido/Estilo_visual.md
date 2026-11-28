---
tags: [hasta-el-ultimo-barrio, arte]
---
# Estilo visual y paleta

## Principios

- **Low poly:** formas limpias, colores sólidos y sombras marcadas (según [Idea central](../01_Concepto/Idea_central.md))
- **Sin texturas pintadas.** El color sale del material y el detalle de la geometría; por ejemplo, bloques de sillar con caras algo irregulares.
- **Proporciones amables:** personajes cabezones y objetos jugables un poco exagerados (tubos gruesos, volantes de válvula grandes) para que se lean desde la cámara.
- **Módulos reutilizables:** sillar, ladrillo visto, techos de calamina o teja, escaleras de piedra y vegetación puntual de ichu. En los túneles: piedra caliza, pizarra y azul petróleo.

## Código de color jugable

| Color     | Significa             | Se usa en                                                |
| --------- | --------------------- | -------------------------------------------------------- |
| **Cian** `#3FD0D6` | Agua y tramos activos | Agua, tuberías con flujo, ojos del dron. Segundo canal: franjas en movimiento |
| **Ámbar** `#F5A10F` | Interactuable, seguro, recompensa, alerta de fuga | Válvulas, baterías, plataformas, balizas. Segundo canal: contorno y brillo |
| **Rojo presión** `#E5484D` | Golpe de ariete, sobrepresión (niveles 4-12) | Pulsos y juntas. Segundo canal: vibración, bramido, engrosamiento |
| **Marrón** `#7A5A36` | Agua turbia (nivel 8) | Segundo canal: gorgoteo, burbujas opacas |
| **Gris** `#8A8F94` | Tramo seco | Sin franjas, polvo |

> [!WARNING]
> Regla
> No usar cian ni ámbar saturados en la decoración: el jugador pierde la referencia. Toldos y fruta usan ocres `#D4A43A` / `#C98A3C` con saturación de 55 % o menos. Ninguna información depende solo del color.

## Paleta

Valores aproximados tomados de las láminas. Se ajustan en Unity con la luz final.

| Grupo  | Elemento                       | Hex                   |
| ------ | ------------------------------ | --------------------- |
| Pueblo | Sillar                         | `#DCC6AE`             |
| Pueblo | Ladrillo visto                 | `#C8643C`             |
| Pueblo | Teja / calamina                | `#E8763F`             |
| Pueblo | Piedra gris (suelo, escaleras) | `#9A918A`             |
| Pueblo | Ichu                           | `#D4A43A`             |
| Pueblo | Madera (puertas, cajas)        | `#7A4A2C`             |
| Túnel  | Caliza clara                   | `#E6CDBA`             |
| Túnel  | Arcos terracota                | `#905143`             |
| Túnel  | Fondo pizarra                  | `#394351`             |
| Túnel  | Azul petróleo                  | `#1F4A55`             |
| Señal  | Agua cian                      | `#3FD0D6`             |
| Señal  | Tubería cian                   | `#20B4B7`             |
| Señal  | Ámbar (válvulas)               | `#F5A10F`             |
| Señal  | Ámbar claro (plataformas)      | `#FDB933`             |
| Fondo  | Cielo de día                   | `#8CB8F0`             |
| Fondo  | Cielo de atardecer             | `#F4A26B`             |
| Fondo  | Volcán / nieve                 | `#6E6F99` / `#F2F2F5` |

## Materiales en Unity

> **Estado real:** el kit importado (`kit_completo.glb`) trae 63 materiales de color sólido, no un atlas. El atlas de abajo se usa en la vizcacha (`T_Paleta_Vizcacha`) y se recomienda para los personajes nuevos.

- **Atlas de paleta:** una textura pequeña (64×64 o 256×256) con un cuadro por color. En Blender, las UV de cada cara caen dentro del cuadro del color que corresponde. Así casi todo el juego usa un solo material, `M_Paleta` (URP/Lit, Metallic 0, Smoothness 0–0,1).
  - Importación de la textura: Filter Mode **Point**, sin compresión y sin mipmaps, para que los colores no se mezclen.
- **Materiales aparte** solo para: el agua (transparente cian con desplazamiento simple), los emisivos (ojos del dron, balizas, plataformas, baterías) y los haces de luz (unlit, transparente y aditivo).
- **Sombreado plano:** usa *Shade Flat* en Blender, o normales calculadas con ángulo de suavizado 0 en el import de Unity.

## Láminas de referencia

| Lámina | Tema | Dónde se usa |
|---|---|---|
| ![Habitantes](../Referencias/Habitantes_vistas.png) | Habitantes, tres vistas | [Habitantes del pueblo](../02_Personajes/Habitantes.md) |
| ![Edificios](../Referencias/Edificios_y_puente.png) | Casa, clínica, escalera con rampa, puente | [Assets pendientes](../06_Unity/Assets_pendientes.md) |
| ![Mercado y obra](../Referencias/Mercado_y_obra.png) | Puesto, caja, carretilla, garrafón, barrera, ichu, árbol, banco | [Assets pendientes](../06_Unity/Assets_pendientes.md) |
| ![Poses](../Referencias/Vizcacha_poses.png) | Poses de la vizcacha: caminar, recoger, girar, reparar, revisar, cargar | [Illari](../02_Personajes/Illari_vizcacha.md) |
| ![Equipos](../Referencias/Equipos_antes_despues.png) | Tubo, bomba y tanque antes y después de reparar | [N07 Barrio de la ladera](../04_Niveles/N07_Barrio_de_la_ladera.md), [N10 Depósito central](../04_Niveles/N10_Deposito_central.md) |
| ![Objetos de juego](../Referencias/Objetos_de_juego.png) | Batería, plataformas, consola, baliza | [Assets y prefabs](../06_Unity/Assets_y_prefabs.md) |
| ![HUD](../Referencias/HUD_mision.png) | Interfaz en superficie | [Interfaz y textos](../05_Sistemas/Interfaz_y_textos.md) |
