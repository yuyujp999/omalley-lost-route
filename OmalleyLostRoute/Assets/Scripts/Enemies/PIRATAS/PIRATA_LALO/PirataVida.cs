using System.Collections;
using UnityEngine;

public class PirataVida : MonoBehaviour
{
    [Header("Vida")]
    public int vidaMaxima = 3;
    public int vidaActual = 3;

    [Header("Restriccion de altura de los golpes")]
    [Tooltip("Si el jugador esta POR DEBAJO del pirata, solo lo golpea si la diferencia entre sus pies es menor a este valor.")]
    public float alturaMaximaDesdeAbajo = 0.5f;

    [Tooltip("Si el jugador esta POR ENCIMA del pirata (salto o plataforma), maxima diferencia entre sus pies para poder golpearlo.")]
    public float alturaMaximaDesdeArriba = 1.5f;

    [Header("Animaciones")]
    public Animator animador;
    public float duracionDanio = 0.25f;
    public float tiempoTirado = 2f;

    [Tooltip("Nombre exacto del estado de muerte en el Animator")]
    public string estadoMuerte = "Die_Lalo";

    [Tooltip("Nombre del Trigger de daño en el Animator")]
    public string parametroDanio = "RecibiendoDanio";

    private bool muerto;
    private bool recibiendoDanio;

    private PirataPatrulla patrulla;
    private Collider2D[] colisiones;

    private Collider2D colliderPirata;
    private Transform jugadorRef;
    private Collider2D colliderJugador;

    public bool EstaMuerto => muerto;

    private void Awake()
    {
        vidaMaxima = Mathf.Max(1, vidaMaxima);
        vidaActual = Mathf.Clamp(vidaActual, 1, vidaMaxima);

        if (animador == null)
            animador = GetComponentInChildren<Animator>();

        patrulla = GetComponent<PirataPatrulla>();

        colisiones = GetComponentsInChildren<Collider2D>(true);

        colliderPirata = GetComponent<Collider2D>();

        if (colliderPirata == null && colisiones.Length > 0)
            colliderPirata = colisiones[0];
    }

    // Revisa que el golpe del jugador sea a una altura valida.
    // Evita que le pegue al pirata desde abajo de su plataforma.
    private bool GolpeValido()
    {
        if (jugadorRef == null)
        {
            if (patrulla != null && patrulla.jugador != null)
            {
                jugadorRef = patrulla.jugador;
            }
            else
            {
                GameObject objetoJugador =
                    GameObject.FindGameObjectWithTag("Player");

                if (objetoJugador != null)
                    jugadorRef = objetoJugador.transform;
            }

            if (jugadorRef != null)
            {
                colliderJugador = jugadorRef.GetComponent<Collider2D>();

                if (colliderJugador == null)
                    colliderJugador =
                        jugadorRef.GetComponentInChildren<Collider2D>();
            }
        }

        if (jugadorRef == null)
            return true;

        // Altura de los pies (parte baja del collider).
        float piesJugador = colliderJugador != null
            ? colliderJugador.bounds.min.y
            : jugadorRef.position.y;

        float piesPirata = colliderPirata != null
            ? colliderPirata.bounds.min.y
            : transform.position.y;

        // Positivo: el pirata esta mas arriba que el jugador.
        float diferencia = piesPirata - piesJugador;

        bool valido;

        if (diferencia > 0f)
        {
            // Jugador por debajo del pirata.
            valido = diferencia <= alturaMaximaDesdeAbajo;
        }
        else
        {
            // Jugador por encima del pirata (salto o plataforma).
            valido = -diferencia <= alturaMaximaDesdeArriba;
        }

        if (!valido)
        {
            Debug.Log(
                "Golpe al pirata bloqueado por altura. " +
                "Diferencia de pies (pirata - jugador): " +
                diferencia.ToString("F2"),
                this
            );
        }

        return valido;
    }

    public void RecibirDanio(int cantidad)
    {
        if (muerto || cantidad <= 0)
            return;

        // El golpe no cuenta si el jugador esta a otra altura.
        if (!GolpeValido())
            return;

        vidaActual = Mathf.Max(0, vidaActual - cantidad);

        Debug.Log(
            "Vida del pirata: " + vidaActual + "/" + vidaMaxima,
            this
        );

        // Si la vida llega a cero, reproducir la muerte.
        if (vidaActual <= 0)
        {
            Morir();
            return;
        }

        // Avisar a la patrulla: cancela su ataque, se aturde y persigue.
        if (patrulla != null)
            patrulla.AlRecibirGolpe();

        // Si todavía tiene vida, reproducir daño.
        if (animador != null && !recibiendoDanio)
        {
            StartCoroutine(AnimacionDanio());
        }
    }

    private IEnumerator AnimacionDanio()
    {
        recibiendoDanio = true;

        animador.ResetTrigger(parametroDanio);
        animador.SetTrigger(parametroDanio);

        yield return new WaitForSeconds(duracionDanio);

        recibiendoDanio = false;
    }

    private void Morir()
    {
        if (muerto)
            return;

        muerto = true;

        StopAllCoroutines();

        // Detener patrulla y persecución.
        if (patrulla != null)
        {
            patrulla.ReproducirSonidoMuerte();
            patrulla.enabled = false;
        }

        // Desactivar colisiones para que no empuje al jugador.
        foreach (Collider2D col in colisiones)
        {
            if (col != null)
                col.enabled = false;
        }

        if (animador == null)
        {
            Debug.LogError(
                "PirataVida: no se encontró el Animator.",
                this
            );

            StartCoroutine(OcultarDespues());
            return;
        }

        animador.enabled = true;
        animador.speed = 1f;

        animador.ResetTrigger(parametroDanio);

        // Reproducir el estado de muerte desde el primer fotograma.
        animador.Play(estadoMuerte, 0, 0f);
        animador.Update(0f);

        Debug.Log(
            "Pirata muerto: reproduciendo " + estadoMuerte,
            this
        );

        StartCoroutine(OcultarDespues());
    }

    private IEnumerator OcultarDespues()
    {
        // Tiempo para reproducir la caída y quedarse tirado.
        yield return new WaitForSeconds(
            Mathf.Max(0.1f, tiempoTirado)
        );

        // Desaparecer al terminar la espera.
        gameObject.SetActive(false);
    }
}