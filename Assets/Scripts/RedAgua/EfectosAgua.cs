using UnityEngine;

// Salpicaduras del juego. Todo lo demás (chorros, niebla, luces) ya está puesto en la escena.
public static class EfectosAgua
{
    public static readonly Color Cian = new Color(0.45f, 0.92f, 0.95f);

    static ParticleSystem salpicaduras;

    // Salpicadura única: usa las partículas "Salpicaduras" de la escena.
    public static void Salpicar(Vector3 pos, int n, float fuerza, Color color)
    {
        if (salpicaduras == null)
        {
            var go = GameObject.Find("Salpicaduras");
            if (go == null) return;
            salpicaduras = go.GetComponent<ParticleSystem>();
        }
        salpicaduras.transform.position = pos;
        var m = salpicaduras.main;
        m.startColor = color;
        m.startSpeed = new ParticleSystem.MinMaxCurve(fuerza * 0.85f, fuerza * 1.1f);
        salpicaduras.Emit(n);
    }

}
