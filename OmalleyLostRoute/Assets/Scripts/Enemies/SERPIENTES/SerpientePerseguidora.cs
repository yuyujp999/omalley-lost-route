using UnityEngine;
using System.Collections;

public class SerpientePerseguidora : EnemyBase
{
    // =========================================================
    // DETECCIÓN DEL JUGADOR
    // =========================================================

    [Header("DETECCIÓN DEL JUGADOR")]

    [Tooltip("Distancia horizontal máxima para detectar al jugador.")]
    public float distanciaDeteccion = 5f;

    [Tooltip("Diferencia vertical máxima para detectar al jugador.")]
    public float distanciaMaximaVertical = 1.5f;

    [Tooltip("Distancia a la que puede volver a detectar al jugador después de perderlo.")]
    public float distanciaReactivacion = 6f;


    // =========================================================
    // MOVIMIENTO
    // =========================================================

    [Header("MOVIMIENTO")]

    [Tooltip("Velocidad normal de persecución.")]
    public float velocidad = 1.5f;

    [Tooltip("Velocidad normal cuando patrulla.")]
    public float velocidadPatrulla = 1f;

    [Tooltip("Velocidad máxima durante una persecución.")]
    public float velocidadPersecucionMaxima = 2f;

    [Tooltip("Qué tan rápido acelera y desacelera.")]
    public float aceleracion = 4f;


    // =========================================================
    // LÍMITES DE LA PLATAFORMA
    // =========================================================

    [Header("LÍMITES DE LA PLATAFORMA")]

    public Transform limiteIzquierdo;

    public Transform limiteDerecho;


    // =========================================================
    // PATRULLA
    // =========================================================

    [Header("PATRULLA")]

    [Tooltip("Velocidad base de patrulla.")]
    public float velocidadPatrullaBase = 1f;

    [Tooltip("Tiempo mínimo que puede quedarse descansando.")]
    public float tiempoMinimoReposo = 1f;

    [Tooltip("Tiempo máximo que puede quedarse descansando.")]
    public float tiempoMaximoReposo = 3f;

    [Range(0f, 1f)]
    [Tooltip("Probabilidad de descansar al llegar a un límite.")]
    public float probabilidadReposo = 0.5f;

    [Tooltip("Tiempo mínimo que debe patrullar antes de poder descansar otra vez.")]
    public float tiempoMinimoEntreReposos = 2f;

    [Tooltip("Probabilidad de hacer una pequeña pausa aleatoria durante la patrulla.")]
    [Range(0f, 1f)]
    public float probabilidadReposoPatrulla = 0.08f;

    [Tooltip("Tiempo mínimo de una pausa aleatoria.")]
    public float reposoPatrullaMinimo = 0.5f;

    [Tooltip("Tiempo máximo de una pausa aleatoria.")]
    public float reposoPatrullaMaximo = 1.5f;


    // =========================================================
    // ATAQUE
    // =========================================================

    [Header("ATAQUE")]

    [Tooltip("Distancia para realizar el ataque.")]
    public float distanciaAtaque = 1.5f;

    public int dano = 1;

    [Tooltip("Tiempo entre ataques.")]
    public float tiempoEntreAtaques = 1.5f;

    [Tooltip("Pequeño tiempo de preparación antes del ataque.")]
    public float tiempoPreparacionAtaque = 0.05f;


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
    // ANIMACIÓN
    // =========================================================

    [Header("ANIMACIÓN")]

    public string parametroMovimiento = "Mover";

    public string parametroAtaque = "Atacar";


    // =========================================================
    // REFERENCIAS
    // =========================================================

    private Transform jugador;

    // Se mantiene con otro nombre para no chocar con EnemyBase.
    private Animator animatorSerpiente;

    private SpriteRenderer spriteRenderer;


    // =========================================================
    // TIEMPOS
    // =========================================================

    private float siguienteAtaque = 0f;

    private float tiempoReposo = 0f;

    private float tiempoDesdeUltimoReposo = 999f;

    private float velocidadActual = 0f;

    private float tiempoPreparacionRestante = 0f;


    // =========================================================
    // ESTADO DE PATRULLA
    // =========================================================

    private int direccionPatrulla = 1;

    private bool estaReposando = true;


    // =========================================================
    // ESTADO DE PERSECUCIÓN
    // =========================================================

    private bool persiguiendoJugador = false;

    private bool persecucionBloqueada = false;


    // =========================================================
    // ESTADO DE ATAQUE
    // =========================================================

    private bool preparandoAtaque = false;


