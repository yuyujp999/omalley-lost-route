using UnityEngine;

public class Serpiente : EnemyBase
{
    // =========================================================
    // DETECCIÓN DEL JUGADOR
    // =========================================================

    [Header("DETECCIÓN DEL JUGADOR")]
    public float distanciaAtaque = 2f;

    // =========================================================
    // ATAQUE
    // =========================================================

    [Header("ATAQUE")]
    public int dano = 1;
    public float tiempoEntreAtaques = 1.5f;

    // =========================================================
    // REFERENCIAS
    // =========================================================

    private Animator animator;
    private Transform jugador;
    private float siguienteAtaque = 0f;

    // =========================================================
    // START
    // =========================================================

    void Start()
    {
        // Buscar Animator de la serpiente
        animator = GetComponent<Animator>();

        // Buscar al Player por Tag
        GameObject player =
            GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            jugador = player.transform;

            Debug.Log(
                "🐍 Serpiente encontró al Player."
            );
        }
        else
        {
            Debug.LogWarning(
                "⚠️ La serpiente no encontró un objeto " +
                "con Tag 'Player'."
            );
        }
    }

    // =========================================================
    // UPDATE
    // =========================================================

    void Update()
    {
        // Si el enemigo ya está muerto, no atacar
        if (EstaMuerto())
        {
            return;
        }

        // Si no encontramos al jugador
        if (jugador == null)
        {
            return;
        }

        // Calcular distancia al jugador
        float distancia = Vector2.Distance(
            transform.position,
            jugador.position
        );

        // Comprobar si está dentro del rango
        if (
            distancia <= distanciaAtaque &&
            Time.time >= siguienteAtaque
        )
        {
            Atacar();
        }
    }

    // =========================================================
    // ATAQUE
    // =========================================================

    void Atacar()
    {
        // Si está muerto, no puede atacar
        if (EstaMuerto())
        {
            return;
        }

        Debug.Log(
            "🐍 ¡SERPIENTE ATACA!"
        );

        // =====================================================
        // ANIMACIÓN
        // =====================================================

        if (animator != null)
        {
            animator.SetTrigger("Atacar");
        }

        // =====================================================
        // HACER DAÑO AL JUGADOR
        // =====================================================

        SistemaVidas vidas =
            FindFirstObjectByType<SistemaVidas>();

        if (vidas != null)
        {
            vidas.RecibirDano(dano);

            Debug.Log(
                "🐍 La serpiente hizo " +
                dano +
                " de daño al jugador."
            );
        }
        else
        {
            Debug.LogError(
                "❌ La serpiente no encontró " +
                "SistemaVidas en la escena."
            );
        }

        // =====================================================
        // TIEMPO PARA EL SIGUIENTE ATAQUE
        // =====================================================

        siguienteAtaque =
            Time.time + tiempoEntreAtaques;
    }

    // =========================================================
    // RECIBIR GOLPE DEL MACHETE
    // =========================================================

    public void RecibirGolpe()
    {
        // Si ya está muerta, ignorar golpe
        if (EstaMuerto())
        {
            return;
        }

        Debug.Log(
            "⚔️🐍 ¡SERPIENTE RECIBIÓ GOLPE DEL MACHETE!"
        );

        // Usamos la vida heredada de EnemyBase
        vida--;

        Debug.Log(
            "🐍 Vida de la serpiente: " +
            vida
        );

        // =====================================================
        // COMPROBAR SI MURIÓ
        // =====================================================

        if (vida <= 0)
        {
            Debug.Log(
                "💀🐍 ¡SERPIENTE MURIÓ!"
            );

            Die();
        }
    }
}