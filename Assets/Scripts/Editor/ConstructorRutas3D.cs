using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

// Construye por codigo los niveles 3D isometricos de transicion (LVL_05 y LVL_06)
// con el Rover SCADA, usando una definicion declarativa ConfigRuta3D y prefabs de Kit_Pueblo.
public static class ConstructorRutas3D
{
    const string R = "Assets/";
    const string KIT = R + "Prefabs/Kit_Pueblo/";

    static int capaSeguro, capaPeligro;

    struct PropRuta
    {
        public string rutaKit;
        public Vector3 pos;
        public Vector3 euler;
        public Vector3 escala;
        public bool conCollider;

        public PropRuta(string rutaKit, Vector3 pos, Vector3 euler, Vector3 escala, bool conCollider = true)
        {
            this.rutaKit = rutaKit;
            this.pos = pos;
            this.euler = euler;
            this.escala = escala;
            this.conCollider = conCollider;
        }
    }

    struct MuroInterior
    {
        public Vector3 centro;
        public int largo;
        public bool horizontal;

        public MuroInterior(Vector3 centro, int largo, bool horizontal)
        {
            this.centro = centro;
            this.largo = largo;
            this.horizontal = horizontal;
        }
    }

    struct GeiserRuta
    {
        public string nombre;
        public Vector3 pos;
        public float desfase;

        public GeiserRuta(string nombre, Vector3 pos, float desfase)
        {
            this.nombre = nombre;
            this.pos = pos;
            this.desfase = desfase;
        }
    }

    struct BarreraRuta
    {
        public string nombre;
        public Vector3 pos;
        public Vector3 desplazamiento;
        public float velocidad;

        public BarreraRuta(string nombre, Vector3 pos, Vector3 desplazamiento, float velocidad)
        {
            this.nombre = nombre;
            this.pos = pos;
            this.desplazamiento = desplazamiento;
            this.velocidad = velocidad;
        }
    }

    struct ArbolRuta
    {
        public string rutaKit;
        public Vector3 pos;
        public float escala;

        public ArbolRuta(string rutaKit, Vector3 pos, float escala)
        {
            this.rutaKit = rutaKit;
            this.pos = pos;
            this.escala = escala;
        }
    }

    struct ConfigRuta3D
    {
        public string rutaEscena;
        public string nombreNivel;
        public string objetivo;
        public string siguienteEscena;
        public int ancho;
        public int fondo;
        public string losaCentro;
        public string losaBorde;
        public float distanciaCamara;
        public Vector3 posInicio;
        public Vector3 posSalida;
        public MuroInterior[] muros;
        public PropRuta[] props;
        public ArbolRuta[] arboles;
        public Vector3[] tuberiasVisuales;
        public GeiserRuta[] geiseres;
        public BarreraRuta[] barreras;
        public Vector3[] baterias;
    }

