---
tags: [hasta-el-ultimo-barrio, ui]
---
# Interfaz y textos

Referencia 1920×1080. Paleta: fondo `#12263A` al 90 % en paneles (color de la lámina) y `#0D1418` al 60 % en avisos, texto `#F4EFE6`, ámbar `#F5A10F`, cian `#3FD0D6`. Esquinas apenas redondeadas, como en la lámina. Tipografía: una sans redondeada libre; mínimo 26 px.

## HUD de superficie (`HUDPueblo`)

![HUD y panel de misión](../Referencias/HUD_mision.png)

La lámina manda: tarjeta de misión arriba a la izquierda y panel con Tab.

| Zona | Contenido |
|---|---|
| Arriba izquierda | **Tarjeta de misión**: barra ámbar, título corto ("Aísla la fuga") y progreso ("Válvulas cerradas 1/2"). Debajo, `[Tab] Ver detalles` |
| Arriba derecha | Batería (barra + número), puntaje y choques x/5, con los mismos íconos y orden que `HUDTunel` |
| Junto al objeto | Aviso contextual con borde ámbar: `[E] Cerrar válvula`, `[E] Cargar`… aparece a 1,6 m |
| Abajo izquierda | Globo de Chaski o vecinos con retrato de 96 px |
| Centro | Arco de válvula (solo agarrada), parábola de lanzamiento |
| Borde | Arcos de "Ver sonidos", flecha de peligro fuera de cámara |

El HUD **se desvanece** tras 5 s sin cambios (salvo batería ≤ 3).

### Íconos de los cinco puntos (forma única por punto)

Mercado = naranja · Salud = cruz · Ladera = montaña · Refugio = techo con corazón · Puente = arco. Se usan en placas, tableta, cuencos y tarjetas.

## Panel y tableta (Tab)

Pausa el tiempo, no gasta batería, oscurece el juego. Cuatro pestañas:

1. **Misión** (la de la lámina): "MISIÓN ACTIVA", lugar, frase del objetivo y lista de pasos con ✔ cian (hecho), aro ámbar (actual) y aro gris (pendiente).
2. **Plano:** el grafo dibujado a lápiz. Crece con cada nivel; el ramal del refugio está en crayón desde el 8; la fuente aparece en el 12. Tramos: cian (agua), gris (seco), rojo (rotura), punteado (respaldo).
3. **Bitácora:** 10 páginas, huecos visibles.
4. **Pueblo:** cinco sectores con barra y una frase de un vecino que cambia.

## Pantalla de resultado

> **Pasaje del mercado** — completado
> Puntaje 80 · Choques 1 · Batería +8,5
> 💧 Trabajo  💧 Cuidado  ◌ Ingenio: *limpia de abajo hacia arriba*
> *"Limpiar arriba no sirve si ensucias abajo."*

Dura hasta pulsar o 6 s. Debajo, mini plano con el tramo nuevo encendiéndose.

## Menús

- **Principal:** Continuar · Nueva partida · Niveles (los superados) · Opciones · Créditos · Salir. Fondo: el lavadero en 3D; **el grifo gotea más según las gotas reunidas**.
- **Nueva partida:** Paseo / Técnica / Maestra con una frase cada uno.
- **Pausa:** Seguir · Reiniciar desde punto de control · Reiniciar nivel · Opciones · Menú.
- **Opciones:** volumen ×4, sensibilidad, invertir Y, sacudida 0-100 %, FOV 45-70, subtítulos (tamaño ×3), **Ver sonidos**, **Reducir destellos**, **Mantener → Alternar** (válvulas sin mantener pulsado), **Válvula simple** (un botón, sin tensión), contornos ámbar siempre, lenguaje español.

## Textos del sistema

| Clave | Texto |
|---|---|
| obj_03 | Abre la válvula de prueba y sigue el agua. |
| obj_03b | Encuentra el ramal que no recibe agua. |
| obj_03c | ¡Cierra el desagüe antes de que llegue el agua! |
| obj_04 | Aísla la rotura: cierra A y B. Luego abre el desvío C. |
| obj_05 | Destapa las tres rejillas. |
| obj_05b | ¡Corre! Abre la compuerta. |
| obj_06 | Une las mangueras y conecta el tanque a la toma. |
| obj_06b | ¡Alarma! Conecta el último acople. |
| obj_07 | Lleva agua hasta la bomba. Que no se derrame. |
| obj_07b | Abre las tres válvulas mientras el agua sube. |
| obj_08 | Busca a las tres crías y purga el ramal. |
| obj_08b | Llévalas al refugio antes de que se apaguen los faroles. |
| obj_09 | Cruza el río y abre la conexión secundaria. |
| obj_09b | ¡Vuelve por el puente! |
| obj_10 | Mantén las dos salidas sobre su mínimo. |
| obj_11 | Tres piezas. Que ningún barrio dependa de un solo tubo. |
| obj_11b | Aguanta las tres fallas. |
| obj_12 | Que los cinco puntos reciban agua al mismo tiempo. |
| obj_12b | Pide ayuda. |
| obj_12c | Ábrele el corral. |
| sis_choque | ¡Ay! −20 |
| sis_bateria_baja | Batería baja: modo ahorro |
| sis_bateria_cero | Se apagó el equipo. Otra vez. |
| sis_choques | Demasiados golpes. Respira. |
| sis_fuga | Fuga sellada · quedan {n} en el pueblo |
| sis_pagina | Página {n}: {titulo} |
| sis_perfecta | ¡Suavecito! |
| sis_ariete | ¡Golpe de ariete! |
| sis_guardado | Guardado |

Textos en `Textos_es.json` (clave → texto). Nunca en código.

## Reglas de globos

- Máx. 2 líneas, 70 caracteres. Permanecen `1,2 s + 0,06 s × carácter`.
- No se interrumpen entre sí: cola con prioridad (peligro > objetivo > humor). Las de humor se descartan si esperan > 4 s.
- Nunca dos veces la misma línea seguida.

## Accesibilidad mínima

- [ ] Jugable solo con teclado (cámara con flechas opcional) y solo con mando
- [ ] Ninguna información depende solo del color ni solo del sonido
- [ ] Sin pulsaciones rápidas obligatorias (opción Alternar)
- [ ] Textos ≥ 26 px, contraste ≥ 4,5:1
- [ ] Sin destellos > 3 Hz
- [ ] Todo se puede saltar
- [ ] Modo Paseo completo
