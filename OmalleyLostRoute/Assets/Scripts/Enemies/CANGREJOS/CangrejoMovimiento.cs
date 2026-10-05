using UnityEngine;

public class CangrejoMovimiento : MonoBehaviour
{
    [Header("MOVIMIENTO")]
    public float velocidad = 1.5f;

    [Header("LÍMITES RELATIVOS")]
    [Tooltip("Distancia que puede caminar hacia la izquierda desde su posición inicial.")]
    public float limiteIzquierdo = -1f;

    [Tooltip("Distancia que puede caminar hacia la derecha desde su posición inicial.")]
    public float limiteDerecho = 2f;

    [Header("ATAQUE")]
    public float distanciaAtaque = 1.5f;
    public int dano = 1;
    public float cooldownAtaque = 2f;

    // Dirección de movimiento:
    // -1 = izquierda
    //  1 = derecha
    private int direccion = -1;

    private float proximoAtaque = 0f;

    private Transform jugador;

    // Objeto visual que tiene el Animator
    private Transform visual;

    private Animator animator;

    // SpriteRenderer del cangrejo
    private SpriteRenderer spriteRenderer;

    private SistemaVidas sistemaVidas;

    // Posición inicial del cangrejo
    private float posicionInicialX;

    // Límites calculados automáticamente
    private float limiteXIzquierdo;
    private float limiteXDerecho;


    // =========================================================
    // START
    // =========================================================

    void Start()
    {
        // -----------------------------------------------------
        // GUARDAR POSICIÓN INICIAL
        // -----------------------------------------------------

        posicionInicialX = transform.position.x;

        limiteXIzquierdo =
            posicionInicialX + limiteIzquierdo;

        limiteXDerecho =
            posicionInicialX + limiteDerecho;


        // -----------------------------------------------------
        // BUSCAR PLAYER
        // -----------------------------------------------------

        GameObject playerObj =
            GameObject.Find("Player");

        if (playerObj != null)
        {
            jugador = playerObj.transform;
        }
        else
        {
            Debug.LogError(
                "❌ " + gameObject.name +
                " no encontró al Player."
            );
        }


        // -----------------------------------------------------
        // BUSCAR ANIMATOR
        // -----------------------------------------------------

        animator =
            GetComponentInChildren<Animator>();

        if (animator != null)
        {
            // El visual es el objeto que contiene
            // el Animator del cangrejo.
            visual = animator.transform;
        }
        else
        {
            Debug.LogError(
                "❌ " + gameObject.name +
                " no encontró un Animator."
            );
        }


        // -----------------------------------------------------
        // BUSCAR SPRITE RENDERER
        // -----------------------------------------------------

        if (visual != null)
        {
            spriteRenderer =
                visual.GetComponent<SpriteRenderer>();

            if (spriteRenderer == null)
            {
                spriteRenderer =
                    visual.GetComponentInChildren<SpriteRenderer>();
            }
        }


        // -----------------------------------------------------
        // BUSCAR SISTEMA DE VIDAS
        // -----------------------------------------------------

        sistemaVidas =
            FindFirstObjectByType<SistemaVidas>();


        // -----------------------------------------------------
        // DIRECCIÓN INICIAL
        // -----------------------------------------------------

        direccion = -1;

        VoltearVisual();
    }


    // =========================================================
    // UPDATE
    // =========================================================

    void Update()
    {
        // -----------------------------------------------------
        // COMPROBAR QUE TENEMOS LO NECESARIO
        // -----------------------------------------------------

        if (jugador == null)
            return;

        if (animator == null)
            return;

        if (visual == null)
            return;


        // -----------------------------------------------------
        // DISTANCIA AL PLAYER
        // -----------------------------------------------------

        // IMPORTANTE:
        // Usamos visual.position porque tu estructura
        // del cangrejo tiene el visual como hijo.

        float distancia =
            Vector2.Distance(
                visual.position,
                jugador.position
            );


        // =====================================================
        // ATAQUE
        // =====================================================

        if (distancia <= distanciaAtaque)
        {
            // Primero mirar hacia el Player.
            GirarHaciaJugador();

            // Activar animación de ataque.
            animator.SetBool("Atacar", true);


            // -------------------------------------------------
            // HACER DAÑO
            // -------------------------------------------------

            if (Time.time >= proximoAtaque)
            {
                proximoAtaque =
                    Time.time + cooldownAtaque;

                if (sistemaVidas != null)
                {
                    sistemaVidas.RecibirDano(dano);
                }

                Debug.Log(
                    "🦀 " +
                    gameObject.name +
                    " atacó al Player. Daño: " +
                    dano
                );
            }

            // Mientras ataca NO caminar.
            return;
        }


        // =====================================================
        // NO ESTÁ ATACANDO
        // =====================================================

        animator.SetBool("Atacar", false);


        // =====================================================
        // MOVIMIENTO
        // =====================================================

        transform.Translate(
            Vector2.right *
            direccion *
            velocidad *
            Time.deltaTime
        );


        // =====================================================
        // LÍMITE IZQUIERDO
        // =====================================================

        if (transform.position.x <= limiteXIzquierdo)
        {
            transform.position =
                new Vector3(
                    limiteXIzquierdo,
                    transform.position.y,
                    transform.position.z
                );

            direccion = 1;

            VoltearVisual();
        }


        // =====================================================
        // LÍMITE DERECHO
        // =====================================================

        else if (transform.position.x >= limiteXDerecho)
        {
            transform.position =
                new Vector3(
                    limiteXDerecho,
                    transform.position.y,
                    transform.position.z
                );

            direccion = -1;

            VoltearVisual();
        }
    }


    // =========================================================
    // GIRAR HACIA EL PLAYER
    // =========================================================

    void GirarHaciaJugador()
    {
        if (jugador == null)
            return;

        if (visual == null)
            return;


        // -----------------------------------------------------
        // CALCULAR EN QUÉ LADO ESTÁ EL PLAYER
        // -----------------------------------------------------

        float diferenciaX =
            jugador.position.x -
            visual.position.x;


        // =====================================================
        // PLAYER ESTÁ A LA DERECHA
        // =====================================================

        if (diferenciaX > 0.05f)
        {
            direccion = 1;

            VoltearVisual();
        }


        // =====================================================
        // PLAYER ESTÁ A LA IZQUIERDA
        // =====================================================

        else if (diferenciaX < -0.05f)
        {
            direccion = -1;

            VoltearVisual();
        }
    }


    // =========================================================
    // VOLTEAR SPRITE
    // =========================================================

    void VoltearVisual()
    {
        if (spriteRenderer == null)
            return;


        // -----------------------------------------------------
        // DIRECCIÓN = DERECHA
        // -----------------------------------------------------

        if (direccion == 1)
        {
            spriteRenderer.flipX = true;
        }


        // -----------------------------------------------------
        // DIRECCIÓN = IZQUIERDA
        // -----------------------------------------------------

        else if (direccion == -1)
        {
            spriteRenderer.flipX = false;
        }
    }
}