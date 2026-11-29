using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

// Ventana de configuracion que se abre desde el menu de pausa.
// Tiene volumen, brillo, resolucion, pantalla completa, limite de FPS,
// contador de FPS, Restablecer y Volver.
// Los cambios se aplican al momento y se guardan con PlayerPrefs.
// La interfaz la crea el propio script; el boton "Configuracion" solo llama a Abrir().
public class MenuConfiguracion : MonoBehaviour
{
    // Claves de guardado
    private const string CVolumen = "cfg_volumen";
    private const string CBrillo = "cfg_brillo";
    private const string CAncho = "cfg_ancho";
    private const string CAlto = "cfg_alto";
    private const string CPantalla = "cfg_pantalla";
    private const string CLimite = "cfg_limite_fps";
    private const string CVerFps = "cfg_ver_fps";

    private const float BrilloMinimo = 0.5f;

    private readonly int[] limites = { 30, 60, 120, 144, -1 }; // -1 = sin limite
    private readonly List<Vector2Int> resoluciones = new List<Vector2Int>();
    private int indiceResolucion;

    private GameObject panel;
    private Slider sliderVolumen, sliderBrillo;
    private Toggle togglePantalla, toggleFps;
    private Text textoVolumen, textoBrillo, textoResolucion, textoLimite, textoFps;
    private Image sombra; // capa negra que simula el brillo
    private int cuadros;
    private float tiempoFps;

    private readonly Color dorado = new Color(1f, 0.82f, 0.4f);
    private readonly Color gris = new Color(0.25f, 0.22f, 0.2f);

    void Start()
    {
        Inicializar();
    }

    void Inicializar()
    {
        if (panel != null) return;

        CrearInterfaz();
        CargarAjustes();
    }

    // Lo llama el boton Configuracion
    public void Abrir()
    {
        Inicializar();
        sliderVolumen.SetValueWithoutNotify(AudioListener.volume);
        sliderBrillo.SetValueWithoutNotify(1f - sombra.color.a);
        togglePantalla.SetIsOnWithoutNotify(Screen.fullScreen);
        toggleFps.SetIsOnWithoutNotify(textoFps.gameObject.activeSelf);
        SeleccionarResolucion(Screen.width, Screen.height);
        Refrescar();
        panel.SetActive(true);
    }

    public void Cerrar()
    {
        if (panel != null) panel.SetActive(false);
        PlayerPrefs.Save();
    }

    void Update()
    {
        // Si se sale de la pausa (por ejemplo con Esc), la ventana se cierra sola
        if (panel != null && panel.activeSelf && Time.timeScale != 0f)
            Cerrar();

        if (textoFps != null && textoFps.gameObject.activeSelf)
            ContarFps();
    }

    // ---------- Ajustes ----------

    void CargarAjustes()
    {
        AudioListener.volume = PlayerPrefs.GetFloat(CVolumen, AudioListener.volume);
        PonerBrillo(PlayerPrefs.GetFloat(CBrillo, 1f));

        if (PlayerPrefs.HasKey(CLimite))
            PonerLimite(PlayerPrefs.GetInt(CLimite));

        textoFps.gameObject.SetActive(PlayerPrefs.GetInt(CVerFps, 0) == 1);

        if (PlayerPrefs.HasKey(CAncho) || PlayerPrefs.HasKey(CPantalla))
            Screen.SetResolution(PlayerPrefs.GetInt(CAncho, Screen.width),
                                 PlayerPrefs.GetInt(CAlto, Screen.height),
                                 PlayerPrefs.GetInt(CPantalla, Screen.fullScreen ? 1 : 0) == 1);
    }

    void CambiarVolumen(float v)
    {
        AudioListener.volume = v;
        PlayerPrefs.SetFloat(CVolumen, v);
        Refrescar();
    }

    void CambiarBrillo(float v)
    {
        PonerBrillo(v);
        PlayerPrefs.SetFloat(CBrillo, v);
        Refrescar();
    }

