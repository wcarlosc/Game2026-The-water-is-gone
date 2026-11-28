---
tags: [hasta-el-ultimo-barrio, produccion, pruebas]
---
# Plan de producción y pruebas

## Realidad del calendario

Los diez niveles completos **no caben** antes de la entrega de la feria (07/12/2026). [Feria de Proyectos 2026](Feria_de_Proyectos_2026.md) ya lo reconoce: la Categoría II no puntúa el prototipo, puntúa artefactos. Por eso hay dos entregas.

### Entrega 1 · Feria (hasta el 07/12)

**Rebanada vertical: N12 fases 1-3 sin cinemáticas + lógica de N11 en pruebas unitarias.** Es donde está el aporte (reparto, equidad, algoritmo). Y esta documentación aporta directamente a los artefactos:

| Artefacto de la rúbrica | Sale de |
|---|---|
| Catálogo de requisitos | Reglas de [Mecánicas y controles](../05_Sistemas/Mecanicas_y_controles.md), [Red de agua y energía](../05_Sistemas/Red_de_agua_y_energia.md) y CP de cada nivel |
| Trazabilidad | Tabla de abajo |
| Pruebas | CP‑03.1 … CP‑12.7 + unitarias |
| Métricas | Telemetría |
| Riesgos | Tabla de abajo |
| Mockups | Mapas de nivel, HUD, láminas |
| Arquitectura y diseño | [Niveles 3-12 · Implementación](../06_Unity/N03-N12_Implementacion.md) |

### Entrega 2 · Juego completo (después de la feria)

| Etapa | Contenido | Esfuerzo (días‑persona) |
|---|---|---|
| E0 Limpieza | Build settings, mover scripts, HUD común, guardado | 3 |
| E1 Núcleo | Illari final, válvula táctil, red + frente, pulso, punto de control | 12 |
| E2 Reparto | `RepartoAgua`, N10 y N12 en gris, pruebas unitarias | 8 |
| E3 Acto I | N3, N4, N5 en gris jugables | 14 |
| E4 Prueba de diversión 1 | 5 personas, ajustar o recortar | 3 |
| E5 Acto II | N6, N7, N8, N9 en gris | 20 |
| E6 N11 | Construcción + canaletas | 7 |
| E7 Prueba de diversión 2 | 8 personas | 3 |
| E8 Vestido y luz | 10 niveles × 1,5 | 15 |
| E9 Personajes y animación | 4 modelos + 11 clips | 14 |
| E10 Sonido y música | | 8 |
| E11 Cinemáticas, menús, créditos | | 8 |
| E12 Pulido, accesibilidad, pruebas | | 10 |
| | **Total** | **≈ 125 días‑persona** (5 personas: 5-6 semanas a tiempo completo; unas 12 a medio tiempo) |

**Regla de oro:** ningún nivel se viste hasta que en gris sea divertido (E4 y E7).

## Recortes

En este orden, sin romper historia ni aprendizaje:

1. Cosméticos, logros, Maestra.
2. N6: manguera sin física (cinta que se pinta en el suelo y cuenta quiebres).
3. N9: sin rueda ni troncos; solo 3 estados del río y el regreso.
4. N11: sin canaletas; teleférico/escaleras.
5. N8: solo una cría (Uma).
6. N12 fase 4: una sola embestida.
7. Fusionar N3 con N4 y N10 con N12.
8. **Mínimo que conserva el mensaje:** N4, N5, N7, N8, N12.

Nunca recortar: válvula táctil, saturación por barrio, capas de música, confesión, fuente.

## Trazabilidad

