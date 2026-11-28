using UnityEngine;

// Volumen de agua que empuja en su +Z local. Puede latir (fuerte / débil).
[RequireComponent(typeof(BoxCollider))]
public class Corriente : MonoBehaviour
{
    public float fuerza = 1.5f;
    public bool late;
    public float tiempoFuerte = 2.5f, tiempoDebil = 1.5f, factorDebil = 0.25f;
    [Range(0f, 1f)] public float factor = 1f;

    BoxCollider caja;
    public bool Fuerte => !late || (Time.time % (tiempoFuerte + tiempoDebil)) < tiempoFuerte;
    public float Velocidad => fuerza * factor * (Fuerte ? 1f : factorDebil);

    void Awake() { caja = GetComponent<BoxCollider>(); caja.isTrigger = true; }

    void Update()
    {
        var i = IllariController.Instancia;
        if (i == null) return;
        Vector3 l = transform.InverseTransformPoint(i.transform.position + Vector3.up * 0.1f) - caja.center;
        if (Mathf.Abs(l.x) > caja.size.x / 2 || Mathf.Abs(l.y) > caja.size.y / 2 || Mathf.Abs(l.z) > caja.size.z / 2) return;
        i.Resbalar(0.25f);
        if (Velocidad > 0.02f && i.Actual != IllariController.Estado.Agarrada) i.Empujar(transform.forward * Velocidad);
    }

    void OnDrawGizmos()
    {
        Gizmos.color = new Color(0.2f, 0.8f, 0.9f);
        Gizmos.DrawRay(transform.position, transform.forward * 2f);
    }
}
