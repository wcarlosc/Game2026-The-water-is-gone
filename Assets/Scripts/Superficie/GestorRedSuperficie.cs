using System;
using System.Collections.Generic;
using HastaElUltimoBarrio.Dominio;
using UnityEngine;

public enum ModoRedSuperficie
{
    Nivel07_AislamientoFuga,
    Nivel08_DepositoRegulacion,
    Nivel09_PlazaControlEquidad
}

// Orquesta el grafo hidraulico, la optimizacion de Jain, el simulador predictivo
// "¿Que pasaria si...?" y las visualizaciones 3D en los niveles de superficie.
public class GestorRedSuperficie : MonoBehaviour
{
    public static GestorRedSuperficie Instancia { get; private set; }

    [Header("Configuracion Hidraulica")]
    public ModoRedSuperficie modoEscenario = ModoRedSuperficie.Nivel07_AislamientoFuga;
    public float caudalFuente = 100f;
    public bool permitirRegulacionRemotaEnHUD = false;

    [Header("Escena")]
    public NodoValvula3D[] valvulasEscena;
    public Renderer indicadorZonaSalida;
    public Material matSalidaPendiente;
    public Material matSalidaLista;
    public GameObject[] objetosActivarAlEquilibrar;
    public Renderer[] tuberiasActivarAlEquilibrar;
    public Material matTuberiaActiva;
    public Material matTuberiaSeca;

    public GrafoHidraulico Grafo { get; private set; }
    public ResultadoHidraulico ResultadoReal { get; private set; }
    public ResultadoHidraulico ResultadoMostrado { get; private set; }
    public SolucionOptimaHidraulica SolucionOptima { get; private set; }
    public bool ModoSimulacionActivo { get; private set; }
    public bool RedEquilibradaConfirmada { get; private set; }
    public int IntentosPresurizacion { get; private set; }

    public event Action EstadoActualizado;

    readonly Dictionary<string, float> aperturasSimuladas = new Dictionary<string, float>();
    readonly Dictionary<string, NodoValvula3D> mapaValvulas = new Dictionary<string, NodoValvula3D>();
    IndicadorObjetivo3D indicadorMeta;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ReiniciarEstatico()
    {
        Instancia = null;
    }

    void Awake()
    {
        Instancia = this;
        ConstruirGrafoInicial();
    }

    void Start()
    {
        if (valvulasEscena == null || valvulasEscena.Length == 0)
            valvulasEscena = FindObjectsByType<NodoValvula3D>(FindObjectsSortMode.None);

        foreach (var v in valvulasEscena)
        {
            if (v != null && !string.IsNullOrEmpty(v.aristaId))
                mapaValvulas[v.aristaId] = v;
        }

        var meta = GameObject.FindGameObjectWithTag("Finish");
        if (meta != null)
            indicadorMeta = IndicadorObjetivo3D.Adjuntar(meta.transform, 2.4f);

        EvaluarYNotificar(real: true);
    }

    void ConstruirGrafoInicial()
    {
        bool conFuga = modoEscenario == ModoRedSuperficie.Nivel07_AislamientoFuga
                    || modoEscenario == ModoRedSuperficie.Nivel09_PlazaControlEquidad;
        Grafo = GrafoHidraulico.CrearRedArequipaCincoSectores(incluirRamalFugaAislable: conFuga);

        if (modoEscenario == ModoRedSuperficie.Nivel07_AislamientoFuga)
        {
            // Ramales de barrios pre-calibrados; la rotura inicia abierta (1.0) y Salud cerrado (0.0).
            Grafo.FijarApertura("V1_Mercado", 0.30f);
            Grafo.FijarApertura("V2_Puente", 0.40f);
            Grafo.FijarApertura("V3_Salud", 0.00f);
            Grafo.FijarApertura("V4_Refugio", 0.60f);
            Grafo.FijarApertura("V5_Ladera", 1.00f);
            Grafo.FijarApertura("V_AislamientoFuga", 1.00f);
        }
        else if (modoEscenario == ModoRedSuperficie.Nivel08_DepositoRegulacion)
        {
            Grafo.FijarApertura("V1_Mercado", 1.00f);
            Grafo.FijarApertura("V2_Puente", 0.40f);
            Grafo.FijarApertura("V3_Salud", 0.65f);
            Grafo.FijarApertura("V4_Refugio", 0.60f);
            Grafo.FijarApertura("V5_Ladera", 0.40f);
        }
        else
        {
            Grafo.FijarApertura("V1_Mercado", 1.00f);
            Grafo.FijarApertura("V2_Puente", 1.00f);
            Grafo.FijarApertura("V3_Salud", 1.00f);
            Grafo.FijarApertura("V4_Refugio", 1.00f);
            Grafo.FijarApertura("V5_Ladera", 1.00f);
            if (Grafo.ObtenerArista("V_AislamientoFuga") != null)
                Grafo.FijarApertura("V_AislamientoFuga", 1.00f);
        }

        SolucionOptima = OptimizadorEquidadJain.CalcularOptimo(Grafo, caudalFuente, 0.05f);
        SincronizarDiccionarioSimulacion();
        ActualizarIndicadorSalida(false);
    }

