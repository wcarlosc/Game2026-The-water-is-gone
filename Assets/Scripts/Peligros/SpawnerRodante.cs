using System.Collections;
using UnityEngine;

// Suelta su bidón, que rueda cuesta abajo (en su +Z local) y vuelve arriba. Se salta; tocarlo es un choque.
public class SpawnerRodante : MonoBehaviour
{
    [Tooltip("Bidón de la escena que espera arriba y cae.")]
    public Transform bidon;
    public AudioSource sonido;
    public float cada = 6f, velocidad = 4f, recorrido = 18f, ancho = 5f;
    public float radioBidon = 0.32f;
    [Tooltip("Segundos que el bidón tiembla arriba antes de caer.")]
    public float aviso = 1f;
    [Tooltip("Dónde espera: metros hacia atrás y hacia arriba del punto de caída.")]
    public Vector2 apoyo = new Vector2(0.37f, 0.12f);
    public bool activo = true;
    public LayerMask suelo = ~0;

    const float MedioBidon = 0.47f;
    float lado;

    IEnumerator Start()
    {
        Colocar();
        yield return new WaitForSeconds(2f);
        while (activo)
        {
            float inicio = Time.time;
            yield return Rodar();
            bidon.gameObject.SetActive(false);
            if (!activo) yield break;
            Colocar();
            yield return new WaitForSeconds(Mathf.Max(0.5f, cada - (Time.time - inicio)));
        }
        bidon.gameObject.SetActive(false);
    }

    Vector3 Espera => transform.position + transform.right * lado - transform.forward * apoyo.x + Vector3.up * apoyo.y;

    // Deja el bidón arriba, quieto, en un punto distinto del andamio.
    void Colocar()
    {
        lado = Random.Range(-ancho / 2f + MedioBidon, ancho / 2f - MedioBidon);
        bidon.SetPositionAndRotation(Espera, transform.rotation);
        bidon.gameObject.SetActive(true);
    }

    IEnumerator Rodar()
    {
        // Tiembla arriba para avisar y después rueda.
        Vector3 espera = Espera;
        for (float t = 0; t < aviso; t += Time.deltaTime)
        {
            bidon.position = espera + Random.insideUnitSphere * 0.035f * (t / aviso);
            yield return null;
        }
        sonido.Play();

        float y = espera.y, vy = 0f;
        for (float d = -apoyo.x; d < recorrido; d += velocidad * Time.deltaTime)
        {
            Vector3 q = transform.position + transform.right * lado + transform.forward * d;
            vy -= 12f * Time.deltaTime;
            y += vy * Time.deltaTime;
            if (Physics.Raycast(new Vector3(q.x, transform.position.y + 1.5f, q.z), Vector3.down, out var h, 14f, suelo, QueryTriggerInteraction.Ignore)
                && y < h.point.y + radioBidon)
            {
                y = h.point.y + radioBidon;
                vy = vy < -2.5f ? -vy * 0.3f : 0f;
            }
            bidon.position = new Vector3(q.x, y, q.z);
            bidon.Rotate(velocidad / radioBidon * Mathf.Rad2Deg * Time.deltaTime, 0, 0, Space.Self);
            var i = IllariController.Instancia;
            if (i != null)
            {
                Vector3 l = Quaternion.Inverse(transform.rotation) * (i.transform.position - bidon.position);
                if (Mathf.Abs(l.x) < 0.75f && Mathf.Abs(l.z) < 0.5f && l.y < 0.22f && l.y > -1.1f) i.Golpear(bidon.position);
            }
            yield return null;
        }
        EfectosAgua.Salpicar(bidon.position, 20, 3f, new Color(0.7f, 0.5f, 0.4f, 0.9f));
    }
}
