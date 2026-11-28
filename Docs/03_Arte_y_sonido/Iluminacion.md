---
tags: [hasta-el-ultimo-barrio, arte, luz]
estado: túneles implementados, superficie en diseño
---
# Iluminación

**Idea general:** luz de altura andina: sol fuerte, cielo despejado, sombras nítidas y tonos cálidos. Los mapas son pequeños: basta **luz en tiempo real**, sin hornear. El día se reparte entre los niveles para que ninguno se vea igual que el anterior.

## Configuración base del pueblo

- **Directional Light `Sol`:** Realtime, sombras Hard
- **URP Asset:** Shadow Distance 45 m, 2 cascadas, resolución 2048
- **Environment Lighting:** Source = *Gradient*
- **Fog:** lineal (exponencial solo en el nivel 8)
- **SSAO** opcional, intensidad baja

## Túneles (niveles 1-2)

- Sin sol directo. Ambiente de color oscuro, alrededor de `#2A3440`.
- **Nivel 1 · Galería de captación:** piedra clara con **haces de luz** cálidos que entran por aberturas del techo. Cada haz es un plano o cono unlit aditivo más una Spot Light ámbar suave.
- **Nivel 2 · Túnel de presión:** más oscuro, en pizarra y azul petróleo, con lámparas ámbar puntuales (Point Lights de rango corto) y balizas.
- Las plataformas seguras y las baterías son **emisivas en ámbar** para que se vean siempre, aunque la zona esté oscura.
- URP usa Forward+ por defecto, que admite muchas luces. Aun así, conviene dejar pocas Point Lights por tramo.
- Valores reales de niebla y Volume: [Proyecto y configuración](../06_Unity/Proyecto_y_configuracion.md).

## Idea: el juego es un solo día

```
6:00    7:30   8:20   9:30   11:00   12:40   14:00     15:20   16:20   17:20   18:00    18:30
Apert.  N3     N4     N5     N6      N7      N8        N9      N10     N11     N12      Cierre
rosa    fresco nítido dorado blanco  cenital ocre/osc. lavado  dorado  naranja rosa     violeta/oro
```

## Sol (Directional Light, sombras Hard)

| Escena | Rot X | Rot Y | Color | Intensidad | Fuerza de sombra |
|---|---|---|---|---|---|
| CIN_Apertura | 10 | 100 | `#FFC48A` | 1,20 | 0,80 |
| N3 Patio | 35 | 120 | `#FFE9C9` | 1,45 | 0,85 |
| N4 Fuga | 42 | 150 | `#FFF0D6` | 1,55 | 0,85 |
| N5 Mercado | 48 | 165 | `#FFEBC4` | 1,60 | 0,80 |
| N6 Salud | 62 | 180 | `#FFF6E2` | 1,75 | 0,95 |
| N7 Ladera | 68 | 190 | `#FFF3D6` | 1,80 | 0,95 |
| N8 Refugio | 45 | 200 | `#D9A066` | 0,35 | 0,25 |
| N9 Puente | 40 | 215 | `#FFF0CF` | 1,60 | 0,85 |
| N10 Depósito | 24 | 240 | `#FFDDA6` | 1,50 | 0,85 |
| N11 Cruce | 30→22 | 255 | `#FFD7A0`→`#FFC27E` | 1,40 | 0,85 |
| N12 f1 / f2 / f3 / f4 / final | 16/12/8/4/6 | 268 | `#FFB878` `#FFA768` `#FF9A5C` `#F0785A` `#FFB070` | 1,30/1,20/1,10/0,85/1,25 | 0,8→0,9 |
| CIN_Cierre | 8 | 270 | `#FF9A5C` | 1,10 | 0,80 |

*Rot Y es relativo a cada mapa: girar hasta que la sombra principal cruce la zona de juego, no la tape.*

## Ambiente (Environment Lighting: Gradient)

| Escena | Cielo | Horizonte | Suelo | Niebla (color · inicio-fin) |
|---|---|---|---|---|
| CIN_Apertura | `#7E90C8` | `#F2B79A` | `#5C4A46` | `#E9B8A0` · 30-140 |
| N3 | `#8CB8F0` | `#DCE0D6` | `#7A6A5C` | `#C6DAEE` · 40-150 |
| N4 | `#86B4EE` | `#E2D8C8` | `#76604F` | `#C4D6EA` · 40-150 |
| N5 | `#90B8E8` | `#F0D2A4` | `#8A6444` | `#E6D2B4` · 35-130 |
| N6 | `#A4C6F2` | `#F4F0E4` | `#A89C8C` | `#DCE6EE` · 45-160 |
| N7 | `#7FB2F4` | `#F2DDB4` | `#9A7450` | `#EBD9B8` · 30-140 |
| N8 | `#8A6A48` | `#A67C50` | `#4E3A2A` | `#B98A5A` · exponencial 0,09 (clímax 0,18) |
| N9 | `#7CC0F4` | `#E4EEE8` | `#5E6A62` | `#CFE4EE` · 50-180 |
| N10 | `#92A8D8` | `#F4CF98` | `#6E5642` | `#EAC79A` · 35-130 |
| N10 interior | `#16242C` | `#1C323A` | `#0E171C` | `#16242C` · 4-22 |
| N11 | `#8C98C8` | `#F6B878` | `#6A4A3A` | `#EDB486` · 35-130 |
| N12 | `#7A74B0`→`#5E5090` | `#F4A26B`→`#E87A62` | `#5A3C3A` | `#F0A27A` · 30-120 |
| CIN_Cierre | `#6A5C9C` | `#F4A26B` | `#523A40` | `#F0A67E` · 30-130 |