    void SincronizarDiccionarioSimulacion()
    {
        aperturasSimuladas.Clear();
        foreach (var kv in Grafo.CapturarAperturas())
            aperturasSimuladas[kv.Key] = kv.Value;
    }

    public void CambiarValvulaCampo(NodoValvula3D nodo)
    {
        if (nodo == null || Grafo == null) return;
        var arista = Grafo.ObtenerArista(nodo.aristaId);
        if (arista == null) return;

        float nuevaApertura = nodo.CalcularSiguienteApertura(arista.Apertura);
        Grafo.FijarApertura(nodo.aristaId, nuevaApertura);
        RedEquilibradaConfirmada = false;
        ActualizarIndicadorSalida(false);

        if (!ModoSimulacionActivo)
            SincronizarDiccionarioSimulacion();
        else
            aperturasSimuladas[nodo.aristaId] = nuevaApertura;

        AudioManager.Instancia.SonarAgua();
        EvaluarYNotificar(!ModoSimulacionActivo);
    }

    public void AjustarValvulaDesdeHUD(string aristaId, float delta)
    {
        if (Grafo == null) return;
        var arista = Grafo.ObtenerArista(aristaId);
        if (arista == null || !arista.TieneValvula) return;

        if (ModoSimulacionActivo)
        {
            float baseVal = aperturasSimuladas.TryGetValue(aristaId, out float v) ? v : arista.Apertura;
            aperturasSimuladas[aristaId] = Mathf.Clamp01(Mathf.Round((baseVal + delta) * 20f) / 20f);
            GameManager.Instancia.Telemetria.RegistrarConsultaSimulador();
            EvaluarYNotificar(false);
            return;
        }

        if (!permitirRegulacionRemotaEnHUD) return;
        Grafo.FijarApertura(aristaId, Mathf.Clamp01(Mathf.Round((arista.Apertura + delta) * 20f) / 20f));
        RedEquilibradaConfirmada = false;
        ActualizarIndicadorSalida(false);
        SincronizarDiccionarioSimulacion();
        EvaluarYNotificar(true);
    }

    public void AlternarModoSimulacion()
    {
        ModoSimulacionActivo = !ModoSimulacionActivo;
        if (ModoSimulacionActivo)
        {
            SincronizarDiccionarioSimulacion();
            GameManager.Instancia.Telemetria.RegistrarConsultaSimulador();
        }
        EvaluarYNotificar(!ModoSimulacionActivo);
    }

    public void RestaurarVistaReal()
    {
        ModoSimulacionActivo = false;
        SincronizarDiccionarioSimulacion();
        EvaluarYNotificar(true);
    }

    public void AplicarSimulacionARealSiPermitido()
    {
        if (!permitirRegulacionRemotaEnHUD) return;
        Grafo.RestaurarAperturas(aperturasSimuladas);
        ModoSimulacionActivo = false;
        RedEquilibradaConfirmada = false;
        ActualizarIndicadorSalida(false);
        EvaluarYNotificar(true);
    }

