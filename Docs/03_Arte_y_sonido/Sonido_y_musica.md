---
tags: [hasta-el-ultimo-barrio, audio]
---
# Sonido y música

## Idea: el pueblo es una banda que se va completando

Un único tema, **"Hasta el último barrio"**, 96 bpm, en re menor pentatónico (re‑fa‑sol‑la‑do), 32 compases en bucle. Cada sector recuperado añade su instrumento. El jugador **oye** cuánto falta.

| Capa | Instrumento | Se gana en |
|---|---|---|
| 0 | Gota (afinada en re) | Apertura |
| 1 | Charango suelto | N3 |
| 2 | Bombo | N4 → barrio Ladera desde N7 |
| 3 | Quena y palmas | N5 (Mercado) |
| 4 | Bajo y reloj | N6 (Salud) |
| 5 | Modulación +1 tono, bombo completo | N7 (Ladera) |
| 6 | Voces | N8 (Refugio) |
| 7 | Zampoñas | N9 (Puente) |
| 8 | Todo, sin melodía | N11 |
| 9 | **Melodía principal** (nana de Wayra) | N12, cinco cuencos |

**Nana de Wayra** (4 notas: la‑do‑re‑la). Se canta en N8, la tararean las crías, la silba Rumi en N9 (pista), es la melodía del final y de los créditos.

> Letra (original): *"Vuelve, vuelve, agua chiquita, / que la olla quiere hervir; / sube, sube despacito, / hasta el último a dormir."*

Implementación barata: 9 pistas `.ogg` del mismo largo, todas con `AudioSource.PlayScheduled` a la vez y volumen 0/1 por capa (`MusicaCapas`). Sin middleware.

### Estados

| Estado | Cambio |
|---|---|
| Calma | Capas ganadas, −3 dB |
| Peligro cercano | Filtro paso alto 200 Hz, percusión extra |
| Persecución | Pista aparte (N5 150 bpm, N9 160 bpm, N11 156 bpm), entrada en compás |
| Válvula agarrada | Música −8 dB, se oye la mecánica |
| Escena V‑07 / confesión | Corte a gota |
| Victoria | Cadencia de 4 s con el instrumento del barrio delante |

## Efectos (lista completa)

| Grupo | Sonidos |
|---|---|
| Illari | pasos ×4 superficies (losa, tierra, madera, mojado), salto, caída, resbalón, sacudirse, escurrir cola, casco, ay ×4, aliento, saludo |
| Chaski | encendido, balbuceo ×5, duda, alegría, vuelo, poca batería |
| Válvula | agarrar, chirrido (bucle con tono por velocidad), bramido (bucle con tono por tensión), clic de tope, perfecta (campana), soltar |
| Agua | gota, hilo, chorro, torrente, frente (bucle 3D móvil), llegada, turbia, purga clara, ola, río ×3 niveles, caída al agua, cáustica interior |
| Presión | silbido de tapa, *pop*, reventón, sellado, cascos (tac tac TAC), pulso (bucle 3D), corral absorbe, corral falla |
| Objetos | cargar, soltar, lanzar, canasta, naranjas, toldo *boing*, carretilla, bidón, palanca, compuerta, perno *ping*, madera cruje, roca, derrumbe |
| Mecanismos | bomba arranca/tose/estable/apaga, rueda hidráulica, carro + 4 campanillas, "con permiso" (balbuceo), alarma suave, esterilizador *ding*, contrapeso *tong* |
| Clima | viento 3 bandas, ráfaga, arena, chapa, fogón |
| Interfaz | mover, aceptar, atrás, página, batería, gota de medalla ×3, objetivo, tarjeta, pulso, pulso sin energía, simulación |
| Ambientes | patio mañana, calle, mercado (mezcla con voces), patio clínica, ladera alta, polvareda, río, depósito exterior, tanque interior, tarde, plaza |

Fuentes: grabar con celular lo posible (agua, metal, pasos: suena mejor y es propio), y bibliotecas con licencia CC0. Llevar registro en `Audio/LICENCIAS.md`.

## Mezcla

| Grupo | Nivel | Nota |
|---|---|---|
| Música | −16 LUFS | Ducking −6 dB bajo avisos de peligro |
| SFX de peligro | Prioridad máxima | Siempre audibles |
| Agua ambiente | −22 | Nunca enmascara avisos: hueco en 1-3 kHz |
| Voces (balbuceo) | −18 | |
| Interfaz | −20 | |

`AudioMixer` con 5 grupos y 4 snapshots: Normal, Válvula, Interior, Silencio.

## Audio 3D como mecánica

- Puntos de servicio: rango 25 m (faros sonoros).
- Fugas opcionales: siseo audible a 8 m.
- Páginas: aleteo suave a 5 m.
- Opción **Ver sonidos**: arco direccional en pantalla con ícono por tipo.
