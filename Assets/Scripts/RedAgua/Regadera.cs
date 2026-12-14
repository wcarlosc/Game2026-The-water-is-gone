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
    [Tooltip("Murmullo continuo del agua. 0 = sin sonido.")]
    [Range(0f, 1f)] public float volumenAgua = 0.35f;

    public bool Activa { get; private set; }

    [Header("Objetos de la escena")]
    public ParticleSystem agua;
    public ParticleSystem niebla;
    public Light luz;
    public AudioSource sonido;

    float plantaT;

    void Start()
    {
        if (boca == null) boca = transform;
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
        if (volumenAgua > 0f) { sonido.volume = volumenAgua; sonido.Play(); }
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