    void PonerBrillo(float v)
    {
        sombra.color = new Color(0f, 0f, 0f, 1f - Mathf.Clamp(v, BrilloMinimo, 1f));
    }

    void CambiarResolucion(int paso)
    {
        indiceResolucion = Girar(indiceResolucion + paso, resoluciones.Count);
        Vector2Int r = resoluciones[indiceResolucion];
        Screen.SetResolution(r.x, r.y, togglePantalla.isOn);
        PlayerPrefs.SetInt(CAncho, r.x);
        PlayerPrefs.SetInt(CAlto, r.y);
        Refrescar();
    }

    void CambiarPantalla(bool completa)
    {
        Screen.fullScreen = completa;
        PlayerPrefs.SetInt(CPantalla, completa ? 1 : 0);
    }

    void CambiarLimite(int paso)
    {
        int i = System.Array.IndexOf(limites, Application.targetFrameRate);
        if (i < 0) i = limites.Length - 1;
        i = Girar(i + paso, limites.Length);
        PonerLimite(limites[i]);
        PlayerPrefs.SetInt(CLimite, limites[i]);
        Refrescar();
    }

    void PonerLimite(int limite)
    {
        QualitySettings.vSyncCount = 0; // con VSync activado Unity ignora el limite
        Application.targetFrameRate = limite;
    }

    void CambiarVerFps(bool ver)
    {
        textoFps.text = "";
        textoFps.gameObject.SetActive(ver);
        cuadros = 0;
        tiempoFps = 0f;
        PlayerPrefs.SetInt(CVerFps, ver ? 1 : 0);
    }

    void Restablecer()
    {
        // Solo borra las claves de este menu, no las partidas guardadas
        string[] claves = { CVolumen, CBrillo, CAncho, CAlto, CPantalla, CLimite, CVerFps };
        foreach (string clave in claves) PlayerPrefs.DeleteKey(clave);

        AudioListener.volume = 1f;
        PonerBrillo(1f);
        PonerLimite(-1);
        textoFps.gameObject.SetActive(false);
        int ancho = Display.main.systemWidth;
        int alto = Display.main.systemHeight;
        Screen.SetResolution(ancho, alto, true);

        sliderVolumen.SetValueWithoutNotify(1f);
        sliderBrillo.SetValueWithoutNotify(1f);
        togglePantalla.SetIsOnWithoutNotify(true);
        toggleFps.SetIsOnWithoutNotify(false);
        SeleccionarResolucion(ancho, alto);
        Refrescar();
        PlayerPrefs.Save();
    }

    void SeleccionarResolucion(int ancho, int alto)
    {
        // Screen.resolutions repite cada tamaño por cada frecuencia de refresco
        foreach (Resolution r in Screen.resolutions)
            AgregarResolucion(new Vector2Int(r.width, r.height));

        Vector2Int actual = new Vector2Int(ancho, alto);
        AgregarResolucion(actual);
        resoluciones.Sort((a, b) => a.x != b.x ? a.x.CompareTo(b.x) : a.y.CompareTo(b.y));
        indiceResolucion = resoluciones.IndexOf(actual);
    }

    void AgregarResolucion(Vector2Int r)
    {
        if (!resoluciones.Contains(r)) resoluciones.Add(r);
    }

    void Refrescar()
    {
        textoVolumen.text = Mathf.RoundToInt(sliderVolumen.value * 100f) + " %";
        textoBrillo.text = Mathf.RoundToInt(sliderBrillo.value * 100f) + " %";

        Vector2Int r = resoluciones[indiceResolucion];
        textoResolucion.text = r.x + " x " + r.y;
        int limite = Application.targetFrameRate;
        textoLimite.text = limite > 0 ? limite.ToString() : "Sin límite";
    }

