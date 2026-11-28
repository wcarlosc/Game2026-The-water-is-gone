using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Movimiento en tercera persona para la vizcacha (relativo a la cámara).
/// WASD / stick izq: mover · Shift / gatillo der: correr · Espacio / A: saltar
/// Acciones: E Interactuar · F Palanca · Q Recoger · R Revisar · T Saludar
///           C Celebrar · H AjustarCasco · X RecibirDano · Z Derrota
/// Mando: Cuadrado/X Interactuar · Triángulo/Y Recoger · Círculo/B Saludar
/// </summary>
[RequireComponent(typeof(CharacterController))]
public class VizcachaTerceraPersona : MonoBehaviour
{
    [Header("Referencias")]
    public Transform camara;
    public Animator animator;

    [Header("Movimiento")]
    public float velocidadCaminar = 1.8f;
    public float velocidadCorrer = 4.5f;
    public float velocidadGiro = 720f;
    public float aceleracion = 12f;

    [Header("Salto y gravedad")]
    public float fuerzaSalto = 5.5f;
    public float gravedad = -20f;

    CharacterController cc;
    float velocidadActual;
    float velY;

    static readonly int hashVelocidad = Animator.StringToHash("Velocidad");
    static readonly int hashTagAccion = Animator.StringToHash("Accion");

    struct AccionTecla { public Key tecla; public string trigger; public AccionTecla(Key k, string t) { tecla = k; trigger = t; } }

    static readonly AccionTecla[] accionesTeclado =
    {
        new AccionTecla(Key.E, "Interactuar"),
        new AccionTecla(Key.F, "Palanca"),
        new AccionTecla(Key.Q, "Recoger"),
        new AccionTecla(Key.R, "Revisar"),
        new AccionTecla(Key.T, "Saludar"),
        new AccionTecla(Key.C, "Celebrar"),
        new AccionTecla(Key.H, "AjustarCasco"),
        new AccionTecla(Key.X, "RecibirDano"),
        new AccionTecla(Key.Z, "Derrota"),
    };

    void Awake()
    {
        cc = GetComponent<CharacterController>();
        if (animator == null) animator = GetComponentInChildren<Animator>();
        if (camara == null && Camera.main != null) camara = Camera.main.transform;
    }

    bool EnAccion()
    {
        if (animator == null) return false;
        if (animator.IsInTransition(0)) return animator.GetNextAnimatorStateInfo(0).tagHash == hashTagAccion;
        return animator.GetCurrentAnimatorStateInfo(0).tagHash == hashTagAccion;
    }

    void Disparar(string trigger)
    {
        if (animator == null || EnAccion() || !cc.isGrounded) return;
        animator.SetTrigger(trigger);
    }

    void Update()
    {
        Vector2 entrada = Vector2.zero;
        bool correr = false, saltar = false;

        var kb = Keyboard.current;
        if (kb != null)
        {
            if (kb.wKey.isPressed || kb.upArrowKey.isPressed) entrada.y += 1f;
            if (kb.sKey.isPressed || kb.downArrowKey.isPressed) entrada.y -= 1f;
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) entrada.x += 1f;
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) entrada.x -= 1f;
            correr = kb.leftShiftKey.isPressed;
            saltar = kb.spaceKey.wasPressedThisFrame;
            foreach (var a in accionesTeclado)
                if (kb[a.tecla].wasPressedThisFrame) Disparar(a.trigger);
        }

        var gp = Gamepad.current;
        if (gp != null)
        {
            Vector2 stick = gp.leftStick.ReadValue();
            if (stick.sqrMagnitude > entrada.sqrMagnitude) entrada = stick;
            correr |= gp.rightTrigger.isPressed || gp.leftStickButton.isPressed;
            saltar |= gp.buttonSouth.wasPressedThisFrame;
            if (gp.buttonWest.wasPressedThisFrame) Disparar("Interactuar");
            if (gp.buttonNorth.wasPressedThisFrame) Disparar("Recoger");
            if (gp.buttonEast.wasPressedThisFrame) Disparar("Saludar");
        }

        // Durante una acción la vizcacha se queda quieta
        bool bloqueado = EnAccion();
        if (bloqueado) { entrada = Vector2.zero; saltar = false; }

        entrada = Vector2.ClampMagnitude(entrada, 1f);

        Vector3 adelante = Vector3.forward;
        if (camara != null)
        {
            adelante = Vector3.ProjectOnPlane(camara.forward, Vector3.up);
            if (adelante.sqrMagnitude < 0.0001f) adelante = Vector3.ProjectOnPlane(camara.up, Vector3.up);
            adelante.Normalize();
        }
        Vector3 derecha = Vector3.Cross(Vector3.up, adelante);
        Vector3 direccion = adelante * entrada.y + derecha * entrada.x;

        float objetivo = (correr ? velocidadCorrer : velocidadCaminar) * direccion.magnitude;
        float acel = bloqueado ? aceleracion * 3f : aceleracion;
        velocidadActual = Mathf.MoveTowards(velocidadActual, objetivo, acel * Time.deltaTime);

        if (direccion.sqrMagnitude > 0.001f)
        {
            Quaternion rot = Quaternion.LookRotation(direccion);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, rot, velocidadGiro * Time.deltaTime);
        }

        if (cc.isGrounded)
        {
            velY = -2f;
            if (saltar) velY = fuerzaSalto;
        }
        velY += gravedad * Time.deltaTime;

        Vector3 movimiento = (direccion.sqrMagnitude > 0.001f ? direccion.normalized : transform.forward) * velocidadActual;
        movimiento.y = velY;
        cc.Move(movimiento * Time.deltaTime);

        if (animator != null)
            animator.SetFloat(hashVelocidad, velocidadActual, 0.08f, Time.deltaTime);
    }
}
