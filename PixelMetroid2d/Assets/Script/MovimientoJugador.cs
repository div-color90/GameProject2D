using System;
using UnityEngine;
using UnityEngine.InputSystem; ////inputActionReference
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

//unity le añade automáticamente un Rigibody2D

[RequireComponent (typeof(Rigidbody2D))]
public class MovimientoJugador : MonoBehaviour // permite usar el script como componente y que Unity llame a Awake, update...
{
    //Header pone un titulo en el inspector para ordenar los campos y public hace que la variable se vea y se edite en el Inspector.
    [Header("Movimiento")]
    public float velocity;

    //Con el serializeField hubiera desaparecido porque hemos cambiado de public a private. Quiero que acceda desde el inspector. 
    //Con serializefield le decimos a Unity aunque sea privada muestrala. Otros scripts no pueden tocarla pero si en el editor. 
    //InputactionRefrence es para mapas de accion. Hace referencia a una accion concreta como Jugador/mover

    [SerializeField] private InputActionReference accionMover;

    [Header("Salto")]
    [SerializeField] private InputActionReference accionSaltar;
    //LayerMask es un selector de capas. Sirve para decirle al raycast que solo considere como suelos los objetos de esta capa.
    [SerializeField] private LayerMask capaSuelo;
public float fuerzaImpulso = 5f; //fuerza aplicada al saltar
    [SerializeField] private Transform spawnPoint;
    [Header("Agacharse")]
    [SerializeField] private InputActionReference accionAgacharse;
    [SerializeField, Range(0.3f, 0.9f)] private float alturaAgachado = 0.5f;
    [SerializeField, Range(0.1f, 1f)] private float velocidadAgachado = 0.5f;

    private CapsuleCollider2D capsula;
    private Vector2 tamanoOriginal;
    private Vector2 offsetOriginal;
    private bool agachado;

    [Header("Puntuación")]
    [SerializeField] private int puntuacion;

    [Header("Vida")]
    [SerializeField] private int vidas = 3;
    public int Vidas => vidas; //Propiedad de solo lectura para acceder a las vidas del jugador desde otros scripts
    bool vulnerable = true;

    [Header("Color")]
    private Color colorOriginal;
    [SerializeField, Min(0.01f)] private float segundosInvulnerable = 1f;

    [Header("Tiempo")]
    private float tiempoInicio;
    private float tiempoReal;
    [SerializeField] private int tiempoLimiteNivel = 100; // Tiempo límite en segundos
    [SerializeField] private float tiempoEmpleado;

    [Header("Canvas")]
    [SerializeField] private Canvas canvasInterfaz;
    private ControlHUD hud;


    private Rigidbody2D fisica;
    private SpriteRenderer renderizador;
    private Animator animador;
    private Vector2 entradaX;
    private bool saltoPendiente;

    private bool estaTocandoSuelo;
    private float longitudRayCast = 1.7f;

    private float umbralCarrera = 0.1f;

    private ControlDatosJuegos controlDatosJuego;

    [Header("Audio")]

    [SerializeField] private AudioClip saltoSonido;
    [SerializeField] private AudioClip vidasSonido;

    private AudioSource efectoSonido;
 

    //se va a ejecutar aunque el script no esté activo.Los métodos Awake se ejecutan antes que el Start. 
    //Se ejecuta una vez al cargarse el objeto/script. Sirve para inicializar componentes
    //Se ejcuta aunque el componenete esté desactivado y siempre que el GameObject esté activado.
    private void Awake()
    {
        fisica = GetComponent<Rigidbody2D>();
        renderizador = GetComponent<SpriteRenderer>();
        animador = GetComponent<Animator>();
        efectoSonido = GetComponent<AudioSource>();

        capsula = GetComponent<CapsuleCollider2D>();
        if (capsula != null)
        {
            tamanoOriginal = capsula.size;
            offsetOriginal = capsula.offset;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    // Se ejecuta antes del primer Update una sola vez y solo si el script está activado y el GameObject también. Inicializa cosas que dependan de otros objetos.
    void Start()
    {
        if (renderizador != null)
        {
            colorOriginal = renderizador.color; // Guardar el color original del sprite al inicio
        }

        tiempoInicio = Time.time;

        controlDatosJuego = ControlDatosJuegos.Instancia;
        if(controlDatosJuego == null)
        {
            Debug.LogError("Añade Datos Juego al nivel");

        }
        else
        
            controlDatosJuego.ReiniciarPartida();

        InicializaHud();
        foreach (GameObject g in GameObject.FindGameObjectsWithTag("PowerUp"))
            Debug.Log("PowerUp: " + g.name + " en " + g.transform.position, g);
    }

    // Update is called once per frame. aqui leeo el valor y en el fixedupdate aplico la física
    //Se ejecuta cada frame, muchas veces, el intervalo es variable. Se usa para leer input, logica y temporizadores, mover cosas sin física, animaciones...
    // usamos Time.deltaTime si necesitamos el tiempo transcurrido.
    // Si el juego vz a 60 FPS e llama 60fps.
    void Update()
    {
        entradaX = accionMover.action.ReadValue<Vector2>();

        // RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, longitudRayCast, capaSuelo);
        //estaTocandoSuelo = hit.collider != null;

        /*Color colorRayo = estaTocandoSuelo ? Color.green : Color.red;

        Debug.DrawRay(transform.position, Vector2.down * longitudRayCast, colorRayo);

        if (accionSaltar.action.WasPressedThisFrame() && estaTocandoSuelo)
        {
            saltoPendiente = true;
        }
        */

        comprobarFinJuegoTiempo();
        SaltoJugador();
        GestionarAgacharse();
        AnimarJugador();
        
    }

    private void SaltoJugador()
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, longitudRayCast, capaSuelo);

        estaTocandoSuelo = hit.collider != null;

        Color colorRayo = estaTocandoSuelo ? Color.green : Color.red;
        Debug.DrawRay(transform.position, Vector2.down * longitudRayCast, colorRayo);

        if (accionSaltar.action.WasPressedThisFrame() && estaTocandoSuelo)
        {
            saltoPendiente = true;
        }
    }
    private void GestionarAgacharse()
    {
        if (capsula == null || accionAgacharse == null || accionAgacharse.action == null) return;

        bool quiere = accionAgacharse.action.IsPressed() && estaTocandoSuelo;

        if (quiere && !agachado)
            Agachar();
        else if (!quiere && agachado && HayEspacioParaLevantarse())
            Levantar();
    }

