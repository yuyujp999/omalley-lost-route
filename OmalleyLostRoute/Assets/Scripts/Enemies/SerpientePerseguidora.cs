using UnityEngine;

public class SerpientePerseguidora : EnemyBase
{
    // =========================================================
    // DETECCIÓN DEL JUGADOR
    // =========================================================

    [Header("DETECCIÓN DEL JUGADOR")]
    public float distanciaDeteccion = 5f;

    // =========================================================
    // MOVIMIENTO
    // =========================================================

    [Header("MOVIMIENTO")]
    public float velocidad = 1.5f;

    // =========================================================
    // ATAQUE
    // =========================================================

    [Header("ATAQUE")]
    public float distanciaAtaque = 1.5f;
    public int dano = 1;
    public float tiempoEntreAtaques = 1.5f;

    // =========================================================
    // ANIMACIÓN
    // =========================================================

    [Header("ANIMACIÓN")]
    public string parametroMovimiento = "Mover";
    public string parametroAtaque = "Atacar";

    // =========================================================
    // REFERENCIAS
    // =========================================================

    private Transform jugador;
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    private float siguienteAtaque = 0f;

    // =========================================================
    // INICIO
    // =========================================================

    void Start()
    {
        // -----------------------------------------------------
        // BUSCAR ANIMATOR
        // -----------------------------------------------------

        animator = GetComponentInChildren<Animator>();

        if (animator == null)
        {
            Debug.LogError(
                "❌ SERPIENTE PERSEGUIDORA: No se encontró Animator."
            );
        }

        // -----------------------------------------------------
        // BUSCAR SPRITE RENDERER
        // -----------------------------------------------------

        spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        if (spriteRenderer == null)
        {
            Debug.LogError(
                "❌ SERPIENTE PERSEGUIDORA: No se encontró SpriteRenderer."
            );
        }

        // -----------------------------------------------------
        // BUSCAR PLAYER
        // -----------------------------------------------------

        GameObject playerObj =
            GameObject.FindGameObjectWithTag("Player");

        if (playerObj != null)
        {
            jugador = playerObj.transform;

            Debug.Log(
                "🐍 Serpiente perseguidora encontró al Player."
            );
        }
        else
        {
            Debug.LogWarning(
                "⚠️ SERPIENTE PERSEGUIDORA: No se encontró Player con Tag 'Player'."
            );
        }

        // -----------------------------------------------------
        // EMPEZAR EN REPOSO
        // -----------------------------------------------------

        CambiarAnimacionMovimiento(false);
    }

    // =========================================================
    // UPDATE
    // =========================================================

    void Update()
    {
        // -----------------------------------------------------
        // SI ESTÁ MUERTA
        // -----------------------------------------------------

        if (EstaMuerto())
        {
            return;
        }

        // -----------------------------------------------------
        // SI NO HAY PLAYER
        // -----------------------------------------------------

        if (jugador == null)
        {
            CambiarAnimacionMovimiento(false);
            return;
        }

        // -----------------------------------------------------
        // CALCULAR DISTANCIA
        // -----------------------------------------------------

        float distancia = Vector2.Distance(
            transform.position,
            jugador.position
        );

        // =====================================================
        // PLAYER ESTÁ LEJOS
        // =====================================================

        if (distancia > distanciaDeteccion)
        {
            CambiarAnimacionMovimiento(false);

            return;
        }

        // =====================================================
        // PLAYER ESTÁ CERCA PARA ATACAR
        // =====================================================

        if (distancia <= distanciaAtaque)
        {
            CambiarAnimacionMovimiento(false);

            Atacar();

            return;
        }

        // =====================================================
        // PLAYER ESTÁ DENTRO DEL RANGO DE DETECCIÓN
        // → PERSEGUIR
        // =====================================================

        MoverHaciaJugador();
    }

    // =========================================================
    // MOVIMIENTO HACIA EL PLAYER
    // =========================================================

