using UnityEngine;

// Hace que un sprite "reaccione" al ambiente sin shaders especiales:
// lo oscurece segun la luz (sol/luna) y lo mezcla con la niebla segun la distancia.
[RequireComponent(typeof(SpriteRenderer))]
public class SpriteAmbiente : MonoBehaviour
{
    public Light luz;                                   // el Sol (que se vuelve luna)
    [Range(0f, 1f)] public float brilloMinimo = 0.2f;   // lo oscuro que llega a estar de noche
    public float distanciaNiebla = 80f;                 // a esta distancia se funde del todo con la niebla

    private SpriteRenderer sr;
    private float intensidadDia;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        if (luz != null) intensidadDia = Mathf.Max(luz.intensity, 0.01f);
    }

    void LateUpdate()
    {
        Camera cam = Camera.main;
        if (cam == null || luz == null) return;

        // Luz: sigue la intensidad y el color del sol/luna
        float b = Mathf.Max(brilloMinimo, luz.intensity / intensidadDia);
        Color tinte = Color.Lerp(Color.white, luz.color, 0.5f) * Mathf.Clamp01(b);

        // Niebla: mas lejos, mas se parece al color de la niebla
        float d = Vector3.Distance(cam.transform.position, transform.position);
        float f = RenderSettings.fog ? Mathf.Clamp01(d / distanciaNiebla) : 0f;

        Color c = Color.Lerp(tinte, RenderSettings.fogColor, f);
        c.a = 1f;
        sr.color = c;
    }
}