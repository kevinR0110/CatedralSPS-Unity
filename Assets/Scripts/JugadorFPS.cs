using UnityEngine;

// Camara en primera persona: caminar con WASD, mirar con el mouse, correr con Shift y sonido de pasos por superficie.
[RequireComponent(typeof(CharacterController))]
public class JugadorFPS : MonoBehaviour
{
    public Transform camara;                 // la camara hija del jugador
    public float velocidadCaminar = 3.5f;    // metros por segundo
    public float velocidadCorrer = 7f;
    public float sensibilidadMouse = 2f;
    public float gravedad = -20f;
    public float alturaSalto = 1.2f;         // metros

    [Header("Sonidos de Pasos")]
    public AudioSource audioSource;
    public AudioClip walk1;                  // Sonido para Calle, Linea_Central, etc.
    public AudioClip walk2;                  // Sonido para Suelo_General, Atrio y Parque
    public float intervaloPasos = 0.5f;      // Tiempo entre cada paso
    private float temporizadorPasos;

    private CharacterController controlador;
    private float rotacionVertical = 0f;     // angulo de arriba/abajo de la camara
    private float velocidadVertical = 0f;    // para la caida por gravedad

    void Start()
    {
        controlador = GetComponent<CharacterController>();
    }

    void Update()
    {
        // Solo mira alrededor cuando el cursor esta bloqueado
        if (Cursor.lockState == CursorLockMode.Locked) Mirar();
        Mover();
        GestionarPasos();
    }

    void Mirar()
    {
        float mouseX = Input.GetAxis("Mouse X") * sensibilidadMouse;
        float mouseY = Input.GetAxis("Mouse Y") * sensibilidadMouse;

        // Giro izquierda/derecha: gira todo el cuerpo
        transform.Rotate(Vector3.up * mouseX);

        // Giro arriba/abajo: solo la camara, limitado para no dar la vuelta
        rotacionVertical -= mouseY;
        rotacionVertical = Mathf.Clamp(rotacionVertical, -80f, 80f);
        camara.localRotation = Quaternion.Euler(rotacionVertical, 0f, 0f);
    }

    void Mover()
    {
        float horizontal = Input.GetAxis("Horizontal");   // A y D
        float vertical = Input.GetAxis("Vertical");       // W y S

        float velocidad = Input.GetKey(KeyCode.LeftShift) ? velocidadCorrer : velocidadCaminar;

        // Direccion relativa a hacia donde mira el jugador
        Vector3 direccion = transform.right * horizontal + transform.forward * vertical;
        if (direccion.magnitude > 1f) direccion.Normalize();

        // Gravedad
        if (controlador.isGrounded && velocidadVertical < 0f) velocidadVertical = -2f;
        if (controlador.isGrounded && Input.GetButtonDown("Jump")) velocidadVertical = Mathf.Sqrt(alturaSalto * -2f * gravedad);
        velocidadVertical += gravedad * Time.deltaTime;

        Vector3 movimiento = direccion * velocidad + Vector3.up * velocidadVertical;
        controlador.Move(movimiento * Time.deltaTime);
    }

    void GestionarPasos()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        // Si se está moviendo (teclas presionadas) y está tocando el suelo
        if ((horizontal != 0 || vertical != 0) && controlador.isGrounded && audioSource != null)
        {
            temporizadorPasos += Time.deltaTime;

            // Ajustar la velocidad del sonido si va corriendo
            float intervaloActual = Input.GetKey(KeyCode.LeftShift) ? intervaloPasos / 1.5f : intervaloPasos;

            if (temporizadorPasos >= intervaloActual)
            {
                AudioClip clipActual = walk1; // Por defecto usa walk1 (para calle y línea central)

                // Lanzar un rayo hacia abajo para detectar el piso exacto
                RaycastHit hit;
                if (Physics.Raycast(transform.position, Vector3.down, out hit, 2.5f))
                {
                    string nombreSuelo = hit.collider.gameObject.name;

                    // Si pisas Suelo_General, Atrio o Parque, cambia a walk2 individualmente
                    if (nombreSuelo.Contains("Suelo_General") || nombreSuelo.Contains("Atrio") || nombreSuelo.Contains("Parque"))
                    {
                        clipActual = walk2;
                    }
                }

                audioSource.PlayOneShot(clipActual);
                temporizadorPasos = 0f;
            }
        }
        else
        {
            temporizadorPasos = intervaloPasos; // Reinicia el contador al detenerse
        }
    }
}