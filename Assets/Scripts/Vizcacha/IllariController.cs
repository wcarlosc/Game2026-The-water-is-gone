using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

// Illari, la vizcacha (niveles 3+): caminar, correr, saltar, ser empujada por el agua y reaparecer.
[RequireComponent(typeof(CharacterController))]
public class IllariController : MonoBehaviour
{
    public static IllariController Instancia { get; private set; }

    [Header("Referencias")]
    public Transform camara;
    public Animator animator;
    public Transform visual;
    public ParticleSystem polvo;

    [Header("Movimiento")]
    public float velocidadCaminar = 2.5f;
    public float velocidadCorrer = 4.5f;
    public float velocidadGiro = 720f;
    public float aceleracion = 22f;
    [Range(0f, 1f)] public float controlAire = 0.6f;

    [Header("Salto")]
    public float fuerzaSalto = 5.5f;
    public float gravedad = -20f;
    public float coyote = 0.12f;
    public float buffer = 0.12f;

    [Header("Energía")]
    public float gastoPorSegundo = 0.014f;

    public enum Estado { Libre, Agarrada, Golpeada, Cinematica }
    public Estado Actual { get; private set; }
    public bool EnSuelo => cc.isGrounded;
    public bool Anclada { get; set; }
    public Vector3 Reaparicion { get; private set; }

    CharacterController cc;
    Vector3 velH;
    float velY, tCoyote, tBuffer, invulnerable, aplaste = 1f, velVisual;
    Vector3 empuje;
    float ascenso, resbalar;
    bool estabaSuelo;
    Quaternion mirarA;
    bool mirarFijo;

    static readonly int hashVelocidad = Animator.StringToHash("Velocidad");
    static readonly int hashAccion = Animator.StringToHash("Accion");

    void Awake()
    {
        Instancia = this;
        cc = GetComponent<CharacterController>();
        if (animator == null) animator = GetComponentInChildren<Animator>();
        Reaparicion = transform.position;
    }

    void Start()
    {
        if (camara == null && Camera.main != null) camara = Camera.main.transform;
    }

    void OnDestroy() { if (Instancia == this) Instancia = null; }

    // ---------------- lo que le hace el mundo ----------------
    public void Empujar(Vector3 velocidad) { empuje += velocidad; }
    public void Elevar(float velocidad) { ascenso = Mathf.Max(ascenso, velocidad); }
    public void Impulsar(float velocidad) { velY = velocidad; tCoyote = 0f; }
    public void Resbalar(float segundos = 0.2f) { resbalar = Mathf.Max(resbalar, segundos); }
    public void FijarReaparicion(Vector3 p) { Reaparicion = p; }

    public void Agarrar(Vector3 haciaDonde)
    {
        Actual = Estado.Agarrada;
        velH = Vector3.zero;
        Vector3 d = Vector3.ProjectOnPlane(haciaDonde - transform.position, Vector3.up);
        if (d.sqrMagnitude > 0.01f) { mirarA = Quaternion.LookRotation(d); mirarFijo = true; }
    }

    public void Soltar() { if (Actual == Estado.Agarrada) Actual = Estado.Libre; mirarFijo = false; }
    public void Cinematica(bool si) { Actual = si ? Estado.Cinematica : Estado.Libre; velH = Vector3.zero; }

    public void Gesto(string trigger)
    {
        if (animator != null && !EnGesto()) animator.SetTrigger(trigger);
    }

    bool EnGesto()
    {
        if (animator == null) return false;
        if (animator.IsInTransition(0)) return animator.GetNextAnimatorStateInfo(0).tagHash == hashAccion;
        return animator.GetCurrentAnimatorStateInfo(0).tagHash == hashAccion;
    }

    // Choque: resta puntaje, sacude y reaparece en el último punto de control.
    public void Golpear(Vector3 origen)
    {
        if (invulnerable > 0f || Actual == Estado.Golpeada || Actual == Estado.Cinematica) return;
        invulnerable = 2.6f;
        AudioManager.Instancia.SonarChoque();
        if (CamaraIllari.Instancia != null) CamaraIllari.Instancia.Sacudir(0.3f, 0.35f);
        bool sigue = LevelManager.Instancia == null || LevelManager.Instancia.RegistrarChoque(transform.position);
        StartCoroutine(RutinaGolpe(origen, sigue));
    }

    // Caída fuera del mapa: reaparece sin castigo.
    public void Recolocar() { if (Actual != Estado.Golpeada) StartCoroutine(RutinaGolpe(transform.position, true)); }

    IEnumerator RutinaGolpe(Vector3 origen, bool reaparecer)
    {
        Actual = Estado.Golpeada;
        Anclada = false;
        if (animator != null) animator.SetTrigger("RecibirDano");
        Vector3 fuera = Vector3.ProjectOnPlane(transform.position - origen, Vector3.up).normalized;
        velH = fuera * 3f;
        yield return new WaitForSeconds(0.55f);
        if (!reaparecer) yield break;
        var hud = HUDPueblo.Instancia;
        if (hud != null) hud.Iris(true);
        yield return new WaitForSeconds(0.35f);
        Teletransportar(Reaparicion);
        if (hud != null) hud.Iris(false);
        yield return new WaitForSeconds(0.25f);
        Actual = Estado.Libre;
    }

