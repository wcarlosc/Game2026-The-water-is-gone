---
tags: [hasta-el-ultimo-barrio, concepto]
estado: diseño
---
# Visión y reglas de diseño

Los números de estos documentos son valores de arranque: los de reparto, energía, salto, golpe de ariete y red de respaldo **se simularon** y tienen solución; los de ritmo y persecuciones se ajustan jugando.

## La promesa

> **Sigues el agua corriendo.** Cada vez que abres algo, el agua sale disparada por las tuberías y cambia el mundo: empuja, levanta, arrastra, inunda, gira ruedas. Tú vas detrás, delante o encima de ella. Y cada reparación enciende un pedazo de pueblo.

El tema es serio (reparto justo del agua) pero el juego **es una aventura de acción ligera con puzles**, no una clase ni un simulador de abrir llaves.

## Los niveles de un vistazo

| # | Nivel | Verbo nuevo | Giro | Clímax |
|---|---|---|---|---|
| 3 | [N03 Patio de la central](../04_Niveles/N03_Patio_de_la_central.md) | Seguir el agua | Hay un ramal mudo | Carrera contra el frente de agua |
| 4 | [N04 Calle de la fuga](../04_Niveles/N04_Calle_de_la_fuga.md) | Girar con calma | Cerrar mal revienta otra junta | Subir la calle contra la corriente |
| 5 | [N05 Pasaje del mercado](../04_Niveles/N05_Pasaje_del_mercado.md) | Cargar y lanzar | La basura baja a la siguiente rejilla | La Ola: persecución calle abajo |
| 6 | [N06 Centro de salud](../04_Niveles/N06_Centro_de_salud.md) | Arrastrar manguera | Parar un carril acelera el otro | Alarma: cruce final |
| 7 | [N07 Barrio de la ladera](../04_Niveles/N07_Barrio_de_la_ladera.md) | Llevar agua sin derramar | El atajo derrama más | El agua sube y tú con ella |
| 8 | [N08 Refugio comunitario](../04_Niveles/N08_Refugio_comunitario.md) | Alumbrar | El agua llega sucia | Guiar a las crías en la polvareda |
| 9 | [N09 Barrio del puente](../04_Niveles/N09_Barrio_del_puente.md) | Mover el nivel del río | La misma agua abre y cierra tu camino | El puente se desarma detrás de ti |
| 10 | [N10 Depósito central](../04_Niveles/N10_Deposito_central.md) | Regular dos a la vez | La demanda cambia | Cinco fases malabar |
| 11 | [N11 Cruce de distribución](../04_Niveles/N11_Cruce_de_distribucion.md) | Construir red | Te rompen la red a propósito | Tres fallas deslizándote |
| 12 | [N12 Plaza de control](../04_Niveles/N12_Plaza_de_control.md) | Repartir y coordinar | La fuente de siempre era el problema | El Toro y la faena |

## Reglas contra el aburrimiento

1. **Un verbo nuevo por nivel.** Ningún nivel repite la tarea del anterior. El verbo nuevo se aprende en 40 s, se tuerce a la mitad y se pone a prueba en el clímax.
2. **Regla de los 45 segundos.** Nunca pasan más de 45 s sin que ocurra algo: un cambio del agua, un chiste, un peligro, un atajo, un hallazgo.
3. **Enseñar jugando.** Nada de ventanas de texto que detengan el juego. Máximo 2 líneas por globo, y el jugador sigue moviéndose.
4. **Las válvulas tienen habilidad.** Girar no es "mantener E": tiene tensión, sonido y riesgo ([Mecánicas y controles § Válvula táctil](../05_Sistemas/Mecanicas_y_controles.md)).
5. **El agua es juguete y peligro.** El chorro que te tira en el nivel 4 es el ascensor del nivel 9.
6. **Siempre hay algo opcional a la vista**: una página, una fuga pequeña o un atajo. Nunca lejos: a menos de 8 m de la ruta.
7. **Cada logro cambia el pueblo.** Color, música, gente. Los últimos 10 s de cada nivel son un regalo: no se juega, se mira (y se puede saltar).
8. **Niveles de 3 a 6 minutos.** Si en pruebas un nivel pasa de 7 min de media, se recorta.
9. **Fallar es rápido y divertido.** Reaparición en menos de 1,2 s, animación cómica, sin pantallas de carga.
10. **Alternar intensidad**: nunca dos niveles seguidos con el mismo tono (ver curva en [Dificultad progresiva § Curva de intensidad](../04_Niveles/Dificultad.md)).

### Lista de verificación por nivel (si falla una, el nivel no está listo)

- [ ] ¿En los primeros 20 s el jugador ya hizo algo que no había hecho en el nivel anterior?
- [ ] ¿Hay un momento en el que el plan del jugador falla de forma divertida?
- [ ] ¿Hay un clímax con movimiento?
- [ ] ¿Se puede contar el nivel en una frase con un verbo fuerte?
- [ ] ¿Alguien que mira, sin jugar, entiende qué pasa y se ríe o se tensa al menos una vez?
- [ ] ¿El aprendizaje es necesario para ganar, no un texto pegado?

## Decisiones tomadas

| Pregunta inicial | Resolución |
|---|---|
| Gravedad del dron | Leve, 2,5 m/s² (ya implementada) |
| Gasto de batería desde el nivel 3 | **Por tiempo (lento) y por acciones avanzadas** (pulso, simulación, sellar fugas). Ver [Red de agua y energía § Economía de energía](../05_Sistemas/Red_de_agua_y_energia.md) |
| Energía por batería | Túneles: la actual en Unity. Superficie: **2 unidades** |
| Plataforma | **Windows** 64 bits, 1920×1080 a 60 FPS. WebGL solo si sobra tiempo |
| Música | **Un solo tema por capas** que crece con cada sector recuperado |
| Nombres propios | **Sí**: Illari (vizcacha), Chaski (dron), Doña Antuca, Don Atoq, Quwi, Mama Wayra, Tayta Rumi |

## Ampliaciones respecto a Idea central

[Idea central](Idea_central.md) dice que la vizcacha solo camina, interactúa y comprueba, y la primera versión de los niveles 3D decía "sin salto". Con solo esas tres acciones, diez niveles seguidos **serían aburridos**. Por eso se amplía, respetando misión, lugares, objetivos, reglas de puntaje, energía y cierre:

| Ampliación | Por qué | Estado real |
|---|---|---|
| Correr y saltar | Ritmo y persecuciones | Ya funcionan en `VizcachaTerceraPersona.cs` |
| Cargar / soltar / lanzar | Niveles 5, 6, 7 y 11 | Existe la animación `Recoger` |
| Pulso de diagnóstico | Dar uso a la batería y al dron | Nuevo |
| Corriente, chorros y nivel de agua | El agua como juguete | Nuevo |
| Nombres, bitácora y leyenda | Que importe qué pasa | Nuevo, texto e imagen |
| Vecinos en las válvulas (nivel 12) | El clímax es comunitario | Reutiliza modelos |

Si el equipo decide no aceptar alguna, la tabla de recortes está en [Plan de producción y pruebas § Recortes](../07_Produccion_y_feria/Plan_de_produccion_y_pruebas.md).
