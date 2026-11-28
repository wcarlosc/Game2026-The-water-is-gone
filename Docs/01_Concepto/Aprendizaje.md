---
tags: [hasta-el-ultimo-barrio, aprendizaje, feria]
---
# Aprendizaje

## Principio

**No se gana sin entender.** Cada nivel tiene un concepto que es la llave del nivel. Nada de textos obligatorios ni preguntas dentro del juego. Se aprende en cuatro pasos: *ver* (el agua hace algo raro) → *probar* (mi plan falla) → *entender* (cambia mi plan) → *usar* (clímax bajo presión).

## Objetivos de aprendizaje

Al terminar, el jugador puede:

1. **Explicar** que una red es un sistema: una falla o decisión en un punto afecta a puntos lejanos.
2. **Aplicar** el orden de aislamiento de una rotura y justificar por qué se opera despacio.
3. **Predecir** qué pasa con los demás sectores al abrir por completo el ramal más cercano.
4. **Distinguir** igualdad (mismas aperturas) de equidad (mismo servicio).
5. **Identificar** puntos únicos de falla y proponer respaldo con recursos limitados.
6. **Relacionar** residuos, conexiones clandestinas y falta de mantenimiento con cortes de servicio.
7. **Valorar** la corresponsabilidad: el mantenimiento compartido sostiene el reparto.

## Matriz por nivel

| Nivel | Concepto | Cómo se vive (mecánica) | Error típico que el juego provoca | Evidencia en telemetría |
|---|---|---|---|---|
| 3 | Dirección y continuidad del flujo | Seguir el frente, hallar el ramal mudo | Creer que todo se activa a la vez | Intentos hasta hallar el tapón |
| 4 | Aislamiento, retorno, ariete | Orden A-B-C, girar suave | Cerrar rápido y por abajo | Orden elegido, reventones |
| 5 | Residuos, obstrucción que se traslada, conexión clandestina | Limpiar de abajo arriba | Limpiar lo primero que se ve | Orden de rejillas |
| 6 | Reserva, prioridad, pérdida por quiebres | Ruta de la manguera | Tomar el camino corto | Quiebres finales |
| 7 | Altura, energía, cebado, costo del acarreo | Garrafón y bomba | Correr y derramar | Litros al llegar, ruta |
| 8 | Calidad, purga, zonas fuera de plano | Purgar en orden, guiar | Abrir sin purgar | Apertura turbia sí/no |
| 9 | Redundancia, recurso variable | Niveles del río | Buscar una única posición | Cambios de compuerta |
| 10 | Recurso compartido, demanda variable | Dos columnas | Abrir todo | Tiempo bajo mínimo de B |
| 11 | Punto único de falla, anillo | Colocar 3 enlaces | Reforzar lo ya fuerte | Enlaces, n.º de puentes |
| 12 | Equidad, uso ornamental, gobernanza | Cinco válvulas, fuente, vecinos | Igualar aperturas | Intentos, varianza, simulaciones |

## Habilidades transversales

| Habilidad | Dónde |
|---|---|
| Pensamiento sistémico | 3, 10, 11, 12 |
| Descomposición y secuencia | 4, 5, 8 |
| Formular y probar hipótesis | "¿Qué pasaría si…?" en 10 y 12, consola en 11 |
| Gestión de recursos | Batería contra fugas opcionales |
| Toma de perspectiva | 7 (acarrear), 8 (crías), 12 (cada vecino) |
| Responsabilidad y honestidad | V‑07 |

## Conceptos de informática que hay detrás (para el jurado)

| Concepto | Dónde |
|---|---|
| Grafos, BFS | Toda la red |
| Puentes de un grafo (Tarjan) | Nivel 11 |
| Reparto proporcional, espacio de soluciones | 10 y 12 |
| Máquinas de estados | Jugador, fases, vecinos |
| Simulación y verificación por fuerza bruta | Balance de 10, 11 y 12 |
| Dificultad adaptativa basada en eventos | Todos |

## Qué es fiel y qué está simplificado

