using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using Scene = UnityEngine.SceneManagement.Scene;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

// Monta la primera versión de los niveles 3 y 4. Después se editan a mano: las piezas son
// prefabs (Prefabs/Kit_Superficie) que ya traen su collider. Volver a construir pide permiso.
public static partial class ConstructorPueblo
{
    const string KIT = "Assets/Prefabs/Kit_Pueblo/";
    const string PIEZAS = "Assets/Prefabs/Kit_Superficie/";
    const string RES = "Assets/Resources/Pueblo/";
    const string MAT = "Assets/Art/Materials/Pueblo/";
    const string MALLAS = "Assets/Art/Models/Pueblo/";
    const string VOL = "Assets/Settings/Volumes/";

    static Transform gGest, gCam, gLuz, gJug, gGeo, gRed, gInt, gPel, gCtrl, gOpc, gDeco, gFondo, gLim;
    static System.Random rnd;

    [MenuItem("Tools/The water is gone/Reconstruir nivel 3 (borra cambios a mano)")]
    static void MenuN3() { if (Confirmar("LVL_03_PatioCentral")) N3(); }
    [MenuItem("Tools/The water is gone/Reconstruir nivel 4 (borra cambios a mano)")]
    static void MenuN4() { if (Confirmar("LVL_04_CalleFuga")) N4(); }

    static bool Confirmar(string esc)
    {
        return EditorUtility.DisplayDialog("Reconstruir " + esc, "Se perderán los cambios hechos a mano en esa escena.", "Reconstruir", "Cancelar")
            && EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo();
    }

    // ------------------------------------------------------------------ utilidades
    static void Carpeta(string ruta)
    {
        ruta = ruta.TrimEnd('/');
        if (AssetDatabase.IsValidFolder(ruta)) return;
        string padre = Path.GetDirectoryName(ruta).Replace('\\', '/');
        Carpeta(padre);
        AssetDatabase.CreateFolder(padre, Path.GetFileName(ruta));
    }

    static Color Hex(string h) { ColorUtility.TryParseHtmlString(h, out var c); return c; }
    static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
    static float R(float a, float b) => a + (float)rnd.NextDouble() * (b - a);

    static Transform Grupo(string n) => new GameObject("--- " + n).transform;

    static void Jerarquia()
    {
        gGest = Grupo("GESTION"); gCam = Grupo("CAMARA"); gLuz = Grupo("ILUMINACION"); gJug = Grupo("JUGADOR"); gGeo = Grupo("GEOMETRIA");
        gRed = Grupo("RED_AGUA"); gInt = Grupo("INTERACTUABLES"); gPel = Grupo("PELIGROS"); gCtrl = Grupo("PUNTOS_CONTROL"); gOpc = Grupo("OPCIONALES");
        gDeco = Grupo("DECORACION"); gFondo = Grupo("FONDO"); gLim = Grupo("LIMITES");
    }

    static Material Material(string ruta, string shader, System.Action<Material> cfg)
    {
        Carpeta(Path.GetDirectoryName(ruta).Replace('\\', '/'));
        var m = AssetDatabase.LoadAssetAtPath<Material>(ruta);
        var sh = Shader.Find(shader);
        if (m == null) { m = new Material(sh); AssetDatabase.CreateAsset(m, ruta); }
        m.shader = sh;
        cfg(m);
        EditorUtility.SetDirty(m);
        return m;
    }

