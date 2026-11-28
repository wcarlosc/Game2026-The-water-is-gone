---
tags: [hasta-el-ultimo-barrio, unity, assets]
estado: implementado
---
# Assets y prefabs

## Kit modular (`kit_completo.glb`)

- Exportado con THREE.GLTFExporter, importado con **glTFast**. Sin texturas: 63 materiales de color sólido, compatibles con URP.
- Cada pieza original estaba hecha de muchas mallas pequeñas. Se **fusionaron en una sola malla por pieza** (con varios materiales) para que al hacer clic se seleccione la pieza completa y para que rinda mejor.
- Las mallas fusionadas están en `Art/Models/Kit/Mallas/<grupo>/`. Los materiales siguen dentro del `.glb`. **Si se borra el `.glb` o la carpeta `Mallas`, los prefabs quedan vacíos.**
- Cada prefab tiene un `MeshCollider` (excepto hierba y matojo) y está marcado como estático.
- **Pivote:** centrado en X y Z, con la base en Y = 0. Los suelos tienen la cara superior en Y = 0 y 0,3 m de grosor hacia abajo.

### Grupos (`Prefabs/Kit_Pueblo/`)

| Grupo | Piezas |
|---|---|
| Edificios | `casa_ladrillo`, `clinica`, `fuente`, `marquesina` |
| Equipos | `abrazadera_grande`, `bomba_agua`, `consola`, `lavadero`, `tablet`, `tanque` |
| Escaleras_y_plataformas | `escalera_esquina_ext`, `escalera_esquina_int`, `escalera_estrecha`, `escalera_estrecha_2n`, `escalera_lateral_izq`, `escalera_media`, `escalera_muretes`, `escalera_recta_2n`, `escalon`, `plataforma_1n`, `plataforma_1n_1x2`, `plataforma_2n`, `plataforma_media`, `rampa_media` |
| Juego | `bateria`, `boton_suelo`, `placa_presion`, `plataforma_diana`, `proyectil`, `terminal_plataforma` |
| Mercado | `banco_madera`, `banco_piedra`, `caja_vacia`, `caja_verduras`, `garrafon`, `puesto`, `saco_patatas`, `vasija` |
| Muros | `arco_azul`, `columna_ladrillo`, `esquina_ladrillo`, `esquina_piedra`, `muro_arco`, `muro_bajo`, `muro_ladrillo`, `muro_panel_azul`, `muro_piedra`, `muro_puerta`, `muro_ventana`, `pilar` |
| Naturaleza | `arbol`, `arbol_cactus_candelabro`, `arbol_cactus_grupo`, `arbol_cactus_solitario`, `arbol_molle_adulto`, `arbol_molle_inclinado`, `arbol_molle_joven`, `arbol_quenua_arbusto`, `arbol_quenua_retorcida`, `arbol_quenua_viento`, `arbol_tara_arbusto`, `arbol_tara_inclinada`, `arbol_tara_paraguas`, `eucalipto`, `hierba`, `matojo`, `meseta`, `montana`, `rocas_oscuras`, `roca_clara` |
| Obra | `baliza`, `barrera`, `caja_herramientas`, `carretilla`, `porton`, `rejilla_suelo` |
| Puente | `puente`, `puente_pila`, `puente_postes`, `puente_postes_farol`, `puente_rampa`, `puente_tramo_arco`, `puente_tramo_recto` |
| Restos | `bidon_oxidado`, `bolsa_negra`, `bolsa_rota`, `caja_rota`, `garrafas`, `neumatico_roca`, `palet`, `rocas_pila` |
| Ruinas_e_industria | `carcasa_rota`, `chapa_colgante`, `losas_rotas`, `rejilla_doblada`, `rejilla_rota`, `tubo_colgante`, `tubo_roto_base`, `valla_rota` |
| Suelos | `escalera`, `escalera_doble`, `rampa`, `suelo_losas_azul`, `suelo_losas_beige`, `suelo_losas_ocre`, `suelo_losas_piedra`, `techo_losas_azul`, `techo_losas_beige` |
| Suelos_variantes | `suelo_borde`, `suelo_borde_doble`, `suelo_borde_esquina`, `suelo_ocre_1x1`, `suelo_ocre_1x2`, `suelo_ocre_borde`, `suelo_piedra_1x1`, `suelo_piedra_1x2`, `suelo_piedra_2x4`, `suelo_transicion` |
| Tejado_y_vanos | `cumbrera`, `marco_piedra`, `puerta_madera`, `puerta_verde`, `tejado_chapa`, `tejado_tejas`, `ventana`, `viga` |
| Tuberías | `abrazadera`, `acople`, `codo_45`, `codo_90`, `curva_u`, `tapa`, `te`, `tubo_corto`, `tubo_largo`, `y` |

Total: **136 prefabs** (124 del kit y 12 árboles).

### Medidas útiles

