using UnityEngine;

// Baliza ámbar: dos focos opuestos que barren los muros.
public class BalizaGiratoria : MonoBehaviour
{
    public float rpm = 50f;
    public Light[] focos;
    public Light nucleo;
    float[] fuerza;
    float fNucleo, obj = 1f, act = 1f;

    void Awake()
    {
        fuerza = new float[focos.Length];
        for (int i = 0; i < focos.Length; i++) fuerza[i] = focos[i].intensity;
        if (nucleo != null) fNucleo = nucleo.intensity;
    }

    public void Apagar() { obj = 0f; }

    void Update()
    {
        transform.Rotate(0f, rpm * 6f * Time.deltaTime, 0f, Space.World);
        act = Mathf.MoveTowards(act, obj, Time.deltaTime * 0.6f);
        for (int i = 0; i < focos.Length; i++) focos[i].intensity = fuerza[i] * act;
        if (nucleo != null) nucleo.intensity = fNucleo * act;
    }
}
