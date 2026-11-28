using System.Collections;
using HastaElUltimoBarrio.Dominio;
using UnityEngine;
using UnityEngine.SceneManagement;

// Uno por escena: energía, puntaje, choques, reinicio y fin del nivel.
public class LevelManager : MonoBehaviour
{
    public static LevelManager Instancia { get; private set; }

    [Header("Nivel")]
    public string nombreNivel = "Nivel";
    [TextArea] public string objetivo = "Lleva el dron a la central.";
    [Tooltip("Escena que se carga al terminar. Vacío = siguiente en Build Profiles.")]
    public string siguienteEscena = "";

    [Header("Reglas")]
    public float energiaBase = 10f;
    public int puntajeInicial = 100;
    public int puntosPorChoque = 20;
    public int choquesParaReiniciar = 5;
    public string textoSinEnergia = "Sin combustible";

    public float Energia { get; private set; }
    public float EnergiaInicial { get; private set; }
    public float EnergiaMaxima { get; private set; }
    public int Puntaje { get; private set; }
    public int Choques { get; private set; }
    public bool Terminado { get; private set; }

    public event System.Action<string, float> Mensaje;   // texto, duración
    public event System.Action<string> Resultado;        // tarjeta final

    float inicioNivelTiempo;

    void Awake()
    {
        Instancia = this;
        var gm = GameManager.Instancia;
        gm.NivelActual = SceneManager.GetActiveScene().name;
        EnergiaInicial = CalculadorReglasCurso.CalcularEnergiaInicial(energiaBase, gm.EnergiaSobrante);
        Energia = EnergiaInicial;
        EnergiaMaxima = Mathf.Max(EnergiaInicial, energiaBase);
        Puntaje = puntajeInicial;
    }

    void Start()
    {
        CargadorEscenasSeguro.AsegurarEventSystemInputSystem();
        if (ConfiguracionJuego.UIInicialActiva) MisionTutorialUI.AsegurarEnEscena();
        inicioNivelTiempo = Time.time;
        GameManager.Instancia.Telemetria.IniciarNivel(SceneManager.GetActiveScene().name, EnergiaInicial);
        if (Mensaje != null) Mensaje(objetivo, 4f);
    }

    public void ConsumirEnergia(float cantidad)
    {
        if (Terminado || MisionTutorialUI.PausaActiva) return;
        Energia -= cantidad;
        if (Energia <= 0f)
        {
            Energia = 0f;
            Reiniciar(textoSinEnergia);
        }
    }

    public void SumarEnergia(float cantidad)
    {
        if (Terminado) return;
        Energia += cantidad;
        EnergiaMaxima = Mathf.Max(EnergiaMaxima, Energia);
        if (Mensaje != null) Mensaje("+" + cantidad.ToString("0.#") + " energía", 1.2f);
    }

    public bool RegistrarChoque()
    {
        return RegistrarChoque(Vector3.zero);
    }

    // Devuelve false si el choque reinicia el nivel.
    public bool RegistrarChoque(Vector3 posicionChoque)
    {
        if (Terminado) return false;
        Puntaje = CalculadorReglasCurso.CalcularPuntajeTrasChoque(
            Puntaje, puntosPorChoque, Choques, choquesParaReiniciar,
            out int nuevosChoques, out bool debeReiniciar);
        Choques = nuevosChoques;
        GameManager.Instancia.Telemetria.RegistrarChoque(posicionChoque, Time.time - inicioNivelTiempo);

        if (debeReiniciar)
        {
            Reiniciar("Demasiados choques");
            return false;
        }
        if (Mensaje != null) Mensaje("¡Choque!  -" + puntosPorChoque + "%", 1.2f);
        return true;
    }

    public void Reiniciar(string motivo)
    {
        if (Terminado) return;
        Terminado = true;
        GameManager.Instancia.Telemetria.FinalizarNivel(
            false, Time.time - inicioNivelTiempo, Energia, Puntaje, Choques, motivo);
        StartCoroutine(RutinaReinicio(motivo));
    }

    IEnumerator RutinaReinicio(string motivo)
    {
        if (Mensaje != null) Mensaje(motivo + "\nReiniciando nivel...", 2.5f);
        yield return new WaitForSeconds(2.5f);
        // La energía vuelve a la inicial porque el sobrante del GameManager no cambió.
        CargadorEscenasSeguro.RecargarEscenaActual();
    }

    public void Completar()
    {
        if (Terminado) return;
        Terminado = true;
        AudioManager.Instancia.SonarLlegada();
        var gm = GameManager.Instancia;
        gm.EnergiaSobrante = Energia;
        gm.GuardarPuntaje(SceneManager.GetActiveScene().name, Puntaje);
        gm.Telemetria.FinalizarNivel(
            true, Time.time - inicioNivelTiempo, Energia, Puntaje, Choques, "Completado");
        StartCoroutine(RutinaFin());
    }

    IEnumerator RutinaFin()
    {
        string txt = nombreNivel + " completado\n\nPuntaje: " + Puntaje + "%\nChoques: " + Choques +
                     "\nEnergía sobrante: " + Energia.ToString("0.0");
        if (Resultado != null) Resultado(txt);
        yield return new WaitForSeconds(4f);

        string destino = !string.IsNullOrEmpty(siguienteEscena)
            ? siguienteEscena
            : CatalogoFichasMision.ObtenerSiguienteEscenaPorDefecto(SceneManager.GetActiveScene().name);

        if (!string.IsNullOrEmpty(destino) && CargadorEscenasSeguro.IntentarCargar(destino))
            yield break;

        if (string.IsNullOrEmpty(siguienteEscena))
        {
            int sig = SceneManager.GetActiveScene().buildIndex + 1;
            if (sig > 0 && sig < SceneManager.sceneCountInBuildSettings)
            {
                CargadorEscenasSeguro.PrepararCambioEscena();
                SceneManager.LoadScene(sig);
                yield break;
            }
            if (Resultado != null) Resultado(txt + "\n\nContinuará…");
            yield break;
        }
        if (Resultado != null) Resultado(txt + "\n\nContinuará…");
    }
}