    public void ConfirmarPresurizacion()
    {
        var lm = LevelManager.Instancia;
        if (lm != null && lm.Terminado) return;

        if (ModoSimulacionActivo)
        {
            if (permitirRegulacionRemotaEnHUD)
            {
                AplicarSimulacionARealSiPermitido();
            }
            else
            {
                if (HUDRed3D.Instancia != null)
                    HUDRed3D.Instancia.MostrarAlertaTemporal(
                        "Simulación activa: vuelve a Vista Real [Q] y ajusta en campo con [E] antes de confirmar [P].", 3.2f);
                return;
            }
        }
        else
        {
            EvaluarYNotificar(true);
        }

        IntentosPresurizacion++;
        var res = ResultadoReal;

        var valoresApertura = new List<float>();
        foreach (var a in Grafo.Aristas)
        {
            if (a.TieneValvula) valoresApertura.Add(a.Apertura);
        }

        float jainOpt = SolucionOptima != null && SolucionOptima.ResultadoOptimo != null
            ? SolucionOptima.ResultadoOptimo.IndiceEquidadJain
            : 1f;

        if (res.FugaActivaDetectada || !res.TodosAbastecidos)
        {
            GameManager.Instancia.Telemetria.RegistrarResultadoHidraulico(
                IntentosPresurizacion,
                res.IndiceEquidadJain,
                jainOpt,
                false,
                valoresApertura);

            AudioManager.Instancia.SonarChoque();
            Vector3 pos = Vector3.zero;
            var rover = FindAnyObjectByType<RoverController>();
            if (rover != null) pos = rover.transform.position;

            string detalle = res.FugaActivaDetectada
                ? "Fuga activa en calle: cierra la válvula de rotura antes de presurizar."
                : ObtenerPrimerImpactoSocial(res);

            if (lm != null) lm.RegistrarChoque(pos);
            if (HUDRed3D.Instancia != null) HUDRed3D.Instancia.MostrarAlertaTemporal("Golpe de ariete: " + detalle, 3.5f);
            return;
        }

        RedEquilibradaConfirmada = true;
        AudioManager.Instancia.SonarAgua();
        ActualizarIndicadorSalida(true);

        GameManager.Instancia.Telemetria.RegistrarResultadoHidraulico(
            IntentosPresurizacion,
            res.IndiceEquidadJain,
            jainOpt,
            true,
            valoresApertura);

        if (HUDRed3D.Instancia != null)
            HUDRed3D.Instancia.MostrarAlertaTemporal("¡Red equilibrada! Lleva el Rover a la plataforma de salida.", 4.5f);

        EstadoActualizado?.Invoke();
    }

    string ObtenerPrimerImpactoSocial(ResultadoHidraulico res)
    {
        foreach (var s in res.Sectores)
        {
            if (!s.Abastecido && !string.IsNullOrEmpty(s.ImpactoSocialSinAgua))
                return $"{s.Nombre}: {s.ImpactoSocialSinAgua}";
        }
        return "Al menos un sector permanece bajo su caudal mínimo vital.";
    }

    void EvaluarYNotificar(bool real)
    {
        ResultadoReal = Grafo.Evaluar(caudalFuente);
        ResultadoMostrado = real
            ? ResultadoReal
            : Grafo.SimularQuePasariaSi(caudalFuente, aperturasSimuladas);

        var activas = new HashSet<string>(ResultadoReal.AristasActivasIds);
        var sectoresPorDestino = new Dictionary<string, EstadoSector>();
        foreach (var s in ResultadoReal.Sectores)
            sectoresPorDestino[s.Id] = s;

        foreach (var a in Grafo.Aristas)
        {
            if (mapaValvulas.TryGetValue(a.Id, out var nodo))
            {
                nodo.AplicarEstadoVisual(a.Apertura, activas.Contains(a.Id), a.Rota);
                ActualizarIndicadorValvula(a, nodo, sectoresPorDestino);
            }
        }

        ActualizarIndicadorMeta();
        EstadoActualizado?.Invoke();
    }

