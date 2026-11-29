using UnityEngine;
using System.Collections;

public class CangrejoMovimiento : MonoBehaviour
{
    // =========================================================
    // MOVIMIENTO
    // =========================================================

    [Header("MOVIMIENTO")]
    public float velocidad = 1.5f;

    [Header("LÍMITES RELATIVOS")]
    public float limiteIzquierdo = -1f;
    public float limiteDerecho = 2f;

    // =========================================================
    // ATAQUE
    // =========================================================

    [Header("ATAQUE")]
    public float distanciaAtaque = 1.5f;
    public int dano = 1;
    public float cooldownAtaque = 2f;

    // =========================================================
    // REACCIÓN AL SALTO
    // =========================================================

    [Header("REACCIÓN AL SALTO")]
    [Tooltip("Tiempo que permanece volteado antes del temblor.")]
    public float tiempoVolteado = 2f;

    [Tooltip("Duración del temblor antes de levantarse.")]
    public float duracionTemblor = 0.5f;

    [Tooltip("Intensidad del temblor.")]
    public float fuerzaTemblor = 0.08f;

    private bool estaVolteado = false;

    private Coroutine rutinaVolteado;

    private Vector3 posicionVisualOriginal;
    private Quaternion rotacionVisualOriginal;

    // Colliders para impedir que el jugador camine encima.
    private Collider2D[] colliders;
    private bool[] collidersActivosOriginalmente;

    // =========================================================
    // VARIABLES INTERNAS
    // =========================================================

    // -1 = izquierda
    //  1 = derecha
    private int direccion = -1;

    private float proximoAtaque = 0f;

    private Transform jugador;
    private Transform visual;

    private Animator animator;
    private SpriteRenderer spriteRenderer;

    private SistemaVidas sistemaVidas;

    private float posicionInicialX;
    private float limiteXIzquierdo;
    private float limiteXDerecho;

    // =========================================================
    // START
    // =========================================================

    void Start()
    {
        // Guardar posición inicial y límites.
        posicionInicialX = transform.position.x;

        limiteXIzquierdo =
            posicionInicialX + limiteIzquierdo;

        limiteXDerecho =
            posicionInicialX + limiteDerecho;

        // Buscar jugador.
        GameObject playerObj = GameObject.Find("Player");

        if (playerObj != null)
        {
            jugador = playerObj.transform;
        }
        else
        {
            Debug.LogError(
                gameObject.name + " no encontró al Player."
            );
        }

        // Buscar Animator.
        animator = GetComponentInChildren<Animator>();

        if (animator != null)
        {
            visual = animator.transform;

            posicionVisualOriginal = visual.localPosition;
            rotacionVisualOriginal = visual.localRotation;
        }
        else
        {
            Debug.LogError(
                gameObject.name + " no encontró un Animator."
            );
        }

        // Buscar SpriteRenderer.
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

        // Buscar colliders del cangrejo y guardar su estado.
        colliders = GetComponentsInChildren<Collider2D>();

        collidersActivosOriginalmente =
            new bool[colliders.Length];

        for (int i = 0; i < colliders.Length; i++)
        {
            collidersActivosOriginalmente[i] =
                colliders[i] != null && colliders[i].enabled;
        }

        // Buscar sistema de vidas.
        sistemaVidas =
            FindFirstObjectByType<SistemaVidas>();

        // Dirección inicial.
        direccion = -1;

        VoltearVisual();
    }

    // =========================================================
    // UPDATE
    // =========================================================

