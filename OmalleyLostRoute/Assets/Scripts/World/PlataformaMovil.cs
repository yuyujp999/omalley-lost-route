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

    // =========================================================
    // VARIABLES
    // =========================================================

    private Vector3 posicionInicial;

    private float tiempoMovimiento;

    // =========================================================
    // INICIO
    // =========================================================

    void Start()
    {
        posicionInicial = transform.position;

        // Evitar división entre cero
        if (velocidad <= 0f)
        {
            velocidad = 1f;
        }

        tiempoMovimiento = distancia / velocidad;
    }

    // =========================================================
    // UPDATE
    // =========================================================

    void Update()
    {
        // -----------------------------------------------------
        // PLATAFORMA 1: HORIZONTAL
        // -----------------------------------------------------

        if (tipoMovimiento == TipoMovimiento.Horizontal)
        {
            float movimiento =
                Mathf.PingPong(Time.time * velocidad, distancia);

            transform.position =
                posicionInicial +
                Vector3.right * movimiento;
        }

        // -----------------------------------------------------
        // PLATAFORMA 2: SUBE
        // -----------------------------------------------------

        else if (tipoMovimiento == TipoMovimiento.VerticalArriba)
        {
            MoverVertical(true);
        }

        // -----------------------------------------------------
        // PLATAFORMA 3: BAJA
        // -----------------------------------------------------

        else if (tipoMovimiento == TipoMovimiento.VerticalAbajo)
        {
            MoverVertical(false);
        }
    }

    // =========================================================
    // MOVIMIENTO VERTICAL
    // =========================================================

    void MoverVertical(bool subir)
    {
        // Duración completa:
        // subir/bajar + esperar + regresar + esperar

        float ciclo =
            (tiempoMovimiento * 2f) +
            (tiempoEspera * 2f);

        float tiempo =
            Mathf.Repeat(Time.time, ciclo);

        float posicion;

        // =====================================================
        // SUBIR / BAJAR
        // =====================================================

        if (tiempo < tiempoMovimiento)
        {
            float porcentaje =
                tiempo / tiempoMovimiento;

            if (subir)
            {
                posicion =
                    Mathf.Lerp(0f, distancia, porcentaje);
            }
            else
            {
                posicion =
                    Mathf.Lerp(0f, -distancia, porcentaje);
            }
        }

        // =====================================================
        // ESPERA EN EL EXTREMO
        // =====================================================

        else if (tiempo < tiempoMovimiento + tiempoEspera)
        {
            if (subir)
            {
                posicion = distancia;
            }
            else
            {
                posicion = -distancia;
            }
        }

        // =====================================================
        // REGRESAR
        // =====================================================

        else if (tiempo <
                 (tiempoMovimiento * 2f) +
                 tiempoEspera)
        {
            float tiempoRegreso =
                tiempo -
                tiempoMovimiento -
                tiempoEspera;

            float porcentaje =
                tiempoRegreso / tiempoMovimiento;

            if (subir)
            {
                posicion =
                    Mathf.Lerp(distancia, 0f, porcentaje);
            }
            else
            {
                posicion =
                    Mathf.Lerp(-distancia, 0f, porcentaje);
            }
        }

        // =====================================================
        // ESPERA EN POSICIÓN INICIAL
        // =====================================================

        else
        {
            posicion = 0f;
        }

        transform.position =
            posicionInicial +
            Vector3.up * posicion;
    }
}