    static Material Lit(string n, Color c, float suave = 0.1f, Color? emis = null)
    {
        return Material(MAT + n + ".mat", "Universal Render Pipeline/Lit", m =>
        {
            m.SetColor("_BaseColor", c);
            m.SetFloat("_Smoothness", suave);
            m.SetFloat("_Cull", 0f);
            m.doubleSidedGI = true;
            if (emis.HasValue) { m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", emis.Value); m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive; }
        });
    }

    static Mesh Guardar(Mesh m, string n)
    {
        Carpeta(MALLAS);
        string p = MALLAS + n + ".asset";
        var v = AssetDatabase.LoadAssetAtPath<Mesh>(p);
        m.name = n;
        if (v != null) { EditorUtility.CopySerialized(m, v); EditorUtility.SetDirty(v); return v; }
        AssetDatabase.CreateAsset(m, p);
        return m;
    }

    static Material mTubo, mAgua, mMojado, mHaz, mArco, mVolante, mSalida, mVolcan, mSeco;

    static void Materiales()
    {
        Material(RES + "M_Gota.mat", "TWG/Particula", m => { m.SetColor("_Color", new Color(1, 1, 1, 1)); m.SetFloat("_Duro", 0.35f); m.SetFloat("_Dst", 10); m.SetFloat("_Iluminada", 0.75f); });
        Material(RES + "M_Niebla.mat", "TWG/Particula", m => { m.SetColor("_Color", new Color(1, 1, 1, 1)); m.SetFloat("_Duro", 0f); m.SetFloat("_Dst", 10); m.SetFloat("_Iluminada", 0.8f); });
        Material(RES + "M_Mota.mat", "TWG/Particula", m => { m.SetColor("_Color", new Color(1.6f, 1.4f, 1.1f, 1)); m.SetFloat("_Duro", 0.1f); m.SetFloat("_Dst", 1); m.SetFloat("_Iluminada", 0); });
        mTubo = Material(RES + "M_TuboAgua.mat", "TWG/TuboAgua", m => { });
        mHaz = Material(RES + "M_HazSol.mat", "TWG/HazLuz", m => { m.SetColor("_Color", new Color(1f, 0.80f, 0.52f)); m.SetFloat("_Fuerza", 0.5f); });
        mArco = Material(RES + "M_Arcoiris.mat", "TWG/Arcoiris", m => m.SetFloat("_Fuerza", 0.2f));
        mAgua = Material(MAT + "M_AguaCalle.mat", "TWG/Agua", m => { });
        mMojado = Material(MAT + "M_SueloMojado.mat", "Universal Render Pipeline/Lit", m =>
        {
            m.SetFloat("_Surface", 1); m.SetFloat("_Blend", 0); m.SetFloat("_SrcBlend", 5); m.SetFloat("_DstBlend", 10); m.SetFloat("_ZWrite", 0);
            m.SetFloat("_SrcBlendAlpha", 1); m.SetFloat("_DstBlendAlpha", 10);
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); m.renderQueue = 2980; m.SetOverrideTag("RenderType", "Transparent");
            m.SetColor("_BaseColor", new Color(0.10f, 0.12f, 0.15f, 0.38f)); m.SetFloat("_Smoothness", 0.93f); m.SetFloat("_Metallic", 0f);
        });
        mVolante = Lit("M_VolanteAmbar", Hex("#F5A10F"), 0.35f, Hex("#F58A0F") * 0.45f);
        mSalida = Lit("M_SalidaAmbar", Hex("#FDB933"), 0.3f, Hex("#FDB933") * 2.2f);
        mSeco = Lit("M_MetalSeco", Hex("#6E7478"), 0.3f);
        mVolcan = Material(MAT + "M_Volcan.mat", "TWG/Lejano", m => { m.SetFloat("_AltoBruma", 16); m.SetFloat("_Fuerza", 0.10f); });
    }

    // ------------------------------------------------------------------ piezas (prefab con su collider)
    static readonly HashSet<string> SIN = new HashSet<string> { "hierba", "matojo", "ventana", "cumbrera", "viga", "puerta_madera", "puerta_verde", "tejado_chapa", "tejado_tejas", "tablet", "abrazadera", "arbol", "eucalipto", "tubo_corto", "tubo_largo", "acople", "codo_45", "codo_90", "te", "tapa", "y", "curva_u", "caja_herramientas", "rejilla_suelo", "meseta", "montana" };
    static readonly HashSet<string> CAJA = new HashSet<string> { "plataforma_media", "plataforma_1n", "plataforma_1n_1x2", "plataforma_2n", "suelo_losas_azul", "suelo_losas_beige", "suelo_losas_ocre", "suelo_losas_piedra", "muro_piedra", "muro_ladrillo", "muro_ventana", "muro_puerta", "muro_bajo", "muro_panel_azul", "pilar", "columna_ladrillo", "banco_madera", "banco_piedra", "caja_vacia", "caja_verduras", "palet", "barrera", "consola", "porton", "tanque", "bidon_oxidado", "puerta", "puente_postes_farol" };

    static GameObject Prefab(string ruta, bool col)
    {
        string n = Path.GetFileName(ruta);
        bool conCol = col && !SIN.Contains(n);
        string p = PIEZAS + "PF_" + n + (conCol || SIN.Contains(n) ? "" : "_SinColision") + ".prefab";
        var e = AssetDatabase.LoadAssetAtPath<GameObject>(p);
        if (e != null) return e;
        var kit = AssetDatabase.LoadAssetAtPath<GameObject>(KIT + ruta + ".prefab");
        if (kit == null) { Debug.LogError("Falta " + ruta); return null; }
        Carpeta(PIEZAS);
        var inst = (GameObject)PrefabUtility.InstantiatePrefab(kit);
        bool arbol = n.StartsWith("arbol_");
        if (!arbol || !conCol) foreach (var c in inst.GetComponentsInChildren<Collider>(true)) Object.DestroyImmediate(c);
        if (conCol && !arbol)
        {
            var b = inst.GetComponent<MeshFilter>().sharedMesh.bounds;
            if (n == "muro_arco" || n == "marco_piedra")
            {
                float w = b.size.x * 0.5f, hueco = n == "muro_arco" ? 0.62f : 0.5f, alto = 2.3f;
                void Caja(Vector3 c, Vector3 s) { var bc = inst.AddComponent<BoxCollider>(); bc.center = c; bc.size = s; }
                Caja(V(-(w + hueco) / 2, b.size.y / 2, 0), V(w - hueco, b.size.y, b.size.z));
                Caja(V((w + hueco) / 2, b.size.y / 2, 0), V(w - hueco, b.size.y, b.size.z));
                Caja(V(0, (alto + b.size.y) / 2, 0), V(hueco * 2, b.size.y - alto, b.size.z));
            }
            else if (n == "puesto") { var bc = inst.AddComponent<BoxCollider>(); bc.center = V(0, 0.5f, 0); bc.size = V(b.size.x, 1, b.size.z * 0.8f); }
            else if (CAJA.Contains(n)) { var bc = inst.AddComponent<BoxCollider>(); bc.center = b.center; bc.size = b.size; }
            else { var mc = inst.AddComponent<MeshCollider>(); mc.sharedMesh = inst.GetComponent<MeshFilter>().sharedMesh; mc.convex = true; }
        }
        Retocar(inst, n);
        var pf = PrefabUtility.SaveAsPrefabAsset(inst, p);
        Object.DestroyImmediate(inst);
        return pf;
    }

