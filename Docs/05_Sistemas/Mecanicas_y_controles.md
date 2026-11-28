---
tags: [hasta-el-ultimo-barrio, mecanicas]
---
# Mecánicas y controles

Base: `VizcachaTerceraPersona.cs` y `CamaraTerceraPersona.cs` (ya existen en `Scripts/Pruebas`). Al pasar a producción se mueven a `Scripts/Vizcacha`.

## Controles

| Acción | Teclado y ratón | Mando | Desde |
|---|---|---|---|
| Caminar | WASD / flechas | Stick izq. | 3 |
| Cámara | Ratón · rueda = zoom | Stick der. | 3 |
| Correr | Shift | RT | 3 |
| Saltar | Espacio | A | 3 |
| Interactuar (contextual) | E | X | 3 |
| Pulso de diagnóstico | Q | LB | 3 |
| Misión y tableta (plano, bitácora, pueblo) | Tab o R | Y | 3 |
| Saludar | T | Cruceta arriba | 3 |
| Girar válvula | E para agarrar, **A/D** para girar, E para soltar | X, **gatillos LT/RT** (analógico) | 4 |
| Cargar / soltar | E | X | 5 |
| Lanzar | Clic izq. (mantener = más lejos) | RB | 5 |
| Linterna | F | Cruceta derecha | 8 |
| Pausa | Esc | Start | siempre |

Cambios frente al prototipo: las teclas F, Q, C, H, X y Z de prueba dejan de disparar animaciones sueltas. **E decide la animación** según el objeto: válvula = `Interactuar`, palanca = `Palanca`, objeto = `Recoger`, consola = `Revisar`.

## Movimiento y medidas de diseño

| Parámetro | Valor | Nota |
|---|---|---|
| Caminar | 2,5 m/s | El prototipo usa 1,8; subir el umbral del blend tree a 2,5 para que no patine el pie |
| Correr | 4,5 m/s | |
| Fuerza de salto / gravedad | 5,5 / −20 | **Altura 0,76 m · 0,55 s en el aire** |
| Salto a lo largo | corriendo 2,47 m · caminando 1,37 m | |
| Coyote time / buffer de salto | 0,12 s / 0,12 s | Perdona saltos tardíos o adelantados |
| Control en el aire | 60 % | |
| Step Offset | 0,3 m | Escalones del kit de 0,25 |
| Caída segura | hasta 3 m | Más de 3 m: tambaleo 0,5 s, **sin choque** |

**Reglas de construcción que salen de ahí:**

- **0,5 m (`plataforma_media`) se salta. 1 m no.** Para 1 m hace falta escalera, caja, toldo o chorro.
- Huecos: obligatorios ≤ **1,6 m** · retos opcionales ≤ **2,1 m** · nada por encima de 2,2 m sin ayuda del agua.
- Pasillos ≥ 2 m; con peligro móvil ≥ 3 m (por la cámara).

Falta la animación **Saltar**: hasta tenerla, usar `Correr` congelado a mitad de zancada en el aire y un "aplaste" por escala al caer.

## Estados de Illari

`Libre` → `Aire` → `Agarrada` (válvula) → `Cargando` → `Arrastrando` (manguera) → `Empujada` (chorro/corriente) → `Golpeada` (0,8 s) → `Reapareciendo` (0,4 s) → `Cinemática`.

| Estado | Velocidad | Saltar | Interactuar |
|---|---|---|---|
| Libre | 100 % | Sí | Sí |
| Cargando ligero (caja, batería) | 80 %, puede correr | Sí | Soltar/lanzar |
| Cargando líquido (garrafón) | 100 %, derrama al correr | Sí, derrama | Soltar |
| Arrastrando manguera | 70 %, sin correr | No | Soltar |
| Corriente en contra / a favor | 45 % / 160 % | Altura −30 % | Sí |
| Mojada (4 s) | Igual, desliza un poco | Igual | Igual. Se sacude al parar |

## Válvula táctil

El corazón del juego. Girar es **ritmo y oído**.

1. **E**: Illari agarra el volante; la cámara se acerca 1 m al hombro y aparece un arco alrededor del volante (apertura 0-100 % y zona verde si la hay).
2. **A/D** (o gatillos): cierra/abre. *Mantener* = **rápido, 0,75 vuelta/s**. *Mantener con Shift* o gatillo a media presión = **suave, 0,30 vuelta/s**.
3. **Tensión** (0-1): sube por encima de 0,30/s y baja sola.

```
si |v| > 0,30:  T += (|v| − 0,30) × 2,5 × dt
si no:          T −= 0,60 × dt      (mínimo 0)
si T ≥ 1:       golpe de ariete
```

| Estrategia | Resultado (cierre completo) |
|---|---|
| Todo rápido | **Revienta** a los 0,89 s, con 67 % cerrado |
| Todo suave | 3,3 s, sin riesgo |
| **Alternar** (rápido y soltar) | **1,85 s**, T máxima 0,81: la técnica de experto |

