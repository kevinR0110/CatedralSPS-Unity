using System.Text;
using UnityEngine;
using UnityEngine.UI;

// Ramon Hernandez: un hombre desempleado, enojado con Dios, pero que en el fondo cree.
// La conversacion tiene 3 etapas. En cada una el jugador elige que decirle (teclas 1, 2, 3).
// Las respuestas empaticas suben su confianza; los sermones y la culpa la bajan.
// Segun el puntaje final, Ramon se abre, queda dudando o se va (y se puede volver a intentar).
// La interfaz la crea el propio script.
public class NPC2 : MonoBehaviour
{
    public string nombre = "Ramón Hernández";

    [Header("Final de la conversacion (puntos de confianza)")]
    public int umbralBueno = 4;                 // este puntaje o mas: Ramon vuelve a creer
    public int umbralMedio = 1;                 // este puntaje o mas: queda dudando

    [Header("Interaccion")]
    public Transform jugador;                   // objeto Jugador
    public float distancia = 4f;                // a que distancia se puede hablar (m)
    public KeyCode tecla = KeyCode.E;
    public float velocidadTexto = 45f;          // letras por segundo

    [Header("Sonido")]
    public AudioClip sonido;                    // opcional; vacio = tono corto generado
    [Range(0f, 1f)] public float volumenSonido = 0.6f;

    private AudioSource fuenteSonido;

    // Otros scripts pueden preguntar si ya lo convencieron
    public bool Convencido { get { return convencido; } }

    // ---------- Datos del dialogo ----------
    private class Eleccion
    {
        public string texto;
        public int puntos;
        public string[] reaccion;
        public Eleccion(string texto, int puntos, string[] reaccion)
        {
            this.texto = texto;
            this.puntos = puntos;
            this.reaccion = reaccion;
        }
    }

    private class Etapa
    {
        public string[] lineas;
        public string pregunta;
        public Eleccion[] opciones;
        public Etapa(string[] lineas, string pregunta, Eleccion[] opciones)
        {
            this.lineas = lineas;
            this.pregunta = pregunta;
            this.opciones = opciones;
        }
    }

    private Etapa[] etapas;
    private string[] lineasReintento, finalBueno, finalMedio, finalMalo, lineasConvencido;

    private static string[] L(params string[] s) { return s; }