    // Piedra con más cuerpo: el kit es casi blanco y al sol se quema.
    static void Retocar(GameObject inst, string n)
    {
        var r = inst.GetComponent<MeshRenderer>();
        var ms = r.sharedMaterials;
        for (int i = 0; i < ms.Length; i++)
        {
            if (ms[i] == null) continue;
            string k = ms[i].name;
            bool piso = n.StartsWith("suelo_losas");
            if (piso) ms[i] = k == "piedra_ocre" ? Lit("M_LosaOcre", Hex("#A98A68"), 0.28f) : k == "piedra_remate" ? Lit("M_LosaBeige", Hex("#A3968A"), 0.28f) : Lit("M_LosaPiedra", Hex("#938A86"), 0.3f);
            else if (k == "piedra_arena") ms[i] = Lit("M_Sillar", Hex("#C9AE92"), 0.08f);
            else if (k == "piedra_remate") ms[i] = Lit("M_SillarRemate", Hex("#B59F8A"), 0.08f);
            else if (k == "zocalo") ms[i] = n.Contains("ladrillo") || n == "muro_ventana" ? Lit("M_ZocaloLadrillo", Hex("#94503A"), 0.08f) : Lit("M_ZocaloSillar", Hex("#A48E78"), 0.08f);
            else if (k == "ladrillo") ms[i] = Lit("M_Ladrillo", Hex("#B8553A"), 0.06f);
        }
        r.sharedMaterials = ms;
    }

    static GameObject P(string ruta, Vector3 pos, float rotY = 0, float esc = 1, Transform padre = null, bool col = true) =>
        PE(ruta, pos, V(0, rotY, 0), Vector3.one * esc, padre, col);

    static GameObject PE(string ruta, Vector3 pos, Vector3 euler, Vector3 esc, Transform padre = null, bool col = true)
    {
        var pf = Prefab(ruta, col);
        if (pf == null) return null;
        var go = (GameObject)PrefabUtility.InstantiatePrefab(pf, padre != null ? padre : gGeo);
        go.transform.SetPositionAndRotation(pos, Quaternion.Euler(euler));
        go.transform.localScale = esc;
        return go;
    }

    static void Suelo(Vector3 pos, Vector3 euler, Vector3 esc)
    {
        double r = rnd.NextDouble();
        PE("Suelos/" + (r < 0.62 ? "suelo_losas_piedra" : r < 0.85 ? "suelo_losas_beige" : "suelo_losas_ocre"), pos, euler, esc, gGeo);
    }

    // ------------------------------------------------------------------ mallas propias
    static GameObject Malla(string n, Mesh m, Material mat, Transform padre, Vector3 pos, bool sombra = true)
    {
        var go = new GameObject(n, typeof(MeshFilter), typeof(MeshRenderer));
        go.transform.SetParent(padre, false);
        go.transform.position = pos;
        go.GetComponent<MeshFilter>().sharedMesh = m;
        var r = go.GetComponent<MeshRenderer>();
        r.sharedMaterial = mat;
        r.shadowCastingMode = sombra ? ShadowCastingMode.On : ShadowCastingMode.Off;
        return go;
    }

    static Mesh MallaVolante()
    {
        var v = new List<Vector3>(); var t = new List<int>();
        void Barra(Vector3 a, Vector3 b, float g)
        {
            Vector3 d = (b - a).normalized, s = Vector3.Cross(d, Vector3.forward).normalized * g, f = Vector3.forward * g;
            int o = v.Count;
            foreach (var e in new[] { a, b }) { v.Add(e + s + f); v.Add(e - s + f); v.Add(e - s - f); v.Add(e + s - f); }
            for (int k = 0; k < 4; k++) { int q = (k + 1) % 4; t.AddRange(new[] { o + k, o + q, o + 4 + k, o + q, o + 4 + q, o + 4 + k }); }
        }
        const int N = 20;
        for (int i = 0; i < N; i++)
        {
            float a = i * Mathf.PI * 2 / N, b = (i + 1) * Mathf.PI * 2 / N;
            Barra(V(Mathf.Cos(a), Mathf.Sin(a), 0) * 0.3f, V(Mathf.Cos(b), Mathf.Sin(b), 0) * 0.3f, 0.035f);
        }
        for (int i = 0; i < 5; i++) { float a = i * Mathf.PI * 2 / 5; Barra(Vector3.zero, V(Mathf.Cos(a), Mathf.Sin(a), 0) * 0.3f, 0.025f); }
        Barra(V(-0.07f, 0, 0), V(0.07f, 0, 0), 0.07f);
        return Plana(v, t, "Volante");
    }

