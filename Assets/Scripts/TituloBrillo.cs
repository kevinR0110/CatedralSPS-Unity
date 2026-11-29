using UnityEngine;
using UnityEngine.UI;

// Efecto para el titulo: entra bajando y apareciendo, luego flota suavemente
// y su color cambia entre dos tonos (brillo dorado). Funciona con Text y TextMeshPro.
// Si el objeto tiene un componente Outline, tambien anima un halo.
[RequireComponent(typeof(Graphic))]
public class TituloBrillo : MonoBehaviour
{
    [Header("Brillo")]
    public Color colorA = new Color(1f, 0.82f, 0.4f);       // dorado
    public Color colorB = new Color(1f, 0.96f, 0.82f);      // crema claro
    public float velocidadBrillo = 0.5f;                    // ciclos por segundo

    [Header("Flotar")]
    public float flotar = 6f;                               // cuanto sube y baja (px)
    public float velocidadFlotar = 0.4f;

    [Header("Entrada")]
    public float retardoEntrada = 0.8f;                     // segundos antes de aparecer
    public float duracionEntrada = 2f;
    public float caidaEntrada = 40f;                        // desde que altura baja (px)

    private Graphic grafico;
    private RectTransform rt;
    private Outline halo;
    private Vector2 posBase;
    private float tInicio;

    void Awake()
    {
        grafico = GetComponent<Graphic>();
        rt = (RectTransform)transform;
        halo = GetComponent<Outline>();                     // opcional
        posBase = rt.anchoredPosition;
        tInicio = Time.unscaledTime;
    }

    void Update()
    {
        float t = Time.unscaledTime;

        // Entrada: de 0 a 1, frenando al final
        float e = Mathf.Clamp01((t - tInicio - retardoEntrada) / duracionEntrada);
        e = 1f - Mathf.Pow(1f - e, 3f);

        // Brillo: onda de 0 a 1 que mezcla los dos colores
        float onda = 0.5f + 0.5f * Mathf.Sin(t * velocidadBrillo * Mathf.PI * 2f);
        Color c = Color.Lerp(colorA, colorB, onda);
        c.a = e;
        grafico.color = c;

        if (halo != null)
        {
            Color h = colorA;
            h.a = e * (0.25f + 0.35f * onda);               // el halo late con el brillo
            halo.effectColor = h;
        }

        float y = Mathf.Sin(t * velocidadFlotar * Mathf.PI * 2f) * flotar + (1f - e) * caidaEntrada;
        rt.anchoredPosition = posBase + Vector2.up * y;
    }
}