    void ActualizarIndicadorValvula(
        AristaHidraulica a,
        NodoValvula3D nodo,
        IReadOnlyDictionary<string, EstadoSector> sectoresPorDestino)
    {
        Color rojo = new Color(1f, 0.25f, 0.18f);
        Color ambar = new Color(1f, 0.68f, 0.12f);
        Color verde = new Color(0.22f, 0.85f, 0.48f);
        Color cian = new Color(0.18f, 0.85f, 0.95f);

        int pct = Mathf.RoundToInt(a.Apertura * 100f);

        if (a.Rota)
        {
            if (a.Apertura > 0.01f)
                nodo.ActualizarIndicador("1. CERRAR FUGA [E]", rojo, true);
            else
                nodo.ActualizarIndicador("FUGA CERRADA ✓", verde, false);
            return;
        }

        if (modoEscenario == ModoRedSuperficie.Nivel07_AislamientoFuga && a.Id == "V3_Salud" && a.Apertura < 0.01f)
        {
            nodo.ActualizarIndicador("2. ABRIR SALUD [E]", ambar, true);
            return;
        }

        if (modoEscenario == ModoRedSuperficie.Nivel08_DepositoRegulacion)
        {
            if (a.Id == "V1_Mercado")
            {
                if (!ResultadoReal.TodosAbastecidos && a.Apertura > 0.45f)
                    nodo.ActualizarIndicador("BAJAR MERCADO A 40% [E]", ambar, true);
                else
                    nodo.ActualizarIndicador($"MERCADO: {pct}% ✓", verde, false);
                return;
            }
            if (a.Id == "V5_Ladera")
            {
                if (!ResultadoReal.TodosAbastecidos && a.Apertura < 0.95f)
                    nodo.ActualizarIndicador("SUBIR LADERA A 100% [E]", ambar, true);
                else
                    nodo.ActualizarIndicador($"LADERA: {pct}% ✓", verde, false);
                return;
            }
        }

        if (sectoresPorDestino.TryGetValue(a.DestinoId, out var sec))
        {
            if (!sec.Abastecido)
                nodo.ActualizarIndicador($"{sec.Nombre} ({pct}%) [E]", ambar, true);
            else
                nodo.ActualizarIndicador($"{sec.Nombre} ({pct}%) ✓", verde, false);
            return;
        }

        nodo.ActualizarIndicador($"{nodo.nombreVisible} ({pct}%)", cian, false);
    }

    void ActualizarIndicadorMeta()
    {
        if (indicadorMeta == null || ResultadoReal == null) return;

        if (RedEquilibradaConfirmada)
        {
            indicadorMeta.Configurar("¡META LISTA! VEN AQUÍ", new Color(0.15f, 0.92f, 0.85f), true, true);
        }
        else if (!ResultadoReal.FugaActivaDetectada && ResultadoReal.TodosAbastecidos)
        {
            indicadorMeta.Configurar("PULSA [P] PARA ACTIVAR META", new Color(1f, 0.68f, 0.12f), true, true);
        }
        else
        {
            indicadorMeta.Configurar("META (RESUELVE LA RED)", new Color(0.55f, 0.62f, 0.70f), false, true);
        }
    }