    void MoverHaciaJugador()
    {
        // -----------------------------------------------------
        // SABER HACIA QUÉ LADO ESTÁ EL PLAYER
        // -----------------------------------------------------

        float diferenciaX =
            jugador.position.x - transform.position.x;

        // -----------------------------------------------------
        // SI EL PLAYER ESTÁ A LA DERECHA
        // -----------------------------------------------------

        if (diferenciaX > 0.05f)
        {
            // Mover hacia la derecha
            transform.Translate(
                Vector2.right *
                velocidad *
                Time.deltaTime
            );

            // Mirar hacia la derecha
            GirarVisual(true);

            // Activar animación de movimiento
            CambiarAnimacionMovimiento(true);
        }

        // -----------------------------------------------------
        // SI EL PLAYER ESTÁ A LA IZQUIERDA
        // -----------------------------------------------------

        else if (diferenciaX < -0.05f)
        {
            // Mover hacia la izquierda
            transform.Translate(
                Vector2.left *
                velocidad *
                Time.deltaTime
            );

            // Mirar hacia la izquierda
            GirarVisual(false);

            // Activar animación de movimiento
            CambiarAnimacionMovimiento(true);
        }

        // -----------------------------------------------------
        // ESTÁ PRÁCTICAMENTE EN EL MISMO X
        // -----------------------------------------------------

        else
        {
            CambiarAnimacionMovimiento(false);
        }
    }

    // =========================================================
    // ANIMACIÓN DE MOVIMIENTO
    // =========================================================

    void CambiarAnimacionMovimiento(bool mover)
    {
        if (animator == null)
        {
            return;
        }

        animator.SetBool(
            parametroMovimiento,
            mover
        );
    }

    // =========================================================
    // GIRAR SERPIENTE
    // =========================================================

    void GirarVisual(bool mirandoDerecha)
    {
        if (spriteRenderer == null)
        {
            return;
        }

        // IMPORTANTE:
        // Tu serpiente originalmente mira hacia la IZQUIERDA.
        //
        // Izquierda = flipX false
        // Derecha   = flipX true

        if (mirandoDerecha)
        {
            spriteRenderer.flipX = true;
        }
        else
        {
            spriteRenderer.flipX = false;
        }
    }

    // =========================================================
    // ATAQUE
    // =========================================================

    void Atacar()
    {
        // -----------------------------------------------------
        // EVITAR ATACAR DEMASIADO RÁPIDO
        // -----------------------------------------------------

        if (Time.time < siguienteAtaque)
        {
            return;
        }

        // -----------------------------------------------------
        // COOLDOWN
        // -----------------------------------------------------

        siguienteAtaque =
            Time.time + tiempoEntreAtaques;

        // -----------------------------------------------------
        // ANIMACIÓN DE ATAQUE
        // -----------------------------------------------------

        if (animator != null)
        {
            animator.SetTrigger(
                parametroAtaque
            );
        }

        // -----------------------------------------------------
        // HACER DAÑO
        // -----------------------------------------------------

        SistemaVidas vidas =
            FindFirstObjectByType<SistemaVidas>();

        if (vidas != null)
        {
            vidas.RecibirDano(dano);

            Debug.Log(
                "🐍 Serpiente perseguidora atacó. Daño: "
                + dano
            );
        }
        else
        {
            Debug.LogError(
                "❌ SERPIENTE PERSEGUIDORA: No encontró SistemaVidas."
            );
        }
    }

    // =========================================================
    // RECIBIR GOLPE DEL MACHETE
    // =========================================================

    public void RecibirGolpe()
    {
        // -----------------------------------------------------
        // SI ESTÁ MUERTA
        // -----------------------------------------------------

        if (EstaMuerto())
        {
            return;
        }

        Debug.Log(
            "⚔️🐍 ¡SERPIENTE PERSEGUIDORA RECIBIÓ GOLPE!"
        );

        // -----------------------------------------------------
        // QUITAR VIDA
        // -----------------------------------------------------

        vida--;

        Debug.Log(
            "🐍 Vida de serpiente perseguidora: "
            + vida
        );

        // -----------------------------------------------------
        // COMPROBAR MUERTE
        // -----------------------------------------------------

        if (vida <= 0)
        {
            Debug.Log(
                "💀🐍 ¡SERPIENTE PERSEGUIDORA MURIÓ!"
            );

            Die();
        }
    }
}