    private void Agachar()
    {
        agachado = true;
        float alturaNueva = tamanoOriginal.y * alturaAgachado;
        float suelo = offsetOriginal.y - tamanoOriginal.y / 2f;
        capsula.size = new Vector2(tamanoOriginal.x, alturaNueva);
        capsula.offset = new Vector2(offsetOriginal.x, suelo + alturaNueva / 2f);
    }

    private void Levantar()
    {
        agachado = false;
        capsula.size = tamanoOriginal;
        capsula.offset = offsetOriginal;
    }

    private bool HayEspacioParaLevantarse()
    {
        Bounds b = capsula.bounds;
        float extra = (tamanoOriginal.y - capsula.size.y) * Mathf.Abs(transform.lossyScale.y);
        Vector2 centro = new Vector2(b.center.x, b.max.y + extra / 2f);
        Vector2 tam = new Vector2(b.size.x * 0.9f, extra);
        return Physics2D.OverlapBox(centro, tam, 0f, capaSuelo) == null;
    }
    private void comprobarFinJuegoTiempo()
    {

        tiempoReal = Time.time - tiempoInicio; // Calcular el tiempo transcurrido desde el inicio del nivel
        tiempoEmpleado = Mathf.FloorToInt(tiempoReal); // Convertir el tiempo transcurrido a un valor entero
        int segundosRestantes = Mathf.CeilToInt(tiempoLimiteNivel - tiempoReal);
        hud.SetTiempo(segundosRestantes);
        hud.SetPowerUps(GameObject.FindGameObjectsWithTag("PowerUp").Length);
        if (tiempoEmpleado >= tiempoLimiteNivel)
        {
            FinJuego();
        }
    }


    private void InicializaHud()
    {
        if (canvasInterfaz != null)
        {
            hud = canvasInterfaz.GetComponent<ControlHUD>();
        }
        else
            Debug.LogError("Asigna el objeto con el componente ControlHUD al atributo Canvas del Jugador.");

        if (hud != null)
        {
            hud.SetVidas(vidas);
            hud.SetTiempo(tiempoLimiteNivel); // pasarme esta parte del codigo
            hud.SetPowerUps(GameObject.FindGameObjectsWithTag("PowerUp").Length);
        }
        else
            Debug.LogError("Asigna el objeto con el componente ControlHUD al atributo Canvas del Jugador.");
    }
  
    private void AnimarJugador()
    {
        if (animador == null)
            return;
        if (agachado)
        {
            animador.Play("JugadorAgachado");
            return;
        }
        if (!estaTocandoSuelo)
        {
            animador.Play("JugadorSaltando");
        }
        else if (Mathf.Abs(fisica.linearVelocity.x) > umbralCarrera)
        {
            animador.Play("JugadorCorriendo");
        }
        else
            animador.Play("JugadorParado");
    }

    //se ejecute cada vez que yo active el juego 
    //se ejecute cada vez que el script o su objeto pasa de desactivado a activado. es decir cada vez que este componente se activa.
    private void OnEnable()
    {
        if ((accionMover == null) || accionMover.action == null)
        {
            Debug.Log("Asigna Mapa de acción Jugador/Mover en Acción Mover");
            enabled = false;
            return;
        }
        accionMover.action.Enable();


        // estamos habilitando
        if ((accionSaltar == null) || accionSaltar.action == null)
        {
            Debug.Log("Asigna Mapa de acción Jugador/Saltar en Acción Saltar");
            enabled = false;
            return;
        }
        accionSaltar.action.Enable();

        if (accionAgacharse != null && accionAgacharse.action != null)
            accionAgacharse.action.Enable();


    }

