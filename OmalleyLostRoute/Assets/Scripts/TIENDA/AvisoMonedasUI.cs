using UnityEngine;

/// <summary>Un solo banner que entra y sale por la derecha sin bloquear la interfaz.</summary>
[DisallowMultipleComponent, RequireComponent(typeof(CanvasGroup))]
public sealed class AvisoMonedasUI : MonoBehaviour
{
    [Min(0.01f)] public float duracionEntrada = 0.35f;
    [Min(0.01f)] public float duracionVisible = 2.5f;
    [Min(0.01f)] public float duracionSalida = 0.3f;
    [Header("Sonidos del banner")]
    [SerializeField] private AudioClip sonidoAparece;
    [SerializeField] private AudioClip sonidoDesaparece;
    [SerializeField, Range(0f, 1f)] private float volumen = 0.18f;
    private AudioSource fuente;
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
        if (sonidoAparece != null || sonidoDesaparece != null)
        {
            fuente = GetComponent<AudioSource>();
            if (fuente == null) fuente = gameObject.AddComponent<AudioSource>();
            fuente.playOnAwake = false;
            fuente.loop = false;
            fuente.spatialBlend = 0f;
            fuente.ignoreListenerPause = true;
            fuente.volume = volumen;
            if (sonidoAparece != null) sonidoAparece.LoadAudioData();
            if (sonidoDesaparece != null) sonidoDesaparece.LoadAudioData();
        }
        Ocultar();
    }

    public void Mostrar()
    {
        Fase anterior = fase;
        // Renovar la espera sin saltos. Durante la salida, regresar desde la posicion actual.
        inicioX = rect.anchoredPosition.x;
        tiempo = 0;
        fase = Mathf.Approximately(inicioX, posicionBase.x) ? Fase.Visible : Fase.Entrada;
        grupo.alpha = 1;
        // Renovar el aviso no vuelve a disparar el sonido de una entrada en curso.
        if (fase == Fase.Entrada && anterior != Fase.Entrada)
            Reproducir(sonidoAparece);
    }

    private void Update()
    {
        if (fase == Fase.Oculto) return;
        tiempo += Time.unscaledDeltaTime;
        if (fase == Fase.Visible)
        {
            if (tiempo >= duracionVisible)
            {
                fase = Fase.Salida;
                tiempo = 0;
                Reproducir(sonidoDesaparece);
            }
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

    private void OnDisable()
    {
        if (fuente != null) fuente.Stop();
        Ocultar();
    }

    private void Reproducir(AudioClip clip)
    {
        if (fuente == null || clip == null) return;
        // Fuente propia: no interrumpe botones ni acumula voces con clics repetidos.
        fuente.Stop();
        fuente.clip = clip;
        fuente.volume = volumen;
        fuente.Play();
    }
}
