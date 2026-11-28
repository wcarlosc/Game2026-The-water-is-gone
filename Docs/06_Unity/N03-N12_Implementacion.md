---
tags: [hasta-el-ultimo-barrio, unity, niveles, 3d]
estado: diseño
---
# Niveles 3-12 · Implementación (diseño técnico)

Cómo construir lo que falta. Lo que ya existe está en [Scripts actuales](Scripts_actuales.md). Revisado contra el proyecto real (`E:/Unity projects/Game2026-The-water-is-gone`, Unity 6000.6.0f1) el 28/11/2026.

## Lo que ya sirve y lo que hay que cambiar

| Archivo real | Estado | Cambio necesario para los niveles 3-12 |
|---|---|---|
| `Core/GameManager` | Sirve | Añadir: fugas selladas, páginas, gotas, variante V‑07, modo, guardado JSON |
| `Core/LevelManager` | Sirve | Texto "Sin combustible" → configurable ("Se apagó el equipo"); gasto por tiempo; `Choques` sin límite en Paseo; punto de control; reinicio **desde la última fase** en N12 |
| `Dron/Bateria` | Solo acepta `DronController` | Aceptar también a Illari (comprobar `CompareTag("Player")`) |
| `UI/HUDTunel` | Sirve en túneles | Crear `HUDPueblo`; extraer `Caja()` y `Texto()` a una clase común |
| `Pruebas/VizcachaTerceraPersona` | Buen prototipo | Mover a `Scripts/Vizcacha`; quitar teclas de prueba; añadir estados, coyote, buffer, empuje externo, plataforma móvil |
| `Pruebas/CamaraTerceraPersona` | Buen prototipo | Límites −10°/45°, `ZonaCamara`, FOV, sacudida |
| `AC_Vizcacha` | Locomoción + 9 acciones | Añadir `Saltar`, `Cargar` (capa superior), `Girar`, `Agarrada`, `Deslizar`, `Mojada` |
| `SK_Vizcacha.fbx` | 12 animaciones, rig Generic, sin prefab | Crear `PF_Illari`. Subir el límite del blend tree de caminar a 2,5 m/s |

> **Antes de empezar:** quitar `SampleScene` de Build Profiles ([Proyecto y configuración](Proyecto_y_configuracion.md)).

## Carpetas nuevas

```
Assets/The water is gone/
  Scripts/
    Vizcacha/    IllariController, IllariEstados, Interactor, Portador, Linterna, PulsoDiagnostico
    RedAgua/     RedAgua, NodoRed, TramoRed, FrenteAgua, PuntoServicio, ValvulaBase, ValvulaSimple,
                 ValvulaTactil, RedReparto, GrafoRed, PulsoAriete, JuntaDebil, CamaraAire, FugaOpcional
    Peligros/    PeligroMovil, Corriente, Chorro, OlaPersecucion, SpawnerRodante, Derrumbe, Rafaga…
    Niveles/     N03_Carrera, N05_Rejillas, N06_Manguera, N07_Garrafon, N08_Polvareda, N09_Rio,
                 N10_Fases, N11_Fallas, N12_Plaza
    NPC/         NPCBase, Globo, VecinoValvula, FilaCrias, ChaskiVoz
    Camara/      ZonaCamara, TransicionLuz
    Audio/       MusicaCapas, SonidosSuperficie, IndicadorSonido
    Datos/       DatosNivel, PresetLuz, EstiloVecino, FaseReparto (ScriptableObjects)
    UI/          HUDPueblo, Tableta, TarjetaResultado, MenuPrincipal, Opciones
    Core/        + Guardado, Telemetria, AyudaAdaptativa
  Scenes/Niveles/ LVL_03 … LVL_12 · Scenes/Cinematicas/ · Scenes/Menu/ · Scenes/_Plantillas/
  Data/          Textos_es.json, Niveles/*.asset
  Tests/EditMode/ pruebas de RedReparto, GrafoRed, ValvulaTactil
```

## Componentes base

- **`IInteractuable`** con `Interactuar()`: válvulas, interruptores, rejillas y consolas la implementan; al acercarse se muestra el aviso `[E]`.
- **`ValvulaBase`**: abierta o cerrada, o apertura de 0 a 1 en los niveles 10 y 12.
- **`TramoRed`**: grupo de tuberías que se pinta de cian cuando le llega agua. Activo si su válvula de entrada está abierta y el tramo anterior también.
- **`PuntoServicio`**: lavadero, centro de salud, refugio o barrio. Al recibir agua activa sonido, partículas y su marca en el panel de 5 puntos.
- **`PlayerStart`**: Transform vacío, primer punto de reaparición.

## Núcleo de la red (código de referencia)

```csharp
// Sin MonoBehaviour: se puede probar con el Test Framework.
public static class RepartoAgua
{
    public static float[] Calcular(float q, float[] a, float[] r, float g0)
    {
        float suma = g0;
        for (int i = 0; i < a.Length; i++) suma += a[i] / r[i];
        var c = new float[a.Length];
        if (suma <= 0f) return c;                       // todo cerrado: nada fluye
        for (int i = 0; i < a.Length; i++) c[i] = q * (a[i] / r[i]) / suma;
        return c;
    }

    public static bool Cumple(float[] c, float[] min, float tolerancia = 0.1f)
    {
        for (int i = 0; i < min.Length; i++)
            if (c[i] < min[i] - tolerancia) return false;
        return true;
    }

    public static float PerdidasPueblo(int fugasSelladas)
    {
        return 0.43f - 0.02f * Mathf.Clamp(fugasSelladas, 0, 9);
    }
}
```

