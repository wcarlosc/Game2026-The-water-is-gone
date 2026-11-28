using System;
using System.Collections;
using UnityEngine;

// Tapa atascada que bloquea un ramal. Al sacarla avisa, sale disparada y bota tres veces.
public class TapaSaltarina : Interactuable
{
    public Transform tapa;
    public Vector3 caida = new Vector3(2f, 0f, 0f);
    public event Action AlSaltar;
    ParticleSystem chorro;
    bool usada;

    void Start()
    {
        textoAviso = "Sacar tapón";
        gesto = "Recoger";
        chorro = EfectosAgua.Chorro(transform, 5f, 90, 1f, 0.09f, 10f);
        chorro.transform.localPosition = Vector3.up * 0.3f;
        chorro.transform.localRotation = Quaternion.Euler(-90, 0, 0);
    }

    public override void Interactuar(IllariController quien)
    {
        if (usada) return;
        usada = true;
        habilitado = false;
        StartCoroutine(Rutina());
    }

    IEnumerator Rutina()
    {
        Vector3 p0 = tapa.position;
        for (float t = 0; t < 1.2f; t += Time.deltaTime)
        {
            tapa.position = p0 + UnityEngine.Random.insideUnitSphere * 0.04f * (t / 1.2f);
            yield return null;
        }
        SonidoSintetico.Sonar(SonidoSintetico.Corcho, transform.position, 1f);
        chorro.Play();
        EfectosAgua.Salpicar(p0, 40, 5f, new Color(0.7f, 0.97f, 1f, 0.95f));

        // Secreto «Corcho»: si Illari está encima, sube con la tapa.
        var il = IllariController.Instancia;
        if (il != null)
        {
            Vector3 d = il.transform.position - p0;
            if (new Vector2(d.x, d.z).magnitude < 0.6f && d.y > -0.2f)
            {
                il.Impulsar(11f);
                HUDPueblo.Instancia?.Decir("Chaski", "Eso no estaba en el manual.", 3f);
            }
        }
        AlSaltar?.Invoke();

        Vector3 destino = p0 + caida;
        float[] altos = { 3f, 0.9f, 0.35f };
        Vector3 desde = p0;
        for (int b = 0; b < 3; b++)
        {
            Vector3 hasta = b == 0 ? destino : destino + caida.normalized * 0.4f * b;
            float dur = 0.25f + Mathf.Sqrt(altos[b]) * 0.45f;
            for (float t = 0; t < 1f; t += Time.deltaTime / dur)
            {
                tapa.position = Vector3.Lerp(desde, hasta, t) + Vector3.up * altos[b] * 4f * t * (1f - t);
                tapa.Rotate(540f * Time.deltaTime, 0, 200f * Time.deltaTime);
                yield return null;
            }
            tapa.position = desde = hasta;
            SonidoSintetico.Sonar(SonidoSintetico.Golpe, hasta, 0.5f, 2f - b * 0.3f);
            if (b == 0 && il != null && Vector3.Distance(il.transform.position, hasta) < 0.7f) il.Golpear(hasta);
        }
        tapa.rotation = Quaternion.Euler(0, 40, 0);
        yield return new WaitForSeconds(2.5f);
        var e = chorro.emission;
        e.rateOverTime = 14;
    }
}