    void ContarFps()
    {
        cuadros++;
        tiempoFps += Time.unscaledDeltaTime; // funciona tambien en pausa
        if (tiempoFps < 0.5f) return;

        textoFps.text = Mathf.RoundToInt(cuadros / tiempoFps) + " FPS";
        cuadros = 0;
        tiempoFps = 0f;
    }

    int Girar(int i, int total)
    {
        return (i % total + total) % total;
    }

    // ---------- Interfaz ----------

    void CrearInterfaz()
    {
        Font fuente = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        // Canvas propio, por encima del menu de pausa
        GameObject c = CrearCanvas("CanvasConfiguracion", 60);
        c.AddComponent<GraphicRaycaster>();

        // Canvas para el brillo y el contador de FPS (no bloquea los clics)
        GameObject cb = CrearCanvas("CanvasBrillo", 1000);
        GameObject gsombra = Crear("Sombra", cb.transform);
        Estirar(gsombra);
        sombra = gsombra.AddComponent<Image>();
        sombra.raycastTarget = false;

        textoFps = Texto(cb.transform, "", 28, Color.white, TextAnchor.UpperLeft, FontStyle.Bold,
              Vector2.zero, new Vector2(220f, 40f));
        RectTransform rf = textoFps.rectTransform;
        rf.anchorMin = rf.anchorMax = rf.pivot = new Vector2(0f, 1f);
        rf.anchoredPosition = new Vector2(20f, -20f);

        // Fondo oscuro que cubre toda la pantalla
        panel = Crear("Panel", c.transform);
        Estirar(panel);
        panel.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.75f);

        // Caja central
        GameObject caja = Crear("Caja", panel.transform);
        Colocar(caja, Vector2.zero, new Vector2(900f, 720f));
        caja.AddComponent<Image>().color = new Color(0.08f, 0.06f, 0.05f, 0.98f);
        Transform t = caja.transform;

        Texto(t, "CONFIGURACIÓN", 48, dorado, TextAnchor.MiddleCenter, FontStyle.Bold,
              new Vector2(0f, 295f), new Vector2(800f, 70f));

        sliderVolumen = Deslizador(t, "Volumen general", 190f, 0f, out textoVolumen, CambiarVolumen);
        sliderBrillo = Deslizador(t, "Brillo", 120f, BrilloMinimo, out textoBrillo, CambiarBrillo);
        textoResolucion = Selector(t, "Resolución", 50f, CambiarResolucion);
        togglePantalla = Casilla(t, "Pantalla completa", -20f, CambiarPantalla);
        textoLimite = Selector(t, "Límite de FPS", -90f, CambiarLimite);
        toggleFps = Casilla(t, "Mostrar FPS", -160f, CambiarVerFps);

        Boton(t, "RESTABLECER", new Vector2(-160f, -275f), new Vector2(280f, 64f), Restablecer);
        Boton(t, "VOLVER", new Vector2(160f, -275f), new Vector2(280f, 64f), Cerrar);

        // Los textos creados en tiempo de ejecucion no traen fuente
        foreach (Text texto in c.GetComponentsInChildren<Text>(true)) texto.font = fuente;
        textoFps.font = fuente;

