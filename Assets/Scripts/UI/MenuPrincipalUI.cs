using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
#if UNITY_EDITOR
using UnityEditor;
#endif

// Menu principal construido por codigo: titulo, guion corto,
// inicio de mision, ventana modal de creditos y salida segura.
// Se muestra solo si ConfiguracionJuego.UIInicialActiva es true.
public class MenuPrincipalUI : MonoBehaviour
{
    [Header("Navegacion")]
    public string escenaIniciarMision = "LVL_01_GaleriaCaptacion";

    [Header("Creditos")]
    public string subtituloJuego = "THE WATER IS GONE";
    public string[] autores =
    {
        "Carlos Ccamaqque, Wilson Freddy",
        "Choquehuanca Bedoya, Brayan Denilson",
        "Aragon Carpio, Fredy Jose"
    };

    GameObject modalCreditos;
    CanvasGroup grupo;

    public static void AsegurarEventSystem()
    {
        CargadorEscenasSeguro.AsegurarEventSystemInputSystem();
    }

    void Start()
    {
        // UI inicial desactivada: se entra directo al primer nivel.
        if (!ConfiguracionJuego.UIInicialActiva)
        {
            CargadorEscenasSeguro.IntentarCargar(ConfiguracionJuego.PrimerNivel);
            return;
        }
        AsegurarEventSystem();
        ConstruirInterfaz();
    }

    void Update()
    {
        if (!ConfiguracionJuego.UIInicialActiva) return;
        if (grupo != null) grupo.alpha = Mathf.MoveTowards(grupo.alpha, 1f, Time.unscaledDeltaTime * 1.2f);

        var kb = Keyboard.current;
        if (kb == null) return;

        if (modalCreditos != null && modalCreditos.activeSelf)
        {
            if (kb.escapeKey.wasPressedThisFrame)
                AlternarCreditos(false);
            return;
        }

        if (kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame)
            IniciarMision();
    }

    void ConstruirInterfaz()
    {
        Vector2 izq = new Vector2(0f, 0.5f), centro = Vector2.one * 0.5f, arribaIzq = new Vector2(0f, 1f);
        Vector2 arriba = new Vector2(0.5f, 1f), abajo = new Vector2(0.5f, 0f);
        var lienzo = UIEstilo.Lienzo(transform, "Menu_Canvas", 20);
        grupo = lienzo.gameObject.AddComponent<CanvasGroup>();
        grupo.alpha = 0f;

        // Degradado lateral: deja ver el lavadero y da contraste a las letras.
        UIEstilo.Panel(lienzo.transform, "Degradado", izq, izq, Vector2.zero, new Vector2(1300f, 1200f), new Color(0.03f, 0.07f, 0.10f, 0.92f), UIEstilo.Degradado);
        var col = UIEstilo.Panel(lienzo.transform, "Columna", izq, izq, new Vector2(130f, 0f), new Vector2(760f, 760f), Color.clear);

        UIEstilo.Panel(col, "Franja", arribaIzq, arribaIzq, new Vector2(0f, -60f), new Vector2(84f, 8f), UIEstilo.Cian);
        var titulo = UIEstilo.Texto(col, subtituloJuego, arribaIzq, arribaIzq, new Vector2(0f, -90f), new Vector2(900f, 100f), 78, UIEstilo.Crema, TextAnchor.MiddleLeft, FontStyle.Bold);
        UIEstilo.Sombra(titulo, 0.5f);
        UIEstilo.Texto(col, "Una rotura dejó secos los grifos de las terrazas altas.\nSigue el agua. Devuélvela al barrio.",
            arribaIzq, arribaIzq, new Vector2(0f, -206f), new Vector2(680f, 90f), 27, UIEstilo.CremaSuave, TextAnchor.UpperLeft);

        UIEstilo.Boton(col, "Jugar", arribaIzq, arribaIzq, new Vector2(0f, -350f), new Vector2(360f, 76f), UIEstilo.Ambar, UIEstilo.TintaFuerte, IniciarMision);
        UIEstilo.Boton(col, "Créditos", arribaIzq, arribaIzq, new Vector2(0f, -444f), new Vector2(360f, 64f), new Color(1f, 1f, 1f, 0.12f), UIEstilo.Crema, () => AlternarCreditos(true));
        UIEstilo.Boton(col, "Salir", arribaIzq, arribaIzq, new Vector2(0f, -524f), new Vector2(360f, 64f), new Color(1f, 1f, 1f, 0.07f), UIEstilo.CremaSuave, Salir);

        var modal = UIEstilo.Panel(lienzo.transform, "ModalCreditos", centro, centro, Vector2.zero, new Vector2(820f, 460f), UIEstilo.TintaFuerte);
        modal.GetComponent<Image>().raycastTarget = true;
        modalCreditos = modal.gameObject;
        UIEstilo.Texto(modal, "CRÉDITOS", arriba, arriba, new Vector2(0f, -38f), new Vector2(700f, 50f), 36, UIEstilo.Ambar, TextAnchor.MiddleCenter, FontStyle.Bold);
        UIEstilo.Texto(modal, "Desarrollado por", arriba, arriba, new Vector2(0f, -102f), new Vector2(700f, 36f), 22, UIEstilo.CremaSuave, TextAnchor.MiddleCenter);
        UIEstilo.Texto(modal, string.Join("\n", autores), arriba, arriba, new Vector2(0f, -156f), new Vector2(740f, 160f), 30, UIEstilo.Crema, TextAnchor.UpperCenter);
        UIEstilo.Boton(modal, "Cerrar", abajo, abajo, new Vector2(0f, 38f), new Vector2(240f, 58f), UIEstilo.Ambar, UIEstilo.TintaFuerte, () => AlternarCreditos(false));
        modalCreditos.SetActive(false);
    }

    public void AlternarCreditos(bool visible)
    {
        if (modalCreditos != null)
            modalCreditos.SetActive(visible);
    }

    public void IniciarMision()
    {
        var gm = GameManager.Instancia;
        gm.EnergiaSobrante = 0f;
        gm.Puntajes.Clear();
        gm.Telemetria.IniciarSesion();
        AudioManager.Instancia.SonarLlegada();

        if (!CargadorEscenasSeguro.IntentarCargar(escenaIniciarMision))
            Debug.LogWarning("No se encontro la escena inicial: " + escenaIniciarMision);
    }

    public void Salir()
    {
#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
