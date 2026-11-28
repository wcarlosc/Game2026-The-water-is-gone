using System.Collections;
using UnityEngine;

// Onda cian que crece y deja ver los tramos secos y las piezas útiles durante unos segundos.
public class PulsoDiagnostico : MonoBehaviour
{
    const float Radio = 18f, Crecer = 1.2f, Ver = 6f;

    IEnumerator Start()
    {
        SonidoSintetico.Sonar(SonidoSintetico.Campana, transform.position, 0.5f, 1.5f);
        var luz = EfectosAgua.Luz(transform, Vector3.zero, EfectosAgua.Cian, 1f, 8f);
        var linea = gameObject.AddComponent<LineRenderer>();
        linea.sharedMaterial = Resources.Load<Material>("Pueblo/M_Mota");
        linea.loop = true;
        linea.positionCount = 64;
        linea.useWorldSpace = true;
        linea.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

        for (float t = 0; t < Crecer; t += Time.deltaTime)
        {
            float k = t / Crecer, r = Radio * (1f - (1f - k) * (1f - k));
            for (int i = 0; i < 64; i++)
            {
                float a = i * Mathf.PI * 2f / 64f;
                linea.SetPosition(i, transform.position + new Vector3(Mathf.Cos(a) * r, -0.3f, Mathf.Sin(a) * r));
            }
            linea.startWidth = linea.endWidth = Mathf.Lerp(0.5f, 0.1f, k);
            var c = new Color(0.4f, 1.6f, 1.7f, 1f - k);
            linea.startColor = linea.endColor = c;
            luz.range = r;
            luz.intensity = 8f * (1f - k);
            yield return null;
        }
        linea.enabled = false;
        luz.enabled = false;

        var tramos = FindObjectsByType<TramoAgua>();
        foreach (var x in Interactuable.Todos) x.Destacar(true);
        for (float t = 0; t < Ver; t += Time.deltaTime)
        {
            float f = Mathf.Min(1f, (Ver - t) / 0.6f);
            foreach (var tr in tramos) if (tr != null) tr.Resaltar(f);
            yield return null;
        }
        foreach (var tr in tramos) if (tr != null) tr.Resaltar(0f);
        foreach (var x in Interactuable.Todos) x.Destacar(false);
        Destroy(gameObject);
    }
}