| Requisito | Descripción | Implementa | Se prueba en |
|---|---|---|---|
| RF‑10 | Mover, correr, saltar en tercera persona | `IllariController` | CP‑03.1 |
| RF‑11 | Activación por conectividad | `RedAgua`, `GrafoRed` | CP‑03.2 |
| RF‑12 | Válvula con tensión y ariete | `ValvulaTactil`, `PulsoAriete` | CP‑04.1, 12.4 |
| RF‑13 | Orden de aislamiento y retorno | `N04` | CP‑04.2, 04.3 |
| RF‑14 | Residuos en cascada | `RejillaBasura` | CP‑05.1 |
| RF‑15 | Persecución superable | `OlaPersecucion` | CP‑05.2 |
| RF‑16 | Manguera y caudal por quiebres | `MangueraVerlet` | CP‑06.1, 06.2 |
| RF‑17 | Cebado con litros mínimos | `BombaCebado` | CP‑07.1 |
| RF‑18 | Purga y turbidez | `Purga` | CP‑08.3 |
| RF‑19 | Estados de río sin bloqueo | `NivelRio` | CP‑09.1, 09.2 |
| RF‑20 | Reparto de dos salidas por fases | `RedReparto` | CP‑10.1, 10.2 |
| RF‑21 | Detección de puntos únicos de falla | `GrafoRed` | CP‑11.1 |
| RF‑22 | Reparto de cinco puntos + fuente | `RedReparto`, `PlazaControl` | CP‑12.1, 12.2, 12.3 |
| RF‑23 | Petición a vecinos | `VecinoValvula` | CP‑12.4 |
| RF‑24 | Energía, puntaje, reinicio | `LevelManager` | CP‑G1, G2 |
| RF‑25 | Telemetría con consentimiento | `Telemetria` | CP‑G5 |
| RNF‑01 | 60 FPS a 1080p | — | CP‑05.5, 08.5 |
| RNF‑02 | Sin depender de color o sonido | UI | CP‑08.1, 10.5 |
| RNF‑03 | Sin destellos > 3 Hz | VFX | CP‑08.6 |
| RNF‑04 | Nivel ≤ 7 min de media | — | Telemetría |

### Casos generales

- [ ] CP‑G1 Quedarse sin batería reinicia con la energía con que se empezó.
- [ ] CP‑G2 El quinto choque reinicia; en Paseo no.
- [ ] CP‑G3 Guardar, cerrar y continuar conserva páginas, fugas, gotas y variante.
- [ ] CP‑G4 Completar los 10 niveles seguidos sin errores en consola.
- [ ] CP‑G5 Rechazar la telemetría no crea archivos.
- [ ] CP‑G6 Todo se juega con mando y con teclado.
- [ ] CP‑G7 Toda cinemática se salta y deja el mundo en el estado correcto.
- [ ] CP‑G8 Nadie puede salir del mapa en 10 min de intentos a propósito.

### Pruebas unitarias (Test Framework ya instalado)

| Prueba | Esperado |
|---|---|
| N10 todo abierto | 37,4 / 17,0 (±0,1) |
| N10 A 0,51 B 1 Q 60 | cumple fases 1, 2, 3, 5 |
| N10 A 0,51 B 1 Q 54 | cumple fase 4 |
| N12 abierto, fuente 1, n=9 | 19,9 / 16,6 / 7,7 / 12,4 / 10,0 / 28,4 |
| N12 abierto, fuente 0, n=9 | 27,8 / 23,2 / 10,7 / 17,4 / 13,9 |
| N12 40/50/100/50/70, n=0…9 | cumple |
| N12 fuente ≥ 0,3, malla 10 % | 0 soluciones |
| Todo cerrado | ceros, sin división por cero |
| Válvula a 0,75/s | revienta en 0,89 s (±0,03) |
| Válvula a 0,30/s | cierra en 3,33 s sin ariete |
| N11 red base | 7 puentes |
| N11, 20 combinaciones | exactamente 5 sin puentes |

## Prueba de diversión (protocolo de 25 min)

1. Sin explicar nada. Grabar pantalla y cara (con permiso).
2. N4 completo + 5 min de N5.
3. Anotar: primer momento de risa, primera duda > 20 s, primer bostezo, ¿quiso seguir?
4. Tres preguntas: ¿qué fue lo mejor?, ¿qué te aburrió?, ¿qué le contarías a un amigo?
5. **Criterio:** 4 de 5 quieren seguir y nadie se aburre dos minutos seguidos. Si no, se rediseña antes de vestir.

## Riesgos

| Riesgo | Prob. | Impacto | Respuesta |
|---|---|---|---|
| Alcance demasiado grande | Alta | Alto | Recortes ordenados; pruebas E4/E7 como puertas |
| Válvula táctil frustrante | Media | Alto | Prototipo en la primera semana; opción Válvula simple |
| Cámara en espacios estrechos | Alta | Medio | Pasillos ≥ 3 m, zonas de cámara, transparencia de muros |
| Física de manguera inestable | Media | Medio | Recorte 2 |
| N10/N12 se sienten "de números" | Media | Alto | Columnas y cuencos físicos, vecinos, sonido; nunca mostrar fórmulas |
| Tono moralista | Media | Medio | Revisión de guion: borrar toda línea que explique la lección |
| Uso poco respetuoso de elementos andinos | Baja | Alto | Revisión con hablante de quechua y con alguien que haya participado en un Escarbo |
| Accesibilidad de N8 | Media | Medio | Ver sonidos + Paseo |
| Pocos usuarios de prueba | Alta | Medio | Declarar la limitación; usar telemetría |
