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
    public float cooldownAtaque = 1f;

    private int direccion = -1;
    private float proximoAtaque;

    private Transform jugador;
    private Animator animator;
    private Transform visual;

    // Sistema de vidas
    private SistemaVidas sistemaVidas;

    // Posición inicial del cangrejo
    private float posicionInicialX;

    // Límites calculados automáticamente
    private float limiteXIzquierdo;
    private float limiteXDerecho;

    void Start()
    {
        // =====================================================
        // GUARDAR POSICIÓN INICIAL
        // =====================================================

        posicionInicialX = transform.position.x;

        // Crear límites relativos a la posición donde colocaste
        // el cangrejo en la escena.

        limiteXIzquierdo = posicionInicialX + limiteIzquierdo;
        limiteXDerecho = posicionInicialX + limiteDerecho;


        // =====================================================
        // BUSCAR PLAYER
        // =====================================================

        GameObject playerObj = GameObject.Find("Player");

        if (playerObj != null)
        {
            jugador = playerObj.transform;
        }
        else
        {
            Debug.LogError("NO SE ENCONTRÓ EL PLAYER");
        }


        // =====================================================
        // BUSCAR ANIMATOR DEL CANGREJO
        // =====================================================

        animator = GetComponentInChildren<Animator>();

        if (animator != null)
        {
            visual = animator.transform;
        }
        else
        {
            Debug.LogError("NO SE ENCONTRÓ EL ANIMATOR DEL CANGREJO");
        }


        // =====================================================
        // BUSCAR SISTEMA DE VIDAS
        // =====================================================

        sistemaVidas = FindFirstObjectByType<SistemaVidas>();

        if (sistemaVidas == null)
        {
            Debug.LogError("NO SE ENCONTRÓ EL SISTEMA DE VIDAS");
        }


        // =====================================================
        // EMPEZAR HACIA LA IZQUIERDA
        // =====================================================

        direccion = -1;

        VoltearVisual();
    }


    void Update()
    {
        if (jugador == null || animator == null)
            return;


        // =====================================================
        // DISTANCIA ENTRE CANGREJO Y PLAYER
        // =====================================================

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

                // Quitar vida al jugador
                if (sistemaVidas != null)
                {
                    sistemaVidas.RecibirDano(dano);
                }

                Debug.Log("¡Cangrejo atacó! Daño: " + dano);
            }

            return;
        }


        // =====================================================
        // DEJAR DE ATACAR
        // =====================================================

        animator.SetBool("Atacar", false);


        // =====================================================
        // MOVIMIENTO
        // =====================================================

        transform.Translate(
            Vector2.right * direccion * velocidad * Time.deltaTime
        );


        // =====================================================
        // LLEGÓ AL LÍMITE IZQUIERDO
        // =====================================================

        if (transform.position.x <= limiteXIzquierdo)
        {
            transform.position = new Vector3(
                limiteXIzquierdo,
                transform.position.y,
                transform.position.z
            );

            direccion = 1;

            VoltearVisual();
        }


        // =====================================================
        // LLEGÓ AL LÍMITE DERECHO
        // =====================================================

        else if (transform.position.x >= limiteXDerecho)
        {
            transform.position = new Vector3(
                limiteXDerecho,
                transform.position.y,
                transform.position.z
            );

            direccion = -1;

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
            // Mira hacia la izquierda
            escala.x = Mathf.Abs(escala.x);
        }
        else
        {
            // Mira hacia la derecha
            escala.x = -Mathf.Abs(escala.x);
        }

        visual.localScale = escala;
    }
}