using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BoxCollider2D))]
public class PlayerController : MonoBehaviour
{
    // =========================================================
    // MOVIMIENTO
    // =========================================================

    [Header("Movimiento")]
    public float runSpeed = 5f;
    public float jumpForce = 9f;

    // =========================================================
    // SUELO
    // =========================================================

    [Header("Suelo")]
    public LayerMask groundLayer;
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;

    // =========================================================
    // LÍMITE
    // =========================================================

    [Header("Límite del escenario")]
    public float minX = -31.5f;

    // =========================================================
    // AGACHARSE
    // =========================================================

    [Header("Agacharse")]
    public float crouchColliderHeight = 0.5f;

    private float normalColliderHeight;
    private Vector2 normalColliderOffset;
    private bool isCrouching = false;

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

    private bool subiendoEscalera = false;

    private Transform destinoEscalera;

    private float velocidadEscalera;

    private bool colliderDesactivadoEscalera = false;

    private RigidbodyType2D tipoOriginalRigidbody;

    private float gravedadOriginal;

    private bool terminandoEscalera = false;

    private DetectorEscalera detectorActual;

    private bool enParteSuperiorEscalera = false;

    private int indiceParametroSubiendo = -1;

    private RigidbodyConstraints2D restriccionesOriginales;

    // =========================================================
    // AWAKE
    // =========================================================

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        col = GetComponent<BoxCollider2D>();

        anim = GetComponent<Animator>();

        if (anim == null)
        {
            anim = GetComponentInChildren<Animator>();
        }

        normalColliderHeight = col.size.y;

        normalColliderOffset = col.offset;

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

    void BuscarParametroEscalera()
    {
        indiceParametroSubiendo = -1;

        if (anim == null)
        {
            return;
        }

        foreach (
            AnimatorControllerParameter parametro
            in anim.parameters
        )
        {
            if (
                parametro.name == "SubiendoEscalera" &&
                parametro.type ==
                AnimatorControllerParameterType.Bool
            )
            {
                indiceParametroSubiendo = 0;
                return;
            }

            if (
                parametro.name == "Subiendo" &&
                parametro.type ==
                AnimatorControllerParameterType.Bool
            )
            {
                indiceParametroSubiendo = 1;
            }
        }
    }

    void SetSubiendo(bool valor)
    {
        if (anim == null)
        {
            return;
        }

        if (
            TieneParametro(
                "SubiendoEscalera",
                AnimatorControllerParameterType.Bool
            )
        )
        {
            anim.SetBool(
                "SubiendoEscalera",
                valor
            );
        }
        else if (
            TieneParametro(
                "Subiendo",
                AnimatorControllerParameterType.Bool
            )
        )
        {
            anim.SetBool(
                "Subiendo",
                valor
            );
        }
    }

    // =========================================================
    // UPDATE
    // =========================================================

    void Update()
    {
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
            Input.GetAxisRaw("Horizontal");

        float movimiento =
            movimientoTeclado != 0f
                ? movimientoTeclado
                : movimientoControl;

        rb.linearVelocity =
            new Vector2(
                movimiento * runSpeed,
                rb.linearVelocity.y
            );

        // =====================================================
        // LÍMITE
        // =====================================================

        Vector3 posicion =
            transform.position;

        if (posicion.x < minX)
        {
            posicion.x = minX;

            transform.position = posicion;

            if (rb.linearVelocity.x < 0f)
            {
                rb.linearVelocity =
                    new Vector2(
                        0f,
                        rb.linearVelocity.y
                    );
            }
        }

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
            Input.GetButtonDown("Jump")
        )
        {
            IntentarSaltar();
        }

        // =====================================================
        // AGACHARSE
        // =====================================================

