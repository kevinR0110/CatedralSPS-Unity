using UnityEngine;
using UnityEngine.UI;

// Polvo dorado flotante para la pantalla de inicio. Crea sus propias particulas
// (circulos suaves) dentro del contenedor, suben despacio, se mecen y titilan.
public class ParticulasInicio : MonoBehaviour
{
    public RectTransform contenedor;                    // objeto UI que cubre toda la pantalla
    public int cantidad = 70;
    public Color color = new Color(1f, 0.85f, 0.5f, 0.9f);
    public Vector2 tamano = new Vector2(4f, 16f);       // tamano minimo y maximo (px)
    public Vector2 velocidad = new Vector2(15f, 45f);   // velocidad de subida (px/s)
    public float balanceo = 30f;                        // cuanto se mecen de lado (px)

    private class Particula
    {
        public RectTransform rt;
        public Image img;
        public float x0, y, vel, fase, freqBalanceo, freqBrillo, amplitud;
    }

    private Particula[] particulas;

    void Start()
    {
        Sprite circulo = CrearCirculoSuave(64);
        particulas = new Particula[cantidad];

        for (int i = 0; i < cantidad; i++)
        {
            GameObject go = new GameObject("Particula", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(contenedor, false);

            Particula p = new Particula();
            p.rt = go.GetComponent<RectTransform>();
            p.rt.anchorMin = p.rt.anchorMax = new Vector2(0.5f, 0.5f);
            p.img = go.GetComponent<Image>();
            p.img.sprite = circulo;
            p.img.raycastTarget = false;                // no estorba a los clics

            Reiniciar(p, true);
            particulas[i] = p;
        }
    }

    void Update()
    {
        Rect r = contenedor.rect;
        float hh = r.height / 2f;
        float t = Time.unscaledTime;
        float dt = Time.unscaledDeltaTime;

        foreach (Particula p in particulas)
        {
            p.y += p.vel * dt;
            if (p.y > hh + 20f) Reiniciar(p, false);

            float x = p.x0 + Mathf.Sin(t * p.freqBalanceo + p.fase) * p.amplitud;
            p.rt.anchoredPosition = new Vector2(x, p.y);

            // Titileo + aparecen y se desvanecen cerca del borde de arriba y abajo
            float brillo = 0.55f + 0.45f * Mathf.Sin(t * p.freqBrillo + p.fase);
            float borde = Mathf.Clamp01((p.y + hh) / 150f) * Mathf.Clamp01((hh - p.y) / 150f);

            Color c = color;
            c.a = color.a * brillo * borde;
            p.img.color = c;
        }
    }

    void Reiniciar(Particula p, bool alInicio)
    {
        Rect r = contenedor.rect;
        float hw = r.width / 2f, hh = r.height / 2f;

        p.x0 = Random.Range(-hw, hw);
        p.y = alInicio ? Random.Range(-hh, hh) : -hh - 20f;   // al inicio, repartidas por toda la pantalla
        p.vel = Random.Range(velocidad.x, velocidad.y);
        p.fase = Random.Range(0f, Mathf.PI * 2f);
        p.freqBalanceo = Random.Range(0.3f, 0.9f);
        p.freqBrillo = Random.Range(0.8f, 2.2f);
        p.amplitud = Random.Range(0.3f, 1f) * balanceo;
        p.rt.sizeDelta = Vector2.one * Random.Range(tamano.x, tamano.y);
    }

    // Dibuja un circulo blanco que se difumina hacia el borde
    Sprite CrearCirculoSuave(int lado)
    {
        Texture2D tex = new Texture2D(lado, lado, TextureFormat.RGBA32, false);
        float centro = (lado - 1) / 2f;
        for (int y = 0; y < lado; y++)
        {
            for (int x = 0; x < lado; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(centro, centro)) / centro;
                float a = Mathf.Clamp01(1f - d);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, a * a));
            }
        }
        tex.Apply();
        tex.wrapMode = TextureWrapMode.Clamp;
        return Sprite.Create(tex, new Rect(0, 0, lado, lado), new Vector2(0.5f, 0.5f));
    }
}