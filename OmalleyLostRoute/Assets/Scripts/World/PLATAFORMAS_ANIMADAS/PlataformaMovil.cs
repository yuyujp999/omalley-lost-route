using System.Collections.Generic;
using UnityEngine;

public class PlataformaMovil : MonoBehaviour
{
    // =========================================================
    // TIPO DE MOVIMIENTO
    // =========================================================

    public enum TipoMovimiento
    {
        Horizontal = 0,
        VerticalArriba = 1,
        VerticalAbajo = 2,
        CircularDerecha = 3,
        CircularIzquierda = 4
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

    [Header("Movimiento circular")]
    [Min(0f)]
    public float radioCircular = 2f;

    [Min(0f)]
    [Tooltip("Velocidad angular en grados por segundo. 60 = una vuelta cada 6 segundos.")]
    public float velocidadCircular = 60f;

    [Tooltip("Centro independiente de la plataforma. No debe ser hijo de ella. Si falta, se conserva el centro anterior.")]
    public Transform centroCircular;

    [Tooltip("Posicion inicial dentro del circulo, en grados.")]
    public float desfaseAngular;

    [Tooltip("Las plataformas activadas comparten el reloj de fisica del juego. Usar la misma velocidad para encuentros periodicos coordinados.")]
    public bool sincronizarCircular;

    [Header("Pareja circular (opcional)")]
    public PlataformaMovil plataformaPareja;

    [Min(0f)]
    [Tooltip("Separacion de seguridad entre las envolventes de los colliders. Los Gizmos se ponen rojos si no se garantiza.")]
    public float separacionMinima = 0.5f;

    [Header("Pasajeros")]
    [Tooltip("Si está activo, el jugador que está parado encima viaja con la plataforma.")]
    public bool llevarJugador = true;

    // =========================================================
    // VARIABLES
    // =========================================================

    private Rigidbody2D rb;

    private Vector3 posicionInicial;

    private float tiempoMovimiento;
    private double inicioCircular;
    private bool inicializada;

    private bool EsMovimientoCircular =>
        tipoMovimiento == TipoMovimiento.CircularDerecha ||
        tipoMovimiento == TipoMovimiento.CircularIzquierda;

    public bool EsSoporteCircular => isActiveAndEnabled && llevarJugador && EsMovimientoCircular;
    public Vector2 VelocidadSoporteCircular { get; private set; }

    // La posicion inicial es el extremo derecho del circulo, no su centro.
    private Vector3 CentroCircular => centroCircular != null
        ? centroCircular.position
        : (inicializada ? posicionInicial : transform.position)
            - Vector3.right * Mathf.Max(0f, radioCircular);

    private float SentidoCircular =>
        tipoMovimiento == TipoMovimiento.CircularDerecha ? -1f : 1f;

    private double TiempoCircular => sincronizarCircular
        ? Time.fixedTimeAsDouble
        : Time.fixedTimeAsDouble - inicioCircular;

    private Vector3 PosicionCircular(double tiempo)
    {
        double grados = desfaseAngular + SentidoCircular *
            System.Math.Max(0f, velocidadCircular) * tiempo;
        float angulo = (float)(grados % 360.0) * Mathf.Deg2Rad;
        float radio = Mathf.Max(0f, radioCircular);
        Vector3 centro = CentroCircular;
        // Las trayectorias son 2D; conservar el plano Z de la plataforma.
        centro.z = inicializada ? posicionInicial.z : transform.position.z;
        return centro + new Vector3(Mathf.Cos(angulo) * radio, Mathf.Sin(angulo) * radio, 0f);
    }

    // Pasajeros detectados en el último paso de física
    private readonly List<Rigidbody2D> pasajeros =
        new List<Rigidbody2D>();

    // =========================================================
    // INICIO
    // =========================================================

