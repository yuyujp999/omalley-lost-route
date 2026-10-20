using System.Collections;
using UnityEngine;

/// <summary>
/// Hace que un panel de UI aparezca con una animación suave y rápida:
/// - Fade desde transparente
/// - Pequeño efecto "pop" de escala
/// - Entrada con Ease Out
/// - Funciona aunque Time.timeScale = 0
///
/// Úsalo en PanelCompletado, PanelDerrota, etc.
/// </summary>
[RequireComponent(typeof(CanvasGroup))]
public class PanelFadeIn : MonoBehaviour
{
    [Header("========== ENTRADA DEL PANEL ==========")]

    [Tooltip("Duración total de la animación. Recomendado: 0.35 - 0.50")]
    [Range(0.15f, 1f)]
    public float duracion = 0.42f;

    [Tooltip("Pequeño retraso antes de aparecer.")]
    [Range(0f, 0.5f)]
    public float retraso = 0.03f;


    [Header("========== FADE ==========")]

    [Tooltip("Qué tan rápido aparece el panel.")]
    [Range(0f, 1f)]
    public float alphaInicial = 0f;


    [Header("========== EFECTO POP ==========")]

    [Tooltip("Activa el pequeño efecto de crecimiento al aparecer.")]
    public bool usarEscala = true;

    [Tooltip("Escala inicial del panel. 0.90 = 90% de su tamaño.")]
    [Range(0.7f, 1f)]
    public float escalaInicial = 0.90f;


    [Header("========== SUAVIZADO ==========")]

    [Tooltip("Qué tan suave termina la animación.")]
    [Range(1f, 5f)]
    public float suavizado = 2.2f;


    private CanvasGroup grupo;
    private Vector3 escalaOriginal;
    private Coroutine animacionActual;


    private void Awake()
    {
        grupo = GetComponent<CanvasGroup>();
        escalaOriginal = transform.localScale;
    }


    private void OnEnable()
    {
        if (grupo == null)
            grupo = GetComponent<CanvasGroup>();

        // La derrota tiene su propia secuencia coordinada de marco y titulo.
        // Evitar una segunda entrada por alpha/escala encima de esa secuencia.
        AnimacionPanelDerrota entradaDerrota = GetComponent<AnimacionPanelDerrota>();
        if (entradaDerrota != null && entradaDerrota.enabled)
        {
            if (animacionActual != null) StopCoroutine(animacionActual);
            animacionActual = null;
            grupo.alpha = 1f;
            grupo.interactable = true;
            grupo.blocksRaycasts = true;
            return;
        }

        // Detener una animación anterior si existiera.
        if (animacionActual != null)
        {
            StopCoroutine(animacionActual);
        }

        // Estado inicial.
        grupo.alpha = alphaInicial;

        grupo.interactable = false;
        grupo.blocksRaycasts = false;

        if (usarEscala)
        {
            transform.localScale = escalaOriginal * escalaInicial;
        }
        else
        {
            transform.localScale = escalaOriginal;
        }

        // Comenzar animación.
        animacionActual = StartCoroutine(Aparecer());
    }


    private IEnumerator Aparecer()
    {
        // Pequeña espera usando tiempo real.
        if (retraso > 0f)
        {
            yield return new WaitForSecondsRealtime(retraso);
        }

        float tiempo = 0f;

        while (tiempo < duracion)
        {
            tiempo += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(tiempo / duracion);

            // =========================================
            // CURVA DE ENTRADA
            // =========================================
            //
            // Empieza rápido y termina suavemente.
            //
            float suave = 1f - Mathf.Pow(1f - t, suavizado);


            // =========================================
            // FADE
            // =========================================

            grupo.alpha = Mathf.Lerp(
                alphaInicial,
                1f,
                suave
            );


            // =========================================
            // POP DE ESCALA
            // =========================================

            if (usarEscala)
            {
                transform.localScale = Vector3.Lerp(
                    escalaOriginal * escalaInicial,
                    escalaOriginal,
                    suave
                );
            }


            yield return null;
        }


        // =========================================
        // ESTADO FINAL
        // =========================================

        grupo.alpha = 1f;

        transform.localScale = escalaOriginal;

        grupo.interactable = true;
        grupo.blocksRaycasts = true;

        animacionActual = null;
    }


    private void OnDisable()
    {
        if (animacionActual != null)
        {
            StopCoroutine(animacionActual);
            animacionActual = null;
        }

        // Restaurar completamente el panel.
        if (grupo != null)
        {
            grupo.alpha = 1f;
            grupo.interactable = true;
            grupo.blocksRaycasts = true;
        }

        transform.localScale = escalaOriginal;
    }
}