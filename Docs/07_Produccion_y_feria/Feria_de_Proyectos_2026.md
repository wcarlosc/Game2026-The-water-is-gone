---
tags: [hasta-el-ultimo-barrio, feria, categoria-ii]
---
# Feria de Proyectos 2026 · Plan (Categoría II)

Plan para presentar el juego en la Feria de Proyectos de la EPIS (UNSA), según las bases en [Bases (PDF)](../Referencias/Bases_Feria_2026.pdf). La idea del juego está en [Idea central](../01_Concepto/Idea_central.md) y su implementación en [Reglas de juego](../05_Sistemas/Reglas_de_juego.md).

## Fechas clave

| Fecha | Qué |
|---|---|
| **Hasta el 30/11** | Inscripción (formulario de registro con la descripción general del proyecto) |
| **Hasta el 07/12, 23:59** | Entrega del **artículo IEEE** + diapositivas + 1 documento extra (máx. 3 archivos) |
| **11/12, desde las 10:00** | Presentación **virtual** (Google Meet): **video MP4 de 7 min** + ~10 min de preguntas del jurado |
| 14/12 | Resultados por correo institucional |
| 16/12, 10:00 | Premiación presencial (auditorio EPIS) |

- Exponen como máximo **3 integrantes** (equipo de hasta 5).
- Usar la **plantilla PPTX** oficial (está en el Site).
- El jurado son profesionales de **software y gestión de proyectos**, no críticos de videojuegos.

## Rúbrica de la Categoría II

| Criterio | Puntos | Qué presentamos |
|---|---|---|
| Objetivos | 10 | 1 objetivo general + 3-4 específicos medibles |
| Alcance | 10 | Qué entra en el prototipo y qué no, recursos y cronograma |
| Justificación (responsabilidad social) | 15 | Acceso equitativo al agua, con datos reales citados |
| Metodología | 15 | 2-3 fases documentadas |
| **Artefactos empleados** | **20** | Kanban, gestión de requisitos (REM), modelamiento |
| **Artefactos desarrollados** | **30** | Requisitos, riesgos, métricas, pruebas, trazabilidad, mockups, arquitectura, diseño |

> [!IMPORTANT]
> La Categoría II **no puntúa el prototipo funcional**: el 50 % de la nota son artefactos. Los cambios al juego solo valen la pena si generan un artefacto o refuerzan la justificación.

Las bases piden además **innovación con algoritmos o tecnologías emergentes**, y entre los tópicos de la categoría están: modelo del negocio y capa de datos, atributos de calidad, impacto socioeconómico y responsabilidad social.

## Objetivos y alcance (borrador)

**Objetivo general:** desarrollar un videojuego educativo que muestre cómo funciona una red de distribución de agua y el dilema del reparto equitativo en un pueblo andino.

**Objetivos específicos** (ajustar):
1. Modelar la red de agua como un grafo con reglas de conectividad y reparto proporcional.
2. Implementar un prototipo jugable: túneles de inspección (dron) y un nivel de reparto.
3. Medir la usabilidad (SUS) y la comprensión del reparto (prueba pre/post) con 10-20 usuarios.
4. Registrar métricas de juego (choques, tiempo, decisiones) para evaluar la dificultad y el aprendizaje.

**Alcance del prototipo:**
- Entra: niveles 1-2 (dron, 2.5D) + un nivel de reparto con 5 puntos de servicio + telemetría.
- Queda fuera: niveles 3-12 completos en 3D, cinemáticas largas, música.

## Aportes del proyecto

### Educativos (qué aprende el jugador)

| Aporte | Dónde se ve | Qué enseña |
|---|---|---|
| Pensamiento sistémico | Tramos que solo reciben agua si el anterior la tiene | Una falla afecta a sectores lejanos |
| **Reparto equitativo** | `caudal_i = Q × (aᵢ/rᵢ) / Σ(aⱼ/rⱼ)`: abrir del todo el ramal cercano deja a la ladera bajo el mínimo | Lo rápido para un sector perjudica a otro (**aporte social central**) |
| Mantenimiento de infraestructura | Residuos y piezas rotas en los túneles | La basura y el abandono dañan servicios básicos |
| Consecuencias visibles | Lavadero, centro de salud, refugio | Une la acción técnica con su impacto en la comunidad |
| Gestión de recursos | Combustible limitado, baterías fuera de la ruta | Evaluar costo y beneficio antes de actuar |
| Identidad local | Sillar, ichu, animales andinos | Un problema real en un contexto cercano |