    void Update()
    {
        if (jugador == null ||
            animator == null ||
            visual == null)
        {
            return;
        }

        // Mientras está volteado, no caminar ni atacar.
        if (estaVolteado)
            return;

        // Distancia al jugador.
        float distancia = Vector2.Distance(
            visual.position,
            jugador.position
        );

        // =====================================================
        // ATAQUE
        // =====================================================

        if (distancia <= distanciaAtaque)
        {
            GirarHaciaJugador();

            animator.SetBool("Atacar", true);

            if (Time.time >= proximoAtaque)
            {
                proximoAtaque =
                    Time.time + cooldownAtaque;

                if (sistemaVidas != null)
                {
                    sistemaVidas.RecibirDano(dano, ImagenDerrotaUI.TipoMuerte.Cangrejo);
                }

                Debug.Log(
                    gameObject.name +
                    " atacó al Player. Daño: " + dano
                );
            }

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

        // Límite izquierdo.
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
        // Límite derecho.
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
    // RECIBIR SALTO ENCIMA
    // =========================================================

    public void RecibirSaltoEncima()
    {
        if (estaVolteado ||
            animator == null ||
            visual == null)
        {
            return;
        }

        rutinaVolteado =
            StartCoroutine(ReaccionVolteado());
    }

    // =========================================================
    // DESACTIVAR COLLIDERS TEMPORALMENTE
    // =========================================================

    private void DesactivarColliders()
    {
        for (int i = 0; i < colliders.Length; i++)
        {
            if (colliders[i] != null)
            {
                collidersActivosOriginalmente[i] =
                    colliders[i].enabled;

                colliders[i].enabled = false;
            }
        }
    }

    // =========================================================
    // RESTAURAR COLLIDERS
    // =========================================================

    private void RestaurarColliders()
    {
        for (int i = 0; i < colliders.Length; i++)
        {
            if (colliders[i] != null)
            {
                colliders[i].enabled =
                    collidersActivosOriginalmente[i];
            }
        }
    }

    // =========================================================
    // VOLTEARSE, TEMBLAR Y LEVANTARSE
    // =========================================================

    private IEnumerator ReaccionVolteado()
    {
        estaVolteado = true;
        GetComponent<Cangrejo>()?.ReproducirSonidoImpacto();

        // Impedir que el jugador camine encima.
        DesactivarColliders();

        // Detener ataque.
        animator.SetBool("Atacar", false);

        // Activar animación de voltearse.
        animator.ResetTrigger("Voltear");
        animator.SetTrigger("Voltear");

        // Esperar dos segundos.
        yield return new WaitForSeconds(tiempoVolteado);

        // =====================================================
        // TEMBLOR
        // =====================================================

        float tiempo = 0f;

        while (tiempo < duracionTemblor)
        {
            Vector2 temblor =
                Random.insideUnitCircle * fuerzaTemblor;

            visual.localPosition =
                posicionVisualOriginal +
                new Vector3(temblor.x, temblor.y, 0f);

            tiempo += Time.deltaTime;

            yield return null;
        }

        // Restaurar posición y rotación del visual.
        visual.localPosition = posicionVisualOriginal;
        visual.localRotation = rotacionVisualOriginal;

        // =====================================================
        // LEVANTARSE
        // =====================================================

        animator.ResetTrigger("Voltear");
        animator.SetBool("Atacar", false);

        // Volver al estado de caminar.
        animator.Play("Cangrejo_Caminar", 0, 0f);

        // Recuperar colliders.
        RestaurarColliders();

        estaVolteado = false;
        rutinaVolteado = null;

        Debug.Log(
            gameObject.name +
            " se levantó y volvió a caminar."
        );
    }

    // =========================================================
    // GIRAR HACIA EL PLAYER
    // =========================================================

    void GirarHaciaJugador()
    {
        if (jugador == null || visual == null)
            return;

        float diferenciaX =
            jugador.position.x - visual.position.x;

        if (diferenciaX > 0.05f)
        {
            direccion = 1;
            VoltearVisual();
        }
        else if (diferenciaX < -0.05f)
        {
            direccion = -1;
            VoltearVisual();
        }
    }

    // =========================================================
    // VOLTEAR SPRITE SEGÚN DIRECCIÓN
    // =========================================================

    void VoltearVisual()
    {
        if (spriteRenderer == null)
            return;

        if (direccion == 1)
        {
            spriteRenderer.flipX = true;
        }
        else if (direccion == -1)
        {
            spriteRenderer.flipX = false;
        }
    }
}