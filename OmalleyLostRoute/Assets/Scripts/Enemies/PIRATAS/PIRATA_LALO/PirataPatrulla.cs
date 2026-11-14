using UnityEngine;

public class PirataPatrulla : MonoBehaviour
{
    [Header("Distancias de patrulla")]
    public float distanciaIzquierda = 7f;
    public float distanciaDerecha = 0.2f;

    [Header("Movimiento")]
    public float velocidad = 1.5f;
    public float velocidadPersecucion = 3f;
    public float tiempoQuieto = 1.5f;

    [Header("Deteccion del jugador")]
    public float radioDeteccion = 6f;

    [Tooltip("Cuanto puede salirse del limite de patrulla para detectar y perseguir al jugador.")]
    public float margenPersecucion = 1.5f;

    [Tooltip("Margen extra para DEJAR de perseguir (evita que parpadee en el borde).")]
    public float margenPerdida = 1f;

    [Tooltip("Diferencia maxima de altura para detectar al jugador.")]
    public float alturaMaxima = 2.5f;

    [Tooltip("Pausa corta al detectar al jugador, antes de empezar a perseguirlo.")]
    public float tiempoReaccion = 0.3f;

    [Header("Deteccion de bordes (evita que vuele)")]
    [Tooltip("Capas que cuentan como piso. Usa la MISMA Ground Layer que el Player.")]
    public LayerMask capaSuelo;

    [Tooltip("Que tan abajo de los pies busca piso adelante.")]
    public float distanciaChequeoSuelo = 0.5f;

    [Header("Alineacion con el suelo (opcional)")]
    [Tooltip("Al iniciar, baja/sube al pirata para que su collider quede pegado al piso.")]
    public bool alinearAlSuelo = false;

    [Tooltip("Ajuste fino (+ sube, - baja) cuando alinearAlSuelo esta activo.")]
    public float ajusteVertical = 0f;

    [Header("Orden de dibujo")]
    [Tooltip("Dibuja al pirata DETRAS del jugador (mismo Sorting Layer, un Order menor).")]
    public bool ponerDetrasDelJugador = true;

    [Header("Combate (cuerpo a cuerpo)")]
    [Tooltip("Distancia a la que se detiene y ataca. Subela si los sprites se ven encimados.")]
    public float distanciaAtaque = 1f;

    [Tooltip("Diferencia maxima de altura para atacar o pegar. Si el jugador esta en otro nivel, no ataca.")]
    public float alturaMaximaAtaque = 1f;

    public int danioJugador = 1;
    public float intervaloAtaque = 1f;

    [Tooltip("Tiempo desde que empieza el ataque hasta que realmente pega. Ajustalo al momento del machetazo en la animacion.")]
    public float tiempoPreparacion = 0.35f;

    [Tooltip("Tolerancia extra de alcance al momento de pegar.")]
    public float toleranciaGolpe = 0.35f;

    [Header("Reaccion al recibir golpe")]
    public float tiempoAturdido = 0.35f;

    [Tooltip("Si esta activo, el pirata retrocede al recibir un golpe. Desactivado = se queda en su lugar.")]
    public bool retrocederAlRecibirGolpe = false;

    [Tooltip("Velocidad del retroceso (solo se usa si 'Retroceder Al Recibir Golpe' esta activo).")]
    public float velocidadRetroceso = 2f;

    [Header("Referencias")]
    public Animator animador;
    public SpriteRenderer sprite;
    public Transform jugador;

    [Header("Sonidos de Lalo")]
    [SerializeField] private AudioClip sonidoEspada;
    [SerializeField] private AudioClip sonidoPasos;
    [SerializeField] private AudioClip sonidoMuerte;
    [SerializeField, Range(0f, 1f)] private float volumenEspada = 0.18f;
    [SerializeField, Range(0f, 1f)] private float volumenPasos = 0.15f;
    [SerializeField, Range(0f, 1f)] private float volumenMuerte = 0.32f;
    private AudioSource audioPasos, audioEfectos;
    private float posicionAudioAnterior, siguientePasoAudio;
    private bool muerteSonoraIniciada;
    private int frameUltimaEspada = -1;