### De investigación formativa (qué investigamos nosotros)

- **Diseño de un *serious game*** con el marco **MDA** (Mecánicas → Dinámicas → Estética): cada mecánica representa un concepto real.
- **Modelo simplificado de distribución hidráulica:** grafo + reparto proporcional según la resistencia (la altura).
- **Metodología iterativa documentada:** concepto → prototipo → blockout → pruebas → iteración.
- **Generación de niveles por código** (`ConstructorTuneles.cs`): reproducible y mantenible.
- **Iteración basada en pruebas:** bugs reales detectados y corregidos (ver Registro de bugs).

## Artefactos

### Empleados (20 puntos)

- **Kanban** en GitHub Projects: tarjetas por requisito y por bug (reconstruir lo hecho desde el historial de commits).
- **Gestión de requisitos (REM):** plantilla con ID, prioridad, estado y origen.
- **UML** con draw.io o PlantUML.
- **MDA** como marco de diseño de juegos.
- **ISO/IEC 25010** para los atributos de calidad.

### Desarrollados (30 puntos)

| Artefacto | Contenido |
|---|---|
| Catálogo de requisitos | RF: impulso con inercia, aterrizaje en `Seguro`, choque en `Peligro`, combustible, baterías, reparto de agua, panel de estado. RNF: 60 FPS, teclado o mando, legibilidad ámbar/cian, sesión de 5-10 min |
| Elicitación | Fuentes: [Idea central](../01_Concepto/Idea_central.md), encuestas breves a jugadores, referentes |
| Riesgos de requisitos | Probabilidad × impacto: modelo hidráulico demasiado simple, dificultad excesiva, alcance de 12 niveles, poco tiempo de pruebas |
| Trazabilidad | Requisito → script o escena → caso de prueba. Ej.: RF-05 Aterrizaje → `DronController.LlegaDesdeArriba` → CP-05 |
| Pruebas | Casos de prueba + pruebas automatizadas (Unity Test Framework) sobre la lógica de reparto + registro de bugs |
| Métricas | Choques por tramo, tiempo por nivel, % que logra el reparto equitativo, SUS, resultados pre/post |
| Mockups | Láminas de niveles (ya existen), HUD, panel de los 5 puntos |
| Arquitectura | Componentes: `GameManager` (persistente), `LevelManager`, `DronController`, red de agua, HUD, telemetría |
| Diseño | Diagrama de clases + estados del dron (Volando → Posado → Chocando → Reapareciendo) + secuencia del choque |
| Modelamiento funcional | Casos de uso (jugador; docente si se incluye) |

### Tópicos de la categoría

- **Modelo del negocio:** Lean Canvas breve. Usuarios: colegios (ciudadanía, CTA), campañas de la empresa de agua o de la municipalidad. Distribución gratuita (itch.io o WebGL).
- **Capa de datos:** telemetría y progreso en JSON + diagrama ER sencillo.
- **Atributos de calidad (ISO 25010)**, cada uno con su medición:
  - Usabilidad → SUS
  - Eficiencia de desempeño → FPS
  - Fiabilidad → bugs detectados y corregidos
  - Mantenibilidad → constructor de niveles por código
- **Innovación técnica:** red de agua como grafo (BFS + reparto proporcional) y generación de niveles por código.

## Cambios al juego (por prioridad)

1. **Prototipo del reparto de agua** (niveles 10 y 12 combinados, puede ser en vista superior):
   - Red modelada como **grafo**: BFS/DFS para la conectividad + reparto proporcional con resistencia.
   - Panel de los 5 puntos de servicio con el mínimo de cada uno.
   - Botón **"¿Qué pasaría si…?"**: al mover una válvula, muestra cómo cambia el caudal de cada barrio antes de confirmar.
   - Opcional: flujo máximo (Edmonds-Karp) para comparar la solución del jugador con la óptima.
2. **Telemetría en JSON:** choques por tramo, tiempo, combustible, decisiones de válvulas, si se logró el reparto. Con eso, **mapa de calor de choques** del túnel.
3. **Tarjetas de NPCs con consecuencias** (1-2 líneas cuando un punto se queda sin agua):
   - Cuy del centro de salud: *"Sin agua no podemos esterilizar el instrumental."*
   - Alpaca vecina: *"Llevo dos días bajando a la fuente de la plaza con baldes."*