    void ConstruirDialogo()
    {
        etapas = new[]
        {
            // ETAPA 1: el primer encuentro
            new Etapa(
                L("(Un hombre está sentado con los brazos cruzados y la mirada dura.)",
                  "¿Y usted qué quiere? Si viene a invitarme a misa, pierde su tiempo.",
                  "Esa iglesia no es para gente como yo. Y Dios... Dios se olvidó de nosotros hace rato."),
                "¿Qué le dices?",
                new[]
                {
                    new Eleccion("No vengo a sermonearlo. Solo lo vi cansado y quise saludarlo.", 2,
                        L("(Ramón levanta una ceja, sorprendido.)",
                          "Vaya... eso sí es raro. Casi nadie se detiene a preguntar cómo está uno.")),
                    new Eleccion("Dios lo ama, don Ramón. Solo necesita tener fe.", -1,
                        L("(Ramón suelta una risa amarga.)",
                          "Eso lo dicen siempre los que tienen la mesa llena. Ya me sé ese cuento.")),
                    new Eleccion("¿Por qué dice que Dios se olvidó de ustedes?", 1,
                        L("(Ramón guarda silencio un momento.)",
                          "Porque cuando uno más lo necesita, nadie contesta. Ni arriba ni abajo."))
                }),

            // ETAPA 2: sus problemas
            new Etapa(
                L("Me llamo Ramón. Ramón Hernández.",
                  "Hace ocho meses me quedé sin trabajo. Años en la misma bodega y un día, así nomás, me dijeron que ya no hacía falta.",
                  "Desde entonces no hay con qué pagar el cuarto. Mis hijos se acuestan con un tazón de atol, y a veces ni eso.",
                  "Mi esposa no dice nada, pero la veo llorar cuando cree que no la escucho."),
                "¿Qué le dices?",
                new[]
                {
                    new Eleccion("Lamento mucho lo que está viviendo. Debe pesar cargar con todo eso.", 2,
                        L("(A Ramón se le quiebra un poco la voz.)",
                          "Pesa... usted no se imagina cuánto. Pero gracias por no decirme que todo va a estar bien.")),
                    new Eleccion("Todo pasa por algo. Dios sabe lo que hace.", -1,
                        L("(Ramón aprieta los puños.)",
                          "¿Que Dios sabe lo que hace? ¿Y qué tiene que ver eso con el hambre de mis hijos? Mejor no me diga esas cosas.")),
                    new Eleccion("¿Ha pedido ayuda? Lo acompaño a preguntarle al padre qué apoyo hay para su familia.", 2,
                        L("(Ramón baja la mirada.)",
                          "Nunca he ido a pedir. El orgullo, supongo... Pero no sé qué otra cosa puedo hacer."))
                }),

            // ETAPA 3: el fondo de su corazon
            new Etapa(
                L("Y no crea que no recé. Lo hice, y bastante, al principio.",
                  "Pero nada cambió. Entonces uno se pregunta: si Dios de verdad existe y me quiere... ¿por qué me deja así?",
                  "A veces pienso que es mejor no creer en nada. Duele menos."),
                "¿Qué le dices?",
                new[]
                {
                    new Eleccion("No tengo todas las respuestas, don Ramón. Pero creo que Dios no lo ha abandonado: a veces cuida por medio de otras personas, y hoy yo estoy aquí escuchándolo.", 2,
                        L("(Ramón lo mira con los ojos vidriosos.)",
                          "Escuchándome... Hace meses que nadie se sienta a escucharme.")),
                    new Eleccion("Quizás no ha rezado con suficiente fe.", -2,
                        L("(Ramón se pone de pie de golpe.)",
                          "¿Que no recé suficiente? Después de todo lo que le pedí... Mejor me callo.")),
                    new Eleccion("Hasta Jesús, en la cruz, gritó que se sentía abandonado. Enojarse con Dios no es dejar de creer.", 2,
                        L("(Ramón guarda silencio un largo rato.)",
                          "¿Eso es cierto? ... Nadie me lo había dicho así. Yo pensaba que enojarme con Dios era pecado."))
                })
        };

        lineasReintento = L("(Ramón te ve volver y frunce el ceño.)",
                            "¿Usted otra vez? Bueno... siéntese, pues. Pero sin sermones.");

        finalBueno = L("(Ramón respira hondo y se limpia los ojos con la manga.)",
                       "Mire, le voy a ser sincero: en el fondo nunca dejé de creer. Es que tenía el corazón cerrado como un puño.",
                       "Quizás Dios no me ha dejado solo. Quizás mandó a alguien a sentarse a mi lado hoy.",
                       "Voy a hablar con el padre. Por mis hijos y por mí. Gracias... de verdad.",
                       "(Por primera vez, Ramón sonríe.)");

        finalMedio = L("(Ramón suspira.)",
                       "No le voy a mentir, todavía me cuesta. Pero me dejó pensando.",
                       "Venga otro día... tal vez hablemos de nuevo.",
                       "(Ramón todavía no está convencido. Quizás puedas hablar con él otra vez.)");

        finalMalo = L("(Ramón se levanta y se aleja unos pasos.)",
                      "Mejor me voy. Estoy cansado de que me digan qué debo sentir.",
                      "(Quizás podrías intentarlo de nuevo, escuchándolo más.)");

        lineasConvencido = L("(Ramón te saluda con un gesto.)",
                             "Ya hablé con el padre. Todavía falta camino, pero ya no me siento tan solo. Gracias por escucharme.");
    }

    // ---------- Estado ----------
    private enum Estado { Cerrado, Hablando, Menu }
    private Estado estado = Estado.Cerrado;