    private void Awake()
    {
        posicionAudioAnterior = transform.position.x;
        if (sonidoPasos != null)
        {
            sonidoPasos.LoadAudioData();
            audioPasos = CrearFuenteAudio("Pasos Lalo");
            // La camara/AudioListener esta a Z = -10 del plano jugable.
            // Evitar atenuar los pasos cercanos solo por esa profundidad.
            audioPasos.minDistance = 10f;
            audioPasos.clip = sonidoPasos;
            audioPasos.volume = volumenPasos;
        }
        if (sonidoEspada != null || sonidoMuerte != null)
        {
            if (sonidoEspada != null) sonidoEspada.LoadAudioData();
            if (sonidoMuerte != null) sonidoMuerte.LoadAudioData();
            audioEfectos = CrearFuenteAudio("Efectos Lalo");
        }
    }

    private AudioSource CrearFuenteAudio(string nombre)
    {
        var objeto = new GameObject(nombre);
        objeto.transform.SetParent(transform, false);
        AudioSource fuente = objeto.AddComponent<AudioSource>();
        fuente.playOnAwake = false;
        fuente.loop = false;
        fuente.spatialBlend = 1f;
        fuente.dopplerLevel = 0f;
        fuente.rolloffMode = AudioRolloffMode.Linear;
        fuente.minDistance = 5f;
        fuente.maxDistance = 20f;
        return fuente;
    }

    private void LateUpdate()
    {
        float desplazamiento = Mathf.Abs(transform.position.x - posicionAudioAnterior);
        posicionAudioAnterior = transform.position.x;
        if (audioPasos == null) return;
        bool moviendose = Time.timeScale > 0f && jugador != null &&
            (vida == null || !vida.EstaMuerto) && !atacando && !Aturdido && !Reaccionando &&
            (caminando || persiguiendo || regresando) && desplazamiento > 0.0001f;
        if (!moviendose)
        {
            audioPasos.Stop();
            siguientePasoAudio = 0f;
            return;
        }
        siguientePasoAudio -= Time.deltaTime;
        if (siguientePasoAudio <= 0f && !audioPasos.isPlaying)
        {
            audioPasos.Play();
            float rapidez = desplazamiento / Mathf.Max(Time.deltaTime, 0.0001f);
            float proporcion = Mathf.Clamp(rapidez / Mathf.Max(velocidad, 0.01f), 0.4f, 1.75f);
            siguientePasoAudio = Mathf.Max(sonidoPasos.length, 0.4f / proporcion);
        }
    }

    // Animation Event en ATTACK_005 (0.625 s): seguir el golpe visible,
    // independientemente del temporizador de dano y de las transiciones.
    private void ReproducirEspada()
    {
        if (!isActiveAndEnabled || Time.timeScale == 0f || muerteSonoraIniciada ||
            (vida != null && vida.EstaMuerto) || !atacando || Aturdido ||
            frameUltimaEspada == Time.frameCount) return;
        frameUltimaEspada = Time.frameCount;
        if (audioPasos != null) audioPasos.Stop();
        if (audioEfectos == null || sonidoEspada == null) return;
        audioEfectos.clip = sonidoEspada;
        audioEfectos.volume = volumenEspada;
        // Play reinicia una sola voz; los golpes no se acumulan.
        audioEfectos.Play();
    }

    public void ReproducirSonidoMuerte()
    {
        if (muerteSonoraIniciada) return;
        muerteSonoraIniciada = true;
        if (audioPasos != null) audioPasos.Stop();
        if (audioEfectos == null) return;
        audioEfectos.Stop();
        if (sonidoMuerte == null) return;
        AudioSource fuente = audioEfectos;
        audioEfectos = null;
        // Conservar la fuente existente hasta terminar, aunque Lalo se oculte.
        fuente.transform.SetParent(null, true);
        fuente.clip = sonidoMuerte;
        fuente.volume = volumenMuerte;
        fuente.Play();
        Destroy(fuente.gameObject, sonidoMuerte.length + 0.1f);
    }

