using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// HUD de los niveles del pueblo (sus paneles están en la escena, en HUD/HUD_Pueblo): objetivo, batería, choques, diálogos, aviso [E], válvula y resultado.
public class HUDPueblo : MonoBehaviour
{
    public static HUDPueblo Instancia { get; private set; }

    LevelManager lm;
    Transform destino;
    [Header("Objetos de la escena")]
    [SerializeField] Canvas lienzo;
    [SerializeField] RectTransform relleno, aviso, valvula, marca;
    [SerializeField] Text txtMarca, txtMision, txtObjetivo, txtEnergia, txtPuntaje, txtAviso, txtNombre, txtDialogo, txtMensaje, txtResultado, txtValvula;
    [SerializeField] Image imgRelleno, imgDialogoChip, anilloApertura, anilloTension, velo, iris;
    [SerializeField] Image[] puntos;
    [SerializeField] CanvasGroup gDialogo, gObjetivo, gResultado, gMensaje, gAviso, gPagina;
    [SerializeField] Text txtPaginaT, txtPagina;
    readonly Queue<(string, string, float)> cola = new Queue<(string, string, float)>();
    bool hablando;
    float mensajeHasta, valvulaHasta, paginaHasta, irisObj = 1f, irisAct = 0f;
    Vector3 avisoMundo, valvulaMundo;
    bool hayAviso;

    void Awake() { Instancia = this; iris.enabled = true; }
    void OnDestroy()
    {
        if (Instancia == this) Instancia = null;
        if (lm != null) { lm.Mensaje -= Mensaje; lm.Resultado -= Resultado; }
    }

    void Start()
    {
        lm = LevelManager.Instancia;
        if (lm == null) return;
        lm.Mensaje += Mensaje;
        lm.Resultado += Resultado;
        Objetivo(lm.objetivo);
        Titulo(lm.nombreNivel);
    }

    // ---------------- API ----------------
    public void Objetivo(string t) { txtObjetivo.text = t; StartCoroutine(Pulso(gObjetivo.transform)); }

    // Paso numerado de la misión. El destino (opcional) se señala en pantalla con su distancia.
    public void Paso(int n, int total, string t, Transform haciaDonde = null)
    {
        txtMision.text = "MISIÓN · PASO " + n + " DE " + total;
        destino = haciaDonde;
        Objetivo(t);
    }

    // Cambia el texto sin animarlo (cuenta atrás).
    public void ActualizarObjetivo(string t) { if (txtObjetivo.text != t) txtObjetivo.text = t; }

    public void Titulo(string t) { Mensaje(t, 3.2f); }

    public void Mensaje(string t, float dur)
    {
        txtMensaje.text = t;
        mensajeHasta = Time.unscaledTime + dur;
    }

    public void Decir(string quien, string texto, float dur = 3.2f)
    {
        while (cola.Count > 1) cola.Dequeue();   // si se acumulan, vale lo último
        cola.Enqueue((quien, texto, dur));
        if (!hablando) StartCoroutine(Hablar());
    }

    public void Aviso(string texto, Vector3 mundo)
    {
        hayAviso = !string.IsNullOrEmpty(texto);
        if (!hayAviso) return;
        if (txtAviso.text != texto)
        {
            txtAviso.text = texto;
            float w = Mathf.Max(130f, txtAviso.preferredWidth + 76f);
            aviso.sizeDelta = new Vector2(w, 50);
            txtAviso.rectTransform.sizeDelta = new Vector2(w - 60f, 40);
        }
        avisoMundo = mundo;
    }

    public void Valvula(float apertura, float tension, Vector3 mundo)
    {
        valvula.gameObject.SetActive(true);
        valvulaMundo = mundo;
        anilloApertura.fillAmount = apertura;
        anilloTension.fillAmount = Mathf.Clamp01(tension);
        float g = 236f + tension * 22f + (tension > 0.6f ? Mathf.Sin(Time.time * 40f) * 5f : 0f);
        anilloTension.rectTransform.sizeDelta = new Vector2(g, g);
        anilloTension.color = Color.Lerp(UIEstilo.Ambar, UIEstilo.Rojo, tension);
        txtValvula.text = Mathf.RoundToInt(apertura * 100f) + "%";
    }

    public void OcultarValvula() { valvula.gameObject.SetActive(false); }

    public void Pagina(string titulo, string texto)
    {
        txtPaginaT.text = titulo;
        txtPagina.text = texto;
        paginaHasta = Time.unscaledTime + 5.5f;
    }

    // true = se cierra el iris; false = se abre.
    public void Iris(bool cerrar) { irisObj = cerrar ? 0f : 1f; }

    void Resultado(string t)
    {
        txtResultado.text = t;
        StartCoroutine(Aparecer());
    }

    // ---------------- animación ----------------
    IEnumerator Aparecer()
    {
        for (float k = 0; k < 1f; k += Time.unscaledDeltaTime / 0.5f)
        {
            gResultado.alpha = k;
            gResultado.transform.localScale = Vector3.one * Mathf.Lerp(0.92f, 1f, Mathf.SmoothStep(0, 1, k));
            velo.color = new Color(0.02f, 0.05f, 0.07f, 0.55f * k);
            yield return null;
        }
        gResultado.alpha = 1;
    }