    private void OnDisable()//deshabilita las acciones al desactivar el script. Así no quedan esuchando entrada cuando y ano deberían.
    {
        if (accionMover != null && accionMover.action != null)
        {
            accionMover.action.Disable();
        }


        if (accionSaltar != null && accionSaltar.action != null)
        {
            accionSaltar.action.Disable();
        }

        if (accionAgacharse != null && accionAgacharse.action != null)
            accionAgacharse.action.Disable();
    }

    //Se ejecuta a intervalos fijos de tiempo, muchas veces. Se usa para aplicar física, fuerza, velocidad del rigibody.
    //es el sitio para todo lo que toque rigidbody: addforce, linearVelocity..
    // si necesitamos tiempo usamos Time.fixedDeltaTime.
    private void FixedUpdate()
    {
        /* fisica.linearVelocity = new Vector2(entradaX.x * velocity, fisica.linearVelocity.y);

        if (saltoPendiente)
        {
            fisica.AddForce(Vector2.up * fuerzaImpulso, ForceMode2D.Impulse);
        }
        saltoPendiente = false;*/

        MoverJugador();

        OrientarSprite();
    }

    private void OrientarSprite()
    {
        if (renderizador == null)
            return;

        if(fisica.linearVelocity.x > 0)
        {
            // La X está desactivada es decir el jugador está mirando hacia la derecha. Solo volteamos la imagen.
            renderizador.flipX = false;

        }else if(fisica.linearVelocity.x < 0)
        {  // La X está activa el jugador está mirando hacia la izquierda. Solo volteamos la imagen.
            renderizador.flipX = true;
        }

    }
    private void MoverJugador()
    {
        float factor = agachado ? velocidadAgachado : 1f;
        fisica.linearVelocity = new Vector2(entradaX.x * velocity * factor, fisica.linearVelocity.y);

        if (saltoPendiente && estaTocandoSuelo)
        {
            fisica.AddForce(Vector2.up * fuerzaImpulso, ForceMode2D.Impulse);

            if (saltoSonido != null)
                efectoSonido.PlayOneShot(saltoSonido);
        }
        saltoPendiente = false;
    }

    public void ReaparecerJugador()
    {
        if (spawnPoint == null)
        {
            Debug.Log("Asigna un Spawn Point al objeto jugador", this);
            enabled = false;
            return;
        }
      

        fisica.position = (Vector2)spawnPoint.position;
        fisica.linearVelocity = Vector2.zero;
    }
    public void CambiarSpawn(Transform nuevo)
    {
        spawnPoint = nuevo;
    }
    public void Rebotar(float fuerza)
    {
        fisica.linearVelocity = new Vector2(fisica.linearVelocity.x, 0f);
        fisica.AddForce(Vector2.up * fuerza, ForceMode2D.Impulse);
    }

    public void IncrementarPuntos(int cantidad)
    {
        // Lógica para incrementar los puntos del jugador
        {
            if (cantidad <= 0) return;
            puntuacion += cantidad;
            hud.SetPowerUps(GameObject.FindGameObjectsWithTag("PowerUp").Length);
        }
    }
  public void QuitarVida()

    { 
      
        if (!vulnerable) return;
        vulnerable = false;
        vidas--;

        if (vidasSonido != null)
            efectoSonido.PlayOneShot(vidasSonido);


        hud.SetVidas(vidas);
        ReaparecerJugador();      

        if (renderizador!= null)
        {
            renderizador.color = Color.blue;
        }
        if(vidas <= 0)
        {
            FinJuego();
            return;
        }
        Invoke(nameof(HacerVulnerable), segundosInvulnerable);
    }
    private void HacerVulnerable()
    {
        vulnerable = true; // El jugador vuelve a ser vulnerable
        if (renderizador != null)
        {
            renderizador.color = colorOriginal; // Restaura el color original del sprite
        }
    }
    public void FinJuego()
    {
        //Debug.Log("Juego finalizado");
        //gameObject.SetActive(false);
        if (controlDatosJuego == null)
        {
            Debug.LogError("Falta el objeto Control Datos Juego para poder guar el resultado de la práctica", this);
            return;
        }

        controlDatosJuego.GuardarResultado(false, 0);
        SceneManager.LoadScene("FinNivel");

    }

    public void Victoria()
    {
        puntuacion = (int)(vidas * 100 + Mathf.Max(0, tiempoLimiteNivel - tiempoEmpleado));

        saltoPendiente = false;
        fisica.linearVelocity = Vector2.zero;

        controlDatosJuego.GuardarResultado(true, puntuacion);
        SceneManager.LoadScene("FinNivel");
    }

    //Ciclo de vida en Unity: Awake, OnEnable, Start, FixedUpdate / Update y OnDisable
}