    static Mesh Plana(List<Vector3> v, List<int> t, string n)
    {
        var vv = new Vector3[t.Count]; var tt = new int[t.Count];
        for (int i = 0; i < t.Count; i++) { vv[i] = v[t[i]]; tt[i] = i; }
        var m = new Mesh { indexFormat = IndexFormat.UInt32, vertices = vv, triangles = tt };
        m.RecalculateNormals(); m.RecalculateBounds();
        return Guardar(m, n);
    }

    static Mesh MallaVolcan()
    {
        const int S = 40, A = 14;
        var r = new System.Random(5);
        var p = new Vector3[A + 1, S]; var alt = new float[A + 1];
        for (int a = 0; a <= A; a++)
        {
            float k = a / (float)A, rad = Mathf.Lerp(1f, 0.075f, Mathf.Pow(k, 0.62f));
            for (int s = 0; s < S; s++)
            {
                float ang = s * Mathf.PI * 2 / S, ruido = (float)r.NextDouble() - 0.5f;
                float surco = Mathf.Sin(ang * 9f) * 0.035f + Mathf.Sin(ang * 17f + 1f) * 0.02f;
                float rr = rad * (1 + surco + ruido * 0.05f);
                float y = k * (1 + (a == A ? Mathf.Sin(ang * 3) * 0.02f : ruido * 0.02f));
                p[a, s] = V(Mathf.Cos(ang) * rr, y, Mathf.Sin(ang) * rr);
            }
        }
        var v = new List<Vector3>(); var c = new List<Color>(); var t = new List<int>();
        void Tri(Vector3 q, Vector3 w, Vector3 e)
        {
            float y = (q.y + w.y + e.y) / 3f, x = Mathf.Atan2(q.z, q.x);
            float nieve = 0.80f + Mathf.Sin(x * 9f) * 0.06f + Mathf.Sin(x * 23f) * 0.04f;
            Color col = y > nieve ? Hex("#F4F3F7") : Color.Lerp(Hex("#8A6F78"), Hex("#6E6F99"), Mathf.Clamp01(y * 1.6f)) * (0.92f + (float)r.NextDouble() * 0.14f);
            col.a = 1;
            foreach (var z in new[] { q, w, e }) { t.Add(v.Count); v.Add(z); c.Add(col); }
        }
        for (int a = 0; a < A; a++) for (int s = 0; s < S; s++)
            { int q = (s + 1) % S; Tri(p[a, s], p[a + 1, s], p[a, q]); Tri(p[a, q], p[a + 1, s], p[a + 1, q]); }
        for (int s = 0; s < S; s++) Tri(p[A, s], V(0, 0.965f, 0), p[A, (s + 1) % S]);
        var m = new Mesh { vertices = v.ToArray(), colors = c.ToArray(), triangles = t.ToArray() };
        m.RecalculateNormals(); m.RecalculateBounds();
        return Guardar(m, "Volcan");
    }

    static Mesh MallaHaz()
    {
        var v = new List<Vector3>(); var uv = new List<Vector2>(); var t = new List<int>();
        for (int k = 0; k < 3; k++)
        {
            Vector3 l = Quaternion.Euler(0, 0, k * 60) * Vector3.right * 0.5f;
            int o = v.Count;
            v.Add(-l); v.Add(l); v.Add(-l * 1.25f + Vector3.forward); v.Add(l * 1.25f + Vector3.forward);
            uv.Add(V(0, 0, 0)); uv.Add(V(1, 0, 0)); uv.Add(V(0, 1, 0)); uv.Add(V(1, 1, 0));
            t.AddRange(new[] { o, o + 2, o + 1, o + 1, o + 2, o + 3 });
        }
        var m = new Mesh { vertices = v.ToArray(), uv = uv.ToArray(), triangles = t.ToArray() };
        m.RecalculateNormals(); m.RecalculateBounds();
        return Guardar(m, "HazSol");
    }

    static Mesh MallaArco()
    {
        var m = new Mesh { vertices = new[] { V(-1, 0, 0), V(1, 0, 0), V(-1, 1, 0), V(1, 1, 0) }, uv = new[] { new Vector2(0, 0), new Vector2(1, 0), new Vector2(0, 1), new Vector2(1, 1) }, triangles = new[] { 0, 2, 1, 1, 2, 3 } };
        m.RecalculateNormals(); m.RecalculateBounds();
        return Guardar(m, "Arcoiris");
    }

    static readonly List<Renderer> haces = new List<Renderer>();
    static void Haz(Vector3 desde, Vector3 dir, float ancho, float largo)
    {
        var go = Malla("HazSol", MallaHaz(), mHaz, gLuz, desde, false);
        go.transform.rotation = Quaternion.LookRotation(dir);
        go.transform.localScale = V(ancho, ancho, largo);
        haces.Add(go.GetComponent<Renderer>());
    }

