using UnityEngine;

/// <summary>Coloca el conjunto original desde abajo sin redistribuir sus elementos.</summary>
[DisallowMultipleComponent]
public sealed class AnclarPanelAlBordeInferior : MonoBehaviour
{
    [SerializeField] private Rect marcoReferencia;
    [SerializeField] private Rect contenidoReferencia;
    private RectTransform soporte;
    private Canvas canvas;
    private readonly Vector3[] esquinas = new Vector3[4];

    private void Awake()
    {
        soporte = (RectTransform)transform;
        canvas = GetComponentInParent<Canvas>();
    }

    private void OnEnable() { Canvas.preWillRenderCanvases += Ajustar; }
    private void OnDisable() { Canvas.preWillRenderCanvases -= Ajustar; }

    private void Ajustar()
    {
        Rect segura = new Rect(0f, 0f, Screen.width, Screen.height);
#if UNITY_ANDROID
        if (Screen.safeArea.width > 0f && Screen.safeArea.height > 0f) segura = Screen.safeArea;
#endif
        AjustarArea(segura);
    }

    public void AjustarArea(Rect segura)
    {
        if (soporte == null) Awake();
        if (canvas == null || marcoReferencia.height <= 0f || contenidoReferencia.width <= 0f) return;
        var padre = soporte.parent as RectTransform;
        if (padre == null || segura.width <= 0f || segura.height <= 0f) return;
        Camera camara = canvas.rootCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.rootCanvas.worldCamera;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(padre, segura.min, camara, out Vector2 minimo) ||
            !RectTransformUtility.ScreenPointToLocalPointInRectangle(padre, segura.max, camara, out Vector2 maximo)) return;
        ((RectTransform)canvas.rootCanvas.transform).GetWorldCorners(esquinas);
        float inferior = float.PositiveInfinity;
        foreach (Vector3 esquina in esquinas) inferior = Mathf.Min(inferior, padre.InverseTransformPoint(esquina).y);

        // Espacio de diseno fijo: se conservan las proporciones, posiciones y
        // separaciones originales. Solo reducir si el conjunto no cabe completo.
        float escala = Mathf.Min(1f, Mathf.Min((maximo.x - minimo.x) / contenidoReferencia.width,
            (maximo.y - inferior) / (contenidoReferencia.yMax - marcoReferencia.yMin)));
        if (escala <= 0f) return;
        Vector3 nuevaEscala = Vector3.one * escala;
        if (soporte.localScale != nuevaEscala) soporte.localScale = nuevaEscala;
        Vector3 posicion = padre.TransformPoint(new Vector3(
            (minimo.x + maximo.x) * 0.5f - marcoReferencia.center.x * escala,
            inferior - marcoReferencia.yMin * escala, 0f));
        if ((soporte.position - posicion).sqrMagnitude > 0.0001f) soporte.position = posicion;
        // No se escriben los RectTransform de los botones, del marco ni del titulo:
        // sus animaciones y efectos siguen controlandolos como antes.
    }
}