    private GameObject aviso, panel;
    private RectTransform rectPanel;
    private Text textoNombre, textoLinea, textoAyuda;

    private string[] cola;                      // lineas que se estan diciendo
    private int indice;
    private System.Action alTerminar;           // que hacer al acabar las lineas
    private string lineaActual = "";
    private float tecleo;
    private int visibles;

    private int etapa;
    private int confianza;
    private int intentos = 0;
    private bool convencido = false;

    void Start()
    {
        fuenteSonido = gameObject.AddComponent<AudioSource>();
        fuenteSonido.playOnAwake = false;
        fuenteSonido.spatialBlend = 0f;         // sonido 2D: se oye igual desde cualquier lado
        if (sonido == null) sonido = CrearSonido();

        ConstruirDialogo();

        Font fuente = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        // Canvas propio para este dialogo
        GameObject c = new GameObject("CanvasDialogoRamon", typeof(Canvas), typeof(CanvasScaler));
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
        if (jugador == null || etapas == null || Time.timeScale == 0f) return;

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
        if (indice < cola.Length)
        {
            MostrarLinea();
        }
        else
        {
            System.Action accion = alTerminar;          // se copia porque la accion puede cambiar alTerminar
            alTerminar = null;
            if (accion != null) accion(); else Cerrar();
        }
    }

    void ActualizarMenu()
    {
        int n = etapas[etapa].opciones.Length;
        for (int i = 0; i < n && i < 9; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i) || Input.GetKeyDown(KeyCode.Keypad1 + i))
            {
                Elegir(i);
                break;
            }
        }
    }

    // ---------- Flujo de la conversacion ----------
    void Abrir()
    {
        textoNombre.text = nombre;
        panel.SetActive(true);
        aviso.SetActive(false);

        if (convencido)
        {
            Hablar(lineasConvencido, Cerrar);
            return;
        }

        confianza = 0;
        etapa = 0;
        if (intentos == 0) IniciarEtapa(0);
        else Hablar(lineasReintento, MostrarMenu);      // al volver, entra directo a las opciones
        intentos++;
    }

    void IniciarEtapa(int i)
    {
        etapa = i;
        Hablar(etapas[i].lineas, MostrarMenu);
    }

    void Elegir(int k)
    {
        Eleccion e = etapas[etapa].opciones[k];
        confianza += e.puntos;
        Hablar(e.reaccion, SiguienteEtapa);
    }

    void SiguienteEtapa()
    {
        if (etapa + 1 < etapas.Length) IniciarEtapa(etapa + 1);
        else Terminar();
    }

    void Terminar()
    {
        if (confianza >= umbralBueno)
        {
            convencido = true;
            Hablar(finalBueno, Cerrar);
        }
        else if (confianza >= umbralMedio)
        {
            Hablar(finalMedio, Cerrar);
        }
        else
        {
            Hablar(finalMalo, Cerrar);
        }
    }

    // Empieza a decir una serie de lineas y, al terminar, ejecuta la accion
    void Hablar(string[] lineas, System.Action accion)
    {
        if (lineas == null || lineas.Length == 0)
        {
            if (accion != null) accion(); else Cerrar();
            return;
        }

        cola = lineas;
        indice = 0;
        alTerminar = accion;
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

        Etapa et = etapas[etapa];
        StringBuilder sb = new StringBuilder(et.pregunta);
        for (int i = 0; i < et.opciones.Length; i++)
            sb.Append("\n").Append(i + 1).Append(".  ").Append(et.opciones[i].texto);

        textoLinea.text = sb.ToString();
        textoAyuda.text = "Presiona el número de tu elección";
    }

    void Cerrar()
    {
        estado = Estado.Cerrado;
        panel.SetActive(false);
    }

    // El cuadro crece cuando muestra las opciones, porque tienen mas texto
    void PonerTamano(bool menu)
    {
        rectPanel.anchorMax = new Vector2(0.9f, menu ? 0.5f : 0.28f);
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