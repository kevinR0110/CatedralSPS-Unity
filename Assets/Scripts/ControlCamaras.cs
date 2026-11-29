using UnityEngine;

// Alterna entre la camara en primera persona y la orbital con la tecla C.
// H muestra u oculta el panel de ayuda. La pausa la maneja MenuPausa.
public class ControlCamaras : MonoBehaviour
{
    public GameObject jugador;               // objeto Jugador (contiene la camara FPS)
    public Camera camaraOrbital;
    public GameObject panelAyuda;            // panel de controles

    private bool primeraPersona = true;

    // Lo usa MenuPausa para saber si debe volver a bloquear el cursor
    public bool EnPrimeraPersona { get { return primeraPersona; } }

    void Start()
    {
        AplicarModo();
    }

    void Update()
    {
        // Durante la pausa no se procesan teclas ni clics
        if (Time.timeScale == 0f) return;

        if (Input.GetKeyDown(KeyCode.C))
        {
            primeraPersona = !primeraPersona;
            AplicarModo();
        }

        if (Input.GetKeyDown(KeyCode.H) && panelAyuda != null)
            panelAyuda.SetActive(!panelAyuda.activeSelf);

        // Si el cursor se solto, un clic lo vuelve a bloquear (solo en primera persona)
        if (primeraPersona && Input.GetMouseButtonDown(0) && Cursor.lockState != CursorLockMode.Locked)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    void AplicarModo()
    {
        // Solo una camara activa a la vez
        jugador.SetActive(primeraPersona);
        camaraOrbital.gameObject.SetActive(!primeraPersona);

        // Evita el aviso de dos AudioListener
        AudioListener oyente = camaraOrbital.GetComponent<AudioListener>();
        if (oyente != null) oyente.enabled = !primeraPersona;

        Cursor.lockState = primeraPersona ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !primeraPersona;
    }
}