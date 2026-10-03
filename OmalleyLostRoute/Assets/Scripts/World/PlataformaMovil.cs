using System.Collections.Generic;
using UnityEngine;

public class PlataformaMovil : MonoBehaviour
{
    // =========================================================
    // TIPO DE MOVIMIENTO
    // =========================================================

    public enum TipoMovimiento
    {
        Horizontal,
        VerticalArriba,
        VerticalAbajo
    }

    [Header("Tipo de movimiento")]
    public TipoMovimiento tipoMovimiento = TipoMovimiento.Horizontal;

    // =========================================================
    // CONFIGURACIÓN
    // =========================================================

    [Header("Movimiento")]
    public float distancia = 3f;

    [Header("Velocidad")]
    public float velocidad = 2f;

    [Header("Espera en los extremos")]
    public float tiempoEspera = 1.5f;

    [Header("Pasajeros")]
    [Tooltip("Si está activo, el jugador que está parado encima viaja con la plataforma.")]
    public bool llevarJugador = true;

    // =========================================================
    // VARIABLES
    // =========================================================

    private Rigidbody2D rb;

    private Vector3 posicionInicial;

    private float tiempoMovimiento;

    // Pasajeros detectados en el último paso de física
    private readonly List<Rigidbody2D> pasajeros =
        new List<Rigidbody2D>();

    // =========================================================
    // INICIO
    // =========================================================

    void Awake()
    {
        posicionInicial = transform.position;

        // Evitar división entre cero
        if (velocidad <= 0f)
        {
            velocidad = 1f;
        }

        tiempoMovimiento = Mathf.Abs(distancia) / velocidad;

        // -----------------------------------------------------
        // RIGIDBODY KINEMATIC
        // Un collider que se mueve con transform.position y sin
        // Rigidbody2D es "estático" para Unity: se teletransporta
        // cada frame y empuja al jugador de golpe. Con un
        // Rigidbody2D Kinematic la física conoce su velocidad.
        // -----------------------------------------------------

        rb = GetComponent<Rigidbody2D>();

        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody2D>();
        }

        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
    }

    // =========================================================
    // FIXED UPDATE (el movimiento va en el ritmo de la física)
    // =========================================================

    void FixedUpdate()
    {
        Vector2 anterior = rb.position;

        Vector3 objetivo = CalcularPosicion(Time.time);

        rb.MovePosition(objetivo);

        // -----------------------------------------------------
        // LLEVAR A LOS PASAJEROS (solo en horizontal; en vertical
        // la propia física ya sube o baja al jugador)
        // -----------------------------------------------------

        if (llevarJugador && pasajeros.Count > 0)
        {
            float movimientoX = objetivo.x - anterior.x;

            for (int i = 0; i < pasajeros.Count; i++)
            {
                Rigidbody2D pasajero = pasajeros[i];

                if (pasajero == null)
                    continue;

                pasajero.position +=
                    new Vector2(movimientoX, 0f);
            }
        }

        pasajeros.Clear();
    }

    // =========================================================
    // DETECTAR QUIÉN ESTÁ ENCIMA
    // =========================================================

    void OnCollisionStay2D(Collision2D collision)
    {
        if (!llevarJugador)
            return;

        Rigidbody2D otro = collision.rigidbody;

        if (otro == null || otro.bodyType != RigidbodyType2D.Dynamic)
            return;

        if (!collision.gameObject.CompareTag("Player"))
            return;

        // Solo cuenta si sus pies están sobre la parte de arriba
        float toperPlataforma = collision.otherCollider.bounds.max.y;
        float piesPasajero = collision.collider.bounds.min.y;

        if (piesPasajero < toperPlataforma - 0.25f)
            return;

        if (!pasajeros.Contains(otro))
        {
            pasajeros.Add(otro);
        }
    }

    // =========================================================
    // POSICIÓN SEGÚN EL TIEMPO
    // =========================================================

    Vector3 CalcularPosicion(float t)
    {
        // -----------------------------------------------------
        // PLATAFORMA 1: HORIZONTAL
        // -----------------------------------------------------

        if (tipoMovimiento == TipoMovimiento.Horizontal)
        {
            float movimiento =
                Mathf.PingPong(t * velocidad, distancia);

            return posicionInicial +
                   Vector3.right * movimiento;
        }

        // -----------------------------------------------------
        // PLATAFORMA 2: SUBE  /  PLATAFORMA 3: BAJA
        // -----------------------------------------------------

        bool subir =
            tipoMovimiento == TipoMovimiento.VerticalArriba;

        return posicionInicial +
               Vector3.up * DesplazamientoVertical(subir, t);
    }

    // =========================================================
    // MOVIMIENTO VERTICAL
    // =========================================================

    float DesplazamientoVertical(bool subir, float t)
    {
        // Duración completa:
        // subir/bajar + esperar + regresar + esperar

        float ciclo =
            (tiempoMovimiento * 2f) +
            (tiempoEspera * 2f);

        if (ciclo <= 0.0001f || tiempoMovimiento <= 0.0001f)
        {
            return 0f;
        }

        float tiempo = Mathf.Repeat(t, ciclo);

        float destino = subir ? distancia : -distancia;

        // SUBIR / BAJAR
        if (tiempo < tiempoMovimiento)
        {
            return Mathf.Lerp(
                0f,
                destino,
                tiempo / tiempoMovimiento
            );
        }

        // ESPERA EN EL EXTREMO
        if (tiempo < tiempoMovimiento + tiempoEspera)
        {
            return destino;
        }

        // REGRESAR
        if (tiempo < (tiempoMovimiento * 2f) + tiempoEspera)
        {
            float tiempoRegreso =
                tiempo - tiempoMovimiento - tiempoEspera;

            return Mathf.Lerp(
                destino,
                0f,
                tiempoRegreso / tiempoMovimiento
            );
        }

        // ESPERA EN POSICIÓN INICIAL
        return 0f;
    }

    // =========================================================
    // GIZMOS: dibuja el recorrido al seleccionar la plataforma
    // =========================================================

    void OnDrawGizmosSelected()
    {
        Vector3 inicio =
            Application.isPlaying
                ? posicionInicial
                : transform.position;

        Vector3 direccion;

        if (tipoMovimiento == TipoMovimiento.Horizontal)
        {
            direccion = Vector3.right;
        }
        else if (tipoMovimiento == TipoMovimiento.VerticalArriba)
        {
            direccion = Vector3.up;
        }
        else
        {
            direccion = Vector3.down;
        }

        Vector3 fin = inicio + direccion * distancia;

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(inicio, fin);
        Gizmos.DrawWireSphere(inicio, 0.2f);
        Gizmos.DrawWireSphere(fin, 0.2f);
    }
}