    private void OnDisable()
    {
        if (audioPasos != null) audioPasos.Stop();
        if (audioEfectos != null) audioEfectos.Stop();
        siguientePasoAudio = 0f;
        posicionAudioAnterior = transform.position.x;
    }

    private Vector3 puntoInicial;
    private float limiteIzquierdo;
    private float limiteDerecho;
    private float limiteIzqPersecucion;
    private float limiteDerPersecucion;

    private float temporizador;
    private float siguienteAtaque;
    private float momentoGolpe;
    private float aturdidoHasta;
    private float finReaccion;

    private int direccion = -1;

    private bool caminando;
    private bool persiguiendo;
    private bool regresando;
    private bool atacando;
    private bool preparandoGolpe;
    private bool bloqueadoPorBorde;
    private bool avisoCapaMostrado;

    private float destinoRegreso;

    private PirataVida vida;
    private PlayerController controladorJugador;
    private SistemaVidas sistemaVidas;
    private Collider2D colision;

    private bool Aturdido => Time.time < aturdidoHasta;
    private bool Reaccionando => Time.time < finReaccion;

    private void Start()
    {
        if (animador == null)
            animador = GetComponentInChildren<Animator>();

        if (sprite == null)
            sprite = GetComponentInChildren<SpriteRenderer>();

        vida = GetComponent<PirataVida>();

        colision = GetComponent<Collider2D>();

        if (colision == null)
            colision = GetComponentInChildren<Collider2D>();

        if (jugador == null)
        {
            GameObject objetoJugador =
                GameObject.FindGameObjectWithTag("Player");

            if (objetoJugador != null)
                jugador = objetoJugador.transform;
        }

        if (animador == null || sprite == null || jugador == null)
        {
            Debug.LogError(
                "PirataPatrulla: falta Animator, SpriteRenderer o Player.",
                this
            );

            enabled = false;
            return;
        }

        controladorJugador =
            jugador.GetComponentInParent<PlayerController>();

        if (controladorJugador == null)
            controladorJugador = jugador.GetComponentInChildren<PlayerController>();

        sistemaVidas = FindFirstObjectByType<SistemaVidas>();

        AjustarOrdenDeDibujo();
        AlinearAlSuelo();

        puntoInicial = transform.position;

        limiteIzquierdo =
            puntoInicial.x - Mathf.Abs(distanciaIzquierda);

        limiteDerecho =
            puntoInicial.x + Mathf.Abs(distanciaDerecha);

        // Territorio ampliado: se usa para detectar y perseguir.
        limiteIzqPersecucion =
            limiteIzquierdo - Mathf.Abs(margenPersecucion);

        limiteDerPersecucion =
            limiteDerecho + Mathf.Abs(margenPersecucion);

        temporizador = tiempoQuieto;
        direccion = -1;

        ActualizarOrientacion();
        ActualizarAnimaciones();
    }

    // Dibuja al pirata detras del jugador para que O'Malley nunca
    // quede tapado por el pirata.
    private void AjustarOrdenDeDibujo()
    {
        if (!ponerDetrasDelJugador || sprite == null || jugador == null)
            return;

        SpriteRenderer spriteJugador =
            jugador.GetComponentInChildren<SpriteRenderer>();

        if (spriteJugador == null)
            return;

        sprite.sortingLayerID = spriteJugador.sortingLayerID;
        sprite.sortingOrder = spriteJugador.sortingOrder - 1;
    }

    // Pega el collider del pirata al piso para que sus pies queden
    // a la misma altura que los del jugador.
    private void AlinearAlSuelo()
    {
        if (!alinearAlSuelo || colision == null || capaSuelo.value == 0)
            return;

        Bounds limites = colision.bounds;

        RaycastHit2D golpe = Physics2D.Raycast(
            new Vector2(limites.center.x, limites.min.y + 1f),
            Vector2.down,
            3f,
            capaSuelo
        );

        if (golpe.collider == null || golpe.collider.isTrigger)
            return;

        float diferencia = golpe.point.y - limites.min.y;

        transform.position += new Vector3(
            0f,
            diferencia + ajusteVertical,
            0f
        );
    }

