using System;
using System.Collections.Generic;
using UnityEngine;

// Sonidos generados por código para los niveles del pueblo (no necesitan archivos).
public static class SonidoSintetico
{
    const int Hz = 44100;
    static readonly Dictionary<string, AudioClip> cache = new Dictionary<string, AudioClip>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Reiniciar() { cache.Clear(); }

    static AudioClip Hacer(string clave, float dur, Func<float[]> fn)
    {
        if (cache.TryGetValue(clave, out var c) && c != null) return c;
        var d = fn();
        c = AudioClip.Create(clave, d.Length, 1, Hz, false);
        c.SetData(d, 0);
        cache[clave] = c;
        return c;
    }

    static float[] Onda(float dur, Func<float, float> f)
    {
        var d = new float[(int)(dur * Hz)];
        for (int i = 0; i < d.Length; i++) d[i] = Mathf.Clamp(f(i / (float)Hz), -1f, 1f);
        return d;
    }

    // Cuerda pulsada (charango) por Karplus-Strong.
    public static AudioClip Cuerda(float frec) => Hacer("cuerda" + frec, 1.6f, () =>
    {
        int n = Mathf.Max(2, (int)(Hz / frec));
        var r = new System.Random(7);
        var buf = new float[n];
        for (int i = 0; i < n; i++) buf[i] = (float)(r.NextDouble() * 2 - 1);
        var d = new float[(int)(1.6f * Hz)];
        int p = 0;
        for (int i = 0; i < d.Length; i++)
        {
            int q = (p + 1) % n;
            d[i] = buf[p] * 0.55f;
            buf[p] = (buf[p] + buf[q]) * 0.498f;
            p = q;
        }
        return d;
    });

    public static AudioClip Gota => Hacer("gota", 0.25f, () => Onda(0.25f, t => Mathf.Sin(6.283f * (700f + 1500f * t * t * 20f) * t) * Mathf.Exp(-t * 22f) * 0.6f));
    public static AudioClip Campana => Hacer("campana", 2.2f, () => Onda(2.2f, t => (Mathf.Sin(6.283f * 660 * t) + 0.5f * Mathf.Sin(6.283f * 1320 * t) + 0.25f * Mathf.Sin(6.283f * 1985 * t)) * Mathf.Exp(-t * 2.4f) * 0.3f));
    public static AudioClip Golpe => Hacer("golpe", 0.6f, () => Onda(0.6f, t => (Mathf.Sin(6.283f * 70 * t) + 0.4f * Mathf.Sin(6.283f * 143 * t) + 0.3f * Mathf.Sin(6.283f * 387 * t)) * Mathf.Exp(-t * 8f) * 0.7f));
    public static AudioClip Tac => Hacer("tac", 0.12f, () => Onda(0.12f, t => Mathf.Sin(6.283f * 950 * t) * Mathf.Exp(-t * 45f) * 0.7f));
    public static AudioClip Chirrido => Hacer("chirrido", 0.5f, () => Onda(0.5f, t => Mathf.Sign(Mathf.Sin(6.283f * (330 + 60 * Mathf.Sin(t * 60)) * t)) * 0.08f * Mathf.Sin(Mathf.PI * t / 0.5f)));
    public static AudioClip Corcho => Hacer("corcho", 0.3f, () => Onda(0.3f, t => Mathf.Sin(6.283f * (900 * Mathf.Exp(-t * 25) + 120) * t) * Mathf.Exp(-t * 14) * 0.8f));

    public static AudioClip Bramido => Hacer("bramido", 2f, () => Onda(2f, t =>
        (Mathf.Sin(6.2832f * 62 * t) + 0.6f * Mathf.Sin(6.2832f * 93 * t) + 0.35f * Mathf.Sin(6.2832f * 124 * t)) * (0.7f + 0.3f * Mathf.Sin(6.2832f * 7 * t)) * 0.32f));

    static float[] Ruido(float dur, float suave, float nivel)
    {
        var r = new System.Random(3);
        var d = new float[(int)(dur * Hz)];
        float a = 0, b = 0;
        for (int i = 0; i < d.Length; i++)
        {
            float x = (float)(r.NextDouble() * 2 - 1);
            a += (x - a) * suave;
            b += (a - b) * 0.02f;
            d[i] = (a - b) * nivel;
        }
        int c = Hz / 4; // cose el final con el inicio para que el bucle no haga clic
        for (int i = 0; i < c; i++) { float k = i / (float)c; d[d.Length - c + i] = d[d.Length - c + i] * (1 - k) + d[i] * k; }
        return d;
    }

    public static AudioClip Agua => Hacer("agua", 3f, () => Ruido(3f, 0.22f, 0.9f));
    public static AudioClip Viento => Hacer("viento", 5f, () => Ruido(5f, 0.03f, 1.6f));
    public static AudioClip Pajaro => Hacer("pajaro", 0.7f, () => Onda(0.7f, t =>
    {
        float u = t % 0.18f;
        return Mathf.Sin(6.283f * (2600 + 900 * Mathf.Sin(u * 45)) * u) * Mathf.Exp(-u * 16) * 0.18f;
    }));

    public static void Sonar(AudioClip c, Vector3 pos, float vol = 1f, float tono = 1f)
    {
        if (c == null || !Application.isPlaying) return;
        var go = new GameObject("Sfx");
        go.transform.position = pos;
        var s = go.AddComponent<AudioSource>();
        s.clip = c;
        s.volume = vol;
        s.pitch = tono;
        s.spatialBlend = 0.75f;
        s.minDistance = 4f;
        s.maxDistance = 45f;
        s.Play();
        UnityEngine.Object.Destroy(go, c.length / Mathf.Max(0.1f, tono) + 0.1f);
    }

    public static AudioSource Bucle(Transform padre, AudioClip c, float vol, float espacial = 1f)
    {
        var go = new GameObject("Bucle_" + c.name);
        go.transform.SetParent(padre, false);
        var s = go.AddComponent<AudioSource>();
        s.clip = c;
        s.loop = true;
        s.volume = vol;
        s.spatialBlend = espacial;
        s.minDistance = 3f;
        s.maxDistance = 30f;
        s.rolloffMode = AudioRolloffMode.Linear;
        s.Play();
        return s;
    }
}
