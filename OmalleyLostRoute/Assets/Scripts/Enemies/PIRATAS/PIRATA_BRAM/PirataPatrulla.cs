
using UnityEngine;

public class PirataPatrulla : MonoBehaviour
{
    [Header("Distancias de patrulla")]
    public float distanciaIzquierda = 7f;
    public float distanciaDerecha = 0.2f;

    [Header("Movimiento")]
    public float velocidad = 1.5f;
    public float velocidadPersecucion = 3f;
    public float tiempoQuieto = 2f;

    [Header("Deteccion del jugador")]
    public float radioDeteccion = 5f;
    public float margenPersecucion = 0f;

    [Header("Referencias")]
    public Animator animador;
    public SpriteRenderer sprite;
    public Transform jugador;

    private Vector3 puntoInicial;
    private float limiteIzquierdo;
    private float limiteDerecho;
    private float temporizador;

    private int direccion = -1;
    private bool caminando;
    private bool persiguiendo;
    private bool regresando;

    private float destinoRegreso;
    private int direccionEscape = -1;

    void Start()
    {
        if (animador == null)
            animador = GetComponentInChildren<Animator>();

        if (sprite == null)
            sprite = GetComponentInChildren<SpriteRenderer>();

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
                "Asigna el Animator, SpriteRenderer y Player.",
                this
            );

            enabled = false;
            return;
        }

        puntoInicial = transform.position;

        limiteIzquierdo =
            puntoInicial.x - Mathf.Abs(distanciaIzquierda);

        limiteDerecho =
            puntoInicial.x + Mathf.Abs(distanciaDerecha);

        direccion = -1;
        temporizador = tiempoQuieto;

        ActualizarOrientacion();
        ActualizarAnimaciones();
    }

    void Update()
    {
        if (jugador == null)
            return;

        // Comprobar si el jugador sigue dentro de la zona horizontal.
        bool jugadorDentroDeZona =
            jugador.position.x >= limiteIzquierdo - margenPersecucion &&
            jugador.position.x <= limiteDerecho + margenPersecucion;

        // Detectar al jugador únicamente dentro de la zona.
        if (!persiguiendo && !regresando &&
            jugadorDentroDeZona &&
            Vector2.Distance(transform.position, jugador.position)
                <= radioDeteccion)
        {
            persiguiendo = true;
            caminando = false;
        }

        // Solo abandonar la persecución cuando el jugador sale
        // de los límites horizontales de la patrulla.
        if (persiguiendo && !jugadorDentroDeZona)
        {
            // Recordar hacia dónde escapó el jugador.
            direccionEscape =
                jugador.position.x < limiteIzquierdo ? -1 : 1;

            direccion = direccionEscape;
            ActualizarOrientacion();

            persiguiendo = false;
            regresando = true;
            caminando = false;

            // Volver al punto permitido más cercano.
            destinoRegreso = Mathf.Clamp(
                transform.position.x,
                limiteIzquierdo,
                limiteDerecho
            );
        }

        if (persiguiendo)
        {
            PerseguirJugador();
        }
        else if (regresando)
        {
            RegresarAPatrulla();
        }
        else
        {
            Patrullar();
        }

        ActualizarAnimaciones();
    }

    void Patrullar()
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

        MoverHorizontal(destino, velocidad);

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

    void PerseguirJugador()
    {
        float diferencia =
            jugador.position.x - transform.position.x;

        if (Mathf.Abs(diferencia) > 0.05f)
        {
            direccion = diferencia < 0f ? -1 : 1;

            ActualizarOrientacion();

            MoverHorizontal(
                jugador.position.x,
                velocidadPersecucion
            );
        }
    }

    void RegresarAPatrulla()
    {
        MoverHorizontal(destinoRegreso, velocidadPersecucion);

        if (Mathf.Abs(transform.position.x - destinoRegreso) < 0.01f)
        {
            Vector3 posicion = transform.position;
            posicion.x = destinoRegreso;
            transform.position = posicion;

            regresando = false;
            caminando = false;
            temporizador = tiempoQuieto;

            // Mantener la mirada hacia donde escapó el jugador.
            direccion = direccionEscape;
            ActualizarOrientacion();
        }
    }

    void MoverHorizontal(float destino, float velocidadActual)
    {
        Vector3 posicion = transform.position;

        posicion.x = Mathf.MoveTowards(
            posicion.x,
            destino,
            velocidadActual * Time.deltaTime
        );

        transform.position = posicion;
    }

    void ActualizarOrientacion()
    {
        // El sprite original mira hacia la izquierda.
        sprite.flipX = direccion == 1;
    }

    void ActualizarAnimaciones()
    {
        animador.SetBool(
            "Caminando",
            caminando && !persiguiendo && !regresando
        );

        animador.SetBool(
            "Corriendo",
            persiguiendo || regresando
        );
    }

    void OnDrawGizmosSelected()
    {
        Vector3 centro = Application.isPlaying
            ? puntoInicial
            : transform.position;

        float izquierda =
            centro.x - Mathf.Abs(distanciaIzquierda);

        float derecha =
            centro.x + Mathf.Abs(distanciaDerecha);

        Gizmos.color = Color.yellow;

        Gizmos.DrawLine(
            new Vector3(izquierda, centro.y, centro.z),
            new Vector3(derecha, centro.y, centro.z)
        );
    }
}
