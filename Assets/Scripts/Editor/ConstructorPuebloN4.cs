using System.Collections.Generic;
using UnityEngine;

// Nivel 4 · Calle de la fuga.
public static partial class ConstructorPueblo
{
    // Altura del suelo de la calle: tres rampas de 2 m con rellanos.
    static float Alt(float z)
    {
        float R1(float a, float b, float y) => Mathf.Clamp01((z - a) / (b - a)) * y;
        return R1(4, 10, 2) + R1(16, 22, 2) + R1(30, 36, 2);
    }

    static Mesh Cinta(string n, float ancho, float yExtra, float z0, float z1, float paso, System.Func<float, float> centro)
    {
        var v = new List<Vector3>(); var uv = new List<Vector2>(); var t = new List<int>();
        const int C = 10;
        float largo = 0;
        int fila = 0;
        for (float z = z0; z <= z1 + 0.001f; z += paso, fila++)
        {
            float y = Alt(z) + yExtra;
            if (fila > 0) largo += new Vector2(paso, Alt(z) - Alt(z - paso)).magnitude;
            for (int c = 0; c <= C; c++)
            {
                float k = c / (float)C;
                v.Add(V(centro(z) + (k - 0.5f) * ancho, y, z));
                uv.Add(new Vector2(k, largo));
            }
            if (fila == 0) continue;
            int a = (fila - 1) * (C + 1), b = fila * (C + 1);
            for (int c = 0; c < C; c++) t.AddRange(new[] { a + c, b + c, a + c + 1, a + c + 1, b + c, b + c + 1 });
        }
        var m = new Mesh { vertices = v.ToArray(), uv = uv.ToArray(), triangles = t.ToArray() };
        m.RecalculateNormals(); m.RecalculateBounds(); m.RecalculateTangents();
        return Guardar(m, n);
    }

