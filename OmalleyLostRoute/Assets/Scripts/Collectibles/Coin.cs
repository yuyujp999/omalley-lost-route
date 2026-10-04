using UnityEngine;

public class Coin : MonoBehaviour
{
    [Header("VALOR DE LA MONEDA")]
    public int value = 1;

    [Header("MONEDA DOBLE")]
    [Tooltip("Si está activado, esta moneda puede mostrar la animación x2 cuando la Bolsa de Oro esté activa.")]
    public bool monedaDoble = false;

    private Animator animator;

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
        ActualizarAnimacion();
    }

    private void OnValidate()
    {
        if (animator == null)
            animator = GetComponent<Animator>();

        // No activamos x2 aquí.
        // La animación se controla durante el juego
        // dependiendo de si la Bolsa de Oro está activa.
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

        // La moneda SOLO muestra x2 si:
        // 1. Esta moneda está marcada como Moneda Doble
        // 2. La Bolsa de Oro está activa
        bool mostrarDoble =
            monedaDoble && monedasDoblesActivas;

        animator.SetBool("MonedasDobles", mostrarDoble);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
            return;

        // =====================================================
        // AGREGAR LA MONEDA AL CONTADOR
        // =====================================================

        if (ContadorMonedas.instancia != null)
        {
            ContadorMonedas.instancia.AgregarMoneda(value);
        }
        else
        {
            // Respaldo por si el contador no existe.
            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.AddCoins(value);
            }
        }

        // =====================================================
        // DESTRUIR MONEDA
        // =====================================================

        Destroy(gameObject);
    }
}