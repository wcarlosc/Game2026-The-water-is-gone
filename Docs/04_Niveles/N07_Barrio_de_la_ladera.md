---
tags: [hasta-el-ultimo-barrio, nivel]
nivel: 7
escena: LVL_07_BarrioLadera
estado: diseño
---
# N07 · Barrio de la ladera — "Cuesta arriba"

| Dato | Valor |
|---|---|
| Objetivo base | Subir hasta la estación de bombeo y activarla para abastecer al segundo barrio |
| Verbo nuevo | **Llevar agua sin derramarla** |
| Duración | 5:00 |
| Tamaño | 22 × 30 m de planta, **12 m de desnivel** (6 terrazas) |
| Hora | 12:40, calor |
| Emoción | Esfuerzo físico, vértigo, orgullo |
| En una frase | *Sube una montaña de escaleras con un garrafón lleno, y después sube el agua contigo.* |

## Historia de la escena

El barrio más alto. Aquí está el lavadero de la apertura. Doña Antuca baja y sube dos veces al día con su vasija; hoy Illari hace **ese mismo camino** con un garrafón, porque la bomba lleva cuatro años apagada y necesita **cebarse**: una bomba vacía solo mueve aire. La primera mitad del nivel pone al jugador, literalmente, en los pies de Antuca.

Antuca la acompaña tramo a tramo, aparece siempre **ya sentada** en el siguiente descanso, sin una gota de sudor. "Yo no reclamo, mijita. Yo bajo."

## Qué se aprende

- **Juego:** plataformas, peso, riesgo contra rapidez.
- **Agua:** subir agua cuesta energía; a más altura, menos presión; una bomba centrífuga común debe **cebarse**; acarrear agua consume tiempo y cuerpo.
- **Prueba:** hay que decidir entre el atajo (más corto, con saltos que derraman) y la escalera larga. Si llega con menos de **8 litros** de 12, la bomba tose y no arranca.

## Mapa (corte)

```
 y=12  [BOMBA]──interruptor      Z=28   estación y lavadero (2,12,28)
 y=10  ══T5══  válvula VC
        \ escalera larga (E)      atajo: 3 repisas (O) con hueco 1,6
 y=8   ══T4══  derrumbe
 y=6   ══T3══  válvula VB   nichos
        /
 y=4   ══T2══  baldosas sueltas
 y=2   ══T1══  válvula VA   pilón (recarga de garrafón)
 y=0   INICIO (11,0,2)   caño de la plaza (llenado)
```

| Elemento | Posición | Prefab |
|---|---|---|
| Caño de llenado | 8, 0, 2 | `lavadero` |
| Garrafón | 9, 0, 3 | `garrafon` |
| Terrazas T1-T5 | alturas 2, 4, 6, 8, 10 | `plataforma_2n`, `suelo_losas_ocre` |
| Escaleras anchas | zigzag este | `escalera_recta_2n` ×6 |
| Atajos | oeste | `plataforma_media`, `escalera_estrecha` |
| Válvulas VA, VB, VC | (18,3,8) (4,7,16) (18,11,24) | volante |
| Baldosas sueltas | T2 (6 u.) y T4 (5 u.) | `losas_rotas` |
| Nichos | T3, T4 | `marco_piedra` |
| Pilón de recarga (único) | T1: (3,2,9) | `lavadero` seco con 12 L |
| Bomba e interruptor | 10, 12, 27 / 13, 13, 27 | `bomba_agua`, caja ámbar |
| Lavadero de la apertura | 2, 12, 28 | `PF_Set_Lavadero` |
| Página 5 *La bomba dormida* | 20, 8, 20 (nicho final de T4) | — |
| Fuga F5 | 1, 6,5, 14 | — |
| Baterías ×2 | (20,4,11), (2,9,19) | `bateria` |
| Salida | 20, 12, 28 | — |

## Misión paso a paso

| Tiempo | Qué ocurre | Jugador |
|---|---|---|
| 0:00 | Cámara mira hacia arriba: 12 m de gradas y, diminuto, el lavadero | "Uf" |
| 0:10 | Garrafón: 12 L. El agua **se ve** moverse dentro (nivel que se inclina) | Aprende: caminar derrama poco, correr mucho |
| 0:30 | T1: recarga única | Puede volver a llenar hasta aquí |
| 0:50 | T2: baldosas que crujen. Cada una es una piedra que cae 0,8 s después sobre el tramo inferior | Cruza sin parar; o las suelta antes a propósito |
| 1:30 | T3: bifurcación. **Atajo:** 3 repisas con saltos (−0,6 L c/u) y 9 s menos. **Larga:** sin derrame | Decide |
| 2:00 | T4: **derrumbe** (5 rocas). Con el garrafón no se puede saltar bien: dejarlo en un nicho, esquivar, volver | Aprende a **soltar** para sobrevivir |
| 2:40 | T5 y bomba. Vierte (E mantenido, 2 s) | ≥ 8 L: ceba. < 8 L: la bomba tose, escupe y Antuca ofrece **su** vasija (+2 L, una sola vez). Es generosa; duele |
| 3:00 | Interruptor. La bomba zumba, tiembla… **y se apaga**: las tres válvulas de la ladera están cerradas, no hay por dónde subir | Giro |
| 3:10 | **Clímax: El agua sube y tú con ella.** Cuenta regresiva: la bomba aguanta 60 s por arranque. El frente arranca **abajo** y sube a 3,2 m/s. Hay que abrir VA, VB, VC en el orden en que llega | Baja deslizándose por el pasamano (¡4 s!), abre VA, y **sube corriendo a la par del agua** sin garrafón: ahora eres ligera |
| 3:50 | Entre VB y VC, la vibración suelta el segundo derrumbe. El Toro da dos golpes y baja por la ladera | Salta, se mete en nichos |
| 4:20 | VC con válvula táctil y la presión tirando | El agua llega arriba |
| 4:30 | El grifo del lavadero tose… y corre un hilo. **Todavía no es el final**: un hilo, no un chorro. LADERA ✔ (parcial) | Antuca moja un dedo y se lo pasa por la frente |
| 4:45 | Vista: todo el pueblo debajo. Abajo, la fuente de la plaza a todo dar | Duda |

