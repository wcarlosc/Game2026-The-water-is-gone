using UnityEngine;

// Disco ámbar que se enciende al pasar y guarda el punto de reaparición.
public class PuntoControl : MonoBehaviour
{
    public float radio = 2.5f;
    public Light luz;
    public Renderer disco;
    bool encendido;

    void Start() { if (luz != null) luz.intensity = 0f; }

    void Update()
    {
        var i = IllariController.Instancia;
        if (!encendido && i != null && Vector3.Distance(i.transform.position, transform.position) < radio)
        {
            encendido = true;
            i.FijarReaparicion(transform.position + Vector3.up * 0.15f);
            SonidoSintetico.Sonar(SonidoSintetico.Cuerda(784f), transform.position, 0.8f);
            SonidoSintetico.Sonar(SonidoSintetico.Cuerda(988f), transform.position, 0.6f);
        }
        if (luz != null) luz.intensity = Mathf.Lerp(luz.intensity, encendido ? 3f : 0f, 4f * Time.deltaTime);
    }
}
