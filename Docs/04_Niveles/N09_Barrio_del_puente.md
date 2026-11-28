---
tags: [hasta-el-ultimo-barrio, nivel]
nivel: 9
escena: LVL_09_BarrioPuente
estado: diseño
---
# N09 · Barrio del puente — "El río decide"

| Dato | Valor |
|---|---|
| Objetivo base | Cruzar el puente y habilitar la conexión secundaria que abastece al tercer barrio |
| Verbo nuevo | **Mover el nivel del río** (compuertas, ruedas, flotantes) |
| Duración | 5:00 |
| Tamaño | 34 × 30 m: dos orillas y un cauce de 12 m |
| Hora | 15:20, cielo lavado tras la polvareda |
| Emoción | Aventura, vértigo y revelación |
| En una frase | *Sube y baja un río entero para cruzarlo, y vuelve corriendo por un puente que se desarma.* |

## Historia de la escena

El puente del Chakamayo lleva cinco años a medias: "unos días", escribió Rumi. Al otro lado está el tercer barrio, aislado, y **Tayta Rumi**, el maestro de Illari. Para llegar hay que usar las viejas compuertas de riego.

Al encontrarse, Rumi le explica al Toro: no es un monstruo, es el agua a la que le cerraron la puerta en la cara. Entrega las **llaves del depósito**. Y mira la bitácora: *"Faltan páginas. La última… la firmaste tú, ¿no?"* Suena la sirena de crecida antes de que ella responda. El jugador entiende; Illari huye hacia delante, literalmente.

## Qué se aprende

- **Juego:** pensar en estados del nivel (alto / medio / bajo), plataformas móviles, velocidad.
- **Agua:** redundancia (una segunda conexión para cuando falla la primera); un cauce es un recurso variable; el mantenimiento "temporal" que se vuelve permanente; el ariete y su remedio.
- **Prueba:** ninguna posición de compuertas sirve para todo. Con el río **alto** giran las ruedas pero se tapan las piedras; con el río **bajo** se puede cruzar, pero la rueda no gira. Hay que planear **ida y vuelta**.

## Mapa

```
 ORILLA SUR (inicio)      CAUCE            ORILLA NORTE (barrio 3)
 Z=0 ───── 11 │ 11 ────────────── 23 │ 23 ────────── 30
 (4,2,3) INICIO
   CG1 compuerta (6,2,9)   piedras (bajo)   casa de Rumi (10,2,28)
   CG2 compuerta (24,2,9)  palets (medio)   conexión secundaria VS (26,3,27)
   rampa puente (16,2,10)  rueda (30,y,17)  válvulas VS1, VS2
   ======= PUENTE ========= tramos T1..T6 (16, 3, 11-23) =======
   tubería cian por la baranda este (como en la lámina)
```

| Estado del río | Y del agua | Piedras (y = 0,4) | Palets | Rueda | Tramos 3-4 del puente |
|---|---|---|---|---|---|
| Bajo (CG1 y CG2 abiertas) | 0,0 | **Cruzables** | Encallados | Quieta | Colgando |
| Medio (una cerrada) | 0,8 | Tapadas | **Flotan**: saltos de 1,4 m | Lenta | Colgando |
| Alto (las dos cerradas) | 1,6 | Tapadas | Pegados arriba, **rampa a la pasarela** | **Gira** | **Suben** y encajan |

| Elemento | Posición | Prefab |
|---|---|---|
| Compuertas CG1, CG2 | (6,2,9) (24,2,9) | `porton` + volante |
| Compuerta CG3 (orilla norte) | (28,2,24) | `porton` |
| Puente | x = 16 | `puente_tramo_recto` ×6, `puente_postes` |
| Piedras | 5, zigzag, x = 8-12 | `rocas_oscuras` |
| Palets | 4, x = 20-24 | `palet` |
| Rueda hidráulica | (30,1,17) | nueva |
| Chorros verticales | (13,0,22) (19,0,22) | — |
| Troncos | cada 5 s desde el oeste | `viga` |
| Casa de Rumi | 10, 2, 28 | `casa_ladrillo` (la de la lámina) |
| Conexión VS + VS1, VS2 | (26,3,27) (20,3,25) (12,3,25) | `te`, volantes |
| Página 7 *La llave del puente* | 2, 2, 28 | — |
| Fuga F7 | 31, 2,5, 4 | — |
| Baterías ×2 | (30,3,10) (6,0,17, solo río bajo) | `bateria` |
| Salida | 16, 2, 1 (orilla sur, escalera al depósito) | — |