    void Awake()
    {
        posicionInicial = transform.position;
        inicioCircular = Time.fixedTimeAsDouble;
        inicializada = true;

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

    void Start()
    {
        if (EsMovimientoCircular && (centroCircular != null || sincronizarCircular || desfaseAngular != 0f))
            rb.position = PosicionCircular(TiempoCircular);
    }

    // =========================================================
    // FIXED UPDATE (el movimiento va en el ritmo de la física)
    // =========================================================

    void FixedUpdate()
    {
        Vector2 anterior = rb.position;

        Vector3 objetivo = CalcularPosicion(Time.time);

        VelocidadSoporteCircular = EsMovimientoCircular
            ? ((Vector2)objetivo - anterior) / Time.fixedDeltaTime
            : Vector2.zero;

        rb.MovePosition(objetivo);

        // -----------------------------------------------------
        // Modos originales: transporte horizontal. Circular: ambos ejes.
        // (En los modos verticales originales,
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

                if (EsMovimientoCircular)
                {
                    if (pasajero.bodyType != RigidbodyType2D.Dynamic ||
                        EstaSaltando(pasajero))
                        continue;

                    // Un solo transporte, integrado por la fisica. El controlador
                    // conserva su velocidad relativa y no sobrescribe la del soporte.
                    PlayerController jugador = pasajero.GetComponent<PlayerController>();
                    if (jugador != null)
                        jugador.TransportarEnCircular(this, VelocidadSoporteCircular);
                }
                else
                {
                    pasajero.position += new Vector2(movimientoX, 0f);
                }
            }
        }

        pasajeros.Clear();
    }

    // =========================================================
    // DETECTAR QUIÉN ESTÁ ENCIMA
    // =========================================================

    bool EstaSaltando(Rigidbody2D pasajero)
    {
        // El Player usa un impulso vertical de 9. Comparar con la
        // velocidad de soporte evita confundir una subida con un salto.
        return pasajero.linearVelocity.y > Mathf.Max(0f, rb.linearVelocity.y) + 0.1f;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (EsMovimientoCircular)
            RegistrarPasajero(collision);
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        RegistrarPasajero(collision);
    }

