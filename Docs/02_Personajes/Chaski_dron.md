---
tags: [hasta-el-ultimo-barrio, personaje]
rol: jugable (niveles 1-2) y compañero (3-12)
estado: implementado (1-2)
---
# Chaski · el dron de inspección

![Dron de inspección](../Referencias/Dron.png)

Dron de inspección de la red. El jugador lo pilota por los túneles en los niveles 1 y 2. Al final del nivel 2 aterriza y se acopla a la consola de la central ([Cinemáticas](../05_Sistemas/Cinematicas.md)).

## Personaje

- **Nombre:** *chaski*, mensajero. Tras el nivel 2 queda acoplado a la central, pero su **voz y su ojo cian viven en la tableta** de Illari. En los niveles 9, 11 y 12 vuelve a volar como compañero (solo visual).
- **Personalidad:** literal, optimista, pésimo calculando riesgos emocionales. Da porcentajes inventados.
- **Función:** tutoriales disfrazados de comentarios, pistas escalonadas y humor.
- **Regla:** nunca repite una pista más de 2 veces y nunca habla durante un clímax, salvo avisos de ≤ 4 palabras.

Líneas comodín: "Probabilidad de mojarse: sí." · "Detecto un toro. Corrijo: detecto presión. Corrijo: corre." · "He guardado esa caída en favoritos." · "Dato: los baldes pesan más cuando nadie ayuda."

## Apariencia

- Cuerpo cúbico de bordes biselados, color crema
- Pantalla frontal azul petróleo con dos ojos cian
- Dos módulos laterales verde azulado
- Propulsor inferior naranja que muestra una llama ámbar al volar
- Parte trasera lisa con una ranura petróleo abajo

## Respuesta visual

| Efecto | Diseño | Estado |
|---|---|---|
| Inclinación | El hijo `Visual` se inclina según la velocidad, sin afectar la física | Implementado |
| Llama | Crece con cada impulso | Animación `Impulse` y luz; falta Particle System |
| Ojos | Parpadeo; ámbar con poco combustible | Implementado (`Idle`, `LowFuel`) |
| Choque | Destello y sacudida de cámara | Implementado (`Crash` + Cinemachine Impulse); falta chispa |

Física y valores: [Reglas de juego](../05_Sistemas/Reglas_de_juego.md) (diseño) y [Scripts actuales](../06_Unity/Scripts_actuales.md) (código).