    // Banderines de papel entre dos puntos.
    static int nBand;
    static void Banderines(Vector3 a, Vector3 b, float cae)
    {
        string[] cols = { "#C98A3C", "#B5553A", "#E8DCC4", "#7A8C5A", "#A8567A" };
        int n = Mathf.RoundToInt(Vector3.Distance(a, b) / 0.45f);
        Vector3 lado = Vector3.ProjectOnPlane(b - a, Vector3.up).normalized * 0.17f;
        for (int c = 0; c < cols.Length; c++)
        {
            var v = new List<Vector3>(); var t = new List<int>();
            for (int i = 0; i < n; i++)
            {
                if (i % cols.Length != c) continue;
                float k = (i + 0.5f) / n;
                Vector3 p = Vector3.Lerp(a, b, k) + Vector3.down * cae * 4 * k * (1 - k);
                int o = v.Count;
                v.Add(p - lado); v.Add(p + lado); v.Add(p + Vector3.down * 0.36f + Vector3.Cross(lado, Vector3.up).normalized * R(-0.12f, 0.12f));
                t.AddRange(new[] { o, o + 1, o + 2 });
            }
            var m = new Mesh { vertices = v.ToArray(), triangles = t.ToArray() };
            m.RecalculateNormals(); m.RecalculateBounds();
            Malla("Banderines", Guardar(m, "Banderines_" + esc + "_" + nBand + "_" + c), Lit("M_Papel" + c, Hex(cols[c])), gDeco, Vector3.zero);
        }
        nBand++;
    }
    static string esc;

    static void Cartel(string txt, Vector3 pos, float rotY, Color tinta, float giro = 0)
    {
        var go = new GameObject("Placa_" + txt, typeof(Canvas));
        go.transform.SetParent(gDeco, false);
        go.transform.SetPositionAndRotation(pos, Quaternion.Euler(0, rotY, giro));
        var c = go.GetComponent<Canvas>();
        c.renderMode = RenderMode.WorldSpace;
        var rt = (RectTransform)go.transform;
        rt.sizeDelta = new Vector2(320, 80);
        rt.localScale = Vector3.one * 0.005f;
        var f = new GameObject("Fondo", typeof(RectTransform), typeof(Image));
        f.transform.SetParent(go.transform, false);
        f.GetComponent<Image>().color = Hex("#3E4A50");
        var frt = (RectTransform)f.transform;
        frt.anchorMin = Vector2.zero; frt.anchorMax = Vector2.one; frt.offsetMin = frt.offsetMax = Vector2.zero;
        var tx = new GameObject("Texto", typeof(RectTransform), typeof(Text)).GetComponent<Text>();
        tx.transform.SetParent(go.transform, false);
        tx.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        tx.text = txt; tx.fontSize = 52; tx.resizeTextForBestFit = true; tx.resizeTextMinSize = 10; tx.resizeTextMaxSize = 52; tx.horizontalOverflow = HorizontalWrapMode.Wrap; tx.fontStyle = FontStyle.Bold; tx.color = tinta; tx.alignment = TextAnchor.MiddleCenter;
        var r = tx.rectTransform; r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = r.offsetMax = Vector2.zero;
    }

    // ------------------------------------------------------------------ piezas de juego
    static TramoAgua Tramo(string n, params Vector3[] pts)
    {
        var go = new GameObject(n, typeof(MeshFilter), typeof(MeshRenderer));
        go.transform.SetParent(gRed, false);
        go.GetComponent<MeshRenderer>().sharedMaterial = mTubo;
        var t = go.AddComponent<TramoAgua>();
        t.puntos = new List<Vector3>(pts);
        t.Construir();
        return t;
    }

    static Transform Volante(Transform padre, Vector3 local, float rotY, float escala = 1)
    {
        var go = Malla("Volante", MallaVolante(), mVolante, padre, Vector3.zero);
        go.transform.localPosition = local;
        go.transform.localRotation = Quaternion.Euler(0, rotY, 0);
        go.transform.localScale = Vector3.one * escala;
        return go.transform;
    }

    static Light LuzAmbar(Transform padre, Vector3 local, float rango = 4f, float inten = 5f)
    {
        return EfectosAgua.Luz(padre, local, Hex("#FFB347"), rango, inten);
    }

    static T Inter<T>(string n, Vector3 pos, float rotY, string aviso) where T : Interactuable
    {
        var go = new GameObject(n);
        go.transform.SetParent(gInt, false);
        go.transform.SetPositionAndRotation(pos, Quaternion.Euler(0, rotY, 0));
        var t = go.AddComponent<T>();
        t.textoAviso = aviso;
        return t;
    }

