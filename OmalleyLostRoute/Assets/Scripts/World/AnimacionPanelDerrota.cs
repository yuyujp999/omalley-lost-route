
using System.Collections;
using UnityEngine;

[AddComponentMenu("UI/Animacion Panel Derrota")]
public class AnimacionPanelDerrota : MonoBehaviour
{
    // =========================================================
    // OBJETOS A ANIMAR
    // =========================================================

    [Header("OBJETOS A ANIMAR")]
    public RectTransform grupoMarcoPrincipal;
    public RectTransform tituloIslaFallida;

    // =========================================================
    // ANIMACION DEL MARCO
    // =========================================================

    [Header("ANIMACION DEL MARCO")]
    [Min(0.01f)]
    public float duracionMarco = 0.40f;

    [Min(0f)]
    public float distanciaMarco = 650f;

    // =========================================================
    // ANIMACION DEL TITULO
    // =========================================================

    [Header("ANIMACION DEL TITULO")]
    [Min(0f)]
    [Tooltip("Pausa despues de terminar el marco. Usar 0 para la secuencia de referencia.")]
    public float retrasoTitulo = 0f;

    [Min(0.01f)]
    public float duracionTitulo = 0.20f;

    [Min(0f)]
    public float distanciaTitulo = 130f;

    // =========================================================
    // VARIABLES INTERNAS
    // =========================================================

    private Vector2 posicionFinalMarco;
    private Vector2 posicionFinalTitulo;

    private CanvasGroup canvasTitulo;
    private Coroutine animacionActual;

    [SerializeField, HideInInspector] private int versionSecuencia;
    private bool posicionesGuardadas = false;
    private Transform padreTituloOriginal;
    private int ordenTituloOriginal;
    private Vector2 posicionTituloOriginal;
    private bool tituloReubicado;
    private float distanciaMarcoActual;
    private readonly System.Collections.Generic.List<Behaviour> animadoresSuspendidos =
        new System.Collections.Generic.List<Behaviour>();

    [ContextMenu("Aplicar secuencia del video (0.60 segundos)")]
    private void AplicarEntradaRapida()
    {
        duracionMarco = 0.40f;
        retrasoTitulo = 0f;
        duracionTitulo = 0.20f;
        versionSecuencia = 1;
    }

    private void PrepararOrdenVisual()
    {
        padreTituloOriginal = tituloIslaFallida.parent;
        ordenTituloOriginal = tituloIslaFallida.GetSiblingIndex();
        posicionTituloOriginal = tituloIslaFallida.anchoredPosition;
        if (tituloIslaFallida.IsChildOf(grupoMarcoPrincipal))
        {
            tituloIslaFallida.SetParent(grupoMarcoPrincipal.parent, true);
            tituloReubicado = true;
        }
        if (tituloIslaFallida.parent == grupoMarcoPrincipal.parent)
        {
            if (tituloIslaFallida.GetSiblingIndex() > grupoMarcoPrincipal.GetSiblingIndex())
                tituloIslaFallida.SetSiblingIndex(grupoMarcoPrincipal.GetSiblingIndex());
            posicionFinalTitulo = tituloIslaFallida.anchoredPosition;
        }
        else
            Debug.LogWarning("El titulo debe compartir padre con el marco para emerger detras de el.", this);

        // Estos componentes compiten directamente por los mismos RectTransform.
        foreach (RectTransform objeto in new[] { transform as RectTransform, grupoMarcoPrincipal, tituloIslaFallida })
        {
            if (objeto == null) continue;
            foreach (Behaviour componente in objeto.GetComponents<Behaviour>())
            {
                if ((componente is Animator || componente is Animation) && componente.enabled)
                {
                    componente.enabled = false;
                    animadoresSuspendidos.Add(componente);
                    Debug.LogWarning("AnimacionPanelDerrota controla la entrada; se suspende " + componente.GetType().Name + " en " + objeto.name, objeto);
                }
            }
        }
    }

    private float CalcularDistanciaFueraDePantalla()
    {
        RectTransform padre = grupoMarcoPrincipal.parent as RectTransform;
        Canvas canvas = grupoMarcoPrincipal.GetComponentInParent<Canvas>();
        if (padre == null || canvas == null) return Mathf.Max(0, distanciaMarco);
        RectTransform pantalla = canvas.rootCanvas.transform as RectTransform;
        if (pantalla == null) return Mathf.Max(0, distanciaMarco);
        Vector3[] esquinas = new Vector3[4];
        pantalla.GetWorldCorners(esquinas);
        float abajo = float.PositiveInfinity;
        foreach (Vector3 esquina in esquinas)
            abajo = Mathf.Min(abajo, padre.InverseTransformPoint(esquina).y);
        Bounds limites = RectTransformUtility.CalculateRelativeRectTransformBounds(padre, grupoMarcoPrincipal);
        return Mathf.Max(Mathf.Max(0, distanciaMarco), limites.max.y - abajo + 20f);
    }

    // =========================================================
    // AWAKE
    // =========================================================

    private void Awake()
    {
        if (versionSecuencia < 1)
        {
            AplicarEntradaRapida();
            versionSecuencia = 1;
        }
        GuardarPosiciones();
    }

