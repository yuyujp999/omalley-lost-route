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
    // PISOTÓN
    // =========================================================

    [Header("PISOTÓN")]
    [Tooltip("Fuerza con la que rebota el jugador al pisar al cangrejo.")]
    public float fuerzaRebote = 7f;

    // =========================================================
    // MUERTE
    // =========================================================

    [Header("MUERTE")]
    public float tiempoAntesDeDesaparecer = 1.5f;

    private bool estaMuerto = false;

    // =========================================================
    // COMPONENTES
    // =========================================================

    private Animator animatorCangrejo;
    private CangrejoMovimiento movimiento;
    private Collider2D[] colliders;

    // =========================================================
    // INICIALIZACIÓN
    // =========================================================

    private void Awake()
    {
        animatorCangrejo = GetComponentInChildren<Animator>();
        movimiento = GetComponent<CangrejoMovimiento>();
        colliders = GetComponentsInChildren<Collider2D>();

        if (animatorCangrejo == null)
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
    // DETECTAR PISOTÓN (TRIGGER, SIN EMPUJAR AL JUGADOR)
    // =========================================================

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (estaMuerto || movimiento == null)
            return;

        Rigidbody2D rbJugador = other.attachedRigidbody;

        if (rbJugador == null)
            return;

        if (!rbJugador.CompareTag("Player"))
            return;

        // El jugador debe ir cayendo (o estar quieto en Y).
        if (rbJugador.linearVelocity.y > 0.1f)
            return;

        // Buscar el collider del cangrejo que recibió el contacto.
        Collider2D colliderCangrejo = null;

        foreach (Collider2D c in colliders)
        {
            if (c != null && c.enabled)
            {
                colliderCangrejo = c;
                break;
            }
        }

        if (colliderCangrejo == null)
            return;

        // Los pies del jugador deben estar por encima
        // del centro del cangrejo.
        float piesJugador = other.bounds.min.y;
        float centroCangrejo = colliderCangrejo.bounds.center.y;

        if (piesJugador < centroCangrejo)
            return;

        // Pisotón válido: el cangrejo se voltea.
        movimiento.RecibirSaltoEncima();

        // Rebote del jugador, como en Mario Bros.
        rbJugador.linearVelocity = new Vector2(
            rbJugador.linearVelocity.x,
            fuerzaRebote
        );

        Debug.Log(
            "CANGREJO: ¡El jugador aterrizó encima!"
        );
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
        ReproducirSonidoMuerte();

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
        if (animatorCangrejo != null)
        {
            animatorCangrejo.SetBool("Atacar", false);
            animatorCangrejo.ResetTrigger("Voltear");
            animatorCangrejo.SetTrigger("Morir");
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