    IEnumerator Pulso(Transform tr)
    {
        for (float k = 0; k < 1f; k += Time.unscaledDeltaTime / 0.35f)
        {
            tr.localScale = Vector3.one * (1f + 0.06f * Mathf.Sin(k * Mathf.PI));
            yield return null;
        }
        tr.localScale = Vector3.one;
    }

    IEnumerator Hablar()
    {
        hablando = true;
        while (cola.Count > 0)
        {
            var (quien, texto, dur) = cola.Dequeue();
            txtNombre.text = quien;
            imgDialogoChip.color = quien == "Illari" ? UIEstilo.Ambar : UIEstilo.Cian;
            txtDialogo.text = "";
            for (float k = 0; k < 1f; k += Time.deltaTime / 0.18f) { gDialogo.alpha = k; yield return null; }
            gDialogo.alpha = 1f;
            for (int i = 1; i <= texto.Length; i++)
            {
                txtDialogo.text = texto.Substring(0, i);
                yield return new WaitForSeconds(0.018f);
            }
            yield return new WaitForSeconds(dur);
            for (float k = 1; k > 0f; k -= Time.deltaTime / 0.18f) { gDialogo.alpha = k; yield return null; }
            gDialogo.alpha = 0f;
        }
        hablando = false;
    }

    void Seguir(RectTransform r, Vector3 mundo)
    {
        var cam = Camera.main;
        if (cam == null) return;
        Vector3 s = cam.WorldToScreenPoint(mundo);
        r.anchoredPosition = s.z > 0f ? new Vector2(s.x, s.y) / lienzo.scaleFactor : new Vector2(-900, -900);
    }

    void Update()
    {
        gAviso.alpha = Mathf.MoveTowards(gAviso.alpha, hayAviso ? 1f : 0f, Time.unscaledDeltaTime * 7f);
        float dt = Time.unscaledDeltaTime;
        gMensaje.alpha = Mathf.MoveTowards(gMensaje.alpha, Time.unscaledTime < mensajeHasta ? 1f : 0f, dt * 3f);
        gPagina.alpha = Mathf.MoveTowards(gPagina.alpha, Time.unscaledTime < paginaHasta ? 1f : 0f, dt * 4f);

        // El iris es un círculo enorme que tapa todo salvo cuando está abierto.
        irisAct = Mathf.MoveTowards(irisAct, irisObj, dt * 3.2f);
        iris.enabled = irisAct < 0.999f;
        var c = iris.color;
        c.a = 1f - Mathf.SmoothStep(0, 1, irisAct);
        iris.color = c;

        if (lm == null) return;
        float f = lm.EnergiaMaxima > 0f ? Mathf.Clamp01(lm.Energia / lm.EnergiaMaxima) : 0f;
        relleno.sizeDelta = new Vector2(Mathf.Max(14f, 286f * f), 14f);
        imgRelleno.color = lm.Energia <= 3f ? Color.Lerp(UIEstilo.Ambar, UIEstilo.Rojo, Mathf.PingPong(Time.time * 2f, 1f)) : UIEstilo.Ambar;
        txtEnergia.text = lm.Energia.ToString("0.0");
        txtPuntaje.text = lm.Puntaje + " pts";
        for (int i = 0; i < puntos.Length; i++) puntos[i].color = i < lm.choquesParaReiniciar - lm.Choques ? UIEstilo.Cian : new Color(1, 1, 1, 0.15f);
    }

    void SeguirDestino()
    {
        var cam = Camera.main;
        var i = IllariController.Instancia;
        bool ver = destino != null && cam != null && i != null && (lm == null || !lm.Terminado) && !valvula.gameObject.activeSelf;
        float d = ver ? Vector3.Distance(i.transform.position, destino.position) : 0f;
        ver &= d > 2.2f;   // al llegar ya manda el aviso [E]
        if (marca.gameObject.activeSelf != ver) marca.gameObject.SetActive(ver);
        if (!ver) return;

        Vector2 pant = new Vector2(Screen.width, Screen.height) / lienzo.scaleFactor;
        Vector3 s = cam.WorldToScreenPoint(destino.position + Vector3.up * 0.9f) / lienzo.scaleFactor;
        Vector2 medio = pant * 0.5f, p = new Vector2(s.x, s.y);
        bool detras = cam.transform.InverseTransformPoint(destino.position).z <= 0f;
        if (detras) { p = medio - (p - medio); p.y = 0f; }
        // Fuera de la pantalla, el marcador se queda en el borde.
        p.x = Mathf.Clamp(p.x, 70f, pant.x - 70f);
        p.y = Mathf.Clamp(p.y, 200f, pant.y - 190f);
        marca.anchoredPosition = p;
        marca.localScale = Vector3.one * (1f + 0.12f * Mathf.Sin(Time.unscaledTime * 4f));
        txtMarca.text = Mathf.RoundToInt(d) + " m";
    }

    void LateUpdate()
    {
        SeguirDestino();
        if (hayAviso) Seguir(aviso, avisoMundo + Vector3.up * 0.35f);
        if (valvula.gameObject.activeSelf && Camera.main != null) Seguir(valvula, valvulaMundo + Camera.main.transform.right * 1.15f);
    }
}
