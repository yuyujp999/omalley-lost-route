using UnityEngine;

public class PezSalta : MonoBehaviour
{
    // =========================================================
    // SALTO
    // =========================================================

    [Header("SALTO")]
    public float alturaSalto = 2.5f;
    public float duracionSubida = 0.9f;
    public float duracionBajada = 1.0f;

    // =========================================================
    // ESPERA EN EL AGUA
    // =========================================================

    [Header("ESPERA EN EL AGUA")]
    public float tiempoEnAgua = 1.5f;

    // =========================================================
    // ORDEN DE LOS PECES
    // =========================================================

    [Header("ORDEN")]
    public bool esNaranja = false;

    // true = naranja puede saltar
    // false = verde puede saltar
    private static bool turnoNaranja = true;

    private bool primerSalto = true;

    // =========================================================
    // ANIMATOR
    // =========================================================

    [Header("ANIMATOR")]
    public Animator animator;

    public string animacionPez = "PezSalto";

    // =========================================================
    // VARIABLES INTERNAS
    // =========================================================

    private Vector3 posicionAgua;
    private float tiempo;

    private bool subiendo;
    private bool bajando;
    private bool esperando;

    // =========================================================
    // START
    // =========================================================

    private void Start()
    {
        posicionAgua = transform.position;

        tiempo = 0f;

        subiendo = false;
        bajando = false;
        esperando = true;

        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }

        if (animator != null && !string.IsNullOrEmpty(animacionPez))
        {
            animator.Play(animacionPez);
        }
    }

    // =========================================================
    // UPDATE
    // =========================================================

    private void Update()
    {
        // =====================================================
        // ESPERANDO EN EL AGUA
        // =====================================================

        if (esperando)
        {
            // Este pez todavía no tiene el turno
            if (esNaranja != turnoNaranja)
            {
                return;
            }

            // El pez tiene el turno

            // Solamente esperamos antes del PRIMER salto
            if (primerSalto)
            {
                tiempo += Time.deltaTime;

                if (tiempo >= tiempoEnAgua)
                {
                    tiempo = 0f;
                    primerSalto = false;

                    esperando = false;
                    subiendo = true;

                    if (animator != null && !string.IsNullOrEmpty(animacionPez))
                    {
                        animator.Play(animacionPez);
                    }
                }

                return;
            }

            // Después del primer salto,
            // cuando recibe el turno salta inmediatamente
            tiempo = 0f;

            esperando = false;
            subiendo = true;

            if (animator != null && !string.IsNullOrEmpty(animacionPez))
            {
                animator.Play(animacionPez);
            }

            return;
        }

        // =====================================================
        // SUBIENDO
        // =====================================================

        if (subiendo)
        {
            tiempo += Time.deltaTime;

            float progreso = tiempo / duracionSubida;
            progreso = Mathf.Clamp01(progreso);

            float altura =
                Mathf.Sin(progreso * Mathf.PI * 0.5f)
                * alturaSalto;

            transform.position =
                posicionAgua + Vector3.up * altura;

            if (progreso >= 1f)
            {
                tiempo = 0f;

                subiendo = false;
                bajando = true;
            }

            return;
        }

        // =====================================================
        // BAJANDO
        // =====================================================

        if (bajando)
        {
            tiempo += Time.deltaTime;

            float progreso = tiempo / duracionBajada;
            progreso = Mathf.Clamp01(progreso);

            float altura =
                Mathf.Cos(progreso * Mathf.PI * 0.5f)
                * alturaSalto;

            transform.position =
                posicionAgua + Vector3.up * altura;

            if (progreso >= 1f)
            {
                transform.position = posicionAgua;

                tiempo = 0f;

                bajando = false;
                esperando = true;

                // =================================================
                // CAMBIAMOS EL TURNO
                // =================================================

                turnoNaranja = !esNaranja;
            }

            return;
        }
    }
}