
using UnityEngine;

public class Coin : MonoBehaviour
{
    [Header("VALOR DE LA MONEDA")]
    public int value = 1;

    [Header("MONEDA DOBLE")]
    [Tooltip("Si está activado, esta moneda puede mostrar la animación x2 cuando la Bolsa de Oro esté activa.")]
    public bool monedaDoble = false;

    private Animator animator;

    private static SonidoMoneda sonidoMoneda;

    private bool recogida = false;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        ActualizarAnimacion();
    }

    private void Start()
    {
        ActualizarAnimacion();
    }

    private void OnEnable()
    {
        recogida = false;
        ActualizarAnimacion();
    }

    private void OnValidate()
    {
        if (animator == null)
            animator = GetComponent<Animator>();
    }

    private void Update()
    {
        ActualizarAnimacion();
    }

    private void ActualizarAnimacion()
    {
        if (animator == null)
            return;

        bool monedasDoblesActivas = false;

        if (ContadorMonedas.instancia != null)
        {
            monedasDoblesActivas =
                ContadorMonedas.instancia.MonedasDoblesActivas;
        }

        bool mostrarDoble =
            monedaDoble && monedasDoblesActivas;

        animator.SetBool("MonedasDobles", mostrarDoble);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (recogida || !other.CompareTag("Player"))
            return;

        recogida = true;

        // REPRODUCIR SONIDO DE RECOLECCIÓN
        if (sonidoMoneda == null)
        {
            sonidoMoneda =
                FindFirstObjectByType<SonidoMoneda>();
        }

        if (sonidoMoneda != null)
        {
            sonidoMoneda.ReproducirMoneda();
        }
        else
        {
            Debug.LogWarning(
                "No se encontró un objeto con el script SonidoMoneda."
            );
        }

        // AGREGAR MONEDA AL CONTADOR
        if (ContadorMonedas.instancia != null)
        {
            ContadorMonedas.instancia.AgregarMoneda(value);
        }
        else if (LevelManager.Instance != null)
        {
            LevelManager.Instance.AddCoins(value);
        }

        // DESTRUIR MONEDA
        Destroy(gameObject);
    }
}
