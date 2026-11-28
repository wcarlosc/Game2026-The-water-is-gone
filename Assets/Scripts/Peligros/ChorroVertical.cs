using UnityEngine;

// Ascensor de agua: enciende y apaga, y eleva a Illari.
public class ChorroVertical : MonoBehaviour
{
    public float encendido = 1.8f, apagado = 1.8f, altura = 3.2f, radio = 0.8f;
    public bool activo = true;

    ParticleSystem chorro, niebla;
    AudioSource sonido;
    bool puesto;

    void Start()
    {
        chorro = EfectosAgua.Surtidor(transform, 8f, 190);
        var m = chorro.main;
        m.startLifetime = 0.9f;
        var s = chorro.shape;
        s.angle = 5f;
        s.radius = 0.25f;
        niebla = EfectosAgua.Niebla(transform, 0.8f, 6f);
        niebla.transform.localPosition = Vector3.up * altura;
        sonido = SonidoSintetico.Bucle(transform, SonidoSintetico.Agua, 0f);
    }

    public void Apagar() { activo = false; }

    void Update()
    {
        bool on = activo && Time.time % (encendido + apagado) < encendido;
        if (on != puesto)
        {
            puesto = on;
            if (on) { chorro.Play(); niebla.Play(); } else { chorro.Stop(); niebla.Stop(); }
            sonido.volume = on ? 0.5f : 0f;
        }
        var i = IllariController.Instancia;
        if (!on || i == null) return;
        Vector3 d = i.transform.position - transform.position;
        float plano = new Vector2(d.x, d.z).magnitude;
        if (plano > radio || d.y < -0.5f || d.y > altura) return;
        i.Elevar(Mathf.Lerp(6f, 1f, d.y / altura));
    }
}