4. Si sobra tiempo:
   - **El dron diagnostica:** marca fallas en los túneles y esas marcas definen qué está roto en el nivel de reparto.
   - **Residuos que obstruyen:** cada montón reduce la capacidad de su tramo.
   - **Dificultad adaptativa:** tras 3 choques en el mismo tramo, un poco más de combustible.

> [!WARNING]
> No hacer ahora: terminar los 12 niveles, cinemáticas largas, sistema de diálogos complejo, IA generativa sin tiempo para hacerla bien.

### Historia (bajo costo)

- **Inicio y cierre en el mismo lugar:** grifo seco del lavadero → grifo que corre. Es el gancho del video.
- **Decisión con costo moral:** la solución rápida "gana" un sector y el juego muestra quién quedó fuera.
- **Contexto real de Arequipa:** si hay un corte de agua documentado (SEDAPAR, INEI, SUNASS), citarlo con su fuente al inicio. No usar cifras sin fuente.

## Evaluación con usuarios

- **10-20 personas.**
- **Prueba pre/post:** 5-6 preguntas sobre redes y reparto. Ej.: *"Si abres totalmente la válvula del barrio cercano, ¿qué pasa con el barrio alto?"*
- **SUS** (System Usability Scale) para la usabilidad.
- **Métricas del juego** exportadas de la telemetría.
- Pregunta de investigación: *¿Un videojuego sobre distribución de agua mejora la comprensión del funcionamiento de una red y del reparto equitativo?*

## Registro de bugs

| ID | Problema | Causa | Solución |
|---|---|---|---|
| BUG-01 | El dron chocaba con obstáculos irregulares sin tocarlos | `ColliderObstaculo` usaba una caja alineada a los ejes (bounds en mundo), que en piezas giradas o irregulares cubría espacio vacío | `MeshCollider` con la malla real, encogido 12 % alrededor de su centro |
| BUG-02 | Morir al aterrizar en un checkpoint tras una caída rápida | Aterrizar a más de 3 m/s contaba como choque; en el borde, la base redonda de la cápsula daba normales inclinadas que no contaban como aterrizaje | Pisar desde arriba siempre cuenta; `LlegaDesdeArriba` acepta normales > 0,5 o contacto en la cara superior |

## Cronograma

| Fecha | Tarea |
|---|---|
| **Antes del 30/11** | **Inscripción**; Kanban armado; objetivos, alcance y justificación redactados |
| 24-29/11 | Prototipo del reparto + pruebas unitarias + telemetría |
| 25-30/11 | Requisitos, trazabilidad, riesgos, UML |
| 30/11-02/12 | Pruebas con usuarios (pre/post + SUS) |
| 03-07/12 | Artículo IEEE + diapositivas (entrega **07/12, 23:59**) |
| 08-10/12 | Video MP4 de 7 min |

## Video de 7 minutos

| Tiempo | Contenido |
|---|---|
| 0:00-0:45 | Gancho: grifo seco + problema real con su fuente |
| 0:45-1:30 | Objetivos, alcance, justificación |
| 1:30-3:30 | Metodología y artefactos: Kanban, requisitos, trazabilidad, arquitectura, pruebas |
| 3:30-5:30 | Juego en acción: túnel del dron + reparto de agua con el dilema |
| 5:30-6:30 | Resultados: SUS, pre/post, métricas, mapa de calor |
| 6:30-7:00 | Conclusiones y trabajo futuro (niveles 3-12, uso en colegios) |

## Preguntas probables del jurado

- **"¿En qué se diferencia de un juego cualquiera?"** El problema central (reparto equitativo) es la mecánica: no se gana sin entenderlo.
- **"¿Para quién es?"** Escolares de secundaria / ciudadanía / capacitación (definir uno).
- **"¿Cómo saben que enseña algo?"** Prueba pre/post y métricas del juego.
- **"¿Es realista el modelo hidráulico?"** Es simplificado a propósito para que se entienda; explicar qué se simplificó y por qué.
- **"¿Qué metodología usaron y cómo controlaron la calidad?"** Fases, Kanban, trazabilidad, pruebas, ISO 25010.
- **"¿Qué sigue?"** Niveles 3-12, prueba en un colegio, modo docente con estadísticas.
