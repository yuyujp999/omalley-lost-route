using Input = EntradaTeclado;
using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BoxCollider2D))]
public partial class PlayerController : MonoBehaviour
{
    // =========================================================
    // ISLA (selector por Player)
    // =========================================================
    // Cada Player lleva su propio valor en el Inspector.
    // Isla 1 se queda en "Tropical" (valor por defecto), asi que
    // su comportamiento NO cambia. En la escena IslaPirata, pon
    // este campo en "Pirata".
    // Todo lo que sea solo de la isla 2 va dentro de
    // AplicarAjustesIslaPirata() o de un if (EsIslaPirata).

    public enum IslaActual
    {
        Tropical,
        Pirata
    }

    [Header("Isla")]
    [SerializeField] private IslaActual isla = IslaActual.Tropical;

    public bool EsIslaTropical => isla == IslaActual.Tropical;
    public bool EsIslaPirata => isla == IslaActual.Pirata;

    // =========================================================
    // MOVIMIENTO
    // =========================================================

    [Header("Movimiento")]
    public float runSpeed = 5f;
    public float jumpForce = 9f;

    [Header("Audio de salto")]
    [SerializeField] private AudioClip sonidoSalto;
    [SerializeField, Range(0f, 1f), InspectorName("Volumen Salto")]
    private float volumenSalto = 0.75f;
    private AudioSource audioSalto;

    [Header("Audio de espada")]
    [SerializeField] private AudioClip sonidoEspada;
    [SerializeField, Range(0f, 1f)] private float volumenEspada = 0.18f;
    private AudioSource audioEspada;

    [Header("Audio de pasos")]
    [SerializeField] private AudioClip sonidoPasos;
    [SerializeField, Range(0f, 1f)] private float volumenPasos = 0.95f;
    private AudioSource audioPasos;
    private Vector2 posicionAnteriorPasos;
    private Vector2 posicionAnteriorEscaleraPasos;
    private float ultimoTiempoFisicoPasos = -1f;
    private bool desplazandosePasos;
    private float siguientePaso;
    private bool movimientoSolicitadoPasos;
    private int frameSaltoAudio = -1;

    // Los clips de pasos son golpes individuales (~0.22 s), no ciclos.
    // Una sola fuente y una cadencia limitada evitan voces superpuestas.
    void ActualizarAudioPasos()
    {
        Vector2 posicion = rb.position;
        // La escalera mueve el Transform en Update, incluso sin tick fisico.
        Vector2 posicionEscalera = transform.position;
        Vector2 desplazamientoEscalera = posicionEscalera - posicionAnteriorEscaleraPasos;
        posicionAnteriorEscaleraPasos = posicionEscalera;
        // Mantener la muestra entre ticks fisicos: renderizar a mas FPS no
        // debe cortar el audio en frames sin un nuevo paso de fisica.
        if (ultimoTiempoFisicoPasos != Time.fixedTime)
        {
            desplazandosePasos = Mathf.Abs(posicion.x - posicionAnteriorPasos.x) > 0.0001f;
            posicionAnteriorPasos = posicion;
            ultimoTiempoFisicoPasos = Time.fixedTime;
        }
        if (audioPasos == null) return;

        bool bloqueado = Time.timeScale == 0f || NavegacionMandoUI.BloqueaJuego ||
            Time.frameCount <= NavegacionMandoUI.UltimoFrameUI + 1 || isDead ||
            terminandoEscalera || frameSaltoAudio == Time.frameCount;
        float velocidadVerticalSuelo = SobreCircular ? soporteCircular.VelocidadSoporteCircular.y : 0f;
        bool escalando = !bloqueado && subiendoEscalera &&
            desplazamientoEscalera.sqrMagnitude > 0.00000001f;
        bool caminando = !bloqueado && !subiendoEscalera && movimientoSolicitadoPasos && isGrounded &&
            Mathf.Abs(rb.linearVelocity.y - velocidadVerticalSuelo) < 0.5f &&
            Mathf.Abs(velocidadHorizontalRelativa) > 0.1f &&
            desplazandosePasos &&
            !(shieldActive && shieldAttacking) && !(isCrouching && !moverseAgachado);

        if (!caminando && !escalando)
        {
            siguientePaso = 0f;
            // En escalera detenida o fuera del suelo, silenciar inmediatamente.
            audioPasos.volume = bloqueado || subiendoEscalera || !isGrounded ||
                Mathf.Abs(rb.linearVelocity.y - velocidadVerticalSuelo) >= 0.5f
                ? 0f : Mathf.MoveTowards(audioPasos.volume, 0f, Time.unscaledDeltaTime * volumenPasos / 0.025f);
            if (audioPasos.volume <= 0f) audioPasos.Stop();
            return;
        }

        audioPasos.volume = Mathf.MoveTowards(audioPasos.volume, volumenPasos,
            Time.deltaTime * volumenPasos / 0.015f);
        siguientePaso -= Time.deltaTime;
        if (siguientePaso <= 0f && !audioPasos.isPlaying)
        {
            audioPasos.Play();
            float velocidadPasos = escalando
                ? desplazamientoEscalera.magnitude / Mathf.Max(Time.deltaTime, 0.0001f)
                : Mathf.Abs(velocidadHorizontalRelativa);
            float proporcionVelocidad = Mathf.Clamp(velocidadPasos /
                Mathf.Max(0.01f, runSpeed), 0.4f, 1f);
            siguientePaso = Mathf.Max(sonidoPasos.length, 0.34f / proporcionVelocidad);
        }
    }

    // =========================================================
    // SUELO
    // =========================================================

    [Header("Suelo")]
    public LayerMask groundLayer;

    // Ya no se usa para detectar el suelo (ahora son rayos desde
    // los pies), pero se conserva para no perder la referencia.
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;

    [Header("Suelo (esquinas)")]
    [Tooltip("Distancia bajo los pies en la que se considera suelo.")]
    public float distanciaSuelo = 0.12f;

    [Tooltip("Si solo la punta de los pies toca una esquina, desliza al jugador hacia afuera.")]
    public bool deslizarDeEsquinas = true;

    [Tooltip("Velocidad con la que se desliza al salir de una esquina.")]
    public float velocidadDeslizEsquina = 3f;

    // =========================================================
    // LÍMITE
    // =========================================================

    [Header("Límite del escenario")]
    public float minX = -31.5f;

    private CameraFollow camaraLimite;
    private float bordeCamara;
    private Collider2D[] collidersLimite;

    // Incluye offsets, escala invertida y cambios de tamano al agacharse.
    // Los triggers de ataques/deteccion no forman parte del cuerpo fisico.
    public float BordeIzquierdo
    {
        get
        {
            float borde = float.PositiveInfinity;
            if (collidersLimite != null)
                foreach (Collider2D cuerpo in collidersLimite)
                    if (cuerpo != null && cuerpo.enabled && !cuerpo.isTrigger &&
                        cuerpo.gameObject.activeInHierarchy && cuerpo.attachedRigidbody == rb)
                        borde = Mathf.Min(borde, (cuerpo == col ? LimitesExteriores(col) : cuerpo.bounds).min.x);

            return float.IsPositiveInfinity(borde) ? transform.position.x : borde;
        }
    }

    public void AplicarLimiteCamara(CameraFollow origen, float borde)
    {
        camaraLimite = origen;
        bordeCamara = borde;
        RespetarLimiteIzquierdo(false);
    }

    void RespetarLimiteIzquierdo(bool anticiparPaso)
    {
        if (rb == null || isDead || subiendoEscalera)
            return;

        // Conservar minX como limite del pivote del escenario existente.
        float distancia = rb.position.x - minX;
        if (camaraLimite != null && camaraLimite.isActiveAndEnabled &&
            camaraLimite.target != null &&
            camaraLimite.target.GetComponentInParent<PlayerController>() == this)
        {
            // Los bounds pueden corresponder a la pose interpolada de dibujo.
            // Resolver el limite usando la posicion real de fisica.
            float bordeFisico = BordeIzquierdo + rb.position.x - transform.position.x;
            distancia = Mathf.Min(distancia, bordeFisico - bordeCamara);
        }

        // Respaldo para desplazamientos externos (plataformas/contactos).
        // El movimiento normal llega al borde limitando velocidad, sin
        // teletransportar al jugador en cada Update.
        if (distancia < 0f)
        {
            Vector2 posicion = rb.position;
            posicion.x -= distancia;
            rb.position = posicion;
            distancia = 0f;
        }

        Vector2 velocidad = rb.linearVelocity;
        float minimaVelocidad = anticiparPaso
            ? -distancia / Time.fixedDeltaTime
            : (distancia <= 0f ? 0f : float.NegativeInfinity);
        if (velocidad.x < minimaVelocidad)
        {
            velocidad.x = minimaVelocidad;
            rb.linearVelocity = velocidad;
        }
    }

    // =========================================================
    // AGACHARSE
    // =========================================================

    [Header("Agacharse")]
    public float crouchColliderHeight = 0.5f;

    [Tooltip("Tiempo mínimo (segundos) agachado al soltar la tecla. 0 = se levanta apenas sueltas.")]
    public float tiempoMinimoAgachado = 0f;

    [Tooltip("Nombre EXACTO del estado de agacharse en el Animator. Mientras mantengas el botón, la animación se queda en la pose agachada.")]
    public string nombreEstadoAgachado = "Omalley_Abajo";

    [Tooltip("Si está desactivado, el jugador no se desplaza mientras mantiene agachado (se queda en la pose). Actívalo si quieres poder arrastrarte agachado.")]
    public bool moverseAgachado = false;

    [Tooltip("Número de cuadro (empezando en 0) donde se queda congelada la animación mientras mantienes el botón. Si tu animación tiene cuadros 0-4 y el 4 es el de levantarse, usa 3.")]
    public int cuadroPoseAgachado = 3;

    // Punto de la animación (0 a 1) donde se congela la pose.
    // Se calcula solo con la duración real del clip.
    private float normalizadoPoseAgachado = -1f;

    private bool yaEntroEnAgachado = false;
    private bool avisoEstadoAgachadoMostrado = false;

    // Si el nombre del campo no existe en el Animator, se detecta
    // solo el estado que entra al agacharse y se usa ese.
    private int hashAgachadoDetectado = 0;
    private int ultimoHashDiagnosticoAgachado = 0;

    private float normalColliderHeight;
    private float normalColliderWidth;
    private float radioCollider;
    private const float RadioMinimoCollider = 0.025f;
    private Vector2 normalColliderOffset;
    private bool isCrouching = false;
    private float tiempoInicioAgachado = 0f;

    // =========================================================
    // MACHETE
    // =========================================================

    [Header("Machete")]
    public Transform attackPoint;
    public float attackRange = 0.6f;
    public LayerMask enemyLayer;
    public float attackCooldown = 0.4f;

    private float nextAttackTime = 0f;

    // =========================================================
    // DAÑO
    // =========================================================

    [Header("Daño")]
    public float invulnerabilityTime = 1f;

    private bool isInvulnerable = false;

    // =========================================================
    // PISAR ENEMIGOS
    // =========================================================

    [Header("Pisar enemigos")]
    [Tooltip("Si el jugador cae encima de un enemigo, rebota UNA vez y lo atraviesa.")]
    public bool rebotarSobreEnemigos = true;

    [Tooltip("Fuerza del rebote hacia arriba al pisar un enemigo.")]
    public float fuerzaReboteEnemigo = 3f;

