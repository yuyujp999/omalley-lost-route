using System.Collections;
using UnityEngine;

public class BannerFragmentosCompletados : MonoBehaviour
{
    [Header("ANIMACIÓN DEL BANNER")]
    [SerializeField] private float duracionEntrada = 0.7f;
    [SerializeField] private float tiempoVisible = 3f;
    [SerializeField] private float duracionSalida = 0.6f;

    [Header("EFECTO DE REBOTE")]
    [SerializeField] private float fuerzaRebote = 25f;

    private RectTransform rectTransform;
    private Vector2 posicionFinal;
    private Vector2 posicionFueraDerecha;

    private Coroutine animacionActual;
    private bool animacionIniciada;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();

        if (rectTransform == null)
        {
            Debug.LogError(
                "BannerFragmentosCompletados necesita un RectTransform."
            );

            enabled = false;
            return;
        }

        // Guardar la posición donde debe verse el banner.
        posicionFinal = rectTransform.anchoredPosition;

        // Calcular una posición fuera de la pantalla por la derecha.
        float ancho = rectTransform.rect.width *
                      rectTransform.lossyScale.x;

        posicionFueraDerecha = new Vector2(
            posicionFinal.x + ancho + 500f,
            posicionFinal.y
        );

        // Ocultar el banner al iniciar.
        rectTransform.anchoredPosition = posicionFueraDerecha;
        gameObject.SetActive(false);
    }

    public void MostrarBanner()
    {
        if (!enabled || rectTransform == null)
            return;

        if (animacionActual != null)
            StopCoroutine(animacionActual);

        gameObject.SetActive(true);

        rectTransform.anchoredPosition = posicionFueraDerecha;

        animacionActual = StartCoroutine(AnimarBanner());
    }

    private IEnumerator AnimarBanner()
    {
        // ENTRADA: deslizar desde la derecha con un pequeño rebote.
        float tiempo = 0f;
        Vector2 inicio = posicionFueraDerecha;
        Vector2 destino = posicionFinal;

        while (tiempo < duracionEntrada)
        {
            tiempo += Time.unscaledDeltaTime;

            float progreso = Mathf.Clamp01(
                tiempo / duracionEntrada
            );

            // Curva suave con un pequeño efecto de rebote.
            float suave = 1f - Mathf.Pow(1f - progreso, 3f);

            float rebote = Mathf.Sin(progreso * Mathf.PI) *
                           fuerzaRebote;

            rectTransform.anchoredPosition = Vector2.Lerp(
                inicio,
                destino,
                suave
            ) + new Vector2(rebote, 0f);

            yield return null;
        }

        rectTransform.anchoredPosition = posicionFinal;

        // MANTENER VISIBLE.
        yield return new WaitForSecondsRealtime(tiempoVisible);

        // SALIDA: deslizar suavemente hacia la derecha.
        tiempo = 0f;
        inicio = posicionFinal;
        destino = posicionFueraDerecha;

        while (tiempo < duracionSalida)
        {
            tiempo += Time.unscaledDeltaTime;

            float progreso = Mathf.Clamp01(
                tiempo / duracionSalida
            );

            // Aceleración suave al salir.
            float suave = progreso * progreso;

            rectTransform.anchoredPosition = Vector2.Lerp(
                inicio,
                destino,
                suave
            );

            yield return null;
        }

        rectTransform.anchoredPosition = posicionFueraDerecha;

        // Ocultar sin destruir el objeto.
        gameObject.SetActive(false);

        animacionActual = null;
    }
}