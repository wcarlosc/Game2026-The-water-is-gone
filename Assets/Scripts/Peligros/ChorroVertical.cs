using UnityEngine;

// Ascensor de agua: enciende y apaga, y eleva a Illari.
public class ChorroVertical : MonoBehaviour
{
    public float encendido = 1.8f, apagado = 1.8f, altura = 3.2f, radio = 0.8f;
    public bool activo = true;

    [Header("Objetos de la escena")]
    public ParticleSystem chorro;
    public ParticleSystem niebla;
    public AudioSource sonido;

    bool puesto;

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