    private void Update()
    {
        if (jugador == null)
            return;

        if (vida != null && vida.EstaMuerto)
            return;

        // Aturdido por un golpe: se queda quieto (o retrocede un poco
        // si 'retrocederAlRecibirGolpe' esta activo) y no hace nada mas.
        if (Aturdido)
        {
            if (retrocederAlRecibirGolpe)
            {
                float lejos =
                    transform.position.x >= jugador.position.x ? 1f : -1f;

                MoverHorizontal(
                    transform.position.x + lejos,
                    velocidadRetroceso,
                    true
                );
            }

            ActualizarAnimaciones();
            return;
        }

        float diferenciaX =
            jugador.position.x - transform.position.x;

        float distanciaHorizontal = Mathf.Abs(diferenciaX);

        float diferenciaY =
            Mathf.Abs(jugador.position.y - transform.position.y);

        bool alturaValida = diferenciaY <= alturaMaxima;

        // Zona donde SI se puede detectar al jugador.
        bool dentroDeZonaDeteccion =
            jugador.position.x >= limiteIzqPersecucion &&
            jugador.position.x <= limiteDerPersecucion;

        // Zona donde se DEJA de perseguir (un poco mas grande).
        float margen = Mathf.Abs(margenPerdida);

        bool dentroDeZonaPersecucion =
            jugador.position.x >= limiteIzqPersecucion - margen &&
            jugador.position.x <= limiteDerPersecucion + margen;

        bool jugadorVivo =
            controladorJugador == null ||
            !controladorJugador.EstaMuerto();

        // Detectar al jugador.
        if (!persiguiendo && !regresando &&
            jugadorVivo &&
            alturaValida &&
            dentroDeZonaDeteccion &&
            distanciaHorizontal <= radioDeteccion)
        {
            persiguiendo = true;
            caminando = false;
            atacando = false;

            // Pausa corta de reaccion antes de perseguir.
            finReaccion = Time.time + Mathf.Max(0f, tiempoReaccion);
        }

        // Dejar de perseguir si se fue, murio o cambio de altura.
        if (persiguiendo &&
            (!jugadorVivo || !alturaValida || !dentroDeZonaPersecucion))
        {
            persiguiendo = false;
            regresando = true;
            caminando = false;
            atacando = false;
            preparandoGolpe = false;
            bloqueadoPorBorde = false;

            destinoRegreso = Mathf.Clamp(
                transform.position.x,
                limiteIzquierdo,
                limiteDerecho
            );
        }

        if (persiguiendo)
        {
            PerseguirJugador(distanciaHorizontal, diferenciaY);
        }
        else if (regresando)
        {
            bloqueadoPorBorde = false;
            RegresarAPatrulla();
        }
        else
        {
            atacando = false;
            preparandoGolpe = false;
            bloqueadoPorBorde = false;
            Patrullar();
        }

        ActualizarAnimaciones();
    }

    // Lo llama PirataVida cuando el pirata recibe un golpe.
    public void AlRecibirGolpe()
    {
        if (vida != null && vida.EstaMuerto)
            return;

        // Cancelar el ataque que estaba preparando.
        preparandoGolpe = false;
        atacando = false;

        aturdidoHasta = Time.time + tiempoAturdido;

        // Aunque lo hayan golpeado por la espalda, se voltea y persigue.
        if (!regresando)
        {
            persiguiendo = true;
            caminando = false;
        }

        if (jugador != null)
        {
            direccion = jugador.position.x < transform.position.x ? -1 : 1;
            ActualizarOrientacion();
        }
    }

