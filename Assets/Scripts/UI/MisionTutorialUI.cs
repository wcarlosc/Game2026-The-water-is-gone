using HastaElUltimoBarrio.Dominio;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Tarjeta de mision al empezar cada nivel: situacion, controles y objetivo, con el juego en pausa.
// Se muestra solo si ConfiguracionJuego.UIInicialActiva es true.
public class MisionTutorialUI : MonoBehaviour
{
    public static MisionTutorialUI Instancia { get; private set; }
    public static bool PausaActiva { get; private set; }
    public static float BloqueoInputHastaTiempoReal { get; private set; }
    public static bool JuegoBloqueadoPorTutorial => PausaActiva || Time.unscaledTime < BloqueoInputHastaTiempoReal;

    [Header("Objetos de la escena")]
    public GameObject modalRaiz;
    public GameObject botonGuiaObj;
    public Text txtBotonPrincipal;

    FichaMisionNivel ficha;
    bool esReapertura;
    float tiempoAperturaReal;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ReiniciarEstatico()
    {
        LimpiarEstadoPausaEstatico();
    }

    public static void LimpiarEstadoPausaEstatico()
    {
        Instancia = null;
        PausaActiva = false;
        BloqueoInputHastaTiempoReal = 0f;
        Time.timeScale = 1f;
    }

    public static MisionTutorialUI AsegurarEnEscena()
    {
        string escena = SceneManager.GetActiveScene().name;
        if (escena == "MenuPrincipal") return null;

        CargadorEscenasSeguro.AsegurarEventSystemInputSystem();
        if (Instancia != null) return Instancia;

        var existente = FindAnyObjectByType<MisionTutorialUI>();
        if (existente != null) return existente;

        var go = new GameObject("MisionTutorialUI");
        return go.AddComponent<MisionTutorialUI>();
    }

    void Awake()
    {
        if (Instancia != null && Instancia != this)
        {
            Destroy(gameObject);
            return;
        }
        Instancia = this;
        ficha = CatalogoFichasMision.ObtenerFicha(SceneManager.GetActiveScene().name);
    }

    void Start()
    {
        CargadorEscenasSeguro.AsegurarEventSystemInputSystem();
        if (modalRaiz == null) ConstruirInterfaz();   // niveles que aún no la tienen en la escena
        AbrirTarjeta(reapertura: false);
    }

    void OnDestroy()
    {
        if (Instancia == this)
        {
            Instancia = null;
            PausaActiva = false;
            BloqueoInputHastaTiempoReal = 0f;
            Time.timeScale = 1f;
        }
    }

    void Update()
    {
        var lm = LevelManager.Instancia;
        if (lm != null && lm.Terminado)
        {
            if (botonGuiaObj != null && botonGuiaObj.activeSelf) botonGuiaObj.SetActive(false);
            if (PausaActiva) CerrarTarjeta();
            return;
        }

        var kb = Keyboard.current;
        if (kb == null) return;

        if (PausaActiva)
        {
            if (Time.unscaledTime - tiempoAperturaReal < 0.15f) return;

            bool cerrar = kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame;
            if (esReapertura)
                cerrar |= kb.escapeKey.wasPressedThisFrame || kb.hKey.wasPressedThisFrame;

            if (cerrar)
                CerrarTarjeta();
            return;
        }

        if (kb.hKey.wasPressedThisFrame)
            AbrirTarjeta(reapertura: true);
    }

