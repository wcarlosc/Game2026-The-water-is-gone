using System.Collections;
using UnityEngine;

// Suelta bidones que ruedan cuesta abajo (en su +Z local). Se saltan; tocarlos es un choque.
public class SpawnerRodante : MonoBehaviour
{
    public GameObject modelo;
    public float cada = 6f, velocidad = 4f, recorrido = 18f, ancho = 5f;
    public float radioBidon = 0.32f;
    public bool activo = true;
    public LayerMask suelo = ~0;

    IEnumerator Start()
    {
        yield return new WaitForSeconds(2f);
        while (true)
        {
            if (activo && modelo != null) StartCoroutine(Rodar());
            yield return new WaitForSeconds(cada);
        }
    }

    IEnumerator Rodar()
    {
        float lado = Random.Range(-ancho / 2f, ancho / 2f);
        Vector3 p = transform.position + transform.right * lado;
        var raiz = new GameObject("Bidon");
        raiz.transform.SetPositionAndRotation(p, transform.rotation);
        var m = Instantiate(modelo, raiz.transform);
        foreach (var c in m.GetComponentsInChildren<Collider>()) Destroy(c);
        foreach (var t in m.GetComponentsInChildren<Transform>()) t.gameObject.isStatic = false;
        m.transform.localRotation = Quaternion.Euler(0, 0, 90);
        m.transform.localPosition = new Vector3(0.47f, 0f, 0f);
        SonidoSintetico.Bucle(raiz.transform, SonidoSintetico.Bramido, 0.35f).pitch = 1.6f;

        float y = p.y, vy = 0f;
        for (float d = 0; d < recorrido; d += velocidad * Time.deltaTime)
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
            raiz.transform.position = new Vector3(q.x, y, q.z);
            raiz.transform.Rotate(velocidad / radioBidon * Mathf.Rad2Deg * Time.deltaTime, 0, 0, Space.Self);
            var i = IllariController.Instancia;
            if (i != null)
            {
                Vector3 l = Quaternion.Inverse(transform.rotation) * (i.transform.position - raiz.transform.position);
                if (Mathf.Abs(l.x) < 0.75f && Mathf.Abs(l.z) < 0.5f && l.y < 0.22f && l.y > -1.1f) i.Golpear(raiz.transform.position);
            }
            yield return null;
        }
        EfectosAgua.Salpicar(raiz.transform.position, 20, 3f, new Color(0.7f, 0.5f, 0.4f, 0.9f));
        Destroy(raiz);
    }
}