    static readonly ConfigRuta3D[] ConfigsRutas =
    {
        new ConfigRuta3D
        {
            rutaEscena = R + "Scenes/Niveles/LVL_05_ImpulsionLadera.unity",
            nombreNivel = "Ascenso hacia Ladera",
            objetivo = "Conduce el Rover [WASD], esquiva géiseres y barreras, recoge baterías y llega a la salida cian.",
            siguienteEscena = "LVL_06_CamaraRefugioPuente",
            ancho = 28,
            fondo = 22,
            losaCentro = "Suelos/suelo_losas_ocre",
            losaBorde = "Suelos/suelo_losas_piedra",
            distanciaCamara = 24f,
            posInicio = new Vector3(-10.0f, 0.1f, -5.8f),
            posSalida = new Vector3(10.5f, 0.02f, 6.5f),
            muros = new[]
            {
                new MuroInterior(new Vector3(-4.5f, 0f, -3.0f), 16, false),
                new MuroInterior(new Vector3(4.5f, 0f, 3.0f), 16, false),
                new MuroInterior(new Vector3(-11.5f, 0f, 0.5f), 4, true),
                new MuroInterior(new Vector3(-2.5f, 0f, 0.5f), 4, true),
                new MuroInterior(new Vector3(2.5f, 0f, -2.5f), 4, true),
                new MuroInterior(new Vector3(11.5f, 0f, 0.5f), 4, true)
            },
            props = new[]
            {
                new PropRuta("Equipos/tanque", new Vector3(-11.5f, 0f, 8.8f), Vector3.zero, Vector3.one * 1.15f, true),
                new PropRuta("Equipos/bomba_agua", new Vector3(-8.8f, 0f, 8.8f), new Vector3(0f, 90f, 0f), Vector3.one * 1.2f, true),
                new PropRuta("Mercado/puesto", new Vector3(0.0f, 0f, 9.0f), Vector3.zero, Vector3.one, true),
                new PropRuta("Equipos/tanque", new Vector3(6.8f, 0f, 8.8f), Vector3.zero, Vector3.one * 1.05f, true),
                new PropRuta("Edificios/casa_ladrillo", new Vector3(-11.6f, 0f, -9.0f), new Vector3(0f, 90f, 0f), Vector3.one * 0.85f, true),
                new PropRuta("Edificios/casa_ladrillo", new Vector3(11.6f, 0f, -9.0f), new Vector3(0f, -90f, 0f), Vector3.one * 0.85f, true),
                new PropRuta("Naturaleza/montana", new Vector3(18f, -3f, 48f), new Vector3(0f, 35f, 0f), new Vector3(6f, 4.5f, 6f), false)
            },
            arboles = new[]
            {
                new ArbolRuta("Naturaleza/arbol_molle_adulto", new Vector3(-12.4f, 0f, 2.5f), 1.1f),
                new ArbolRuta("Naturaleza/eucalipto", new Vector3(12.4f, 0f, 1.0f), 1.1f)
            },
            tuberiasVisuales = new[]
            {
                new Vector3(-6.5f, 0.05f, 9.8f),
                new Vector3(1.8f, 0.05f, 9.8f),
                new Vector3(9.2f, 0.05f, 9.8f)
            },
            geiseres = new[]
            {
                new GeiserRuta("Geiser_N5_1", new Vector3(-8.0f, 0f, 0.5f), 0.0f),
                new GeiserRuta("Geiser_N5_2", new Vector3(-6.0f, 0f, 0.5f), 1.6f),
                new GeiserRuta("Geiser_N5_3", new Vector3(1.4f, 0f, 0.5f), 0.8f),
                new GeiserRuta("Geiser_N5_4", new Vector3(3.2f, 0f, 0.5f), 2.1f),
                new GeiserRuta("Geiser_N5_5", new Vector3(-1.4f, 0f, -2.5f), 1.3f),
                new GeiserRuta("Geiser_N5_6", new Vector3(-3.2f, 0f, -2.5f), 2.6f),
                new GeiserRuta("Geiser_N5_7", new Vector3(6.0f, 0f, 0.5f), 0.4f),
                new GeiserRuta("Geiser_N5_8", new Vector3(8.0f, 0f, 0.5f), 1.9f)
            },
            barreras = new[]
            {
                new BarreraRuta("Barrera_N5_Norte", new Vector3(-4.5f, 0f, 5.4f), new Vector3(0f, 0f, 4.4f), 1.15f),
                new BarreraRuta("Barrera_N5_Sur", new Vector3(4.5f, 0f, -10.2f), new Vector3(0f, 0f, 4.4f), 1.20f)
            },
            baterias = new[]
            {
                new Vector3(-10.5f, 0.65f, 6.5f),
                new Vector3(0.0f, 0.65f, -7.8f),
                new Vector3(11.5f, 0.65f, -5.5f)
            }
        },
        new ConfigRuta3D
        {
            rutaEscena = R + "Scenes/Niveles/LVL_06_CamaraRefugioPuente.unity",
            nombreNivel = "Cruce Refugio–Puente",
            objetivo = "Cruza las barreras sincronizadas, conserva batería SCADA y entra en la salida cian hacia Nivel 7.",
            siguienteEscena = "LVL_07_AislamientoFuga",
            ancho = 32,
            fondo = 24,
            losaCentro = "Suelos/suelo_losas_azul",
            losaBorde = "Suelos/suelo_losas_beige",
            distanciaCamara = 25f,
            posInicio = new Vector3(-13.2f, 0.1f, 0.0f),
            posSalida = new Vector3(12.8f, 0.02f, 0.0f),
            muros = new[]
            {
                new MuroInterior(new Vector3(-8.0f, 0f, 8.5f), 7, false),
                new MuroInterior(new Vector3(-8.0f, 0f, -8.5f), 7, false),
                new MuroInterior(new Vector3(0.0f, 0f, 0.0f), 8, false),
                new MuroInterior(new Vector3(8.0f, 0f, 8.5f), 7, false),
                new MuroInterior(new Vector3(8.0f, 0f, -8.5f), 7, false)
            },
            props = new[]
            {
                new PropRuta("Equipos/tanque", new Vector3(-4.5f, 0f, 10.2f), Vector3.zero, Vector3.one * 1.1f, true),
                new PropRuta("Edificios/fuente", new Vector3(2.0f, 0f, -5.2f), Vector3.zero, Vector3.one, true),
                new PropRuta("Mercado/banco_piedra", new Vector3(4.4f, 0f, -5.2f), Vector3.zero, Vector3.one, true),
                new PropRuta("Edificios/casa_ladrillo", new Vector3(-13.2f, 0f, 9.4f), new Vector3(0f, 90f, 0f), Vector3.one * 0.85f, true),
                new PropRuta("Edificios/casa_ladrillo", new Vector3(-13.2f, 0f, -9.4f), new Vector3(0f, 90f, 0f), Vector3.one * 0.85f, true),
                new PropRuta("Edificios/marquesina", new Vector3(13.0f, 0f, 9.2f), new Vector3(0f, -90f, 0f), Vector3.one, true),
                new PropRuta("Equipos/lavadero", new Vector3(13.0f, 0f, -9.2f), new Vector3(0f, 180f, 0f), Vector3.one * 1.1f, true),
                new PropRuta("Puente/puente_postes_farol", new Vector3(10.5f, 0f, 4.8f), new Vector3(0f, 90f, 0f), Vector3.one, true),
                new PropRuta("Puente/puente_postes_farol", new Vector3(10.5f, 0f, -4.8f), new Vector3(0f, 90f, 0f), Vector3.one, true),
                new PropRuta("Equipos/bomba_agua", new Vector3(8.8f, 0f, 9.6f), new Vector3(0f, -90f, 0f), Vector3.one * 1.2f, true),
                new PropRuta("Naturaleza/montana", new Vector3(16f, -3f, 50f), new Vector3(0f, 25f, 0f), new Vector3(6f, 4.5f, 6f), false)
            },
            arboles = new[]
            {
                new ArbolRuta("Naturaleza/arbol_tara_paraguas", new Vector3(-14.2f, 0f, 4.8f), 1.1f),
                new ArbolRuta("Naturaleza/eucalipto", new Vector3(14.2f, 0f, -4.8f), 1.1f)
            },
            tuberiasVisuales = new[]
            {
                new Vector3(-6.0f, 0.05f, 10.6f),
                new Vector3(3.5f, 0.05f, 10.6f),
                new Vector3(-6.0f, 0.05f, -10.6f),
                new Vector3(3.5f, 0.05f, -10.6f)
            },
            geiseres = new[]
            {
                new GeiserRuta("Geiser_N6_1", new Vector3(-1.8f, 0f, 6.2f), 0.0f),
                new GeiserRuta("Geiser_N6_2", new Vector3(-1.8f, 0f, 8.8f), 1.5f),
                new GeiserRuta("Geiser_N6_3", new Vector3(-1.8f, 0f, -6.2f), 0.7f),
                new GeiserRuta("Geiser_N6_4", new Vector3(-1.8f, 0f, -8.8f), 2.2f),
                new GeiserRuta("Geiser_N6_5", new Vector3(8.0f, 0f, 2.8f), 0.5f),
                new GeiserRuta("Geiser_N6_6", new Vector3(8.0f, 0f, 0.0f), 1.7f),
                new GeiserRuta("Geiser_N6_7", new Vector3(8.0f, 0f, -2.8f), 2.9f)
            },
            barreras = new[]
            {
                new BarreraRuta("Barrera_N6_Entrada", new Vector3(-8.0f, 0f, -4.0f), new Vector3(0f, 0f, 8.0f), 1.10f),
                new BarreraRuta("Barrera_N6_Norte", new Vector3(2.0f, 0f, 4.8f), new Vector3(0f, 0f, 5.8f), 1.20f),
                new BarreraRuta("Barrera_N6_Sur", new Vector3(2.0f, 0f, -10.6f), new Vector3(0f, 0f, 5.8f), 1.20f)
            },
            baterias = new[]
            {
                new Vector3(-11.0f, 0.65f, 6.5f),
                new Vector3(-11.0f, 0.65f, -6.5f),
                new Vector3(0.0f, 0.65f, 9.2f),
                new Vector3(6.5f, 0.65f, -8.5f)
            }
        }
    };