## Misión paso a paso

| Tiempo | Qué ocurre | Jugador |
|---|---|---|
| 0:00 | Aire limpio, todo brilla. Río turquesa, puente roto, la tubería se corta en el aire | "¡Qué bonito! ¡Qué roto!" |
| 0:15 | CG1: al cerrarla, el agua **sube** y levanta palets | Juega con el río |
| 0:40 | Cruza por palets… hasta la mitad: muro. Hay que probar el otro estado | Experimenta 2 de 3 estados |
| 1:10 | Río bajo: piedras. Cruza con troncos y chorros intermitentes | Saltos de 1,2-1,6 m |
| 1:40 | Llega al norte. Pero VS necesita **presión**: la rueda debe girar (río **alto**) y las compuertas están al sur | **Giro:** ¿cómo las cierro desde aquí? |
| 1:55 | CG3: la compuerta norte cierra el **desagüe común** y sube el río aunque CG1 y CG2 estén abiertas, pero **lentamente** (0,15 m/s) | Plan |
| 2:05 | **Tayta Rumi**, sentado en su puerta. Escena de 20 s jugable: él habla, tú aprietas VS1 | Historia del Toro |
| 2:30 | VS1 y VS2 con válvula táctil; chorros verticales que se encienden al subir la presión sirven de **ascensor** a la baranda (lo que en el 4 te tiraba, ahora te sube) | Disfruta la inversión |
| 3:10 | VS abierta: el frente cruza **por la tubería del puente** hacia el sur… y los tramos 3-4 se levantan y encajan. PUENTE ✔ | Agua en los caños del barrio 3 |
| 3:20 | Rumi: "La última la firmaste tú, ¿no?" — **sirena** | — |
| 3:25 | **Clímax: el puente se desarma.** Crecida aguas arriba: el río sube a 0,15 m/s y los pernos viejos saltan. Hay que volver al sur por el puente (12 m) + pasarela (28 m): 40 m a 4,0 m/s | Corre, los tramos caen 1,2 s tras pisarlos; troncos golpean los pilares; última carrera sobre la **tubería** de la baranda |
| 3:50 | Último tramo: salto de 1,6 m; si se llega tarde, Chaski **sale volando de la tableta** y deja caer un palet justo a tiempo | ¡Chaski vuelve! |
| 4:00 | Rumi y los vecinos tienden sogas y sujetan el puente: no se pierde, **queda colgando y lo reparan entre todos** (se ve en el 12) | Regalo |
| 4:20 | Illari mira la bitácora. Cierra el casco sobre la página. Sigue | Salida |

> El puente no queda destruido: el barrio 3 **no** pierde su agua. La tubería está sobre cables nuevos que Rumi había puesto. Sería cruel lo contrario.

## Escena de Rumi (texto completo)

> **Rumi:** "Siéntate. No, no te sientes: aprieta eso mientras hablo."
> **Illari:** "Dicen que es un toro."
> **Rumi:** "Es agua con prisa. La frenas de golpe y embiste."
> **Illari:** "¿Y cómo se para?"
> **Rumi:** "No se para. Al toro no se le cierra la puerta. Se le abre un corral."
> **Chaski:** "Traducción: cámara de aire."
> **Rumi:** "Tu lata es lista."
> **Chaski:** "Su lata es halagada."
> **Rumi:** *(le da las llaves)* "El agua no se empuja, se reparte. ¿Tienes mi bitácora?"
> **Rumi:** "La última… la firmaste tú, ¿no?"

## Red de agua