4. **Señales de tensión** (nunca solo color): el tubo vibra, sube un bramido grave, el arco se engrosa y se vuelve rojo `#E5484D`, el mando vibra y las orejas de Illari se van hacia atrás.
5. **Golpe de ariete:** sale un pulso rojo por la red a 12 m/s. Si encuentra una junta débil, la revienta (chorro nuevo, 6 s). Si te alcanza cerca de una junta: choque. La válvula rebota un 25 %.
6. **Válvula perfecta:** terminar con T máxima entre 0,6 y 0,95 en menos de 2,2 s → "¡Suavecito!" + campana + 5 puntos de estilo (solo para la medalla).

Las válvulas **simples** del nivel 3 son de un solo gesto: la tensión se presenta en el 4.

## Pulso de diagnóstico (Q)

- Cuesta **1 unidad**. Onda cian que crece 18 m en 1,2 s. Enfriamiento 6 s.
- Durante **6 s** muestra: flechas con sentido del flujo, tramos secos en gris, fugas ocultas con un destello, piezas interactuables con contorno ámbar, presión en número sobre cada manómetro.
- **Primer pulso de cada nivel: gratis.** Anima a usarlo.
- Las **orejas de Illari** hacen lo mismo en pequeño y gratis: vibran a menos de 5 m de una fuga o página.

## Frente de agua

Cuando un tramo se activa, el cian **avanza** por la tubería (2 a 4 m/s), no se enciende de golpe: se ve, suena y deja gotas. Sirve para seguirlo, adelantarlo o cortarle el paso.

- En bifurcaciones se divide y cada rama se hace más lenta (÷ número de ramas).
- Subiendo: −25 % de velocidad por cada 2 m de altura. Bajando: +25 %.

## El agua como juguete

| Elemento | Qué hace | Presentado | Reutilizado |
|---|---|---|---|
| **Chorro horizontal** | Empuja 5 m/s. No es choque por sí solo | 4 | 8, 10, 11 |
| **Chorro vertical** | Ascensor: sube hasta 3,5 m y te sostiene mientras mantengas Espacio | 4 (secreto) | 9, 11, 12 |
| **Corriente** | Frena o acelera; arrastra objetos | 4 | 5, 9, 11 |
| **Ola** | Persecución; tocarla = choque | 5 | 11 |
| **Nivel de agua** | Sube o baja plataformas flotantes | 9 | 10 |
| **Rueda hidráulica** | Gira puertas y elevadores con caudal | 9 | 11 |
| **Charco** | Salpica; las huellas mojadas marcan por dónde pasaste | 3 | todos |
| **Canaleta** | Tobogán: 8-10 m/s, controlas carril y salto | 11 | 11 |

## Cargar y lanzar

- Objetos de categoría `Cargable` (masa, derrama, flota). Se llevan al frente, sin tapar la cámara.
- Lanzar: parábola visible con puntos; 2 a 7 m según tiempo de pulsado (0-0,6 s).
- Si un objeto clave cae fuera del mapa, reaparece en su origen a los 2 s con un "plop".

## Manguera (nivel 6)

- `LineRenderer` + cuerda Verlet de 24 nudos. Tres tramos de 12 m: 36 m en total. Los postes la doblan.
- Al 90 % de longitud: Illari se inclina y va al 40 %; al 100 %, no avanza (no falla).
- Un carro que pisa la manguera la **aplasta 2 s** (baja el caudal); no la corta.

## Toldos, toboganes y trucos

- **Toldo:** rebote 2,4 m de altura; se hunde y suelta polvo/naranjas.
- **Barandas y cornisas de 0,5 m:** se suben solas si se corre contra ellas (asistencia, no escalada).
- **Saludar cerca de un vecino** durante un peligro: se tapa la cara. Puro humor.

## Reaparición y puntos de control

- Cada nivel tiene 3 a 5 **puntos de control**: discos ámbar apagados que se encienden al pasar, con una notita musical. Nunca hay más de 25 s de camino repetido.
- Secuencia: `RecibirDano` 0,5 s → fundido iris 0,3 s → aparece en el disco sacudiéndose 0,3 s. 1,5 s de invulnerabilidad con parpadeo.

## Juice (lista mínima obligatoria)

| Evento | Respuesta |
|---|---|
| Válvula | Chirrido con tono según apertura, vibración, gotas |
| Frente llega a un punto | Pausa de 0,08 s, onda cian en el suelo, coro corto, cámara +5° FOV |
| Aterrizar | Polvo + aplaste 0,85 en Y durante 0,1 s |
| Correr | Polvo cada 2 pasos; en mojado, salpicadura |
| Choque | Congelado 0,06 s, sacudida 0,25, estrellas de papel, "¡Ay!" |
| Coger página | Aletea, se guarda en el casco |
| Sector recuperado | El color del barrio gana saturación de −25 a 0 en 2,5 s, en onda desde el caño |
| Gota de medalla | Cae en pantalla y salpica la tarjeta |

## Cámara

Se mantiene `CamaraTerceraPersona` (distancia 3,5, colisión por esfera) o Cinemachine Orbital Follow. Añadidos:

- **Altura del objetivo:** 0,9 m. Pitch inicial 18°, límites −10° a 45°.
- **Zonas de cámara** (`ZonaCamara`): cambian distancia, FOV y sesgo. Persecuciones: distancia 5, FOV 62 (base 50), mira 2 m delante. Plazas: distancia 5,5.
- **Nunca** se quita el control al jugador más de 2,5 s durante el juego, y siempre se salta con cualquier tecla.
- Sacudida y FOV dinámico se desactivan en opciones.
