using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// Sonidos de los niveles del pueblo. Los archivos están en Resources/Sonidos
// y suenan por los AudioSource del objeto "Sonidos" de la escena.
public static class SonidoSintetico
{
    static readonly Dictionary<string, AudioClip> cache = new Dictionary<string, AudioClip>();
    static AudioSource[] fuentes;
    static int turno;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reiniciar() { cache.Clear(); fuentes = null; turno = 0; }

    static AudioClip Clip(string nombre)
    {
        if (cache.TryGetValue(nombre, out var c) && c != null) return c;
        c = Resources.Load<AudioClip>("Sonidos/" + nombre);
        if (c == null) Debug.LogWarning("Falta el sonido Resources/Sonidos/" + nombre);
        cache[nombre] = c;
        return c;
    }

    // Cuerda de charango; hay un archivo por nota.
    public static AudioClip Cuerda(float frec) => Clip("cuerda" + frec.ToString(CultureInfo.InvariantCulture));
    public static AudioClip Gota => Clip("gota");
    public static AudioClip Campana => Clip("campana");
    public static AudioClip Golpe => Clip("golpe");
    public static AudioClip Tac => Clip("tac");
    public static AudioClip Chirrido => Clip("chirrido");
    public static AudioClip Corcho => Clip("corcho");
    public static AudioClip Pajaro => Clip("pajaro");

    public static void Sonar(AudioClip c, Vector3 pos, float vol = 1f, float tono = 1f)
    {
        if (c == null || !Application.isPlaying) return;
        if (fuentes == null || fuentes.Length == 0 || fuentes[0] == null)
        {
            var go = GameObject.Find("Sonidos");
            if (go == null) return;
            fuentes = go.GetComponentsInChildren<AudioSource>();
            if (fuentes.Length == 0) return;
        }
        // La primera fuente libre; si todas suenan, la que lleva más turnos.
        int k = turno;
        for (int i = 0; i < fuentes.Length; i++)
            if (!fuentes[(turno + i) % fuentes.Length].isPlaying) { k = (turno + i) % fuentes.Length; break; }
        turno = (k + 1) % fuentes.Length;
        var s = fuentes[k];
        s.transform.position = pos;
        s.clip = c;
        s.volume = vol;
        s.pitch = tono;
        s.Play();
    }
}
