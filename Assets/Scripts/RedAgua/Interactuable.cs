using System.Collections.Generic;
using UnityEngine;

// Base de todo lo que se acciona con E.
public abstract class Interactuable : MonoBehaviour
{
    public static readonly List<Interactuable> Todos = new List<Interactuable>();

    public string textoAviso = "Usar";
    public float radio = 1.9f;
    public Vector3 desfaseAviso = new Vector3(0f, 0.5f, 0f);
    [Tooltip("Animación de Illari: Interactuar, Palanca, Recoger, Revisar… Vacío = ninguna.")]
    public string gesto = "Interactuar";
    public bool habilitado = true;
    [Tooltip("Luz ámbar que señala que se puede usar.")]
    public Light luz;

    float intensidadLuz;
    Light destello;

    public virtual bool Disponible => habilitado && isActiveAndEnabled;
    public virtual string Aviso => textoAviso;
    public virtual Vector3 PuntoAviso => transform.position + desfaseAviso;
    public abstract void Interactuar(IllariController quien);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reiniciar() { Todos.Clear(); }

    protected virtual void Awake() { if (luz != null) intensidadLuz = luz.intensity; }
    protected virtual void OnEnable() { Todos.Add(this); }
    protected virtual void OnDisable() { Todos.Remove(this); }

    public virtual void Habilitar(bool si) { habilitado = si; }

    protected virtual void Update()
    {
        if (luz == null) return;
        float obj = Disponible ? intensidadLuz * (0.75f + 0.25f * Mathf.Sin(Time.time * 3.2f)) : 0f;
        luz.intensity = Mathf.Lerp(luz.intensity, obj, 1f - Mathf.Exp(-5f * Time.deltaTime));
    }

    public void Destacar(bool si)
    {
        if (si && destello == null) destello = EfectosAgua.Luz(transform, desfaseAviso, UIEstilo.Ambar, 3.5f, 6f);
        if (destello != null) destello.enabled = si;
    }
}
