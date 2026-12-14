using System.Collections;
using UnityEngine;

// Nivel 3 · Patio de la central: seguir el agua, hallar el ramal mudo y ganarle la carrera.
public class N03_Patio : MonoBehaviour
{
    [Header("Red")]
    public ValvulaSimple v1;
    public TramoAgua principal;
    [Tooltip("Ramales de M1 (Mercado), M2 (Salud) y M3 (Ladera).")]
    public TramoAgua[] ramales;
    public Regadera[] regaderas;
    [Tooltip("Tapones: T1, T2 y bajo la escalera.")]
    public TapaSaltarina[] tapones;
    [Tooltip("Tubo de cada tapón, en el mismo orden.")]
    public TramoAgua[] tubosTapon;
    [Tooltip("Fuga opcional de cada tubo, en el mismo orden. Gotean los dos tubos que no tienen el tapón.")]
    public FugaOpcional[] fugas;

    [Header("Carrera")]
    public ValvulaSimple llave;
    public TramoAgua cisterna;
    public Palanca palanca;
    public CompuertaContrapeso compuerta;
    public ParticleSystem desague;
    public float tiempoAgua = 9.4f;

    [Header("Cierre")]
    public ZonaSalida salida;
    public AmbientePueblo ambiente;

    [Tooltip("-1 = al azar. 0: M3 mudo, tapón en T1 · 1: M1 mudo, tapón en T2 · 2: M2 mudo, tapón bajo la escalera.")]
    public int varianteFija = -1;

    public int Variante { get; private set; }
    public int Mudo { get; private set; }
    public bool EnCarrera { get; private set; }
    public bool Resuelto { get; private set; }
    int intentos;
    bool palancaBajada;

    HUDPueblo Hud => HUDPueblo.Instancia;
    const int Pasos = 5;

    void Start()
    {
        Variante = varianteFija >= 0 ? varianteFija : Random.Range(0, 3);
        Mudo = Variante == 0 ? 2 : Variante == 1 ? 0 : 1;
        foreach (var t in tapones) t.Habilitar(false);
        foreach (var f in fugas) f.gameObject.SetActive(false);
        foreach (var t in tubosTapon) t.Fijar(0);
        llave.Habilitar(false);
        palanca.Habilitar(false);
        principal.Fijar(0);
        cisterna.Fijar(0);
        foreach (var r in ramales) r.Fijar(0);
        v1.AlAbrir += () => StartCoroutine(FrenteUno());
        llave.AlAbrir += () => StartCoroutine(Carrera());
        palanca.AlAccionar += () => palancaBajada = true;
        for (int i = 0; i < tapones.Length; i++) { int k = i; tapones[i].AlSaltar += () => StartCoroutine(Destapado(k)); }
        StartCoroutine(Intro());
    }

    IEnumerator Intro()
    {
        yield return null;
        Hud?.Paso(1, Pasos, "Ve al muro del fondo y abre la válvula de prueba con E.", v1.transform);
        yield return new WaitForSeconds(3f);
        Hud?.Decir("Chaski", "Tres barrios esperan agua. Veamos a cuál no le llega.", 3f);
        yield return new WaitForSeconds(6f);
        while (v1.habilitado)
        {
            SonidoSintetico.Sonar(SonidoSintetico.Gota, v1.transform.position, 1f);
            yield return new WaitForSeconds(2f);
        }
    }

    IEnumerator FrenteUno()
    {
        Hud?.Paso(2, Pasos, "Observa las tres fuentes del patio: ¿a cuál no le llega el agua?");
        SonidoSintetico.Sonar(SonidoSintetico.Cuerda(392f), v1.transform.position, 1f);
        bool listo = false;
        principal.Llenar(3f, 1f, () => listo = true);
        yield return new WaitUntil(() => listo);
        int faltan = 2;
        for (int i = 0; i < 3; i++)
        {
            int k = i;
            if (k == Mudo) ramales[k].Llenar(2.2f, 0.42f);
            else ramales[k].Llenar(3.2f, 1f, () => { regaderas[k].Activar(); faltan--; });
        }
        yield return new WaitUntil(() => faltan <= 0);
        yield return new WaitForSeconds(1.2f);
        Hud?.Decir("Chaski", "Una fuente sigue seca. Hay un tapón en su tubería.", 3f);
        Hud?.Paso(3, Pasos, "Una fuente quedó seca. Ve al tapón marcado y sácalo con E.", tapones[Variante].transform);
        tapones[Variante].Habilitar(true);
        // Los otros dos tubos sí llevan agua, pero gotean: sellarlos es opcional.
        for (int i = 0; i < fugas.Length; i++)
        {
            if (i == Variante) continue;
            var fuga = fugas[i];
            tubosTapon[i].Llenar(3f, 1f, () => fuga.gameObject.SetActive(true));
        }
        yield return new WaitForSeconds(4f);
        Hud?.Decir("Chaski", "Los otros dos tubos gotean. Si te sobra batería, séllalos.", 3f);
    }