    public static void N4()
    {
        var s = Nueva("N04", 404);
        Gestion("Calle de la fuga", "Aísla la rotura: cierra A y B. Luego abre el desvío C.");
        var amb = Ambiente("N04", new Ajuste
        {
            sol = "#FFDDA8", inten = 2.6f, rotX = 38, rotY = 256, sombra = 0.95f,
            cielo = "#6E92CC", horizonte = "#928076", suelo = "#54423A", niebla = "#C4CEE2", n0 = 50, n1 = 300
        }, m =>
        {
            m.SetColor("_Cenit", Hex("#2F72D2")); m.SetColor("_Medio", Hex("#7FB6F2")); m.SetColor("_Horizonte", Hex("#FBE6CC"));
            m.SetColor("_Sol", new Color(1.8f, 1.45f, 1.0f)); m.SetFloat("_Nubes", 0.46f);
        }, 12, 3, 0.6f);
        Vector3 dirSol = Quaternion.Euler(38, 256, 0) * Vector3.forward;

        // ---------- calle
        float ang = -Mathf.Atan2(2, 6) * Mathf.Rad2Deg, lz = Mathf.Sqrt(40f) / 6f;
        void Plano(float z0, float z1) { for (float z = z0 + 1; z < z1; z += 2) for (int x = 1; x < 12; x += 2) Suelo(V(x, Alt(z), z), V(0, rnd.Next(4) * 90, 0), Vector3.one); }
        void Rampa(float z0) { for (int k = 0; k < 3; k++) for (int x = 1; x < 12; x += 2) { float z = z0 + k * 2 + 1; Suelo(V(x, Alt(z), z), V(ang, 0, 0), V(1, 1, lz)); } }
        Plano(-2, 4); Rampa(4); Plano(10, 16); Rampa(16); Plano(22, 30); Rampa(30); Plano(36, 44);

        // ---------- muros: izquierda ladrillo (sol), derecha sillar y puertas (sombra)
        for (int z = -1; z < 44; z += 2)
        {
            float y = Mathf.Min(Alt(z - 1), Alt(z + 1));
            P("Muros/muro_ladrillo", V(0, y - 2.6f, z), 90, 1, gGeo);
            bool vent = z % 6 == 1 && z > 2;
            P(vent ? "Muros/muro_ventana" : "Muros/muro_ladrillo", V(0, y + 0.4f, z), 90, 1, gGeo);
            if (z > 18 && z < 34) P("Muros/muro_bajo", V(0, y + 3.4f, z), 90, 1, gGeo);

            P("Muros/muro_piedra", V(12, y - 2.6f, z), 270, 1, gGeo);
            string d = z == 7 || z == 19 || z == 33 ? "Muros/muro_puerta" : z % 8 == 5 ? "Muros/muro_ventana" : "Muros/muro_piedra";
            P(d, V(12, y + 0.4f, z), 270, 1, gGeo);
            if (z > 8 && (z < 22 || z > 28)) P("Muros/muro_piedra", V(12, y + 3.4f, z), 270, 1, gGeo);
            if (z % 8 == 7) { P("Muros/columna_ladrillo", V(0.1f, y + 0.2f, z + 1), 0, 1, gGeo); P("Muros/pilar", V(11.9f, y + 0.2f, z + 1), 0, 1, gGeo); }
        }
        for (int x = 1; x < 12; x += 2) { P("Muros/muro_piedra", V(x, 0, -2), 0); P(x == 11 ? "Muros/muro_arco" : "Muros/muro_piedra", V(x, 6, 44), 180); if (x != 11) P("Muros/muro_bajo", V(x, 9, 44), 180); }
        for (int z = 45; z < 49; z += 2) { for (int x = 9; x <= 13; x += 2) Suelo(V(x, 6, z), Vector3.zero, Vector3.one); P("Muros/muro_ladrillo", V(9.2f, 6, z), 90); P("Muros/muro_piedra", V(12.8f, 6, z), 270); }
        for (int x = 9; x <= 13; x += 2) P("Muros/muro_ladrillo", V(x, 6, 49), 180);

        // Arco de entrada: primer plano oscuro que enmarca la cuesta
        P("Muros/pilar", V(2.2f, 0, 3.4f), 0, 1.15f); P("Muros/pilar", V(9.8f, 0, 3.4f), 0, 1.15f);
        for (int k = 0; k < 4; k++) PE("Tejado_y_vanos/viga", V(3.2f + k * 1.9f, 3.4f, 3.4f), Vector3.zero, V(1f, 1.4f, 2f), gGeo, false);
        for (int k = 0; k < 4; k++) PE("Tejado_y_vanos/tejado_tejas", V(3.2f + k * 1.9f, 3.65f, 3.4f), V(0, 0, 0), V(0.95f, 0.6f, 0.8f), gGeo, false);

        // ---------- red de agua
        float xi = 0.62f, xd = 11.38f, h = 1.15f;
        var fuente = Tramo("T_Principal", V(xi, 7.15f, 44), V(xi, 7.15f, 40)); fuente.progreso = 1; fuente.Construir();
        var arriba = Tramo("T_A_Rotura", V(xi, 6 + h, 40), V(xi, 6 + h, 36), V(xi, 4 + h, 30), V(xi, 4 + h, 26.5f));
        var abajo = Tramo("T_Rotura_B", V(xi, 4 + h, 25.5f), V(xi, 4 + h, 22), V(xi, 2 + h, 16), V(xi, 2 + h, 13));
        var mercado = Tramo("T_B_Mercado", V(xi, 2 + h, 13), V(xi, 2 + h, 10), V(xi, h, 4), V(xi, h, -1.6f));
        var desvio = Tramo("T_Desvio_C", V(xi, 6 + h, 41.5f), V(xi, 9.2f, 41.5f), V(xd, 9.2f, 41.5f), V(xd, 6 + h, 41.5f), V(xd, 6 + h, 36), V(xd, 4 + h, 30), V(xd, 4 + h, 22), V(xd, 2 + h, 16), V(xd, 2 + h, 11.6f), V(xd, 6.4f, 11.6f), V(xi, 6.4f, 11.6f), V(xi, 2 + h, 11.6f));
        arriba.progreso = abajo.progreso = 1; arriba.Construir(); abajo.Construir();
        for (float z = 2; z < 43; z += 4) if (Mathf.Abs(z - 26) > 1.5f) P("Tuberías/abrazadera", V(xi - 0.25f, Alt(z) + h - 0.26f, z), 90, 0.9f, gDeco, false);

        ValvulaTactil Val(string n, Vector3 p, float rotY, float ap, TramoAgua tubo)
        {
            var v = Inter<ValvulaTactil>("Valvula_" + n, p, rotY, "");
            v.nombre = n; v.apertura = ap; v.volante = Volante(v.transform, V(0, 0, -0.22f), 0, 1.35f); v.tubo = tubo.transform;
            v.desfaseAviso = V(0, 0.55f, 0); v.radio = 2.1f;
            v.luz = LuzAmbar(v.transform, V(0, 0.5f, -1.1f), 5, 3.2f);
            P("Tuberías/acople", p + V(0, -0.27f, 0), rotY, 1.1f, gDeco, false);
            Cartel(n, p + V(0, 1.1f, 0) + Quaternion.Euler(0, rotY, 0) * V(0, 0, 0.28f), rotY, Hex("#F5A10F"));
            return v;
        }
        var vA = Val("A", V(xi + 0.12f, 6 + h, 40), 270, 1, arriba);
        var vB = Val("B", V(xi + 0.12f, 2 + h, 13), 270, 1, mercado);
        var vC = Val("C", V(xd - 0.12f, 4 + h, 24.6f), 90, 0, desvio);

        JuntaDebil Junta(string n, Vector3 p, float rotY)
        {
            var go = new GameObject(n); go.transform.SetParent(gRed, false); go.transform.SetPositionAndRotation(p, Quaternion.Euler(-12, rotY, 0));
            P("Tuberías/acople", p + V(0, -0.27f, 0), 90, 1.1f, gDeco, false);
            return go.AddComponent<JuntaDebil>();
        }
        var j1 = Junta("J1", V(xi + 0.1f, 2 + h, 15.4f), 90);
        var j2 = Junta("J2", V(xd - 0.1f, 4 + h, 28), 270);
        var j3 = Junta("J3", V(xi + 0.1f, 5 + h, 33), 90);

        // Rotura
        var rot = new GameObject("ROTURA"); rot.transform.SetParent(gRed, false); rot.transform.position = V(xi + 0.15f, 4 + h, 26);
        P("Ruinas_e_industria/tubo_roto_base", V(1.15f, 4, 26.1f), 180, 0.95f, gDeco, false);
        ParticleSystem Cho(string n, Vector3 local, Vector3 eul, float vel, float rit, float vida, float gr, float an)
        {
            var g = new GameObject(n).transform; g.SetParent(rot.transform, false); g.localPosition = local; g.localRotation = Quaternion.Euler(eul);
            var ps = EfectosAgua.Chorro(g, vel, rit, vida, gr, an); var m = ps.main; m.playOnAwake = true; m.maxParticles = 900;
            return ps;
        }
        var c1 = Cho("Chorro_1", Vector3.zero, V(-38, 78, 0), 8.5f, 420, 1.15f, 0.075f, 6);
        var c2 = Cho("Chorro_2", V(0, 0.1f, 0.1f), V(-58, 100, 0), 7f, 220, 1.2f, 0.06f, 9);
        var c3 = Cho("Chorro_3", V(0, -0.1f, -0.1f), V(-10, 120, 0), 5.5f, 200, 0.9f, 0.065f, 11);
        var ni = EfectosAgua.Niebla(rot.transform, 1.5f, 11, 0.15f); ni.transform.localPosition = V(2.2f, 0.4f, 0); { var m = ni.main; m.playOnAwake = true; }
        var r1 = Cho("Retorno_1", V(0, 0, -0.4f), V(-25, 110, 0), 7, 300, 1f, 0.075f, 8);
        { var m = r1.main; m.playOnAwake = false; m.startColor = new Color(0.8f, 0.9f, 0.85f, 0.9f); }
        var arc = Malla("Arcoiris", MallaArco(), mArco, rot.transform, Vector3.zero, false);
        arc.transform.localPosition = V(3.4f, -0.9f, 1.4f); arc.transform.localScale = V(2.7f, 2.7f, 1);
        var lr1 = EfectosAgua.Luz(rot.transform, V(1.4f, 0.2f, 0), EfectosAgua.Cian, 7, 4.5f);
        var lr2 = EfectosAgua.Luz(rot.transform, V(3f, -0.6f, -1.5f), EfectosAgua.Cian, 6, 4.5f);

        // Lámina de agua y suelo mojado
        System.Func<float, float> cen = z => 5f + Mathf.Sin(z * 0.23f) * 1.1f;
        var lam = Malla("LaminaAgua", Cinta("N04_Lamina", 6.2f, 0.06f, -1.9f, 39, 0.5f, cen), mAgua, gRed, Vector3.zero, false);
        var moj = Malla("SueloMojado", Cinta("N04_Mojado", 9.6f, 0.035f, -1.9f, 40, 0.5f, z => 5.6f + Mathf.Sin(z * 0.23f) * 0.7f), mMojado, gRed, Vector3.zero, false);

        Corriente Corr(string n, float z0, float z1, float f, bool late)
        {
            var go = new GameObject(n); go.transform.SetParent(gPel, false); go.layer = 2;
            float y0 = Alt(z0), y1 = Alt(z1);
            go.transform.position = V(cen((z0 + z1) / 2), (y0 + y1) / 2 + 0.5f, (z0 + z1) / 2);
            go.transform.rotation = Quaternion.LookRotation(V(0, y0 - y1, z0 - z1));
            var bc = go.AddComponent<BoxCollider>(); bc.isTrigger = true; bc.size = V(6.6f, 1.6f, new Vector2(z1 - z0, y1 - y0).magnitude + 0.2f);
            var c = go.AddComponent<Corriente>(); c.fuerza = f; c.late = late;
            return c;
        }
        var co1 = Corr("Corriente_Baja", 4, 10, 1.5f, false);
        Corr("Corriente_Rellano1", 10, 16, 0.8f, false);
        var co2 = Corr("Corriente_Media", 16, 22, 1.8f, false);
        var co3 = Corr("Corriente_Alta", 30, 36, 3f, true);

        // ---------- peligros
        var bar = new GameObject("ChorroBarredor"); bar.transform.SetParent(gPel, false); bar.transform.SetPositionAndRotation(V(11.2f, 2 + 0.75f, 13.4f), Quaternion.Euler(0, 270, 0));
        var cb = bar.AddComponent<ChorroBarredor>(); cb.alcance = 6.5f; cb.tapan = ~LayerMask.GetMask("Jugador", "Ignore Raycast");
        P("Tuberías/codo_90", V(11.3f, 2.2f, 13.4f), 180, 0.9f, gDeco, false);
        var sp = new GameObject("SpawnerBidones"); sp.transform.SetParent(gPel, false); sp.transform.SetPositionAndRotation(V(6.2f, 4.6f, 22.6f), Quaternion.Euler(0, 180, 0));
        var sr = sp.AddComponent<SpawnerRodante>(); sr.modelo = Prefab("Restos/bidon_oxidado", false); sr.recorrido = 21; sr.ancho = 6; sr.suelo = LayerMask.GetMask("Default");
        var cvG = new GameObject("ChorroVertical"); cvG.transform.SetParent(gPel, false); cvG.transform.position = V(9.2f, 4, 27.2f);
        var cv = cvG.AddComponent<ChorroVertical>();
        P("Obra/rejilla_suelo", V(9.2f, 4.02f, 27.2f), 0, 1.3f, gDeco, false);
        // Balcón secreto
        PE("Suelos/suelo_losas_beige", V(11f, 6.7f, 29), Vector3.zero, V(0.9f, 0.8f, 1), gGeo); PE("Suelos/suelo_losas_beige", V(11f, 6.7f, 27), Vector3.zero, V(0.9f, 0.8f, 1), gGeo);
        foreach (float z in new[] { 26.3f, 29.7f }) PE("Tejado_y_vanos/viga", V(11.1f, 6.2f, z), Vector3.zero, V(0.8f, 1, 1), gDeco, false);
        Pagina(V(11.2f, 7.25f, 29), "Página 2 · La mano lenta", "«Quien cierra de golpe, rompe dos veces. La mano lenta llega antes.»");

        foreach (var q in new[] { V(2.6f, 0, 31.2f), V(8.4f, 0, 32.8f), V(3.4f, 0, 34.6f) })
        {
            var a = Inter<Argolla>("Argolla", V(q.x, Alt(q.z) + 0.75f, q.z), 0, "Agarrarse");
            a.gesto = ""; a.radio = 1.5f;
            P("Muros/pilar", V(q.x, Alt(q.z) - 2.0f, q.z), 0, 1, gGeo);
            Volante(a.transform, V(0, 0.42f, 0), 0, 0.6f);
            a.luz = LuzAmbar(a.transform, V(0, 0.8f, 0), 2.6f, 3);
        }

        // Coberturas
        foreach (var q in new[] { V(8.6f, 0, 11.4f), V(3.4f, 0, 14.6f), V(9.2f, 0, 18.6f), V(2.8f, 0, 20.4f), V(9.4f, 0, 31) }) P("Obra/barrera", V(q.x, Alt(q.z), q.z), R(-18, 18), 1, gDeco);
        P("Obra/carretilla", V(9.6f, 2, 11.2f), 200, 1.1f, gDeco); P("Restos/palet", V(2.6f, 4, 23.2f), 30, 1, gDeco); P("Obra/caja_herramientas", V(2.6f, 4.18f, 23.2f), 0, 1, gDeco, false);

        // ---------- baliza
        var bg = new GameObject("Baliza"); bg.transform.SetParent(gLuz, false); bg.transform.position = V(0.9f, 8.1f, 28);
        P("Obra/baliza", V(0.75f, 7.7f, 28), 90, 1.5f, gDeco, false);
        var bz = bg.AddComponent<BalizaGiratoria>();
        bz.focos = new Light[2];
        for (int k = 0; k < 2; k++)
        {
            var f = new GameObject("Foco"); f.transform.SetParent(bg.transform, false); f.transform.localRotation = Quaternion.Euler(16, k * 180, 0);
            var l = f.AddComponent<Light>(); l.type = LightType.Spot; l.color = Hex("#FF9F1C"); l.range = 17; l.spotAngle = 46; l.innerSpotAngle = 18; l.intensity = 60; l.shadows = LightShadows.None;
            bz.focos[k] = l;
        }
        bz.nucleo = LuzAmbar(bg.transform, Vector3.zero, 5, 6);

        // ---------- opcionales y salida
        var fuga = Inter<FugaOpcional>("Fuga_F2", V(xi + 0.1f, Alt(6.5f) + h, 6.5f), 90, "Sellar fuga"); fuga.transform.rotation = Quaternion.Euler(-15, 90, 0);
        Bateria(V(10.4f, 6.55f, 38.4f)); P("Mercado/banco_piedra", V(10.4f, 6, 38.4f), 90);
        var sal = Salida(V(11, 6, 46));
        Cartel("V-07 · Revisada", V(xi - 0.2f, 8.3f, 37.4f), 270, Hex("#E9DCC0"), 4);
        Volante(gDeco, V(xi + 0.05f, 7.6f, 37.4f), 270, 1f).localRotation = Quaternion.Euler(0, 270, 0);

        // ---------- vida
        P("Naturaleza/arbol_molle_inclinado", V(10.6f, 2, 15), 200, 0.9f, gDeco);
        P("Naturaleza/arbol_cactus_candelabro", V(10.8f, 6, 42.6f), 0, 0.8f, gDeco);
        P("Naturaleza/arbol_cactus_solitario", V(1.4f, 4, 29.4f), 0, 0.7f, gDeco, false);
        P("Naturaleza/arbol_tara_inclinada", V(10.4f, 0, 1), 150, 0.9f, gDeco);
        P("Naturaleza/rocas_oscuras", V(10.6f, 0, 2.8f), 30, 1.2f, gDeco); P("Naturaleza/roca_clara", V(1.6f, 6, 42.4f), 0, 1.2f, gDeco);
        foreach (var q in new[] { V(11.2f, 0, 6), V(11.2f, 0, 20.4f), V(11.1f, 0, 32), V(1.2f, 0, 10.6f), V(11.2f, 0, 37.2f) }) P("Mercado/vasija", V(q.x, Alt(q.z), q.z), R(0, 360), R(0.8f, 1.15f), gDeco);
        foreach (float z in new[] { 7f, 19f, 33f }) P("Tejado_y_vanos/" + (z == 19f ? "puerta_verde" : "puerta_madera"), V(11.72f, Mathf.Min(Alt(z - 1), Alt(z + 1)) + 0.4f, z), 270, 1, gDeco, false);
        Matas(54, () => { float z = R(-1, 43); return V(rnd.Next(2) == 0 ? R(0.45f, 1.0f) : R(11f, 11.5f), Alt(z), z); });
        Banderines(V(0.2f, 5.2f, 8), V(11.8f, 5.8f, 10), 0.7f);
        Banderines(V(0.2f, 7.6f, 17), V(11.8f, 8.2f, 19), 0.8f);
        Banderines(V(0.2f, 9.4f, 31), V(11.8f, 9.2f, 33), 0.8f);

        // ---------- fondo
        for (int k = 0; k < 6; k++)
        {
            float z = 3 + k * 8;
            P("Edificios/casa_ladrillo", V(-3.6f, Alt(z) - 0.4f, z + R(-1, 1)), 90 + R(-6, 6), R(1.15f, 1.4f), gFondo, false);
            P("Edificios/" + (k == 4 ? "clinica" : "casa_ladrillo"), V(16.2f, Alt(z) + 0.2f, z + 3 + R(-1, 1)), 270 + R(-6, 6), R(1.2f, 1.5f), gFondo, false);
        }
        Casas(V(-14, 0, 50), V(26, 0, 52), 8, 4.5f, 6.5f, 1.1f, 1.5f);
        Casas(V(-22, 0, 64), V(36, 0, 66), 10, 6f, 10f, 1.2f, 1.8f);
        Casas(V(-12, 0, 2), V(-14, 0, 44), 7, 0, 5, 1.1f, 1.5f, 90);
        Casas(V(24, 0, 2), V(26, 0, 44), 7, 0, 5, 1.1f, 1.5f, 270);
        Campanario(V(16.5f, 4.5f, 58));
        for (int i = 0; i < 10; i++) { float z = R(4, 60); P("Naturaleza/" + (i % 2 == 0 ? "eucalipto" : "arbol"), V(i % 3 == 0 ? R(-9, -5) : R(19, 24), Alt(z) - 0.5f, z), R(0, 360), R(1.2f, 1.8f), gFondo, false); }
        var llano = GameObject.CreatePrimitive(PrimitiveType.Plane); llano.name = "Llano"; Object.DestroyImmediate(llano.GetComponent<Collider>());
        llano.transform.SetParent(gFondo, false); llano.transform.SetPositionAndRotation(V(6, 1.2f, 40), Quaternion.Euler(-4, 0, 0)); llano.transform.localScale = V(40, 1, 40);
        llano.GetComponent<Renderer>().sharedMaterial = Lit("M_Llano", Hex("#B79A78"));
        Volcan(V(20, -8, 285), 160, 132, "#B8CBEA");

        // ---------- luz en el aire
        for (int k = 0; k < 7; k++) { float z = 5 + k * 6.2f; Haz(V(12.2f, Alt(z) + (z > 22 && z < 28 ? 4f : 6.6f), z + R(-1, 1)), dirSol, R(1.2f, 2.4f), R(9, 13)); }
        EfectosAgua.Motas(gLuz, V(12, 6, 40), 24, new Color(1f, 0.9f, 0.7f, 0.7f)).transform.position = V(6, 5, 20);
        foreach (float z in new[] { 8f, 20f, 33f }) EfectosAgua.Luz(gLuz, V(9.8f, Alt(z) + 1.6f, z), Hex("#9DBEFF"), 8, 1.4f);
        foreach (float z in new[] { 12f, 27f, 39f }) EfectosAgua.Luz(gLuz, V(2.2f, Alt(z) + 1.8f, z), Hex("#FFA873"), 7, 1.2f);
        foreach (float z in new[] { 7f, 19f, 33f }) { LuzAmbar(gLuz, V(11.2f, Alt(z) + 2.6f, z), 4.5f, 4); }
        amb.haces = haces.ToArray();

        // ---------- jugador y guion
        Jugador(V(6, 0.1f, 0.4f), 0, 0.017f, 4);
        Control(V(6, 2, 11)); Control(V(7.5f, 4, 23.4f)); Control(V(6, 6, 37));
        var n = new GameObject("N04_Calle").AddComponent<N04_Calle>(); n.transform.SetParent(gGest, false);
        n.a = vA; n.b = vB; n.c = vC; n.arriba = arriba; n.abajo = abajo; n.mercado = mercado; n.desvio = desvio; n.j1 = j1; n.j2 = j2; n.j3 = j3;
        n.lamina = lam.GetComponent<Renderer>(); n.mojado = moj.GetComponent<Renderer>(); n.corrienteBaja = co1; n.corrienteMedia = co2; n.corrienteAlta = co3;
        n.rotura = new[] { c1, c2, c3, ni }; n.retorno = new[] { r1 }; n.lucesRotura = new[] { lr1, lr2 };
        n.arcoiris = arc; n.barredor = cb; n.vertical = cv; n.bidones = sr; n.baliza = bz; n.ambiente = amb; n.salida = sal;
        GuardarEscena(s, "LVL_04_CalleFuga");
    }
}