    public string ObtenerGuiaPasoActual()
    {
        if (ResultadoReal == null || Grafo == null) return string.Empty;

        if (RedEquilibradaConfirmada)
        {
            return modoEscenario == ModoRedSuperficie.Nivel09_PlazaControlEquidad
                ? "PASO 4/4: ¡Lavadero activo! Ve a la META CIAN en el sureste."
                : "¡RED LISTA! Conduce el Rover hacia la META CIAN para avanzar.";
        }

        if (modoEscenario == ModoRedSuperficie.Nivel07_AislamientoFuga)
        {
            if (ResultadoReal.FugaActivaDetectada)
                return "PASO 1/3: Ve a la válvula ROJA (Noroeste) y cierra la fuga con [E].";
            var vSalud = Grafo.ObtenerArista("V3_Salud");
            if (vSalud != null && vSalud.Apertura < 0.01f)
                return "PASO 2/3: Ve a la válvula ÁMBAR (Este) y abre el Centro de Salud con [E].";
            if (ResultadoReal.TodosAbastecidos)
                return "PASO 3/3: ¡5/5 sectores cubiertos! Pulsa [P] para confirmar presurización.";
            return "PASO 2/3: Ajusta las válvulas hasta cubrir 5/5 sectores y pulsa [P].";
        }

        if (modoEscenario == ModoRedSuperficie.Nivel08_DepositoRegulacion)
        {
            if (ResultadoReal.TodosAbastecidos)
                return "PASO 3/3: ¡Equilibrio altitudinal listo! Pulsa [P] para confirmar.";
            var vMercado = Grafo.ObtenerArista("V1_Mercado");
            if (vMercado != null && vMercado.Apertura > 0.45f)
                return "PASO 1/3: Ve a Mercado (Suroeste) y baja su válvula a 40% pulsando [E].";
            return "PASO 2/3: Ve a Ladera (Noreste) y abre su válvula al 100% pulsando [E].";
        }

        if (ResultadoReal.FugaActivaDetectada)
            return "PASO 1/4: Ve al Noroeste y cierra la válvula ROJA de fuga con [E].";
        if (ResultadoReal.TodosAbastecidos)
            return "PASO 3/4: ¡5/5 barrios en verde! Pulsa [P] para activar el lavadero comunitario.";
        if (ModoSimulacionActivo)
            return "PASO 2/4: Ajusta [- / +] en el panel hasta poner los 5 barrios en verde y pulsa «Aplicar a Red».";
        return "PASO 2/4: Pulsa [Q] para simular el reparto equitativo y pon los 5 barrios en verde.";
    }

    void ActualizarIndicadorSalida(bool lista)
    {
        if (indicadorZonaSalida != null)
        {
            Material target = lista ? matSalidaLista : matSalidaPendiente;
            if (target != null) indicadorZonaSalida.sharedMaterial = target;
        }

        if (objetosActivarAlEquilibrar != null)
        {
            foreach (var go in objetosActivarAlEquilibrar)
            {
                if (go != null) go.SetActive(lista);
            }
        }

        if (tuberiasActivarAlEquilibrar != null)
        {
            Material matTub = lista ? matTuberiaActiva : matTuberiaSeca;
            if (matTub != null)
            {
                foreach (var r in tuberiasActivarAlEquilibrar)
                {
                    if (r != null) r.sharedMaterial = matTub;
                }
            }
        }
    }

    public string ObtenerResumenComparativoJain()
    {
        if (ResultadoReal == null || Grafo == null) return "";

        float jJug = ResultadoReal.IndiceEquidadJain;
        bool tieneOpt = SolucionOptima != null && SolucionOptima.ResultadoOptimo != null;
        float jOpt = tieneOpt ? SolucionOptima.ResultadoOptimo.IndiceEquidadJain : 1f;
        float efic = jOpt > 1e-4f ? Mathf.Clamp01(jJug / jOpt) * 100f : 100f;

        var claves = new[] { "V1_Mercado", "V2_Puente", "V3_Salud", "V4_Refugio", "V5_Ladera" };
        var cortos = new[] { "V1", "V2", "V3", "V4", "V5" };
        var sb = new System.Text.StringBuilder();
        sb.AppendLine($"Equidad Jain: Jugador {jJug:0.000} vs Óptimo {jOpt:0.000} ({efic:0.0}% del óptimo)");

        for (int i = 0; i < claves.Length; i++)
        {
            var a = Grafo.ObtenerArista(claves[i]);
            float apJug = a != null ? a.Apertura : 0f;
            float apOpt = tieneOpt && SolucionOptima.AperturasOptimas.TryGetValue(claves[i], out float vo) ? vo : apJug;
            sb.Append($"{cortos[i]}:{Mathf.RoundToInt(apJug * 100f)}%/{Mathf.RoundToInt(apOpt * 100f)}%");
            if (i < claves.Length - 1) sb.Append("  |  ");
        }
        return sb.ToString();
    }

    public float ObtenerAperturaMostrada(string aristaId)
    {
        if (ModoSimulacionActivo && aperturasSimuladas.TryGetValue(aristaId, out float sim))
            return sim;
        var a = Grafo != null ? Grafo.ObtenerArista(aristaId) : null;
        return a != null ? a.Apertura : 0f;
    }
}
