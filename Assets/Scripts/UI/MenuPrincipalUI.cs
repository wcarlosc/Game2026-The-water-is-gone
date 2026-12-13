using UnityEngine;
using UnityEngine.InputSystem;
#if UNITY_EDITOR
using UnityEditor;
#endif

// Comportamiento del menu principal. El Canvas, los textos y los botones viven en
// MenuPrincipal.unity y se editan ahi; cada boton llama a un metodo publico desde su OnClick.
// Se muestra solo si ConfiguracionJuego.UIInicialActiva es true.
public class MenuPrincipalUI : MonoBehaviour
{
    [Header("Navegacion")]
    public string escenaIniciarMision = "LVL_01_GaleriaCaptacion";

    [Header("Referencias de la escena")]
    [SerializeField] CanvasGroup grupo;
    [SerializeField] GameObject modalCreditos;

    void Start()
    {
        // UI inicial desactivada: se entra directo al primer nivel.
        if (!ConfiguracionJuego.UIInicialActiva)
        {
            CargadorEscenasSeguro.IntentarCargar(ConfiguracionJuego.PrimerNivel);
            return;
        }
        CargadorEscenasSeguro.AsegurarEventSystemInputSystem();
        AlternarCreditos(false);
        if (grupo != null) grupo.alpha = 0f;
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