## Volume por escena

Base común: Tonemapping Neutral, Bloom threshold 1,0 intensidad 0,30, Vignette 0,20.

| Escena | Exposición | Contraste | Saturación | Temperatura | Extra |
|---|---|---|---|---|---|
| Apertura | 0,0 | +5 | −5 | +8 | Vignette 0,28 |
| N3 | 0,0 | +5 | −25 → +10 al completar | −4 | |
| N4 | 0,0 (+0,15 al cerrar A) | +10 | −25 → +10 | 0 | Bloom 0,4 en la baliza |
| N5 | +0,05 | +6 | −15 → +16 | +6 | Cookie de toldos |
| N6 | +0,10 (−0,2 alarma) | +14 | −25 → +8 | −6 | |
| N7 | +0,05 | +10 | −25 → +12 | +10 | Distorsión de calor 0,15 (opcional) |
| N8 | −0,25 | +18 | −30 → +5 | +18 | Film Grain 0,15; Vignette 0,38 |
| N9 | +0,05 | +8 | +5 → +15 | −8 | |
| N10 | 0,0 / interior −0,4 | +12 | −15 → +12 | +10 | Cáusticas (cookie) |
| N11 | 0,0 | +10 | +10 | +14 | V‑07: −0,3 local, temp −20 |
| N12 | 0,0 → −0,1 f4 → +0,1 final | +12 | 0 → +20 final | +18 | Vignette 0,32 en f4 |
| Cierre | +0,05 | +6 | +15 | +16 | |

**Regla de color narrativa:** cada barrio empieza con saturación baja (`Color Adjustments` en un Volume local con Blend Distance 4 m) y **la recupera en onda** cuando llega el agua. Es el premio más barato y más fuerte del juego.

## Luces puntuales por escena

| Escena | Luces (máx. 6 visibles) |
|---|---|
| N3 | 1 ámbar en V1; 3 cian de rebote en regaderas al activarse (rango 2, int. 1,2) |
| N4 | Baliza giratoria (spot ámbar 12 m, 50 rpm), 2 cian en la rotura |
| N5 | 4 rebotes cian en caños al final; ninguna antes |
| N6 | 2 giratorias ámbar (solo alarma); foco verde hoja en E1 (forma de ✔ además de color) |
| N7 | Sin puntuales; emisivo en interruptor |
| N8 | 5 faroles (point 7 m `#FFC46B` int. 2), linterna (spot 10 m 45° `#FFE7B8` int. 3 con sombra), fogón (point 9 m `#FF9A4D`, oscila 1,5 Hz ±10 %) |
| N9 | Cookie animada de reflejos bajo el puente |
| N10 | Interior: 1 spot por escotilla con sombra + linterna; columnas emisivas cian |
| N11 | 5 emisivos cian (fuentecitas), sombra fría en V‑07 (point azul `#6F86B8` int. 0,6) |
| N12 | 5 cuencos emisivos; corral: anillo ámbar; toro: luz que viaja roja `#E5484D` → cian `#3FD0D6`; 5 grupos de faroles lejanos (emisivos, sin luz) |

## Código de color

Cian, ámbar, rojo presión, marrón y gris: tabla única en [Estilo visual](Estilo_visual.md).

## Cámara de fotos (dónde mira el ojo)

Composición de cada nivel: primer plano oscuro (arco, toldo), medio iluminado (tarea), fondo con **un hito**: campanario (3), cuesta (4), curva (5), clínica (6), lavadero en lo alto (7), fogón (8), casa de Rumi (9), tanque (10), Y sobre muro naranja (11), fuente a contraluz (12). El hito siempre indica adónde ir.

## Presets y rendimiento

- Un `PresetLuz` (ScriptableObject) por escena con todo lo anterior y un botón *Aplicar*. `TransicionLuz` interpola entre dos (N11, N12).
- Shadow Distance 45, 2 cascadas, 2048. Interior del depósito: sombra del sol apagada.
- Máximo **2 luces con sombra** además del sol.
- **Fotosensibilidad:** ningún destello > 3 Hz; opción "Reducir destellos" convierte giratorias y pulsos en fundidos.

## Cinemáticas

- **Interior de la central (transición):** oscuro, iluminado por el brillo cian de la pantalla y una baliza ámbar
- **Apertura y cierre:** el mismo set del lavadero con luz de amanecer y luz de atardecer. El cambio de luz refuerza el regreso al mismo lugar.
- **Confesión (nivel 12):** luz de la fase 2, sin cambios; el peso lo lleva el silencio.