| Tema | En el juego | En la realidad |
|---|---|---|
| Reparto | Proporcional a apertura/resistencia | No lineal; depende de diámetros, longitudes, rugosidad y alturas |
| Ariete | Pulso visible, 12 m/s, rompe al instante | Onda mucho más rápida; efecto según material, velocidad y tiempo de cierre |
| Cierre lento | "Tensión" con umbral | Cierre lento cuando el tiempo supera 2L/a |
| Cebado | Litros mínimos | Llenar carcasa y succión; depende de la bomba |
| Purga | Orden fijo, color | Protocolos de desinfección, cloro residual, muestreo |
| Agua de río (9) | Solo mueve la rueda | Necesita tratamiento para consumo |

> Decirlo abiertamente suma puntos: se simplificó **para que se entienda la relación causa‑efecto**, no para imitar un simulador hidráulico.

## Instrumentos de evaluación

### Prueba pre/post (10 preguntas; marcar una)

| # | Pregunta | Opciones | Resp. |
|---|---|---|---|
| 1 | Si un tramo de tubería no tiene agua, los que vienen después… | a) igual tienen · b) tampoco tienen, salvo que haya otra ruta · c) tienen más presión | **b** |
| 2 | Para reparar una rotura lo primero es… | a) abrir todo para que baje la presión · b) cerrar aguas arriba y luego aguas abajo · c) cerrar solo aguas abajo | **b** |
| 3 | Cerrar una válvula de golpe puede… | a) ahorrar agua · b) crear una sobrepresión que daña la red · c) no tiene efecto | **b** |
| 4 | Si limpias primero la rejilla de arriba y dejas la de abajo… | a) todo mejora · b) la basura puede trasladarse y tapar abajo · c) la de abajo se limpia sola | **b** |
| 5 | Un barrio alto, comparado con uno bajo, con la misma apertura recibe… | a) más · b) igual · c) menos | **c** |
| 6 | Si abres del todo la válvula del barrio cercano… | a) el barrio alto recibe menos · b) nadie cambia · c) todos reciben más | **a** |
| 7 | Tras un corte, al volver el agua conviene… | a) usarla de inmediato · b) dejar correr/purgar hasta que salga clara · c) cerrar la red | **b** |
| 8 | Una red es más resistente cuando… | a) cada barrio tiene un único tubo grueso · b) hay más de un camino hacia cada barrio · c) tiene menos válvulas | **b** |
| 9 | Repartir con equidad es… | a) abrir igual todas las válvulas · b) que todos alcancen su mínimo aunque las aperturas sean distintas · c) dar más a quien más reclama | **b** |
| 10 | Con poca agua, una fuente ornamental debería… | a) funcionar igual · b) recircular o cerrarse · c) tener prioridad | **b** |

Aplicar **antes** y **después** con el orden de opciones mezclado. Reportar media, desviación y ganancia normalizada `g = (post − pre)/(10 − pre)`. Con 10-20 personas: prueba de Wilcoxon para muestras relacionadas; declarar el tamaño de muestra como limitación.

### Diversión y usabilidad

- **SUS** estándar (10 ítems).
- **Mini encuesta de diversión** (1-5): "Quise seguir jugando", "En algún momento me reí", "Me aburrí" (inversa), "Contaría este juego a alguien", "El final me importó".
- **Observación:** marcar cada minuto la cara (😀 😐 😴). Dos 😴 seguidos en un nivel = rediseñar ese tramo.

### Preguntas abiertas (entrevista de 3 min)

1. ¿Qué rompió la tubería?
2. ¿Por qué la ladera recibía menos?
3. ¿Qué harías en tu barrio el lunes?

## Modo docente (si sobra tiempo)

Selector de niveles, pantalla con resumen de telemetría y una ficha de conversación por acto:

- **Acto I:** ¿Quién decide qué se arregla primero?
- **Acto II:** ¿Quién no reclama y por qué?
- **Acto III:** ¿Es justo dar lo mismo a todos?
