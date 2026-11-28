# Registro de cambios

Lo más reciente arriba. Formato: fecha, qué cambió, por qué y qué documentos toca.

## 2026-11-28 · Niveles 3 y 4

- `LVL_03_PatioCentral` y `LVL_04_CalleFuga` construidos con piezas de `Prefabs/Kit_Superficie` (cada prefab trae su collider; ninguno es una malla no convexa).
- Scripts nuevos en `Scripts/Vizcacha`, `RedAgua`, `Peligros` y `Niveles`. Shaders propios en `Art/Shaders`.
- Orden: 1 → 2 → 3 → 4 (Build Profiles y `CatalogoFichasMision`).
- UI inicial rediseñada y desactivada: `ConfiguracionJuego.UIInicialActiva`.
- Cambios frente a la ficha: en N03 la palanca del desagüe está en una isla junto a T1 (recorrido de unos 28 m) y la cisterna se abre con una llave junto a V1. En N04 la calle mide 44 m.

## 2026-11-28 · Reorganización para `Docs/`

- Se fusionan las carpetas 01-06 con el diseño final (antes `08 Desarrollo final`) y desaparece la 08.
- Nombres sin espacios ni tildes, enlaces relativos e imágenes dentro de `Referencias/`, para usarse en la raíz del proyecto de Unity.
- `06_Unity` se contrasta con el proyecto real: carpeta `Assets/`, colisiones dentro de los prefabs de pieza, valores del dron, árboles y prototipo de la vizcacha.
- El HUD de superficie se ajusta a la lámina existente (misión arriba a la izquierda y panel con Tab).

### Contradicciones resueltas

| Tema | Antes | Ahora |
|---|---|---|
| Acciones de la vizcacha | "Solo caminar, interactuar y comprobar", "sin salto" | Corre, salta, carga y lanza (ya corre y salta en el prototipo) |
| Reparto de caudal | Fórmula sin pérdidas | Con `g0`; la anterior es el caso `g0 = 0` |
| Luz de los niveles 3-10 | Un solo "Día" | Un valor por nivel, de 7:30 a 18:25 |
| Carpeta del juego | `Assets/_HastaElUltimoBarrio/` | `Assets/` |
| Colisiones de los túneles | Cajas en `Nivel/Colisiones` | En cada prefab de `Kit_Tunel/Piezas` |
| Aterrizaje del dron | 0,5 y 3 m/s según el documento | 4,5 m/s (código) |
| Cuadrícula | 1 m | 2 m (editor) |
| Documentos repetidos | Assets en 3 notas, luz en 2, cinemáticas en 2, configuración en 2, editor en 2 | Uno de cada uno |

## 2026-11-28 · Diseño final

- Diseño completo de los niveles 3 al 12: historia, misiones, obstáculos, dificultad, luz, sonido, interfaz, aprendizaje y pruebas.

## 2026-11-21 · Niveles 1 y 2

- Túneles jugables, kit modular importado, dron con física, HUD.

## 2026-11-17 · Concepto

- Idea central, personajes, láminas y especificaciones iniciales.
