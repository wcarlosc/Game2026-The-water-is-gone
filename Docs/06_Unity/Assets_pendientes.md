---
tags: [hasta-el-ultimo-barrio, assets]
estado: pendiente
---
# Assets pendientes

Lista única de producción. Lo que ya existe está en [Assets y prefabs](Assets_y_prefabs.md); cuando algo se importa y queda como prefab, **se mueve allá**.

![Kit modular del pueblo](../Referencias/Kit_modular_pueblo.png)

![Edificios y puente](../Referencias/Edificios_y_puente.png)

![Mercado y obra](../Referencias/Mercado_y_obra.png)

![Equipos antes y después de reparar](../Referencias/Equipos_antes_despues.png)

## Personajes

- [x] Vizcacha: modelo, rig, 12 animaciones
- [x] Dron: modelo y 5 animaciones
- [ ] Alpaca, zorro, cuy y variantes (tabla)

## Modelos que faltan

Prioridad: **A** imprescindible · **B** importante · **C** si sobra tiempo. "Truco" = cómo evitar modelar.

| Pieza | Niveles | Prioridad | Truco |
|---|---|---|---|
| **Volante de válvula** ámbar | 3-12 | A | Toro + 6 rayos en ProBuilder/Blender: 10 min. Es **la pieza más vista del juego** |
| Interruptor de pared / palanca | 4, 5, 6, 7, 12 | A | Caja ámbar + cilindro |
| Alpaca (Antuca, Wayra, crías) | 5, 7, 8, 11, 12 | A | Un modelo con el rig de la vizcacha; variantes por atlas y escala |
| Zorro (Atoq) | 5, 12 | A | Mismo rig |
| Cuy (Quwi) | 6, 12 | A | Mismo rig, proporción 0,9 |
| Tayta Rumi | 9, 12 | A | Vizcacha recoloreada + chalina + bastón |
| Cámara de aire | 10, 12 | A | Cilindro + émbolo + anillo ámbar |
| Columnas de agua del panel | 10 | A | 2 cilindros transparentes |
| Mesa de cinco cuencos | 12 | A | Cilindro bajo + 5 medias esferas |
| Manguera | 6 | A | LineRenderer |
| Rueda hidráulica | 9, 11 | B | 8 `palet` girando sobre un eje |
| Canaleta | 11 | B | Semitubo extruido por spline |
| Toldo rebotable | 5 | B | Plano 4×4 con shape key |
| Tapa saltarina | 3, 10 | A | `tapa` existente |
| Naranja | 5 | B | Icosfera |
| Escotilla, boya | 10 | B | Cilindros |
| Páginas de bitácora | todos | A | Plano doblado |
| Placas con íconos | 3, 11, 12 | A | 5 sprites |
| Lona de la palanca | 12 | C | Cubo aplastado |
| Refugio techado con mesas | 8 | B | `marquesina`, `viga`, `tejado_chapa`, `banco_madera` |
| Tanque grande con dos salidas | 10 | A | `tanque` escalado + 2 `codo_90` |
| Consola y panel de los 5 puntos | 3, 12 | B | `consola` + 5 íconos |
| Campanario, volcán, casas lejanas | fondo | B | `montana` + cajas |

## Animaciones que faltan

| Clip | Quién | Prioridad | Nota |
|---|---|---|---|
| Saltar (inicio, aire, caída) | Illari | A | 3 poses bastan |
| Girar (bucle, dos manos) | Illari y vecinos | A | Capa superior, velocidad por giro |
| Cargar (pose superior) | Illari | A | 1 pose aditiva |
| Empujada / resbalar | Illari | B | |
| Deslizar (canaleta) | Illari | B | 1 pose + sacudida |
| Escurrir cola | Illari | B | Humor |
| Sentada | Antuca, Rumi | B | |
| Escribir / firmar | Illari, Antuca | B | Cierre |
| Llenar vasija | Antuca | A | Cierre |
| Acurrucarse, agarrar cola | Crías | B | |
| Discutir (2) | Vecinos | B | Con balanceo de brazos |

Existentes: Idle, Caminar, Correr, Interactuar, Palanca, Recoger, Revisar, Saludar, Celebrar, AjustarCasco, RecibirDano, Derrota.

## Shaders y VFX

| Elemento | Prioridad |
|---|---|
| Tubería con frente (`_Progreso`, franjas, color) | A |
| Agua plana (río, fuente, cuencos) con vértices | A |
| Chorro (cilindro con UV animada + partículas) | A |
| Líquido del garrafón (corte por altura) | B |
| Pulso de diagnóstico (esfera con borde) | A |
| Pulso de ariete (franja roja sobre tubería) | A |
| Polvareda (partículas + niebla) | A |
| Ola (malla en spline + espuma) | A |
| Salpicadura, polvo de paso, estrellas de choque | A |
| Cáusticas (cookie) | C |
| Silueta del toro (2 sprites en humo) | B |

## UI

Retratos ×9 (render de cada modelo) · íconos de 5 puntos · 10 páginas (textura de papel + fuente manuscrita libre) · arco de válvula · gota de medalla · plano del pueblo a lápiz · crayón de Tito · logotipo.

## Audio

Lista completa en [Sonido y música](../03_Arte_y_sonido/Sonido_y_musica.md): 9 capas + 3 persecuciones + unas 95 muestras. **A:** capas 0-9, válvula, agua (8), choque, pasos (4), ariete, interfaz (8).

## Túneles (niveles 1-2)

- [x] Muros, piso, techo, tuberías de fondo, plataformas, batería, lámpara, haz de luz
- [x] Los ocho obstáculos de la lámina
- [ ] Llama del propulsor y chispa de choque (Particle System)
- [ ] Sonidos: propulsor, choque, recarga, llegada, ambiente con eco

![Obstáculos del túnel](../Referencias/Obstaculos_tunel.png)