    [Tooltip("Si está activo, caer encima de un enemigo NO quita vida.")]
    public bool pisarEnemigoNoHaceDano = true;

    [Tooltip("Tiempo mínimo (segundos) que se ignora la colisión con el enemigo pisado. Después se reactiva cuando el jugador ya no esté encima.")]
    public float tiempoMinimoIgnorarEnemigo = 0.4f;

    private float proximoReboteEnemigo = 0f;

    // =========================================================
    // VIDAS
    // =========================================================

    [Header("Sistema de vidas")]
    public SistemaVidas sistemaVidas;

    // =========================================================
    // MUERTE
    // =========================================================

    [Header("Animación de muerte")]
    public string nombreAnimacionMuerte = "Muerte";

    public float tiempoMuerteAntesDeGameOver = 1.2f;

    [Header("Muerte por agua")]
    public string nombreEstadoAhogado = "Omalley_Ahogado";

    // Tiempo que se ve la animación de ahogarse antes del Game Over / Reintentar
    public float tiempoAhogadoAntesDeGameOver = 2f;

    private bool muerteEnAgua = false;

    // =========================================================
    // MUERTE EN EL AIRE (CAER A LA PLATAFORMA)
    // =========================================================

    [Header("Muerte en el aire")]
    [Tooltip("Si muere en el aire, cae hasta la plataforma en vez de quedarse flotando.")]
    public bool caerAlMorirEnAire = true;

    [Tooltip("Tiempo máximo (segundos) de caída antes de congelarlo por seguridad.")]
    public float tiempoMaximoCaidaMuerte = 3f;

    private bool cayendoPorMuerte = false;
    private float inicioCaidaMuerte = 0f;

    // =========================================================
    // COMPONENTES
    // =========================================================

    private Rigidbody2D rb;
    private BoxCollider2D col;
    private Animator anim;

    // =========================================================
    // ESTADOS
    // =========================================================

    private bool isGrounded = false;
    private bool isDead = false;

    private PlataformaMovil soporteCircular;
    private float velocidadHorizontalRelativa;
    private RigidbodyInterpolation2D interpolacionAntesDelSoporte;
    private bool interpolacionCircularActiva;

    private bool SobreCircular => soporteCircular != null && soporteCircular.EsSoporteCircular;

    void CambiarSoporteCircular(PlataformaMovil siguiente)
    {
        if (!interpolacionCircularActiva && siguiente != null)
        {
            interpolacionAntesDelSoporte = rb.interpolation;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            interpolacionCircularActiva = true;
        }
        else if (interpolacionCircularActiva && siguiente == null && rb != null)
        {
            rb.interpolation = interpolacionAntesDelSoporte;
            interpolacionCircularActiva = false;
        }
        soporteCircular = siguiente;
    }

    void OnDisable()
    {
        if (audioPasos != null) audioPasos.Stop();
        siguientePaso = 0f;
        desplazandosePasos = false;
        EventoDiagnosticoEscalera("PLAYER_DESACTIVADO", true);
        CerrarDiagnosticoEscalera();
        CambiarSoporteCircular(null);
    }

    public void TransportarEnCircular(PlataformaMovil plataforma, Vector2 velocidadSoporte)
    {
        if (!SobreCircular || soporteCircular != plataforma || !isActiveAndEnabled ||
            isDead || subiendoEscalera || rb.bodyType != RigidbodyType2D.Dynamic)
            return;

        // Asignar, no sumar al resultado del paso anterior. La gravedad y el
        // contacto resuelven el apoyo vertical sin teletransportar al jugador.
        float relativaX = shieldActive && shieldAttacking ? 0f : velocidadHorizontalRelativa;
        rb.linearVelocity = new Vector2(relativaX + velocidadSoporte.x, velocidadSoporte.y);
        RespetarLimiteIzquierdo(true);
    }

    // =========================================================
    // FÍSICA (FRICCIÓN Y ESQUINAS)
    // =========================================================

    private PhysicsMaterial2D materialOriginal;
    private PhysicsMaterial2D materialSinFriccion;
    private bool usandoMaterialSinFriccion = false;

    // 0 = no hay esquina, 1 = deslizar a la derecha,
    // -1 = deslizar a la izquierda.
    private int esquinaDireccion = 0;

    private readonly RaycastHit2D[] bufferRayos =
        new RaycastHit2D[8];

    private static readonly float[] fraccionesRayos =
        new float[] { -1f, -0.5f, 0f, 0.5f, 1f };

    private readonly bool[] golpeRayos = new bool[5];

    // =========================================================
    // ESCUDO
    // =========================================================

    [Header("Escudo")]
    public float shieldDuration = 8f;

    private bool shieldActive = false;
    private bool shieldAttacking = false;

    private Coroutine shieldCoroutine = null;

    // Estados EXACTOS del Animator
    private const string ESCUDO_ESPERA =
        "Base Layer.Omalley_EsperaEscudo";

    private const string ESCUDO_CORRER =
        "Base Layer.Omalley_CorrerEscudo";

    private const string ESCUDO_SALTAR =
        "Base Layer.Omalley_SaltarEscudo";

    private const string ESCUDO_ATAQUE =
        "Base Layer.Omalley_AtaqueEscudo";

    // Estados NORMALES
    private const string NORMAL_ESPERA =
        "Base Layer.Omalley_Espera";

    private const string NORMAL_CORRER =
        "Base Layer.Omalley_Correr";

    private const string NORMAL_SALTAR =
        "Base Layer.Omalley_Saltar";

    private int ultimoEstadoEscudo = -1;

    // Tiempo máximo de seguridad para el ataque con escudo
    private const float TIEMPO_MAXIMO_ATAQUE_ESCUDO = 1.5f;

    private float shieldAttackStartTime = 0f;

    // Familias de estados del Animator (se llenan en Awake).
    // Normales de locomoción: Espera, Correr, Saltar, Atacar.
    // Escudo: EsperaEscudo, CorrerEscudo, SaltarEscudo, AtaqueEscudo.
    // Abajo, Subiendo y Muerte no tienen versión con escudo,
    // por eso no se tocan.
    private int[] hashesNormalesLocomocion;

    private int[] hashesEscudo;

    // =========================================================
    // ESCALERA
    // =========================================================

    [Header("Escalera")]
    [Tooltip("Nombre EXACTO del estado de subir escalera en el Animator.")]
    public string nombreEstadoEscalera = "Omalley_Subiendo";

    private bool subiendoEscalera = false;

    private Transform destinoEscalera;

    private float velocidadEscalera;

    private bool colliderDesactivadoEscalera = false;

    private RigidbodyType2D tipoOriginalRigidbody;

    private float gravedadOriginal;

    private bool terminandoEscalera = false;

    private DetectorEscalera detectorActual;

    private bool enParteSuperiorEscalera = false;

    private RigidbodyConstraints2D restriccionesOriginales;

    private int hashCortoEstadoEscalera;
    private int hashCompletoEstadoEscalera;
    private bool avisoEstadoEscaleraMostrado = false;

    private AnimationClip clipEscaleraSincronizado;
    private Vector3 posicionVisualEscaleraAnterior;
    private float recorridoVisualEscalera;
    private float distanciaInicialEscalera;
    private bool salidaVisualEscalera;
    private float tiempoSalidaEscalera;
    private int frameFinSalidaEscalera = -1;
    private float tramoVisualSalidaEscalera;

    // Nombre real del bool de escalera en el Animator
    // (se detecta automáticamente en Awake).
    private string nombreParametroSubiendo = null;

    // =========================================================
    // AWAKE
    // =========================================================

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        // Fuente exclusiva: no modifica ni interrumpe otros efectos del jugador.
        if (sonidoSalto != null)
        {
            audioSalto = gameObject.AddComponent<AudioSource>();
            audioSalto.playOnAwake = false;
            audioSalto.loop = false;
            audioSalto.spatialBlend = 0f;
            audioSalto.volume = 1f;
            audioSalto.pitch = 1f;
            audioSalto.dopplerLevel = 0f;
        }

        if (sonidoEspada != null)
        {
            sonidoEspada.LoadAudioData();
            audioEspada = gameObject.AddComponent<AudioSource>();
            audioEspada.playOnAwake = false;
            audioEspada.loop = false;
            audioEspada.spatialBlend = 0f;
            audioEspada.dopplerLevel = 0f;
            audioEspada.volume = volumenEspada;
            audioEspada.clip = sonidoEspada;
        }

        posicionAnteriorPasos = rb.position;
        posicionAnteriorEscaleraPasos = transform.position;
        if (sonidoPasos != null)
        {
            sonidoPasos.LoadAudioData();
            audioPasos = gameObject.AddComponent<AudioSource>();
            audioPasos.playOnAwake = false;
            audioPasos.loop = false;
            audioPasos.spatialBlend = 0f;
            audioPasos.dopplerLevel = 0f;
            audioPasos.volume = 0f;
            audioPasos.clip = sonidoPasos;
        }

        col = GetComponent<BoxCollider2D>();
        collidersLimite = GetComponentsInChildren<Collider2D>(true);

        anim = GetComponent<Animator>();

        if (anim == null)
        {
            anim = GetComponentInChildren<Animator>();
        }

        // Las dimensiones logicas conservan el contorno exterior original.
        // El radio fisico evita contactos laterales espurios en uniones de suelo.
        Vector3 escalaCollider = transform.lossyScale;
        normalColliderWidth = col.size.x + 2f * col.edgeRadius / Mathf.Abs(escalaCollider.x);
        normalColliderHeight = col.size.y + 2f * col.edgeRadius / Mathf.Abs(escalaCollider.y);
        radioCollider = Mathf.Max(col.edgeRadius, RadioMinimoCollider);
        AplicarAlturaCollider(normalColliderHeight);

        normalColliderOffset = col.offset;

        // Evita que el jugador se atore al caer rápido contra
        // esquinas y que gire sobre ellas.
        rb.collisionDetectionMode =
            CollisionDetectionMode2D.Continuous;

        rb.freezeRotation = true;

        // Material sin fricción para usarlo mientras está en el
        // aire (así no se pega a paredes ni esquinas).
        materialOriginal = col.sharedMaterial;

        materialSinFriccion =
            new PhysicsMaterial2D("Player_SinFriccion");

        materialSinFriccion.friction = 0f;
        materialSinFriccion.bounciness = 0f;

        gravedadOriginal = rb.gravityScale;

        tipoOriginalRigidbody = rb.bodyType;

        restriccionesOriginales = rb.constraints;

        hashesNormalesLocomocion = new int[]
        {
            Animator.StringToHash("Omalley_Espera"),
            Animator.StringToHash("Omalley_Correr"),
            Animator.StringToHash("Omalley_Saltar"),
            Animator.StringToHash("Omalley_Atacar")
        };

        hashesEscudo = new int[]
        {
            Animator.StringToHash("Omalley_EsperaEscudo"),
            Animator.StringToHash("Omalley_CorrerEscudo"),
            Animator.StringToHash("Omalley_SaltarEscudo"),
            Animator.StringToHash("Omalley_AtaqueEscudo")
        };

        hashCortoEstadoEscalera =
            Animator.StringToHash(nombreEstadoEscalera);

        hashCompletoEstadoEscalera =
            Animator.StringToHash(
                "Base Layer." + nombreEstadoEscalera
            );

        if (sistemaVidas == null)
        {
            sistemaVidas =
                FindFirstObjectByType<SistemaVidas>();
        }

        BuscarParametroEscalera();