    // =========================================================
    // GUARDAR POSICIONES ORIGINALES
    // =========================================================

    private void GuardarPosiciones()
    {
        if (posicionesGuardadas)
            return;

        if (grupoMarcoPrincipal == null ||
            tituloIslaFallida == null)
        {
            Debug.LogError(
                "AnimacionPanelDerrota: faltan referencias " +
                "del marco o del titulo."
            );

            return;
        }

        posicionFinalMarco =
            grupoMarcoPrincipal.anchoredPosition;

        posicionFinalTitulo =
            tituloIslaFallida.anchoredPosition;

        canvasTitulo =
            tituloIslaFallida.GetComponent<CanvasGroup>();

        if (canvasTitulo == null)
        {
            canvasTitulo =
                tituloIslaFallida.gameObject
                    .AddComponent<CanvasGroup>();
        }

        posicionesGuardadas = true;
    }

    // =========================================================
    // AL MOSTRAR EL PANEL DE DERROTA
    // =========================================================

    private void OnEnable()
    {
        GuardarPosiciones();

        if (!posicionesGuardadas)
            return;

        if (animacionActual != null)
        {
            StopCoroutine(animacionActual);
            animacionActual = null;
        }

        PrepararOrdenVisual();
        distanciaMarcoActual = CalcularDistanciaFueraDePantalla();

        // Colocar el marco debajo de su posicion final.
        grupoMarcoPrincipal.anchoredPosition =
            posicionFinalMarco +
            Vector2.down * distanciaMarcoActual;

        // Colocar el titulo debajo de su posicion final.
        tituloIslaFallida.anchoredPosition =
            posicionFinalTitulo +
            Vector2.down * distanciaTitulo;

        // Ocultar el titulo inicialmente.
        canvasTitulo.alpha = 0f;

        // Secuencia estricta: marco completo y despues titulo.
        animacionActual =
            StartCoroutine(AnimarEntrada());
    }

    // =========================================================
    // ANIMACION DE ENTRADA
    // =========================================================

    private IEnumerator AnimarEntrada()
    {
        Vector2 inicioMarco = posicionFinalMarco + Vector2.down * distanciaMarcoActual;
        Vector2 inicioTitulo = posicionFinalTitulo + Vector2.down * distanciaTitulo;
        float marcoSegundos = Mathf.Max(0.01f, duracionMarco);
        float tituloSegundos = Mathf.Max(0.01f, duracionTitulo);
        float tiempo = 0f;

        // No avanzar un frame antes de dibujar el estado inicial fuera de pantalla.
        while (tiempo < marcoSegundos)
        {
            float t = Mathf.Clamp01(tiempo / marcoSegundos);
            grupoMarcoPrincipal.anchoredPosition = Vector2.LerpUnclamped(
                inicioMarco, posicionFinalMarco, 1f - Mathf.Pow(1f - t, 3f));
            canvasTitulo.alpha = 0f;
            yield return null;
            tiempo += Time.unscaledDeltaTime;
        }
        grupoMarcoPrincipal.anchoredPosition = posicionFinalMarco;

        // Retraso ahora significa pausa DESPUES del marco; por defecto no hay ninguna.
        if (retrasoTitulo > 0f)
            yield return new WaitForSecondsRealtime(retrasoTitulo);
        tiempo = 0f;
        while (tiempo < tituloSegundos)
        {
            float t = Mathf.Clamp01(tiempo / tituloSegundos);
            float suave = 1f - Mathf.Pow(1f - t, 3f);
            tituloIslaFallida.anchoredPosition = Vector2.LerpUnclamped(inicioTitulo, posicionFinalTitulo, suave);
            canvasTitulo.alpha = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t * 2f));
            yield return null;
            tiempo += Time.unscaledDeltaTime;
        }
        tituloIslaFallida.anchoredPosition = posicionFinalTitulo;
        canvasTitulo.alpha = 1f;
        animacionActual = null;
    }

    // =========================================================
    // AL OCULTAR EL PANEL
    // =========================================================

    private void OnDisable()
    {
        if (animacionActual != null)
        {
            StopCoroutine(animacionActual);
            animacionActual = null;
        }

        if (!posicionesGuardadas)
            return;

        // Restaurar las posiciones originales.
        grupoMarcoPrincipal.anchoredPosition =
            posicionFinalMarco;

        tituloIslaFallida.anchoredPosition =
            posicionFinalTitulo;

        if (padreTituloOriginal != null)
        {
            if (tituloReubicado) tituloIslaFallida.SetParent(padreTituloOriginal, true);
            tituloIslaFallida.SetSiblingIndex(ordenTituloOriginal);
            tituloIslaFallida.anchoredPosition = posicionTituloOriginal;
            posicionFinalTitulo = posicionTituloOriginal;
            tituloReubicado = false;
        }
        foreach (Behaviour componente in animadoresSuspendidos)
            if (componente != null) componente.enabled = true;
        animadoresSuspendidos.Clear();
        if (canvasTitulo != null)
            canvasTitulo.alpha = 1f;
    }
}
