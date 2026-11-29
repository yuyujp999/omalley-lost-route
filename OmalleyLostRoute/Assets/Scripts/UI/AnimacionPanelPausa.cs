using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
public class AnimacionPanelPausa : MonoBehaviour
{
    public RectTransform grupoMarcoPrincipal;
    public RectTransform tituloPausa;
    [Min(0.01f)] public float duracionMarco = 0.8f;
    [Min(0f)] public float distanciaMarco = 1200f;
    [Tooltip("Pausa despues de terminar el marco, igual que AnimacionPanelDerrota.")]
    [Min(0f)] public float retrasoTitulo = 0f;
    [Min(0.01f)] public float duracionTitulo = 0.2f;
    [Min(0f)] public float distanciaTitulo = 130f;
    private Vector2 finalMarco, finalTitulo;
    private CanvasGroup alphaTitulo;
    private float alphaOriginal;
    private bool preparado;
    private Coroutine rutina;
    private int ordenOriginalTitulo;
    private bool ordenCambiado;

    // Entrada explicita: PausaUI oculta con CanvasGroup, no con SetActive.
    public void Restaurar()
    {
        if (rutina != null) StopCoroutine(rutina);
        rutina = null;
        if (!preparado) return;
        grupoMarcoPrincipal.anchoredPosition = finalMarco;
        tituloPausa.anchoredPosition = finalTitulo;
        alphaTitulo.alpha = alphaOriginal;
        if (ordenCambiado)
        {
            tituloPausa.SetSiblingIndex(ordenOriginalTitulo);
            ordenCambiado = false;
        }
    }

    public void Reproducir()
    {
        Restaurar();
        if (grupoMarcoPrincipal == null || tituloPausa == null) return;
        if (!preparado)
        {
            finalMarco = grupoMarcoPrincipal.anchoredPosition;
            finalTitulo = tituloPausa.anchoredPosition;
            alphaTitulo = tituloPausa.GetComponent<CanvasGroup>();
            if (alphaTitulo == null) alphaTitulo = tituloPausa.gameObject.AddComponent<CanvasGroup>();
            alphaOriginal = alphaTitulo.alpha;
            preparado = true;
        }
        Canvas.ForceUpdateCanvases();
        float distancia = DistanciaFueraDePantalla(grupoMarcoPrincipal, distanciaMarco, false);
        // UI dibuja los hermanos posteriores por encima: el marco debe tapar el titulo.
        if (tituloPausa.parent == grupoMarcoPrincipal.parent)
        {
            ordenOriginalTitulo = tituloPausa.GetSiblingIndex();
            if (ordenOriginalTitulo > grupoMarcoPrincipal.GetSiblingIndex())
            {
                tituloPausa.SetSiblingIndex(grupoMarcoPrincipal.GetSiblingIndex());
                ordenCambiado = true;
            }
        }
        else
            Debug.LogWarning("Pausa: titulo y marco deben compartir padre para la oclusion.", this);
        float distanciaOculta = Mathf.Max(0f, distanciaTitulo);
        // Fijar el estado inicial antes de que PausaUI haga visible el CanvasGroup.
        grupoMarcoPrincipal.anchoredPosition = finalMarco + Vector2.down * distancia;
        tituloPausa.anchoredPosition = finalTitulo + Vector2.down * distanciaOculta;
        alphaTitulo.alpha = 0f;
        rutina = StartCoroutine(Entrada(distancia, distanciaOculta));
    }

    private static float DistanciaFueraDePantalla(RectTransform objeto, float minimo, bool arriba)
    {
        float distancia = Mathf.Max(0f, minimo);
        Canvas canvas = objeto.GetComponentInParent<Canvas>();
        RectTransform padre = objeto.parent as RectTransform;
        if (canvas == null || padre == null) return distancia;
        var esquinas = new Vector3[4];
        ((RectTransform)canvas.rootCanvas.transform).GetWorldCorners(esquinas);
        float limite = arriba ? float.NegativeInfinity : float.PositiveInfinity;
        foreach (var esquina in esquinas)
        {
            float y = padre.InverseTransformPoint(esquina).y;
            limite = arriba ? Mathf.Max(limite, y) : Mathf.Min(limite, y);
        }
        Bounds limites = RectTransformUtility.CalculateRelativeRectTransformBounds(padre, objeto);
        // Marco: incluir todos sus hijos. Titulo: situar su borde inferior sobre el Canvas.
        return Mathf.Max(distancia, (arriba ? limite - limites.min.y : limites.max.y - limite) + 20f);
    }

    private IEnumerator Entrada(float distancia, float distanciaOculta)
    {
        Vector2 inicioMarco = finalMarco + Vector2.down * distancia;
        Vector2 inicioTitulo = finalTitulo + Vector2.down * distanciaOculta;
        float marco = Mathf.Max(0.01f, duracionMarco);
        float titulo = Mathf.Max(0.01f, duracionTitulo);
        float tiempo = 0f;
        // Misma secuencia y curva que la referencia: primero el marco completo.
        while (tiempo < marco)
        {
            float t = Mathf.Clamp01(tiempo / marco);
            grupoMarcoPrincipal.anchoredPosition = Vector2.LerpUnclamped(
                inicioMarco, finalMarco, 1f - Mathf.Pow(1f - t, 3f));
            alphaTitulo.alpha = 0f;
            yield return null;
            tiempo += Time.unscaledDeltaTime;
        }
        grupoMarcoPrincipal.anchoredPosition = finalMarco;
        if (retrasoTitulo > 0f)
            yield return new WaitForSecondsRealtime(retrasoTitulo);
        tiempo = 0f;
        while (tiempo < titulo)
        {
            float t = Mathf.Clamp01(tiempo / titulo);
            float suave = 1f - Mathf.Pow(1f - t, 3f);
            tituloPausa.anchoredPosition = Vector2.LerpUnclamped(inicioTitulo, finalTitulo, suave);
            alphaTitulo.alpha = alphaOriginal * Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t * 2f));
            yield return null;
            tiempo += Time.unscaledDeltaTime;
        }
        tituloPausa.anchoredPosition = finalTitulo;
        alphaTitulo.alpha = alphaOriginal;
        rutina = null;
    }
    private void OnDisable() { Restaurar(); }
}
