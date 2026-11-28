using System.Collections;
using UnityEngine;

// Compuerta que sube cuando el agua llena su contrapeso.
public class CompuertaContrapeso : MonoBehaviour
{
    public Transform hoja;
    public float subida = 2.6f;
    public bool Abierta { get; private set; }

    public void Abrir()
    {
        if (Abierta) return;
        Abierta = true;
        StartCoroutine(Rutina());
    }

    IEnumerator Rutina()
    {
        Vector3 a = hoja.localPosition, b = a + Vector3.up * subida;
        SonidoSintetico.Sonar(SonidoSintetico.Chirrido, transform.position, 1f, 0.6f);
        for (float t = 0; t < 1f; t += Time.deltaTime / 1.6f)
        {
            hoja.localPosition = Vector3.Lerp(a, b, t * t * (3f - 2f * t)) + Random.insideUnitSphere * 0.01f;
            yield return null;
        }
        hoja.localPosition = b;
        SonidoSintetico.Sonar(SonidoSintetico.Golpe, transform.position, 1f, 1.2f);
        SonidoSintetico.Sonar(SonidoSintetico.Campana, transform.position, 0.9f, 0.7f);
        if (CamaraIllari.Instancia != null) CamaraIllari.Instancia.Sacudir(0.25f, 0.3f);
    }
}
