using UnityEngine;

// Balanceo leve de un arbol, con rafagas irregulares. Gira desde la base.
public class VientoSuave : MonoBehaviour
{
    [Range(0f, 5f)] public float grados = 1.2f;
    public float ritmo = 0.35f;

    Quaternion reposo;
    float fase;

    void Awake()
    {
        reposo = transform.localRotation;
        fase = transform.position.x * 3.1f + transform.position.z * 1.7f;
    }

    void Update()
    {
        float t = Time.time * ritmo;
        float x = Mathf.PerlinNoise(t, fase) - 0.5f;
        float z = Mathf.PerlinNoise(fase, t * 1.3f) - 0.5f;
        transform.localRotation = Quaternion.Euler(x * 2f * grados, 0f, z * 2f * grados) * reposo;
    }
}
