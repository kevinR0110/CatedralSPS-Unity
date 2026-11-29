using UnityEngine;

// Enciende y apaga la lluvia al presionar una tecla (O).
// La lluvia sigue a la camara principal y el script crea las particulas solo.
public class Lluvia : MonoBehaviour
{
    public KeyCode tecla = KeyCode.O;
    public bool empezarLloviendo = false;

    [Header("Aspecto")]
    public Color color = new Color(0.7f, 0.8f, 1f, 0.5f);
    public float intensidad = 2500f;            // gotas por segundo
    public float velocidad = 18f;               // velocidad de caida (m/s)
    public float area = 30f;                    // ancho de la zona de lluvia (m)
    public float altura = 20f;                  // desde que altura sobre la camara cae (m)

    [Header("Sonido")]
    public AudioClip sonidoLluvia;              // arrastra aqui tu audio de lluvia
    [Range(0f, 1f)] public float volumenSonido = 0.6f;
    public float fundido = 1.5f;                // segundos para subir o bajar el sonido

    private ParticleSystem particulas;
    private AudioSource fuenteSonido;
    private bool lloviendo;

    void Start()
    {
        CrearParticulas();

        fuenteSonido = gameObject.AddComponent<AudioSource>();
        fuenteSonido.playOnAwake = false;
        fuenteSonido.loop = true;               // el audio se repite mientras llueve
        fuenteSonido.spatialBlend = 0f;         // sonido 2D: se oye igual en todas partes

        if (empezarLloviendo) Alternar();
    }

    void Update()
    {
        if (Time.timeScale != 0f && Input.GetKeyDown(tecla)) Alternar();

        // El sonido entra y sale poco a poco
        float objetivo = lloviendo ? volumenSonido : 0f;
        fuenteSonido.volume = Mathf.MoveTowards(fuenteSonido.volume, objetivo,
                                                Time.deltaTime / Mathf.Max(fundido, 0.01f));
        if (!lloviendo && fuenteSonido.volume <= 0f && fuenteSonido.isPlaying) fuenteSonido.Stop();
    }

    // La zona de lluvia acompaña a la camara
    void LateUpdate()
    {
        SeguirCamara();
    }

    void Alternar()
    {
        lloviendo = !lloviendo;

        if (!lloviendo)
        {
            // Deja de crear gotas; las que van cayendo terminan su recorrido
            particulas.Stop(true, ParticleSystemStopBehavior.StopEmitting);
            return;
        }

        AplicarAjustes();
        SeguirCamara();
        particulas.Play();

        if (sonidoLluvia != null && !fuenteSonido.isPlaying)
        {
            fuenteSonido.clip = sonidoLluvia;
            fuenteSonido.volume = 0f;
            fuenteSonido.Play();
        }
    }

    void SeguirCamara()
    {
        Camera camara = Camera.main;
        Vector3 centro = camara != null ? camara.transform.position : transform.position;
        particulas.transform.position = centro + Vector3.up * altura;
    }

    void AplicarAjustes()
    {
        // Cada gota vive lo suficiente para llegar 10 m por debajo de la camara
        float duracion = (altura + 10f) / Mathf.Max(velocidad, 1f);

        var main = particulas.main;
        main.startColor = color;
        main.startSpeed = velocidad;
        main.startLifetime = duracion;
        main.maxParticles = Mathf.CeilToInt(intensidad * duracion) + 500;

        var emision = particulas.emission;
        emision.rateOverTime = intensidad;

        var forma = particulas.shape;
        forma.scale = new Vector3(area, area, 1f);
    }

    void CrearParticulas()
    {
        GameObject go = new GameObject("ParticulasLluvia");
        go.transform.rotation = Quaternion.Euler(90f, 0f, 0f);      // las gotas salen hacia abajo
        particulas = go.AddComponent<ParticleSystem>();
        particulas.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = particulas.main;
        main.playOnAwake = false;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.startSize = new ParticleSystem.MinMaxCurve(0.015f, 0.03f);

        var forma = particulas.shape;
        forma.shapeType = ParticleSystemShapeType.Box;

        // La gota desaparece al tocar un techo o el suelo (objetos con collider)
        var choque = particulas.collision;
        choque.enabled = true;
        choque.type = ParticleSystemCollisionType.World;
        choque.mode = ParticleSystemCollisionMode.Collision3D;
        choque.bounce = 0f;
        choque.lifetimeLoss = 1f;

        // Las gotas se estiran para verse como lineas de lluvia
        ParticleSystemRenderer dibujo = go.GetComponent<ParticleSystemRenderer>();
        dibujo.renderMode = ParticleSystemRenderMode.Stretch;
        dibujo.velocityScale = 0.03f;
        dibujo.lengthScale = 1f;

        // Sprites/Default funciona tanto en URP como en el render integrado
        Material material = new Material(Shader.Find("Sprites/Default"));
        material.mainTexture = CrearGota();
        dibujo.material = material;
    }

    // Imagen redonda de bordes suaves para cada gota
    Texture2D CrearGota()
    {
        const int lado = 32;
        Texture2D textura = new Texture2D(lado, lado, TextureFormat.RGBA32, false);
        textura.wrapMode = TextureWrapMode.Clamp;
        Vector2 centro = Vector2.one * (lado - 1) * 0.5f;

        for (int y = 0; y < lado; y++)
        {
            for (int x = 0; x < lado; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), centro) / (lado * 0.5f);
                textura.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01((1f - d) * 3f)));
            }
        }

        textura.Apply();
        return textura;
    }
}