    [MenuItem("Tools/The water is gone/Reconstruir niveles 5-9 y registrar 10 escenas")]
    public static void Reconstruir59YRegistrarInteractivo()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        EjecutarConstruccion59(registrarBuild: true);
    }

    public static void Reconstruir59YRegistrarBatch()
    {
        EjecutarConstruccion59(registrarBuild: true);
    }

    [MenuItem("Tools/The water is gone/Construir niveles 5-6 y registrar 10 escenas")]
    public static void ConstruirYRegistrarInteractivo()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        EjecutarConstruccion(registrarBuild: true);
    }

    [MenuItem("Tools/The water is gone/Construir niveles 5-6 (solo escenas)")]
    public static void ConstruirRutas56Interactivo()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        EjecutarConstruccion(registrarBuild: false);
    }

    // Punto de entrada sin dialogos para batchmode (-executeMethod ConstructorRutas3D.ConstruirYRegistrarBatch).
    public static void ConstruirYRegistrarBatch()
    {
        EjecutarConstruccion(registrarBuild: true);
    }

    static void EjecutarConstruccion59(bool registrarBuild)
    {
        ConstruirRutas56Interno();
        ConstructorRed3D.ConstruirRed3DCompletaBatch();
        if (registrarBuild)
            RegistroEscenasBuild.RegistrarDiezEscenasBatch();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[ConstructorRutas3D] LVL_05..LVL_09 reconstruidos y 10 escenas registradas.");
    }

    static void ConstruirRutas56Interno()
    {
        capaSeguro = LayerMask.NameToLayer("Seguro");
        capaPeligro = LayerMask.NameToLayer("Peligro");

        foreach (var cfg in ConfigsRutas)
            ConstruirDesdeConfig(cfg);
    }

    static void EjecutarConstruccion(bool registrarBuild)
    {
        ConstruirRutas56Interno();

        AssetDatabase.SaveAssets();
        if (registrarBuild)
            RegistroEscenasBuild.RegistrarDiezEscenasBatch();
        AssetDatabase.Refresh();
        Debug.Log("[ConstructorRutas3D] LVL_05 y LVL_06 generados correctamente.");
    }

    static void ConstruirDesdeConfig(ConfigRuta3D cfg)
    {
        var escena = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

        var raizPiso = new GameObject("Piso").transform;
        var raizEntorno = new GameObject("Entorno").transform;
        var raizTuberias = new GameObject("Tuberias").transform;
        var raizObstaculos = new GameObject("ObstaculosMoviles").transform;
        var raizBaterias = new GameObject("Baterias").transform;

        int halfW = cfg.ancho / 2;
        int halfD = cfg.fondo / 2;
        int centroW = Mathf.Max(2, halfW / 2);
        int centroD = Mathf.Max(2, halfD / 2);

        for (int x = -halfW; x < halfW; x += 2)
        {
            for (int z = -halfD; z < halfD; z += 2)
            {
                string losa = (Mathf.Abs(x) <= centroW && Mathf.Abs(z) <= centroD) ? cfg.losaCentro : cfg.losaBorde;
                Poner(losa, new Vector3(x + 1f, 0f, z + 1f), Vector3.zero, Vector3.one, raizPiso);
            }
        }

        var colPiso = new GameObject("ColliderPiso");
        colPiso.transform.SetParent(raizPiso, false);
        colPiso.layer = capaSeguro >= 0 ? capaSeguro : 0;
        var bcPiso = colPiso.AddComponent<BoxCollider>();
        bcPiso.center = new Vector3(0f, -0.25f, 0f);
        bcPiso.size = new Vector3(cfg.ancho, 0.5f, cfg.fondo);

        // Muros perimetrales
        AgregarMuro(raizEntorno, new Vector3(0f, 0f, halfD + 0.2f), new Vector3(cfg.ancho + 0.4f, 1.2f, 0.5f), horizontal: true, cfg.ancho);
        AgregarMuro(raizEntorno, new Vector3(0f, 0f, -halfD - 0.2f), new Vector3(cfg.ancho + 0.4f, 1.2f, 0.5f), horizontal: true, cfg.ancho);
        AgregarMuro(raizEntorno, new Vector3(-halfW - 0.2f, 0f, 0f), new Vector3(0.5f, 1.2f, cfg.fondo + 0.4f), horizontal: false, cfg.fondo);
        AgregarMuro(raizEntorno, new Vector3(halfW + 0.2f, 0f, 0f), new Vector3(0.5f, 1.2f, cfg.fondo + 0.4f), horizontal: false, cfg.fondo);

        // Muros guia internos (ej. trazado en S)
        foreach (var muro in cfg.muros)
        {
            Vector3 tam = muro.horizontal
                ? new Vector3(muro.largo, 1.2f, 0.5f)
                : new Vector3(0.5f, 1.2f, muro.largo);
            AgregarMuro(raizEntorno, muro.centro, tam, muro.horizontal, muro.largo);
        }

        // Edificios e infraestructura del pueblo
        foreach (var prop in cfg.props)
        {
            if (prop.conCollider)
                PonerConBoxAjustado(prop.rutaKit, prop.pos, prop.euler, prop.escala, raizEntorno, capaSeguro);
            else
                Poner(prop.rutaKit, prop.pos, prop.euler, prop.escala, raizEntorno);
        }

        // Arboles con collider angosto solo en el tronco
        foreach (var arb in cfg.arboles)
        {
            var go = Poner(arb.rutaKit, arb.pos, Vector3.zero, Vector3.one * arb.escala, raizEntorno);
            if (go != null)
            {
                var bcTronco = go.AddComponent<BoxCollider>();
                bcTronco.center = new Vector3(0f, 1.1f, 0f);
                bcTronco.size = new Vector3(0.5f, 2.2f, 0.5f);
                CapaRecursiva(go, capaSeguro);
            }
        }

        Material matTubCian = CargarMaterial("M_Tuberia_Cian");
        Material matAmbar = CargarMaterial("M_Ambar_Emisivo");
        Material matChorro = CargarMaterial("M_Chorro_Cian");
        Material matSalida = CargarMaterial("M_Salida_Lista");

        // Tuberias visuales cian al borde de la ruta
        foreach (var pTub in cfg.tuberiasVisuales)
        {
            var tubo = PonerConBoxAjustado("Tuberías/tubo_largo", pTub, new Vector3(0f, 90f, 0f), Vector3.one * 1.15f, raizTuberias, capaSeguro);
            if (tubo != null && matTubCian != null)
            {
                foreach (var r in tubo.GetComponentsInChildren<Renderer>(true))
                    r.sharedMaterial = matTubCian;
            }
        }

        // Obstaculos moviles de superficie (ChorroFugaMovil3D)
        foreach (var g in cfg.geiseres)
            CrearGeiserMovil(raizObstaculos, g.nombre, g.pos, g.desfase, matAmbar, matChorro);

        foreach (var bar in cfg.barreras)
            CrearBarreraOscilante(raizObstaculos, bar.nombre, bar.pos, bar.desplazamiento, bar.velocidad);

        // Baterias recolectables (y = 0.65f)
        var pfBat = AssetDatabase.LoadAssetAtPath<GameObject>(R + "Prefabs/Kit_Tunel/PF_Bateria.prefab");
        if (pfBat == null)
        {
            Debug.LogError("[ConstructorRutas3D] Falta prefab PF_Bateria.prefab");
        }
        else
        {
            foreach (var pos in cfg.baterias)
            {
                var b = (GameObject)PrefabUtility.InstantiatePrefab(pfBat, raizBaterias);
                b.transform.position = pos;
            }
        }

        // Zona de salida lista en cian (sin GestorRedSuperficie, RoverController completa al pisar Finish)
        var salidaGo = Poner("Juego/plataforma_diana", cfg.posSalida, Vector3.zero, Vector3.one * 1.35f, raizEntorno);
        if (salidaGo != null)
        {
            salidaGo.name = "PF_ZonaSalida";
            salidaGo.tag = "Finish";
            CapaRecursiva(salidaGo, capaSeguro);
            var bcSal = salidaGo.AddComponent<BoxCollider>();
            bcSal.isTrigger = true;
            bcSal.center = new Vector3(0f, 0.6f, 0f);
            bcSal.size = new Vector3(2.6f, 1.2f, 2.6f);

            var anillo = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            anillo.name = "IndicadorSalida";
            anillo.transform.SetParent(salidaGo.transform, false);
            anillo.transform.localPosition = new Vector3(0f, 0.25f, 0f);
            anillo.transform.localScale = new Vector3(1.8f, 0.05f, 1.8f);
            Object.DestroyImmediate(anillo.GetComponent<Collider>());
            if (matSalida != null) anillo.GetComponent<Renderer>().sharedMaterial = matSalida;
        }

        // Rover SCADA + PlayerStart
        var pfRover = AssetDatabase.LoadAssetAtPath<GameObject>(R + "Prefabs/Personajes/PF_RoverSCADA.prefab");
        GameObject rover = null;
        if (pfRover == null)
        {
            Debug.LogError("[ConstructorRutas3D] Falta prefab PF_RoverSCADA.prefab");
        }
        else
        {
            rover = (GameObject)PrefabUtility.InstantiatePrefab(pfRover);
            rover.name = "RoverSCADA";
            rover.transform.position = cfg.posInicio;
        }

        var start = new GameObject("PlayerStart");
        start.tag = "Respawn";
        start.transform.position = cfg.posInicio;

        if (rover != null)
            ConfigurarCamaraIsometrica(rover.transform, cfg.posInicio, cfg.distanciaCamara);

        // Sistemas de escena (LevelManager + HUDTunel, sin GestorRedSuperficie ni HUDRed3D)
        var sis = new GameObject("Sistemas").transform;
        var lm = new GameObject("LevelManager").AddComponent<LevelManager>();
        lm.transform.SetParent(sis, false);
        lm.nombreNivel = cfg.nombreNivel;
        lm.objetivo = cfg.objetivo;
        lm.siguienteEscena = cfg.siguienteEscena;

        var hud = new GameObject("HUDTunel").AddComponent<HUDTunel>();
        hud.transform.SetParent(sis, false);

        ConfigurarIluminacionSuperficie();
        EditorSceneManager.SaveScene(escena, cfg.rutaEscena);
    }

    static Material CargarMaterial(string nombre) =>
        AssetDatabase.LoadAssetAtPath<Material>(R + "Art/Materials/" + nombre + ".mat");

    static GameObject CargarKit(string ruta)
    {
        var go = AssetDatabase.LoadAssetAtPath<GameObject>(KIT + ruta + ".prefab");
        if (go == null) Debug.LogError("[ConstructorRutas3D] Falta prefab del kit: " + ruta);
        return go;
    }

    static GameObject Poner(string ruta, Vector3 pos, Vector3 euler, Vector3 escala, Transform padre)
    {
        var pf = CargarKit(ruta);
        if (pf == null) return null;
        var go = (GameObject)PrefabUtility.InstantiatePrefab(pf, padre);
        go.transform.SetPositionAndRotation(pos, Quaternion.Euler(euler));
        go.transform.localScale = escala;
        QuitarColliders(go);
        return go;
    }

    static GameObject PonerConBoxAjustado(string ruta, Vector3 pos, Vector3 euler, Vector3 escala, Transform padre, int capa)
    {
        var go = Poner(ruta, pos, euler, escala, padre);
        if (go == null) return null;
        AgregarBoxAjustado(go, go, capa >= 0 ? capa : capaSeguro);
        return go;
    }

    static void AgregarBoxAjustado(GameObject destinoCollider, GameObject raizMallas, int capa)
    {
        if (destinoCollider == null || raizMallas == null) return;
        if (!TryCalcularBoundsLocales(destinoCollider.transform, raizMallas, out Bounds b)) return;

        var bc = destinoCollider.AddComponent<BoxCollider>();
        bc.center = b.center;
        bc.size = new Vector3(
            Mathf.Max(0.08f, b.size.x),
            Mathf.Max(0.08f, b.size.y),
            Mathf.Max(0.08f, b.size.z));
        if (capa >= 0) CapaRecursiva(destinoCollider, capa);
    }

    static bool TryCalcularBoundsLocales(Transform espacioDestino, GameObject raizMallas, out Bounds resultado)
    {
        resultado = default;
        bool iniciado = false;
        foreach (var mf in raizMallas.GetComponentsInChildren<MeshFilter>(true))
        {
            if (mf.sharedMesh == null) continue;
            Bounds mb = mf.sharedMesh.bounds;
            Vector3 c = mb.center;
            Vector3 e = mb.extents;

            for (int sx = -1; sx <= 1; sx += 2)
            for (int sy = -1; sy <= 1; sy += 2)
            for (int sz = -1; sz <= 1; sz += 2)
            {
                Vector3 esquinaMalla = c + new Vector3(e.x * sx, e.y * sy, e.z * sz);
                Vector3 mundo = mf.transform.TransformPoint(esquinaMalla);
                Vector3 local = espacioDestino.InverseTransformPoint(mundo);
                if (!iniciado)
                {
                    resultado = new Bounds(local, Vector3.zero);
                    iniciado = true;
                }
                else
                {
                    resultado.Encapsulate(local);
                }
            }
        }
        return iniciado;
    }

    static void QuitarColliders(GameObject go)
    {
        foreach (var c in go.GetComponentsInChildren<Collider>(true))
            Object.DestroyImmediate(c, true);
    }

    static void DesactivarEstaticoRecursivo(GameObject go)
    {
        if (go == null) return;
        foreach (var t in go.GetComponentsInChildren<Transform>(true))
        {
            t.gameObject.isStatic = false;
            GameObjectUtility.SetStaticEditorFlags(t.gameObject, 0);
        }
    }

    static void CapaRecursiva(GameObject go, int capa)
    {
        if (capa < 0 || go == null) return;
        foreach (var t in go.GetComponentsInChildren<Transform>(true))
            t.gameObject.layer = capa;
    }

    static void AgregarMuro(Transform padre, Vector3 centro, Vector3 tamCollider, bool horizontal, int largo)
    {
        var colGo = new GameObject("MuroCol");
        colGo.transform.SetParent(padre, false);
        colGo.transform.position = centro + Vector3.up * (tamCollider.y * 0.5f);
        colGo.layer = capaSeguro >= 0 ? capaSeguro : 0;
        var bc = colGo.AddComponent<BoxCollider>();
        bc.size = tamCollider;

        Vector3 euler = horizontal ? Vector3.zero : new Vector3(0f, 90f, 0f);
        float inicio = -largo * 0.5f + 1f;
        for (float s = inicio; s < largo * 0.5f; s += 2f)
        {
            float clampedS = Mathf.Clamp(s, -largo * 0.5f + 1f, largo * 0.5f - 1f);
            Vector3 pos = horizontal ? new Vector3(centro.x + clampedS, 0f, centro.z) : new Vector3(centro.x, 0f, centro.z + clampedS);
            Poner("Muros/muro_bajo", pos, euler, Vector3.one, padre);
        }
    }

    static void CrearGeiserMovil(Transform padre, string nombre, Vector3 pos, float desfase, Material matAmbar, Material matChorro)
    {
        var raiz = new GameObject(nombre);
        raiz.transform.SetParent(padre, false);
        raiz.transform.position = pos;

        Poner("Obra/rejilla_suelo", pos, Vector3.zero, Vector3.one * 1.1f, raiz.transform);

        var chorro = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        chorro.name = "Chorro";
        chorro.transform.SetParent(raiz.transform, false);
        chorro.transform.localPosition = new Vector3(0f, 1.1f, 0f);
        chorro.transform.localScale = new Vector3(0.7f, 1.1f, 0.7f);
        Object.DestroyImmediate(chorro.GetComponent<Collider>());

        var rb = raiz.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        var cap = raiz.AddComponent<CapsuleCollider>();
        cap.direction = 1;
        cap.radius = 0.35f;
        cap.height = 2.2f;
        cap.center = new Vector3(0f, 1.1f, 0f);
        cap.enabled = false;

        var cf = raiz.AddComponent<ChorroFugaMovil3D>();
        cf.modo = ModoObstaculoSuperficie.PulsoGeiser;
        cf.desfaseInicial = desfase;
        cf.radioChorro = 0.35f;
        cf.alturaMaximaChorro = 2.2f;
        cf.visualChorro = chorro.transform;
        cf.rendererChorro = chorro.GetComponent<Renderer>();
        cf.matPreAvisoAmbar = matAmbar;
        cf.matChorroCian = matChorro;
        DesactivarEstaticoRecursivo(raiz);
        CapaRecursiva(raiz, capaPeligro);
    }

    static void CrearBarreraOscilante(Transform padre, string nombre, Vector3 pos, Vector3 desplazamiento, float velocidad)
    {
        var raiz = new GameObject(nombre);
        raiz.transform.SetParent(padre, false);
        raiz.transform.position = pos;

        var barrera = Poner("Obra/barrera", pos, Vector3.zero, Vector3.one * 1.1f, raiz.transform);

        var rb = raiz.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        AgregarBoxAjustado(raiz, barrera != null ? barrera : raiz, capaPeligro);

        var cf = raiz.AddComponent<ChorroFugaMovil3D>();
        cf.modo = ModoObstaculoSuperficie.BarreraOscilante;
        cf.desplazamiento = desplazamiento;
        cf.velocidad = velocidad;
        DesactivarEstaticoRecursivo(raiz);
        CapaRecursiva(raiz, capaPeligro);
    }

    static void ConfigurarCamaraIsometrica(Transform seguirA, Vector3 inicioRover, float distancia)
    {
        var cams = new GameObject("Camaras").transform;
        var main = Camera.main;
        main.transform.SetParent(cams, true);
        main.transform.SetPositionAndRotation(inicioRover + new Vector3(-11f, 16f, -15f), Quaternion.Euler(42f, 35f, 0f));
        main.fieldOfView = 28f;
        main.farClipPlane = 200f;
        main.clearFlags = CameraClearFlags.Skybox;
        if (main.GetComponent<CinemachineBrain>() == null) main.gameObject.AddComponent<CinemachineBrain>();

        var cmGo = new GameObject("CM_Isometrica");
        cmGo.transform.SetParent(cams, false);
        cmGo.transform.SetPositionAndRotation(main.transform.position, Quaternion.Euler(42f, 35f, 0f));
        var cm = cmGo.AddComponent<CinemachineCamera>();
        cm.Follow = seguirA;
        var lens = cm.Lens;
        lens.FieldOfView = 28f;
        lens.NearClipPlane = 0.3f;
        lens.FarClipPlane = 200f;
        cm.Lens = lens;

        var pc = cmGo.AddComponent<CinemachinePositionComposer>();
        pc.CameraDistance = distancia;
        pc.Damping = new Vector3(0.45f, 0.45f, 0.45f);
        cmGo.AddComponent<CinemachineImpulseListener>();
    }

    static void ConfigurarIluminacionSuperficie()
    {
        var sky = CargarMaterial("M_Skybox_Superficie_Amanecer");
        if (sky != null) RenderSettings.skybox = sky;

        var sol = Object.FindAnyObjectByType<Light>();
        if (sol != null && sol.type == LightType.Directional)
        {
            sol.name = "Luz_Sol_Andino";
            sol.transform.rotation = Quaternion.Euler(46f, -32f, 0f);
            sol.color = new Color(1f, 0.93f, 0.84f);
            sol.intensity = 1.35f;
            sol.shadows = LightShadows.Soft;
            sol.shadowStrength = 0.55f;
        }

        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.56f, 0.64f, 0.74f);
        RenderSettings.ambientEquatorColor = new Color(0.45f, 0.42f, 0.39f);
        RenderSettings.ambientGroundColor = new Color(0.22f, 0.20f, 0.19f);
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogColor = new Color(0.62f, 0.67f, 0.72f);
        RenderSettings.fogStartDistance = 42f;
        RenderSettings.fogEndDistance = 125f;

        var perfil = AssetDatabase.LoadAssetAtPath<VolumeProfile>(R + "Settings/Volumes/Settings_Volumen_Tunel.asset");
        if (perfil != null)
        {
            var vol = new GameObject("Volumen_Global").AddComponent<Volume>();
            vol.isGlobal = true;
            vol.sharedProfile = perfil;
        }
    }
}