| Pieza | Medida (m) | Nota |
|---|---|---|
| `suelo_losas_*` | 2 × 2 × 0,3 | Cara superior en Y = 0 |
| `plataforma_media` / `1n` / `2n` | 2 × 2, alto 0,5 / 1 / 2 | Bloques de piedra; forman piso y techo del túnel |
| `escalera_recta_2n` | 2 × 4, sube 2 | Sube hacia −Z; rotar Y = −90 para subir a la derecha |
| `muro_*` | 2 de ancho × 3 de alto × 0,5 | |
| `columna_ladrillo` | 0,8 × 3 | Pilares terracota |
| `muro_panel_azul`, `arco_azul` | 2 × 3 | Fondo del túnel |
| `bolsa_rota`, `bolsa_negra` | ≈ 0,8 × 0,8 | Pequeñas: en los túneles se usan a escala 2-2,5 |
| `caja_rota`, `rocas_pila`, `neumatico_roca` | ≈ 0,5-1 | Ídem |
| `rejilla_doblada`, `rejilla_rota` | 1,6 × 1,2 | Planas; se cuelgan girándolas −90° en X |
| `tubo_colgante`, `chapa_colgante` | ≈ 1,6 de largo | Pensadas para colgar del techo |
| `bateria` | 0,4 × 0,66 | |
| `placa_presion` | 1 × 1, ámbar | Base de la plataforma segura |
| `plataforma_diana` | 2 × 2, diana ámbar | Base de la plataforma de llegada |

## Árboles andinos (`Art/Models/Arboles/paquete_arboles_poses.glb`)

12 prefabs en `Kit_Pueblo/Naturaleza` con prefijo `arbol_`: queñua (3), molle (3), tara (3) y cactus (3). Mallas en `Kit/Mallas/Naturaleza`. Uso sugerido: queñua en la ladera y el refugio (7, 8), molle en plazas y patios (3, 12), tara junto al río (9), cactus en la cuesta y la tarde (4, 11).

## Vizcacha (`Models/Vizcacha/SK_Vizcacha.fbx`)

- Rig Generic, 12 clips, controlador `AC_Vizcacha` (estado `Locomocion` por `Velocidad` y 9 acciones por trigger con tag `Accion`).
- Todavía **sin prefab**: está montada en `SC_Vizcacha_3raPersona`. Crear `Personajes/PF_Illari`.
- Detalle en [Illari](../02_Personajes/Illari_vizcacha.md).

## Robot del dron (`hover_bot.glb`)

- Importado con glTFast en modo de animación **Legacy** (componente `Animation`).
- Jerarquía: `hover_bot` → `Visual` → `head` (pantalla, ojos, módulos) + `thruster`, `flame`, `crash_flash`.
- Animaciones:

| Clip | Duración | Uso |
|---|---|---|
| `Idle` | 5 s, loop | Flotación y parpadeo |
| `Impulse` | 1,2 s | Cada impulso (llama crece) |
| `LowFuel` | 0,3 s, loop | Ojos ámbar con poco combustible |
| `Crash` | 0,8 s | Choque (destello y giro) |
| `Tilt` | 4 s | No se usa: la inclinación la hace el script |

- En `PF_Dron` el modelo va a escala 1,5 (≈ 0,6 m de alto), como pide la doc (pasos de 1,5 m = 2,5 veces el dron).

## Prefabs del juego

| Prefab | Contenido |
|---|---|
| `Personajes/PF_Dron` | Rigidbody, CapsuleCollider (r 0,26), `DronController`, `CinemachineImpulseSource`, luz del propulsor. Layer `Jugador`, tag `Player` |
| `Kit_Tunel/Piezas/*` (17) | Variantes del kit con collider y layer `Peligro`. Bloques `plataforma_*`: BoxCollider. Obstáculos: MeshCollider **convexo**. `PF_abrazadera`: sin collider (decorativa) |
| `Kit_Tunel/PF_PlataformaSegura` | `placa_presion` a 2,2 × 1,6. BoxCollider. Layer `Seguro` |
| `Kit_Tunel/PF_PlataformaLlegada` | `plataforma_diana` a 2,6 de ancho. Layer `Seguro`, tag `Finish` |
| `Kit_Tunel/PF_Bateria` | `bateria` a escala 1,2, SphereCollider trigger, `Bateria` (2,5 de energía), luz ámbar. Layer `Recolectable` |

## Materiales propios

| Material | Uso |
|---|---|
| `M_Ambar_Emisivo` | Lámparas de los pilares |
| `M_Haz_Luz` | Haces de luz (shader Sprites/Default, transparencia por color de vértice) |
| `M_Tuberia_Cian` | Tuberías de fondo (cian = agua, según la doc) |
| `PM_Dron` | Material físico del dron (fricción 0,6, sin rebote) |

En el Nivel 2 los bloques de piedra usan `piedra_azul` y `piedra_azul_oscura` del kit en lugar de los beige.
