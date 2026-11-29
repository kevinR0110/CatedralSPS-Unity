using UnityEngine;

// Alterna entre dia (sol) y noche (luna) con una tecla, con transicion suave,
// cambiando la iluminacion ambiental, la musica de fondo y el brillo de los fondos exteriores.
public class DiaNoche : MonoBehaviour
{
    public Light sol;                                   // arrastra el objeto Sol
    public KeyCode tecla = KeyCode.Z;
    public float duracion = 3f;                         // segundos que dura la transicion

    [Header("Audio de Fondo")]
    public AudioSource audioSource;                     // arrastra el componente AudioSource
    public AudioClip musicaDia;                         // background.mp3
    public AudioClip musicaNoche;                       // background_noche.mp3

    [Header("Fondos Exteriores (Afueras)")]
    public Transform objetoAfueras;                     // Arrastra aquí el objeto padre "Afueras" desde la Jerarquía
    private SpriteRenderer[] spritesAfueras;            // Se detectarán solos

    [Header("Noche (luna)")]
    public Color colorLuna = new Color(0.55f, 0.65f, 1f);
    public float intensidadLuna = 0.12f;
    public Vector3 rotacionLuna = new Vector3(35f, 145f, 0f);
    public Color colorNieblaNoche = new Color(0.02f, 0.03f, 0.08f);
    public Color tinteAmbienteNoche = new Color(0.3f, 0.4f, 0.7f);
    public float factorAmbienteNoche = 0.15f;
    public float exposicionCieloNoche = 0.05f;  
    
    // Brillo que tendrán los sprites de la ciudad por la noche (más oscuro)
    public Color colorFondosNoche = new Color(0.35f, 0.35f, 0.45f, 1f);

    // Valores de dia: se leen de la escena al empezar
    private Color colorSol, nieblaDia, ambienteDia;
    private Color colorFondosDia = Color.white;
    private float intensidadSol, intensidadAmbienteDia, exposicionDia;
    private Quaternion rotSol, rotLuna;
    private Material cielo;
    private float t = 0f;                               // 0 = dia, 1 = noche
    private bool noche = false;
    private bool estadoMusicaNoche = false;             // Para controlar el cambio de pista

    void Awake()
    {
        if (sol == null)
        {
            Debug.LogError("DiaNoche: falta asignar el Sol.");
            enabled = false;
            return;
        }

        colorSol = sol.color;
        intensidadSol = sol.intensity;
        rotSol = sol.transform.rotation;
        rotLuna = Quaternion.Euler(rotacionLuna);

        nieblaDia = RenderSettings.fogColor;
        ambienteDia = RenderSettings.ambientLight; // <-- Corregido aquí
        intensidadAmbienteDia = RenderSettings.ambientIntensity;

        // Se trabaja con una copia del cielo para no modificar el material original
        if (RenderSettings.skybox != null && RenderSettings.skybox.HasProperty("_Exposure"))
        {
            cielo = new Material(RenderSettings.skybox);
            RenderSettings.skybox = cielo;
            exposicionDia = cielo.GetFloat("_Exposure");
        }

        // Buscar automáticamente todos los SpriteRenderers dentro de "Afueras" si fue asignado
        if (objetoAfueras != null)
        {
            spritesAfueras = objetoAfueras.GetComponentsInChildren<SpriteRenderer>();
        }
    }

    void Start()
    {
        // Iniciar con la música de día por defecto
        if (audioSource != null && musicaDia != null)
        {
            audioSource.clip = musicaDia;
            audioSource.loop = true;
            audioSource.Play();
        }
    }

    void Update()
    {
        // Si el juego está en pausa (Time.timeScale == 0), pausamos también el audio si estaba sonando
        if (Time.timeScale == 0f)
        {
            if (audioSource != null && audioSource.isPlaying)
            {
                audioSource.Pause();
            }
            return; 
        }
        else
        {
            // Si el juego se despausa y el audio estaba pausado, lo reanudamos
            if (audioSource != null && !audioSource.isPlaying)
            {
                audioSource.UnPause();
            }
        }

        if (Input.GetKeyDown(tecla))
        {
            noche = !noche;
            ActualizarMusica();
        }

        float objetivo = noche ? 1f : 0f;
        if (Mathf.Approximately(t, objetivo)) return;

        t = Mathf.MoveTowards(t, objetivo, Time.deltaTime / duracion);
        Aplicar(Mathf.SmoothStep(0f, 1f, t));
    }

    void ActualizarMusica()
    {
        if (audioSource == null) return;

        // Si pasamos a noche, cambiamos a musicaNoche
        if (noche && !estadoMusicaNoche)
        {
            estadoMusicaNoche = true;
            if (musicaNoche != null)
            {
                audioSource.Stop();
                audioSource.clip = musicaNoche;
                audioSource.Play();
            }
        }
        // Si pasamos a día, cambiamos a musicaDia
        else if (!noche && estadoMusicaNoche)
        {
            estadoMusicaNoche = false;
            if (musicaDia != null)
            {
                audioSource.Stop();
                audioSource.clip = musicaDia;
                audioSource.Play();
            }
        }
    }

    void Aplicar(float k)
    {
        sol.color = Color.Lerp(colorSol, colorLuna, k);
        sol.intensity = Mathf.Lerp(intensidadSol, intensidadLuna, k);
        sol.transform.rotation = Quaternion.Slerp(rotSol, rotLuna, k);

        RenderSettings.fogColor = Color.Lerp(nieblaDia, colorNieblaNoche, k);
        RenderSettings.ambientLight = Color.Lerp(ambienteDia, ambienteDia * tinteAmbienteNoche, k);
        RenderSettings.ambientIntensity = Mathf.Lerp(intensidadAmbienteDia, intensidadAmbienteDia * 0.3f, k);

        if (cielo != null)
            cielo.SetFloat("_Exposure", Mathf.Lerp(exposicionDia, exposicionCieloNoche, k));

        // Transición suave del color (brillo) de los fondos de la ciudad
        if (spritesAfueras != null)
        {
            Color colorActualSprite = Color.Lerp(colorFondosDia, colorFondosNoche, k);
            foreach (SpriteRenderer sr in spritesAfueras)
            {
                if (sr != null)
                {
                    sr.color = colorActualSprite;
                }
            }
        }

        DynamicGI.UpdateEnvironment();                  // refresca la luz ambiente
    }
}