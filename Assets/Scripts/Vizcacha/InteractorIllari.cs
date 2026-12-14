using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// Busca el objeto interactuable más cercano, muestra el aviso [E] y lo acciona.
// También lanza el pulso de diagnóstico con Q.
public class InteractorIllari : MonoBehaviour
{
    public float costoPulso = 1f;
    public float enfriamientoPulso = 6f;

    [Tooltip("Objeto de la escena con la onda del pulso (empieza apagado).")]
    public PulsoDiagnostico pulso;

    IllariController illari;
    Interactuable actual;
    float proximoPulso;
    bool primerPulso = true;

    void Awake() { illari = GetComponent<IllariController>(); }

    void Update()
    {
        var hud = HUDPueblo.Instancia;
        var lm = LevelManager.Instancia;
        if (lm != null && lm.Terminado) { if (hud != null) hud.Aviso(null, Vector3.zero); return; }

        var kb = Keyboard.current;
        var gp = Gamepad.current;
        bool e = (kb != null && kb.eKey.wasPressedThisFrame) || (gp != null && gp.buttonWest.wasPressedThisFrame);
        bool q = (kb != null && kb.qKey.wasPressedThisFrame) || (gp != null && gp.leftShoulder.wasPressedThisFrame);

        actual = null;
        if (illari.Actual == IllariController.Estado.Libre)
        {
            float mejor = float.MaxValue;
            foreach (var i in Interactuable.Todos)
            {
                if (!i.Disponible) continue;
                Vector3 d = i.PuntoAviso - (transform.position + Vector3.up * 0.6f);
                if (Mathf.Abs(d.y) > 2f) continue;
                d.y *= 0.4f;
                float m = d.magnitude;
                if (m < i.radio && m < mejor) { mejor = m; actual = i; }
            }
        }
        if (hud != null) hud.Aviso(actual != null ? actual.Aviso : null, actual != null ? actual.PuntoAviso : Vector3.zero);
        if (e && actual != null)
        {
            if (!string.IsNullOrEmpty(actual.gesto)) illari.Gesto(actual.gesto);
            actual.Interactuar(illari);
        }
        if (q && Time.time >= proximoPulso) Pulso(lm, hud);
    }

    void Pulso(LevelManager lm, HUDPueblo hud)
    {
        if (!primerPulso)
        {
            if (lm != null && lm.Energia <= 3f) { if (hud != null) hud.Decir("Chaski", "Batería baja. Guardemos el pulso.", 2.5f); return; }
            if (lm != null) lm.ConsumirEnergia(costoPulso);
        }
        primerPulso = false;
        proximoPulso = Time.time + enfriamientoPulso;
        if (pulso == null) return;
        pulso.gameObject.SetActive(false);
        pulso.transform.position = transform.position + Vector3.up * 0.5f;
        pulso.gameObject.SetActive(true);
    }
}
