using System.Collections;
using UnityEngine;

public class BannerMonedasUI : MonoBehaviour
{
    [Header("Animación")]
    public float duracionApertura = 0.5f;
    public float tiempoVisible = 1.5f;
    public float duracionSalida = 0.35f;

    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;
    private Vector3 escalaFinal;
    private Coroutine animacion;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();

        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();

        escalaFinal = rectTransform.localScale;
        Ocultar();
    }

    private void Ocultar()
    {
        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;

        rectTransform.localScale = new Vector3(
            0.01f,
            escalaFinal.y,
            escalaFinal.z
        );
    }

    public void MostrarBanner()
    {
        if (animacion != null)
            StopCoroutine(animacion);

        gameObject.SetActive(true);

        animacion = StartCoroutine(AnimarBanner());
    }

    private IEnumerator AnimarBanner()
    {
        canvasGroup.alpha = 1f;

        float tiempo = 0f;

        // Abrir el pergamino horizontalmente.
        while (tiempo < duracionApertura)
        {
            tiempo += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(
                tiempo / duracionApertura
            );

            // Apertura con un pequeño rebote.
            float apertura = 1f - Mathf.Pow(1f - t, 3f);

            rectTransform.localScale = new Vector3(
                Mathf.Lerp(0.01f, escalaFinal.x, apertura),
                escalaFinal.y,
                escalaFinal.z
            );

            yield return null;
        }

        rectTransform.localScale = escalaFinal;

        // Mantenerlo visible.
        tiempo = 0f;

        while (tiempo < tiempoVisible)
        {
            tiempo += Time.unscaledDeltaTime;
            yield return null;
        }

        // Cerrar y desvanecer.
        tiempo = 0f;

        while (tiempo < duracionSalida)
        {
            tiempo += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(
                tiempo / duracionSalida
            );

            canvasGroup.alpha = 1f - t;

            rectTransform.localScale = new Vector3(
                Mathf.Lerp(escalaFinal.x, 0.01f, t),
                escalaFinal.y,
                escalaFinal.z
            );

            yield return null;
        }

        Ocultar();
        gameObject.SetActive(false);
        animacion = null;
    }
    private void Update()
{
    if (Input.GetKeyDown(KeyCode.B))
    {
        Debug.Log("PRUEBA: se presionó B");
        MostrarBanner();
    }
}
}