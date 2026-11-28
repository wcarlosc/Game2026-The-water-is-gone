using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// HUD de los niveles del pueblo: objetivo, batería, choques, diálogos, aviso [E], válvula y resultado.
public class HUDPueblo : MonoBehaviour
{
    public static HUDPueblo Instancia { get; private set; }

    LevelManager lm;
    RectTransform raiz, relleno, aviso, dialogo, valvula;
    Text txtObjetivo, txtEnergia, txtPuntaje, txtAviso, txtNombre, txtDialogo, txtMensaje, txtResultado, txtValvula;
    Image imgRelleno, imgDialogoChip, anilloApertura, anilloTension, velo, iris;
    Image[] puntos;
    CanvasGroup gDialogo, gObjetivo, gResultado, gMensaje, gAviso, gPagina;
    Text txtPaginaT, txtPagina;
    readonly Queue<(string, string, float)> cola = new Queue<(string, string, float)>();
    bool hablando;
    float mensajeHasta, valvulaHasta, paginaHasta, irisObj = 1f, irisAct = 0f;
    Vector3 avisoMundo, valvulaMundo;
    bool hayAviso;
    Canvas lienzo;

    void Awake() { Instancia = this; Construir(); }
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

    CanvasGroup Grupo(RectTransform r, float a) { var g = r.gameObject.AddComponent<CanvasGroup>(); g.alpha = a; g.blocksRaycasts = false; return g; }

    void Construir()
    {
        lienzo = UIEstilo.Lienzo(transform, "HUD_Pueblo", 12);
        var t = lienzo.transform;
        raiz = (RectTransform)t;
        Vector2 TL = new Vector2(0, 1), C = Vector2.one * 0.5f, B = new Vector2(0.5f, 0), TR = Vector2.one;

        // Objetivo
        var po = UIEstilo.Panel(t, "Objetivo", TL, TL, new Vector2(36, -34), new Vector2(520, 96), UIEstilo.Tinta);
        gObjetivo = Grupo(po, 1);
        UIEstilo.Panel(po, "Marca", TL, TL, new Vector2(18, -20), new Vector2(8, 56), UIEstilo.Ambar);
        UIEstilo.Texto(po, "MISIÓN", TL, TL, new Vector2(42, -10), new Vector2(300, 26), 17, UIEstilo.Ambar, TextAnchor.MiddleLeft, FontStyle.Bold);
        txtObjetivo = UIEstilo.Texto(po, "", TL, TL, new Vector2(42, -34), new Vector2(460, 54), 21, UIEstilo.Crema, TextAnchor.UpperLeft);

        // Batería, puntaje y choques
        var pe = UIEstilo.Panel(t, "Estado", TR, TR, new Vector2(-36, -34), new Vector2(330, 96), UIEstilo.Tinta);
        UIEstilo.Texto(pe, "BATERÍA", TL, TL, new Vector2(22, -10), new Vector2(160, 26), 17, UIEstilo.CremaSuave, TextAnchor.MiddleLeft, FontStyle.Bold);
        txtEnergia = UIEstilo.Texto(pe, "", TR, TR, new Vector2(-22, -8), new Vector2(120, 28), 24, UIEstilo.Ambar, TextAnchor.MiddleRight, FontStyle.Bold);
        var fondo = UIEstilo.Panel(pe, "Fondo", TL, TL, new Vector2(22, -40), new Vector2(286, 14), new Color(1, 1, 1, 0.13f));
        relleno = UIEstilo.Panel(fondo, "Relleno", TL, TL, Vector2.zero, new Vector2(286, 14), UIEstilo.Ambar);
        imgRelleno = relleno.GetComponent<Image>();
        foreach (var im in new[] { fondo.GetComponent<Image>(), imgRelleno }) im.pixelsPerUnitMultiplier = 3.4f;
        puntos = new Image[5];
        for (int i = 0; i < 5; i++)
            puntos[i] = UIEstilo.Panel(pe, "Vida" + i, TL, TL, new Vector2(22 + i * 24, -66), new Vector2(16, 16), UIEstilo.Cian, UIEstilo.Circulo).GetComponent<Image>();
        txtPuntaje = UIEstilo.Texto(pe, "100", TR, TR, new Vector2(-22, -60), new Vector2(140, 28), 22, UIEstilo.Crema, TextAnchor.MiddleRight, FontStyle.Bold);

        // Aviso [E]
        aviso = UIEstilo.Panel(t, "Aviso", Vector2.zero, B, Vector2.zero, new Vector2(300, 50), UIEstilo.Tinta);
        gAviso = Grupo(aviso, 0);
        var tecla = UIEstilo.Panel(aviso, "Tecla", new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(8, 0), new Vector2(36, 36), UIEstilo.Ambar);
        tecla.GetComponent<Image>().pixelsPerUnitMultiplier = 2.2f;
        var te = UIEstilo.Texto(tecla, "E", C, C, Vector2.zero, new Vector2(36, 36), 22, UIEstilo.TintaFuerte, TextAnchor.MiddleCenter, FontStyle.Bold);
        UIEstilo.Estirar(te.rectTransform);
        txtAviso = UIEstilo.Texto(aviso, "", new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(56, 0), new Vector2(236, 40), 21, UIEstilo.Crema, TextAnchor.MiddleLeft);

        // Diálogo
        dialogo = UIEstilo.Panel(t, "Dialogo", B, B, new Vector2(0, 64), new Vector2(860, 104), UIEstilo.TintaFuerte);
        gDialogo = Grupo(dialogo, 0);
        var chip = UIEstilo.Panel(dialogo, "Chip", TL, new Vector2(0, 0.5f), new Vector2(30, 0), new Vector2(130, 40), UIEstilo.Cian);
        imgDialogoChip = chip.GetComponent<Image>();
        imgDialogoChip.pixelsPerUnitMultiplier = 1.6f;
        txtNombre = UIEstilo.Texto(chip, "", C, C, Vector2.zero, new Vector2(130, 40), 21, UIEstilo.TintaFuerte, TextAnchor.MiddleCenter, FontStyle.Bold);
        UIEstilo.Estirar(txtNombre.rectTransform);
        txtDialogo = UIEstilo.Texto(dialogo, "", C, C, new Vector2(0, -6), new Vector2(800, 80), 29, UIEstilo.Crema, TextAnchor.MiddleCenter);

        // Mensaje central
        var rm = UIEstilo.Panel(t, "Mensaje", new Vector2(0.5f, 0.74f), C, Vector2.zero, new Vector2(1200, 130), Color.clear);
        gMensaje = Grupo(rm, 0);
        txtMensaje = UIEstilo.Texto(rm, "", C, C, Vector2.zero, new Vector2(1200, 130), 46, UIEstilo.Crema, TextAnchor.MiddleCenter, FontStyle.Bold);
        UIEstilo.Sombra(txtMensaje);

        // Válvula
        valvula = UIEstilo.Panel(t, "Valvula", Vector2.zero, C, Vector2.zero, new Vector2(190, 190), new Color(0, 0, 0, 0.35f), UIEstilo.Circulo);
        Image Aro(string n, float tam, Color c)
        {
            var im = UIEstilo.Panel(valvula, n, C, C, Vector2.zero, new Vector2(tam, tam), c, UIEstilo.Anillo).GetComponent<Image>();
            im.type = Image.Type.Filled; im.fillMethod = Image.FillMethod.Radial360; im.fillOrigin = 2; im.fillClockwise = true;
            return im;
        }
        Aro("Base", 190, new Color(1, 1, 1, 0.16f));
        anilloApertura = Aro("Apertura", 190, UIEstilo.Cian);
        anilloTension = Aro("Tension", 240, UIEstilo.Rojo);
        txtValvula = UIEstilo.Texto(valvula, "", C, C, Vector2.zero, new Vector2(180, 60), 34, UIEstilo.Crema, TextAnchor.MiddleCenter, FontStyle.Bold);
        var ayuda = UIEstilo.Texto(valvula, "A cerrar · D abrir\nShift = suave · E soltar", new Vector2(0.5f, 0), new Vector2(0.5f, 1), new Vector2(0, -34), new Vector2(360, 60), 20, UIEstilo.Crema, TextAnchor.UpperCenter);
        UIEstilo.Sombra(ayuda);
        valvula.gameObject.SetActive(false);

        // Página
        var pp = UIEstilo.Panel(t, "Pagina", C, C, Vector2.zero, new Vector2(620, 330), new Color(0.95f, 0.89f, 0.76f, 0.98f));
        gPagina = Grupo(pp, 0);
        txtPaginaT = UIEstilo.Texto(pp, "", new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -30), new Vector2(540, 46), 32, new Color(0.35f, 0.2f, 0.1f), TextAnchor.MiddleCenter, FontStyle.Bold);
        txtPagina = UIEstilo.Texto(pp, "", C, C, new Vector2(0, -22), new Vector2(520, 210), 25, new Color(0.25f, 0.17f, 0.1f), TextAnchor.MiddleCenter, FontStyle.Italic);