    // =========================================================
    // ESTADO DE REACCIÓN
    // =========================================================

    private bool reaccionando = false;

    // Colliders para que el jugador la atraviese mientras está
    // aturdida (igual que el cangrejo).
    private Collider2D[] colliders;

    private bool[] collidersActivosOriginalmente;


    // =========================================================
    // INICIO
    // =========================================================

    void Start()
    {
        // -----------------------------------------------------
        // ANIMATOR
        // -----------------------------------------------------

        animatorSerpiente =
            GetComponentInChildren<Animator>();

        if (animatorSerpiente == null)
        {
            Debug.LogError(
                "❌ SERPIENTE PERSEGUIDORA: No se encontró Animator."
            );
        }


        // -----------------------------------------------------
        // SPRITE
        // -----------------------------------------------------

        spriteRenderer =
            GetComponentInChildren<SpriteRenderer>();

        if (spriteRenderer == null)
        {
            Debug.LogError(
                "❌ SERPIENTE PERSEGUIDORA: No se encontró SpriteRenderer."
            );
        }


        // -----------------------------------------------------
        // COLLIDERS
        // -----------------------------------------------------

        colliders = GetComponentsInChildren<Collider2D>();

        collidersActivosOriginalmente =
            new bool[colliders.Length];

        for (int i = 0; i < colliders.Length; i++)
        {
            collidersActivosOriginalmente[i] =
                colliders[i] != null && colliders[i].enabled;
        }


        // -----------------------------------------------------
        // PLAYER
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
        // LÍMITES
        // -----------------------------------------------------

        if (limiteIzquierdo == null)
        {
            Debug.LogError(
                "❌ SERPIENTE: Falta asignar Limite Izquierdo."
            );
        }

        if (limiteDerecho == null)
        {
            Debug.LogError(
                "❌ SERPIENTE: Falta asignar Limite Derecho."
            );
        }


        // -----------------------------------------------------
        // VELOCIDAD INICIAL
        // -----------------------------------------------------

        velocidadActual = 0f;


        // -----------------------------------------------------
        // COMENZAR EN REPOSO
        // -----------------------------------------------------

        IniciarReposo();

        CambiarAnimacionMovimiento(false);
    }


    // =========================================================
    // UPDATE
    // =========================================================

