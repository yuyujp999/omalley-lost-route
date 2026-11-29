
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class BannerMonedasUI : MonoBehaviour
{
    [Header("Pergamino abierto")]
    public Sprite spriteAbierto;

    [Header("Duracion")]
    public float duracionEntrada = 0.5f;
    public float tiempoVisible = 2f;
    public float duracionSalida = 0.45f;

    [Header("Movimiento")]
    public float distanciaFueraPantalla = 100f;

    [Range(0.7f, 1f)]
    public float escalaInicial = 0.9f;

    private RectTransform rectTransform;
    private RectTransform contenedor;
    private CanvasGroup canvasGroup;
    private Image imagen;

    private Vector2 posicionFinal;
    private Vector3 escalaFinal;
    private Coroutine animacion;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        contenedor = rectTransform.parent as RectTransform;
        imagen = GetComponent<Image>();

        canvasGroup = GetComponent<CanvasGroup>();

        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();

        posicionFinal = rectTransform.anchoredPosition;
        escalaFinal = rectTransform.localScale;

        if (imagen != null && spriteAbierto != null)
            imagen.sprite = spriteAbierto;

        Ocultar();
    }

    private Vector2 PosicionDerecha()
    {
        float anchoContenedor = contenedor != null
            ? contenedor.rect.width
            : Screen.width;

        float anchoBanner = rectTransform.rect.width
            * Mathf.Abs(escalaFinal.x);

        return posicionFinal + Vector2.right *
            (anchoContenedor + anchoBanner
            + distanciaFueraPantalla);
    }

    private void Ocultar()
    {
        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;

        rectTransform.anchoredPosition = PosicionDerecha();
        rectTransform.localScale = escalaFinal * escalaInicial;
    }

    public void MostrarBanner()
    {
        if (imagen == null || spriteAbierto == null)
        {
            Debug.LogError(
                "BannerMonedasUI: asigna el sprite abierto."
            );
            return;
        }

        if (animacion != null)
            StopCoroutine(animacion);

        imagen.sprite = spriteAbierto;
        rectTransform.anchoredPosition = PosicionDerecha();
        rectTransform.localScale = escalaFinal * escalaInicial;
        canvasGroup.alpha = 0f;

        animacion = StartCoroutine(AnimarBanner());
    }

    private IEnumerator AnimarBanner()
    {
        Vector2 posicionInicial = PosicionDerecha();
        Vector3 escalaPequena = escalaFinal * escalaInicial;
        float tiempo = 0f;

        // ENTRADA
        while (tiempo < duracionEntrada)
        {
            tiempo += Time.unscaledDeltaTime;

            float t = duracionEntrada > 0f
                ? Mathf.Clamp01(tiempo / duracionEntrada)
                : 1f;

            float suave = 1f - Mathf.Pow(1f - t, 3f);

            rectTransform.anchoredPosition = Vector2.Lerp(
                posicionInicial, posicionFinal, suave
            );

            rectTransform.localScale = Vector3.Lerp(
                escalaPequena, escalaFinal, suave
            );

            canvasGroup.alpha = suave;

            yield return null;
        }

        rectTransform.anchoredPosition = posicionFinal;
        rectTransform.localScale = escalaFinal;
        canvasGroup.alpha = 1f;

        // PERMANECER VISIBLE
        yield return new WaitForSecondsRealtime(tiempoVisible);

        // SALIDA
        tiempo = 0f;
        Vector2 posicionSalida = PosicionDerecha();

        while (tiempo < duracionSalida)
        {
            tiempo += Time.unscaledDeltaTime;

            float t = duracionSalida > 0f
                ? Mathf.Clamp01(tiempo / duracionSalida)
                : 1f;

            float suave = t * t * (3f - 2f * t);

            rectTransform.anchoredPosition = Vector2.Lerp(
                posicionFinal, posicionSalida, suave
            );

            rectTransform.localScale = Vector3.Lerp(
                escalaFinal, escalaPequena, suave
            );

            canvasGroup.alpha = 1f - suave;

            yield return null;
        }

        Ocultar();
        animacion = null;
    }
}