        // Iris y resultado
        iris = UIEstilo.Panel(t, "Iris", C, C, Vector2.zero, new Vector2(4000, 4000), new Color(0.02f, 0.04f, 0.05f, 1f), UIEstilo.Circulo).GetComponent<Image>();
        velo = UIEstilo.Panel(t, "Velo", C, C, Vector2.zero, Vector2.zero, new Color(0.02f, 0.05f, 0.07f, 0f), UIEstilo.Degradado).GetComponent<Image>();
        velo.sprite = null;
        UIEstilo.Estirar(velo.rectTransform);
        var pr = UIEstilo.Panel(t, "Resultado", C, C, Vector2.zero, new Vector2(760, 420), UIEstilo.TintaFuerte);
        gResultado = Grupo(pr, 0);
        UIEstilo.Panel(pr, "Marca", new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -26), new Vector2(90, 8), UIEstilo.Ambar);
        txtResultado = UIEstilo.Texto(pr, "", C, C, new Vector2(0, -6), new Vector2(680, 340), 32, UIEstilo.Crema, TextAnchor.MiddleCenter);
    }

    // ---------------- API ----------------
    public void Objetivo(string t) { txtObjetivo.text = t; StartCoroutine(Pulso(gObjetivo.transform)); }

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

    void LateUpdate()
    {
        if (hayAviso) Seguir(aviso, avisoMundo + Vector3.up * 0.35f);
        if (valvula.gameObject.activeSelf && Camera.main != null) Seguir(valvula, valvulaMundo + Camera.main.transform.right * 1.15f);
    }
}
