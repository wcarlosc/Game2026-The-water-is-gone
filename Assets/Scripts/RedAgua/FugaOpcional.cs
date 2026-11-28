using UnityEngine;

// Fuga pequeña y opcional: sellarla gasta 2 de batería.
public class FugaOpcional : Interactuable
{
    public float costo = 2f;
    ParticleSystem agua;

    void Start()
    {
        agua = EfectosAgua.Chorro(transform, 2.2f, 35, 0.7f, 0.06f, 12f);
        agua.Play();
        textoAviso = "Sellar fuga  (-" + costo.ToString("0") + " energía)";
        gesto = "Interactuar";
    }

    public override void Interactuar(IllariController quien)
    {
        var lm = LevelManager.Instancia;
        if (lm != null)
        {
            if (lm.Energia <= costo + 0.5f) { HUDPueblo.Instancia?.Decir("Chaski", "No alcanza la batería.", 2f); return; }
            lm.ConsumirEnergia(costo);
        }
        habilitado = false;
        agua.Stop();
        SonidoSintetico.Sonar(SonidoSintetico.Campana, transform.position, 0.6f);
        HUDPueblo.Instancia?.Mensaje("Fuga sellada", 1.8f);
    }
}
