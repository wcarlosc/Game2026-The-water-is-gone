---
tags: [hasta-el-ultimo-barrio, unity, carpetas]
estado: implementado
---
# Estructura de carpetas

```
Game2026-The-water-is-gone/
  Docs/                     esta documentación
  Assets/
    Screenshots/            capturas de prueba (se puede borrar)
    TutorialInfo/           readme de la plantilla, no lo usa el juego
    The water is gone/      ← TODO EL JUEGO
      Art/
        Materials/          M_Ambar_Emisivo, M_Haz_Luz, M_Tuberia_Cian, PM_Dron · Pruebas/
        Models/
          Personajes/       hover_bot.glb (dron)
          Arboles/          paquete_arboles_poses.glb
          Kit/              kit_completo.glb  ← NO BORRAR
            Mallas/<grupo>/ mallas fusionadas de cada pieza  ← NO BORRAR
          MallaHazLuz.asset
      Models/Vizcacha/      SK_Vizcacha.fbx, AC_Vizcacha, materiales de prueba
      Prefabs/
        Kit_Pueblo/<grupo>/ 136 prefabs (124 del kit + 12 árboles)
        Kit_Tunel/          PF_PlataformaSegura, PF_PlataformaLlegada, PF_Bateria
          Piezas/           17 piezas con su collider y layer Peligro
        Personajes/         PF_Dron
      Scenes/
        Niveles/            LVL_01_GaleriaCaptacion, LVL_02_TunelPresion
        _Pruebas/           Mapa25D_Prueba, SC_Vizcacha_3raPersona
      Scripts/
        Core/               GameManager, LevelManager
        Dron/               DronController, Bateria
        UI/                 HUDTunel
        Editor/             ConstructorTuneles
        Pruebas/            vizcacha y cámara en 3.ª persona, mapa 2.5D de prueba
      Settings/             Input · URP · Volumes
```

Carpetas previstas para los niveles 3-12: [Niveles 3-12 · Implementación](N03-N12_Implementacion.md).

> [!WARNING]
> Mover o renombrar siempre desde la ventana **Project** de Unity, nunca desde el Explorador: se pierden los `.meta` y se rompen las referencias. (`Docs/` sí se edita desde fuera.)

**Por ordenar:** `Models/Vizcacha` está fuera de `Art/Models`; `Mallas/` guarda también las de los árboles.
