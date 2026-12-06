using System;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Genera capturas 1920x1080 por GPU desde Unity 6 para las escenas reales de M1, M2, M3 y MenuPrincipal
// sin guardar modificaciones sobre las escenas .unity.
public static class CapturadorEvidenciasFeria
{
    const string DirSalida = @"C:\Users\brade\UNSA\3ER AÑO - 1\2do SEMESTRE\IDSE\proyecto\entrega_final_feria\evidencias\capturas_unity";

    public static void GenerarCapturas1080p()
    {
        Directory.CreateDirectory(DirSalida);

        CapturarMenuPrincipal();
        CapturarTunel("Assets/Scenes/Niveles/LVL_01_GaleriaCaptacion.unity", "captura_m1_lvl01_tunel.png",
            new Vector3(11f, 4.2f, -15.5f), new Vector3(4f, 0f, 0f));
        CapturarTunel("Assets/Scenes/Niveles/LVL_02_TunelPresion.unity", "captura_m1_lvl02_tunel.png",
            new Vector3(18f, 4.8f, -17.0f), new Vector3(5f, 0f, 0f));
        CapturarPueblo("Assets/Scenes/Niveles/LVL_03_PatioCentral.unity", "captura_m2_lvl03_patio.png");
        CapturarPueblo("Assets/Scenes/Niveles/LVL_04_CalleFuga.unity", "captura_m2_lvl04_fuga.png");
        CapturarRed3D("Assets/Scenes/Niveles/LVL_07_AislamientoFuga.unity", "captura_m3_lvl07_aislamiento.png", simular: false);
        CapturarRed3D("Assets/Scenes/Niveles/LVL_08_DepositoRegulacion.unity", "captura_m3_lvl08_deposito.png", simular: false);
        CapturarRed3D("Assets/Scenes/Niveles/LVL_09_PlazaControlEquidad.unity", "captura_m3_lvl09_equidad.png", simular: true);

        Debug.Log("[CapturadorEvidenciasFeria] Capturas 1080p generadas en: " + DirSalida);
    }

    static void CapturarMenuPrincipal()
    {
        EditorSceneManager.OpenScene("Assets/Scenes/MenuPrincipal.unity", OpenSceneMode.Single);
        var ui = UnityEngine.Object.FindAnyObjectByType<MenuPrincipalUI>();
        var cam = Camera.main;
        if (ui != null)
        {
            InvocarPrivado(ui, "ConstruirInterfaz");
            var cg = ui.GetComponentInChildren<CanvasGroup>(true);
            if (cg != null) cg.alpha = 1f;
            AjustarCanvasParaCamara(ui.gameObject, cam);
            RenderizarYGuardar(cam, Path.Combine(DirSalida, "captura_menu_principal.png"));

            ui.AlternarCreditos(true);
            AjustarCanvasParaCamara(ui.gameObject, cam);
            RenderizarYGuardar(cam, Path.Combine(DirSalida, "captura_menu_creditos.png"));
        }
    }

