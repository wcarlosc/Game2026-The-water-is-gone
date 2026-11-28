using UnityEngine;

// Punto que recibe agua: se vuelve un surtidor, suena su nota y refleja luz cian.
public class Regadera : MonoBehaviour
{
    public float nota = 523f;
    public float velocidad = 5f;
    public Transform boca;
    [Tooltip("Planta seca que se endereza cuando llega el agua.")]
    public Transform planta;
    public GameObject arcoiris;

    public bool Activa { get; private set; }

    ParticleSystem agua, niebla;
    Light luz;
    float plantaT;

    void Start()
    {
        if (boca == null) boca = transform;
        agua = EfectosAgua.Surtidor(boca, velocidad, 110);
        niebla = EfectosAgua.Niebla(boca, 0.7f, 7f);
        niebla.transform.localPosition = Vector3.up * 0.8f;
        luz = EfectosAgua.Luz(boca, Vector3.up * 0.9f, EfectosAgua.Cian, 5.5f, 0f);
        if (arcoiris != null) arcoiris.SetActive(false);
        if (planta != null) planta.localRotation = Quaternion.Euler(0, planta.localEulerAngles.y, 62f);
    }

    public void Activar()
    {
        if (Activa) return;
        Activa = true;
        agua.Play();
        niebla.Play();
        SonidoSintetico.Sonar(SonidoSintetico.Cuerda(nota), transform.position, 1f);
        SonidoSintetico.Bucle(boca, SonidoSintetico.Agua, 0.35f);
        EfectosAgua.Salpicar(boca.position, 30, 4f, new Color(0.7f, 0.97f, 1f, 0.95f));
        if (arcoiris != null) arcoiris.SetActive(true);
    }

    void Update()
    {
        if (!Activa) return;
        luz.intensity = Mathf.Lerp(luz.intensity, 4.5f + Mathf.Sin(Time.time * 6f) * 0.5f, 2f * Time.deltaTime);
        if (planta != null && plantaT < 1f)
        {
            plantaT = Mathf.Min(1f, plantaT + Time.deltaTime / 3f);
            planta.localRotation = Quaternion.Euler(0, planta.localEulerAngles.y, Mathf.Lerp(62f, 0f, Mathf.SmoothStep(0, 1, plantaT)));
        }
        // Mojarse es un juguete: da un empujoncito hacia fuera y resbala un poco.
        var i = IllariController.Instancia;
        if (i == null) return;
        Vector3 d = i.transform.position - transform.position;
        d.y = 0f;
        if (d.magnitude < 1.1f) i.Resbalar(0.8f);
    }
}
