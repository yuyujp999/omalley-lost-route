
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BarraMonedasDoblesUI : MonoBehaviour
{
    [Header("Referencias")]
    public Image barraAmarilla;
    public TMP_Text textoTiempo;
    public GameObject[] fichasGrises = new GameObject[8];

    [Header("Animacion")]
    public float duracionEntrada = 0.5f;
    public float duracionSalida = 0.35f;

    [Tooltip("Margen adicional fuera del borde derecho.")]
    public float margenFueraPantalla = 100f;

    private RectTransform rectTransform;
    private RectTransform contenedor;
    private CanvasGroup canvasGroup;
    private Vector2 posicionFinal;
    private Coroutine rutina;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        contenedor = rectTransform.parent as RectTransform;

        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();

        posicionFinal = rectTransform.anchoredPosition;
        OcultarBarra();
    }

    private Vector2 PosicionDerecha()
    {
        float anchoContenedor = contenedor != null
            ? contenedor.rect.width
            : Screen.width;

        float anchoBarra = rectTransform.rect.width *
            Mathf.Abs(rectTransform.localScale.x);

        return posicionFinal + Vector2.right *
            (anchoContenedor + anchoBarra + margenFueraPantalla);
    }

    public void Activar(float duracion)
    {
        if (rutina != null)
            StopCoroutine(rutina);

        rutina = StartCoroutine(
            MostrarYContar(Mathf.Max(0.1f, duracion))
        );
    }

    private IEnumerator MostrarYContar(float duracion)
    {
        Vector2 posicionInicial = PosicionDerecha();

        rectTransform.anchoredPosition = posicionInicial;
        canvasGroup.alpha = 0f;
        OcultarFichas();

        if (textoTiempo != null)
            textoTiempo.text = Mathf.CeilToInt(duracion) + "s";

        // ENTRADA DESDE LA DERECHA
        float tiempo = 0f;

        while (tiempo < duracionEntrada)
        {
            tiempo += Time.deltaTime;

            float t = duracionEntrada > 0f
                ? Mathf.Clamp01(tiempo / duracionEntrada)
                : 1f;

            float suave = 1f - Mathf.Pow(1f - t, 3f);

            rectTransform.anchoredPosition = Vector2.Lerp(
                posicionInicial, posicionFinal, suave
            );

            canvasGroup.alpha = suave;
            yield return null;
        }

        rectTransform.anchoredPosition = posicionFinal;
        canvasGroup.alpha = 1f;

        // CUENTA REGRESIVA
        // Time.time deja de avanzar cuando Time.timeScale = 0.
        float inicio = Time.time;
        int ultimoSegundo = -1;

        while (true)
        {
            float restante = duracion - (Time.time - inicio);

            if (restante <= 0f)
                break;

            int segundos = Mathf.CeilToInt(restante);

            if (textoTiempo != null)
                textoTiempo.text = segundos + "s";

            int cantidadFichas = Mathf.Clamp(
                Mathf.FloorToInt(duracion - restante),
                0,
                fichasGrises.Length
            );

            if (segundos != ultimoSegundo)
            {
                for (int i = 0; i < fichasGrises.Length; i++)
                {
                    if (fichasGrises[i] != null)
                        fichasGrises[i].SetActive(
                            i < cantidadFichas
                        );
                }

                ultimoSegundo = segundos;
            }

            yield return null;
        }

        // FIN DEL EFECTO
        if (textoTiempo != null)
            textoTiempo.text = "0s";

        for (int i = 0; i < fichasGrises.Length; i++)
        {
            if (fichasGrises[i] != null)
                fichasGrises[i].SetActive(true);
        }

        yield return new WaitForSeconds(0.1f);

        // SALIDA HACIA LA DERECHA
        tiempo = 0f;
        Vector2 posicionSalida = PosicionDerecha();

        while (tiempo < duracionSalida)
        {
            tiempo += Time.deltaTime;

            float t = duracionSalida > 0f
                ? Mathf.Clamp01(tiempo / duracionSalida)
                : 1f;

            float suave = t * t * (3f - 2f * t);

            rectTransform.anchoredPosition = Vector2.Lerp(
                posicionFinal, posicionSalida, suave
            );

            canvasGroup.alpha = 1f - suave;
            yield return null;
        }

        OcultarBarra();
        rutina = null;
    }

    private void OcultarFichas()
    {
        if (fichasGrises == null)
            return;

        foreach (GameObject ficha in fichasGrises)
        {
            if (ficha != null)
                ficha.SetActive(false);
        }
    }

    private void OcultarBarra()
    {
        if (canvasGroup == null || rectTransform == null)
            return;

        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
        rectTransform.anchoredPosition = posicionFinal;

        OcultarFichas();

        if (textoTiempo != null)
            textoTiempo.text = "8s";
    }
}
