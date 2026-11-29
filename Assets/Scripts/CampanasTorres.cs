using System.Collections;
using UnityEngine;

// Campanas 3D: una en cada torre. Suenan solas cada cierto tiempo y tambien al
// presionar B. El sonido es 3D (sale de donde estan las torres y baja con la
// distancia) y se apaga un poco al entrar a la nave (filtro pasa-bajos).
public class CampanasTorres : MonoBehaviour
{
    [Header("Posicion de cada campana (un vacio dentro de cada torre)")]
    public Transform puntoIzq;
    public Transform puntoDer;

    [Header("Sonidos")]
    public AudioClip clipIzq;                   // campana grave (torre izquierda)
    public AudioClip clipDer;                   // campana aguda (torre derecha)
    [Range(0f, 1f)] public float volumen = 1f;

    [Header("Repique")]
    public int golpes = 6;                      // golpes por repique
    public float separacion = 2.4f;             // segundos entre un golpe y el siguiente
    public float retardoInicial = 6f;           // segundos antes del primer repique
    public float intervalo = 90f;               // segundos entre repiques automaticos
    public KeyCode teclaTocar = KeyCode.B;      // repique manual

    [Header("Sonido 3D")]
    public float distanciaMinima = 20f;         // dentro de esta distancia suena a volumen completo
    public float distanciaMaxima = 200f;        // mas alla de esta distancia ya no se oye

    [Header("Efecto al entrar a la nave")]
    public Transform jugador;                   // objeto Jugador (primera persona)
    public Transform camaraOrbital;             // camara orbital
    public float corteInterior = 1200f;         // frecuencia del filtro dentro de la nave (Hz)
    public float volumenInterior = 0.55f;       // volumen relativo dentro de la nave

    private AudioSource fuenteIzq, fuenteDer;
    private AudioLowPassFilter filtroIzq, filtroDer;
    private bool sonando = false;
    private float proximoRepique;
    private float nivelInterior = 0f;           // 0 = afuera, 1 = adentro (cambia suavemente)

    void Awake()
    {
        if (puntoIzq == null || puntoDer == null || clipIzq == null || clipDer == null)
        {
            Debug.LogError("CampanasTorres: faltan asignar los puntos o los clips.");
            enabled = false;
            return;
        }

        fuenteIzq = CrearFuente(puntoIzq, out filtroIzq);
        fuenteDer = CrearFuente(puntoDer, out filtroDer);
        proximoRepique = Time.time + retardoInicial;
    }

    // Crea un AudioSource 3D en el punto indicado
    AudioSource CrearFuente(Transform punto, out AudioLowPassFilter filtro)
    {
        AudioSource fuente = punto.gameObject.AddComponent<AudioSource>();
        fuente.playOnAwake = false;
        fuente.loop = false;
        fuente.spatialBlend = 1f;                           // 1 = totalmente 3D
        fuente.rolloffMode = AudioRolloffMode.Logarithmic;  // el volumen baja con la distancia
        fuente.minDistance = distanciaMinima;
        fuente.maxDistance = distanciaMaxima;
        fuente.dopplerLevel = 0f;                           // sin cambio de tono al moverse
        fuente.spread = 60f;

        filtro = punto.gameObject.AddComponent<AudioLowPassFilter>();
        filtro.cutoffFrequency = 22000f;                    // sin filtrar
        return fuente;
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;                   // en pausa no hace nada

        // Repique automatico o manual
        if (!sonando && (Time.time >= proximoRepique || Input.GetKeyDown(teclaTocar)))
            StartCoroutine(Repique());

        ActualizarEfectoInterior();
    }

    // Toca los golpes alternando entre las dos torres
    IEnumerator Repique()
    {
        sonando = true;
        for (int i = 0; i < golpes; i++)
        {
            bool izquierda = (i % 2 == 0);
            AudioSource fuente = izquierda ? fuenteIzq : fuenteDer;
            AudioClip clip = izquierda ? clipIzq : clipDer;

            // PlayOneShot deja que la resonancia de un golpe siga sonando mientras llega el siguiente
            fuente.PlayOneShot(clip, volumen * Random.Range(0.9f, 1f));
            yield return new WaitForSeconds(separacion);
        }
        sonando = false;
        proximoRepique = Time.time + intervalo;
    }

    // Dentro de la nave el sonido pierde agudos y volumen, como si lo taparan los muros
    void ActualizarEfectoInterior()
    {
        float objetivo = EstaAdentro(PosicionOyente()) ? 1f : 0f;
        nivelInterior = Mathf.MoveTowards(nivelInterior, objetivo, Time.deltaTime * 2f);  // transicion de ~0.5 s

        float corte = Mathf.Lerp(22000f, corteInterior, nivelInterior);
        float vol = Mathf.Lerp(1f, volumenInterior, nivelInterior);

        filtroIzq.cutoffFrequency = corte;
        filtroDer.cutoffFrequency = corte;
        fuenteIzq.volume = vol;
        fuenteDer.volume = vol;
    }

    // Posicion de quien esta escuchando: el jugador o la camara orbital, segun el modo activo
    Vector3 PosicionOyente()
    {
        if (jugador != null && jugador.gameObject.activeInHierarchy) return jugador.position;
        if (camaraOrbital != null) return camaraOrbital.position;
        return Vector3.zero;
    }

    // La nave y el abside ocupan x de -13 a 13 y z de 1.5 a 35 (medidas de la escena)
    bool EstaAdentro(Vector3 p)
    {
        return p.x > -13f && p.x < 13f && p.z > 1.5f && p.z < 35f;
    }
}