using UnityEngine;

/// <summary>Un solo banner que entra y sale por la derecha sin bloquear la interfaz.</summary>
[DisallowMultipleComponent, RequireComponent(typeof(CanvasGroup))]
public sealed class AvisoMonedasUI : MonoBehaviour
{
    [Min(0.01f)] public float duracionEntrada = 0.35f;
    [Min(0.01f)] public float duracionVisible = 2.5f;
    [Min(0.01f)] public float duracionSalida = 0.3f;
    private CanvasGroup grupo;
    private RectTransform rect;
    private Vector2 posicionBase;
    private float tiempo, inicioX;
    private enum Fase { Oculto, Entrada, Visible, Salida }
    private Fase fase;
    public bool Visible => grupo != null && grupo.alpha > 0.001f;

    // Ancla/pivote derechos: incluso el borde izquierdo termina fuera del Canvas.
    private float XFuera => rect.rect.width + 24f;

    private void Awake()
    {
        grupo = GetComponent<CanvasGroup>();
        rect = (RectTransform)transform;
        posicionBase = rect.anchoredPosition;
        grupo.interactable = grupo.blocksRaycasts = false;
        Ocultar();
    }

    public void Mostrar()
    {
        // Renovar la espera sin saltos. Durante la salida, regresar desde la posicion actual.
        inicioX = rect.anchoredPosition.x;
        tiempo = 0;
        fase = Mathf.Approximately(inicioX, posicionBase.x) ? Fase.Visible : Fase.Entrada;
        grupo.alpha = 1;
    }

    private void Update()
    {
        if (fase == Fase.Oculto) return;
        tiempo += Time.unscaledDeltaTime;
        if (fase == Fase.Visible)
        {
            if (tiempo >= duracionVisible) { fase = Fase.Salida; tiempo = 0; }
            return;
        }
        bool entrando = fase == Fase.Entrada;
        float t = Mathf.Clamp01(tiempo / Mathf.Max(0.01f, entrando ? duracionEntrada : duracionSalida));
        float suavizado = entrando ? 1 - Mathf.Pow(1 - t, 3) : t * t * (3 - 2 * t);
        rect.anchoredPosition = new Vector2(
            Mathf.Lerp(entrando ? inicioX : posicionBase.x, entrando ? posicionBase.x : XFuera, suavizado),
            posicionBase.y);
        if (t < 1) return;
        if (entrando) { fase = Fase.Visible; tiempo = 0; }
        else Ocultar();
    }

    public void Ocultar()
    {
        fase = Fase.Oculto;
        tiempo = 0;
        if (grupo != null) grupo.alpha = 0;
        if (rect != null) rect.anchoredPosition = new Vector2(XFuera, posicionBase.y);
    }

    private void OnDisable() => Ocultar();
}