    void RegistrarPasajero(Collision2D collision)
    {
        if (!llevarJugador)
            return;

        Rigidbody2D otro = collision.rigidbody;

        if (otro == null || otro.bodyType != RigidbodyType2D.Dynamic)
            return;

        if (!collision.gameObject.CompareTag("Player"))
            return;

        // Solo cuenta si sus pies están sobre la parte de arriba
        if (EsMovimientoCircular)
        {
            if (EstaSaltando(otro))
                return;

            // En este callback, la normal superior apunta hacia la plataforma.
            // Los contactos laterales o inferiores no cuentan como pasajeros.
            bool encima = false;
            for (int i = 0; i < collision.contactCount; i++)
            {
                if (collision.GetContact(i).normal.y < -0.5f)
                {
                    encima = true;
                    break;
                }
            }
            if (!encima)
                return;
        }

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
        if (EsMovimientoCircular)
        {
            return PosicionCircular(TiempoCircular + Time.fixedDeltaTime);
        }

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

    // Envolvente conservadora: incluye colliders de hijos y sus offsets.
    // Usar colliders fisicos, no triggers de deteccion.
    float RadioColision()
    {
        float radio = 0f;
        foreach (Collider2D col in GetComponentsInChildren<Collider2D>())
        {
            if (!col.enabled || col.isTrigger) continue;
            Bounds b = col.bounds;
            Vector2 offset = (Vector2)(b.center - transform.position);
            radio = Mathf.Max(radio, offset.magnitude + ((Vector2)b.extents).magnitude);
        }
        return radio;
    }

    float SeparacionGarantizada()
    {
        return Vector2.Distance(CentroCircular, plataformaPareja.CentroCircular)
            - Mathf.Max(0f, radioCircular) - Mathf.Max(0f, plataformaPareja.radioCircular)
            - RadioColision() - plataformaPareja.RadioColision();
    }

    [ContextMenu("Comprobar pareja circular")]
    void ComprobarParejaCircular()
    {
        if (plataformaPareja == null || plataformaPareja == this ||
            !EsMovimientoCircular || !plataformaPareja.EsMovimientoCircular)
        {
            Debug.LogWarning("Asigna otra plataforma circular como pareja.", this);
            return;
        }
        float margen = Mathf.Max(separacionMinima, plataformaPareja.separacionMinima);
        if (SeparacionGarantizada() < margen)
            Debug.LogWarning("No se garantiza la separacion: aleja los centros o reduce radios/tamano de plataformas. No se detiene el movimiento automaticamente.", this);
        else
            Debug.Log("Envolventes de las orbitas separadas con margen de seguridad.", this);
        if (!sincronizarCircular || !plataformaPareja.sincronizarCircular ||
            !Mathf.Approximately(velocidadCircular, plataformaPareja.velocidadCircular) ||
            tipoMovimiento == plataformaPareja.tipoMovimiento)
            Debug.LogWarning("Para encuentros simetricos usa sincronizacion en ambas, igual velocidad y sentidos opuestos; ajusta los desfases y la altura de los centros.", this);
    }

    static void DibujarCirculo(PlataformaMovil plataforma, Color color)
    {
        Gizmos.color = color;
        Vector3 centro = plataforma.CentroCircular;
        float radio = Mathf.Max(0f, plataforma.radioCircular);
        Vector3 anterior = centro + Vector3.right * radio;
        const int segmentos = 96;
        for (int i = 1; i <= segmentos; i++)
        {
            float angulo = i * 2f * Mathf.PI / segmentos;
            Vector3 siguiente = centro + new Vector3(Mathf.Cos(angulo) * radio, Mathf.Sin(angulo) * radio, 0f);
            Gizmos.DrawLine(anterior, siguiente);
            anterior = siguiente;
        }
        Gizmos.DrawWireSphere(centro, 0.12f);
    }

    void DibujarEncuentro()
    {
        // Muestreo de una vuelta de la plataforma mas lenta. Es una prevision,
        // no una prueba de salto ni de separacion para velocidades distintas.
        float velocidadLenta = Mathf.Min(Mathf.Max(0.01f, velocidadCircular),
            Mathf.Max(0.01f, plataformaPareja.velocidadCircular));
        double periodo = 360.0 / velocidadLenta;
        double ahora = Application.isPlaying ? Time.fixedTimeAsDouble : 0.0;
        float minima = float.PositiveInfinity;
        Vector3 a = Vector3.zero, b = Vector3.zero;
        for (int i = 0; i <= 360; i++)
        {
            double tiempo = ahora + periodo * i / 360.0;
            Vector3 pa = PosicionCircular(tiempo - (sincronizarCircular ? 0.0 : inicioCircular));
            Vector3 pb = plataformaPareja.PosicionCircular(tiempo -
                (plataformaPareja.sincronizarCircular ? 0.0 : plataformaPareja.inicioCircular));
            float distancia = ((Vector2)(pa - pb)).sqrMagnitude;
            if (distancia < minima) { minima = distancia; a = pa; b = pb; }
        }
        float margen = Mathf.Max(separacionMinima, plataformaPareja.separacionMinima);
        Gizmos.color = SeparacionGarantizada() >= margen ? Color.green : Color.red;
        Gizmos.DrawLine(a, b);
        Gizmos.DrawWireSphere((a + b) * 0.5f, 0.3f);
        Gizmos.DrawWireSphere(a, RadioColision());
        Gizmos.DrawWireSphere(b, plataformaPareja.RadioColision());
#if UNITY_EDITOR
        UnityEditor.Handles.Label((a + b) * 0.5f + Vector3.up * 0.5f,
            "Encuentro previsto | distancia centros: " + Mathf.Sqrt(minima).ToString("F2") +
            " | separacion garantizada: " + SeparacionGarantizada().ToString("F2") +
            " | margen: " + margen.ToString("F2"));
#endif
    }

    void OnDrawGizmosSelected()
    {
        Vector3 inicio =
            Application.isPlaying
                ? posicionInicial
                : transform.position;

        if (EsMovimientoCircular)
        {
            DibujarCirculo(this, Color.yellow);
            if (plataformaPareja != null && plataformaPareja != this && plataformaPareja.EsMovimientoCircular)
            {
                DibujarCirculo(plataformaPareja, Color.cyan);
                DibujarEncuentro();
            }
            return;
        }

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
