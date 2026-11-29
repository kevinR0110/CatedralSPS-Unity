using UnityEngine;
using SceneManagement = UnityEngine.SceneManagement.SceneManager;

// Pantalla de inicio: al presionar Enter se carga la escena de la catedral.
// El texto "Presiona ENTER para iniciar" parpadea suavemente. Esc cierra el programa.
public class MenuPrincipal : MonoBehaviour
{
    public string escenaJuego = "Catedral_Main";    // nombre exacto de la escena
    public GameObject textoInicio;                  // el texto "Presiona ENTER para iniciar"
    public float velocidadParpadeo = 0.7f;          // segundos que dura encendido y apagado

    private bool cargando = false;

    void Update()
    {
        // Parpadeo del texto
        if (textoInicio != null)
            textoInicio.SetActive(Mathf.FloorToInt(Time.unscaledTime / velocidadParpadeo) % 2 == 0);

        if (cargando) return;

        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            cargando = true;                        // evita cargar dos veces si presionan Enter seguido
            SceneManagement.LoadScene(escenaJuego);
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}