    static void CapturarTunel(string rutaEscena, string archivo, Vector3 posCam, Vector3 rotEuler)
    {
        EditorSceneManager.OpenScene(rutaEscena, OpenSceneMode.Single);
        var cam = Camera.main;
        if (cam != null)
        {
            cam.transform.position = posCam;
            cam.transform.rotation = Quaternion.Euler(rotEuler);
        }

        var hud = UnityEngine.Object.FindAnyObjectByType<HUDTunel>();
        var lm = UnityEngine.Object.FindAnyObjectByType<LevelManager>();
        if (hud != null)
        {
            AsignarCampoPrivado(hud, "lm", lm);
            AsignarCampoPrivado(hud, "fuente", Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"));
            InvocarPrivado(hud, "Construir");
            AjustarCanvasParaCamara(hud.gameObject, cam);
        }

        RenderizarYGuardar(cam, Path.Combine(DirSalida, archivo));
    }

    static void CapturarPueblo(string rutaEscena, string archivo)
    {
        EditorSceneManager.OpenScene(rutaEscena, OpenSceneMode.Single);
        var cam = Camera.main;
        var illari = UnityEngine.Object.FindAnyObjectByType<IllariController>();
        if (cam != null && illari != null)
        {
            Vector3 p = illari.transform.position;
            cam.transform.position = p + new Vector3(-5.2f, 4.4f, -6.5f);
            cam.transform.LookAt(p + new Vector3(0.5f, 0.9f, 2.5f));
        }

        var hud = UnityEngine.Object.FindAnyObjectByType<HUDPueblo>();
        var lm = UnityEngine.Object.FindAnyObjectByType<LevelManager>();
        if (hud != null)
        {
            InvocarPrivado(hud, "Construir");
            if (lm != null)
            {
                hud.Objetivo(lm.objetivo);
                hud.Titulo(lm.nombreNivel);
            }
            var textos = hud.GetComponentsInChildren<Text>(true);
            foreach (var t in textos)
            {
                if (t.name == "Texto" && string.IsNullOrEmpty(t.text) && t.transform.parent != null && t.transform.parent.name == "Estado")
                    t.text = "10.0";
            }
            var imgs = hud.GetComponentsInChildren<Image>(true);
            foreach (var im in imgs)
            {
                if (im.gameObject.name == "Iris" || im.gameObject.name == "Velo")
                    im.gameObject.SetActive(false);
            }
            AjustarCanvasParaCamara(hud.gameObject, cam);
        }

        RenderizarYGuardar(cam, Path.Combine(DirSalida, archivo));
    }

    static void CapturarRed3D(string rutaEscena, string archivo, bool simular)
    {
        EditorSceneManager.OpenScene(rutaEscena, OpenSceneMode.Single);
        var cam = Camera.main;
        var gestor = UnityEngine.Object.FindAnyObjectByType<GestorRedSuperficie>();
        var hud = UnityEngine.Object.FindAnyObjectByType<HUDRed3D>();
        var lm = UnityEngine.Object.FindAnyObjectByType<LevelManager>();

        if (gestor != null)
        {
            InvocarPrivado(gestor, "ConstruirGrafoInicial");
            if (simular)
            {
                gestor.Grafo.FijarApertura("V_AislamientoFuga", 0f);
                gestor.Grafo.FijarApertura("V1_Mercado", 0.30f);
                gestor.Grafo.FijarApertura("V2_Puente", 0.40f);
                gestor.Grafo.FijarApertura("V3_Salud", 0.60f);
                gestor.Grafo.FijarApertura("V4_Refugio", 0.60f);
                gestor.Grafo.FijarApertura("V5_Ladera", 1.00f);
            }
            InvocarPrivado(gestor, "EvaluarYNotificar", true);
        }

        if (hud != null)
        {
            AsignarCampoPrivado(hud, "lm", lm);
            AsignarCampoPrivado(hud, "gestor", gestor);
            AsignarCampoPrivado(hud, "fuente", Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"));
            InvocarPrivado(hud, "ConstruirHUD");
            InvocarPrivado(hud, "RefrescarPanelHidraulico");
            if (lm != null)
                hud.MostrarAlertaTemporal(lm.objetivo, 10f);
            AjustarCanvasParaCamara(hud.gameObject, cam);
        }

        RenderizarYGuardar(cam, Path.Combine(DirSalida, archivo));
    }

    static void AjustarCanvasParaCamara(GameObject raiz, Camera cam)
    {
        if (raiz == null || cam == null) return;
        foreach (var canvas in raiz.GetComponentsInChildren<Canvas>(true))
        {
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = cam;
            canvas.planeDistance = Mathf.Max(cam.nearClipPlane + 0.25f, 1.0f);
        }
        Canvas.ForceUpdateCanvases();
    }

    static void RenderizarYGuardar(Camera cam, string rutaArchivo)
    {
        if (cam == null) return;
        const int w = 1920;
        const int h = 1080;
        var rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32);
        var prevTarget = cam.targetTexture;
        var prevActive = RenderTexture.active;

        cam.targetTexture = rt;
        RenderTexture.active = rt;
        cam.Render();

        var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
        tex.Apply();

        File.WriteAllBytes(rutaArchivo, tex.EncodeToPNG());

        cam.targetTexture = prevTarget;
        RenderTexture.active = prevActive;
        UnityEngine.Object.DestroyImmediate(rt);
        UnityEngine.Object.DestroyImmediate(tex);
    }

    static void InvocarPrivado(object obj, string metodo, params object[] args)
    {
        if (obj == null) return;
        var m = obj.GetType().GetMethod(metodo, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
        if (m != null) m.Invoke(obj, args);
    }

    static void AsignarCampoPrivado(object obj, string campo, object valor)
    {
        if (obj == null) return;
        var f = obj.GetType().GetField(campo, BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
        if (f != null) f.SetValue(obj, valor);
    }
}