    private void Patrullar()
    {
        if (!caminando)
        {
            temporizador -= Time.deltaTime;

            if (temporizador <= 0f)
                caminando = true;

            return;
        }

        float destino = direccion == -1
            ? limiteIzquierdo
            : limiteDerecho;

        MoverHorizontal(destino, velocidad, false);

        if (Mathf.Abs(transform.position.x - destino) < 0.01f)
        {
            Vector3 posicion = transform.position;
            posicion.x = destino;
            transform.position = posicion;

            direccion *= -1;
            caminando = false;
            temporizador = tiempoQuieto;

            ActualizarOrientacion();
        }
    }

    private void PerseguirJugador(
        float distanciaHorizontal,
        float diferenciaY)
    {
        float diferencia =
            jugador.position.x - transform.position.x;

        if (Mathf.Abs(diferencia) > 0.05f)
        {
            direccion = diferencia < 0f ? -1 : 1;
            ActualizarOrientacion();
        }

        // Reaccionando al detectar: se queda mirando al jugador.
        if (Reaccionando)
        {
            atacando = false;
            preparandoGolpe = false;
            bloqueadoPorBorde = false;
            return;
        }

        // Solo ataca si el jugador esta cerca Y a su misma altura.
        bool enAlcance =
            distanciaHorizontal <= distanciaAtaque &&
            diferenciaY <= alturaMaximaAtaque;

        if (enAlcance)
        {
            atacando = true;
            caminando = false;
            bloqueadoPorBorde = false;

            // Empezar a preparar el golpe.
            if (!preparandoGolpe && Time.time >= siguienteAtaque)
            {
                preparandoGolpe = true;
                momentoGolpe = Time.time + Mathf.Max(0.05f, tiempoPreparacion);
            }

            // Llego el momento del machetazo.
            if (preparandoGolpe && Time.time >= momentoGolpe)
            {
                preparandoGolpe = false;

                siguienteAtaque =
                    Time.time + Mathf.Max(0.1f, intervaloAtaque);

                // Solo pega si el jugador sigue al alcance (puede esquivar).
                float distanciaActual =
                    Mathf.Abs(jugador.position.x - transform.position.x);

                float alturaActual =
                    Mathf.Abs(jugador.position.y - transform.position.y);

                if (distanciaActual <= distanciaAtaque + toleranciaGolpe &&
                    alturaActual <= alturaMaximaAtaque)
                    AplicarDanioAlJugador();
            }

            return;
        }

        // Se alejo: cancelar el golpe y seguir persiguiendo.
        atacando = false;
        preparandoGolpe = false;

        float destinoX = Mathf.Clamp(
            jugador.position.x,
            limiteIzqPersecucion,
            limiteDerPersecucion
        );

        // Si no hay piso adelante, se detiene en el borde.
        bool pudoMover = MoverHorizontal(
            destinoX,
            velocidadPersecucion,
            true
        );

        bloqueadoPorBorde = !pudoMover;
    }

    private void AplicarDanioAlJugador()
    {
        // Preferido: pasa por el PlayerController (respeta escudo e invulnerabilidad).
        if (controladorJugador != null)
        {
            controladorJugador.AplicarDanoAlJugador(danioJugador, ImagenDerrotaUI.TipoMuerte.Pirata);
            return;
        }

        // Respaldo si no se encontro el PlayerController.
        if (sistemaVidas == null)
            sistemaVidas = FindFirstObjectByType<SistemaVidas>();

        if (sistemaVidas == null)
        {
            Debug.LogWarning(
                "PirataPatrulla: no se encontro PlayerController ni SistemaVidas.",
                this
            );

            return;
        }

        if (!sistemaVidas.EstaMuerto())
            sistemaVidas.RecibirDano(danioJugador, ImagenDerrotaUI.TipoMuerte.Pirata);
    }

    private void RegresarAPatrulla()
    {
        MoverHorizontal(destinoRegreso, velocidadPersecucion, false);

        if (Mathf.Abs(
            transform.position.x - destinoRegreso
        ) < 0.01f)
        {
            Vector3 posicion = transform.position;
            posicion.x = destinoRegreso;
            transform.position = posicion;

            regresando = false;
            caminando = false;
            atacando = false;
            temporizador = tiempoQuieto;

            ActualizarOrientacion();
        }
    }

