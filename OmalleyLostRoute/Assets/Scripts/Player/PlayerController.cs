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
    // LÍMITE DEL ESCENARIO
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
    // SISTEMA DE VIDAS
    // =========================================================

    [Header("Sistema de vidas")]
    public SistemaVidas sistemaVidas;

    // =========================================================
    // MUERTE
    // =========================================================

    [Header("Animación de muerte")]
    public string nombreAnimacionMuerte = "Muerte";

    [Tooltip("Tiempo que se espera antes de mostrar el panel de Game Over.")]
    public float tiempoMuerteAntesDeGameOver = 1.2f;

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

    // =========================================================
    // PARTE SUPERIOR
    // =========================================================

    private bool enParteSuperiorEscalera = false;

    // =========================================================
    // ANIMACIÓN ESCALERA
    // =========================================================

    private int indiceParametroSubiendo = -1;

    // =========================================================
    // RIGIDBODY ORIGINAL
    // =========================================================

    private RigidbodyConstraints2D restriccionesOriginales;

    // =========================================================
    // AWAKE
    // =========================================================

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        col = GetComponent<BoxCollider2D>();

        // Primero intenta encontrar Animator en el mismo objeto.
        anim = GetComponent<Animator>();

        // Si no está aquí, busca en hijos.
        if (anim == null)
        {
            anim = GetComponentInChildren<Animator>();
        }

        normalColliderHeight = col.size.y;

        normalColliderOffset = col.offset;

        gravedadOriginal = rb.gravityScale;

        tipoOriginalRigidbody = rb.bodyType;

        restriccionesOriginales = rb.constraints;

        // Buscar automáticamente SistemaVidas
        if (sistemaVidas == null)
        {
            sistemaVidas = FindFirstObjectByType<SistemaVidas>();
        }

        BuscarParametroEscalera();

        Debug.Log(
            "🟢 PLAYER CONTROLLER INICIADO: " +
            gameObject.name
        );

        if (anim == null)
        {
            Debug.LogError(
                "❌ PlayerController NO encontró Animator. " +
                "Pon el Animator en el Player o en un hijo."
            );
        }
        else
        {
            Debug.Log(
                "🟢 Animator encontrado correctamente: " +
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

        if (sistemaVidas == null)
        {
            Debug.LogError(
                "❌ NO SE ENCONTRÓ SistemaVidas EN LA ESCENA."
            );
        }
    }

    // =========================================================
    // ALTURA DE SALIDA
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
    // BUSCAR PARÁMETRO ESCALERA
    // =========================================================

    void BuscarParametroEscalera()
    {
        indiceParametroSubiendo = -1;

        if (anim == null)
        {
            return;
        }

        AnimatorControllerParameter[] parametros =
            anim.parameters;

        // Buscar SubiendoEscalera
        for (int i = 0; i < parametros.Length; i++)
        {
            if (
                parametros[i].name == "SubiendoEscalera" &&
                parametros[i].type ==
                AnimatorControllerParameterType.Bool
            )
            {
                indiceParametroSubiendo = i;

                Debug.Log(
                    "🟢 Parámetro encontrado: SubiendoEscalera"
                );

                return;
            }
        }

        // Buscar Subiendo
        for (int i = 0; i < parametros.Length; i++)
        {
            if (
                parametros[i].name == "Subiendo" &&
                parametros[i].type ==
                AnimatorControllerParameterType.Bool
            )
            {
                indiceParametroSubiendo = i;

                Debug.Log(
                    "🟢 Parámetro encontrado: Subiendo"
                );

                return;
            }
        }

        Debug.LogWarning(
            "⚠️ No existe el parámetro SubiendoEscalera ni Subiendo."
        );
    }

    // =========================================================
    // CAMBIAR ESTADO ESCALERA
    // =========================================================

    void SetSubiendo(bool valor)
    {
        if (anim == null)
        {
            return;
        }

        if (indiceParametroSubiendo < 0)
        {
            return;
        }

        string nombre =
            anim.parameters[indiceParametroSubiendo].name;

        anim.SetBool(nombre, valor);
    }

    // =========================================================
    // UPDATE
    // =========================================================

    void Update()
    {
        // =====================================================
        // MUERTO
        // =====================================================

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
        // LÍMITE IZQUIERDO
        // =====================================================

        Vector3 posicion =
            transform.position;

        if (posicion.x < minX)
        {
            posicion.x = minX;

            transform.position =
                posicion;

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

        Debug.Log(
            "🟢 SALTO: Intentando saltar."
        );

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
            anim.SetTrigger("Jump");

            anim.SetBool(
                "Grounded",
                false
            );

            anim.SetFloat(
                "VerticalSpeed",
                jumpForce
            );
        }
    }

    // =========================================================
    // ANIMACIONES
    // =========================================================

    void ActualizarAnimaciones(float movimiento)
    {
        if (anim == null)
        {
            return;
        }

        if (isDead)
        {
            return;
        }

        if (subiendoEscalera)
        {
            SetSubiendo(true);

            anim.SetBool(
                "Grounded",
                false
            );

            anim.SetFloat(
                "Speed",
                0f
            );

            anim.SetFloat(
                "VerticalSpeed",
                0f
            );

            return;
        }

        SetSubiendo(false);

        anim.SetBool(
            "Grounded",
            isGrounded
        );

        anim.SetFloat(
            "VerticalSpeed",
            rb.linearVelocity.y
        );

        float velocidadAnimacion =
            Mathf.Abs(rb.linearVelocity.x);

        if (Mathf.Abs(movimiento) < 0.01f)
        {
            velocidadAnimacion = 0f;
        }

        anim.SetFloat(
            "Speed",
            velocidadAnimacion
        );
    }

    // =========================================================
    // COMENZAR ESCALERA
    // =========================================================

    public void ComenzarSubirEscalera(
        Transform destino,
        float velocidad,
        DetectorEscalera detector
    )
    {
        if (isDead)
        {
            return;
        }

        if (subiendoEscalera)
        {
            return;
        }

        if (destino == null)
        {
            Debug.LogError(
                "❌ FinEscalera es NULL."
            );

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
            anim.SetBool(
                "Grounded",
                false
            );

            anim.SetBool(
                "Crouch",
                false
            );

            anim.SetFloat(
                "Speed",
                0f
            );

            anim.SetFloat(
                "VerticalSpeed",
                0f
            );

            SetSubiendo(true);

            anim.Update(0f);
        }
    }

    // =========================================================
    // COMPATIBILIDAD ESCALERA
    // =========================================================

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

    // =========================================================
    // ACTUALIZAR ESCALERA
    // =========================================================

    void ActualizarSubidaEscalera()
    {
        if (isDead)
        {
            return;
        }

        if (!subiendoEscalera)
        {
            return;
        }

        SetSubiendo(true);

        if (anim != null)
        {
            anim.SetBool(
                "Grounded",
                false
            );

            anim.SetFloat(
                "Speed",
                0f
            );

            anim.SetFloat(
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

    // =========================================================
    // TERMINAR ESCALERA
    // =========================================================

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

            anim.SetBool(
                "Grounded",
                true
            );

            anim.SetFloat(
                "Speed",
                0f
            );

            anim.SetFloat(
                "VerticalSpeed",
                0f
            );

            anim.Update(0f);
        }

        StartCoroutine(
            FinalizarEstadoEscalera()
        );
    }

    // =========================================================
    // FINALIZAR ESCALERA
    // =========================================================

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

            anim.SetBool(
                "Grounded",
                true
            );

            anim.SetFloat(
                "Speed",
                0f
            );

            anim.SetFloat(
                "VerticalSpeed",
                0f
            );
        }

        terminandoEscalera = false;
    }

    // =========================================================
    // ESTÁ SUBIENDO
    // =========================================================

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

        if (anim != null)
        {
            anim.SetBool(
                "Crouch",
                true
            );
        }
    }

    // =========================================================
    // LEVANTARSE
    // =========================================================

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

        if (anim != null)
        {
            anim.SetBool(
                "Crouch",
                false
            );
        }
    }

    // =========================================================
    // DETECTAR SUELO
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

        foreach (Collider2D objeto in objetos)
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

        Debug.Log(
            "⚔️ ATAQUE DEL MACHETE"
        );

        if (anim != null)
        {
            anim.SetTrigger("Attack");
        }

        if (attackPoint == null)
        {
            Debug.LogError(
                "❌ ATTACK POINT NO ESTÁ ASIGNADO."
            );

            return;
        }

        Collider2D[] hits =
            Physics2D.OverlapCircleAll(
                attackPoint.position,
                attackRange
            );

        foreach (Collider2D hit in hits)
        {
            if (hit == null)
            {
                continue;
            }

            if (hit.transform.root == transform.root)
            {
                continue;
            }

            // =================================================
            // CANGREJO
            // =================================================

            Cangrejo cangrejo =
                hit.GetComponentInParent<Cangrejo>();

            if (cangrejo != null)
            {
                cangrejo.RecibirGolpe();

                return;
            }

            // =================================================
            // SERPIENTE
            // =================================================

            Serpiente serpiente =
                hit.GetComponentInParent<Serpiente>();

            if (serpiente != null)
            {
                serpiente.RecibirGolpe();

                return;
            }

            // =================================================
            // ENEMIGO BASE
            // =================================================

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
        if (isDead)
        {
            return;
        }

        if (isInvulnerable)
        {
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
            Debug.LogError(
                "❌ PlayerController no encontró SistemaVidas."
            );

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

    // =========================================================
    // INVULNERABILIDAD
    // =========================================================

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

        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.UpdateShield(true);
        }
    }

    // =========================================================
    // MORIR JUGADOR
    // =========================================================

    public void MorirJugador()
    {
        if (isDead)
        {
            return;
        }

        // =====================================================
        // BLOQUEAR JUGADOR
        // =====================================================

        isDead = true;

        Debug.Log(
            "💀💀💀 PLAYER CONTROLLER: JUGADOR MUERTO 💀💀💀"
        );

        // =====================================================
        // DETENER ESCALERA
        // =====================================================

        subiendoEscalera = false;

        enParteSuperiorEscalera = false;

        terminandoEscalera = false;

        destinoEscalera = null;

        detectorActual = null;

        // =====================================================
        // DETENER CORRUTINAS ANTERIORES
        // =====================================================

        StopAllCoroutines();

        // =====================================================
        // DETENER MOVIMIENTO
        // =====================================================

        rb.linearVelocity =
            Vector2.zero;

        rb.angularVelocity =
            0f;

        // =====================================================
        // BLOQUEAR FÍSICA
        // =====================================================

        rb.bodyType =
            RigidbodyType2D.Kinematic;

        rb.gravityScale =
            0f;

        rb.constraints =
            RigidbodyConstraints2D.FreezeAll;

        // =====================================================
        // RESTAURAR COLLIDER
        // =====================================================

        if (colliderDesactivadoEscalera)
        {
            col.enabled = true;

            colliderDesactivadoEscalera =
                false;
        }

        // =====================================================
        // CANCELAR AGACHADO
        // =====================================================

        isCrouching = false;

        col.size =
            new Vector2(
                col.size.x,
                normalColliderHeight
            );

        col.offset =
            normalColliderOffset;

        // =====================================================
        // ANIMACIÓN DE MUERTE
        // =====================================================

        ReproducirAnimacionMuerte();

        // =====================================================
        // ESPERAR ANTES DEL GAME OVER
        // =====================================================

        StartCoroutine(
            MostrarGameOverDespuesDeMuerte()
        );
    }

    // =========================================================
    // REPRODUCIR ANIMACIÓN DE MUERTE
    // =========================================================

    void ReproducirAnimacionMuerte()
    {
        if (anim == null)
        {
            Debug.LogError(
                "❌ NO SE ENCONTRÓ EL ANIMATOR DEL PLAYER."
            );

            return;
        }

        Debug.Log(
            "💀 Intentando reproducir animación: " +
            nombreAnimacionMuerte
        );

        // =====================================================
        // CANCELAR PARÁMETROS ANTERIORES
        // =====================================================

        ResetearParametroSiExiste(
            "Attack"
        );

        ResetearParametroSiExiste(
            "Jump"
        );

        // =====================================================
        // ESTADOS NEUTROS
        // =====================================================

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

        // =====================================================
        // TRIGGER MUERTE
        // =====================================================

        if (TieneParametro(
            nombreAnimacionMuerte,
            AnimatorControllerParameterType.Trigger
        ))
        {
            anim.ResetTrigger(
                nombreAnimacionMuerte
            );

            anim.SetTrigger(
                nombreAnimacionMuerte
            );

            Debug.Log(
                "💀 Trigger Muerte activado."
            );
        }
        else
        {
            Debug.LogWarning(
                "⚠️ No existe un Trigger llamado '" +
                nombreAnimacionMuerte +
                "' en el Animator."
            );
        }

        // =====================================================
        // FORZAR ESTADO SI EXISTE
        // =====================================================

        int hashMuerte =
            Animator.StringToHash(
                "Base Layer." +
                nombreAnimacionMuerte
            );

        if (anim.HasState(0, hashMuerte))
        {
            anim.Play(
                hashMuerte,
                0,
                0f
            );

            anim.Update(0f);

            Debug.Log(
                "💀 Estado de muerte encontrado y reproducido directamente."
            );
        }
        else
        {
            Debug.LogWarning(
                "⚠️ No se encontró el estado '" +
                nombreAnimacionMuerte +
                "' en Base Layer."
            );
        }
    }

    // =========================================================
    // MOSTRAR GAME OVER
    // =========================================================

    IEnumerator MostrarGameOverDespuesDeMuerte()
    {
        // IMPORTANTE:
        // usamos tiempo real para que funcione aunque
        // posteriormente LevelManager cambie Time.timeScale.

        yield return new WaitForSecondsRealtime(
            tiempoMuerteAntesDeGameOver
        );

        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.PlayerDied();
        }
        else
        {
            Debug.LogError(
                "❌ LevelManager.Instance es NULL."
            );
        }
    }

    // =========================================================
    // FUNCIONES AUXILIARES ANIMATOR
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
            anim.ResetTrigger(nombre);
        }
    }

    // =========================================================
    // COMPROBAR SI ESTÁ MUERTO
    // =========================================================

    public bool EstaMuerto()
    {
        return isDead;
    }

    // =========================================================
    // TRIGGER ESCALERA
    // =========================================================

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Escalera"))
        {
            Debug.Log(
                "🟢 PLAYER SALIÓ DEL TRIGGER DE ESCALERA."
            );
        }
    }

    // =========================================================
    // COLISIONES
    // =========================================================

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDead)
        {
            return;
        }

        if (subiendoEscalera)
        {
            return;
        }

        if (
            collision.gameObject.CompareTag("Enemy") ||
            collision.gameObject.CompareTag("Hazard")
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