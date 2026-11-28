using UnityEngine;

// Crea partículas y luces de agua listas para usar (en el editor o en juego).
public static class EfectosAgua
{
    public static readonly Color Cian = new Color(0.45f, 0.92f, 0.95f);

    static Material Mat(string n) => Resources.Load<Material>("Pueblo/" + n);

    static ParticleSystem Base(Transform padre, string nombre, string material)
    {
        var go = new GameObject(nombre);
        go.transform.SetParent(padre, false);
        var ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var r = go.GetComponent<ParticleSystemRenderer>();
        r.sharedMaterial = Mat(material);
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        return ps;
    }

    static void Alfa(ParticleSystem ps, float entrada, float maximo)
    {
        var c = ps.colorOverLifetime;
        c.enabled = true;
        var g = new Gradient();
        g.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) },
            new[] { new GradientAlphaKey(0, 0), new GradientAlphaKey(maximo, entrada), new GradientAlphaKey(maximo, 0.6f), new GradientAlphaKey(0, 1) });
        c.color = g;
    }

    // Chorro a lo largo de +Z local.
    public static ParticleSystem Chorro(Transform padre, float velocidad, float ritmo, float vida, float grosor, float angulo = 5f)
    {
        var ps = Base(padre, "Chorro", "M_Gota");
        var m = ps.main;
        m.loop = true;
        m.startLifetime = new ParticleSystem.MinMaxCurve(vida * 0.75f, vida * 1.15f);
        m.startSpeed = new ParticleSystem.MinMaxCurve(velocidad * 0.85f, velocidad * 1.1f);
        m.startSize = new ParticleSystem.MinMaxCurve(grosor * 0.6f, grosor * 1.4f);
        m.startColor = new ParticleSystem.MinMaxGradient(new Color(0.50f, 0.90f, 0.95f, 0.55f), new Color(0.92f, 1f, 1f, 0.8f));
        m.gravityModifier = 1f;
        m.simulationSpace = ParticleSystemSimulationSpace.World;
        m.maxParticles = 700;
        m.playOnAwake = false;
        var e = ps.emission;
        e.rateOverTime = ritmo;
        var s = ps.shape;
        s.shapeType = ParticleSystemShapeType.Cone;
        s.angle = angulo;
        s.radius = 0.05f;
        var r = ps.GetComponent<ParticleSystemRenderer>();
        r.renderMode = ParticleSystemRenderMode.Stretch;
        r.velocityScale = 0.035f;
        r.lengthScale = 1.0f;
        Alfa(ps, 0.05f, 0.9f);
        return ps;
    }

    // Surtidor circular hacia arriba (regaderas).
    public static ParticleSystem Surtidor(Transform padre, float velocidad, float ritmo)
    {
        var ps = Chorro(padre, velocidad, ritmo, 1.25f, 0.07f, 28f);
        ps.gameObject.name = "Surtidor";
        ps.transform.localRotation = Quaternion.Euler(-90, 0, 0);
        return ps;
    }

    public static ParticleSystem Niebla(Transform padre, float radio, float ritmo, float alfa = 0.16f)
    {
        var ps = Base(padre, "Rocio", "M_Niebla");
        var m = ps.main;
        m.loop = true;
        m.startLifetime = new ParticleSystem.MinMaxCurve(1.6f, 3f);
        m.startSpeed = new ParticleSystem.MinMaxCurve(0.1f, 0.5f);
        m.startSize = new ParticleSystem.MinMaxCurve(radio * 0.7f, radio * 1.6f);
        m.startRotation = new ParticleSystem.MinMaxCurve(0, 6.28f);
        m.startColor = new Color(0.86f, 0.97f, 1f, 1f);
        m.gravityModifier = -0.01f;
        m.simulationSpace = ParticleSystemSimulationSpace.World;
        m.playOnAwake = false;
        var e = ps.emission;
        e.rateOverTime = ritmo;
        var s = ps.shape;
        s.shapeType = ParticleSystemShapeType.Sphere;
        s.radius = radio * 0.6f;
        Alfa(ps, 0.3f, alfa);
        return ps;
    }

    // Motas doradas flotando en una caja: el aire se vuelve visible.
    public static ParticleSystem Motas(Transform padre, Vector3 caja, float ritmo, Color color)
    {
        var ps = Base(padre, "MotasDeLuz", "M_Mota");
        var m = ps.main;
        m.loop = true;
        m.prewarm = true;
        m.startLifetime = new ParticleSystem.MinMaxCurve(5f, 10f);
        m.startSpeed = 0f;
        m.startSize = new ParticleSystem.MinMaxCurve(0.015f, 0.05f);
        m.startColor = color;
        m.simulationSpace = ParticleSystemSimulationSpace.World;
        m.maxParticles = 400;
        m.playOnAwake = true;
        var e = ps.emission;
        e.rateOverTime = ritmo;
        var s = ps.shape;
        s.shapeType = ParticleSystemShapeType.Box;
        s.scale = caja;
        var n = ps.noise;
        n.enabled = true;
        n.strength = 0.18f;
        n.frequency = 0.25f;
        Alfa(ps, 0.3f, 1f);
        return ps;
    }

    public static ParticleSystem Polvo(Transform padre)
    {
        var ps = Base(padre, "PolvoPasos", "M_Niebla");
        var m = ps.main;
        m.loop = true;
        m.startLifetime = new ParticleSystem.MinMaxCurve(0.35f, 0.7f);
        m.startSpeed = new ParticleSystem.MinMaxCurve(0.2f, 0.6f);
        m.startSize = new ParticleSystem.MinMaxCurve(0.12f, 0.28f);
        m.startColor = new Color(0.86f, 0.76f, 0.64f, 0.5f);
        m.gravityModifier = -0.03f;
        m.simulationSpace = ParticleSystemSimulationSpace.World;
        m.playOnAwake = true;
        var e = ps.emission;
        e.rateOverTime = 0;
        e.rateOverDistance = 2.2f;
        var s = ps.shape;
        s.shapeType = ParticleSystemShapeType.Circle;
        s.radius = 0.1f;
        s.rotation = new Vector3(-90, 0, 0);
        Alfa(ps, 0.1f, 0.45f);
        return ps;
    }

    // Salpicadura única.
    public static void Salpicar(Vector3 pos, int n, float fuerza, Color color)
    {
        var go = new GameObject("Salpicadura");
        go.transform.position = pos;
        var ps = Chorro(go.transform, fuerza, 0, 0.7f, 0.09f, 45f);
        ps.transform.localRotation = Quaternion.Euler(-90, 0, 0);
        var m = ps.main;
        m.startColor = color;
        ps.Play();
        ps.Emit(n);
        Object.Destroy(go, 1.6f);
    }

    public static Light Luz(Transform padre, Vector3 local, Color color, float rango, float intensidad)
    {
        var go = new GameObject("Luz");
        go.transform.SetParent(padre, false);
        go.transform.localPosition = local;
        var l = go.AddComponent<Light>();
        l.type = LightType.Point;
        l.color = color;
        l.range = rango;
        l.intensity = intensidad;
        l.shadows = LightShadows.None;
        return l;
    }
}