        if (anim == null)
        {
            Debug.LogError(
                "❌ PlayerController NO encontró Animator."
            );
        }
        else
        {
            Debug.Log(
                "🟢 Animator encontrado: " +
                anim.gameObject.name
            );
        }

        // Ajustes que dependen de la isla (ver selector arriba).
        if (EsIslaPirata)
        {
            AplicarAjustesIslaPirata();
        }
        else
        {
            AplicarAjustesIslaTropical();
        }
    }

    // =========================================================
    // AJUSTES POR ISLA
    // =========================================================

    // Solo se ejecuta si el Player esta en "Pirata".
    // Pon aqui lo que quieras cambiar SOLO en la isla 2.
    void AplicarAjustesIslaPirata()
    {
        // (vacio por ahora)
    }

    // Solo se ejecuta si el Player esta en "Tropical" (isla 1).
    // Dejalo vacio para no alterar la isla 1.
    void AplicarAjustesIslaTropical()
    {
        // (vacio a proposito)
    }

    // =========================================================
    // START
    // =========================================================

    void Start()
    {
        if (sistemaVidas == null)
        {
            sistemaVidas =
                FindFirstObjectByType<SistemaVidas>();
        }
    }

    // =========================================================
    // ALTURA ESCALERA
    // =========================================================

    public float ObtenerAlturaSalidaEscalera()
    {
        if (col == null)
        {
            return 0.5f;
        }

        return normalColliderHeight / 2f;
    }

    // =========================================================
    // POSICIÓN FINAL ESCALERA
    // =========================================================

    public Vector3 ObtenerPosicionFinalEscalera(
        Transform finEscalera
    )
    {
        if (finEscalera == null)
        {
            return transform.position;
        }

        Vector3 posicionFinal =
            finEscalera.position;

        posicionFinal.y +=
            ObtenerAlturaSalidaEscalera();

        posicionFinal.z =
            transform.position.z;

        return posicionFinal;
    }

    // =========================================================
    // PARÁMETRO ESCALERA
    // =========================================================
    // Busca el bool de escalera: "SubiendoEscalera", "Subiendo"
    // o cualquier bool que contenga la palabra "subiendo".

    void BuscarParametroEscalera()
    {
        nombreParametroSubiendo = null;

        if (anim == null)
        {
            return;
        }

        string coincidenciaParcial = null;

        foreach (
            AnimatorControllerParameter parametro
            in anim.parameters
        )
        {
            if (
                parametro.type !=
                AnimatorControllerParameterType.Bool
            )
            {
                continue;
            }

            if (parametro.name == "SubiendoEscalera")
            {
                nombreParametroSubiendo = parametro.name;
                break;
            }

            if (parametro.name == "Subiendo")
            {
                nombreParametroSubiendo = parametro.name;
                continue;
            }

            if (
                coincidenciaParcial == null &&
                parametro.name
                    .ToLower()
                    .Contains("subiendo")
            )
            {
                coincidenciaParcial = parametro.name;
            }
        }

        if (
            nombreParametroSubiendo == null &&
            coincidenciaParcial != null
        )
        {
            nombreParametroSubiendo = coincidenciaParcial;
        }

        if (nombreParametroSubiendo != null)
        {
            Debug.Log(
                "🟢 Bool de escalera encontrado: " +
                nombreParametroSubiendo
            );
        }
        else
        {
            Debug.LogWarning(
                "⚠️ No se encontró ningún bool de escalera " +
                "(que contenga 'Subiendo') en el Animator."
            );
        }
    }

    void SetSubiendo(bool valor)
    {
        if (anim == null)
        {
            return;
        }

        if (string.IsNullOrEmpty(nombreParametroSubiendo))
        {
            return;
        }

        anim.SetBool(
            nombreParametroSubiendo,
            valor
        );
    }

    // =========================================================
    // FORZAR ANIMACIÓN DE ESCALERA
    // =========================================================
    // Cuando el jugador llega corriendo, el Animator está en
    // Correr, que no tiene transición hacia Subiendo (solo
    // Espera la tiene). Aquí se fuerza el estado directamente.

    void ForzarAnimacionEscalera()
    {
        if (anim == null || isDead)
        {
            return;
        }

        if (!anim.HasState(0, hashCompletoEstadoEscalera))
        {
            if (!avisoEstadoEscaleraMostrado)
            {
                avisoEstadoEscaleraMostrado = true;

                Debug.LogWarning(
                    "⚠️ No existe el estado de escalera '" +
                    nombreEstadoEscalera +
                    "' en el Animator. Revisa el campo " +
                    "'Nombre Estado Escalera' del Player."
                );
            }

            return;
        }

        if (subiendoEscalera && clipEscaleraSincronizado != null)
        {
            SincronizarAnimacionEscalera();
            return;
        }

        AnimatorStateInfo estado =
            anim.GetCurrentAnimatorStateInfo(0);

        // Ya está en la animación de escalera y no está
        // saliendo hacia otra.
        if (
            estado.shortNameHash == hashCortoEstadoEscalera &&
            !anim.IsInTransition(0)
        )
        {
            return;
        }

        ReproducirAnimatorDiagnosticado(
            hashCompletoEstadoEscalera,
            0,
            0f
        );

        EvaluarAnimatorDiagnosticado(0f);
    }

    // =========================================================
    // UPDATE
    // =========================================================

    void Update()
    {
        movimientoSolicitadoPasos = false;
        // No consumir un salto/ataque al confirmar o cerrar un panel.
        if (Time.timeScale == 0f || NavegacionMandoUI.BloqueaJuego ||
            Time.frameCount <= NavegacionMandoUI.UltimoFrameUI + 1) return;

        if (!SobreCircular || isDead || subiendoEscalera)
            CambiarSoporteCircular(null);

        if (isDead)
        {
            return;
        }

        // =====================================================
        // ESCALERA
        // =====================================================

        if (subiendoEscalera)
        {
            ActualizarSubidaEscalera();
            return;
        }

        // =====================================================
        // SUELO
        // =====================================================

        isGrounded = DetectGround();

        ActualizarMaterialFisico();

        // =====================================================
        // ATAQUE ESCUDO
        // =====================================================

        if (shieldActive && shieldAttacking)
        {
            ActualizarAtaqueEscudo();

            return;
        }

        // =====================================================
        // MOVIMIENTO
        // =====================================================

        float movimientoTeclado = 0f;

        if (Input.GetKey(KeyCode.A))
        {
            movimientoTeclado = -1f;
        }
        else if (Input.GetKey(KeyCode.D))
        {
            movimientoTeclado = 1f;
        }

        float movimientoControl =
            EntradaMando.Horizontal;
        if (movimientoControl == 0f) movimientoControl = ControlesTactiles.Horizontal;

        float movimiento =
            movimientoTeclado != 0f
                ? movimientoTeclado
                : movimientoControl;

        movimientoSolicitadoPasos = Mathf.Abs(movimiento) > 0.01f;

        float velocidadX =
            movimiento * runSpeed;

        // Si solo la punta de los pies toca una esquina y el
        // jugador está quieto, lo deslizamos hacia afuera.
        if (
            deslizarDeEsquinas &&
            !SobreCircular &&
            isGrounded &&
            esquinaDireccion != 0 &&
            Mathf.Abs(movimiento) < 0.01f
        )
        {
            velocidadX =
                esquinaDireccion *
                velocidadDeslizEsquina;
        }

        // Agachado: no se desplaza (así el Animator no lo saca de
        // la pose agachada hacia Correr).
        if (isCrouching && !moverseAgachado)
        {
            velocidadX = 0f;
        }

        velocidadHorizontalRelativa = velocidadX;

        rb.linearVelocity =
            new Vector2(
                velocidadX + (SobreCircular ? soporteCircular.VelocidadSoporteCircular.x : 0f),
                rb.linearVelocity.y
            );

        // =====================================================
        // LÍMITE
        // =====================================================

        RespetarLimiteIzquierdo(false);

        // =====================================================
        // GIRAR
        // =====================================================

        if (movimiento > 0f)
        {
            transform.localScale =
                new Vector3(
                    Mathf.Abs(transform.localScale.x),
                    transform.localScale.y,
                    transform.localScale.z
                );
        }
        else if (movimiento < 0f)
        {
            transform.localScale =
                new Vector3(
                    -Mathf.Abs(transform.localScale.x),
                    transform.localScale.y,
                    transform.localScale.z
                );
        }

        // =====================================================
        // SALTO
        // =====================================================

        if (
            Input.GetKeyDown(KeyCode.W) ||
            Input.GetKeyDown(KeyCode.Space) || EntradaMando.Confirmar || ControlesTactiles.Saltar
        )
        {
            IntentarSaltar();
        }

        // =====================================================
        // AGACHARSE
        // =====================================================

        bool crouchInput =
            Input.GetKey(KeyCode.S) ||
            EntradaMando.Agacharse || ControlesTactiles.Agacharse;

        if (
            crouchInput &&
            isGrounded &&
            !isCrouching
        )
        {
            Agacharse();
        }
        else if (
            !crouchInput &&
            isCrouching &&
            Time.time - tiempoInicioAgachado >= tiempoMinimoAgachado
        )
        {
            // Solo se levanta cuando ya pasó el tiempo mínimo
            // agachado (así no sube de golpe al soltar la tecla).
            Levantarse();
        }

        // =====================================================
        // ATAQUE
        // =====================================================

        if (
            (
                Input.GetKeyDown(KeyCode.Q) ||
                EntradaMando.Atacar || ControlesTactiles.Atacar
            )
            &&
            Time.time >= nextAttackTime
        )
        {
            Attack();

            nextAttackTime =
                Time.time + attackCooldown;
        }

        // =====================================================
        // ANIMACIONES
        // =====================================================

        ActualizarAnimaciones(movimiento);
    }

    // =========================================================
    // FIXED UPDATE (CAÍDA AL MORIR EN EL AIRE)
    // =========================================================

    void FixedUpdate()
    {
        RespetarLimiteIzquierdo(true);

        if (!cayendoPorMuerte)
        {
            return;
        }

        bool aterrizo =
            DetectGround() &&
            rb.linearVelocity.y <= 0.01f;

        bool tiempoAgotado =
            Time.time - inicioCaidaMuerte >
            tiempoMaximoCaidaMuerte;

        if (aterrizo || tiempoAgotado)
        {
            CongelarCuerpoMuerte();
        }
    }

    // Congela por completo al jugador muerto (ya en el suelo).
    void CongelarCuerpoMuerte()
    {
        cayendoPorMuerte = false;

        rb.linearVelocity =
            Vector2.zero;

        rb.angularVelocity =
            0f;

        rb.bodyType =
            RigidbodyType2D.Kinematic;

        rb.gravityScale =
            0f;

        rb.constraints =
            RigidbodyConstraints2D.FreezeAll;
    }

    // =========================================================
    // MATERIAL FÍSICO (SIN FRICCIÓN EN EL AIRE)
    // =========================================================

    void ActualizarMaterialFisico()
    {
        if (col == null)
        {
            return;
        }

        bool queremosSinFriccion = !isGrounded;

        if (queremosSinFriccion == usandoMaterialSinFriccion)
        {
            return;
        }

        usandoMaterialSinFriccion = queremosSinFriccion;

        col.sharedMaterial =
            queremosSinFriccion
                ? materialSinFriccion
                : materialOriginal;
    }

    // =========================================================
    // SALTO
    // =========================================================

    void IntentarSaltar()
    {
        if (isDead)
        {
            return;
        }

        if (subiendoEscalera)
        {
            return;
        }

        if (!isGrounded)
        {
            return;
        }

        // Desconectar antes del siguiente FixedUpdate: no arrastrar el salto
        // con los contactos registrados en el paso de fisica anterior.
        if (SobreCircular)
        {
            CambiarSoporteCircular(null);
            rb.linearVelocity = new Vector2(velocidadHorizontalRelativa, rb.linearVelocity.y);
        }

        enParteSuperiorEscalera = false;

        terminandoEscalera = false;

        rb.bodyType =
            RigidbodyType2D.Dynamic;

        rb.gravityScale =
            gravedadOriginal;

        rb.linearVelocity =
            new Vector2(
                rb.linearVelocity.x,
                jumpForce
            );

        frameSaltoAudio = Time.frameCount;
        if (audioPasos != null) audioPasos.Stop();
        siguientePaso = 0f;
        // Solo al aplicar el salto valido, nunca al leer el boton o al aterrizar.
        if (audioSalto != null && sonidoSalto != null)
        {
            audioSalto.PlayOneShot(sonidoSalto, volumenSalto);
        }

        if (anim != null)
        {
            if (shieldActive)
            {
                shieldAttacking = false;

                ultimoEstadoEscudo = -1;

                ReproducirEstadoEscudo(
                    ESCUDO_SALTAR,
                    2,
                    true
                );
            }
            else
            {
                if (
                    TieneParametro(
                        "Jump",
                        AnimatorControllerParameterType.Trigger
                    )
                )
                {
                    anim.SetTrigger("Jump");
                }
            }

            SetBoolSiExiste(
                "Grounded",
                false
            );

            SetFloatSiExiste(
                "VerticalSpeed",
                jumpForce
            );
        }
    }

    // =========================================================
    // ANIMACIONES PRINCIPALES
    // =========================================================

    void ActualizarAnimaciones(float movimiento)
    {
        if (anim == null || isDead)
        {
            return;
        }

        if (subiendoEscalera)
        {
            SetSubiendo(true);

            SetBoolSiExiste(
                "Grounded",
                false
            );

            SetFloatSiExiste(
                "Speed",
                0f
            );

            SetFloatSiExiste(
                "VerticalSpeed",
                0f
            );

            ForzarAnimacionEscalera();

            return;
        }

        SetSubiendo(false);

        SetBoolSiExiste(
            "Grounded",
            isGrounded
        );

        SetFloatSiExiste(
            "VerticalSpeed",
            rb.linearVelocity.y
        );

        float velocidad =
            Mathf.Abs(rb.linearVelocity.x);

        if (Mathf.Abs(movimiento) < 0.01f)
        {
            velocidad = 0f;
        }

        // Agachado: el Animator recibe Speed = 0 para que la
        // transición Abajo -> Correr (Speed > 0.1) no se dispare.
        if (isCrouching)
        {
            velocidad = 0f;
        }

        SetFloatSiExiste(
            "Speed",
            velocidad
        );

        // =====================================================
        // ESCUDO
        // =====================================================

        if (shieldActive)
        {
            ActualizarAnimacionesEscudo(
                velocidad
            );

            return;
        }

        // =====================================================
        // NORMAL
        // =====================================================

        ActualizarAnimacionesNormales(
            velocidad
        );
    }

    // =========================================================
    // ANIMACIONES NORMALES
    // =========================================================

    void ActualizarAnimacionesNormales(
        float velocidad
    )
    {
        if (anim == null)
        {
            return;
        }

        // Sin escudo: si el Animator quedó en una animación
        // de escudo, se saca inmediatamente.
        ForzarAnimacionNormalSiHaceFalta();
    }

    // =========================================================
    // GUARDIA DE FAMILIAS (SOLO ESCUDO / SOLO NORMAL)
    // =========================================================
    // El Animator evalúa sus transiciones después de Update y
    // antes de LateUpdate. Aquí revisamos el resultado: si hay
    // escudo, solo pueden verse las animaciones del escudo; si
    // no hay escudo, solo las normales.

    void LateUpdate()
    {
        ActualizarAudioPasos();
        ObservarDiagnosticoEscalera("ANTES_LATE (tras evaluacion automatica)", false);
        try
        {
            if (
                anim == null ||
                isDead
            )
            {
                return;
            }

            // Mientras sube la escalera, asegurar que el Animator
            // siga en la animación de escalera.
            if (subiendoEscalera)
            {
                ForzarAnimacionEscalera();
                return;
            }

            // Mientras mantenga el botón de agacharse, la animación
            // se queda en la pose agachada.
            if (isCrouching)
            {
                MantenerPoseAgachado();
            }

            if (shieldActive)
            {
                ForzarAnimacionEscudoSiHaceFalta();
            }
            else
            {
                ForzarAnimacionNormalSiHaceFalta();
            }
        }
        finally
        {
            ObservarDiagnosticoEscalera("DESPUES_LATE (pose final del controlador)", true);
        }
    }

    // =========================================================
    // MANTENER POSE AGACHADO
    // =========================================================
    // Si el Animator termina la animación de agacharse y regresa
    // a Espera aunque el botón siga presionado, aquí se vuelve a
    // dejar en el último cuadro de la animación agachada.

    void MantenerPoseAgachado()
    {
        if (anim == null || !isCrouching)
        {
            return;
        }

        int hashCompleto =
            Animator.StringToHash(
                "Base Layer." + nombreEstadoAgachado
            );

        int hashCorto =
            Animator.StringToHash(nombreEstadoAgachado);

        bool nombreValido =
            anim.HasState(0, hashCompleto);

        AnimatorStateInfo actual =
            anim.GetCurrentAnimatorStateInfo(0);

        // DIAGNÓSTICO: avisa en la consola en qué animación está.
        if (actual.shortNameHash != ultimoHashDiagnosticoAgachado)
        {
            ultimoHashDiagnosticoAgachado =
                actual.shortNameHash;

            AnimatorClipInfo[] clips =
                anim.GetCurrentAnimatorClipInfo(0);

            string nombreClip =
                clips.Length > 0 && clips[0].clip != null
                    ? clips[0].clip.name
                    : "(sin clip)";

            Debug.Log(
                "🧎 AGACHADO: el Animator está en el clip '" +
                nombreClip +
                "' | estado configurado '" +
                nombreEstadoAgachado +
                "' existe: " +
                nombreValido
            );
        }

        if (!nombreValido)
        {
            if (!avisoEstadoAgachadoMostrado)
            {
                avisoEstadoAgachadoMostrado = true;

                Debug.LogWarning(
                    "⚠️ No existe el estado de agacharse '" +
                    nombreEstadoAgachado +
                    "' en el Animator. Se intentará detectar " +
                    "solo. Si falla, escribe el nombre exacto " +
                    "en 'Nombre Estado Agachado' del Player."
                );
            }

            if (hashAgachadoDetectado == 0)
            {
                // Estado al que entra el Animator al agacharse
                // (el que no es de locomoción, escudo ni escalera).
                int candidato =
                    anim.IsInTransition(0)
                        ? anim.GetNextAnimatorStateInfo(0)
                            .shortNameHash
                        : actual.shortNameHash;

                if (
                    Time.time - tiempoInicioAgachado < 0.4f &&
                    !EstaEnLista(candidato, hashesNormalesLocomocion) &&
                    !EstaEnLista(candidato, hashesEscudo) &&
                    candidato != hashCortoEstadoEscalera
                )
                {
                    hashAgachadoDetectado = candidato;

                    Debug.Log(
                        "🧎 Estado de agacharse detectado solo."
                    );
                }
                else
                {
                    return;
                }
            }

            hashCompleto = hashAgachadoDetectado;

            hashCorto = hashAgachadoDetectado;
        }

        bool enAgachado =
            actual.shortNameHash == hashCorto;

        bool yendoAAgachado =
            anim.IsInTransition(0) &&
            anim.GetNextAnimatorStateInfo(0).shortNameHash ==
            hashCorto;

        if (enAgachado || yendoAAgachado)
        {
            yaEntroEnAgachado = true;
        }

        if (enAgachado && !anim.IsInTransition(0))
        {
            // Calcular (una vez) en qué punto del clip está el
            // cuadro agachado, usando la duración real del clip.
            if (normalizadoPoseAgachado < 0f)
            {
                CalcularNormalizadoPoseAgachado();
            }

            float punto = PuntoPoseAgachado();

            // Al llegar al cuadro agachado se queda ahí, sin pasar
            // al cuadro de levantarse.
            if (actual.normalizedTime >= punto)
            {
                ReproducirAnimatorDiagnosticado(hashCompleto, 0, punto);
                EvaluarAnimatorDiagnosticado(0f);
            }

            return;
        }

        if (yendoAAgachado)
        {
            return;
        }

        if (yaEntroEnAgachado)
        {
            // El Animator se salió solo: regresar a la pose.
            ReproducirAnimatorDiagnosticado(hashCompleto, 0, PuntoPoseAgachado());
            EvaluarAnimatorDiagnosticado(0f);
        }
        else if (Time.time - tiempoInicioAgachado > 0.25f)
        {
            // Nunca entró a la animación: forzarla desde el inicio.
            ReproducirAnimatorDiagnosticado(hashCompleto, 0, 0f);
            EvaluarAnimatorDiagnosticado(0f);
        }
    }

    // Punto (0 a 1) donde se congela la pose agachada.
    float PuntoPoseAgachado()
    {
        // Si aún no se pudo leer el clip, se usa 0.75 (3 de 4).
        return normalizadoPoseAgachado >= 0f
            ? normalizadoPoseAgachado
            : 0.75f;
    }

    // Convierte "cuadroPoseAgachado" a un punto de la animación
    // usando la duración y los cuadros por segundo del clip.
    void CalcularNormalizadoPoseAgachado()
    {
        if (anim == null)
        {
            return;
        }

        AnimatorClipInfo[] clips =
            anim.GetCurrentAnimatorClipInfo(0);

        if (clips.Length == 0 || clips[0].clip == null)
        {
            return;
        }

        AnimationClip clip = clips[0].clip;

        if (clip.length <= 0f || clip.frameRate <= 0f)
        {
            return;
        }

        // Mitad del cuadro, para caer dentro de ese cuadro y no
        // en el borde con el anterior o el siguiente.
        float tiempo =
            (cuadroPoseAgachado + 0.5f) / clip.frameRate;

        normalizadoPoseAgachado =
            Mathf.Clamp(tiempo / clip.length, 0f, 0.999f);

        Debug.Log(
            "🧎 Pose agachada fija en el cuadro " +
            cuadroPoseAgachado +
            " (clip '" + clip.name + "', " +
            clip.frameRate + " fps, " +
            clip.length + " s)."
        );
    }

    bool EstaEnLista(
        int hash,
        int[] lista
    )
    {
        if (lista == null)
        {
            return false;
        }

        for (int i = 0; i < lista.Length; i++)
        {
            if (lista[i] == hash)
            {
                return true;
            }
        }

        return false;
    }

    // Devuelve true si el estado actual, o el estado al que
    // se está yendo el Animator, pertenece a la lista.
    bool AnimatorEnFamilia(
        int[] lista
    )
    {
        if (anim == null)
        {
            return false;
        }

        int hashActual =
            anim.GetCurrentAnimatorStateInfo(0)
                .shortNameHash;

        if (EstaEnLista(hashActual, lista))
        {
            return true;
        }

        if (anim.IsInTransition(0))
        {
            int hashSiguiente =
                anim.GetNextAnimatorStateInfo(0)
                    .shortNameHash;

            if (EstaEnLista(hashSiguiente, lista))
            {
                return true;
            }
        }

        return false;
    }

    // CON escudo: si aparece una animación normal, se corrige.
    void ForzarAnimacionEscudoSiHaceFalta()
    {
        if (!AnimatorEnFamilia(hashesNormalesLocomocion))
        {
            return;
        }

        // Si venía un ataque con escudo y el Animator salió hacia
        // una animación normal, el ataque ya terminó.
        shieldAttacking = false;

        ultimoEstadoEscudo = -1;

        ActualizarAnimacionesEscudo(
            Mathf.Abs(rb.linearVelocity.x)
        );
    }

    // SIN escudo: si aparece una animación de escudo, se corrige.
    void ForzarAnimacionNormalSiHaceFalta()
    {
        if (!AnimatorEnFamilia(hashesEscudo))
        {
            return;
        }

        ultimoEstadoEscudo = -1;

        ResetearParametroSiExiste("ShieldAttack");

        float velocidad =
            Mathf.Abs(rb.linearVelocity.x);

        string estadoDestino;

        if (!isGrounded)
        {
            estadoDestino = NORMAL_SALTAR;
        }
        else if (velocidad > 0.1f)
        {
            estadoDestino = NORMAL_CORRER;
        }
        else
        {
            estadoDestino = NORMAL_ESPERA;
        }

        if (TieneEstadoAnimator(estadoDestino))
        {
            ReproducirAnimatorDiagnosticado(
                estadoDestino,
                0,
                0f
            );

            EvaluarAnimatorDiagnosticado(0f);
        }
    }

    // =========================================================
    // ANIMACIONES ESCUDO
    // =========================================================

    void ActualizarAnimacionesEscudo(
        float velocidad
    )
    {
        if (
            anim == null ||
            !shieldActive ||
            shieldAttacking
        )
        {
            return;
        }

        // =====================================================
        // EN EL AIRE
        // =====================================================

        if (!isGrounded)
        {
            ReproducirEstadoEscudo(
                ESCUDO_SALTAR,
                2,
                false
            );

            return;
        }

        // =====================================================
        // CORRIENDO
        // =====================================================

        if (velocidad > 0.1f)
        {
            ReproducirEstadoEscudo(
                ESCUDO_CORRER,
                0,
                false
            );

            return;
        }

        // =====================================================
        // QUIETO
        // =====================================================

        ReproducirEstadoEscudo(
            ESCUDO_ESPERA,
            1,
            false
        );
    }

    // =========================================================
    // FORZAR ANIMACIÓN DE ESCUDO
    // =========================================================

    void ReproducirEstadoEscudo(
        string nombreEstado,
        int identificador,
        bool reiniciar
    )
    {
        if (anim == null || !shieldActive)
        {
            return;
        }

        if (!TieneEstadoAnimator(nombreEstado))
        {
            Debug.LogWarning(
                "⚠️ No existe el estado: " +
                nombreEstado
            );

            return;
        }

        AnimatorStateInfo estado =
            anim.GetCurrentAnimatorStateInfo(0);

        string nombreCorto =
            nombreEstado.Replace(
                "Base Layer.",
                ""
            );

        bool estaEnEstado =
            estado.IsName(nombreCorto);

        // Si ya estamos en la animación correcta,
        // NO la reiniciamos.
        if (
            estaEnEstado &&
            ultimoEstadoEscudo == identificador &&
            !reiniciar
        )
        {
            return;
        }

        ultimoEstadoEscudo =
            identificador;

        ReproducirAnimatorDiagnosticado(
            nombreEstado,
            0,
            0f
        );

        EvaluarAnimatorDiagnosticado(0f);
    }

    // =========================================================
    // ATAQUE ESCUDO
    // =========================================================

    void ActualizarAtaqueEscudo()
    {
        if (
            anim == null ||
            !shieldActive
        )
        {
            shieldAttacking = false;
            return;
        }

        AnimatorStateInfo estado =
            anim.GetCurrentAnimatorStateInfo(0);

        bool enAtaque =
            estado.IsName("Omalley_AtaqueEscudo");

        bool terminoPorAnimacion =
            enAtaque &&
            estado.normalizedTime >= 0.98f;

        // Salió del ataque por otra transición del Animator
        bool salioDelAtaque = !enAtaque;

        // Seguro por si algo se atora
        bool terminoPorTiempo =
            Time.time - shieldAttackStartTime >
            TIEMPO_MAXIMO_ATAQUE_ESCUDO;

        if (
            terminoPorAnimacion ||
            salioDelAtaque ||
            terminoPorTiempo
        )
        {
            shieldAttacking = false;

            ultimoEstadoEscudo = -1;

            ActualizarAnimacionesEscudo(
                Mathf.Abs(
                    rb.linearVelocity.x
                )
            );
        }
    }

    // =========================================================
    // COMPROBAR ESTADO
    // =========================================================

    bool TieneEstadoAnimator(
        string nombreCompleto
    )
    {
        if (anim == null)
        {
            return false;
        }

        int hash =
            Animator.StringToHash(
                nombreCompleto
            );

        return anim.HasState(
            0,
            hash
        );
    }

    // =========================================================
    // ESCALERA
    // =========================================================

    public void ComenzarSubirEscalera(
        Transform destino,
        float velocidad,
        DetectorEscalera detector
    )
    {
        if (
            isDead ||
            subiendoEscalera ||
            destino == null
        )
        {
            return;
        }

        destinoEscalera = destino;

        velocidadEscalera =
            Mathf.Max(
                velocidad,
                0.1f
            );

        detectorActual = detector;

        subiendoEscalera = true;

        PrepararAnimacionEscalera();
        IniciarDiagnosticoEscalera();

        terminandoEscalera = false;

        enParteSuperiorEscalera = false;

        // Cancelar cualquier ataque o escudo en curso.
        shieldAttacking = false;

        ultimoEstadoEscudo = -1;

        // Si estaba agachado, levantarse antes de subir.
        if (isCrouching)
        {
            Levantarse();
        }

        gravedadOriginal =
            rb.gravityScale;

        tipoOriginalRigidbody =
            rb.bodyType;

        rb.linearVelocity =
            Vector2.zero;

        rb.angularVelocity =
            0f;

        rb.bodyType =
            RigidbodyType2D.Kinematic;

        rb.gravityScale =
            0f;

        if (col != null)
        {
            col.enabled = false;

            colliderDesactivadoEscalera =
                true;
        }

        if (anim != null)
        {
            // Limpiar triggers pendientes (la tecla W también
            // dispara el salto) para que no mezclen animaciones.
            ResetearParametroSiExiste("Jump");

            ResetearParametroSiExiste("Attack");

            ResetearParametroSiExiste("ShieldAttack");

            SetBoolSiExiste(
                "Grounded",
                false
            );

            SetFloatSiExiste(
                "Speed",
                0f
            );

            SetFloatSiExiste(
                "VerticalSpeed",
                0f
            );

            SetBoolSiExiste(
                "Crouch",
                false
            );

            SetSubiendo(true);

            // Forzar la animación de escalera aunque el Animator
            // estuviera corriendo o en plena transición.
            ForzarAnimacionEscalera();

            EvaluarAnimatorDiagnosticado(0f);
        }
    }

    public void ComenzarSubirEscalera(
        Transform destino,
        float velocidad
    )
    {
        ComenzarSubirEscalera(
            destino,
            velocidad,
            null
        );
    }

    void ActualizarSubidaEscalera()
    {
        if (
            isDead ||
            !subiendoEscalera
        )
        {
            return;
        }

        SetSubiendo(true);

        if (anim != null)
        {
            SetBoolSiExiste(
                "Grounded",
                false
            );

            SetFloatSiExiste(
                "Speed",
                0f
            );

            SetFloatSiExiste(
                "VerticalSpeed",
                0f
            );

            ResetearParametroSiExiste("Jump");

            ForzarAnimacionEscalera();
        }

        if (destinoEscalera == null)
        {
            TerminarSubidaEscalera();

            return;
        }

        Vector3 actual =
            transform.position;

        Vector3 destino =
            ObtenerPosicionFinalEscalera(
                destinoEscalera
            );

        destino.z =
            actual.z;

        Vector3 nuevaPosicion =
            Vector3.MoveTowards(
                actual,
                destino,
                velocidadEscalera *
                Time.deltaTime
            );

        transform.position =
            nuevaPosicion;

        float distancia =
            Vector2.Distance(
                new Vector2(
                    transform.position.x,
                    transform.position.y
                ),
                new Vector2(
                    destino.x,
                    destino.y
                )
            );

        ActualizarSalidaVisualEscalera(distancia);

        if (distancia <= 0.03f)
        {
            transform.position =
                destino;

            TerminarSubidaEscalera();
        }
    }

    void TerminarSubidaEscalera()
    {
        // Verificar la llegada aqui, ademas de en el llamador. La correccion
        // visual no debe poder completar ni adelantar el recorrido fisico.
        if (clipEscaleraSincronizado != null && destinoEscalera != null &&
            Vector2.Distance(transform.position, ObtenerPosicionFinalEscalera(destinoEscalera)) > 0.03f)
        {
            EventoDiagnosticoEscalera("FIN_RECHAZADO_CON_DISTANCIA_FISICA_PENDIENTE", true);
            return;
        }

        // Llegar fisicamente no autoriza Idle: la salida debe terminar y
        // su ultima pose debe pasar por LateUpdate al menos un fotograma.
        // Un destino destruido conserva la salida de seguridad original.
        if (destinoEscalera != null && clipEscaleraSincronizado != null &&
            !PuedeFinalizarSalidaEscalera())
        {
            EventoDiagnosticoEscalera("LLEGADA_FISICA_SALIDA_AUN_BLOQUEADA", true);
            return;
        }

        if (terminandoEscalera)
        {
            return;
        }

        terminandoEscalera = true;

        if (destinoEscalera != null)
        {
            Vector3 posicionFinal =
                ObtenerPosicionFinalEscalera(
                    destinoEscalera
                );

            posicionFinal.z =
                transform.position.z;

            transform.position =
                posicionFinal;
        }

        EventoDiagnosticoEscalera("FIN_LOGICO_ANTES_DE_LIBERAR_ESTADO", false);
        MarcarFinDiagnosticoEscalera();
        subiendoEscalera = false;

        enParteSuperiorEscalera = true;

        rb.linearVelocity =
            Vector2.zero;

        rb.angularVelocity =
            0f;

        if (colliderDesactivadoEscalera)
        {
            col.enabled = true;

            colliderDesactivadoEscalera =
                false;
        }

        // Liberar el detector para que la escalera pueda
        // volver a usarse.
        if (detectorActual != null)
        {
            detectorActual.LiberarEscalera();

            detectorActual = null;
        }

        if (anim != null)
        {
            SetSubiendo(false);

            SetBoolSiExiste(
                "Grounded",
                true
            );

            SetFloatSiExiste(
                "Speed",
                0f
            );

            SetFloatSiExiste(
                "VerticalSpeed",
                0f
            );

            // La salida ya mostro sus tres poses y alcanzo el destino.
            // No dejar avanzar el clip en bucle durante los 0.25 s de la
            // transicion: al superar tiempo normalizado 1 reaparece la pose
            // inicial de escalada. Entrar a Espera sin volver a evaluar ese
            // tramo; el movimiento normal conserva sus transiciones propias.
            if (clipEscaleraSincronizado != null &&
                anim.HasState(0, Animator.StringToHash(NORMAL_ESPERA)))
                ReproducirAnimatorDiagnosticado(NORMAL_ESPERA, 0, 0f);

            EvaluarAnimatorDiagnosticado(0f);
        }

        StartCoroutine(
            FinalizarEstadoEscalera()
        );
    }

    IEnumerator FinalizarEstadoEscalera()
    {
        yield return null;

        yield return new WaitForFixedUpdate();

        if (isDead)
        {
            yield break;
        }

        rb.bodyType =
            RigidbodyType2D.Dynamic;

        rb.gravityScale =
            gravedadOriginal;

        if (!col.enabled)
        {
            col.enabled = true;

            colliderDesactivadoEscalera =
                false;
        }

        rb.linearVelocity =
            Vector2.zero;

        if (anim != null)
        {
            SetSubiendo(false);

            SetBoolSiExiste(
                "Grounded",
                true
            );

            SetFloatSiExiste(
                "Speed",
                0f
            );

            SetFloatSiExiste(
                "VerticalSpeed",
                0f
            );
        }

        terminandoEscalera = false;
    }

    public bool EstaSubiendoEscalera()
    {
        return subiendoEscalera;
    }

    void PrepararAnimacionEscalera()
    {
        clipEscaleraSincronizado = null;
        salidaVisualEscalera = false;
        tiempoSalidaEscalera = 0f;
        frameFinSalidaEscalera = -1;
        // El controlador y el clip son compartidos con otras escenas.
        // Aplicar esta correccion solo a las dos islas solicitadas.
        string escena = gameObject.scene.name;
        if ((escena != "IslaTropical" && escena != "IslaPirata") ||
            anim == null || anim.runtimeAnimatorController == null ||
            nombreEstadoEscalera != "Omalley_Subiendo")
            return;

        foreach (AnimationClip clip in anim.runtimeAnimatorController.animationClips)
            if (clip.name == nombreEstadoEscalera)
            {
                clipEscaleraSincronizado = clip;
                break;
            }

        posicionVisualEscaleraAnterior = transform.position;
        recorridoVisualEscalera = 0f;
        distanciaInicialEscalera = Vector2.Distance(transform.position,
            ObtenerPosicionFinalEscalera(destinoEscalera));
        if (clipEscaleraSincronizado != null)
        {
            // La incorporacion comienza como maximo a medio cuerpo del
            // destino. En recorridos cortos repartir las 8 poses distintas
            // (5 de escalada + 3 de salida) sin reservar una espera arriba.
            tramoVisualSalidaEscalera = Mathf.Min(
                distanciaInicialEscalera * (3f / 8f),
                Mathf.Min(normalColliderHeight * Mathf.Abs(transform.lossyScale.y) * 0.5f,
                    velocidadEscalera * 3f / clipEscaleraSincronizado.frameRate));
        }
    }

    void SincronizarAnimacionEscalera()
    {
        // El reloj visual avanza solo con el desplazamiento real. Una pausa
        // conserva la pose; no altera Animator.speed ni la velocidad fisica.
        recorridoVisualEscalera += Vector2.Distance(posicionVisualEscaleraAnterior,
            transform.position);
        posicionVisualEscaleraAnterior = transform.position;

        float restante = destinoEscalera != null
            ? Vector2.Distance(transform.position, ObtenerPosicionFinalEscalera(destinoEscalera))
            : 0f;
        float tiempoVisual = CalcularMuestraVisualEscalera(recorridoVisualEscalera,
            velocidadEscalera, restante, tramoVisualSalidaEscalera,
            clipEscaleraSincronizado.frameRate);

        ReproducirAnimatorDiagnosticado(hashCompletoEstadoEscalera, 0,
            tiempoVisual / clipEscaleraSincronizado.length);
        EvaluarAnimatorDiagnosticado(0f);

        // La ultima pose se presenta durante el ultimo tercio de la salida,
        // no despues de llegar. No hay un reloj adicional que retenga al jugador.
        if (salidaVisualEscalera && restante <= tramoVisualSalidaEscalera / 3f &&
            frameFinSalidaEscalera < 0)
        {
            frameFinSalidaEscalera = Time.frameCount;
            EventoDiagnosticoEscalera("ULTIMA_POSE_SALIDA_PRESENTADA", false);
        }
    }

    static float CalcularMuestraVisualEscalera(float recorrido, float velocidad,
        float restante, float tramoSalida, float cuadrosPorSegundo)
    {
        int muestra;
        if (tramoSalida > 0f && restante <= tramoSalida)
        {
            float progreso = Mathf.Clamp01(1f - restante / tramoSalida);
            muestra = 9 + Mathf.Min(2, Mathf.FloorToInt(progreso * 3f));
        }
        else
        {
            // Las claves 5..8 repiten subiendo_1 y subiendo_3 y producen
            // retenciones de 2/7 s. Reutilizar las cinco poses distintas,
            // cada una a la cadencia original de 7 fps, sin editar el clip.
            muestra = Mathf.FloorToInt(Mathf.Repeat(recorrido / velocidad * cuadrosPorSegundo, 5f));
        }
        // Muestrear el centro de la clave para evitar errores de redondeo.
        return (muestra + 0.5f) / cuadrosPorSegundo;
    }

    void ActualizarSalidaVisualEscalera(float restante)
    {
        if (clipEscaleraSincronizado == null) return;

        if (!salidaVisualEscalera)
        {
            if (restante > tramoVisualSalidaEscalera) return;
            salidaVisualEscalera = true;
            EventoDiagnosticoEscalera("INICIO_SALIDA_VISUAL", false);
        }

        // Solo para el registro: expresa progreso espacial, no gobierna un
        // temporizador ni agrega tiempo al recorrido fisico.
        tiempoSalidaEscalera = tramoVisualSalidaEscalera > 0f
            ? Mathf.Clamp01(1f - restante / tramoVisualSalidaEscalera) *
                3f / clipEscaleraSincronizado.frameRate : 0f;
    }

    bool PuedeFinalizarSalidaEscalera()
    {
        return salidaVisualEscalera && frameFinSalidaEscalera >= 0 &&
            Time.frameCount > frameFinSalidaEscalera;
    }

    // =========================================================
    // AGACHARSE
    // =========================================================

    void Agacharse()
    {
        if (isDead)
        {
            return;
        }

        isCrouching = true;

        // Se guarda el momento en que se agachó para mantener
        // la postura un tiempo mínimo.
        tiempoInicioAgachado = Time.time;

        yaEntroEnAgachado = false;

        ultimoHashDiagnosticoAgachado = 0;

        AplicarAlturaCollider(crouchColliderHeight);

        col.offset =
            new Vector2(
                normalColliderOffset.x,
                normalColliderOffset.y -
                (
                    normalColliderHeight -
                    crouchColliderHeight
                ) / 2f
            );

        SetBoolSiExiste(
            "Crouch",
            true
        );
    }

    // BoxCollider2D.size usa unidades locales; edgeRadius usa unidades fisicas.
    // Compensar ambos ejes mantiene ancho, altura y pies, incluso al agacharse.
    private void AplicarAlturaCollider(float altura)
    {
        Vector3 escala = transform.lossyScale;
        col.edgeRadius = radioCollider;
        col.size = new Vector2(
            normalColliderWidth - 2f * radioCollider / Mathf.Abs(escala.x),
            altura - 2f * radioCollider / Mathf.Abs(escala.y)
        );
    }

    // Unity devuelve los bounds de la caja base sin su radio de borde.
    // Mantener las consultas del jugador sobre el mismo contorno exterior.
    private static Bounds LimitesExteriores(BoxCollider2D caja)
    {
        Bounds limites = caja.bounds;
        limites.Expand(new Vector3(2f * caja.edgeRadius, 2f * caja.edgeRadius, 0f));
        return limites;
    }

    void Levantarse()
    {
        if (isDead)
        {
            return;
        }

        isCrouching = false;

        AplicarAlturaCollider(normalColliderHeight);

        col.offset =
            normalColliderOffset;

        SetBoolSiExiste(
            "Crouch",
            false
        );
    }

    // =========================================================
    // SUELO (RAYOS DESDE LOS PIES)
    // =========================================================
    // Lanza 5 rayos hacia abajo desde los pies. Solo cuenta como
    // suelo una superficie cuya normal apunta hacia arriba, así
    // los costados de los bloques y las paredes ya no cuentan.
    // También detecta si SOLO la punta de los pies toca una
    // esquina, para poder deslizar al jugador hacia afuera.

    bool DetectGround()
    {
        esquinaDireccion = 0;
        PlataformaMovil siguienteSoporteCircular = null;
        float distanciaSoporteCircular = float.PositiveInfinity;

        if (col == null || !col.enabled)
        {
            CambiarSoporteCircular(null);
            return false;
        }

        Bounds limites = LimitesExteriores(col);

        float mitadAncho =
            limites.extents.x * 0.9f;

        float origenY =
            limites.min.y + 0.05f;

        float distanciaRayo =
            0.05f + distanciaSuelo;

        ContactFilter2D filtro =
            new ContactFilter2D();

        filtro.SetLayerMask(groundLayer);

        filtro.useTriggers = false;

        int totalGolpes = 0;

        for (int i = 0; i < fraccionesRayos.Length; i++)
        {
            golpeRayos[i] = false;

            Vector2 origen =
                new Vector2(
                    limites.center.x +
                    mitadAncho * fraccionesRayos[i],
                    origenY
                );

            int cantidad =
                Physics2D.Raycast(
                    origen,
                    Vector2.down,
                    filtro,
                    bufferRayos,
                    distanciaRayo
                );

            for (int j = 0; j < cantidad; j++)
            {
                Collider2D otro =
                    bufferRayos[j].collider;

                if (otro == null || otro == col)
                {
                    continue;
                }

                // Solo superficies que miran hacia arriba.
                if (bufferRayos[j].normal.y < 0.5f)
                {
                    continue;
                }

                golpeRayos[i] = true;

                PlataformaMovil plataforma = otro.GetComponentInParent<PlataformaMovil>();
                if (plataforma != null && plataforma.EsSoporteCircular &&
                    rb.linearVelocity.y <= Mathf.Max(0f, plataforma.VelocidadSoporteCircular.y) + 0.1f)
                {
                    // Preferir el apoyo mas cercano al centro de los pies.
                    float distanciaCentro = Mathf.Abs(origen.x - limites.center.x);
                    if (distanciaCentro < distanciaSoporteCircular)
                    {
                        siguienteSoporteCircular = plataforma;
                        distanciaSoporteCircular = distanciaCentro;
                    }
                }

                break;
            }

            if (golpeRayos[i])
            {
                totalGolpes++;
            }
        }

        CambiarSoporteCircular(siguienteSoporteCircular);

        if (totalGolpes == 0)
        {
            return false;
        }

        // Solo toca un extremo (punta de los pies sobre una
        // esquina): deslizar hacia el lado que NO tiene suelo.
        if (totalGolpes == 1)
        {
            if (golpeRayos[0])
            {
                esquinaDireccion = 1;
            }
            else if (golpeRayos[4])
            {
                esquinaDireccion = -1;
            }
        }

        return true;
    }

    // =========================================================
    // ATAQUE
    // =========================================================

    private void ReproducirSonidoEspada()
    {
        // Play reinicia la unica voz de espada si el golpe anterior no termino.
        // No detener ni reutilizar las fuentes de salto o pasos.
        if (audioEspada != null) audioEspada.Play();
    }

    void Attack()
    {
        if (isDead)
        {
            return;
        }

        if (anim != null)
        {
            // =================================================
            // ESCUDO
            // =================================================

            if (shieldActive)
            {
                shieldAttacking = true;

                shieldAttackStartTime = Time.time;

                ultimoEstadoEscudo = -1;

                // Se reproduce directo (sin triggers) para que NUNCA
                // se mezcle con una animación normal.
                ResetearParametroSiExiste(
                    "ShieldAttack"
                );

                ResetearParametroSiExiste(
                    "Attack"
                );

                if (
                    TieneEstadoAnimator(
                        ESCUDO_ATAQUE
                    )
                )
                {
                    ReproducirAnimatorDiagnosticado(
                        ESCUDO_ATAQUE,
                        0,
                        0f
                    );

                    EvaluarAnimatorDiagnosticado(0f);
                    ReproducirSonidoEspada();
                }
                else
                {
                    shieldAttacking = false;

                    Debug.LogWarning(
                        "⚠️ No existe el estado: " +
                        ESCUDO_ATAQUE
                    );
                }

                Debug.Log(
                    "🛡️⚔️ ATAQUE CON ESCUDO"
                );
            }

            // =================================================
            // NORMAL
            // =================================================

            else
            {
                if (
                    TieneParametro(
                        "Attack",
                        AnimatorControllerParameterType.Trigger
                    )
                )
                {
                    anim.SetTrigger(
                        "Attack"
                    );
                    ReproducirSonidoEspada();
                }

                Debug.Log(
                    "⚔️ ATAQUE NORMAL"
                );
            }
        }

        // =====================================================
        // DAÑO
        // =====================================================

        if (attackPoint == null)
        {
            return;
        }

        Collider2D[] hits =
            Physics2D.OverlapCircleAll(
                attackPoint.position,
                attackRange
            );

        foreach (
            Collider2D hit
            in hits
        )
        {
            if (hit == null)
            {
                continue;
            }

            if (
                hit.transform.root ==
                transform.root
            )
            {
                continue;
            }

    // PIRATAS: quitar un corazon por cada golpe
    PirataVida pirata =
        hit.GetComponentInParent<PirataVida>();

    if (pirata != null)
    {
        pirata.RecibirDanio(1);
        Debug.Log("O'Malley golpeó al pirata.");
        Debug.Log("VIDA DEL PIRATA: recibió daño");
        return;
    }


            Cangrejo cangrejo =
                hit.GetComponentInParent<Cangrejo>();

            if (cangrejo != null)
            {
                cangrejo.RecibirGolpe();
                return;
            }

            Serpiente serpiente =
                hit.GetComponentInParent<Serpiente>();

            if (serpiente != null)
            {
                serpiente.RecibirGolpe();
                return;
            }

            EnemyBase enemy =
                hit.GetComponentInParent<EnemyBase>();

            if (enemy != null)
            {
                enemy.Die();
                return;
            }
        }
    }

    // =========================================================
    // RECIBIR DAÑO
    // =========================================================

    public bool PuedeRecibirDano()
    {
        return !isDead && !isInvulnerable && !shieldActive && !subiendoEscalera;
    }

    public void NotificarDanoAplicado()
    {
        if (!isDead && !isInvulnerable)
            StartCoroutine(InvulnerabilityFrames());
    }

    public void TakeDamage()
    {
        AplicarDanoAlJugador(1, null);
    }

    public void TakeDamage(ImagenDerrotaUI.TipoMuerte tipo)
    {
        AplicarDanoAlJugador(1, tipo);
    }

    public void AplicarDanoAlJugador(int dano, ImagenDerrotaUI.TipoMuerte? tipo)
    {
        if (!PuedeRecibirDano())
            return;
        if (sistemaVidas == null)
            sistemaVidas = FindFirstObjectByType<SistemaVidas>();
        if (sistemaVidas == null)
        {
            Debug.LogError("No se encontro SistemaVidas para aplicar dano.", this);
            return;
        }
        if (tipo.HasValue)
            sistemaVidas.RecibirDano(dano, tipo.Value);
        else
            sistemaVidas.RecibirDano(dano);
    }

    IEnumerator InvulnerabilityFrames()
    {
        isInvulnerable = true;

        yield return new WaitForSeconds(
            invulnerabilityTime
        );

        isInvulnerable = false;
    }

    // =========================================================
    // ACTIVAR ESCUDO
    // =========================================================

    public void ActivateShield()
    {
        if (isDead)
        {
            return;
        }

        Debug.Log(
            "🛡️ ESCUDO ACTIVADO"
        );

        shieldActive = true;

        shieldAttacking = false;

        ultimoEstadoEscudo = -1;

        // Evita que un trigger normal pendiente dispare
        // una animación sin escudo.
        ResetearParametroSiExiste("Jump");

        ResetearParametroSiExiste("Attack");

        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.UpdateShield(
                true
            );
        }

        if (shieldCoroutine != null)
        {
            StopCoroutine(
                shieldCoroutine
            );
        }

        shieldCoroutine =
            StartCoroutine(
                DuracionEscudo()
            );

        // =====================================================
        // FORZAR INMEDIATAMENTE ANIMACIÓN DE ESCUDO
        // =====================================================

        if (anim != null)
        {
            float velocidad =
                Mathf.Abs(
                    rb.linearVelocity.x
                );

            ActualizarAnimacionesEscudo(
                velocidad
            );

            EvaluarAnimatorDiagnosticado(0f);
        }
    }

    // =========================================================
    // DURACIÓN ESCUDO
    // =========================================================

    IEnumerator DuracionEscudo()
    {
        yield return new WaitForSeconds(
            shieldDuration
        );

        DesactivarEscudo();
    }

    // =========================================================
    // DESACTIVAR ESCUDO
    // =========================================================

    void DesactivarEscudo()
    {
        shieldActive = false;

        shieldAttacking = false;

        shieldCoroutine = null;

        ultimoEstadoEscudo = -1;

        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.UpdateShield(
                false
            );
        }

        Debug.Log(
            "🛡️ ESCUDO TERMINÓ"
        );

        // =====================================================
        // MUY IMPORTANTE:
        // SACAR AL PLAYER DE CUALQUIER ANIMACIÓN DE ESCUDO
        // =====================================================

        if (anim != null)
        {
            SetBoolSiExiste(
                "Grounded",
                isGrounded
            );

            SetFloatSiExiste(
                "Speed",
                Mathf.Abs(
                    rb.linearVelocity.x
                )
            );

            SetFloatSiExiste(
                "VerticalSpeed",
                rb.linearVelocity.y
            );

            ForzarAnimacionNormalSiHaceFalta();
        }
    }

    // =========================================================
    // TIENE ESCUDO
    // =========================================================

    public bool TieneEscudo()
    {
        return shieldActive;
    }

    // =========================================================
    // MORIR EN EL AGUA (animación de ahogarse)
    // =========================================================

    public void MorirJugadorEnAgua()
    {
        if (isDead)
        {
            return;
        }

        if (sistemaVidas == null)
            sistemaVidas = FindFirstObjectByType<SistemaVidas>();
        if (sistemaVidas != null && !sistemaVidas.EstaMuerto())
        {
            sistemaVidas.MorirPorAgua();
            return;
        }
        if (LevelManager.Instance != null)
            LevelManager.Instance.RegistrarCausaMuerte(ImagenDerrotaUI.TipoMuerte.Agua);
        muerteEnAgua = true;

        // Muerte normal: detiene movimiento, congela, reproduce
        // la animación de ahogarse y muestra el Game Over después.
        MorirJugador();
    }

    // =========================================================
    // MORIR
    // =========================================================

    public void MorirJugador()
    {
        if (isDead)
        {
            return;
        }

        if (sistemaVidas == null)
            sistemaVidas = FindFirstObjectByType<SistemaVidas>();
        if (sistemaVidas != null && !sistemaVidas.EstaMuerto())
        {
            sistemaVidas.MuerteSinCausa();
            return;
        }
        isDead = true;
        if (LevelManager.Instance != null)
            LevelManager.Instance.IniciarSecuenciaDerrota();

        // Detener la música normal del gameplay.
        MusicaGameplay musica =
            FindFirstObjectByType<MusicaGameplay>();

        if (musica != null)
        {
            musica.DetenerMusica();
        }

        // Reproducir la música de muerte.
        AudioSource musicaMuerte =
            GameObject.Find("MusicaMuerte")
                ?.GetComponent<AudioSource>();

        if (musicaMuerte != null)
        {
            musicaMuerte.Play();
        }
        else
        {
            Debug.LogWarning(
                "No se encontró el AudioSource de MusicaMuerte."
            );
        }

        shieldActive = false;

        shieldAttacking = false;

        if (shieldCoroutine != null)
        {
            StopCoroutine(
                shieldCoroutine
            );

            shieldCoroutine = null;
        }

        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.UpdateShield(
                false
            );
        }

        subiendoEscalera = false;

        enParteSuperiorEscalera = false;

        terminandoEscalera = false;

        destinoEscalera = null;

        detectorActual = null;

        StopAllCoroutines();

        rb.linearVelocity =
            Vector2.zero;

        rb.angularVelocity =
            0f;

        rb.bodyType =
            RigidbodyType2D.Kinematic;

        rb.gravityScale =
            0f;

        rb.constraints =
            RigidbodyConstraints2D.FreezeAll;

        if (colliderDesactivadoEscalera)
        {
            col.enabled = true;

            colliderDesactivadoEscalera =
                false;
        }

        isCrouching = false;

        AplicarAlturaCollider(normalColliderHeight);

        col.offset =
            normalColliderOffset;

        // =====================================================
        // MUERTE EN EL AIRE: CAER HASTA LA PLATAFORMA
        // =====================================================
        // Si no está en el suelo (y no murió ahogado), en lugar
        // de quedarse flotando se le devuelve la gravedad y cae
        // en vertical hasta tocar la plataforma. Al aterrizar,
        // FixedUpdate lo congela por completo.

        if (
            caerAlMorirEnAire &&
            !muerteEnAgua &&
            !DetectGround()
        )
        {
            cayendoPorMuerte = true;

            inicioCaidaMuerte = Time.time;

            rb.bodyType =
                RigidbodyType2D.Dynamic;

            rb.gravityScale =
                gravedadOriginal;

            // Sin movimiento horizontal ni giro; solo cae.
            rb.constraints =
                RigidbodyConstraints2D.FreezePositionX |
                RigidbodyConstraints2D.FreezeRotation;

            rb.linearVelocity =
                Vector2.zero;
        }

        ReproducirAnimacionMuerte();

        StartCoroutine(
            MostrarGameOverDespuesDeMuerte()
        );
    }

    // =========================================================
    // MUERTE ANIMATOR
    // =========================================================

    void ReproducirAnimacionMuerte()
    {
        if (anim == null)
        {
            return;
        }

        ResetearParametroSiExiste(
            "Attack"
        );

        ResetearParametroSiExiste(
            "ShieldAttack"
        );

        ResetearParametroSiExiste(
            "Jump"
        );

        SetBoolSiExiste(
            "Crouch",
            false
        );

        SetBoolSiExiste(
            "Grounded",
            false
        );

        SetFloatSiExiste(
            "Speed",
            0f
        );

        SetFloatSiExiste(
            "VerticalSpeed",
            0f
        );

        SetSubiendo(false);

        if (muerteEnAgua)
        {
            ReproducirAnimacionAhogado();
            return;
        }

        if (
            TieneParametro(
                nombreAnimacionMuerte,
                AnimatorControllerParameterType.Trigger
            )
        )
        {
            anim.ResetTrigger(
                nombreAnimacionMuerte
            );

            anim.SetTrigger(
                nombreAnimacionMuerte
            );
        }

        int hashMuerte =
            Animator.StringToHash(
                "Base Layer." +
                nombreAnimacionMuerte
            );

        if (
            anim.HasState(
                0,
                hashMuerte
            )
        )
        {
            ReproducirAnimatorDiagnosticado(
                hashMuerte,
                0,
                0f
            );

            EvaluarAnimatorDiagnosticado(0f);
        }
    }

    // =========================================================
    // ANIMACIÓN DE AHOGARSE
    // =========================================================

    bool ReproducirAnimacionAhogado()
    {
        if (anim == null)
        {
            return false;
        }

        int hashAhogado =
            Animator.StringToHash(
                "Base Layer." +
                nombreEstadoAhogado
            );

        if (!anim.HasState(0, hashAhogado))
        {
            Debug.LogWarning(
                "⚠️ No existe el estado '" +
                nombreEstadoAhogado +
                "' en el Animator. Configura Omalley_Ahogado; no se sustituye por muerte normal."
            );

            return false;
        }

        // Evita que el trigger Muerte active otra animación
        ResetearParametroSiExiste(
            nombreAnimacionMuerte
        );

        ReproducirAnimatorDiagnosticado(
            hashAhogado,
            0,
            0f
        );

        EvaluarAnimatorDiagnosticado(0f);

        return true;
    }

    // =========================================================
    // GAME OVER
    // =========================================================

    IEnumerator MostrarGameOverDespuesDeMuerte()
    {
        float espera =
            muerteEnAgua
                ? tiempoAhogadoAntesDeGameOver
                : tiempoMuerteAntesDeGameOver;

        yield return null; // Permitir que el Animator procese el trigger.
        if (anim != null)
        {
            AnimatorStateInfo estado = anim.IsInTransition(0)
                ? anim.GetNextAnimatorStateInfo(0) : anim.GetCurrentAnimatorStateInfo(0);
            if (estado.IsName(nombreAnimacionMuerte) || estado.IsName(nombreEstadoAhogado))
            {
                float velocidad = Mathf.Abs(anim.speed * estado.speed * estado.speedMultiplier);
                if (velocidad > 0f)
                    espera = Mathf.Max(espera, estado.length / velocidad);
            }
        }
        yield return new WaitForSecondsRealtime(espera);

        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.PlayerDied();
        }
    }

    // =========================================================
    // AUXILIARES
    // =========================================================

    bool TieneParametro(
        string nombre,
        AnimatorControllerParameterType tipo
    )
    {
        if (anim == null)
        {
            return false;
        }

        foreach (
            AnimatorControllerParameter parametro
            in anim.parameters
        )
        {
            if (
                parametro.name == nombre &&
                parametro.type == tipo
            )
            {
                return true;
            }
        }

        return false;
    }

    void SetBoolSiExiste(
        string nombre,
        bool valor
    )
    {
        if (
            TieneParametro(
                nombre,
                AnimatorControllerParameterType.Bool
            )
        )
        {
            anim.SetBool(
                nombre,
                valor
            );
        }
    }

    void SetFloatSiExiste(
        string nombre,
        float valor
    )
    {
        if (
            TieneParametro(
                nombre,
                AnimatorControllerParameterType.Float
            )
        )
        {
            anim.SetFloat(
                nombre,
                valor
            );
        }
    }

    void ResetearParametroSiExiste(
        string nombre
    )
    {
        if (
            TieneParametro(
                nombre,
                AnimatorControllerParameterType.Trigger
            )
        )
        {
            anim.ResetTrigger(
                nombre
            );
        }
    }

    // =========================================================
    // ESTADOS
    // =========================================================

    public bool EstaMuerto()
    {
        return isDead;
    }

    // =========================================================
    // TRIGGER ESCALERA
    // =========================================================

    void OnTriggerExit2D(
        Collider2D other
    )
    {
        if (
            other.CompareTag(
                "Escalera"
            )
        )
        {
            Debug.Log(
                "🟢 PLAYER SALIÓ DEL TRIGGER DE ESCALERA."
            );
        }
    }

    // =========================================================
    // PISAR ENEMIGOS (AUXILIARES)
    // =========================================================

    // Devuelve true si el collider con el que chocamos es un
    // enemigo (serpiente, cangrejo o cualquier EnemyBase).
    bool EsEnemigo(Collision2D collision)
    {
        if (collision == null || collision.collider == null)
        {
            return false;
        }

        if (collision.gameObject.CompareTag("Enemy"))
        {
            return true;
        }

        if (collision.collider.GetComponentInParent<Serpiente>() != null)
        {
            return true;
        }

        if (collision.collider.GetComponentInParent<Cangrejo>() != null)
        {
            return true;
        }

        if (collision.collider.GetComponentInParent<EnemyBase>() != null)
        {
            return true;
        }

        return false;
    }

    // Devuelve true si el contacto es por ARRIBA del enemigo
    // (el jugador está parado o cayendo encima).
    bool ContactoDesdeArriba(Collision2D collision)
    {
        for (int i = 0; i < collision.contactCount; i++)
        {
            if (collision.GetContact(i).normal.y > 0.5f)
            {
                return true;
            }
        }

        return false;
    }

    // Rebota al jugador UNA sola vez hacia arriba (conservando su
    // velocidad horizontal) y deja de chocar con ese enemigo para
    // poder atravesarlo, así no rebota como pelota.
    void RebotarSobreEnemigo(Collision2D collision)
    {
        if (Time.time < proximoReboteEnemigo)
        {
            return;
        }

        proximoReboteEnemigo = Time.time + 0.3f;

        rb.linearVelocity =
            new Vector2(
                rb.linearVelocity.x,
                fuerzaReboteEnemigo
            );

        // Dejar de chocar con este enemigo hasta que el jugador
        // ya no esté encima de él.
        if (collision.collider != null)
        {
            StartCoroutine(
                IgnorarEnemigoTemporalmente(
                    collision.collider
                )
            );
        }

        Debug.Log(
            "🦘 REBOTE SOBRE ENEMIGO"
        );
    }

    // Ignora la colisión con el enemigo pisado. Se reactiva
    // cuando ya pasó el tiempo mínimo y el jugador ya no está
    // horizontalmente encima del enemigo (con un tope de 3 s).
    IEnumerator IgnorarEnemigoTemporalmente(
        Collider2D enemigoCol
    )
    {
        if (enemigoCol == null || col == null)
        {
            yield break;
        }

        Physics2D.IgnoreCollision(
            col,
            enemigoCol,
            true
        );

        float inicio = Time.time;

        yield return new WaitForSeconds(
            tiempoMinimoIgnorarEnemigo
        );

        while (
            enemigoCol != null &&
            col != null &&
            !isDead &&
            Time.time - inicio < 3f
        )
        {
            Bounds jugadorBounds = LimitesExteriores(col);
            Bounds enemigoBounds = enemigoCol.bounds;

            bool encimaHorizontalmente =
                jugadorBounds.max.x > enemigoBounds.min.x &&
                jugadorBounds.min.x < enemigoBounds.max.x;

            if (!encimaHorizontalmente)
            {
                break;
            }

            yield return null;
        }

        if (enemigoCol != null && col != null)
        {
            Physics2D.IgnoreCollision(
                col,
                enemigoCol,
                false
            );
        }
    }

    // =========================================================
    // COLISIONES
    // =========================================================

    void OnCollisionEnter2D(
        Collision2D collision
    )
    {
        if (
            isDead ||
            subiendoEscalera
        )
        {
            return;
        }

        // Caer encima de un enemigo: rebotar (y opcionalmente
        // no recibir daño).
        if (
            rebotarSobreEnemigos &&
            EsEnemigo(collision) &&
            ContactoDesdeArriba(collision)
        )
        {
            RebotarSobreEnemigo(collision);

            if (pisarEnemigoNoHaceDano)
            {
                return;
            }
        }

        if (
            collision.gameObject.CompareTag(
                "Enemy"
            ) ||
            collision.gameObject.CompareTag(
                "Hazard"
            )
        )
        {
            // Estos enemigos ya aplican su ataque desde su propio script.
            // No agregar un segundo golpe por el contacto fisico.
            Collider2D origen = collision.collider;
            if (origen.GetComponentInParent<CangrejoMovimiento>() != null ||
                origen.GetComponentInParent<Serpiente>() != null ||
                origen.GetComponentInParent<SerpientePerseguidora>() != null ||
                origen.GetComponentInParent<PirataPatrulla>() != null ||
                origen.GetComponentInParent<Obstacle>() != null)
                return;

            if (origen.GetComponentInParent<Cangrejo>() != null)
                TakeDamage(ImagenDerrotaUI.TipoMuerte.Cangrejo);
            else if (origen.GetComponentInParent<PirataVida>() != null)
                TakeDamage(ImagenDerrotaUI.TipoMuerte.Pirata);
            else
                TakeDamage(); // Hazard por si solo no identifica una estructura.
        }
    }

    // Si el jugador se queda parado encima de un enemigo,
    // se le saca de ahí.
    void OnCollisionStay2D(
        Collision2D collision
    )
    {
        if (
            isDead ||
            subiendoEscalera ||
            !rebotarSobreEnemigos
        )
        {
            return;
        }

        if (
            EsEnemigo(collision) &&
            ContactoDesdeArriba(collision)
        )
        {
            RebotarSobreEnemigo(collision);
        }
    }

    // =========================================================
    // GIZMOS
    // =========================================================

    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color =
                Color.yellow;

            Gizmos.DrawWireSphere(
                groundCheck.position,
                groundCheckRadius
            );
        }

        // Rayos de detección de suelo (pies).
        BoxCollider2D colGizmo =
            GetComponent<BoxCollider2D>();

        if (colGizmo != null)
        {
            Bounds limites = LimitesExteriores(colGizmo);

            float mitadAncho =
                limites.extents.x * 0.9f;

            float origenY =
                limites.min.y + 0.05f;

            Gizmos.color = Color.green;

            for (int i = 0; i < fraccionesRayos.Length; i++)
            {
                Vector3 origen =
                    new Vector3(
                        limites.center.x +
                        mitadAncho * fraccionesRayos[i],
                        origenY,
                        0f
                    );

                Gizmos.DrawLine(
                    origen,
                    origen +
                    Vector3.down *
                    (0.05f + distanciaSuelo)
                );
            }
        }

        if (attackPoint != null)
        {
            Gizmos.color =
                Color.red;

            Gizmos.DrawWireSphere(
                attackPoint.position,
                attackRange
            );
        }

        if (destinoEscalera != null)
        {
            Gizmos.color =
                Color.cyan;

            Gizmos.DrawWireSphere(
                destinoEscalera.position,
                0.12f
            );

            Vector3 posicionFinal =
                ObtenerPosicionFinalEscalera(
                    destinoEscalera
                );

            Gizmos.color =
                Color.magenta;

            Gizmos.DrawWireSphere(
                posicionFinal,
                0.12f
            );

            Gizmos.DrawLine(
                transform.position,
                posicionFinal
            );
        }
    }
}
