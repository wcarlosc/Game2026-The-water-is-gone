using System;
using UnityEngine;
using UnityEngine.UI;

// Estilo común de la interfaz: paleta, fuente, paneles redondeados y creación de elementos.
public static class UIEstilo
{
    public static readonly Color Tinta = new Color(0.05f, 0.09f, 0.12f, 0.82f);
    public static readonly Color TintaFuerte = new Color(0.04f, 0.07f, 0.10f, 0.95f);
    public static readonly Color Crema = new Color(0.98f, 0.95f, 0.88f);
    public static readonly Color CremaSuave = new Color(0.98f, 0.95f, 0.88f, 0.72f);
    public static readonly Color Ambar = new Color(0.96f, 0.63f, 0.06f);
    public static readonly Color Cian = new Color(0.25f, 0.82f, 0.84f);
    public static readonly Color Rojo = new Color(0.90f, 0.28f, 0.30f);

    static Font fuente;
    static Sprite redondo, circulo, anillo, degradado;

    public static Font Fuente
    {
        get
        {
            if (fuente == null) fuente = Font.CreateDynamicFontFromOSFont(new[] { "Segoe UI Semibold", "Segoe UI", "Arial" }, 32);
            if (fuente == null) fuente = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            return fuente;
        }
    }

    static Sprite Crear(int n, Func<float, float, float> alfa, float borde)
    {
        var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { hideFlags = HideFlags.DontSave, wrapMode = TextureWrapMode.Clamp };
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
                t.SetPixel(x, y, new Color(1, 1, 1, Mathf.Clamp01(alfa(x + 0.5f, y + 0.5f))));
        t.Apply();
        var s = Sprite.Create(t, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f), 100, 0, SpriteMeshType.FullRect, Vector4.one * borde);
        s.hideFlags = HideFlags.DontSave;
        return s;
    }

    public static Sprite Redondo
    {
        get
        {
            if (redondo == null)
                redondo = Crear(64, (x, y) =>
                {
                    float dx = Mathf.Max(Mathf.Abs(x - 32f) - 12f, 0f), dy = Mathf.Max(Mathf.Abs(y - 32f) - 12f, 0f);
                    return 20f - Mathf.Sqrt(dx * dx + dy * dy) + 0.5f;
                }, 24);
            return redondo;
        }
    }

    public static Sprite Circulo
    {
        get { if (circulo == null) circulo = Crear(128, (x, y) => 62f - Vector2.Distance(new Vector2(x, y), new Vector2(64, 64)) + 0.5f, 0); return circulo; }
    }

    public static Sprite Anillo
    {
        get
        {
            if (anillo == null)
                anillo = Crear(256, (x, y) => { float d = Vector2.Distance(new Vector2(x, y), new Vector2(128, 128)); return Mathf.Min(126f - d, d - 102f) + 0.5f; }, 0);
            return anillo;
        }
    }

    // Opaco a la izquierda, transparente a la derecha.
    public static Sprite Degradado
    {
        get { if (degradado == null) degradado = Crear(128, (x, y) => Mathf.SmoothStep(1f, 0f, x / 128f), 0); return degradado; }
    }

    public static Canvas Lienzo(Transform padre, string nombre, int orden)
    {
        var go = new GameObject(nombre);
        go.transform.SetParent(padre, false);
        var c = go.AddComponent<Canvas>();
        c.renderMode = RenderMode.ScreenSpaceOverlay;
        c.sortingOrder = orden;
        var s = go.AddComponent<CanvasScaler>();
        s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        s.referenceResolution = new Vector2(1920f, 1080f);
        s.matchWidthOrHeight = 0.5f;
        go.AddComponent<GraphicRaycaster>();
        return c;
    }

    public static RectTransform Panel(Transform padre, string nombre, Vector2 ancla, Vector2 pivote, Vector2 pos, Vector2 tam, Color color, Sprite sprite = null)
    {
        var go = new GameObject(nombre, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(padre, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = ancla;
        rt.pivot = pivote;
        rt.anchoredPosition = pos;
        rt.sizeDelta = tam;
        var im = go.GetComponent<Image>();
        im.color = color;
        im.sprite = sprite != null ? sprite : Redondo;
        im.type = sprite != null ? Image.Type.Simple : Image.Type.Sliced;
        im.raycastTarget = false;
        return rt;
    }

    public static Text Texto(Transform padre, string txt, Vector2 ancla, Vector2 pivote, Vector2 pos, Vector2 tam, int tamFuente, Color color, TextAnchor al, FontStyle estilo = FontStyle.Normal)
    {
        var go = new GameObject("Texto", typeof(RectTransform), typeof(Text));
        go.transform.SetParent(padre, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = ancla;
        rt.pivot = pivote;
        rt.anchoredPosition = pos;
        rt.sizeDelta = tam;
        var t = go.GetComponent<Text>();
        t.font = Fuente;
        t.fontSize = tamFuente;
        t.fontStyle = estilo;
        t.color = color;
        t.alignment = al;
        t.text = txt;
        t.horizontalOverflow = HorizontalWrapMode.Wrap;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        t.raycastTarget = false;
        return t;
    }

    public static Button Boton(Transform padre, string etiqueta, Vector2 ancla, Vector2 pivote, Vector2 pos, Vector2 tam, Color fondo, Color letra, Action accion)
    {
        var rt = Panel(padre, "Btn_" + etiqueta, ancla, pivote, pos, tam, fondo);
        rt.GetComponent<Image>().raycastTarget = true;
        var b = rt.gameObject.AddComponent<Button>();
        var c = b.colors;
        c.highlightedColor = new Color(1.15f, 1.15f, 1.15f);
        c.pressedColor = new Color(0.8f, 0.8f, 0.8f);
        c.fadeDuration = 0.12f;
        b.colors = c;
        b.onClick.AddListener(() => accion?.Invoke());
        var t = Texto(rt, etiqueta, Vector2.one * 0.5f, Vector2.one * 0.5f, Vector2.zero, tam, Mathf.RoundToInt(tam.y * 0.40f), letra, TextAnchor.MiddleCenter, FontStyle.Bold);
        Estirar(t.rectTransform);
        return b;
    }

    public static void Estirar(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.pivot = Vector2.one * 0.5f;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
    }

    public static void Sombra(Text t, float a = 0.75f)
    {
        var s = t.gameObject.AddComponent<Shadow>();
        s.effectColor = new Color(0, 0, 0, a);
        s.effectDistance = new Vector2(2, -2);
    }
}
