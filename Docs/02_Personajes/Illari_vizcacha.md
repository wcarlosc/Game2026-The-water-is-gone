---
tags: [hasta-el-ultimo-barrio, personaje]
rol: protagonista (niveles 3-12)
estado: modelo y prototipo listos
---
# Illari · la vizcacha técnica

![Vizcacha técnica](../Referencias/Vizcacha.png)

![Poses de la vizcacha](../Referencias/Vizcacha_poses.png)

Vizcacha andina antropomorfa, **técnica de mantenimiento** de la red de agua. Jugable desde el nivel 3. Aparece en la apertura, la transición, la confesión y el cierre.

## Personaje

- **Nombre:** del quechua *illariy*, amanecer/resplandecer (verificar). El juego empieza al amanecer.
- **Quién es:** técnica joven, rápida, querida, sobrepasada. Dice que sí a todo.
- **Quiere:** arreglarlo antes de que alguien pregunte por qué pasó.
- **Necesita:** aceptar que no puede (ni debe) sola.
- **Defecto:** la prisa. Es también lo que el juego castiga mecánicamente (girar rápido).
- **Habla poco.** Se expresa con las orejas: arriba = curiosa, atrás = asustada, una caída = duda, vibrando = agua cerca (¡pista jugable!).
- **Idle largos (tras 12 s):** se ajusta el casco (`AjustarCasco`), se sacude, mira la tableta (`Revisar`). Si está mojada, se escurre la cola como un trapo.
- **Arco:** nivel 3 "Yo me encargo" → nivel 8 "No llego" → nivel 11 "Fui yo" → nivel 12 "¿Me ayudan?".

| Situación | Línea (aleatoria) |
|---|---|
| Choque | "¡Ay!" · "Estoy bien. El casco no." · "Eso dejará marca." |
| Reinicio | "Otra vez. Más despacio." |
| Válvula perfecta | "Suavecito…" · "Así, así." |
| Válvula rápida (aviso) | "¡Está bramando!" |
| Caída al agua | "¡Fría, fría, fría!" |
| Poca batería | "Chaski, ahorra." |

## Apariencia

- Casco amarillo de obra
- Chaqueta de trabajo verde petróleo con franja reflectante crema en el pecho y la espalda
- Pantalón oscuro con bolsillos laterales
- Botas marrón oscuro
- Pelaje gris pardo, orejas largas con puntas oscuras y cola grande y redonda

> **Lectura desde la cámara.** Casi siempre se ve de espaldas. Orejas + casco + franja + cola la identifican: ningún accesorio debe tapar esos rasgos.

## Modelo

| Dato | Valor |
|---|---|
| Archivo en Unity | `Models/Vizcacha/SK_Vizcacha.fbx` (material `M_Vizcacha`, textura `T_Paleta_Vizcacha`) |
| Fuente Blender | `SK_Vizcacha.blend` (carpeta `Modelos 3D/Vizcacha` del vault, fuera del proyecto) |
| Altura | ~1,1 m hasta la coronilla, ~1,45 m con orejas (1 unidad = 1 m) |
| Pivote | En los pies, mirando a +Z |
| Rig | **Generic** en el importador (`animationType: 2`); huesos extra de orejas (2 por oreja) y cola (2) |

> El diseño pedía rig Humanoid para compartir animaciones con los habitantes. El FBX actual es Generic: si los demás personajes usan **el mismo esqueleto** (mismos nombres de huesos), pueden compartir clips igualmente. Decidir antes de modelarlos.

## Animaciones

| Animación | Uso | Loop | Estado |
|---|---|---|---|
| Idle | Parada | Sí | Lista |
| Caminar · Correr | Movimiento (blend tree `Velocidad`) | Sí | Listas |
| Interactuar | Válvula simple, equipos | No | Lista |
| Palanca | Interruptores y palancas | No | Lista |
| Recoger | Cargar objetos | No | Lista |
| Revisar | Tableta o panel | No | Lista |
| Saludar | Tecla T | No | Lista |
| Celebrar | Fin de nivel | No | Lista |
| AjustarCasco | Idle largo | No | Lista |
| RecibirDano · Derrota | Choque, reinicio | No | Listas |
| Saltar, Girar, Cargar, Deslizar… | Niveles 3-12 | — | Faltan, ver [Assets pendientes](../06_Unity/Assets_pendientes.md) |

Las orejas y la cola tienen balanceo leve como movimiento secundario. Controles y física: [Mecánicas y controles](../05_Sistemas/Mecanicas_y_controles.md).
