using UnityEngine;

// Página de la bitácora (coleccionable opcional).
public class PaginaBitacora : MonoBehaviour
{
    public string titulo = "El casco";
    [TextArea] public string texto = "";
    Vector3 origen;

    void Start() { origen = transform.position; }

    void Update()
    {
        transform.position = origen + Vector3.up * Mathf.Sin(Time.time * 2f) * 0.08f;
        transform.Rotate(0f, 60f * Time.deltaTime, 0f, Space.World);
        var i = IllariController.Instancia;
        if (i == null || (i.transform.position + Vector3.up * 0.5f - transform.position).sqrMagnitude > 1f) return;
        AudioManager.Instancia.SonarBateria();
        HUDPueblo.Instancia?.Pagina(titulo, texto);
        Destroy(gameObject);
    }
}
