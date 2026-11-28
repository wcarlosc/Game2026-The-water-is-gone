using System;
using System.Collections;
using UnityEngine;

// Válvula de un solo gesto (nivel 3).
public class ValvulaSimple : Interactuable
{
    public Transform volante;
    public bool unaVez = true;
    public event Action AlAbrir;

    public override void Interactuar(IllariController quien)
    {
        habilitado = !unaVez;
        StartCoroutine(Girar());
        AlAbrir?.Invoke();
    }

    IEnumerator Girar()
    {
        SonidoSintetico.Sonar(SonidoSintetico.Chirrido, transform.position, 0.7f);
        EfectosAgua.Salpicar(transform.position, 14, 2.4f, new Color(0.7f, 0.97f, 1f, 0.9f));
        for (float t = 0; t < 1.1f; t += Time.deltaTime)
        {
            if (volante != null) volante.Rotate(0f, 0f, 420f * Time.deltaTime * (1f - t / 1.1f), Space.Self);
            yield return null;
        }
    }
}
