using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Genera la tierra low poly de MenuPrincipal: una malla de facetas con tres tonos, senda pisada y un
// monticulo al pie de cada arbol. Lee las posiciones actuales, asi que basta con volver a ejecutarlo
// despues de mover arboles u objetos. No toca los bloques, el pasto ni las rocas, que son objetos sueltos.
public static class GeneradorPisoMenu
{
    const string MALLA = "Assets/Art/Models/Menu/PisoTierra.asset";
    const string MAT = "Assets/Art/Materials/Menu/";
    const int NX = 44, NZ = 42;
    const float CELDA = 0.95f;

    static readonly Vector2[] Senda = { new(0.4f, 7.6f), new(1.2f, 4.6f), new(1.3f, 1.4f), new(1.2f, -2.2f), new(-1.6f, -4.5f), new(-5f, -8f) };
    static readonly Vector2[] Ramal = { new(4.4f, 1.0f), new(3.6f, 0.6f), new(1.3f, 0.6f) };

    static List<Vector3> objetos, arboles;
    static List<Vector4> elevados; // x, altura, z, radio: piezas que no apoyan en y = 0

    [MenuItem("Tools/The water is gone/Regenerar piso del menú")]
    public static void Regenerar()
    {
        var esc = GameObject.Find("Escenario");
        var piso = esc != null ? esc.transform.Find("Suelo/PisoTierra") : null;
        if (piso == null) { Debug.LogWarning("[GeneradorPisoMenu] Abre MenuPrincipal: no encuentro Escenario/Suelo/PisoTierra."); return; }

        LeerEscena(esc.transform);
        var azar = new System.Random(11);
        float R() => (float)azar.NextDouble() - 0.5f;

        var p = new Vector3[NX + 1, NZ + 1];
        for (int i = 0; i <= NX; i++)
            for (int j = 0; j <= NZ; j++)
            {
                float x = -16f + i * CELDA + (j % 2) * 0.45f + R() * 0.5f, z = -13f + j * CELDA + R() * 0.5f;
                p[i, j] = new Vector3(x, Altura(x, z), z);
            }

        var verts = new List<Vector3>();
        var tris = new[] { new List<int>(), new List<int>(), new List<int>() };
        void Cara(Vector3 a, Vector3 b, Vector3 c)
        {
            var q = (a + b + c) / 3f;
            float tono = Mathf.PerlinNoise(q.x * 0.33f + 9f, q.z * 0.33f + 31f) + R() * 0.28f;
            if (DistRuta(new Vector2(q.x, q.z)) < 0.95f) tono -= 0.45f;
            foreach (var t in arboles) if (Dist(q.x, q.z, t.x, t.z) < 1.3f) { tono += 0.4f; break; }
            int k = tono < 0.40f ? 0 : tono < 0.68f ? 1 : 2;
            foreach (var v in new[] { a, b, c }) { tris[k].Add(verts.Count); verts.Add(v); }
        }
        for (int i = 0; i < NX; i++)
            for (int j = 0; j < NZ; j++)
            {
                Vector3 a = p[i, j], b = p[i, j + 1], c = p[i + 1, j + 1], d = p[i + 1, j];
                if (j % 2 == 0) { Cara(a, b, d); Cara(b, c, d); } else { Cara(a, b, c); Cara(a, c, d); }
            }

        var m = AssetDatabase.LoadAssetAtPath<Mesh>(MALLA);
        if (m == null) { m = new Mesh(); AssetDatabase.CreateAsset(m, MALLA); }
        m.Clear();
        m.indexFormat = UnityEngine.Rendering.IndexFormat.UInt16;
        m.SetVertices(verts);
        m.subMeshCount = tris.Length;
        for (int i = 0; i < tris.Length; i++) m.SetTriangles(tris[i], i);
        m.RecalculateNormals();
        m.RecalculateBounds();
        EditorUtility.SetDirty(m);
        AssetDatabase.SaveAssetIfDirty(m);

        piso.GetComponent<MeshFilter>().sharedMesh = m;
        var mats = new Material[3];
        string[] nombres = { "M_Tierra_Clara", "M_Tierra_Media", "M_Tierra_Oscura" };
        for (int i = 0; i < 3; i++) mats[i] = AssetDatabase.LoadAssetAtPath<Material>(MAT + nombres[i] + ".mat");
        piso.GetComponent<MeshRenderer>().sharedMaterials = mats;
        EditorSceneManager.MarkSceneDirty(piso.gameObject.scene);
        Debug.Log($"[GeneradorPisoMenu] Piso regenerado: {verts.Count / 3} triangulos.");
    }

    static void LeerEscena(Transform esc)
    {
        objetos = new List<Vector3>(); arboles = new List<Vector3>(); elevados = new List<Vector4>();
        foreach (var n in new[] { "Edificios", "Utileria", "Personajes", "Fondo" })
        {
            var g = esc.Find(n);
            if (g == null) continue;
            foreach (Transform t in g)
            {
                if (!t.gameObject.activeSelf) continue;
                bool casa = t.name.StartsWith("casa") || t.name.StartsWith("clinica"), fuente = t.name.StartsWith("fuente");
                if ((casa || fuente) && t.position.y > 0.05f)
                    elevados.Add(new Vector4(t.position.x, t.position.y + 0.02f, t.position.z, casa ? 4.6f : 3.0f));
                if (n != "Fondo") objetos.Add(t.position);
            }
        }
        foreach (Transform t in esc.Find("Vegetacion"))
            if (t.name.StartsWith("arbol") || t.name.StartsWith("eucalipto")) arboles.Add(t.position);
    }

    static float Dist(float x, float z, float a, float b) => Mathf.Sqrt((x - a) * (x - a) + (z - b) * (z - b));

    static float DistRuta(Vector2 q)
    {
        float m = 99f;
        foreach (var l in new[] { Senda, Ramal })
            for (int i = 0; i < l.Length - 1; i++)
            {
                var ab = l[i + 1] - l[i];
                m = Mathf.Min(m, Vector2.Distance(q, l[i] + ab * Mathf.Clamp01(Vector2.Dot(q - l[i], ab) / ab.sqrMagnitude)));
            }
        return m;
    }

    static float Altura(float x, float z)
    {
        float cerca = 99f;
        foreach (var o in objetos) cerca = Mathf.Min(cerca, Dist(x, z, o.x, o.z));
        float libre = Mathf.SmoothStep(0f, 1f, (cerca - 1f) / 2f);
        float y = (Mathf.PerlinNoise(x * 0.55f + 40f, z * 0.55f + 17f) - 0.25f) * Mathf.Lerp(0.05f, 0.16f, libre);
        foreach (var e in elevados) y = Mathf.Lerp(y, e.y, Mathf.Clamp01((e.w - Dist(x, z, e.x, e.z)) / 1.2f));
        foreach (var t in arboles) y += 0.17f * Mathf.SmoothStep(0f, 1f, 1f - Dist(x, z, t.x, t.z) / 1.7f);
        return y;
    }
}
