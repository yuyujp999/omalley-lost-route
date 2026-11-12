using UnityEngine;
using System.Collections;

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
    // REACCIÓN AL SER PISADA
    // =========================================================

    [Header("REACCIÓN AL SER PISADA")]

    [Tooltip("Nombre EXACTO del estado de reacción en el Animator.")]
    public string estadoReaccion = "Serpiente_Reaccion";

    [Tooltip("Nombre EXACTO del estado normal al que regresa.")]
    public string estadoReposo = "Serpiente_Reposo";

    [Tooltip("Nombre del trigger de reacción (respaldo).")]
    public string parametroReaccion = "Reaccionar";

    [Tooltip("Segundos TOTALES que se queda aturdida y temblando (el cangrejo dura 2.5: 2 volteado + 0.5 temblor).")]
    public float tiempoReaccion = 2.5f;

    [Tooltip("Qué tan abajo de la cabeza puede estar el pie del jugador y aún contar como pisotón.")]
    public float toleranciaPisada = 0.3f;

    // =========================================================
    // REFERENCIAS
    // =========================================================

    private Animator animator;
    private Transform jugador;
    private float siguienteAtaque = 0f;

    private bool reaccionando = false;

    private readonly PisotonSerpiente pisoton = new PisotonSerpiente();

    // Colliders para que el jugador la atraviese mientras está
    // aturdida (igual que el cangrejo).
    private Collider2D[] colliders;
    private bool[] collidersActivosOriginalmente;

    // =========================================================
    // START
    // =========================================================

    void Start()
    {
        // Buscar Animator de la serpiente (en ella o en sus hijos)
        animator = GetComponentInChildren<Animator>();

        // Guardar colliders
        colliders = GetComponentsInChildren<Collider2D>();

        // Igual que los cangrejos: detectar sin crear una pared fisica.
        foreach (Collider2D cuerpo in colliders)
            cuerpo.isTrigger = true;

        pisoton.Inicializar(colliders);

        collidersActivosOriginalmente =
            new bool[colliders.Length];

        for (int i = 0; i < colliders.Length; i++)
        {
            collidersActivosOriginalmente[i] =
                colliders[i] != null && colliders[i].enabled;
        }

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

        // Mientras está aturdida no hace nada
        if (reaccionando)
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
    // REACCIONAR (ATURDIRSE Y RECUPERARSE)
    // =========================================================

    public void Reaccionar()
    {
        if (EstaMuerto() || reaccionando)
        {
            return;
        }

        StartCoroutine(RutinaReaccion());
    }

    private IEnumerator RutinaReaccion()
    {
        reaccionando = true;
        ReproducirSonidoImpacto();

        Debug.Log(
            "🐍💫 ¡SERPIENTE PISADA! Se queda aturdida."
        );

        // Impedir que el jugador se quede encima
        DesactivarColliders();

        // =====================================================
        // ANIMACIÓN DE REACCIÓN
        // =====================================================

        if (animator != null)
        {
            // Cancelar un ataque que estuviera pendiente
            animator.ResetTrigger("Atacar");

            int hashEstado =
                Animator.StringToHash(estadoReaccion);

            if (animator.HasState(0, hashEstado))
            {
                animator.Play(hashEstado, 0, 0f);
            }
            else
            {
                // Respaldo: usar el trigger del Animator
                animator.SetTrigger(parametroReaccion);

                Debug.LogWarning(
                    "⚠️ No existe el estado '" +
                    estadoReaccion +
                    "' en el Animator de la serpiente. " +
                    "Se usó el trigger '" +
                    parametroReaccion + "'."
                );
            }
        }

        // =====================================================
        // MANTENER LA ANIMACIÓN DE REACCIÓN TODO EL TIEMPO
        // =====================================================

        float inicio = Time.time;

        while (Time.time - inicio < tiempoReaccion)
        {
            if (EstaMuerto())
            {
                yield break;
            }

            // Dejar que arranque la animación antes de revisar
            if (Time.time - inicio > 0.1f)
            {
                MantenerAnimacionReaccion();
            }

            yield return null;
        }

        // =====================================================
        // RECUPERARSE
        // =====================================================

        if (EstaMuerto())
        {
            yield break;
        }

        if (animator != null)
        {
            animator.ResetTrigger(parametroReaccion);

            int hashReposo =
                Animator.StringToHash(estadoReposo);

            if (animator.HasState(0, hashReposo))
            {
                animator.Play(hashReposo, 0, 0f);
            }
        }

        RestaurarColliders();

        // Pequeña pausa antes de poder atacar otra vez
        siguienteAtaque = Time.time + 0.5f;

        reaccionando = false;

        Debug.Log(
            "🐍 Serpiente se recuperó."
        );
    }

    // =========================================================
    // MANTENER ANIMACIÓN DE REACCIÓN
    // =========================================================
    // El clip de reacción es corto y el Animator, al terminar,
    // se va solo a Reposo. Aquí se repite la reacción para que
    // siga aturdida y temblando hasta que se acabe el tiempo.

    private void MantenerAnimacionReaccion()
    {
        if (animator == null)
        {
            return;
        }

        int hashReaccion =
            Animator.StringToHash(estadoReaccion);

        if (!animator.HasState(0, hashReaccion))
        {
            return;
        }

        // Si el Animator empezó a irse hacia otro estado,
        // se vuelve a reproducir la reacción.
        if (animator.IsInTransition(0))
        {
            animator.Play(hashReaccion, 0, 0f);
            return;
        }

        AnimatorStateInfo estado =
            animator.GetCurrentAnimatorStateInfo(0);

        if (
            estado.shortNameHash != hashReaccion ||
            estado.normalizedTime >= 1f
        )
        {
            animator.Play(hashReaccion, 0, 0f);
        }
    }

    // =========================================================
    // COLLIDERS (DESACTIVAR / RESTAURAR)
    // =========================================================

    private void DesactivarColliders()
    {
        if (colliders == null)
        {
            return;
        }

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

    private void RestaurarColliders()
    {
        if (colliders == null)
        {
            return;
        }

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
    // DETECTAR PISOTÓN
    // =========================================================

    void FixedUpdate()
    {
        pisoton.RegistrarPaso();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        ComprobarPisoton(other);
    }

    void OnTriggerStay2D(Collider2D other)
    {
        ComprobarPisoton(other);
    }

    void ComprobarPisoton(Collider2D other)
    {
        if (EstaMuerto() || reaccionando || !pisoton.EsPisoton(other))
            return;

        Reaccionar();

        // El Player rebota sobre contactos solidos desde su controlador.
        // Al usar triggers, conservar esa misma opcion y fuerza aqui.
        PlayerController player = other.attachedRigidbody.GetComponent<PlayerController>();
        if (player != null && player.rebotarSobreEnemigos)
        {
            Rigidbody2D cuerpo = other.attachedRigidbody;
            cuerpo.linearVelocity = new Vector2(cuerpo.linearVelocity.x,
                player.fuerzaReboteEnemigo);
        }
    }

    // =========================================================
    // ATAQUE
    // =========================================================

    void Atacar()
    {
        // Si está muerto o aturdida, no puede atacar
        if (EstaMuerto() || reaccionando)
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
            vidas.RecibirDano(dano, ImagenDerrotaUI.TipoMuerte.Serpiente);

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
// Valida la trayectoria del cuerpo fisico, no la proximidad ni los triggers
// de ataque. Compartido por las dos variantes sin agregar componentes.
internal sealed class PisotonSerpiente
{
    private Collider2D[] serpiente;
    private Collider2D[] jugador;
    private Bounds[] anterioresSerpiente;
    private Bounds[] anterioresJugador;
    private bool[] activosSerpiente;
    private bool[] activosJugador;
    private Rigidbody2D rbJugador;
    private bool registrado;

    public void Inicializar(Collider2D[] cuerpos)
    {
        serpiente = cuerpos;
        anterioresSerpiente = new Bounds[cuerpos.Length];
        activosSerpiente = new bool[cuerpos.Length];
    }

    public void RegistrarPaso()
    {
        if (rbJugador == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player == null) return;
            rbJugador = player.GetComponent<Rigidbody2D>();
            if (rbJugador == null) return;
            jugador = player.GetComponentsInChildren<Collider2D>(true);
            anterioresJugador = new Bounds[jugador.Length];
            activosJugador = new bool[jugador.Length];
        }

        for (int i = 0; i < serpiente.Length; i++)
        {
            Collider2D c = serpiente[i];
            activosSerpiente[i] = c != null && c.enabled && c.gameObject.activeInHierarchy;
            if (activosSerpiente[i]) anterioresSerpiente[i] = c.bounds;
        }
        for (int i = 0; i < jugador.Length; i++)
        {
            Collider2D c = jugador[i];
            activosJugador[i] = c != null && c.enabled && !c.isTrigger &&
                c.gameObject.activeInHierarchy && c.attachedRigidbody == rbJugador;
            if (activosJugador[i]) anterioresJugador[i] = c.bounds;
        }
        registrado = true;
    }

    public bool EsPisoton(Collider2D otro)
    {
        if (!registrado || otro == null || otro.isTrigger ||
            otro.attachedRigidbody != rbJugador || rbJugador == null ||
            rbJugador.linearVelocity.y >= -0.01f)
            return false;

        PlayerController player = rbJugador.GetComponent<PlayerController>();
        if (player == null || player.EstaMuerto()) return false;

        int indice = System.Array.IndexOf(jugador, otro);
        if (indice < 0 || !activosJugador[indice]) return false;
        Bounds antes = anterioresJugador[indice];
        Bounds ahora = otro.bounds;
        for (int i = 0; i < serpiente.Length; i++)
        {
            Collider2D c = serpiente[i];
            if (!activosSerpiente[i] || c == null || !c.enabled ||
                !c.gameObject.activeInHierarchy) continue;
            Bounds cimaAntes = anterioresSerpiente[i];
            Bounds cimaAhora = c.bounds;
            float separacionAntes = antes.min.y - cimaAntes.max.y;
            float separacionAhora = ahora.min.y - cimaAhora.max.y;

            // Debe cruzar la cara superior desde arriba en este paso.
            // No aceptar solapamientos laterales que ya existian.
            if (separacionAntes < 0f || separacionAhora > 0f ||
                separacionAhora >= separacionAntes) continue;
            float t = separacionAntes / (separacionAntes - separacionAhora);
            float pieMinX = Mathf.Lerp(antes.min.x, ahora.min.x, t);
            float pieMaxX = Mathf.Lerp(antes.max.x, ahora.max.x, t);
            float cimaMinX = Mathf.Lerp(cimaAntes.min.x, cimaAhora.min.x, t);
            float cimaMaxX = Mathf.Lerp(cimaAntes.max.x, cimaAhora.max.x, t);
            if (Mathf.Min(pieMaxX, cimaMaxX) - Mathf.Max(pieMinX, cimaMinX) > 0.001f)
                return true;
        }
        return false;
    }
}
