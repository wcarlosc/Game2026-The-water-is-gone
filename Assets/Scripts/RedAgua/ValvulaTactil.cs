using System;
using UnityEngine;
using UnityEngine.InputSystem;

// Válvula que se gira con ritmo. Deprisa sube la tensión; si llega al umbral, golpe de ariete.
public class ValvulaTactil : Interactuable
{
    public string nombre = "A";
    public Transform volante;
    public Transform tubo;
    [Range(0f, 1f)] public float apertura = 1f;
    public float umbral = 1f;
    public float rapido = 0.75f;
    public float suave = 0.30f;

    public float Tension { get; private set; }
    public bool Cerrada => apertura <= 0.001f;
    public bool Abierta => apertura >= 0.999f;

    public event Action<ValvulaTactil> AlCerrar;
    public event Action<ValvulaTactil> AlAbrir;
    public event Action<ValvulaTactil> AlAriete;
    public event Action<ValvulaTactil> AlAgarrar;

    IllariController quien;
    AudioSource bramido, chirrido;
    Vector3 tuboPos;
    bool avisoCerrada, avisoAbierta;
    float gotas;

    public override string Aviso => "Agarrar válvula " + nombre;

    void Start()
    {
        bramido = SonidoSintetico.Bucle(transform, SonidoSintetico.Bramido, 0f);
        chirrido = SonidoSintetico.Bucle(transform, SonidoSintetico.Chirrido, 0f);
        if (tubo != null) tuboPos = tubo.localPosition;
        avisoCerrada = Cerrada;
        avisoAbierta = Abierta;
        gesto = "";
    }

    public override void Interactuar(IllariController q)
    {
        quien = q;
        q.Agarrar(transform.position);
        if (CamaraIllari.Instancia != null) CamaraIllari.Instancia.Encuadre(-1.1f, -4f);
        AlAgarrar?.Invoke(this);
    }

    void Soltar()
    {
        if (quien != null) quien.Soltar();
        quien = null;
        if (CamaraIllari.Instancia != null) CamaraIllari.Instancia.Encuadre(0f, 0f);
        if (HUDPueblo.Instancia != null) HUDPueblo.Instancia.OcultarValvula();
    }

    // Gira v vueltas/s (negativo = cerrar) durante dt. Separado de la entrada para poder probarlo.
    public void Girar(float v, float dt)
    {
        float m = Mathf.Abs(v);
        bool tope = (v < 0f && Cerrada) || (v > 0f && Abierta);
        if (!tope) Tension += (m > suave + 0.001f ? (m - suave) * 2.5f : -0.60f) * dt;
        else Tension -= 0.6f * dt;
        Tension = Mathf.Max(0f, Tension);
        apertura = Mathf.Clamp01(apertura + v * dt);
        if (volante != null && !tope) volante.Rotate(0f, 0f, v * 360f * dt, Space.Self);

        if (Tension >= umbral)
        {
            apertura = Mathf.Clamp01(apertura - 0.25f * Mathf.Sign(v));
            Tension = 0.3f;
            if (CamaraIllari.Instancia != null) CamaraIllari.Instancia.Sacudir(0.5f, 0.6f);
            SonidoSintetico.Sonar(SonidoSintetico.Golpe, transform.position, 1f, 0.7f);
            AlAriete?.Invoke(this);
        }
        if (!Cerrada) avisoCerrada = false;
        if (!Abierta) avisoAbierta = false;
        if (Cerrada && !avisoCerrada) { avisoCerrada = true; Hecho(); AlCerrar?.Invoke(this); }
        if (Abierta && !avisoAbierta) { avisoAbierta = true; Hecho(); AlAbrir?.Invoke(this); }
    }

    void Hecho()
    {
        SonidoSintetico.Sonar(SonidoSintetico.Campana, transform.position, 0.8f);
        if (HUDPueblo.Instancia != null && Tension > 0.55f) HUDPueblo.Instancia.Mensaje("¡Suavecito!", 1.4f);
        Soltar();
    }

    protected override void Update()
    {
        base.Update();
        float v = 0f;
        if (quien != null)
        {
            if (quien.Actual != IllariController.Estado.Agarrada) { Soltar(); }
            else
            {
                var kb = Keyboard.current;
                var gp = Gamepad.current;
                bool sal = false;
                if (kb != null)
                {
                    float s = kb.leftShiftKey.isPressed ? suave : rapido;
                    if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) v -= s;
                    if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) v += s;
                    sal = kb.eKey.wasPressedThisFrame;
                }
                if (gp != null)
                {
                    v += (gp.rightTrigger.ReadValue() - gp.leftTrigger.ReadValue()) * rapido;
                    sal |= gp.buttonWest.wasPressedThisFrame || gp.buttonEast.wasPressedThisFrame;
                }
                if (sal && Time.frameCount != frameAgarre) Soltar();
            }
        }
        if (quien != null) Girar(v, Time.deltaTime);
        else Tension = Mathf.Max(0f, Tension - 0.6f * Time.deltaTime);

        if (quien != null && HUDPueblo.Instancia != null) HUDPueblo.Instancia.Valvula(apertura, Tension / umbral, PuntoAviso);

        bool gira = quien != null && Mathf.Abs(v) > 0.01f && !(v < 0 && Cerrada) && !(v > 0 && Abierta);
        if (bramido != null) { bramido.volume = Mathf.Lerp(bramido.volume, Mathf.Clamp01(Tension / umbral) * 0.9f, 8f * Time.deltaTime); bramido.pitch = 0.9f + Tension * 0.5f; }
        if (chirrido != null) { chirrido.volume = Mathf.Lerp(chirrido.volume, gira ? 0.35f : 0f, 12f * Time.deltaTime); chirrido.pitch = 0.8f + apertura * 0.5f; }
        if (tubo != null) tubo.localPosition = tuboPos + UnityEngine.Random.insideUnitSphere * Tension * 0.03f;
        if (gira && (gotas += Time.deltaTime) > 0.35f) { gotas = 0f; EfectosAgua.Salpicar(transform.position, 3, 1.2f, new Color(0.7f, 0.97f, 1f, 0.9f)); }
    }

    int frameAgarre = -1;
    void LateUpdate() { if (quien == null) frameAgarre = Time.frameCount + 1; }
}
