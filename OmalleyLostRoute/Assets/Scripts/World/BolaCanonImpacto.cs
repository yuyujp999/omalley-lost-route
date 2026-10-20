
using UnityEngine;

public class BolaCanonImpacto : MonoBehaviour
{
    [Header("Rebote del jugador")]
    public float fuerzaRebote = 5f;

    [Header("Caida de la bola")]
    public float velocidadCaida = 8f;
    public float tiempoDesaparicion = 1.5f;

    private Collider2D colisionBola;
    private Rigidbody2D rbBola;
    private bool aplastada = false;

    void Awake()
    {
        colisionBola = GetComponent<Collider2D>();
        rbBola = GetComponent<Rigidbody2D>();
    }

    void OnTriggerEnter2D(Collider2D otro)
    {
        if (aplastada)
            return;

        Rigidbody2D rbJugador = otro.attachedRigidbody;

        if (rbJugador == null ||
            !rbJugador.CompareTag("Player"))
            return;

        // Detectar si O'Malley golpea la bola desde arriba.
        bool golpeDesdeArriba =
            rbJugador.linearVelocity.y < 0f &&
            colisionBola != null &&
            otro.bounds.min.y >= colisionBola.bounds.center.y;

        if (golpeDesdeArriba)
        {
            aplastada = true;

            // Hacer que el jugador rebote hacia arriba.
            rbJugador.linearVelocity = new Vector2(
                rbJugador.linearVelocity.x,
                fuerzaRebote
            );

            // Hacer que la bola caiga.
            if (rbBola != null)
            {
                rbBola.linearVelocity =
                    Vector2.down * velocidadCaida;

                rbBola.gravityScale = 0f;
            }

            // Evitar nuevos impactos mientras cae.
            if (colisionBola != null)
                colisionBola.enabled = false;

            // Destruir la bola después de caer.
            Destroy(gameObject, tiempoDesaparicion);
        }
        else
        {
            // Evitar procesar la muerte varias veces.
            aplastada = true;

            // Buscar el controlador original de O'Malley.
            PlayerController jugador =
                rbJugador.GetComponent<PlayerController>();

            if (jugador == null)
            {
                jugador =
                    rbJugador.GetComponentInParent<PlayerController>();
            }

            if (jugador != null)
            {
                // Ejecutar el sistema original de muerte:
                // detener movimiento y música del gameplay,
                // reproducir música de muerte,
                // activar la animación y mostrar la derrota.
                SistemaVidas vidas = FindFirstObjectByType<SistemaVidas>();
                if (vidas != null)
                    vidas.RecibirDano(vidas.ObtenerVidas(), ImagenDerrotaUI.TipoMuerte.Estructura);
                else
                {
                    if (LevelManager.Instance != null)
                        LevelManager.Instance.RegistrarCausaMuerte(ImagenDerrotaUI.TipoMuerte.Estructura);
                    jugador.MorirJugador();
                }
            }
            else
            {
                Debug.LogWarning(
                    "No se encontró PlayerController en O'Malley."
                );
            }

            // Eliminar la bola que golpeó al jugador.
            Destroy(gameObject);
        }
    }
}
