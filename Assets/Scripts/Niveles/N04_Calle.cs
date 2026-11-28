using System.Collections;
using UnityEngine;

// Nivel 4 · Calle de la fuga: aislar la rotura (A y B) y abrir el desvío (C), sin golpes de ariete.
public class N04_Calle : MonoBehaviour
{
    [Header("Válvulas")]
    public ValvulaTactil a;
    public ValvulaTactil b;
    public ValvulaTactil c;

    [Header("Red")]
    public TramoAgua arriba;      // A → rotura
    public TramoAgua abajo;       // rotura → B
    public TramoAgua mercado;     // B → Mercado
    public TramoAgua desvio;      // C
    public JuntaDebil j1, j2, j3;

    [Header("Agua en la calle")]
    public Renderer lamina;
    public Renderer mojado;
    public Corriente corrienteBaja, corrienteMedia, corrienteAlta;
    public ParticleSystem[] rotura;
    public ParticleSystem[] retorno;
    public Light[] lucesRotura;
    [HideInInspector] public AudioSource rugido;
    public GameObject arcoiris;
    public ChorroBarredor barredor;
    public ChorroVertical vertical;
    public SpawnerRodante bidones;

    [Header("Ambiente")]
    public BalizaGiratoria baliza;
    public AmbientePueblo ambiente;
    public ZonaSalida salida;

    public bool Retorno => !c.Cerrada && !b.Cerrada;
    public bool Resuelto { get; private set; }
    public float Caudal => caudal;

    float caudal = 1f;
    MaterialPropertyBlock bloque;
    bool dijoToro, dijoSalida, dijoRetorno, aCerrada, reventoAlgo, dijoSubir;
    HUDPueblo Hud => HUDPueblo.Instancia;

    void Start()
    {
        bloque = new MaterialPropertyBlock();
        arriba.Fijar(1);
        abajo.Fijar(1);
        mercado.Fijar(0);
        desvio.Fijar(0);
        foreach (var r in retorno) r.Stop();
        rugido = SonidoSintetico.Bucle(rotura[0].transform, SonidoSintetico.Agua, 0.9f);
        rugido.maxDistance = 45f;
        a.AlAriete += v => Ariete(v, j3);
        b.AlAriete += v => Ariete(v, j1);
        c.AlAriete += v => Ariete(v, j2);
        a.AlCerrar += _ => StartCoroutine(CerroA());
        b.AlCerrar += _ => CerroB();
        c.AlAbrir += _ => AbrioC();
        a.AlAgarrar += _ => Hud?.Decir("Chaski", "Despacio. Shift es tu amigo.", 1.8f);
        b.AlAgarrar += _ => { if (!dijoToro) Hud?.Decir("Chaski", "Gira. Yo miro. Trabajo en equipo.", 2f); };
        StartCoroutine(Intro());
    }

    IEnumerator Intro()
    {
        yield return new WaitForSeconds(2.5f);
        Hud?.Decir("Illari", "Ay, mamita. Es un río.", 2.4f);
        Hud?.Objetivo("Aísla la rotura: cierra A (arriba) y B (abajo). Luego abre el desvío C.");
    }

    void Ariete(ValvulaTactil v, JuntaDebil j)
    {
        reventoAlgo = true;
        j.LanzarPulso(v.transform.position);
        if (dijoToro) return;
        dijoToro = true;
        Hud?.Decir("Chaski", "Detecto un toro. Corrijo: detecto presión. Corrijo: ¡corre!", 2.6f);
    }

    void CerroB()
    {
        mercado.Vaciar(8f);
        if (!a.Cerrada && !dijoSalida)
        {
            dijoSalida = true;
            Hud?.Decir("Chaski", "Cerraste la salida, no la entrada.", 2.8f);
            Hud?.Objetivo("El agua sigue viniendo de arriba: sube contra la corriente y cierra A.");
        }
        Comprobar();
    }

