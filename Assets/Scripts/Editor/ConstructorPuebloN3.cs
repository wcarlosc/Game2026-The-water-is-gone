using UnityEditor;
using UnityEngine;

// Nivel 3 · Patio de la central.
public static partial class ConstructorPueblo
{
    public static void N3()
    {
        var s = Nueva("N03", 303);
        Gestion("Patio de la central", "Abre la válvula de prueba y sigue el agua.");
        var amb = Ambiente("N03", new Ajuste
        {
            sol = "#FFD199", inten = 2.5f, rotX = 27, rotY = 232, sombra = 0.95f,
            cielo = "#6E8FC4", horizonte = "#8E8078", suelo = "#54443C", niebla = "#C9CBDA", n0 = 45, n1 = 280
        }, m =>
        {
            m.SetColor("_Cenit", Hex("#3D7BD0")); m.SetColor("_Medio", Hex("#8DBDF0")); m.SetColor("_Horizonte", Hex("#FFE2C0"));
            m.SetColor("_Sol", new Color(1.9f, 1.4f, 0.85f)); m.SetFloat("_Nubes", 0.50f);
        }, 8, 4, 0.55f);
        Vector3 dirSol = Quaternion.Euler(27, 232, 0) * Vector3.forward;

        // ---------- suelo y muros
        for (int x = 1; x < 28; x += 2) for (int z = 1; z < 24; z += 2) Suelo(V(x, 0, z), V(0, rnd.Next(4) * 90, 0), Vector3.one);
        for (int x = 23; x <= 27; x += 2) for (int z = -5; z < 0; z += 2) Suelo(V(x, 0, z), Vector3.zero, Vector3.one);

        for (int x = 1; x < 28; x += 2)
        {
            P("Muros/muro_piedra", V(x, 0, 24), 180);                              // norte
            if (x > 16) P("Muros/muro_piedra", V(x, 3, 24), 180);
            else if (x > 12) P("Muros/muro_bajo", V(x, 3, 24), 180);
            if (x != 25 && x != 13) P("Muros/muro_piedra", V(x, 0, 2), 0);         // sur
        }
        P("Muros/muro_puerta", V(13, 0, 2), 0);
        P("Tejado_y_vanos/puerta_verde", V(13, 0, 2.2f), 0, 1, gDeco, false);
        P("Muros/muro_arco", V(25, 0, 2), 0);
        P("Muros/muro_bajo", V(25, 3, 2), 0);
        for (int z = 3; z < 24; z += 2)
        {
            P("Muros/muro_piedra", V(0, 0, z), 90);                                 // oeste
            if (z > 15) P("Muros/muro_bajo", V(0, 3, z), 90);
            bool arco = z == 15 || z == 19;                                         // este: arcos por donde entra el sol
            P(arco ? "Muros/muro_arco" : z % 4 == 1 ? "Muros/muro_ventana" : "Muros/muro_ladrillo", V(28, 0, z), 270);
        }
        foreach (var e in new[] { V(0, 0, 24), V(28, 0, 24), V(0, 0, 2), V(28, 0, 2), V(16, 0, 23.7f), V(12.1f, 0, 23.7f), V(22, 0, 23.7f), V(23.4f, 0, 2), V(26.6f, 0, 2) }) P("Muros/pilar", e);
        foreach (var e in new[] { V(16, 3, 23.8f), V(22, 3, 23.8f), V(28, 3, 24) }) P("Muros/pilar", e);
        // Detrás de los arcos, un límite para que no se salga
        P("Muros/muro_bajo", V(28.7f, 0, 15), 270); P("Muros/muro_bajo", V(28.7f, 0, 19), 270);
        // Pasillo de salida
        for (int z = -5; z < 1; z += 2) { P("Muros/muro_ladrillo", V(22.6f, 0, z + 1), 90); P("Muros/muro_piedra", V(27.4f, 0, z + 1), 270); }
        for (int x = 23; x <= 27; x += 2) P("Muros/muro_piedra", V(x, 0, -6), 0);

        // ---------- T1 (oeste) + escalera + isla de la palanca
        foreach (int x in new[] { 3, 5, 7 }) foreach (int z in new[] { 15, 17, 19 }) P("Escaleras_y_plataformas/plataforma_2n", V(x, 0, z));
        PE("Escaleras_y_plataformas/escalera_recta_2n", V(7, 0, 12), V(0, 180, 0), Vector3.one);
        foreach (int z in new[] { 11, 9 }) P("Escaleras_y_plataformas/plataforma_2n", V(3, 0, z + 0.6f));
        P("Muros/muro_bajo", V(3, 2, 20), 0, 1, gGeo); P("Muros/muro_bajo", V(5, 2, 20), 0); P("Muros/muro_bajo", V(7, 2, 20), 0);

        // ---------- T2 (este)
        foreach (int z in new[] { 7, 9, 11 }) foreach (int x in new[] { 25, 27 }) P("Escaleras_y_plataformas/plataforma_2n", V(x, 0, z));
        P("Escaleras_y_plataformas/plataforma_media", V(23, 0, 11.6f));
        P("Escaleras_y_plataformas/plataforma_1n", V(23, 0, 9.6f));
        P("Escaleras_y_plataformas/plataforma_1n", V(23, 0, 7.6f)); P("Escaleras_y_plataformas/plataforma_media", V(23, 1, 7.6f));

        // Muro bajo saltable
        foreach (int x in new[] { 11, 13, 15, 17 }) P("Escaleras_y_plataformas/plataforma_media", V(x, 0, 8), 0, 1).transform.localScale = V(1, 1, 0.35f);

        // ---------- red de agua
        float zN = 23.3f;
        var principal = Tramo("T_Principal", V(2, 4.2f, zN), V(4.5f, 4.2f, zN), V(4.5f, 1.25f, zN), V(12, 1.25f, zN), V(15.2f, 1.25f, zN), V(15.2f, 2.3f, zN));
        var r1 = Tramo("T_M1_Mercado", V(15.2f, 2.3f, zN), V(10, 2.3f, zN), V(10, 0.12f, zN), V(10, 0.12f, 14.2f));
        var r2 = Tramo("T_M2_Salud", V(15.2f, 2.3f, zN), V(21, 2.3f, zN), V(21, 0.12f, zN), V(21, 0.12f, 8.2f));
        var r3 = Tramo("T_M3_Ladera", V(15.2f, 2.3f, zN), V(15.2f, 3f, zN), V(16.8f, 3f, zN), V(16.8f, 0.12f, zN), V(16.8f, 0.12f, 16.2f));
        var cis = Tramo("T_Cisterna", V(13.6f, 1.25f, zN), V(13.6f, 0.12f, zN), V(13.6f, 0.12f, 19), V(19, 0.12f, 19), V(19, 0.12f, 5f), V(17.2f, 0.12f, 5f), V(17.2f, 0.12f, 3.6f), V(17.2f, 1.1f, 3.6f));
        foreach (var q in new[] { V(4.5f, 0, zN), V(8, 0, zN), V(19, 0, zN) }) P("Tuberías/abrazadera", q + V(0, q.x < 10 ? 1f : 2.05f, 0), 0, 1, gDeco, false);
        P("Equipos/tanque", V(16.6f, 0, 3.7f), 180);

        var v1 = Inter<ValvulaSimple>("V1_Prueba", V(12, 1.25f, zN - 0.18f), 0, "Abrir válvula de prueba");
        v1.volante = Volante(v1.transform, V(0, 0, -0.12f), 0, 1.25f);
        v1.luz = LuzAmbar(v1.transform, V(0, 0.5f, -1.1f), 6, 5);
        var llave = Inter<ValvulaSimple>("Llave_Cisterna", V(13.6f, 1.0f, zN - 0.2f), 0, "Abrir llave de la cisterna");
        llave.volante = Volante(llave.transform, V(0, 0, -0.1f), 0, 0.9f);
        llave.luz = LuzAmbar(llave.transform, V(0, 0.2f, -0.6f), 4, 6);

        Regadera Reg(string n, Vector3 p, float nota, Vector3 planta)
        {
            var go = new GameObject(n); go.transform.SetParent(gRed, false); go.transform.position = p;
            P("Tuberías/tapa", p + V(0.27f, -0.02f, 0), 0, 1.1f, gDeco, false).transform.rotation = Quaternion.Euler(0, 0, 90);
            var re = go.AddComponent<Regadera>(); re.nota = nota; re.velocidad = 5.2f;
            var boca = new GameObject("Boca").transform; boca.SetParent(go.transform, false); boca.localPosition = V(0, 0.45f, 0); re.boca = boca;
            var pl = P("Naturaleza/matojo", p + planta, 0, 1.4f, gDeco, false);
            re.planta = pl.transform;
            var arc = Malla("Arcoiris", MallaArco(), mArco, go.transform, Vector3.zero, false);
            arc.transform.localPosition = V(0, 0.1f, 0.6f); arc.transform.localScale = V(2.2f, 2.4f, 1);
            re.arcoiris = arc;
            return re;
        }
        var m1 = Reg("M1_Mercado", V(10, 0, 13.6f), 523.25f, V(-0.9f, 0, 0.5f));
        var m2 = Reg("M2_Salud", V(21, 0, 7.6f), 659.25f, V(0.8f, 0, 0.8f));
        var m3 = Reg("M3_Ladera", V(16.8f, 0, 15.6f), 783.99f, V(0.9f, 0, -0.4f));

        TapaSaltarina Tapon(string n, Vector3 p, Vector3 cae)
        {
            var t = Inter<TapaSaltarina>(n, p, 0, "Sacar tapón");
            var mo = P("Tuberías/tapa", p + V(0.27f, 0.1f, 0), 0, 1f, t.transform, false);
            mo.transform.rotation = Quaternion.Euler(0, 0, 90);
            t.tapa = mo.transform; t.caida = cae;
            t.luz = LuzAmbar(t.transform, V(0, 0.8f, 0), 3.5f, 5);
            return t;
        }
        var tA = Tapon("Tapon_T1", V(5, 2, 18), V(1.6f, 0, -1f));
        var tB = Tapon("Tapon_T2", V(26.4f, 2, 8), V(-1f, 0, 1.4f));
        var tC = Tapon("Tapon_Escalera", V(9.1f, 0, 10.6f), V(1.8f, 0, -0.6f));

        var pal = Inter<Palanca>("Palanca_Desague", V(3, 2, 9.4f), 0, "Cerrar desagüe");
        pal.gesto = "Palanca";
        P("Equipos/consola", V(3, 2, 9.2f), 180, 0.8f, gDeco, false);
        var brazo = Malla("Brazo", MallaBrazo(), mVolante, pal.transform, Vector3.zero);
        brazo.transform.localPosition = V(0, 0.72f, 0.1f);
        pal.brazo = brazo.transform; pal.desfaseAviso = V(0, 1f, 0); pal.angulo = 75;
        pal.luz = LuzAmbar(pal.transform, V(0, 1.3f, 0.4f), 5, 7);
        var desG = new GameObject("Desague"); desG.transform.SetParent(gRed, false); desG.transform.position = V(4.2f, 0.9f, 9.6f); desG.transform.rotation = Quaternion.Euler(-10, 90, 0);
        var des = EfectosAgua.Chorro(desG.transform, 4f, 120, 0.8f, 0.12f, 8f);

        var comp = new GameObject("Compuerta"); comp.transform.SetParent(gGeo, false); comp.transform.position = V(25, 0, 1.9f);
        var hoja = P("Muros/muro_panel_azul", V(25, 0, 1.9f), 0, 1, comp.transform);
        hoja.name = "Hoja"; hoja.transform.localScale = V(0.64f, 0.82f, 0.5f);
        var cc = comp.AddComponent<CompuertaContrapeso>(); cc.hoja = hoja.transform;
        var sal = Salida(V(25, 0, -2.6f));

        // ---------- placas
        Cartel("MERCADO", V(10, 2.85f, 23.7f), 0, Hex("#F0E6D2"));
        Cartel("SALUD", V(21, 2.85f, 23.7f), 0, Hex("#F0E6D2"));
        Cartel("LADERA", V(17.8f, 1.7f, 23.7f), 0, new Color(0.95f, 0.9f, 0.82f, 0.28f), -9);

        // ---------- opcionales
        Pagina(V(3, 2.5f, 19), "Página 1 · El casco", "«El casco me queda grande. Papá dice que creceré hasta llenarlo. Yo creo que el casco se irá achicando.»");
        var fuga = Inter<FugaOpcional>("Fuga_F1", V(27.3f, 2.6f, 10), 270, "Sellar fuga");
        fuga.transform.rotation = Quaternion.Euler(-20, 270, 0);
        P("Tuberías/tubo_corto", V(27.45f, 2.3f, 10), 90, 1, gDeco, false);
        Bateria(V(10.4f, 0.75f, 5f));
        P("Mercado/banco_piedra", V(10.4f, 0, 5f), 0);

        // ---------- vida
        P("Naturaleza/arbol_molle_adulto", V(3.2f, 0, 5), 30, 1f, gDeco);
        P("Naturaleza/arbol_tara_paraguas", V(24.6f, 0, 20.6f), 80, 1.05f, gDeco);
        P("Naturaleza/arbol_cactus_candelabro", V(1.6f, 0, 22), 0, 0.8f, gDeco);
        P("Naturaleza/arbol_cactus_grupo", V(26.6f, 0, 14), 0, 0.6f, gDeco);
        P("Obra/carretilla", V(18.6f, 0, 12.2f), 130, 1.1f, gDeco);
        P("Mercado/banco_madera", V(12.4f, 0, 12.6f), 20, 1, gDeco);
        P("Obra/caja_herramientas", V(12.2f, 0.48f, 12.6f), 40, 1, gDeco, false);
        foreach (var q in new[] { V(8.4f, 0, 22.6f), V(7.6f, 0, 22.8f), V(2.2f, 2, 15), V(26.9f, 0, 22.8f), V(14.9f, 0, 2.9f), V(11, 0, 2.9f) }) P("Mercado/vasija", q, R(0, 360), R(0.8f, 1.2f), gDeco);
        P("Mercado/garrafon", V(19.6f, 0, 21.8f), 60, 1, gDeco); P("Mercado/saco_patatas", V(20.6f, 0, 22.4f), 0, 1, gDeco); P("Mercado/caja_verduras", V(19.8f, 0, 22.8f), 15, 1, gDeco);
        P("Puente/puente_postes_farol", V(1.2f, 0, 12.6f), 90, 1, gDeco, false);
        P("Naturaleza/roca_clara", V(26.6f, 0, 16.8f), 40, 1.1f, gDeco);
        Matas(46, () => rnd.Next(4) == 0 ? V(R(0.5f, 1.1f), 0, R(3, 23)) : rnd.Next(3) == 0 ? V(R(26.9f, 27.5f), 0, R(13, 23)) : rnd.Next(2) == 0 ? V(R(1, 27), 0, R(22.7f, 23.4f)) : V(R(1, 22), 0, R(2.5f, 3)));
        Banderines(V(0.4f, 3.4f, 14), V(13, 4.4f, 23.7f), 0.8f);
        Banderines(V(13, 4.4f, 23.7f), V(27.8f, 3.2f, 15), 1.1f);

        // ---------- fondo
        Campanario(V(-7, -1, 36));
        Casas(V(-12, 0, 30), V(12, 0, 30), 5, -1.5f, 0.2f);
        Casas(V(14, 0, 32), V(44, 0, 30), 6, -0.5f, 1.5f);
        Casas(V(-18, 0, 44), V(46, 0, 46), 10, 0f, 3.5f, 1.2f, 1.8f);
        Casas(V(34, 0, 3), V(36, 0, 24), 4, -1, 0, 1.1f, 1.4f, 270);
        Casas(V(-7, 0, 4), V(-7, 0, 24), 4, -1, 0, 1.1f, 1.4f, 90);
        Casas(V(2, 0, -5), V(20, 0, -6), 4, -1, 0, 1.1f, 1.3f, 0);
        for (int i = 0; i < 9; i++) P("Naturaleza/" + (i % 2 == 0 ? "eucalipto" : "arbol"), V(R(-14, 44), -0.5f, R(27, 40)), R(0, 360), R(1.2f, 1.9f), gFondo, false);
        var suelo = GameObject.CreatePrimitive(PrimitiveType.Plane); suelo.name = "Llano"; Object.DestroyImmediate(suelo.GetComponent<Collider>());
        suelo.transform.SetParent(gFondo, false); suelo.transform.position = V(14, -1.5f, 30); suelo.transform.localScale = V(40, 1, 40); suelo.GetComponent<Renderer>().sharedMaterial = Lit("M_Llano", Hex("#B79A78"));
        Volcan(V(64, -14, 285), 160, 128, "#BCCBE6");

        // ---------- luz en el aire
        Haz(V(28.4f, 2.6f, 19), dirSol, 1.5f, 11);
        Haz(V(28.4f, 2.6f, 15), dirSol, 1.5f, 10);
        Haz(V(24.5f, 6.6f, 24.4f), dirSol, 2.4f, 17);
        Haz(V(20, 6.6f, 24.2f), dirSol, 1.8f, 16);
        Haz(V(12.5f, 4.5f, 24.2f), dirSol, 1.6f, 12);
        Haz(V(6.5f, 4.2f, 24.2f), dirSol, 1.3f, 10);
        EfectosAgua.Motas(gLuz, V(26, 5, 22), 26, new Color(1f, 0.85f, 0.6f, 0.8f)).transform.position = V(14, 2.6f, 13);
        LuzAmbar(gLuz, V(1.4f, 2.4f, 12.6f), 5, 3);
        EfectosAgua.Luz(gLuz, V(8, 2.4f, 20), Hex("#8FB8FF"), 11, 1.6f);   // rebote frío del cielo en la sombra
        EfectosAgua.Luz(gLuz, V(22, 1.6f, 18), Hex("#FFB98A"), 9, 1.6f);   // rebote cálido del ladrillo
        amb.giroSolFinal = V(33, 226, 0);
        amb.haces = haces.ToArray();

        // ---------- jugador y guion
        Jugador(V(14, 0.1f, 4.2f), 0, 0.014f, 8);
        Control(V(14, 0, 6.2f)); Control(V(5, 2, 15.4f)); Control(V(23.5f, 0, 14));
        var n = new GameObject("N03_Patio").AddComponent<N03_Patio>();
        n.transform.SetParent(gGest, false);
        n.v1 = v1; n.principal = principal; n.ramales = new[] { r1, r2, r3 }; n.regaderas = new[] { m1, m2, m3 }; n.tapones = new[] { tA, tB, tC };
        n.llave = llave; n.cisterna = cis; n.palanca = pal; n.compuerta = cc; n.desague = des; n.salida = sal; n.ambiente = amb;
        GuardarEscena(s, "LVL_03_PatioCentral");
    }

    static Mesh MallaBrazo()
    {
        var v = new System.Collections.Generic.List<Vector3>(); var t = new System.Collections.Generic.List<int>();
        void Caja(Vector3 c, Vector3 e)
        {
            int o = v.Count;
            for (int i = 0; i < 8; i++) v.Add(c + new Vector3((i & 1) == 0 ? -e.x : e.x, (i & 2) == 0 ? -e.y : e.y, (i & 4) == 0 ? -e.z : e.z));
            int[] f = { 0, 2, 1, 1, 2, 3, 4, 5, 6, 5, 7, 6, 0, 1, 4, 1, 5, 4, 2, 6, 3, 3, 6, 7, 0, 4, 2, 2, 4, 6, 1, 3, 5, 3, 7, 5 };
            foreach (int k in f) t.Add(o + k);
        }
        Caja(V(0, 0.28f, 0), V(0.035f, 0.28f, 0.035f));
        Caja(V(0, 0.60f, 0), V(0.10f, 0.07f, 0.07f));
        return Plana(v, t, "BrazoPalanca");
    }
}