    static GameObject PfIllari()
    {
        const string p = "Assets/Prefabs/Personajes/PF_Illari.prefab";
        var go = new GameObject("PF_Illari") { tag = "Player", layer = LayerMask.NameToLayer("Jugador") };
        var cc = go.AddComponent<CharacterController>();
        cc.height = 1f; cc.radius = 0.28f; cc.center = V(0, 0.53f, 0); cc.stepOffset = 0.3f; cc.slopeLimit = 48f; cc.skinWidth = 0.03f;
        var vis = new GameObject("Visual").transform;
        vis.SetParent(go.transform, false);
        var mod = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Models/Vizcacha/SK_Vizcacha.fbx"), vis);
        var an = mod.GetComponent<Animator>();
        if (an == null) an = mod.AddComponent<Animator>();
        an.runtimeAnimatorController = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>("Assets/Models/Vizcacha/AC_Vizcacha.controller");
        an.applyRootMotion = false;
        var il = go.AddComponent<IllariController>();
        il.animator = an; il.visual = vis;
        il.polvo = EfectosAgua.Polvo(go.transform);
        go.AddComponent<InteractorIllari>();
        foreach (var t in go.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = go.layer;
        var pf = PrefabUtility.SaveAsPrefabAsset(go, p);
        Object.DestroyImmediate(go);
        return pf;
    }

    static IllariController Jugador(Vector3 pos, float rotY, float gasto, float camPitch = 10)
    {
        var go = (GameObject)PrefabUtility.InstantiatePrefab(PfIllari(), gJug);
        go.name = "Illari";
        go.transform.SetPositionAndRotation(pos, Quaternion.Euler(0, rotY, 0));
        var il = go.GetComponent<IllariController>();
        il.gastoPorSegundo = gasto;
        var ps = new GameObject("PlayerStart").transform;
        ps.SetParent(gJug, false);
        ps.SetPositionAndRotation(pos, Quaternion.Euler(0, rotY, 0));

        var cg = new GameObject("Main Camera") { tag = "MainCamera" };
        cg.transform.SetParent(gCam, false);
        cg.transform.position = pos - Quaternion.Euler(0, rotY, 0) * V(0, -1.6f, 3.8f);
        cg.transform.rotation = Quaternion.Euler(camPitch, rotY, 0);
        var cam = cg.AddComponent<Camera>();
        cam.fieldOfView = 52; cam.nearClipPlane = 0.08f; cam.farClipPlane = 600;
        var ucd = cg.AddComponent<UniversalAdditionalCameraData>();
        ucd.renderPostProcessing = true;
        ucd.antialiasing = AntialiasingMode.SubpixelMorphologicalAntiAliasing;
        cg.AddComponent<AudioListener>();
        var ci = cg.AddComponent<CamaraIllari>();
        ci.objetivo = go.transform; ci.inclinacionInicial = camPitch;
        ci.capas = ~LayerMask.GetMask("Jugador", "Recolectable", "Interactuable", "Ignore Raycast", "TransparentFX", "Water", "UI");
        il.camara = cg.transform;
        return il;
    }

    static void Gestion(string nombre, string objetivo)
    {
        var lg = new GameObject("LevelManager"); lg.transform.SetParent(gGest, false);
        var lm = lg.AddComponent<LevelManager>();
        lm.nombreNivel = nombre; lm.objetivo = objetivo; lm.textoSinEnergia = "Se apagó el equipo";
        var h = new GameObject("HUD"); h.transform.SetParent(gGest, false); h.AddComponent<HUDPueblo>();
    }

    static ZonaSalida Salida(Vector3 pos)
    {
        var go = new GameObject("ZonaSalida"); go.transform.SetParent(gLim, false); go.transform.position = pos;
        var z = go.AddComponent<ZonaSalida>();
        var vis = new GameObject("Visual").transform; vis.SetParent(go.transform, false);
        var d = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        Object.DestroyImmediate(d.GetComponent<Collider>());
        d.transform.SetParent(vis, false); d.transform.localScale = V(2.2f, 0.02f, 2.2f); d.transform.localPosition = V(0, 0.03f, 0);
        d.GetComponent<Renderer>().sharedMaterial = mSalida;
        var hz = Malla("Haz", MallaHaz(), mHaz, vis, Vector3.zero, false);
        hz.transform.localPosition = Vector3.zero; hz.transform.localRotation = Quaternion.Euler(-90, 0, 0); hz.transform.localScale = V(2.2f, 2.2f, 5f);
        EfectosAgua.Motas(vis, V(2, 3, 2), 14, new Color(1, 0.8f, 0.4f, 0.9f)).transform.localPosition = V(0, 1.4f, 0);
        z.visual = vis.gameObject;
        z.luz = LuzAmbar(go.transform, V(0, 1.2f, 0), 7, 6);
        return z;
    }

    static void Control(Vector3 pos)
    {
        var go = new GameObject("PuntoControl"); go.transform.SetParent(gCtrl, false); go.transform.position = pos;
        var pc = go.AddComponent<PuntoControl>();
        var d = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        Object.DestroyImmediate(d.GetComponent<Collider>());
        d.transform.SetParent(go.transform, false); d.transform.localScale = V(0.9f, 0.015f, 0.9f); d.transform.localPosition = V(0, 0.02f, 0);
        d.GetComponent<Renderer>().sharedMaterial = mVolante;
        pc.disco = d.GetComponent<Renderer>();
        pc.luz = LuzAmbar(go.transform, V(0, 0.6f, 0), 3.5f, 0);
    }

    static void Bateria(Vector3 pos)
    {
        var pf = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Kit_Tunel/PF_Bateria.prefab");
        var go = (GameObject)PrefabUtility.InstantiatePrefab(pf, gOpc);
        go.transform.position = pos;
        go.GetComponent<Bateria>().energia = 2f;
    }

    static void Pagina(Vector3 pos, string titulo, string texto)
    {
        var m = Malla("Pagina", MallaArco(), Lit("M_Pagina", Hex("#F2E4C2"), 0.1f, Hex("#F2E4C2") * 0.5f), gOpc, pos);
        m.transform.localScale = V(0.16f, 0.42f, 1);
        var p = m.AddComponent<PaginaBitacora>();
        p.titulo = titulo; p.texto = texto;
        LuzAmbar(m.transform, Vector3.zero, 2.5f, 2f);
    }

    // ------------------------------------------------------------------ luz
    struct Ajuste { public string sol, cielo, horizonte, suelo, niebla; public float inten, rotX, rotY, sombra, n0, n1; }

    static Volume Vol(string n, float prioridad, float peso, System.Action<VolumeProfile> cfg)
    {
        Carpeta(VOL);
        string p = VOL + n + ".asset";
        var perfil = AssetDatabase.LoadAssetAtPath<VolumeProfile>(p);
        if (perfil == null) { perfil = ScriptableObject.CreateInstance<VolumeProfile>(); AssetDatabase.CreateAsset(perfil, p); }
        for (int i = perfil.components.Count - 1; i >= 0; i--) { var c = perfil.components[i]; perfil.components.RemoveAt(i); if (c != null) Object.DestroyImmediate(c, true); }
        cfg(perfil);
        foreach (var c in perfil.components) if (!AssetDatabase.Contains(c)) { c.name = c.GetType().Name; c.hideFlags = HideFlags.HideInInspector | HideFlags.HideInHierarchy; AssetDatabase.AddObjectToAsset(c, perfil); }
        EditorUtility.SetDirty(perfil);
        var go = new GameObject(n); go.transform.SetParent(gLuz, false);
        var v = go.AddComponent<Volume>();
        v.isGlobal = true; v.priority = prioridad; v.weight = peso; v.sharedProfile = perfil;
        return v;
    }

    static AmbientePueblo Ambiente(string id, Ajuste a, System.Action<Material> cielo, float contraste, float temp, float bloom)
    {
        var sg = new GameObject("Sol"); sg.transform.SetParent(gLuz, false);
        var sol = sg.AddComponent<Light>();
        sol.type = LightType.Directional; sol.color = Hex(a.sol); sol.intensity = a.inten;
        sol.transform.rotation = Quaternion.Euler(a.rotX, a.rotY, 0);
        sol.shadows = LightShadows.Soft; sol.shadowStrength = a.sombra; sol.shadowBias = 0.03f; sol.shadowNormalBias = 0.3f;
        sg.AddComponent<UniversalAdditionalLightData>();
        RenderSettings.sun = sol;
        RenderSettings.skybox = Material(MAT + "M_Cielo_" + id + ".mat", "TWG/CieloAndino", cielo);
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = Hex(a.cielo); RenderSettings.ambientEquatorColor = Hex(a.horizonte); RenderSettings.ambientGroundColor = Hex(a.suelo);
        RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Linear; RenderSettings.fogColor = Hex(a.niebla);
        RenderSettings.fogStartDistance = a.n0; RenderSettings.fogEndDistance = a.n1;

        Vol("Vol_" + id + "_Base", 0, 1, p =>
        {
            p.Add<Tonemapping>(true).mode.Override(TonemappingMode.Neutral);
            var b = p.Add<Bloom>(true); b.threshold.Override(0.95f); b.intensity.Override(bloom); b.scatter.Override(0.72f); b.tint.Override(Hex("#FFE7C4"));
            var v = p.Add<Vignette>(true); v.intensity.Override(0.24f); v.smoothness.Override(0.5f);
            var c = p.Add<ColorAdjustments>(true); c.contrast.Override(contraste); c.postExposure.Override(0.02f);
            var w = p.Add<WhiteBalance>(true); w.temperature.Override(temp);
            var s = p.Add<SplitToning>(true); s.shadows.Override(Hex("#6F7F94")); s.highlights.Override(Hex("#C9A67E")); s.balance.Override(0f);
        });
        var seco = Vol("Vol_" + id + "_Seco", 1, 1, p =>
        {
            var c = p.Add<ColorAdjustments>(true); c.saturation.Override(-16f); c.contrast.Override(contraste); c.postExposure.Override(0f);
        });
        var vivo = Vol("Vol_" + id + "_Vivo", 2, 0, p =>
        {
            var c = p.Add<ColorAdjustments>(true); c.saturation.Override(7f); c.contrast.Override(contraste + 4f); c.postExposure.Override(0.08f);
            var w = p.Add<WhiteBalance>(true); w.temperature.Override(temp + 3f);
            var b = p.Add<Bloom>(true); b.threshold.Override(0.9f); b.intensity.Override(bloom * 1.25f); b.scatter.Override(0.76f); b.tint.Override(Hex("#FFE2B8"));
        });
        var pg = new GameObject("SondaReflejos"); pg.transform.SetParent(gLuz, false);
        var rp = pg.AddComponent<ReflectionProbe>();
        rp.mode = ReflectionProbeMode.Realtime; rp.refreshMode = ReflectionProbeRefreshMode.OnAwake; rp.timeSlicingMode = ReflectionProbeTimeSlicingMode.AllFacesAtOnce;
        rp.size = V(80, 40, 100); rp.resolution = 128; rp.intensity = 1f;
        pg.transform.position = V(8, 5, 18);

        var ag = new GameObject("Ambiente"); ag.transform.SetParent(gLuz, false);
        var am = ag.AddComponent<AmbientePueblo>();
        am.sol = sol; am.volumenSeco = seco; am.volumenVivo = vivo;
        am.solFinal = a.inten * 1.1f; am.colorSolFinal = Color.Lerp(sol.color, Hex("#FFE2B8"), 0.5f);
        return am;
    }

    static void Volcan(Vector3 pos, float radio, float alto, string bruma)
    {
        mVolcan.SetColor("_Bruma", Hex(bruma));
        var v = Malla("Volcan", MallaVolcan(), mVolcan, gFondo, pos, false);
        v.transform.localScale = V(radio, alto, radio);
        var w = Malla("Cerro_1", MallaVolcan(), mVolcan, gFondo, pos + V(-radio * 1.15f, -6, 10), false); w.transform.localScale = V(radio * 0.9f, alto * 0.36f, radio * 0.7f); w.transform.rotation = Quaternion.Euler(0, 70, 0);
        var x = Malla("Cerro_2", MallaVolcan(), mVolcan, gFondo, pos + V(radio * 1.1f, -6, 5), false); x.transform.localScale = V(radio * 0.8f, alto * 0.42f, radio * 0.7f); x.transform.rotation = Quaternion.Euler(0, 150, 0);
    }

    static void Campanario(Vector3 b)
    {
        for (int i = 0; i < 4; i++) P("Escaleras_y_plataformas/plataforma_2n", b + V(0, i * 2, 0), 0, 1.15f, gFondo, false);
        float y = 8.3f;
        for (int k = 0; k < 4; k++)
        {
            float a = k * 90f;
            P("Muros/muro_arco", b + V(0, y, 0) + Quaternion.Euler(0, a, 0) * V(0, 0, 0.95f), a, 1f, gFondo, false);
        }
        P("Escaleras_y_plataformas/plataforma_media", b + V(0, y + 3, 0), 0, 1.15f, gFondo, false);
        P("Edificios/fuente", b + V(0, y + 3.5f, 0), 0, 0.8f, gFondo, false);
    }

    static void Casas(Vector3 a, Vector3 b, int n, float y0, float y1, float esc0 = 1.1f, float esc1 = 1.6f, float mirar = 180)
    {
        for (int i = 0; i < n; i++)
        {
            float k = (i + R(0.2f, 0.8f)) / n;
            Vector3 p = Vector3.Lerp(a, b, k) + V(R(-1, 1), 0, R(-1.5f, 1.5f));
            p.y = R(y0, y1);
            P("Edificios/" + (rnd.NextDouble() < 0.9 ? "casa_ladrillo" : "clinica"), p, mirar + R(-25, 25), R(esc0, esc1), gFondo, false);
        }
    }

    static void Matas(int n, System.Func<Vector3> donde)
    {
        for (int i = 0; i < n; i++)
            P("Naturaleza/" + (rnd.NextDouble() < 0.6 ? "matojo" : "hierba"), donde(), R(0, 360), R(0.7f, 1.4f), gDeco, false);
    }

    static Scene Nueva(string id, int semilla)
    {
        esc = id; nBand = 0; rnd = new System.Random(semilla); haces.Clear();
        var s = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        Materiales();
        Jerarquia();
        return s;
    }

    static void Estaticos()
    {
        foreach (var g in new[] { gGeo, gDeco, gFondo })
            foreach (var t in g.GetComponentsInChildren<Transform>()) GameObjectUtility.SetStaticEditorFlags(t.gameObject, StaticEditorFlags.BatchingStatic | StaticEditorFlags.OccludeeStatic | StaticEditorFlags.ReflectionProbeStatic);
    }

    static void GuardarEscena(Scene s, string nombre)
    {
        Estaticos();
        AssetDatabase.SaveAssets();
        EditorSceneManager.SaveScene(s, "Assets/Scenes/Niveles/" + nombre + ".unity");
        Registrar();
    }

    // Build: los niveles en orden, sin escenas que no existen.
    public static void Registrar()
    {
        var l = new List<EditorBuildSettingsScene>();
        foreach (var n in new[] { "LVL_01_GaleriaCaptacion", "LVL_02_TunelPresion", "LVL_03_PatioCentral", "LVL_04_CalleFuga" })
        {
            string p = "Assets/Scenes/Niveles/" + n + ".unity";
            if (File.Exists(p)) l.Add(new EditorBuildSettingsScene(p, true));
        }
        EditorBuildSettings.scenes = l.ToArray();
    }
}
