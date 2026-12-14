using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Tramo de tubería. Su malla está guardada en la escena; al mover los puntos en el editor se redibuja,
// en el juego no se genera nada.
// Se llena de cian con un frente de agua que avanza.
[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class TramoAgua : MonoBehaviour
{
    public List<Vector3> puntos = new List<Vector3>();
    public float radio = 0.15f;
    public float radioCodo = 0.35f;
    [Range(0f, 1f)] public float progreso;

    readonly List<Vector3> camino = new List<Vector3>();
    readonly List<float> dist = new List<float>();
    [SerializeField, HideInInspector] Mesh malla;
    MaterialPropertyBlock bloque;
    Coroutine rutina;
    [Tooltip("Luz que acompaña al frente de agua.")]
    public Light luzFrente;
    float resalte;
    bool sucio;

    public float Largo { get; private set; }
    public bool Lleno => progreso >= 0.999f;

    void OnEnable() { Medir(); Aplicar(); }
    void OnValidate() { sucio = true; }

    void Update()
    {
        if (sucio) Construir();
    }

    public void Construir()
    {
        sucio = false;
        Medir();
#if UNITY_EDITOR
        if (!Application.isPlaying && camino.Count > 1) Dibujar();
#endif
        Aplicar();
    }

    // Recorrido suavizado en los codos: sirve para saber por dónde va el agua.
    void Medir()
    {
        camino.Clear();
        dist.Clear();
        Largo = 0f;
        if (puntos.Count < 2) return;

        camino.Add(puntos[0]);
        for (int i = 1; i < puntos.Count - 1; i++)
        {
            Vector3 a = puntos[i - 1], b = puntos[i], c = puntos[i + 1];
            float ra = Mathf.Min(radioCodo, Vector3.Distance(a, b) * 0.45f), rc = Mathf.Min(radioCodo, Vector3.Distance(b, c) * 0.45f);
            Vector3 p0 = b + (a - b).normalized * ra, p2 = b + (c - b).normalized * rc;
            for (int k = 0; k <= 5; k++)
            {
                float t = k / 5f;
                camino.Add(Vector3.Lerp(Vector3.Lerp(p0, b, t), Vector3.Lerp(b, p2, t), t));
            }
        }
        camino.Add(puntos[puntos.Count - 1]);
        dist.Add(0f);
        for (int i = 1; i < camino.Count; i++) { Largo += Vector3.Distance(camino[i - 1], camino[i]); dist.Add(Largo); }
    }

#if UNITY_EDITOR
    void Dibujar()
    {
        const int lados = 10;
        var v = new List<Vector3>();
        var n = new List<Vector3>();
        var uv = new List<Vector2>();
        var tri = new List<int>();
        Vector3 dir0 = (camino[1] - camino[0]).normalized;
        Vector3 up = Mathf.Abs(dir0.y) > 0.9f ? Vector3.forward : Vector3.up;
        Vector3 lado = Vector3.Cross(up, dir0).normalized;
        for (int i = 0; i < camino.Count; i++)
        {
            Vector3 d = i == 0 ? dir0 : i == camino.Count - 1 ? (camino[i] - camino[i - 1]).normalized : (camino[i + 1] - camino[i - 1]).normalized;
            lado = Vector3.ProjectOnPlane(lado, d).normalized;
            Vector3 otro = Vector3.Cross(d, lado);
            for (int k = 0; k <= lados; k++)
            {
                float a = k * Mathf.PI * 2f / lados;
                Vector3 nn = lado * Mathf.Cos(a) + otro * Mathf.Sin(a);
                v.Add(camino[i] + nn * radio);
                n.Add(nn);
                uv.Add(new Vector2(dist[i] / Mathf.Max(0.01f, Largo), k / (float)lados));
            }
            if (i == 0) continue;
            int b0 = (i - 1) * (lados + 1), b1 = i * (lados + 1);
            for (int k = 0; k < lados; k++)
                tri.AddRange(new[] { b0 + k, b0 + k + 1, b1 + k, b0 + k + 1, b1 + k + 1, b1 + k });
        }
        // Un tubo duplicado estrena malla propia.
        foreach (var otroTramo in FindObjectsByType<TramoAgua>(FindObjectsInactive.Include))
            if (otroTramo != this && malla != null && otroTramo.malla == malla) { malla = null; break; }
        if (malla != null && malla.vertexCount == v.Count)
        {
            var antes = malla.vertices;
            bool igual = true;
            for (int i = 0; i < antes.Length && igual; i++) igual = (antes[i] - v[i]).sqrMagnitude < 1e-8f;
            if (igual) { GetComponent<MeshFilter>().sharedMesh = malla; return; }
        }
        if (malla == null) malla = new Mesh { name = "Tubo_" + name };
        malla.Clear();
        malla.SetVertices(v);
        malla.SetNormals(n);
        malla.SetUVs(0, uv);
        malla.SetTriangles(tri, 0);
        malla.RecalculateBounds();
        GetComponent<MeshFilter>().sharedMesh = malla;
        UnityEditor.EditorUtility.SetDirty(this);
        UnityEditor.EditorUtility.SetDirty(malla);
    }
#endif

    void Aplicar()
    {
        if (bloque == null) bloque = new MaterialPropertyBlock();
        bloque.SetFloat("_Progreso", progreso);
        bloque.SetFloat("_Largo", Largo);
        bloque.SetFloat("_Resalte", resalte);
        GetComponent<MeshRenderer>().SetPropertyBlock(bloque);
    }

    // Punto del recorrido en mundo (t de 0 a 1).
    public Vector3 Punto(float t)
    {
        if (camino.Count == 0) return transform.position;
        float d = Mathf.Clamp01(t) * Largo;
        for (int i = 1; i < camino.Count; i++)
            if (dist[i] >= d)
                return transform.TransformPoint(Vector3.Lerp(camino[i - 1], camino[i], Mathf.InverseLerp(dist[i - 1], dist[i], d)));
        return transform.TransformPoint(camino[camino.Count - 1]);
    }

    public void Fijar(float p) { progreso = Mathf.Clamp01(p); Aplicar(); }

    // Pulso de diagnóstico: los tramos secos laten en ámbar.
    public void Resaltar(float v) { resalte = v; Aplicar(); }

    public void Llenar(float velocidad, float hasta = 1f, Action alTerminar = null)
    {
        if (rutina != null) StopCoroutine(rutina);
        rutina = StartCoroutine(Rutina(velocidad, hasta, alTerminar));
    }

    public void Vaciar(float velocidad, Action alTerminar = null) { Llenar(velocidad, 0f, alTerminar); }

    public void Detener() { if (rutina != null) StopCoroutine(rutina); rutina = null; ApagarLuz(); }

    void ApagarLuz() { if (luzFrente != null) luzFrente.enabled = false; }

    IEnumerator Rutina(float velocidad, float hasta, Action alTerminar)
    {
        if (luzFrente != null) luzFrente.enabled = true;
        float gota = 0f;
        while (Mathf.Abs(progreso - hasta) > 0.0005f)
        {
            progreso = Mathf.MoveTowards(progreso, hasta, velocidad / Mathf.Max(0.1f, Largo) * Time.deltaTime);
            if (luzFrente != null) luzFrente.transform.position = Punto(progreso) + Vector3.up * 0.25f;
            gota += Time.deltaTime;
            if (gota > 0.22f && hasta > 0f)
            {
                gota = 0f;
                EfectosAgua.Salpicar(Punto(progreso), 3, 1.4f, new Color(0.7f, 0.97f, 1f, 0.9f));
            }
            Aplicar();
            yield return null;
        }
        Fijar(hasta);
        ApagarLuz();
        rutina = null;
        alTerminar?.Invoke();
    }
}