        bool crouchInput =
            Input.GetKey(KeyCode.S) ||
            Input.GetKey(KeyCode.JoystickButton1);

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
            isCrouching
        )
        {
            Levantarse();
        }

        // =====================================================
        // ATAQUE
        // =====================================================

        if (
            (
                Input.GetKeyDown(KeyCode.Q) ||
                Input.GetKeyDown(KeyCode.JoystickButton2)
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
        if (
            anim == null ||
            isDead ||
            subiendoEscalera
        )
        {
            return;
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
            anim.Play(
                estadoDestino,
                0,
                0f
            );

            anim.Update(0f);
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

        anim.Play(
            nombreEstado,
            0,
            0f
        );

        anim.Update(0f);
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

        terminandoEscalera = false;

        enParteSuperiorEscalera = false;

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

            anim.Update(0f);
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

        if (distancia <= 0.03f)
        {
            transform.position =
                destino;

            TerminarSubidaEscalera();
        }
    }

    void TerminarSubidaEscalera()
    {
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

            anim.Update(0f);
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

        col.size =
            new Vector2(
                col.size.x,
                crouchColliderHeight
            );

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

    void Levantarse()
    {
        if (isDead)
        {
            return;
        }

        isCrouching = false;

        col.size =
            new Vector2(
                col.size.x,
                normalColliderHeight
            );

        col.offset =
            normalColliderOffset;

        SetBoolSiExiste(
            "Crouch",
            false
        );
    }

    // =========================================================
    // SUELO
    // =========================================================

    bool DetectGround()
    {
        if (groundCheck == null)
        {
            return false;
        }

        Collider2D[] objetos =
            Physics2D.OverlapCircleAll(
                groundCheck.position,
                groundCheckRadius,
                groundLayer
            );

        foreach (
            Collider2D objeto
            in objetos
        )
        {
            if (objeto == null)
            {
                continue;
            }

            if (objeto == col)
            {
                continue;
            }

            Vector2 punto =
                objeto.ClosestPoint(
                    groundCheck.position
                );

            float diferenciaVertical =
                groundCheck.position.y -
                punto.y;

            if (
                diferenciaVertical >= -0.1f &&
                diferenciaVertical <=
                groundCheckRadius + 0.2f
            )
            {
                return true;
            }
        }

        return false;
    }

    // =========================================================
    // ATAQUE
    // =========================================================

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
                    anim.Play(
                        ESCUDO_ATAQUE,
                        0,
                        0f
                    );

                    anim.Update(0f);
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

    public void TakeDamage()
    {
        if (
            isDead ||
            isInvulnerable
        )
        {
            return;
        }

        // ESCUDO BLOQUEA TODO
        if (shieldActive)
        {
            Debug.Log(
                "🛡️ ATAQUE BLOQUEADO POR EL ESCUDO"
            );

            return;
        }

        if (subiendoEscalera)
        {
            return;
        }

        if (sistemaVidas == null)
        {
            sistemaVidas =
                FindFirstObjectByType<SistemaVidas>();
        }

        if (sistemaVidas == null)
        {
            return;
        }

        sistemaVidas.RecibirDano(1);

        if (!sistemaVidas.EstaMuerto())
        {
            StartCoroutine(
                InvulnerabilityFrames()
            );
        }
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

            anim.Update(0f);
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

        isDead = true;

            MusicaGameplay musica =
        FindFirstObjectByType<MusicaGameplay>();

    if (musica != null)
    {
        musica.DetenerMusica();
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

        col.size =
            new Vector2(
                col.size.x,
                normalColliderHeight
            );

        col.offset =
            normalColliderOffset;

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

        if (muerteEnAgua && ReproducirAnimacionAhogado())
        {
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
            anim.Play(
                hashMuerte,
                0,
                0f
            );

            anim.Update(0f);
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
                "' en el Animator. Se usa la animación de muerte normal."
            );

            return false;
        }

        // Evita que el trigger Muerte active otra animación
        ResetearParametroSiExiste(
            nombreAnimacionMuerte
        );

        anim.Play(
            hashAhogado,
            0,
            0f
        );

        anim.Update(0f);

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

        yield return new WaitForSecondsRealtime(
            espera
        );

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

        if (
            collision.gameObject.CompareTag(
                "Enemy"
            ) ||
            collision.gameObject.CompareTag(
                "Hazard"
            )
        )
        {
            TakeDamage();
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