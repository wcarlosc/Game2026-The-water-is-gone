---
tags: [the-water-is-gone, indice]
---
# The water is gone · Documentación

Documentación única del juego. Esta carpeta se usa como **`Docs/` en la raíz del proyecto de Unity** (al lado de `Assets/`, no dentro: así Unity no la importa ni crea `.meta`).

**El juego en una línea:** una aventura 3D low poly en un pueblo andino ficticio, donde una vizcacha técnica y su dron devuelven el agua a tres barrios, un centro de salud y un refugio, y descubren que lo difícil no es reparar sino **repartir**.

| Dato | Valor |
|---|---|
| Motor | Unity **6000.6.0f1** · URP 17.6 |
| Niveles | 12 → 1-2 en 2.5D (dron) · 3-12 en 3D (vizcacha) |
| Duración estimada | unos 48 min del 3 al 12, más los túneles |
| Plataforma | Windows 64 bits, 1920×1080 a 60 FPS |
| Carpeta del juego | `Assets/` |

## Estado (28/11/2026)

| Parte | Estado |
|---|---|
| Niveles 1 y 2 | **Implementados** y encadenados. Falta sonido, partículas y ajuste de dificultad |
| Vizcacha en tercera persona | **Prototipo** en `SC_Vizcacha_3raPersona` (caminar, correr, saltar, 9 acciones) |
| Árboles andinos (12 prefabs) | **Importados** |
| Niveles 3 y 4 | **Implementados** (primera versión) y encadenados tras el 2. Faltan vecinos, cinemática y mejoras de animación |
| Niveles 5 a 12 | **Diseñados**, sin construir |
| Menú, cinemáticas, guardado, telemetría | **Diseñados**, sin construir |

## Mapa

| Carpeta | Responde a | Documentos |
|---|---|---|
| `01_Concepto` | ¿Qué juego es y por qué? | [Idea central](01_Concepto/Idea_central.md) · [Visión y reglas](01_Concepto/Vision_y_reglas.md) · [Historia](01_Concepto/Historia.md) · [Aprendizaje](01_Concepto/Aprendizaje.md) · [Fuentes y datos reales](01_Concepto/Fuentes.md) |
| `02_Personajes` | ¿Quién sale? | [Illari](02_Personajes/Illari_vizcacha.md) · [Chaski](02_Personajes/Chaski_dron.md) · [Habitantes del pueblo](02_Personajes/Habitantes.md) |
| `03_Arte_y_sonido` | ¿Cómo se ve y suena? | [Estilo visual](03_Arte_y_sonido/Estilo_visual.md) · [Iluminación](03_Arte_y_sonido/Iluminacion.md) · [Sonido y música](03_Arte_y_sonido/Sonido_y_musica.md) |
| `04_Niveles` | ¿Qué pasa en cada nivel? | [Niveles 1-2](04_Niveles/N01-N02_Tuneles.md) · [Reglas de los niveles 3D](04_Niveles/Reglas_niveles_3D.md) · [N03 Patio de la central](04_Niveles/N03_Patio_de_la_central.md) · [N04 Calle de la fuga](04_Niveles/N04_Calle_de_la_fuga.md) · [N05 Pasaje del mercado](04_Niveles/N05_Pasaje_del_mercado.md) · [N06 Centro de salud](04_Niveles/N06_Centro_de_salud.md) · [N07 Barrio de la ladera](04_Niveles/N07_Barrio_de_la_ladera.md) · [N08 Refugio comunitario](04_Niveles/N08_Refugio_comunitario.md) · [N09 Barrio del puente](04_Niveles/N09_Barrio_del_puente.md) · [N10 Depósito central](04_Niveles/N10_Deposito_central.md) · [N11 Cruce de distribución](04_Niveles/N11_Cruce_de_distribucion.md) · [N12 Plaza de control](04_Niveles/N12_Plaza_de_control.md) · [Obstáculos y peligros](04_Niveles/Obstaculos.md) · [Dificultad progresiva](04_Niveles/Dificultad.md) |
| `05_Sistemas` | ¿Qué reglas tiene? | [Reglas de juego](05_Sistemas/Reglas_de_juego.md) · [Mecánicas y controles](05_Sistemas/Mecanicas_y_controles.md) · [Red de agua y energía](05_Sistemas/Red_de_agua_y_energia.md) · [Interfaz y textos](05_Sistemas/Interfaz_y_textos.md) · [Cinemáticas](05_Sistemas/Cinematicas.md) |
| `06_Unity` | ¿Cómo está hecho o se hará? | [Proyecto y configuración](06_Unity/Proyecto_y_configuracion.md) · [Estructura de carpetas](06_Unity/Estructura_de_carpetas.md) · [Assets y prefabs](06_Unity/Assets_y_prefabs.md) · [Assets pendientes](06_Unity/Assets_pendientes.md) · [Scripts actuales](06_Unity/Scripts_actuales.md) · [Niveles 1-2 · Implementación](06_Unity/N01-N02_Implementacion.md) · [Niveles 3-12 · Implementación](06_Unity/N03-N12_Implementacion.md) · [Flujo de trabajo](06_Unity/Flujo_de_trabajo.md) |
| `07_Produccion_y_feria` | ¿En qué orden y para cuándo? | [Plan de producción y pruebas](07_Produccion_y_feria/Plan_de_produccion_y_pruebas.md) · [Feria de Proyectos 2026](07_Produccion_y_feria/Feria_de_Proyectos_2026.md) |
| `Referencias` | Láminas de concepto y bases de la feria | imágenes y PDF |

