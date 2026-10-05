using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PausaUI : MonoBehaviour
{
    [Header("Panel de pausa")]
    public RectTransform panelPausa;

    [Header("Botones (opcional: se conectan solos)")]
    public Button botonPausa;
    public Button botonContinuar;
    public Button botonMenu;
    public Button botonReiniciar;

    [Header("Configuración")]
    public float duracionEntrada = 0.6f;
    public float duracionSalida = 0.35f;
    public string nombreEscenaMenu = "MenuPrincipal";
    public bool permitirTeclaEscape = true;
    public bool mostrarDiagnostico = true;

    private Vector2 posicionFinal;
    private Vector2 posicionAbajo;
    private CanvasGroup grupo;
    private Canvas canvas;

    private bool inicializado = false;
    private bool estaPausado = false;
    private Coroutine animacionActual;

    private void Awake()
    {
        Inicializar();
        ConectarBotones();
    }

    private void Update()
    {
        if (permitirTeclaEscape && Input.GetKeyDown(KeyCode.Escape))
        {
            if (estaPausado) CerrarPausa();
            else AbrirPausa();
        }
    }

    private void Inicializar()
    {
        if (inicializado)
            return;

        if (panelPausa == null)
        {
            Debug.LogError("PausaUI: falta asignar 'Panel Pausa' en el Inspector.");
            return;
        }

        canvas = panelPausa.GetComponentInParent<Canvas>();

        // Posición normal del panel (la del editor)
        posicionFinal = panelPausa.anchoredPosition;

        // CanvasGroup para ocultar SIN desactivar el objeto
        grupo = panelPausa.GetComponent<CanvasGroup>();
        if (grupo == null)
            grupo = panelPausa.gameObject.AddComponent<CanvasGroup>();

        Ocultar();

        inicializado = true;
    }

    private void CalcularPosicionAbajo()
    {
        Canvas.ForceUpdateCanvases();

        float alturaCanvas = canvas != null
            ? canvas.GetComponent<RectTransform>().rect.height
            : Screen.height;

        // Muy por debajo de la pantalla
        posicionAbajo = new Vector2(
            posicionFinal.x,
            posicionFinal.y - alturaCanvas - panelPausa.rect.height - 200f
        );
    }

    private void Ocultar()
    {
        CalcularPosicionAbajo();
        panelPausa.anchoredPosition = posicionAbajo;
        grupo.alpha = 0f;
        grupo.interactable = false;
        grupo.blocksRaycasts = false;
    }

    private void Mostrar()
    {
        grupo.alpha = 1f;
        grupo.interactable = true;
        grupo.blocksRaycasts = true;
        panelPausa.localScale = Vector3.one;
    }

    private void ConectarBotones()
    {
        if (botonPausa != null) botonPausa.onClick.AddListener(AbrirPausa);
        if (botonContinuar != null) botonContinuar.onClick.AddListener(CerrarPausa);
        if (botonReiniciar != null) botonReiniciar.onClick.AddListener(Reiniciar);
        if (botonMenu != null) botonMenu.onClick.AddListener(IrAlMenu);
    }

    public void AbrirPausa()
    {
        Inicializar();

        if (panelPausa == null || estaPausado)
            return;

        estaPausado = true;

        CalcularPosicionAbajo();
        panelPausa.gameObject.SetActive(true);
        panelPausa.SetAsLastSibling();
        panelPausa.anchoredPosition = posicionAbajo;
        Mostrar();

        if (mostrarDiagnostico)
            Diagnostico();

        Time.timeScale = 0f;

        if (animacionActual != null)
            StopCoroutine(animacionActual);

        animacionActual = StartCoroutine(AnimarEntrada());
    }

    public void CerrarPausa()
    {
        if (!estaPausado)
            return;

        if (animacionActual != null)
            StopCoroutine(animacionActual);

        animacionActual = StartCoroutine(AnimarSalida());
    }

    public void Reiniciar()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void IrAlMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(nombreEscenaMenu);
    }

    private IEnumerator AnimarEntrada()
    {
        Debug.Log("PausaUI: entrada INICIA");
        float tiempo = 0f;

        while (tiempo < duracionEntrada)
        {
            tiempo += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(tiempo / duracionEntrada);

            // Si otro script/animator lo tocó, lo volvemos a dejar visible
            grupo.alpha = 1f;

            panelPausa.anchoredPosition =
                Vector2.LerpUnclamped(posicionAbajo, posicionFinal, EaseOutBack(t));

            yield return null;
        }

        panelPausa.anchoredPosition = posicionFinal;
        grupo.alpha = 1f;

        Vector3[] esquinas = new Vector3[4];
        panelPausa.GetWorldCorners(esquinas);
        Debug.Log("PausaUI: entrada TERMINÓ. Pos=" + panelPausa.anchoredPosition
            + " | Esquina inferior-izq=" + esquinas[0] + " superior-der=" + esquinas[2]
            + " | Pantalla=" + Screen.width + "x" + Screen.height
            + " | Hijos=" + panelPausa.childCount);
    }

    private IEnumerator AnimarSalida()
    {
        Vector2 posicionInicial = panelPausa.anchoredPosition;
        grupo.interactable = false;

        float tiempo = 0f;

        while (tiempo < duracionSalida)
        {
            tiempo += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(tiempo / duracionSalida);

            panelPausa.anchoredPosition =
                Vector2.LerpUnclamped(posicionInicial, posicionAbajo, EaseInBack(t));

            yield return null;
        }

        Ocultar();

        Time.timeScale = 1f;
        estaPausado = false;
    }

    private void Diagnostico()
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine("PausaUI DIAGNÓSTICO");
        sb.AppendLine("Canvas: " + (canvas != null ? canvas.name + " / " + canvas.renderMode : "NINGUNO"));
        sb.AppendLine("Posición final: " + posicionFinal + "  Posición abajo: " + posicionAbajo);
        sb.AppendLine("Escala: " + panelPausa.localScale + "  Alpha: " + grupo.alpha);
        sb.AppendLine("Activo en jerarquía: " + panelPausa.gameObject.activeInHierarchy);
        sb.Append("Componentes en el panel: ");
        foreach (Component c in panelPausa.GetComponents<Component>())
            sb.Append(c.GetType().Name + ", ");
        Debug.Log(sb.ToString());
    }

    private float EaseOutBack(float t)
    {
        const float c1 = 1.70158f;
        const float c3 = c1 + 1f;
        return 1f + c3 * Mathf.Pow(t - 1f, 3f) + c1 * Mathf.Pow(t - 1f, 2f);
    }

    private float EaseInBack(float t)
    {
        const float c1 = 1.70158f;
        const float c3 = c1 + 1f;
        return c3 * t * t * t - c1 * t * t;
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}