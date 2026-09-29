using UnityEngine;

public class CangrejoMovimiento : MonoBehaviour
{
    [Header("MOVIMIENTO")]
    public float velocidad = 1.5f;

    [Header("LÍMITES")]
    public float limiteIzquierdo = -2f;
    public float limiteDerecho = 1f;

    [Header("ATAQUE")]
    public float distanciaAtaque = 1.5f;
    public int dano = 1;
    public float cooldownAtaque = 1f;

    private int direccion = -1;
    private float proximoAtaque;

    private Transform jugador;
    private Animator animator;
    private Transform visual;

    // SISTEMA DE VIDAS
    private SistemaVidas sistemaVidas;

    void Start()
    {
        // BUSCAR PLAYER
        GameObject playerObj = GameObject.Find("Player");

        if (playerObj != null)
        {
            jugador = playerObj.transform;
        }
        else
        {
            Debug.LogError("NO SE ENCONTRÓ EL PLAYER");
        }

        // BUSCAR ANIMATOR DEL CANGREJO
        animator = GetComponentInChildren<Animator>();

        if (animator != null)
        {
            visual = animator.transform;
        }
        else
        {
            Debug.LogError("NO SE ENCONTRÓ EL ANIMATOR DEL CANGREJO");
        }

        // BUSCAR SISTEMA DE VIDAS
        sistemaVidas = FindFirstObjectByType<SistemaVidas>();

        if (sistemaVidas == null)
        {
            Debug.LogError("NO SE ENCONTRÓ EL SISTEMA DE VIDAS");
        }

        // EMPIEZA YENDO HACIA LA IZQUIERDA
        direccion = -1;

        // EL SPRITE ORIGINAL MIRA HACIA LA IZQUIERDA
        VoltearVisual();
    }

    void Update()
    {
        if (jugador == null || animator == null)
            return;

        // DISTANCIA DESDE DONDE REALMENTE SE VE EL CANGREJO
        float distancia = Vector2.Distance(
            visual.position,
            jugador.position
        );

        // =====================================================
        // ATAQUE
        // =====================================================

        if (distancia <= distanciaAtaque)
        {
            animator.SetBool("Atacar", true);

            if (Time.time >= proximoAtaque)
            {
                proximoAtaque = Time.time + cooldownAtaque;

                // QUITAR VIDA AL JUGADOR
                if (sistemaVidas != null)
                {
                    sistemaVidas.RecibirDano(dano);
                }

                Debug.Log("¡Cangrejo atacó! Daño: " + dano);
            }

            return;
        }

        // DEJAR DE ATACAR
        animator.SetBool("Atacar", false);

        // =====================================================
        // MOVIMIENTO
        // =====================================================

        transform.Translate(
            Vector2.right * direccion * velocidad * Time.deltaTime
        );

        // =====================================================
        // LLEGÓ A LA IZQUIERDA
        // =====================================================

        if (transform.position.x <= limiteIzquierdo)
        {
            transform.position = new Vector3(
                limiteIzquierdo,
                transform.position.y,
                transform.position.z
            );

            // AHORA VA HACIA LA DERECHA
            direccion = 1;

            // MIRAR HACIA LA DERECHA
            VoltearVisual();
        }

        // =====================================================
        // LLEGÓ A LA DERECHA
        // =====================================================

        else if (transform.position.x >= limiteDerecho)
        {
            transform.position = new Vector3(
                limiteDerecho,
                transform.position.y,
                transform.position.z
            );

            // AHORA VA HACIA LA IZQUIERDA
            direccion = -1;

            // MIRAR HACIA LA IZQUIERDA
            VoltearVisual();
        }
    }

    // =========================================================
    // GIRAR EL CANGREJO
    // =========================================================

    void VoltearVisual()
    {
        if (visual == null)
            return;

        Vector3 escala = visual.localScale;

        if (direccion == -1)
        {
            // VA HACIA LA IZQUIERDA
            // EL SPRITE ORIGINAL YA MIRA A LA IZQUIERDA
            escala.x = Mathf.Abs(escala.x);
        }
        else
        {
            // VA HACIA LA DERECHA
            // VOLTEAMOS EL SPRITE
            escala.x = -Mathf.Abs(escala.x);
        }

        visual.localScale = escala;
    }
}