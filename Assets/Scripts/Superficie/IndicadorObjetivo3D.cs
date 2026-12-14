using UnityEngine;
using UnityEngine.UI;

// Faro 3D flotante y cartel WorldSpace sobre valvulas y zonas de salida.
// Se crea en tiempo de ejecucion sin modificar prefabs ni materiales en disco.
public class IndicadorObjetivo3D : MonoBehaviour
{
    Transform pivote;
    Transform rombo;
    Material matRombo;
    Canvas canvas;
    Image fondoImg;
    Outline bordeFondo;
    Text txtEtiqueta;

    bool inicializado;
    bool esPulsante;
    bool esVisible = true;
    float alturaBase = 2.5f;

    public static IndicadorObjetivo3D Adjuntar(Transform objetivo, float altura = 2.5f)
    {
        if (objetivo == null) return null;
        var existente = objetivo.GetComponentInChildren<IndicadorObjetivo3D>(true);
        if (existente != null)
        {
            existente.alturaBase = altura;
            existente.InicializarSiHaceFalta();
            return existente;
        }

        var go = new GameObject("FaroIndicador3D");
        go.transform.SetParent(objetivo, false);
        go.transform.localPosition = Vector3.zero;
        var comp = go.AddComponent<IndicadorObjetivo3D>();
        comp.alturaBase = altura;
        comp.InicializarSiHaceFalta();
        return comp;
    }

    public void Configurar(string texto, Color color, bool pulsante, bool visible = true)
    {
        InicializarSiHaceFalta();
        esPulsante = pulsante;
        esVisible = visible;

        if (pivote != null)
            pivote.gameObject.SetActive(visible);

        if (!visible) return;

        if (matRombo != null)
        {
            if (matRombo.HasProperty("_BaseColor")) matRombo.SetColor("_BaseColor", color);
            matRombo.color = color;
        }

        if (bordeFondo != null)
            bordeFondo.effectColor = color;

        if (txtEtiqueta != null)
            txtEtiqueta.text = texto ?? string.Empty;
    }

    void InicializarSiHaceFalta()
    {
        if (inicializado) return;
        inicializado = true;

        var cont = new GameObject("PivoteIndicador");
        cont.transform.SetParent(transform, false);
        cont.transform.localPosition = new Vector3(0f, alturaBase, 0f);
        pivote = cont.transform;

        var cubo = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cubo.name = "Rombo3D";
        cubo.transform.SetParent(pivote, false);
        cubo.transform.localPosition = Vector3.zero;
        cubo.transform.localRotation = Quaternion.Euler(45f, 45f, 0f);
        cubo.transform.localScale = new Vector3(0.46f, 0.46f, 0.46f);
        var col = cubo.GetComponent<Collider>();
        if (col != null) Destroy(col);
        rombo = cubo.transform;

        var sh = Shader.Find("Universal Render Pipeline/Unlit");
        if (sh == null) sh = Shader.Find("Sprites/Default");
        if (sh != null)
        {
            matRombo = new Material(sh);
            cubo.GetComponent<Renderer>().sharedMaterial = matRombo;
        }

        var canvasGo = new GameObject("Cartel3D", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler));
        canvasGo.transform.SetParent(pivote, false);
        canvasGo.transform.localPosition = new Vector3(0f, 0.80f, 0f);
        canvasGo.transform.localScale = Vector3.one * 0.011f;

        canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.sortingOrder = 5;

        var rtCanvas = (RectTransform)canvasGo.transform;
        rtCanvas.sizeDelta = new Vector2(340f, 68f);

        var fondoGo = new GameObject("Fondo", typeof(RectTransform), typeof(Image));
        fondoGo.transform.SetParent(canvasGo.transform, false);
        var rtFondo = (RectTransform)fondoGo.transform;
        rtFondo.anchorMin = Vector2.zero;
        rtFondo.anchorMax = Vector2.one;
        rtFondo.offsetMin = Vector2.zero;
        rtFondo.offsetMax = Vector2.zero;

        fondoImg = fondoGo.GetComponent<Image>();
        fondoImg.color = new Color(0.05f, 0.08f, 0.12f, 0.88f);
        fondoImg.raycastTarget = false;

        bordeFondo = fondoGo.AddComponent<Outline>();
        bordeFondo.effectColor = Color.cyan;
        bordeFondo.effectDistance = new Vector2(3f, -3f);

        var txtGo = new GameObject("Texto", typeof(RectTransform), typeof(Text));
        txtGo.transform.SetParent(fondoGo.transform, false);
        var rtTxt = (RectTransform)txtGo.transform;
        rtTxt.anchorMin = Vector2.zero;
        rtTxt.anchorMax = Vector2.one;
        rtTxt.offsetMin = new Vector2(10f, 4f);
        rtTxt.offsetMax = new Vector2(-10f, -4f);

        txtEtiqueta = txtGo.GetComponent<Text>();
        txtEtiqueta.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        txtEtiqueta.fontSize = 25;
        txtEtiqueta.fontStyle = FontStyle.Bold;
        txtEtiqueta.alignment = TextAnchor.MiddleCenter;
        txtEtiqueta.color = Color.white;
        txtEtiqueta.resizeTextForBestFit = true;
        txtEtiqueta.resizeTextMinSize = 15;
        txtEtiqueta.resizeTextMaxSize = 26;
        txtEtiqueta.raycastTarget = false;

        var sombraTxt = txtGo.AddComponent<Outline>();
        sombraTxt.effectColor = Color.black;
        sombraTxt.effectDistance = new Vector2(1.5f, -1.5f);

        DesactivarEstatico(gameObject);
    }

    static void DesactivarEstatico(GameObject raiz)
    {
        if (raiz == null) return;
        raiz.isStatic = false;
        foreach (Transform t in raiz.transform)
            DesactivarEstatico(t.gameObject);
    }

    void LateUpdate()
    {
        if (!inicializado || !esVisible || pivote == null) return;

        float vel = esPulsante ? 4.5f : 2.0f;
        float amp = esPulsante ? 0.22f : 0.07f;
        pivote.localPosition = new Vector3(0f, alturaBase + Mathf.Sin(Time.time * vel) * amp, 0f);

        if (rombo != null)
            rombo.Rotate(0f, (esPulsante ? 110f : 45f) * Time.deltaTime, 0f, Space.World);

        if (canvas != null && Camera.main != null)
            canvas.transform.rotation = Camera.main.transform.rotation;
    }

    void OnDestroy()
    {
        if (matRombo != null)
            Destroy(matRombo);
    }
}
