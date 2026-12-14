using System.Collections;
using UnityEngine;

// Junta agrietada: si le llega un golpe de ariete, revienta durante unos segundos.
public class JuntaDebil : MonoBehaviour
{
    public float duracion = 6f;
    public float alcance = 5f;
    public float empuje = 5f;
    public bool Reventada { get; private set; }
    public int Veces { get; private set; }

    [Header("Objetos de la escena")]
    public ParticleSystem chorro;
    public ParticleSystem niebla;
    public Light luz;
    [Tooltip("Luz roja que viaja por el tubo hasta la junta.")]
    public Light luzPulso;
    public AudioSource sonido;

    // Pulso rojo que viaja por el tubo (12 m/s) y la revienta al llegar.
    public void LanzarPulso(Vector3 desde) { StartCoroutine(Pulso(desde)); }

    IEnumerator Pulso(Vector3 desde)
    {
        luzPulso.enabled = true;
        float largo = Vector3.Distance(desde, transform.position);
        for (float d = 0; d < largo; d += 12f * Time.deltaTime)
        {
            luzPulso.transform.position = Vector3.Lerp(desde, transform.position, d / largo);
            luzPulso.intensity = 7f + Mathf.Sin(Time.time * 40f) * 2f;
            yield return null;
        }
        luzPulso.enabled = false;
        yield return Reventar();
    }

    IEnumerator Reventar()
    {
        Veces++;
        Reventada = true;
        chorro.Play();
        niebla.Play();
        sonido.volume = 0.8f;
        SonidoSintetico.Sonar(SonidoSintetico.Corcho, transform.position, 1f, 0.6f);
        if (CamaraIllari.Instancia != null) CamaraIllari.Instancia.Sacudir(0.35f, 0.4f);
        var i = IllariController.Instancia;
        if (i != null && Vector3.Distance(i.transform.position, transform.position) < 1.2f) i.Golpear(transform.position);
        luz.intensity = 6f;
        for (float t = 0; t < duracion; t += Time.deltaTime)
        {
            luz.intensity = Mathf.Lerp(6f, 1.5f, t / duracion);
            if (i != null)
            {
                Vector3 loc = transform.InverseTransformPoint(i.transform.position + Vector3.up * 0.5f);
                if (loc.z > 0f && loc.z < alcance && Mathf.Abs(loc.x) < 0.8f && Mathf.Abs(loc.y) < 1.6f)
                {
                    i.Empujar(Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized * empuje);
                    i.Resbalar(0.5f);
                }
            }
            yield return null;
        }
        chorro.Stop();
        niebla.Stop();
        sonido.volume = 0f;
        luz.intensity = 0f;
        Reventada = false;
    }
}
