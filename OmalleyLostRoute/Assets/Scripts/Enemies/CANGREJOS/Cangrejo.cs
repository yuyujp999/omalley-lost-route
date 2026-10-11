using UnityEngine;
using System.Collections;

public class Cangrejo : EnemyBase
{
    // =========================================================
    // VIDA DEL CANGREJO
    // =========================================================

    [Header("VIDA DEL CANGREJO")]
    public int golpesParaMorir = 3;

    private int golpesRecibidos = 0;

    // =========================================================
    // MUERTE
    // =========================================================

    [Header("MUERTE")]
    public float tiempoAntesDeDesaparecer = 1.5f;

    private bool estaMuerto = false;

    // =========================================================
    // COMPONENTES
    // =========================================================

    private Animator animator;
    private CangrejoMovimiento movimiento;
    private Collider2D[] colliders;

    // =========================================================
    // INICIALIZACIÓN
    // =========================================================

    private void Awake()
    {
        animator = GetComponentInChildren<Animator>();
        movimiento = GetComponent<CangrejoMovimiento>();
        colliders = GetComponentsInChildren<Collider2D>();

        if (animator == null)
        {
            Debug.LogError(
                "CANGREJO: No se encontró ningún Animator."
            );
        }

        if (movimiento == null)
        {
            Debug.LogError(
                "CANGREJO: No se encontró CangrejoMovimiento."
            );
        }

        if (colliders == null || colliders.Length == 0)
        {
            Debug.LogWarning(
                "CANGREJO: No tiene Collider2D."
            );
        }

        if (golpesParaMorir < 1)
        {
            golpesParaMorir = 1;
        }
    }

    // =========================================================
    // DETECTAR ATERRIZAJE ENCIMA DEL CANGREJO
    // =========================================================

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (estaMuerto || movimiento == null)
            return;

        // Comprobar que el objeto que colisionó sea el jugador.
        if (!collision.gameObject.CompareTag("Player"))
            return;

        Rigidbody2D rbJugador = collision.rigidbody;

        if (rbJugador == null)
            return;

        // El jugador debe estar cayendo o aterrizando.
        if (rbJugador.linearVelocity.y > 0.1f)
            return;

        // Buscar un collider sólido del cangrejo.
        Collider2D colliderCangrejo = null;

        foreach (Collider2D c in colliders)
        {
            if (c != null && c.enabled && !c.isTrigger)
            {
                colliderCangrejo = c;
                break;
            }
        }

        if (colliderCangrejo == null)
            return;

        // Revisar los puntos reales de contacto.
        foreach (ContactPoint2D contacto in collision.contacts)
        {
            // Una normal negativa en Y indica que el contacto
            // está en la parte inferior del collider del jugador.
            bool contactoDesdeArriba =
                contacto.normal.y < -0.5f;

            // El punto de contacto debe estar cerca de la
            // superficie superior del cangrejo.
            bool contactoEnParteSuperior =
                contacto.point.y >=
                colliderCangrejo.bounds.max.y - 0.15f;

            if (contactoDesdeArriba && contactoEnParteSuperior)
            {
                movimiento.RecibirSaltoEncima();

                Debug.Log(
                    "CANGREJO: ¡El jugador aterrizó encima!"
                );

                return;
            }
        }
    }

    // =========================================================
    // RECIBIR GOLPE
    // =========================================================

    public void RecibirGolpe()
    {
        if (estaMuerto)
            return;

        golpesRecibidos++;

        Debug.Log(
            "CANGREJO RECIBIÓ GOLPE: " +
            golpesRecibidos + "/" + golpesParaMorir
        );

        if (golpesRecibidos < golpesParaMorir)
        {
            Debug.Log("CANGREJO: Todavía vive.");
            return;
        }

        Morir();
    }

    // =========================================================
    // MORIR
    // =========================================================

    private void Morir()
    {
        if (estaMuerto)
            return;

        estaMuerto = true;

        Debug.Log("CANGREJO: Murió.");

        // Detener movimiento y reacciones.
        if (movimiento != null)
        {
            movimiento.enabled = false;
        }

        // Desactivar colliders al morir.
        if (colliders != null)
        {
            foreach (Collider2D c in colliders)
            {
                if (c != null)
                    c.enabled = false;
            }
        }

        // Reproducir animación de muerte.
        if (animator != null)
        {
            animator.SetBool("Atacar", false);
            animator.ResetTrigger("Voltear");
            animator.SetTrigger("Morir");
        }

        StartCoroutine(DesaparecerDespuesDeMorir());
    }

    // =========================================================
    // DESAPARECER
    // =========================================================

    private IEnumerator DesaparecerDespuesDeMorir()
    {
        yield return new WaitForSeconds(
            tiempoAntesDeDesaparecer
        );

        Destroy(gameObject);
    }

    // =========================================================
    // COMPATIBILIDAD CON ENEMYBASE
    // =========================================================

    public void RecibirDano()
    {
        RecibirGolpe();
    }

    // =========================================================
    // CONSULTAS
    // =========================================================

    public int ObtenerGolpesRecibidos()
    {
        return golpesRecibidos;
    }

    public bool EstaMuerto()
    {
        return estaMuerto;
    }
}