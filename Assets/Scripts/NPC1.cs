using System.Text;
using UnityEngine;
using UnityEngine.UI;

// Una opcion del menu de preguntas: lo que dice el jugador y lo que responde el personaje.
[System.Serializable]
public class OpcionDialogo
{
    public string texto;
    [TextArea(2, 5)] public string[] respuesta;
}

// Personaje con el que se puede hablar. Cerca de el aparece "Presiona E para hablar".
// E abre el dialogo: saluda y muestra un menu de preguntas (teclas 1, 2, 3...).
// Al terminar cada respuesta vuelve al menu; la ultima opcion cierra la conversacion.
// La interfaz la crea el propio script.
public class NPC1 : MonoBehaviour
{
    public string nombre = "Sacerdote";

    [Header("Dialogo")]
    [TextArea(2, 5)]
    public string[] saludo =
    {
        "La paz sea contigo, hijo mío. Bienvenido a la casa del Señor.",
        "Aquí puedes detenerte, respirar y encontrar un momento de calma."
    };

    public string pregunta = "¿En qué puedo acompañarte?";

    public OpcionDialogo[] opciones =
    {
        new OpcionDialogo
        {
            texto = "Padre, ¿me puede dar su bendición?",
            respuesta = new[]
            {
                "Con mucho gusto. Cierra los ojos un momento y respira hondo.",
                "Que el Señor te bendiga y te guarde, que haga brillar su rostro sobre ti y te conceda la paz.",
                "Ve en paz."
            }
        },
        new OpcionDialogo
        {
            texto = "¿Cómo puedo orar si no sé qué decir?",
            respuesta = new[]
            {
                "No hacen falta palabras perfectas. Orar es hablar con Dios con sencillez, como se habla con un buen amigo.",
                "Puedes empezar con un Padre Nuestro, o simplemente guardar silencio y dejar que Él te escuche."
            }
        },
        new OpcionDialogo
        {
            texto = "Me siento preocupado, ¿qué me aconseja?",
            respuesta = new[]
            {
                "Jesús invitó a los cansados y agobiados a acercarse a Él, y les prometió descanso.",
                "Entrega tus cargas en la oración, y no te olvides de buscar el apoyo de tu familia y de tu comunidad. No estás solo."
            }
        },
        new OpcionDialogo
        {
            texto = "Quiero rezar por mi familia.",
            respuesta = new[]
            {
                "Pongámoslos juntos en manos de Dios.",
                "Señor, cuida a esta familia, llena su hogar de paz y manténla unida en el amor. Amén."
            }
        },
        new OpcionDialogo
        {
            texto = "¿Qué es lo más importante en la fe?",
            respuesta = new[]
            {
                "El amor. Amar a Dios y al prójimo es el centro del Evangelio.",
                "La fe no se queda dentro del templo: se vive en las obras de cada día."
            }
        }
    };

    public string textoDespedida = "Hasta luego, padre";
    [TextArea(2, 5)]
    public string[] despedida =
    {
        "Ve en paz, y que el Señor te acompañe en tu camino."
    };

    [Header("Interaccion")]
    public Transform jugador;                   // objeto Jugador
    public float distancia = 4f;                // a que distancia se puede hablar (m)
    public KeyCode tecla = KeyCode.E;
    public float velocidadTexto = 45f;          // letras por segundo

    [Header("Sonido")]
    public AudioClip sonido;                    // opcional; vacio = tono corto generado
    [Range(0f, 1f)] public float volumenSonido = 0.6f;

    private AudioSource fuenteSonido;

    private enum Estado { Cerrado, Hablando, Menu }
    private Estado estado = Estado.Cerrado;

    private GameObject aviso, panel;
    private RectTransform rectPanel;
    private Text textoNombre, textoLinea, textoAyuda;

    private string[] cola;                      // lineas que se estan diciendo
    private int indice;
    private bool volverAlMenu;
    private string lineaActual = "";
    private float tecleo;
    private int visibles;