```
Depósito ─ principal ─ (puente roto) ✗
Río ─ rueda ─ bombeo ─ VS1 ─ VS2 ─ VS ─┬─ Caños barrio 3 (punto 4)
                                        └─ tubería del puente → anillo sur
Rueda gira ⇔ nivel ≥ 1,5 m
```

*Nota real para el docente: el agua de río necesita tratamiento. Aquí la rueda solo **impulsa** agua ya tratada de la red secundaria; el río mueve la máquina, no se bebe.* Se aclara con una línea de Chaski.

## Obstáculos

| ID | Parámetros |
|---|---|
| O19 Crecida | 0,15 m/s; caer = choque, reaparece en la orilla del último punto |
| O20 Tramo suelto | 1,2 s tras pisar (0,9 en los dos últimos) |
| O21 Tronco | cada 5 s, 2,5 m/s |
| O03 Chorro vertical | 1,5/2,0 s |
| O15 Ráfaga de río | leve, 2 m/s, cada 9 s |
| O14 Escalón roto | pasarela sur |

## Dificultad

| | Paseo | Técnica | Maestra |
|---|---|---|---|
| Tramo aguanta | 1,8 s | 1,2 s | 1,0 s |
| Nivel sube (CG3) | 0,25 m/s | 0,15 | 0,12 |
| Troncos | 8 s | 5 s | 4 s |
| Hueco final | 1,2 m | 1,6 m | 1,8 m |
| Margen del regreso | 5 s | 2,0 s | 1,0 s |

Puntos de control: inicio, mitad del cauce, orilla norte, tras VS, inicio del regreso.

## Iluminación

Sol 40° azimut 215°, `#FFF0CF`, 1,6: **luz lavada, saturación +5**, horizonte muy limpio. Reflejos cian del río en la cara inferior del puente (proyector/cookie animada). En el clímax, nube pasa: intensidad a 1,1 y el agua se oscurece a petróleo; al llegar, vuelve el sol.

## Sonido

Capa musical: **zampoñas**. El río suena según su nivel (grave = alto). Pernos: *ping* antes de cada caída (aviso sonoro). Crecida a 160 bpm, sin golpes de orquesta: bombos y palmas.

## Diálogos

| Momento | Texto |
|---|---|
| 0:03 Illari | "Nunca lo vi tan lindo." · Chaski: "Nunca lo vi tan roto." |
| 0:42 Chaski | "El río sube, el camino cambia. El río no pide permiso." |
| 1:42 Illari | "La rueda quiere el río alto. Yo lo necesito bajo." |
| 2:34 Chaski | "Este chorro antes te tiraba. Las relaciones evolucionan." |
| 3:05 Chaski | "Aclaro: el río mueve la rueda. Nadie se lo toma." |
| 3:26 Chaski | "¡Corre!" |
| 3:51 Chaski | "¡Volé! ¿Viste? ¡Volé!" |
| 4:22 Illari | "Después, Chaski. Después." |

Tarjeta: *"Siempre ten otro camino. Y camínalo antes de necesitarlo."*

## Opcionales

- Página 7, fuga F7.
- **Gota del ingenio:** cruzar de ida sin usar las piedras (solo palets y chorros).
- **Secreto:** montar un tronco toda la anchura (logro *Balsera*).

## Implementación

`NivelRio` (estado objetivo + interpolación, notifica a flotantes), `Flotante` (sigue Y con inercia y bamboleo, transporta al CharacterController con `plataformaMovil`), `RuedaHidraulica`, `TramoPuente` (temblor → caída), `PuenteClimax`, `ChaskiVuelo`. Superficie del río: plano con vértices animados, transparente, sin refracción.

## Pruebas de aceptación

- [ ] CP‑09.1 Los tres estados son alcanzables y reversibles.
- [ ] CP‑09.2 No existe bloqueo: desde cualquier orilla y estado se puede avanzar o volver.
- [ ] CP‑09.3 Illari se mueve con el palet sin resbalar.
- [ ] CP‑09.4 El regreso se completa con 2 tropezones.
- [ ] CP‑09.5 Caer al río reaparece en ≤ 1,2 s y resta 20.
- [ ] CP‑09.6 Chaski solo rescata si se falla el último salto por < 0,6 m, una vez.