    // Revisa si hay piso justo delante de los pies del pirata.
    private bool HayPisoAdelante(float direccionX)
    {
        // Si no se configuro la capa, no se puede revisar.
        if (capaSuelo.value == 0)
        {
            if (!avisoCapaMostrado)
            {
                avisoCapaMostrado = true;

                Debug.LogWarning(
                    "PirataPatrulla: asigna 'Capa Suelo' en el Inspector " +
                    "para que no camine en el aire.",
                    this
                );
            }

            return true;
        }

        if (colision == null)
            return true;

        Bounds limites = colision.bounds;

        Vector2 origen = new Vector2(
            limites.center.x +
            direccionX * (limites.extents.x + 0.1f),
            limites.min.y + 0.1f
        );

        RaycastHit2D golpe = Physics2D.Raycast(
            origen,
            Vector2.down,
            0.1f + Mathf.Max(0.1f, distanciaChequeoSuelo),
            capaSuelo
        );

        return golpe.collider != null && !golpe.collider.isTrigger;
    }

    // Devuelve false si no pudo avanzar porque hay un borde.
    private bool MoverHorizontal(
        float destino,
        float velocidadActual,
        bool revisarBorde)
    {
        Vector3 posicion = transform.position;

        float resta = destino - posicion.x;

        // Ya esta en el destino: no hay nada que mover.
        if (Mathf.Abs(resta) < 0.001f)
            return true;

        if (revisarBorde && !HayPisoAdelante(Mathf.Sign(resta)))
            return false;

        posicion.x = Mathf.MoveTowards(
            posicion.x,
            destino,
            velocidadActual * Time.deltaTime
        );

        // Nunca sale del territorio ampliado.
        posicion.x = Mathf.Clamp(
            posicion.x,
            limiteIzqPersecucion,
            limiteDerPersecucion
        );

        transform.position = posicion;

        return true;
    }

    private void ActualizarOrientacion()
    {
        if (sprite != null)
            sprite.flipX = direccion == -1;
    }

    private void ActualizarAnimaciones()
    {
        if (animador == null)
            return;

        bool aturdido = Aturdido;

        animador.SetBool(
            "Caminando",
            caminando &&
            !persiguiendo &&
            !regresando &&
            !atacando &&
            !aturdido
        );

        animador.SetBool(
            "Corriendo",
            ((persiguiendo &&
              !atacando &&
              !bloqueadoPorBorde &&
              !Reaccionando) ||
             regresando) &&
            !aturdido
        );

        animador.SetBool("Atacando", atacando && !aturdido);
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 centro = Application.isPlaying
            ? puntoInicial
            : transform.position;

        float izquierda =
            centro.x - Mathf.Abs(distanciaIzquierda);

        float derecha =
            centro.x + Mathf.Abs(distanciaDerecha);

        // Patrulla (amarillo).
        Gizmos.color = Color.yellow;

        Gizmos.DrawLine(
            new Vector3(izquierda, centro.y, centro.z),
            new Vector3(derecha, centro.y, centro.z)
        );

        // Territorio de persecucion (naranja).
        Gizmos.color = new Color(1f, 0.5f, 0f);

        Gizmos.DrawLine(
            new Vector3(izquierda - Mathf.Abs(margenPersecucion), centro.y + 0.2f, centro.z),
            new Vector3(derecha + Mathf.Abs(margenPersecucion), centro.y + 0.2f, centro.z)
        );

        // Deteccion (verde): ancho = radio, alto = altura maxima.
        Gizmos.color = Color.green;

        Gizmos.DrawWireCube(
            transform.position,
            new Vector3(radioDeteccion * 2f, alturaMaxima * 2f, 0f)
        );

        // Zona de ataque (rojo): solo ataca si el jugador esta dentro.
        Gizmos.color = Color.red;

        Gizmos.DrawWireCube(
            transform.position,
            new Vector3(
                distanciaAtaque * 2f,
                alturaMaximaAtaque * 2f,
                0f
            )
        );
    }
}