```csharp
// Tensión de la válvula (niveles 4-12)
void Girar(float vel, float dt)          // vel en vueltas/s, con signo
{
    float v = Mathf.Abs(vel);
    tension += (v > 0.30f ? (v - 0.30f) * 2.5f : -0.60f) * dt;
    tension = Mathf.Max(0f, tension);
    apertura = Mathf.Clamp01(apertura + vel * dt);
    if (tension >= umbral) { red.LanzarAriete(nodo); apertura += 0.25f * -Mathf.Sign(vel); tension = 0.3f; }
}
```

```csharp
// Nivel 11: tramos que, si se rompen, dejan a alguien sin agua
public List<Tramo> Puentes()
{
    var lista = new List<Tramo>();
    foreach (var t in tramosActivos)
        if (!TodosConectados(excluir: t)) lista.Add(t);   // BFS; 10 tramos: sobra rendimiento
    return lista;
}
```

```csharp
// Manguera, flotantes y corriente comparten esto en IllariController
public void EmpujeExterno(Vector3 vel) { empuje += vel; }  // se suma a cc.Move y se vacía cada frame
public Transform plataforma;                               // si no es null, se aplica su delta
```

## Detalles técnicos que suelen fallar

1. **CharacterController quieto** no recibe `OnControllerColliderHit` de objetos que lo golpean: usar trigger en el peligro.
2. **Plataformas móviles:** aplicar el delta de la plataforma en `LateUpdate` antes de la cámara; orden de ejecución explícito.
3. **Frente de agua:** una malla por tramo con UV.x de 0 a 1 y un shader con `_Progreso`; usar `MaterialPropertyBlock` (no duplicar materiales). Con SRP Batcher, el PropertyBlock rompe el batch: aceptable con < 60 tramos; si no, instancia de material por tramo.
4. **Manguera Verlet:** paso fijo 1/60, 8 iteraciones, sin Rigidbody.
5. **Volúmenes de saturación por barrio:** `Volume` local con `Blend Distance` 4; animar `weight`, no los valores del perfil compartido (se guardarían en el asset).
6. **Reinicio:** el `LevelManager` usa `SceneManager.LoadScene`; todo estado estático debe reiniciarse (ver `ReiniciarEstatico` en `GameManager`).
7. **Pulsos en el grafo:** limitar a 6 simultáneos.
8. **Cursor:** la cámara lo bloquea; tableta y pausa deben liberarlo y volver a bloquearlo.
9. **Pausa** con `Time.timeScale = 0`: los fundidos de UI usan `unscaledTime`.

## Datos por nivel (`DatosNivel`)

| Campo | Ejemplo N7 |
|---|---|
| id, nombre | 7, "Barrio de la ladera" |
| objetivos[] | obj_07, obj_07b |
| gastoPorSegundo | 0,022 |
| multiplicadores por modo | {0; 1; 1,3} |
| retoIngenio | `litros >= 10` |
| presetLuz, capaMusical | PL_N07, 5 |
| pistas[3] | texto + objeto a mirar |
| fraseTarjeta | "Subir el agua cuesta…" |

## Jerarquía de escena

La de [Reglas de los niveles 3D](../04_Niveles/Reglas_niveles_3D.md).

## Guardado (`persistentDataPath/partida.json`)

```json
{
  "version": 1, "modo": "Tecnica", "nivelMax": 8, "energiaSobrante": 11.3,
  "puntajes": {"LVL_03_PatioCentral": 100},
  "gotas": {"3": [true, true, false]},
  "paginas": [1, 2, 5], "fugas": [3, 4], "varianteV07": "", "cosmetico": "ninguno",
  "opciones": {"verSonidos": false, "reducirDestellos": false, "valvulaSimple": false}
}
```

## Telemetría (`persistentDataPath/telemetria/<sesion>.json`)

```json
{
  "sesion": "anonima-uuid", "inicio": "2026-12-01T10:00:00", "modo": "Tecnica", "consentimiento": true,
  "niveles": [{
    "id": 4, "duracion": 251.4, "puntaje": 80, "choques": 1, "reinicios": 0,
    "energiaInicial": 14.4, "energiaFinal": 16.1, "pulsos": 2,
    "eventos": [
      {"t": 31.2, "tipo": "ariete", "valvula": "B"},
      {"t": 64.0, "tipo": "choque", "peligro": "O05", "pos": [6.1, 2.4, 15.0]},
      {"t": 190.5, "tipo": "valvula", "id": "A", "apertura": 0.0, "tensionMax": 0.74},
      {"t": 201.0, "tipo": "ayuda_activada", "cual": "pista1"}
    ],
    "aprendizaje": {"orden": ["B", "A", "C"], "retorno": false}
  }]
}
```

- Sin nombres ni datos personales. Pantalla de consentimiento de una frase; funciona igual si se rechaza.
- Con `pos` se dibuja el **mapa de calor de choques**; con `duracion` y `ayuda_activada`, la curva real de dificultad.
- Modelo entidad‑relación: `Sesion 1─N Nivel 1─N Evento`.

## Presupuesto de rendimiento (1080p, 60 FPS)

| Recurso | Límite por nivel |
|---|---|
| Triángulos visibles | 250 k |
| SetPass / batches | 120 / 400 |
| Luces con sombra | sol + 2 |
| Partículas | 1 500 |
| Rigidbodies activos | 40 |
| NPC con Animator | 12 (cull por distancia 20 m) |
| Carga de nivel | < 3 s |

El kit tiene 63 materiales: estático + SRP Batcher. Medir N5 y N12 primero (los más cargados).
