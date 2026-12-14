using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

// Luz y color del nivel: el barrio empieza apagado y recupera el color cuando llega el agua.
public class AmbientePueblo : MonoBehaviour
{
    public static AmbientePueblo Instancia { get; private set; }

    public Light sol;
    [Tooltip("Volumen global con el color seco (peso 1 al empezar).")]
    public Volume volumenSeco;
    [Tooltip("Volumen global con el color recuperado (peso 0 al empezar).")]
    public Volume volumenVivo;
    public float solFinal = 1.75f;
    public Color colorSolFinal = new Color(1f, 0.9f, 0.72f);
    public Vector3 giroSolFinal;
    [Tooltip("Material de los haces de sol, para avivarlos al final.")]
    public Renderer[] haces;

    [Range(0f, 1f)] public float volumenViento = 0.22f;

    public AudioSource viento;

    float proxPajaro;

    void Awake() { Instancia = this; }
    void OnDestroy() { if (Instancia == this) Instancia = null; }

    void Start()
    {
        if (viento != null) viento.volume = volumenViento;
        proxPajaro = Time.time + 3f;
    }

    void Update()
    {
        if (Time.time < proxPajaro || IllariController.Instancia == null) return;
        proxPajaro = Time.time + Random.Range(4f, 11f);
        Vector3 p = IllariController.Instancia.transform.position + new Vector3(Random.Range(-9f, 9f), 5f, Random.Range(-9f, 9f));
        SonidoSintetico.Sonar(SonidoSintetico.Pajaro, p, 0.45f, Random.Range(0.85f, 1.25f));
    }

    public void Recuperar(float duracion = 2.5f) { StartCoroutine(Rutina(duracion)); }

    // Golpe corto de exposición en el sol (al cerrar la rotura, por ejemplo).
    public void Destello(float extra, float duracion) { StartCoroutine(RutinaDestello(extra, duracion)); }

    IEnumerator RutinaDestello(float extra, float dur)
    {
        float i0 = sol.intensity;
        for (float t = 0; t < 1f; t += Time.deltaTime / dur) { sol.intensity = i0 + extra * Mathf.Sin(t * Mathf.PI); yield return null; }
        sol.intensity = i0;
    }

    IEnumerator Rutina(float dur)
    {
        float i0 = sol.intensity;
        Color c0 = sol.color;
        Quaternion q0 = sol.transform.rotation, q1 = Quaternion.Euler(giroSolFinal);
        bool gira = giroSolFinal != Vector3.zero;
        for (float t = 0; t < 1f; t += Time.deltaTime / dur)
        {
            float k = Mathf.SmoothStep(0, 1, t);
            if (volumenSeco != null) volumenSeco.weight = 1f - k;
            if (volumenVivo != null) volumenVivo.weight = k;
            sol.intensity = Mathf.Lerp(i0, solFinal, k);
            sol.color = Color.Lerp(c0, colorSolFinal, k);
            if (gira) sol.transform.rotation = Quaternion.Slerp(q0, q1, k);
            yield return null;
        }
        if (volumenSeco != null) volumenSeco.weight = 0f;
        if (volumenVivo != null) volumenVivo.weight = 1f;
    }
}
