using UnityEngine;
using UnityEngine.InputSystem;

// Cámara en tercera persona para los niveles del pueblo: cerca, detrás y un poco elevada.
public class CamaraIllari : MonoBehaviour
{
    public static CamaraIllari Instancia { get; private set; }

    public Transform objetivo;
    public Vector3 desplazamiento = new Vector3(0f, 0.95f, 0f);
    public float distancia = 3.8f;
    public float distanciaMin = 1.8f, distanciaMax = 6.5f;
    public float fov = 52f;
    public float sensibilidadRaton = 0.12f;
    public float sensibilidadMando = 140f;
    public float inclinacionMin = -18f, inclinacionMax = 50f;
    public float inclinacionInicial = 12f;
    public float radio = 0.22f;
    public LayerMask capas = ~0;

    Camera cam;
    float yaw, pitch, distActual, fovExtra, distExtra, objFov, objDist;
    float sacFuerza, sacHasta, sacDur;
    Vector3 pivote;
    readonly RaycastHit[] hits = new RaycastHit[16];

    void Awake() { Instancia = this; cam = GetComponent<Camera>(); }
    void OnDestroy() { if (Instancia == this) { Instancia = null; Cursor.lockState = CursorLockMode.None; Cursor.visible = true; } }

    void Start()
    {
        pitch = inclinacionInicial;
        distActual = distancia;
        if (objetivo != null) { yaw = objetivo.eulerAngles.y; pivote = objetivo.position + desplazamiento; }
        Bloquear(true);
    }

    // Persecuciones, plazas, válvulas: cambia encuadre con suavidad.
    public void Encuadre(float masDistancia, float masFov) { objDist = masDistancia; objFov = masFov; }

    public void Sacudir(float fuerza, float duracion) { sacFuerza = fuerza; sacDur = duracion; sacHasta = Time.time + duracion; }

    public void Apuntar(float nuevoYaw, float nuevoPitch) { yaw = nuevoYaw; pitch = nuevoPitch; }

    void LateUpdate()
    {
        if (objetivo == null) return;
        Vector2 m = Vector2.zero;
        var raton = Mouse.current;
        if (raton != null)
        {
            if (Cursor.lockState == CursorLockMode.Locked) m += raton.delta.ReadValue() * sensibilidadRaton;
            else if (raton.leftButton.wasPressedThisFrame) Bloquear(true);
            float rueda = raton.scroll.ReadValue().y;
            if (Mathf.Abs(rueda) > 0.01f) distancia = Mathf.Clamp(distancia - Mathf.Sign(rueda) * 0.4f, distanciaMin, distanciaMax);
        }
        var gp = Gamepad.current;
        if (gp != null) m += gp.rightStick.ReadValue() * sensibilidadMando * Time.deltaTime;
        var kb = Keyboard.current;
        if (kb != null && kb.escapeKey.wasPressedThisFrame) Bloquear(false);
        if (Time.timeScale == 0f) m = Vector2.zero;

        yaw += m.x;
        pitch = Mathf.Clamp(pitch - m.y, inclinacionMin, inclinacionMax);
        distExtra = Mathf.Lerp(distExtra, objDist, 1f - Mathf.Exp(-3f * Time.deltaTime));
        fovExtra = Mathf.Lerp(fovExtra, objFov, 1f - Mathf.Exp(-3f * Time.deltaTime));

        Vector3 destino = objetivo.position + desplazamiento;
        pivote = new Vector3(destino.x, Mathf.Lerp(pivote.y, destino.y, 1f - Mathf.Exp(-12f * Time.deltaTime)), destino.z);
        if (Mathf.Abs(pivote.y - destino.y) > 3f) pivote = destino;

        Quaternion rot = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 atras = rot * Vector3.back;
        float quiere = Mathf.Max(1.2f, distancia + distExtra);
        float libre = quiere;
        int n = Physics.SphereCastNonAlloc(pivote, radio, atras, hits, quiere, capas, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < n; i++)
        {
            if (hits[i].collider.transform.IsChildOf(objetivo)) continue;
            if (hits[i].distance <= 0f) continue;
            libre = Mathf.Min(libre, Mathf.Max(hits[i].distance, 0.5f));
        }
        distActual = Mathf.Lerp(distActual, libre, libre < distActual ? 1f - Mathf.Exp(-30f * Time.deltaTime) : 1f - Mathf.Exp(-4f * Time.deltaTime));

        Vector3 pos = pivote + atras * distActual;
        if (Time.time < sacHasta && sacDur > 0f)
            pos += Random.insideUnitSphere * sacFuerza * ((sacHasta - Time.time) / sacDur) * 0.4f;
        transform.SetPositionAndRotation(pos, rot);
        if (cam != null) cam.fieldOfView = fov + fovExtra;
    }

    public static void Bloquear(bool si)
    {
        Cursor.lockState = si ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !si;
    }
}