    void ConstruirInterfaz()
    {
        Color acento = ficha.EsSuperficie3D ? UIEstilo.Cian : UIEstilo.Ambar;
        Vector2 arribaIzq = new Vector2(0f, 1f), centro = Vector2.one * 0.5f, abajoIzq = Vector2.zero, abajoDer = new Vector2(1f, 0f), medioIzq = new Vector2(0f, 0.5f);
        var lienzo = UIEstilo.Lienzo(transform, "Tutorial_Canvas", 45);

        botonGuiaObj = UIEstilo.Boton(lienzo.transform, "Guía  H", abajoIzq, abajoIzq, new Vector2(34f, 30f), new Vector2(130f, 44f),
            UIEstilo.Tinta, UIEstilo.Crema, () => AbrirTarjeta(reapertura: true)).gameObject;

        var velo = UIEstilo.Panel(lienzo.transform, "Velo", centro, centro, Vector2.zero, Vector2.zero, new Color(0.02f, 0.05f, 0.07f, 0.72f));
        var imgVelo = velo.GetComponent<Image>();
        imgVelo.sprite = null;
        imgVelo.raycastTarget = true;
        UIEstilo.Estirar(velo);
        modalRaiz = velo.gameObject;

        // Una tarjeta limpia: situación arriba, controles en teclas y un objetivo claro.
        bool lista = ficha.MostrarTodosLosPasos;
        float alto = lista ? 660f + ficha.PasosGanar.Length * 32f : 600f;
        var tarjeta = UIEstilo.Panel(velo, "Tarjeta", centro, centro, Vector2.zero, new Vector2(1040f, alto), UIEstilo.TintaFuerte);
        UIEstilo.Panel(tarjeta, "Franja", arribaIzq, arribaIzq, new Vector2(48f, -46f), new Vector2(8f, 74f), acento);
        UIEstilo.Texto(tarjeta, ficha.EtiquetaFase, arribaIzq, arribaIzq, new Vector2(76f, -42f), new Vector2(900f, 28f), 18, acento, TextAnchor.MiddleLeft, FontStyle.Bold);
        UIEstilo.Texto(tarjeta, ficha.Titulo, arribaIzq, arribaIzq, new Vector2(76f, -70f), new Vector2(900f, 54f), 42, UIEstilo.Crema, TextAnchor.MiddleLeft, FontStyle.Bold);
        UIEstilo.Texto(tarjeta, ficha.SituacionBarrio, arribaIzq, arribaIzq, new Vector2(48f, -146f), new Vector2(944f, 90f), 24, UIEstilo.CremaSuave, TextAnchor.UpperLeft);

        for (int i = 0; i < ficha.Controles.Length && i < 4; i++)
        {
            var k = ficha.Controles[i];
            float x = 48f + (i % 2) * 480f, y = -256f - (i / 2) * 104f;
            var fondo = UIEstilo.Panel(tarjeta, "Control" + i, arribaIzq, arribaIzq, new Vector2(x, y), new Vector2(464f, 90f), new Color(1f, 1f, 1f, 0.06f));
            var tecla = UIEstilo.Panel(fondo, "Tecla", medioIzq, medioIzq, new Vector2(14f, 0f), new Vector2(150f, 54f), acento);
            tecla.GetComponent<Image>().pixelsPerUnitMultiplier = 1.5f;
            var tt = UIEstilo.Texto(tecla, k.Tecla, centro, centro, Vector2.zero, new Vector2(150f, 54f), 16, UIEstilo.TintaFuerte, TextAnchor.MiddleCenter, FontStyle.Bold);
            UIEstilo.Estirar(tt.rectTransform);
            UIEstilo.Texto(fondo, k.Accion, arribaIzq, arribaIzq, new Vector2(178f, -10f), new Vector2(276f, 28f), 21, UIEstilo.Crema, TextAnchor.MiddleLeft, FontStyle.Bold);
            UIEstilo.Texto(fondo, k.Detalle, arribaIzq, arribaIzq, new Vector2(178f, -38f), new Vector2(276f, 46f), 16, UIEstilo.CremaSuave, TextAnchor.UpperLeft);
        }
        if (lista)
        {
            UIEstilo.Texto(tarjeta, "TU MISIÓN, PASO A PASO", arribaIzq, arribaIzq, new Vector2(48f, -476f), new Vector2(900f, 28f), 18, acento, TextAnchor.MiddleLeft, FontStyle.Bold);
            for (int i = 0; i < ficha.PasosGanar.Length; i++)
                UIEstilo.Texto(tarjeta, (i + 1) + ".  " + ficha.PasosGanar[i], arribaIzq, arribaIzq, new Vector2(48f, -510f - i * 32f), new Vector2(944f, 30f), 22, UIEstilo.Crema, TextAnchor.MiddleLeft);
        }
        else if (ficha.PasosGanar.Length > 0)
            UIEstilo.Texto(tarjeta, ficha.PasosGanar[0], abajoIzq, abajoIzq, new Vector2(48f, 34f), new Vector2(560f, 64f), 20, UIEstilo.Crema, TextAnchor.MiddleLeft);

        var b = UIEstilo.Boton(tarjeta, "Empezar", abajoDer, abajoDer, new Vector2(-48f, 36f), new Vector2(300f, 62f), acento, UIEstilo.TintaFuerte, CerrarTarjeta);
        txtBotonPrincipal = b.GetComponentInChildren<Text>();
    }

    public void AbrirTarjeta(bool reapertura)
    {
        if (modalRaiz == null) return;
        esReapertura = reapertura;
        PausaActiva = true;
        tiempoAperturaReal = Time.unscaledTime;
        Time.timeScale = 0f;

        if (txtBotonPrincipal != null)
            txtBotonPrincipal.text = reapertura ? "Continuar" : "Empezar";

        modalRaiz.SetActive(true);
        if (botonGuiaObj != null) botonGuiaObj.SetActive(false);
    }

    public void CerrarTarjeta()
    {
        if (!PausaActiva && modalRaiz != null && !modalRaiz.activeSelf) return;

        PausaActiva = false;
        BloqueoInputHastaTiempoReal = Time.unscaledTime + 0.18f;
        Time.timeScale = 1f;

        if (modalRaiz != null) modalRaiz.SetActive(false);
        if (botonGuiaObj != null) botonGuiaObj.SetActive(true);
    }
}
