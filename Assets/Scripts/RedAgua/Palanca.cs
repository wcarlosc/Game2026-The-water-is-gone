using System;
using System.Collections;
using UnityEngine;

// Palanca de un gesto (desagüe del nivel 3).
public class Palanca : Interactuable
{
    public Transform brazo;
    public float angulo = 70f;
    public event Action AlAccionar;
    bool movida;

    public override void Interactuar(IllariController quien)
    {
        if (movida) return;
        movida = true;
        habilitado = false;
        StartCoroutine(Mover(angulo));
        SonidoSintetico.Sonar(SonidoSintetico.Golpe, transform.position, 0.8f, 1.4f);
        AlAccionar?.Invoke();
    }

    public void Reiniciar()
    {
        movida = false;
        StartCoroutine(Mover(0f));
    }

    IEnumerator Mover(float a)
    {
        if (brazo == null) yield break;
        Quaternion q0 = brazo.localRotation, q1 = Quaternion.Euler(a, 0, 0);
        for (float t = 0; t < 1f; t += Time.deltaTime / 0.25f) { brazo.localRotation = Quaternion.Slerp(q0, q1, t); yield return null; }
        brazo.localRotation = q1;
    }
}
