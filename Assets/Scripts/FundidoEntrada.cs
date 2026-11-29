using System.Collections;
using UnityEngine;
using UnityEngine.UI;

// Aparicion suave al entrar a la escena: empieza en negro y se aclara poco a poco,
// mientras el volumen sube. Crea su propia capa negra, no hace falta armar nada.
public class FundidoEntrada : MonoBehaviour
{
    public float espera = 0.3f;             // segundos en negro antes de empezar
    public float duracion = 2.5f;           // segundos que tarda en aclararse
    public Color color = Color.black;
    public bool suavizarVolumen = true;     // el sonido tambien sube poco a poco

    private GameObject capa;

    IEnumerator Start()
    {
        // Canvas propio, por encima de todo lo demas
        capa = new GameObject("FundidoEntrada", typeof(Canvas));
        Canvas canvas = capa.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 999;

        GameObject negro = new GameObject("Negro", typeof(RectTransform), typeof(Image));
        negro.transform.SetParent(capa.transform, false);
        RectTransform rt = negro.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;

        Image img = negro.GetComponent<Image>();
        img.color = color;
        img.raycastTarget = false;          // no bloquea clics

        if (suavizarVolumen) AudioListener.volume = 0f;
        yield return new WaitForSecondsRealtime(espera);

        float t = 0f;
        while (t < duracion)
        {
            t += Time.unscaledDeltaTime;
            float k = Mathf.SmoothStep(0f, 1f, t / duracion);
            img.color = new Color(color.r, color.g, color.b, 1f - k);
            if (suavizarVolumen) AudioListener.volume = k;
            yield return null;
        }

        AudioListener.volume = 1f;
        Destroy(capa);
    }

    void OnDestroy()
    {
        AudioListener.volume = 1f;          // por si se sale de la escena a mitad del fundido
    }
}