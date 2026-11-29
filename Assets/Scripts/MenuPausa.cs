using UnityEngine;

// Menu de pausa: Esc lo abre y lo cierra. Congela el tiempo y libera el cursor.
// Los botones Continuar y Salir llaman a los metodos publicos de este script.
public class MenuPausa : MonoBehaviour
{
    public GameObject panelPausa;
    public ControlCamaras camaras;      // para saber si hay que volver a bloquear el cursor

    private bool enPausa = false;

    void Start()
    {
        panelPausa.SetActive(false);
        Time.timeScale = 1f;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (enPausa) Continuar();
            else Pausar();
        }
    }

    public void Pausar()
    {
        enPausa = true;
        panelPausa.SetActive(true);
        Time.timeScale = 0f;                       // congela el juego
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Continuar()
    {
        enPausa = false;
        panelPausa.SetActive(false);
        Time.timeScale = 1f;

        // En primera persona el cursor vuelve a bloquearse
        if (camaras != null && camaras.EnPrimeraPersona)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    public void Salir()
    {
        Time.timeScale = 1f;
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;   // en el editor detiene el Play
#else
        Application.Quit();                                 // en el build cierra el programa
#endif
    }
}