    IEnumerator CerroA()
    {
        if (aCerrada) yield break;
        aCerrada = true;
        arriba.Vaciar(9f);
        foreach (var r in rotura) r.Stop();
        if (rugido != null) StartCoroutine(Callar());
        if (arcoiris != null) arcoiris.SetActive(false);
        if (barredor != null) barredor.Apagar();
        if (vertical != null) vertical.Apagar();
        if (bidones != null) bidones.activo = false;
        baliza.Apagar();
        ambiente.Destello(0.35f, 2.5f);
        yield return new WaitForSeconds(1.8f);
        Hud?.Decir("Illari", "…Qué silencio.", 2.4f);
        for (int i = 0; i < 4; i++) { SonidoSintetico.Sonar(SonidoSintetico.Gota, rotura[0].transform.position, 0.9f, 0.9f + i * 0.08f); yield return new WaitForSeconds(0.6f); }
        Comprobar();
        if (!Resuelto)
            Hud?.Objetivo(b.Cerrada ? "Abre el desvío C, a media calle." : "Baja (la calle resbala) y cierra B antes de abrir el desvío C.");
    }

    IEnumerator Callar()
    {
        float v0 = rugido.volume;
        for (float t = 0; t < 1f; t += Time.deltaTime / 0.6f) { rugido.volume = Mathf.Lerp(v0, 0f, t); yield return null; }
        rugido.volume = 0f;
    }

    void AbrioC()
    {
        if (!b.Cerrada && !dijoRetorno)
        {
            dijoRetorno = true;
            Hud?.Decir("Chaski", "Le abriste la puerta de atrás.", 2.6f);
            Hud?.Objetivo("El agua vuelve por abajo: cierra B.");
        }
        Comprobar();
    }

    void Comprobar()
    {
        if (Resuelto || !a.Cerrada || !b.Cerrada || !c.Abierta) return;
        Resuelto = true;
        StartCoroutine(Ganar());
    }

    IEnumerator Ganar()
    {
        Hud?.Objetivo("El desvío está llevando el agua. Síguela.");
        bool listo = false;
        desvio.Llenar(5f, 1f, () => listo = true);
        yield return new WaitUntil(() => listo);
        mercado.Llenar(5f);
        Hud?.Decir("Chaski", "Desvío estable. Feo, pero estable.", 2.6f);
        ambiente.Recuperar(3f);
        if (!reventoAlgo) Hud?.Mensaje("¡Ni una junta rota!", 2.4f);
        yield return new WaitForSeconds(2f);
        Hud?.Decir("Illari", "V-07… «Revisada».", 2.4f);
        Hud?.Objetivo("Sal por el callejón, arriba de la calle.");
        salida.Activar();
    }

    void Update()
    {
        // Cuánta agua baja por la calle.
        float obj = a.Cerrada ? 0f : Mathf.Lerp(0.35f, 1f, a.apertura);
        if (!a.Cerrada && b.Cerrada) obj = Mathf.Min(1f, obj * 1.15f);
        bool ret = Retorno && a.Cerrada;
        if (ret) obj = 0.45f;
        caudal = Mathf.MoveTowards(caudal, obj, Time.deltaTime * 0.55f);

        float extra = b.Cerrada && !a.Cerrada ? 1.33f : 1f;
        corrienteBaja.factor = caudal * extra;
        corrienteMedia.factor = caudal * extra;
        corrienteAlta.factor = a.Cerrada ? Mathf.Min(caudal, 0.3f) : caudal;

        foreach (var r in retorno)
        {
            if (Retorno && !r.isPlaying) r.Play();
            else if (!Retorno && r.isPlaying) r.Stop();
        }
        foreach (var l in lucesRotura) l.intensity = Mathf.Lerp(l.intensity, (a.Cerrada && !Retorno) ? 0f : 4.5f + Mathf.Sin(Time.time * 9f), 3f * Time.deltaTime);

        bloque.SetFloat("_Caudal", caudal);
        lamina.SetPropertyBlock(bloque);

        var i = IllariController.Instancia;
        if (i == null) return;
        if (Retorno)
        {
            Vector3 d = i.transform.position - rotura[0].transform.position;
            if (d.magnitude < 4.5f) { i.Empujar(Vector3.ProjectOnPlane(d, Vector3.up).normalized * 2.5f); i.Resbalar(0.4f); }
        }
        if (!dijoSubir && !a.Cerrada && i.transform.position.z > 29f)
        {
            dijoSubir = true;
            Hud?.Decir("Illari", "Espero… espero… ¡ahora!", 2f);
        }
    }
}