        panel.SetActive(false);
    }

    GameObject CrearCanvas(string id, int orden)
    {
        GameObject c = new GameObject(id, typeof(Canvas), typeof(CanvasScaler));
        Canvas canvas = c.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = orden;
        CanvasScaler cs = c.GetComponent<CanvasScaler>();
        cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        cs.referenceResolution = new Vector2(1920f, 1080f);
        // Asegura que la ventana quepa entera en cualquier proporcion de pantalla
        cs.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        return c;
    }

    void Etiqueta(Transform padre, string nombre, float y)
    {
        Texto(padre, nombre, 30, Color.white, TextAnchor.MiddleLeft, FontStyle.Normal,
              new Vector2(-235f, y), new Vector2(350f, 50f));
    }

    Slider Deslizador(Transform padre, string nombre, float y, float minimo, out Text valor,
                      UnityAction<float> alCambiar)
    {
        Etiqueta(padre, nombre, y);
        valor = Texto(padre, "", 30, dorado, TextAnchor.MiddleRight, FontStyle.Bold,
              new Vector2(345f, y), new Vector2(120f, 50f));

        GameObject go = DefaultControls.CreateSlider(new DefaultControls.Resources());
        go.transform.SetParent(padre, false);
        Colocar(go, new Vector2(115f, y), new Vector2(320f, 30f));
        Colorear(go.transform.Find("Background"), gris);
        Colorear(go.transform.Find("Fill Area/Fill"), dorado);
        Colorear(go.transform.Find("Handle Slide Area/Handle"), Color.white);

        Slider s = go.GetComponent<Slider>();
        s.minValue = minimo;
        s.maxValue = 1f;
        s.onValueChanged.AddListener(alCambiar);
        return s;
    }

    Text Selector(Transform padre, string nombre, float y, System.Action<int> mover)
    {
        Etiqueta(padre, nombre, y);
        Flecha(padre, "<", new Vector2(-22f, y), () => mover(-1));
        Flecha(padre, ">", new Vector2(378f, y), () => mover(1));
        return Texto(padre, "", 30, dorado, TextAnchor.MiddleCenter, FontStyle.Bold,
              new Vector2(178f, y), new Vector2(330f, 50f));
    }

    void Flecha(Transform padre, string simbolo, Vector2 pos, UnityAction accion)
    {
        Button b = Boton(padre, simbolo, pos, new Vector2(52f, 48f), accion);
        Colorear(b.transform, gris);
        b.GetComponentInChildren<Text>().color = dorado;
    }

    Toggle Casilla(Transform padre, string nombre, float y, UnityAction<bool> alCambiar)
    {
        Etiqueta(padre, nombre, y);

        GameObject go = DefaultControls.CreateToggle(new DefaultControls.Resources());
        go.transform.SetParent(padre, false);
        Colocar(go, new Vector2(-28f, y), new Vector2(40f, 40f));
        Destroy(go.GetComponentInChildren<Text>().gameObject); // se usa la etiqueta de la fila

        Transform fondo = go.transform.Find("Background");
        Estirar(fondo.gameObject);
        Colorear(fondo, gris);
        Colorear(fondo.Find("Checkmark"), dorado);

        Toggle t = go.GetComponent<Toggle>();
        t.onValueChanged.AddListener(alCambiar);
        return t;
    }

    Button Boton(Transform padre, string rotulo, Vector2 pos, Vector2 tam, UnityAction accion)
    {
        GameObject go = DefaultControls.CreateButton(new DefaultControls.Resources());
        go.transform.SetParent(padre, false);
        Colocar(go, pos, tam);
        Text t = go.GetComponentInChildren<Text>();
        t.text = rotulo;
        t.fontSize = 28;
        Button b = go.GetComponent<Button>();
        b.onClick.AddListener(accion);
        return b;
    }

    GameObject Crear(string id, Transform padre)
    {
        GameObject go = new GameObject(id, typeof(RectTransform));
        go.transform.SetParent(padre, false);
        return go;
    }

    void Colocar(GameObject go, Vector2 pos, Vector2 tam)
    {
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = tam;
    }

    void Estirar(GameObject go)
    {
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
    }

    void Colorear(Transform t, Color color)
    {
        if (t == null) return;
        Image img = t.GetComponent<Image>();
        if (img != null) img.color = color;
    }

    Text Texto(Transform padre, string contenido, int tam, Color color, TextAnchor ancla, FontStyle estilo,
               Vector2 pos, Vector2 size)
    {
        GameObject go = Crear("Texto", padre);
        Colocar(go, pos, size);
        Text t = go.AddComponent<Text>();
        t.text = contenido;
        t.fontSize = tam;
        t.color = color;
        t.alignment = ancla;
        t.fontStyle = estilo;
        t.raycastTarget = false;
        return t;
    }
}