    void Start()
    {
        fuenteSonido = gameObject.AddComponent<AudioSource>();
        fuenteSonido.playOnAwake = false;
        fuenteSonido.spatialBlend = 0f;         // sonido 2D: se oye igual desde cualquier lado
        if (sonido == null) sonido = CrearSonido();

        Font fuente = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        // Canvas propio para este dialogo
        GameObject c = new GameObject("CanvasDialogo", typeof(Canvas), typeof(CanvasScaler));
        Canvas canvas = c.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 50;
        CanvasScaler cs = c.GetComponent<CanvasScaler>();
        cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        cs.referenceResolution = new Vector2(1920f, 1080f);

        // Aviso "Presiona E para hablar"
        Text tAviso = CrearTexto(c.transform, "Aviso", "Presiona " + tecla + " para hablar", 34,
            Color.white, TextAnchor.MiddleCenter, FontStyle.Bold,
            new Vector2(0.3f, 0.12f), new Vector2(0.7f, 0.2f), Vector2.zero, Vector2.zero, fuente);
        tAviso.gameObject.AddComponent<Shadow>();
        aviso = tAviso.gameObject;
        aviso.SetActive(false);

        // Cuadro de dialogo
        panel = new GameObject("PanelDialogo", typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(c.transform, false);
        rectPanel = panel.GetComponent<RectTransform>();
        rectPanel.anchorMin = new Vector2(0.1f, 0.04f);
        rectPanel.anchorMax = new Vector2(0.9f, 0.28f);
        rectPanel.offsetMin = rectPanel.offsetMax = Vector2.zero;
        Image fondo = panel.GetComponent<Image>();
        fondo.color = new Color(0.05f, 0.04f, 0.03f, 0.88f);
        fondo.raycastTarget = false;

        textoNombre = CrearTexto(panel.transform, "Nombre", nombre, 40,
            new Color(1f, 0.82f, 0.4f), TextAnchor.MiddleLeft, FontStyle.Bold,
            new Vector2(0f, 0.8f), new Vector2(1f, 1f), new Vector2(40f, 0f), new Vector2(-40f, -8f), fuente);

        textoLinea = CrearTexto(panel.transform, "Linea", "", 32,
            Color.white, TextAnchor.UpperLeft, FontStyle.Normal,
            new Vector2(0f, 0.14f), new Vector2(1f, 0.8f), new Vector2(40f, 0f), new Vector2(-40f, 0f), fuente);

        textoAyuda = CrearTexto(panel.transform, "Ayuda", "", 24,
            new Color(0.8f, 0.8f, 0.8f), TextAnchor.LowerRight, FontStyle.Italic,
            new Vector2(0f, 0f), new Vector2(1f, 0.14f), new Vector2(40f, 6f), new Vector2(-40f, 0f), fuente);

        panel.SetActive(false);
    }

    void Update()
    {
        if (jugador == null || Time.timeScale == 0f) return;

        // Cerca = jugador activo (primera persona) y dentro de la distancia, sin contar la altura
        Vector3 d = jugador.position - transform.position;
        d.y = 0f;
        bool cerca = jugador.gameObject.activeInHierarchy && d.magnitude <= distancia;

        // Suena cada vez que se presiona E cerca del personaje
        if (cerca && Input.GetKeyDown(tecla)) fuenteSonido.PlayOneShot(sonido, volumenSonido);

        if (estado == Estado.Cerrado)
        {
            aviso.SetActive(cerca);
            if (cerca && Input.GetKeyDown(tecla)) Abrir();
            return;
        }

        if (!cerca) { Cerrar(); return; }

        if (estado == Estado.Hablando) ActualizarHabla();
        else ActualizarMenu();
    }

    void ActualizarHabla()
    {
        // Efecto de letras apareciendo
        if (visibles < lineaActual.Length)
        {
            tecleo += Time.deltaTime * velocidadTexto;
            visibles = Mathf.Min(lineaActual.Length, Mathf.FloorToInt(tecleo));
            textoLinea.text = lineaActual.Substring(0, visibles);
        }

        if (!Input.GetKeyDown(tecla)) return;

        if (visibles < lineaActual.Length)              // si aun escribe, completa la linea
        {
            visibles = lineaActual.Length;
            textoLinea.text = lineaActual;
            return;
        }

        indice++;
        if (indice < cola.Length) MostrarLinea();
        else if (volverAlMenu) MostrarMenu();
        else Cerrar();
    }

    void ActualizarMenu()
    {
        int total = opciones.Length + 1;                // las opciones + "Hasta luego"
        for (int i = 0; i < total && i < 9; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i) || Input.GetKeyDown(KeyCode.Keypad1 + i))
            {
                Elegir(i);
                break;
            }
        }
    }

    void Elegir(int i)
    {
        if (i >= opciones.Length) Hablar(despedida, false);     // ultima opcion: despedida y cierra
        else Hablar(opciones[i].respuesta, true);
    }

    void Abrir()
    {
        textoNombre.text = nombre;
        panel.SetActive(true);
        aviso.SetActive(false);
        Hablar(saludo, true);
    }

    // Empieza a decir una serie de lineas; al terminar vuelve al menu o cierra
    void Hablar(string[] lineas, bool volver)
    {
        if (lineas == null || lineas.Length == 0)
        {
            if (volver) MostrarMenu(); else Cerrar();
            return;
        }

        cola = lineas;
        indice = 0;
        volverAlMenu = volver;
        estado = Estado.Hablando;
        PonerTamano(false);
        textoAyuda.text = tecla + "  continuar";
        MostrarLinea();
    }

    void MostrarLinea()
    {
        lineaActual = cola[indice];
        tecleo = 0f;
        visibles = 0;
        textoLinea.text = "";
    }

    void MostrarMenu()
    {
        estado = Estado.Menu;
        PonerTamano(true);

        StringBuilder sb = new StringBuilder(pregunta);
        for (int i = 0; i < opciones.Length; i++)
            sb.Append("\n").Append(i + 1).Append(".  ").Append(opciones[i].texto);
        sb.Append("\n").Append(opciones.Length + 1).Append(".  ").Append(textoDespedida);

        textoLinea.text = sb.ToString();
        textoAyuda.text = "Presiona el número de tu elección";
    }

    void Cerrar()
    {
        estado = Estado.Cerrado;
        panel.SetActive(false);
    }

    // El cuadro crece cuando muestra el menu, porque tiene mas lineas
    void PonerTamano(bool menu)
    {
        rectPanel.anchorMax = new Vector2(0.9f, menu ? 0.46f : 0.28f);
    }

    // Tono corto y suave, para no depender de un archivo de audio
    AudioClip CrearSonido()
    {
        const int frecuencia = 44100;           // muestras por segundo
        float[] datos = new float[frecuencia * 12 / 100];   // 0.12 segundos

        for (int i = 0; i < datos.Length; i++)
        {
            float t = (float)i / frecuencia;
            float entrada = Mathf.Min(1f, t / 0.005f);      // evita un chasquido al empezar
            float caida = Mathf.Exp(-t * 35f);
            datos[i] = Mathf.Sin(2f * Mathf.PI * 880f * t) * entrada * caida * 0.5f;
        }

        AudioClip clip = AudioClip.Create("SonidoTecla", datos.Length, 1, frecuencia, false);
        clip.SetData(datos, 0);
        return clip;
    }

    Text CrearTexto(Transform padre, string id, string contenido, int tam, Color color,
                    TextAnchor ancla, FontStyle estilo, Vector2 aMin, Vector2 aMax,
                    Vector2 oMin, Vector2 oMax, Font fuente)
    {
        GameObject go = new GameObject(id, typeof(RectTransform), typeof(Text));
        go.transform.SetParent(padre, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = aMin;
        rt.anchorMax = aMax;
        rt.offsetMin = oMin;
        rt.offsetMax = oMax;

        Text t = go.GetComponent<Text>();
        t.font = fuente;
        t.text = contenido;
        t.fontSize = tam;
        t.color = color;
        t.alignment = ancla;
        t.fontStyle = estilo;
        t.horizontalOverflow = HorizontalWrapMode.Wrap;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        t.raycastTarget = false;
        return t;
    }
}