### Derrame

| Acción | Litros |
|---|---|
| Caminar | 0,05 L/s |
| Correr | 0,35 L/s |
| Caer de un salto | 0,6 L |
| Choque | 2 L |
| Chocar contra un muro corriendo | 0,3 L |

Recorrido de referencia de 52 m (✔ calculado): caminando llega con **11,0 L** en 20,8 s · mixto con 1 salto **9,1 L** en 16,9 s · mixto con 1 choque **7,7 L** ✗ · todo corriendo **6,8 L** en 11,6 s ✗.

## Red de agua

```
Pilón bajo ─ bomba(impulsión) ─ VA(y3) ─ VB(y7) ─ VC(y11) ─ Lavadero (punto 2)
Velocidad del frente: 3,2 m/s − 25 % por cada 2 m que sube
```

Si VB se abre antes que VA: el frente choca contra VA y rebota → ariete (tensión +0,4).

## Obstáculos

| ID | Parámetros |
|---|---|
| O12 Piedra suelta | 0,8 s tras pisar; cae 2 niveles |
| O13 Derrumbe | 5 rocas, aviso 1,5 s, 3 carriles con un hueco |
| O14 Escalón roto | se hunde al 2.º paso (atajo) |
| Hueco del atajo | 1,6 m |

## Dificultad

| | Paseo | Técnica | Maestra |
|---|---|---|---|
| Mínimo para cebar | 6 L | 8 L | 9 L |
| Segundos por arranque | 90 | 60 | 50 |
| Ayuda de Antuca | sin límite | 1 vez | no |
| Rocas del derrumbe | 3 | 5 | 6 |

Puntos de control: T1, T3, T5, inicio del clímax. Reaparecer **conserva** el garrafón con su nivel.

## Iluminación

Sol 68° casi vertical, `#FFF3D6`, 1,8. Calor: temblor suave de aire (Full Screen distortion al 0,15, opcional), niebla de horizonte cálida. Arriba, la luz es más azul y limpia: **subir se siente fresco**. Los nichos son sombra azul: seguridad.

## Sonido

Respiración y pasos protagonistas en la primera mitad, casi sin música. Al arrancar la bomba: motor como **bajo continuo**, y la música sube un tono en cada terraza (modulación). Con VC: coro completo 3 s.

## Diálogos

| Momento | Texto |
|---|---|
| 0:12 Antuca | "Llénalo bien. Arriba no venden." |
| 0:52 Antuca (sentada) | "Esa baldosa no. Esa tampoco." |
| 1:32 Antuca | "El atajo lo hizo mi nieto. Llegaba seco." |
| 2:05 Illari | "¿Cuántas veces al día hace esto?" · Antuca: "Dos. Tres si hay visita." |
| 2:45 (si faltó) Antuca | "Toma de la mía. Total, yo bajo de nuevo." |
| 3:02 Chaski | "La bomba empuja contra una puerta cerrada." |
| 3:52 Chaski | "Dos golpes. No me gusta que sean dos." |
| 4:32 Antuca | "Tres gotas… cuatro… ya no las puedo contar." |
| 4:48 Antuca | "Yo no reclamo, mijita. Yo bajo." |

Tarjeta: *"Subir el agua cuesta. Que alguien la suba a hombros, también."*

## Opcionales

- Página 5, fuga F5.
- **Gota del ingenio:** cebar con 10 L o más.
- **Reto:** subir el clímax sin tocar ninguna escalera, solo repisas (logro *Vizcacha de verdad*).

## Implementación

`Garrafon` (nivel, inclinación con shader de corte por altura), `BaldosaSuelta`, `Derrumbe` (patrones), `Pasamano` (spline de deslizamiento), `BombaCebado` (litros mínimos, tiempo de arranque), `NPCDescanso` (Antuca aparece cuando la cámara no mira).

## Pruebas de aceptación

- [ ] CP‑07.1 Con 7,9 L no arranca; con 8,0 L sí.
- [ ] CP‑07.2 Todo el nivel se completa caminando, sin atajos ni correr, dentro de la batería base.
- [ ] CP‑07.3 Cada patrón de derrumbe deja siempre un carril libre.
- [ ] CP‑07.4 Reaparecer conserva el nivel del garrafón.
- [ ] CP‑07.5 En el clímax se llega a VC con 8 s de margen usando solo escaleras.
- [ ] CP‑07.6 Antuca nunca se teletransporta a la vista.