    void Update()
    {
        if (EstaMuerto())
        {
            return;
        }


        // -----------------------------------------------------
        // ATURDIDA (PISADA POR EL JUGADOR)
        // -----------------------------------------------------

        if (reaccionando)
        {
            return;
        }


        // -----------------------------------------------------
        // ACTUALIZAR TIEMPOS
        // -----------------------------------------------------

        tiempoDesdeUltimoReposo += Time.deltaTime;


        // -----------------------------------------------------
        // ATAQUE EN PREPARACIÓN
        // -----------------------------------------------------

        if (preparandoAtaque)
        {
            ActualizarPreparacionAtaque();
            return;
        }


        // -----------------------------------------------------
        // SIN PLAYER
        // -----------------------------------------------------

        if (jugador == null)
        {
            Patrullar();
            return;
        }


        // -----------------------------------------------------
        // SIN LÍMITES
        // -----------------------------------------------------

        if (limiteIzquierdo == null ||
            limiteDerecho == null)
        {
            CambiarAnimacionMovimiento(false);
            return;
        }


        // -----------------------------------------------------
        // DISTANCIAS
        // -----------------------------------------------------

        float distanciaHorizontal =
            Mathf.Abs(
                jugador.position.x -
                transform.position.x
            );


        float distanciaVertical =
            Mathf.Abs(
                jugador.position.y -
                transform.position.y
            );


        // =====================================================
        // PLAYER DEMASIADO LEJOS
        // =====================================================

        if (distanciaHorizontal > distanciaDeteccion ||
            distanciaVertical > distanciaMaximaVertical)
        {
            persiguiendoJugador = false;

            // Solo desbloqueamos completamente cuando
            // el jugador se alejó un poco más.
            if (distanciaHorizontal >
                    distanciaReactivacion ||
                distanciaVertical >
                    distanciaMaximaVertical + 0.5f)
            {
                persecucionBloqueada = false;
            }

            Patrullar();

            return;
        }


        // =====================================================
        // DISTANCIA DE ATAQUE
        // =====================================================

        float distanciaTotal =
            Vector2.Distance(
                transform.position,
                jugador.position
            );


        if (distanciaTotal <= distanciaAtaque)
        {
            persiguiendoJugador = false;

            CambiarAnimacionMovimiento(false);

            Atacar();

            return;
        }


        // =====================================================
        // PERSECUCIÓN BLOQUEADA
        // =====================================================

        if (persecucionBloqueada)
        {
            persiguiendoJugador = false;

            Patrullar();

            return;
        }


        // =====================================================
        // PERSEGUIR
        // =====================================================

        persiguiendoJugador = true;

        PerseguirJugador();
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

        // Cancelar cualquier cosa que estuviera haciendo
        preparandoAtaque = false;

        persiguiendoJugador = false;

        velocidadActual = 0f;

        Debug.Log(
            "🐍💫 ¡SERPIENTE PERSEGUIDORA PISADA! Se queda aturdida."
        );

        // Impedir que el jugador se quede encima
        DesactivarColliders();

        // =====================================================
        // ANIMACIÓN DE REACCIÓN
        // =====================================================

        if (animatorSerpiente != null)
        {
            animatorSerpiente.SetBool(
                parametroMovimiento,
                false
            );

            animatorSerpiente.ResetTrigger(
                parametroAtaque
            );

            int hashEstado =
                Animator.StringToHash(estadoReaccion);

            if (animatorSerpiente.HasState(0, hashEstado))
            {
                animatorSerpiente.Play(hashEstado, 0, 0f);
            }
            else
            {
                // Respaldo: usar el trigger del Animator
                animatorSerpiente.SetTrigger(
                    parametroReaccion
                );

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

        if (animatorSerpiente != null)
        {
            animatorSerpiente.ResetTrigger(
                parametroReaccion
            );

            int hashReposo =
                Animator.StringToHash(estadoReposo);

            if (animatorSerpiente.HasState(0, hashReposo))
            {
                animatorSerpiente.Play(hashReposo, 0, 0f);
            }
        }

        RestaurarColliders();

        // Pequeña pausa antes de poder atacar otra vez
        siguienteAtaque = Time.time + 0.5f;

        // Que no intente perseguir al instante
        persecucionBloqueada = false;

        IniciarReposo();

        reaccionando = false;

        Debug.Log(
            "🐍 Serpiente perseguidora se recuperó."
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
        if (animatorSerpiente == null)
        {
            return;
        }

        int hashReaccion =
            Animator.StringToHash(estadoReaccion);

        if (!animatorSerpiente.HasState(0, hashReaccion))
        {
            return;
        }

        // Si el Animator empezó a irse hacia otro estado,
        // se vuelve a reproducir la reacción.
        if (animatorSerpiente.IsInTransition(0))
        {
            animatorSerpiente.Play(hashReaccion, 0, 0f);
            return;
        }

        AnimatorStateInfo estado =
            animatorSerpiente.GetCurrentAnimatorStateInfo(0);

        if (
            estado.shortNameHash != hashReaccion ||
            estado.normalizedTime >= 1f
        )
        {
            animatorSerpiente.Play(hashReaccion, 0, 0f);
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

    void ComprobarPisoton(
        Collider2D colliderJugador,
        Collider2D miCollider
    )
    {
        if (EstaMuerto() || reaccionando)
        {
            return;
        }

        if (
            colliderJugador == null ||
            miCollider == null
        )
        {
            return;
        }

        if (!colliderJugador.CompareTag("Player"))
        {
            return;
        }

        // Los pies del jugador deben estar a la altura de la
        // parte de arriba de la serpiente (o más arriba).
        float piesJugador =
            colliderJugador.bounds.min.y;

        float cimaSerpiente =
            miCollider.bounds.max.y;

        if (piesJugador >= cimaSerpiente - toleranciaPisada)
        {
            Reaccionar();
        }
    }

    // Si el collider de la serpiente es sólido
    void OnCollisionEnter2D(Collision2D collision)
    {
        ComprobarPisoton(
            collision.collider,
            collision.otherCollider
        );
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        ComprobarPisoton(
            collision.collider,
            collision.otherCollider
        );
    }

    // Si el collider de la serpiente tiene Is Trigger
    void OnTriggerEnter2D(Collider2D other)
    {
        ComprobarPisoton(
            other,
            GetComponentInChildren<Collider2D>()
        );
    }

    void OnTriggerStay2D(Collider2D other)
    {
        ComprobarPisoton(
            other,
            GetComponentInChildren<Collider2D>()
        );
    }


    // =========================================================
    // PERSEGUIR AL JUGADOR
    // =========================================================

    void PerseguirJugador()
    {
        float diferenciaX =
            jugador.position.x -
            transform.position.x;


        // =====================================================
        // PLAYER A LA DERECHA
        // =====================================================

        if (diferenciaX > 0.05f)
        {
            if (transform.position.x >=
                limiteDerecho.position.x - 0.01f)
            {
                LlegarAlLimiteDerecho();
                return;
            }


            float nuevaX =
                transform.position.x +
                velocidadActual *
                Time.deltaTime;


            // Acelerar hacia velocidad de persecución.
            velocidadActual =
                Mathf.MoveTowards(
                    velocidadActual,
                    velocidadPersecucionMaxima,
                    aceleracion *
                    Time.deltaTime
                );


            nuevaX =
                transform.position.x +
                velocidadActual *
                Time.deltaTime;


            nuevaX =
                Mathf.Min(
                    nuevaX,
                    limiteDerecho.position.x
                );


            transform.position =
                new Vector3(
                    nuevaX,
                    transform.position.y,
                    transform.position.z
                );


            GirarVisual(true);

            CambiarAnimacionMovimiento(true);


            if (transform.position.x >=
                limiteDerecho.position.x - 0.01f)
            {
                LlegarAlLimiteDerecho();
            }
        }


        // =====================================================
        // PLAYER A LA IZQUIERDA
        // =====================================================

        else if (diferenciaX < -0.05f)
        {
            if (transform.position.x <=
                limiteIzquierdo.position.x + 0.01f)
            {
                LlegarAlLimiteIzquierdo();
                return;
            }


            // Acelerar hacia velocidad de persecución.
            velocidadActual =
                Mathf.MoveTowards(
                    velocidadActual,
                    velocidadPersecucionMaxima,
                    aceleracion *
                    Time.deltaTime
                );


            float nuevaX =
                transform.position.x -
                velocidadActual *
                Time.deltaTime;


            nuevaX =
                Mathf.Max(
                    nuevaX,
                    limiteIzquierdo.position.x
                );


            transform.position =
                new Vector3(
                    nuevaX,
                    transform.position.y,
                    transform.position.z
                );


            GirarVisual(false);

            CambiarAnimacionMovimiento(true);


            if (transform.position.x <=
                limiteIzquierdo.position.x + 0.01f)
            {
                LlegarAlLimiteIzquierdo();
            }
        }


        // =====================================================
        // PLAYER CASI EN EL MISMO X
        // =====================================================

        else
        {
            velocidadActual =
                Mathf.MoveTowards(
                    velocidadActual,
                    0f,
                    aceleracion *
                    Time.deltaTime
                );

            CambiarAnimacionMovimiento(false);
        }


        LimitarPosicion();
    }


    // =========================================================
    // LLEGAR AL LÍMITE DERECHO
    // =========================================================

    void LlegarAlLimiteDerecho()
    {
        transform.position =
            new Vector3(
                limiteDerecho.position.x,
                transform.position.y,
                transform.position.z
            );


        persiguiendoJugador = false;

        persecucionBloqueada = true;

        direccionPatrulla = -1;

        velocidadActual = 0f;

        ComprobarReposo();


        Debug.Log(
            "🐍 Serpiente llegó al límite DERECHO."
        );
    }


    // =========================================================
    // LLEGAR AL LÍMITE IZQUIERDO
    // =========================================================

    void LlegarAlLimiteIzquierdo()
    {
        transform.position =
            new Vector3(
                limiteIzquierdo.position.x,
                transform.position.y,
                transform.position.z
            );


        persiguiendoJugador = false;

        persecucionBloqueada = true;

        direccionPatrulla = 1;

        velocidadActual = 0f;

        ComprobarReposo();


        Debug.Log(
            "🐍 Serpiente llegó al límite IZQUIERDO."
        );
    }


    // =========================================================
    // PATRULLAR
    // =========================================================

    void Patrullar()
    {
        if (limiteIzquierdo == null ||
            limiteDerecho == null)
        {
            return;
        }


        // =====================================================
        // REPOSANDO
        // =====================================================

        if (estaReposando)
        {
            velocidadActual =
                Mathf.MoveTowards(
                    velocidadActual,
                    0f,
                    aceleracion *
                    Time.deltaTime
                );


            CambiarAnimacionMovimiento(false);

            tiempoReposo -= Time.deltaTime;


            if (tiempoReposo <= 0f)
            {
                estaReposando = false;

                tiempoDesdeUltimoReposo = 0f;

                CambiarAnimacionMovimiento(true);

                Debug.Log(
                    "🐍 Serpiente terminó de reposar."
                );
            }


            return;
        }


        // =====================================================
        // REPOSO ALEATORIO DURANTE PATRULLA
        // =====================================================

        if (tiempoDesdeUltimoReposo >=
            tiempoMinimoEntreReposos)
        {
            float probabilidad =
                Random.Range(0f, 1f);


            if (probabilidad <=
                probabilidadReposoPatrulla *
                Time.deltaTime)
            {
                IniciarReposoPatrulla();

                return;
            }
        }


        // =====================================================
        // VELOCIDAD DE PATRULLA
        // =====================================================

        velocidadActual =
            Mathf.MoveTowards(
                velocidadActual,
                velocidadPatrullaBase,
                aceleracion *
                Time.deltaTime
            );


        float movimiento =
            direccionPatrulla *
            velocidadActual *
            Time.deltaTime;


        float nuevaX =
            transform.position.x +
            movimiento;


        // =====================================================
        // LÍMITE DERECHO
        // =====================================================

        if (nuevaX >=
            limiteDerecho.position.x)
        {
            nuevaX =
                limiteDerecho.position.x;

            direccionPatrulla = -1;

            velocidadActual = 0f;

            ComprobarReposo();
        }


        // =====================================================
        // LÍMITE IZQUIERDO
        // =====================================================

        else if (nuevaX <=
                 limiteIzquierdo.position.x)
        {
            nuevaX =
                limiteIzquierdo.position.x;

            direccionPatrulla = 1;

            velocidadActual = 0f;

            ComprobarReposo();
        }


        // =====================================================
        // POSICIÓN
        // =====================================================

        transform.position =
            new Vector3(
                nuevaX,
                transform.position.y,
                transform.position.z
            );


        // =====================================================
        // GIRAR
        // =====================================================

        if (direccionPatrulla > 0)
        {
            GirarVisual(true);
        }
        else
        {
            GirarVisual(false);
        }


        // =====================================================
        // ANIMACIÓN
        // =====================================================

        if (!estaReposando)
        {
            CambiarAnimacionMovimiento(true);
        }


        LimitarPosicion();
    }


    // =========================================================
    // DECIDIR SI REPOSA EN EL LÍMITE
    // =========================================================

    void ComprobarReposo()
    {
        float probabilidad =
            Random.Range(0f, 1f);


        // -----------------------------------------------------
        // REPOSAR
        // -----------------------------------------------------

        if (probabilidad <= probabilidadReposo)
        {
            IniciarReposo();

            Debug.Log(
                "🐍 Serpiente decidió REPOSAR en el límite."
            );
        }


        // -----------------------------------------------------
        // CONTINUAR
        // -----------------------------------------------------

        else
        {
            estaReposando = false;

            tiempoReposo = 0f;

            tiempoDesdeUltimoReposo = 0f;

            CambiarAnimacionMovimiento(true);

            Debug.Log(
                "🐍 Serpiente decidió CONTINUAR inmediatamente."
            );
        }
    }


    // =========================================================
    // INICIAR REPOSO
    // =========================================================

    void IniciarReposo()
    {
        estaReposando = true;


        tiempoReposo =
            Random.Range(
                tiempoMinimoReposo,
                tiempoMaximoReposo
            );


        velocidadActual = 0f;


        CambiarAnimacionMovimiento(false);
    }


    // =========================================================
    // REPOSO ALEATORIO DURANTE PATRULLA
    // =========================================================

    void IniciarReposoPatrulla()
    {
        estaReposando = true;


        tiempoReposo =
            Random.Range(
                reposoPatrullaMinimo,
                reposoPatrullaMaximo
            );


        velocidadActual = 0f;

        tiempoDesdeUltimoReposo = 0f;


        CambiarAnimacionMovimiento(false);


        Debug.Log(
            "🐍 Serpiente hizo una pequeña pausa durante su patrulla."
        );
    }


    // =========================================================
    // LIMITAR POSICIÓN
    // =========================================================

    void LimitarPosicion()
    {
        if (limiteIzquierdo == null ||
            limiteDerecho == null)
        {
            return;
        }


        float x =
            Mathf.Clamp(
                transform.position.x,
                limiteIzquierdo.position.x,
                limiteDerecho.position.x
            );


        transform.position =
            new Vector3(
                x,
                transform.position.y,
                transform.position.z
            );
    }


    // =========================================================
    // ANIMACIÓN DE MOVIMIENTO
    // =========================================================

    void CambiarAnimacionMovimiento(bool mover)
    {
        if (animatorSerpiente == null)
        {
            return;
        }


        animatorSerpiente.SetBool(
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
        // GIRAR HACIA EL JUGADOR
        // -----------------------------------------------------

        if (jugador != null)
        {
            if (jugador.position.x >
                transform.position.x)
            {
                GirarVisual(true);
            }
            else if (jugador.position.x <
                     transform.position.x)
            {
                GirarVisual(false);
            }
        }


        // -----------------------------------------------------
        // DETENER MOVIMIENTO
        // -----------------------------------------------------

        velocidadActual = 0f;

        CambiarAnimacionMovimiento(false);


        // -----------------------------------------------------
        // COOLDOWN
        // -----------------------------------------------------

        if (Time.time < siguienteAtaque)
        {
            return;
        }


        // -----------------------------------------------------
        // PREPARACIÓN
        // -----------------------------------------------------

        if (tiempoPreparacionAtaque > 0f)
        {
            preparandoAtaque = true;

            tiempoPreparacionRestante =
                tiempoPreparacionAtaque;

            siguienteAtaque =
                Time.time +
                tiempoEntreAtaques;

            return;
        }


        EjecutarAtaque();
    }


    // =========================================================
    // PREPARACIÓN DEL ATAQUE
    // =========================================================

    void ActualizarPreparacionAtaque()
    {
        preparandoAtaque = true;

        velocidadActual = 0f;

        CambiarAnimacionMovimiento(false);


        // -----------------------------------------------------
        // SEGUIR MIRANDO AL JUGADOR
        // -----------------------------------------------------

        if (jugador != null)
        {
            if (jugador.position.x >
                transform.position.x)
            {
                GirarVisual(true);
            }
            else if (jugador.position.x <
                     transform.position.x)
            {
                GirarVisual(false);
            }
        }


        tiempoPreparacionRestante -=
            Time.deltaTime;


        if (tiempoPreparacionRestante <= 0f)
        {
            preparandoAtaque = false;

            EjecutarAtaque();
        }
    }


    // =========================================================
    // EJECUTAR ATAQUE
    // =========================================================

    void EjecutarAtaque()
    {
        // Si la pisaron justo antes del ataque, se cancela
        if (reaccionando)
        {
            return;
        }


        // -----------------------------------------------------
        // ANIMACIÓN
        // -----------------------------------------------------

        if (animatorSerpiente != null)
        {
            animatorSerpiente.SetTrigger(
                parametroAtaque
            );
        }


        // -----------------------------------------------------
        // DAÑO
        // -----------------------------------------------------

        SistemaVidas vidas =
            FindFirstObjectByType<SistemaVidas>();


        if (vidas != null)
        {
            vidas.RecibirDano(dano, ImagenDerrotaUI.TipoMuerte.Serpiente);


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
        if (EstaMuerto())
        {
            return;
        }


        Debug.Log(
            "⚔️🐍 ¡SERPIENTE PERSEGUIDORA RECIBIÓ GOLPE!"
        );


        vida--;


        Debug.Log(
            "🐍 Vida de serpiente perseguidora: "
            + vida
        );


        if (vida <= 0)
        {
            Debug.Log(
                "💀🐍 ¡SERPIENTE PERSEGUIDORA MURIÓ!"
            );


            Die();
        }
    }


    // =========================================================
    // GIZMOS
    // =========================================================

    private void OnDrawGizmosSelected()
    {
        // -----------------------------------------------------
        // LÍMITES
        // -----------------------------------------------------

        if (limiteIzquierdo != null)
        {
            Gizmos.DrawWireSphere(
                limiteIzquierdo.position,
                0.15f
            );
        }


        if (limiteDerecho != null)
        {
            Gizmos.DrawWireSphere(
                limiteDerecho.position,
                0.15f
            );
        }


        // -----------------------------------------------------
        // LÍNEA ENTRE LÍMITES
        // -----------------------------------------------------

        if (limiteIzquierdo != null &&
            limiteDerecho != null)
        {
            Gizmos.DrawLine(
                limiteIzquierdo.position,
                limiteDerecho.position
            );
        }


        // -----------------------------------------------------
        // RANGO DE DETECCIÓN
        // -----------------------------------------------------

        Gizmos.DrawWireSphere(
            transform.position,
            distanciaDeteccion
        );


        // -----------------------------------------------------
        // RANGO DE ATAQUE
        // -----------------------------------------------------

        Gizmos.DrawWireSphere(
            transform.position,
            distanciaAtaque
        );
    }
}