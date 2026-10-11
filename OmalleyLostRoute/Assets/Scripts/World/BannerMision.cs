
using System.Collections;
using UnityEngine;

public class BannerMision : MonoBehaviour
{
    [Header("TIEMPOS")]
    [Min(0f)]
    public float duracionEntrada = 0.7f;

    [Min(0f)]
    public float tiempoVisible = 3f;

    [Min(0f)]
    public float duracionSalida = 0.6f;

    [Header("ANIMACIÓN")]
    public float escalaRebote = 1.08f;

    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;

    private Vector2 posicionFinal;
    private Vector2 posicionFuera;
    private Vector3 escalaOriginal;

    private Coroutine animacion;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();

        canvasGroup = GetComponent<CanvasGroup>();

        if (canvasGroup == null)
        {
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }

        posicionFinal = rectTransform.anchoredPosition;
        escalaOriginal = rectTransform.localScale;

        // El banner empieza fuera de la pantalla, a la derecha.
        float ancho = Screen.width;

        posicionFuera = posicionFinal +
                        new Vector2(ancho + rectTransform.rect.width, 0f);

        rectTransform.anchoredPosition = posicionFuera;
        rectTransform.localScale = escalaOriginal * 0.85f;
        canvasGroup.alpha = 0f;
    }

    private void Start()
    {
        animacion = StartCoroutine(AnimarBanner());
    }

    private IEnumerator AnimarBanner()
    {
        // ENTRADA: deslizar desde la derecha y aparecer.
        yield return AnimarPosicion(
            posicionFuera,
            posicionFinal,
            duracionEntrada,
            true
        );

        // Pequeño rebote al llegar.
        float tiempoRebote = 0f;
        float duracionRebote = 0.15f;

        while (tiempoRebote < duracionRebote)
        {
            tiempoRebote += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(
                tiempoRebote / duracionRebote
            );

            float escala = Mathf.Lerp(
                escalaRebote,
                1f,
                t
            );

            rectTransform.localScale =
                escalaOriginal * escala;

            yield return null;
        }

        rectTransform.localScale = escalaOriginal;

        // PERMANECER VISIBLE.
        yield return new WaitForSecondsRealtime(tiempoVisible);

        // SALIDA: deslizar hacia la derecha y desaparecer.
        yield return AnimarPosicion(
            posicionFinal,
            posicionFuera,
            duracionSalida,
            false
        );

        gameObject.SetActive(false);
        animacion = null;
    }

    private IEnumerator AnimarPosicion(
        Vector2 desde,
        Vector2 hasta,
        float duracion,
        bool esEntrada
    )
    {
        float tiempo = 0f;

        if (duracion <= 0f)
        {
            rectTransform.anchoredPosition = hasta;
            canvasGroup.alpha = esEntrada ? 1f : 0f;
            yield break;
        }

        while (tiempo < duracion)
        {
            tiempo += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(tiempo / duracion);

            // Suaviza el movimiento.
            float suave = t * t * (3f - 2f * t);

            rectTransform.anchoredPosition =
                Vector2.LerpUnclamped(desde, hasta, suave);

            canvasGroup.alpha = esEntrada ? t : 1f - t;

            if (esEntrada)
            {
                float escala = Mathf.Lerp(0.85f, 1f, suave);
                rectTransform.localScale =
                    escalaOriginal * escala;
            }

            yield return null;
        }

        rectTransform.anchoredPosition = hasta;
        canvasGroup.alpha = esEntrada ? 1f : 0f;
    }
}