    public void Teletransportar(Vector3 p)
    {
        cc.enabled = false;
        transform.position = p;
        cc.enabled = true;
        velH = Vector3.zero;
        velY = 0f;
    }

    void Update()
    {
        if (invulnerable > 0f) invulnerable -= Time.deltaTime;
        var lm = LevelManager.Instancia;
        if (lm != null && !lm.Terminado && Actual != Estado.Cinematica)
            lm.ConsumirEnergia(gastoPorSegundo * (lm.Energia <= 3f ? 0.5f : 1f) * Time.deltaTime);

        Vector2 ent = Vector2.zero;
        bool correr = false, saltar = false;
        if (Actual == Estado.Libre && (lm == null || !lm.Terminado)) LeerEntrada(ref ent, ref correr, ref saltar);
        if (EnGesto() || Anclada) { ent = Vector2.zero; saltar = false; }
        ent = Vector2.ClampMagnitude(ent, 1f);

        Vector3 adelante = Vector3.forward;
        if (camara != null)
        {
            adelante = Vector3.ProjectOnPlane(camara.forward, Vector3.up);
            if (adelante.sqrMagnitude < 1e-4f) adelante = Vector3.ProjectOnPlane(camara.up, Vector3.up);
            adelante.Normalize();
        }
        Vector3 dir = adelante * ent.y + Vector3.Cross(Vector3.up, adelante) * ent.x;
        Vector3 objetivo = dir * (correr ? velocidadCorrer : velocidadCaminar);

        float ac = aceleracion;
        if (!cc.isGrounded) ac *= controlAire;
        if (resbalar > 0f) { resbalar -= Time.deltaTime; ac *= 0.45f; }
        if (Actual == Estado.Golpeada) ac *= 0.3f;
        velH = Vector3.MoveTowards(velH, objetivo, ac * Time.deltaTime);

        if (mirarFijo) transform.rotation = Quaternion.RotateTowards(transform.rotation, mirarA, velocidadGiro * Time.deltaTime);
        else if (dir.sqrMagnitude > 0.001f)
            transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(dir), velocidadGiro * Time.deltaTime);

        // Salto con tolerancia (coyote) y memoria (buffer)
        tCoyote = cc.isGrounded ? coyote : tCoyote - Time.deltaTime;
        tBuffer = saltar ? buffer : tBuffer - Time.deltaTime;
        if (cc.isGrounded && velY < 0f) velY = -3f;
        if (tBuffer > 0f && tCoyote > 0f)
        {
            velY = fuerzaSalto;
            tBuffer = tCoyote = 0f;
            aplaste = 1.15f;
        }
        velY += gravedad * Time.deltaTime;
        if (ascenso > 0f) { velY = Mathf.Max(velY, ascenso); ascenso = 0f; }

        if (Anclada) empuje = Vector3.zero;
        Vector3 mov = velH + empuje + Vector3.up * velY;
        empuje = Vector3.zero;
        if (cc.enabled) cc.Move(mov * Time.deltaTime);

        if (cc.isGrounded && !estabaSuelo && velY < -4f) aplaste = 0.82f;
        estabaSuelo = cc.isGrounded;
        if (transform.position.y < -12f) Recolocar();

        Visual();
    }

    void LeerEntrada(ref Vector2 ent, ref bool correr, ref bool saltar)
    {
        if (MisionTutorialUI.JuegoBloqueadoPorTutorial) return;
        var kb = Keyboard.current;
        if (kb != null)
        {
            if (kb.wKey.isPressed || kb.upArrowKey.isPressed) ent.y += 1f;
            if (kb.sKey.isPressed || kb.downArrowKey.isPressed) ent.y -= 1f;
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) ent.x += 1f;
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) ent.x -= 1f;
            correr = kb.leftShiftKey.isPressed;
            saltar = kb.spaceKey.wasPressedThisFrame;
            if (kb.tKey.wasPressedThisFrame) Gesto("Saludar");
        }
        var gp = Gamepad.current;
        if (gp != null)
        {
            Vector2 s = gp.leftStick.ReadValue();
            if (s.sqrMagnitude > ent.sqrMagnitude) ent = s;
            correr |= gp.rightTrigger.isPressed || gp.leftStickButton.isPressed;
            saltar |= gp.buttonSouth.wasPressedThisFrame;
        }
    }

    void Visual()
    {
        if (animator != null)
        {
            // El árbol de mezcla camina a 1,8; se remapea para que el pie no patine a 2,5.
            float v = velH.magnitude;
            float p = v <= velocidadCaminar ? v * 1.8f / velocidadCaminar : Mathf.Lerp(1.8f, 4.5f, (v - velocidadCaminar) / (velocidadCorrer - velocidadCaminar));
            animator.SetFloat(hashVelocidad, p, 0.08f, Time.deltaTime);
            animator.speed = !cc.isGrounded && Actual == Estado.Libre ? 0.25f : 1f;
        }
        if (visual != null)
        {
            aplaste = Mathf.SmoothDamp(aplaste, 1f, ref velVisual, 0.09f);
            visual.localScale = new Vector3(2f - aplaste, aplaste, 2f - aplaste);
        }
        if (polvo != null)
        {
            var e = polvo.emission;
            e.enabled = cc.isGrounded && velH.magnitude > 3f;
        }
    }
}