## Cómo usar estos documentos en cambios futuros

### Cada dato vive en un solo lugar

| Si cambias… | Edita | Y revisa |
|---|---|---|
| Un valor de reparto, energía, puntaje o ariete | [Red de agua y energía](05_Sistemas/Red_de_agua_y_energia.md) | Las pruebas unitarias de [Plan de producción y pruebas](07_Produccion_y_feria/Plan_de_produccion_y_pruebas.md) |
| Movimiento, controles o válvula | [Mecánicas y controles](05_Sistemas/Mecanicas_y_controles.md) | Huecos y pasillos de los niveles |
| Un peligro | [Obstáculos y peligros](04_Niveles/Obstaculos.md) | La tabla del nivel que lo usa |
| Velocidades, tiempos o modos | [Dificultad progresiva](04_Niveles/Dificultad.md) | El nivel |
| Misión, mapa o diálogos de un nivel | `04_Niveles/Nxx_….md` | [Historia](01_Concepto/Historia.md) si toca la historia |
| Sol, niebla o Volume | [Iluminación](03_Arte_y_sonido/Iluminacion.md) | — |
| Textos de pantalla | [Interfaz y textos](05_Sistemas/Interfaz_y_textos.md) | `Textos_es.json` cuando exista |
| Un script, prefab, escena, layer o paquete **ya hecho** | `06_Unity` | El estado de esta página |
| Algo de la historia o del tema central | [Historia](01_Concepto/Historia.md) | [Idea central](01_Concepto/Idea_central.md) **no se edita**: es el documento entregado |

### Reglas

1. **Código y docs en el mismo commit.** Si el código cambia un valor, el documento cambia con él.
2. **`06_Unity` describe lo que existe**, salvo los dos documentos marcados como diseño ([Niveles 3-12 · Implementación](06_Unity/N03-N12_Implementacion.md) y [Assets pendientes](06_Unity/Assets_pendientes.md)). Cuando algo se implementa, pasa de ahí a [Scripts actuales](06_Unity/Scripts_actuales.md) o [Assets y prefabs](06_Unity/Assets_y_prefabs.md).
3. **Si el código y el documento se contradicen**, gana el código para lo ya implementado, y se corrige el documento. Gana el documento para lo que aún no se construye.
4. Todo cambio de diseño se anota en [Registro de cambios](CHANGELOG.md) con fecha y motivo.
5. Enlaces siempre relativos en Markdown (`[texto](../carpeta/archivo.md)`), para que funcionen en GitHub, VS Code y Obsidian. Nombres de archivo sin espacios ni tildes.
6. ✔ en un número significa **comprobado por simulación**. Si se cambia, hay que volver a comprobarlo.

### Para empezar según tu tarea

| Quiero… | Leer en este orden |
|---|---|
| Entender el juego | [Idea central](01_Concepto/Idea_central.md) → [Visión y reglas](01_Concepto/Vision_y_reglas.md) → [Historia](01_Concepto/Historia.md) |
| Construir un nivel | [Reglas de los niveles 3D](04_Niveles/Reglas_niveles_3D.md) → la ficha Nxx → [Obstáculos y peligros](04_Niveles/Obstaculos.md) → [Iluminación](03_Arte_y_sonido/Iluminacion.md) |
| Programar la red de agua | [Red de agua y energía](05_Sistemas/Red_de_agua_y_energia.md) → [Niveles 3-12 · Implementación](06_Unity/N03-N12_Implementacion.md) |
| Tocar los túneles | [Niveles 1-2 · Implementación](06_Unity/N01-N02_Implementacion.md) → [Scripts actuales](06_Unity/Scripts_actuales.md) → [Flujo de trabajo](06_Unity/Flujo_de_trabajo.md) |
| Modelar o animar | [Estilo visual](03_Arte_y_sonido/Estilo_visual.md) → [Assets pendientes](06_Unity/Assets_pendientes.md) |
| Probar | [Plan de producción y pruebas](07_Produccion_y_feria/Plan_de_produccion_y_pruebas.md) |

## Decisiones abiertas

- [ ] El equipo debe aprobar las ampliaciones a la idea central ([Visión y reglas](01_Concepto/Vision_y_reglas.md))
- [ ] ¿Actualizar a Unity 6000.6.5f1 o fijar 6000.6.0f1 para todos? ([Proyecto y configuración](06_Unity/Proyecto_y_configuracion.md))
- [ ] Revisión de los términos quechuas con un hablante ([Fuentes y datos reales](01_Concepto/Fuentes.md))
- [ ] Build Profiles: quitar `Assets/Scenes/SampleScene.unity`, que ya no existe ([Proyecto y configuración](06_Unity/Proyecto_y_configuracion.md))
