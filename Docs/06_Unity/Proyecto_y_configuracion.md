---
tags: [hasta-el-ultimo-barrio, unity, configuracion]
estado: implementado
---
# Proyecto y configuración

## Versión y objetivo

- **Unity 6000.6.0f1** con URP 17.6. El plan inicial fijaba 6000.6.5f1. **Decisión abierta:** elegir una y usarla todo el equipo; no se actualiza a mitad del proyecto.
- **Objetivo:** Windows 64 bits, 1920×1080 a 60 FPS. WebGL solo si sobra tiempo.
- **Escala:** 1 unidad = 1 metro.
- Repositorio local: `E:/Unity projects/Game2026-The-water-is-gone`.

## Paquetes

| Paquete | Versión | Para qué |
|---|---|---|
| Universal RP | 17.6.0 | Render |
| Input System | 1.20.0 | Controles |
| Cinemachine | 6.6.0 (Cinemachine 3) | Cámara del dron, confiner, sacudida, cinemáticas |
| glTFast | 6.21.0 | Importar los `.glb` (kit, robot, árboles) |
| Timeline | 6.6.0 | Cinemáticas (aún sin uso) |
| Splines | con Cinemachine | Carros, dolly, canaletas |
| uGUI | 2.6.0 | HUD |
| AI Navigation | 2.0.14 | Opcional, sin uso |
| Test Framework | 1.8.0 | Pruebas unitarias |
| MCP for Unity | 10.3.0 | Conexión con Claude (no es parte del juego) |
| *ProBuilder* | *no instalado* | Solo si se hace gris con él |

## Player, editor e input

- **Active Input Handling:** Input System Package (solo el nuevo). `Input.GetKey` **no funciona**; usar `Keyboard.current`, `Gamepad.current` o acciones.
- No hay `.inputactions` en uso: dron y vizcacha leen los dispositivos directamente.
- Asset Serialization: Force Text · Version Control: Visible Meta Files · Color Space: Linear · Renderer: Forward+.

## Layers y tags

| # | Layer | Uso |
|---|---|---|
| 8 | `Jugador` | Dron, vizcacha |
| 9 | `Seguro` | Plataformas ámbar y de llegada |
| 10 | `Peligro` | Piezas de túnel que chocan; peligros de superficie |
| 11 | `Recolectable` | Baterías (trigger) |
| 12 | `Interactuable` | Reservada para 3-12 |
| 13 | `Agua` | Reservada para 3-12 |

Tags: `Player`, `Respawn` (PlayerStart), `Finish` (llegada).

## Render y ambiente

- Pipeline `Settings/URP/PC_RPAsset` (también hay `Mobile_RPAsset`).
- Túneles: Volumen Global con `Settings/Volumes/Settings_Volumen_Tunel` (Bloom 0,8, Vignette 0,22, Tonemapping Neutral).
- Niebla lineal: nivel 1 color (0,32 0,30 0,35), 25-90 · nivel 2 color (0,10 0,15 0,18), 20-75.
- Valores de los niveles 3-12: [Iluminación](../03_Arte_y_sonido/Iluminacion.md).

## Build Profiles

**Actual:**

| Índice | Escena |
|---|---|
| 0 | `Scenes/Niveles/LVL_01_GaleriaCaptacion` |
| 1 | `Scenes/Niveles/LVL_02_TunelPresion` |
| 2 | `Assets/Scenes/SampleScene.unity` ⚠️ **la escena ya no existe** |

> [!WARNING]
> Al terminar un nivel se carga el siguiente índice. Tras el nivel 2 se intentará cargar `SampleScene`. Quitar esa entrada y poner `LVL_03_PatioCentral` cuando exista.

**Orden final:**

| # | Escena |
|---|---|
| 0 | `MENU_Principal` |
| 1 | `CIN_Apertura` |
| 2-3 | `LVL_01_GaleriaCaptacion` · `LVL_02_TunelPresion` |
| 4 | `LVL_03_PatioCentral` (empieza con la transición) |
| 5-7 | `LVL_04_CalleFuga` · `LVL_05_PasajeMercado` · `LVL_06_CentroSalud` |
| 8-10 | `LVL_07_BarrioLadera` · `LVL_08_Refugio` · `LVL_09_BarrioPuente` |
| 11-13 | `LVL_10_DepositoCentral` · `LVL_11_CruceDistribucion` · `LVL_12_PlazaControl` |
| 14 | `CIN_Cierre` |
| 15 | `MENU_Creditos` |

## De Blender a Unity

**En Blender:** aplicar rotación y escala (Ctrl+A), pivote en su sitio, sombreado plano. Exportar FBX con *Apply Scalings: FBX All*, *Forward −Z*, *Up Y*, *Apply Transform* y solo lo seleccionado.
**En Unity:** Scale Factor 1, material de paleta.

## Control de versiones

Git con **Git LFS** (ya configurado en `.gitattributes`, incluye `.png`) y `.gitignore` estándar de Unity. Los commits se hacen a mano.
