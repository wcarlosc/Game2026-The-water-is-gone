using System.Collections;
using UnityEngine;

// Salida del nivel: empieza apagada; al activarse se enciende el círculo ámbar y su haz.
public class ZonaSalida : MonoBehaviour
{
    public GameObject visual;
    public Light luz;
    public float radio = 1.4f;
    public Vector3 salirHacia = Vector3.forward;
    public bool Activa { get; private set; }
    bool usada;

    void Awake()
    {
        if (visual != null) visual.SetActive(false);
        if (luz != null) luz.enabled = false;
    }

    public void Activar()
    {
        if (Activa) return;
        Activa = true;
        if (visual != null) visual.SetActive(true);
        if (luz != null) luz.enabled = true;
        SonidoSintetico.Sonar(SonidoSintetico.Campana, transform.position, 1f);
    }

    void Update()
    {
        var i = IllariController.Instancia;
        if (!Activa || usada || i == null) return;
        if (luz != null) luz.intensity = 5f + Mathf.Sin(Time.time * 3f) * 1.2f;
        Vector3 d = i.transform.position - transform.position;
        if (new Vector2(d.x, d.z).magnitude > radio || Mathf.Abs(d.y) > 2f || i.Actual == IllariController.Estado.Golpeada) return;
        usada = true;
        StartCoroutine(Salir(i));
    }

    IEnumerator Salir(IllariController i)
    {
        i.Cinematica(true);
        i.Gesto("Celebrar");
        yield return new WaitForSeconds(1.2f);
        if (LevelManager.Instancia != null) LevelManager.Instancia.Completar();
    }
}
