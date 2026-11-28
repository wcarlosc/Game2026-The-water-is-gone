using UnityEngine;

// Chorro que barre la calle de lado a lado y empuja (no es choque).
public class ChorroBarredor : MonoBehaviour
{
    public float angulo = 90f, periodo = 4f, alcance = 6f, empuje = 5f;
    public bool activo = true;
    public LayerMask tapan = ~0;

    ParticleSystem chorro;
    AudioSource sonido;
    Quaternion base0;

    void Start()
    {
        base0 = transform.localRotation;
        chorro = EfectosAgua.Chorro(transform, 10f, 270, 0.75f, 0.07f, 4f);
        chorro.Play();
        var niebla = EfectosAgua.Niebla(transform, 0.6f, 6f, 0.12f);
        niebla.transform.localPosition = Vector3.forward * 3f;
        niebla.Play();
        niebla.transform.SetParent(chorro.transform, true);
        sonido = SonidoSintetico.Bucle(transform, SonidoSintetico.Agua, 0.5f);
    }

    public void Apagar()
    {
        activo = false;
        foreach (var p in GetComponentsInChildren<ParticleSystem>()) p.Stop();
        sonido.volume = 0f;
    }

    void Update()
    {
        if (!activo) return;
        transform.localRotation = base0 * Quaternion.Euler(0, Mathf.Sin(Time.time * Mathf.PI * 2f / periodo) * angulo * 0.5f, 0);
        var i = IllariController.Instancia;
        if (i == null || i.Anclada) return;
        Vector3 c = i.transform.position + Vector3.up * 0.5f;
        Vector3 l = transform.InverseTransformPoint(c);
        if (l.z < 0.2f || l.z > alcance || Mathf.Abs(l.x) > 0.45f || Mathf.Abs(l.y) > 1.2f) return;
        // Agacharse detrás de una barrera sirve: si algo tapa, no empuja.
        if (Physics.Linecast(transform.position + transform.forward * 0.3f, c, out var h, tapan, QueryTriggerInteraction.Ignore) && !h.transform.IsChildOf(i.transform)) return;
        i.Empujar(Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized * empuje);
        i.Resbalar(0.5f);
    }
}
