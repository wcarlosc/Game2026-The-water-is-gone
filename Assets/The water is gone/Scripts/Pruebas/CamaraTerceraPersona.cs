using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Cámara orbital en tercera persona.
/// Ratón / stick der: girar · Rueda: zoom · Esc: soltar cursor · Clic: volver a capturarlo
/// </summary>
public class CamaraTerceraPersona : MonoBehaviour
{
    public Transform objetivo;
    public Vector3 desplazamientoObjetivo = new Vector3(0f, 0.7f, 0f);

    [Header("Distancia")]
    public float distancia = 3.5f;
    public float distanciaMin = 1.5f;
    public float distanciaMax = 7f;

    [Header("Rotación")]
    public float sensibilidadRaton = 0.12f;
    public float sensibilidadGamepad = 140f;
    public float inclinacionMin = -15f;
    public float inclinacionMax = 70f;

    [Header("Colisión")]
    public float radioColision = 0.2f;
    public LayerMask capasColision = ~0;

    float yaw;
    float pitch = 18f;
    float distanciaActual;

    void Start()
    {
        if (objetivo != null) yaw = objetivo.eulerAngles.y;
        distanciaActual = distancia;
        BloquearCursor(true);
    }

    void LateUpdate()
    {
        if (objetivo == null) return;

        Vector2 mirar = Vector2.zero;
        var raton = Mouse.current;
        if (raton != null)
        {
            if (Cursor.lockState == CursorLockMode.Locked) mirar += raton.delta.ReadValue() * sensibilidadRaton;
            else if (raton.leftButton.wasPressedThisFrame) BloquearCursor(true);

            float rueda = raton.scroll.ReadValue().y;
            if (Mathf.Abs(rueda) > 0.01f)
                distancia = Mathf.Clamp(distancia - Mathf.Sign(rueda) * 0.5f, distanciaMin, distanciaMax);
        }

        var gp = Gamepad.current;
        if (gp != null) mirar += gp.rightStick.ReadValue() * sensibilidadGamepad * Time.deltaTime;

        var kb = Keyboard.current;
        if (kb != null && kb.escapeKey.wasPressedThisFrame) BloquearCursor(false);

        yaw += mirar.x;
        pitch = Mathf.Clamp(pitch - mirar.y, inclinacionMin, inclinacionMax);

        Quaternion rot = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 pivote = objetivo.position + desplazamientoObjetivo;
        Vector3 haciaAtras = rot * Vector3.back;

        // Evita que la cámara atraviese paredes (ignora los colliders del propio jugador)
        float distanciaLibre = distancia;
        var hits = Physics.SphereCastAll(pivote, radioColision, haciaAtras, distancia, capasColision, QueryTriggerInteraction.Ignore);
        foreach (var h in hits)
        {
            if (h.collider.transform.IsChildOf(objetivo.root)) continue;
            distanciaLibre = Mathf.Min(distanciaLibre, Mathf.Max(h.distance, 0.3f));
        }

        float t = distanciaLibre < distanciaActual ? 1f : 1f - Mathf.Exp(-6f * Time.deltaTime);
        distanciaActual = Mathf.Lerp(distanciaActual, distanciaLibre, t);

        transform.SetPositionAndRotation(pivote + haciaAtras * distanciaActual, rot);
    }

    void BloquearCursor(bool bloquear)
    {
        Cursor.lockState = bloquear ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !bloquear;
    }
}