    IEnumerator Destapado(int k)
    {
        Hud?.Paso(3, Pasos, "¡Bien! El agua ya va hacia la fuente seca.");
        Hud?.Decir("Illari", "¡Estoy… fresquita!", 2.2f);
        tubosTapon[k].Llenar(4f);
        ramales[Mudo].Llenar(4f, 1f, () => regaderas[Mudo].Activar());
        yield return new WaitForSeconds(4.5f);
        // Las tres regaderas suenan juntas: do, mi, sol.
        foreach (var r in regaderas) SonidoSintetico.Sonar(SonidoSintetico.Cuerda(r.nota), r.transform.position, 0.9f);
        Hud?.Decir("Chaski", "Falta la cisterna, pero su desagüe está abierto. Se cierra con la palanca de la terraza.", 3.4f);
        PedirLlave();
    }

    void PedirLlave()
    {
        Hud?.Paso(4, Pasos, "Abre la llave de la cisterna. Tendrás " + Mathf.RoundToInt(tiempoAgua) + " segundos para subir a la terraza y bajar la palanca.", llave.transform);
        llave.Habilitar(true);
    }

    IEnumerator Carrera()
    {
        intentos++;
        palancaBajada = false;
        palanca.Habilitar(true);
        cisterna.Fijar(0f);
        Hud?.Paso(4, Pasos, "¡Corre! Sube la escalera, salta el hueco y baja la palanca.", palanca.transform);
        if (intentos == 1) Hud?.Decir("Chaski", "¡Corre con Shift! Sube la escalera y salta el hueco.", 1.8f);
        else if (intentos == 3) Hud?.Decir("Chaski", "El agua no se cansa. Corta por la terraza.", 2f);
        if (CamaraIllari.Instancia != null) CamaraIllari.Instancia.Encuadre(1.2f, 8f);
        for (int i = 0; i < 3; i++)
        {
            SonidoSintetico.Sonar(SonidoSintetico.Tac, llave.transform.position, 1f, i == 2 ? 1.4f : 1f);
            yield return new WaitForSeconds(0.24f);
        }
        EnCarrera = true;
        bool llego = false;
        cisterna.Llenar(cisterna.Largo / tiempoAgua, 1f, () => llego = true);
        for (float queda = tiempoAgua; !llego && !palancaBajada; queda -= Time.deltaTime)
        {
            Hud?.ActualizarObjetivo("¡Corre! Sube la escalera, salta el hueco y baja la palanca. Quedan " + Mathf.Max(0, Mathf.CeilToInt(queda)) + " s.");
            yield return null;
        }
        if (palancaBajada && !llego)
        {
            Hud?.Paso(4, Pasos, "¡Desagüe cerrado a tiempo! La cisterna se está llenando.");
            yield return new WaitUntil(() => llego);
        }
        EnCarrera = false;
        if (CamaraIllari.Instancia != null) CamaraIllari.Instancia.Encuadre(0f, 0f);

        if (palancaBajada) { StartCoroutine(Ganar()); yield break; }

        // Perder no resta: el agua se escurre y se puede repetir.
        if (desague != null) desague.Play();
        Hud?.Mensaje("El agua llegó antes que tú", 2.2f);
        palanca.Habilitar(false);
        cisterna.Vaciar(cisterna.Largo / 1.6f);
        yield return new WaitForSeconds(2f);
        if (desague != null) desague.Stop();
        PedirLlave();
    }

    IEnumerator Ganar()
    {
        Resuelto = true;
        compuerta.Abrir();
        ambiente.Recuperar(3f);
        Hud?.Paso(5, Pasos, "¡Los tres barrios tienen agua! Sal por el arco abierto.", salida.transform);
        if (intentos == 1) Hud?.Mensaje("¡A la primera!", 2f);
        yield return new WaitForSeconds(2.2f);
        SonidoSintetico.Sonar(SonidoSintetico.Golpe, transform.position, 0.6f, 0.45f);
        if (CamaraIllari.Instancia != null) CamaraIllari.Instancia.Sacudir(0.12f, 0.8f);
        Hud?.Decir("Chaski", "Eso no soy yo.", 2f);
        salida.Activar();
    }
}
