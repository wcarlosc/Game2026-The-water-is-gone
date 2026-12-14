using UnityEngine;
using UnityEngine.UI;

// HUD de los túneles: energía, puntaje, choques, objetivo y tarjeta de resultado.
// Sus paneles están en la escena, en HUD/HUD_Canvas.
public class HUDTunel : MonoBehaviour
{
    static readonly Color Ambar = new Color(1f, 0.62f, 0.1f);

    [Header("Objetos de la escena")]
    [SerializeField] RectTransform barraRelleno;
    [SerializeField] Image barraImagen;
    [SerializeField] Text txtEnergia, txtPuntaje, txtChoques, txtMensaje, txtResultado;
    [SerializeField] GameObject panelResultado;
    float mensajeHasta;
    LevelManager lm;
    int ultDecimasEnergia = -1;
    int ultPuntaje = -1;
    int ultChoques = -1;
    int ultMaxChoques = -1;

    void Start()
    {
        CargadorEscenasSeguro.AsegurarEventSystemInputSystem();
        lm = LevelManager.Instancia;
        if (lm != null)
        {
            lm.Mensaje += MostrarMensaje;
            lm.Resultado += MostrarResultado;
            MostrarMensaje(lm.objetivo, 4f);
        }
    }

    void OnDestroy()
    {
        if (lm != null)
        {
            lm.Mensaje -= MostrarMensaje;
            lm.Resultado -= MostrarResultado;
        }
    }

    // Lo llama el botón del panel de resultado.
    public void VolverAlMenu() { CargadorEscenasSeguro.IntentarCargar("MenuPrincipal"); }

    void Update()
    {
        if (lm == null) return;
        float frac = lm.EnergiaMaxima > 0f ? Mathf.Clamp01(lm.Energia / lm.EnergiaMaxima) : 0f;
        barraRelleno.sizeDelta = new Vector2(420f * frac, 22f);
        bool poco = lm.Energia <= 3f;
        barraImagen.color = poco ? Color.Lerp(Ambar, Color.red, Mathf.PingPong(Time.time * 3f, 1f)) : Ambar;

        int decimas = Mathf.RoundToInt(lm.Energia * 10f);
        if (decimas != ultDecimasEnergia)
        {
            ultDecimasEnergia = decimas;
            txtEnergia.text = (decimas * 0.1f).ToString("0.0");
        }

        if (lm.Puntaje != ultPuntaje)
        {
            ultPuntaje = lm.Puntaje;
            txtPuntaje.text = "Puntaje " + ultPuntaje + "%";
        }

        if (lm.Choques != ultChoques || lm.choquesParaReiniciar != ultMaxChoques)
        {
            ultChoques = lm.Choques;
            ultMaxChoques = lm.choquesParaReiniciar;
            txtChoques.text = "Choques " + ultChoques + "/" + ultMaxChoques;
            txtChoques.color = ultChoques >= ultMaxChoques - 1 ? new Color(1f, 0.4f, 0.3f) : Color.white;
        }

        if (txtMensaje.text.Length > 0)
        {
            float resto = mensajeHasta - Time.time;
            var c = txtMensaje.color;
            c.a = Mathf.Clamp01(resto / 0.6f);
            txtMensaje.color = c;
            if (resto <= 0f) txtMensaje.text = "";
        }
    }

    void MostrarMensaje(string texto, float duracion)
    {
        txtMensaje.text = texto;
        txtMensaje.color = Color.white;
        mensajeHasta = Time.time + duracion;
    }

    void MostrarResultado(string texto)
    {
        panelResultado.SetActive(true);
        txtResultado.text = texto;
        txtResultado.color = Color.white;
        txtMensaje.text = "";
    }
}
