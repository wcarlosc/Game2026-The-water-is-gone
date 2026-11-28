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

    void Start()
    {
        Variante = varianteFija >= 0 ? varianteFija : Random.Range(0, 3);
        Mudo = Variante == 0 ? 2 : Variante == 1 ? 0 : 1;
        foreach (var t in tapones) t.Habilitar(false);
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
        yield return new WaitForSeconds(3f);
        Hud?.Decir("Chaski", "Ya no vuelo, pero opino.", 2f);
        Hud?.Objetivo("Abre la válvula de prueba en el muro del fondo.");
        yield return new WaitForSeconds(6f);
        if (!v1.habilitado) yield break;
        Hud?.Decir("Chaski", "Primero mirar. Luego correr.", 2.4f);
        while (v1.habilitado)
        {
            SonidoSintetico.Sonar(SonidoSintetico.Gota, v1.transform.position, 1f);
            yield return new WaitForSeconds(2f);
        }
    }

    IEnumerator FrenteUno()
    {
        Hud?.Objetivo("Sigue el agua: mira adónde llega… y adónde no.");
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
        Hud?.Decir("Chaski", "Tres placas. Dos regaderas. Algo no cuadra.", 3f);
        Hud?.Objetivo("Un ramal quedó mudo. Pulsa Q para ver la red y quita el tapón.");
        tapones[Variante].Habilitar(true);
    }

    IEnumerator Destapado(int k)
    {
        Hud?.Decir("Illari", "¡Estoy… fresquita!", 2.2f);
        ramales[Mudo].Llenar(4f, 1f, () => regaderas[Mudo].Activar());
        yield return new WaitForSeconds(4.5f);
        // Las tres regaderas suenan juntas: do, mi, sol.
        foreach (var r in regaderas) SonidoSintetico.Sonar(SonidoSintetico.Cuerda(r.nota), r.transform.position, 0.9f);
        Hud?.Decir("Chaski", "La cisterna pierde por el desagüe de la terraza.", 2.8f);
        Hud?.Objetivo("Abre la llave de la cisterna y baja la palanca de la terraza antes que llegue el agua.");
        llave.Habilitar(true);
    }

    IEnumerator Carrera()
    {
        intentos++;
        palancaBajada = false;
        palanca.Habilitar(true);
        cisterna.Fijar(0f);
        if (intentos == 1) Hud?.Decir("Chaski", "Corrige: ahora sí, correr.", 1.6f);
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
        yield return new WaitUntil(() => llego || palancaBajada);
        if (palancaBajada && !llego) yield return new WaitUntil(() => llego);
        EnCarrera = false;
        if (CamaraIllari.Instancia != null) CamaraIllari.Instancia.Encuadre(0f, 0f);

        if (palancaBajada) { StartCoroutine(Ganar()); yield break; }

        // Perder no resta: el agua se escurre y se puede repetir.
        if (desague != null) desague.Play();
        Hud?.Mensaje("El agua ganó", 1.8f);
        palanca.Habilitar(false);
        cisterna.Vaciar(cisterna.Largo / 1.6f);
        yield return new WaitForSeconds(2f);
        if (desague != null) desague.Stop();
        llave.Habilitar(true);
        Hud?.Objetivo("Otra vez: abre la llave y corre a la palanca de la terraza.");
    }

    IEnumerator Ganar()
    {
        Resuelto = true;
        compuerta.Abrir();
        ambiente.Recuperar(3f);
        Hud?.Objetivo("La compuerta está abierta. Sal por el arco.");
        if (intentos == 1) Hud?.Mensaje("¡A la primera!", 2f);
        yield return new WaitForSeconds(2.2f);
        SonidoSintetico.Sonar(SonidoSintetico.Golpe, transform.position, 0.6f, 0.45f);
        if (CamaraIllari.Instancia != null) CamaraIllari.Instancia.Sacudir(0.12f, 0.8f);
        Hud?.Decir("Chaski", "Eso no soy yo.", 2f);
        Hud?.Decir("Illari", "¿Quién despintó LADERA?", 2.6f);
        salida.Activar();
    }
}
