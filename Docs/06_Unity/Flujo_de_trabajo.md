---
tags: [hasta-el-ultimo-barrio, unity, flujo]
estado: implementado
---
# Flujo de trabajo en el editor

## Cuadrícula y snap

- Grid Snapping activado, **Grid Size 2** (las losas miden 2×2). Increment Snap 1 (Ctrl), Rotate 90°.
- Manejador en **Global** y **Pivot** (el snap no funciona en Local). Se configura en el ícono del imán de la Scene view.
- **Ctrl + arrastrar:** mover por incrementos · **V + arrastrar:** vértice con vértice.

## Armar mapas con el kit

1. Arrastra el prefab desde `Prefabs/Kit_Pueblo/`.
2. **Align Selected to Grid** (menú del imán).
3. Más piezas iguales: **Ctrl+D** y arrastra la flecha (X roja, Z azul): avanza 2 m exactos.
4. Unir pieza con pieza: **W**, mantén **V**, arrastra un vértice sobre otro.
5. Valores exactos: Position en el Inspector.
6. Decoración (rocas, hierba, árboles): imán apagado, en grupos de 3 a 5.

**Posiciones correctas**
- Suelos y plataformas: X y Z **pares**, Y en 0 o en la altura de una plataforma (0,5 · 1 · 2).
- Muros: en el borde de las losas, coordenadas **impares**.
- Escalera de 2 niveles: ocupa 2 × 4 m.

## Prefabs

- Cada pieza es un prefab. **Variants** para variaciones (muro con ventana, válvula grande).
- **Anidados** para conjuntos repetidos (una casa, un tramo).
- Una pieza del túnel se corrige en su prefab de `Kit_Tunel/Piezas` y cambia en todos los niveles.

## Editar los túneles

- Piezas visuales en `Nivel/…`. **La colisión viaja dentro de cada prefab**: al mover la pieza se mueve su collider.
- Obstáculo nuevo: usar una pieza de `Kit_Tunel/Piezas`, o crear una variante con su collider y layer **Peligro**.
- Plataforma segura: `PF_PlataformaSegura`. Batería: `PF_Bateria`.
- Paso mínimo: **1,5 m** libres en vertical.
- Si cambia el largo del nivel, ajusta la caja `Camaras/LimitesCamara`.

## Splines

- **Spline Animate:** carros del nivel 6. **Spline Dolly** de Cinemachine: recorridos de cámara. Canaletas del nivel 11 y ola del 5.

## Scene Templates (por crear en `Scenes/_Plantillas`)

- `PLANTILLA_Tunel2D`: cámara 2.5D, confiner, luz, dron y jerarquía
- `PLANTILLA_Nivel3D`: cámara en tercera persona, Sol, Volume, vizcacha y la jerarquía de [Reglas de los niveles 3D](../04_Niveles/Reglas_niveles_3D.md)

## ProBuilder (no instalado, opcional)

Solo para gris: Cube, Stairs, Arch, Pipe y Poly Shape. Si una pieza queda bien, se convierte en prefab.

## Reglas para no romper el proyecto

- **Mover, renombrar o borrar assets solo desde la ventana Project.**
- **No borrar** `Art/Models/Kit/kit_completo.glb` ni `Art/Models/Kit/Mallas/`.
- **No ejecutar** el constructor de túneles si ya se editaron los niveles a mano: los regenera desde cero.
- Los commits se hacen a mano, con el documento de `Docs/` actualizado en el mismo commit.
