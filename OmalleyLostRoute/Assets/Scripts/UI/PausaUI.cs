using Input = EntradaTeclado;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Events;

public class PausaUI : MonoBehaviour
{
    [Header("Panel de pausa")]
    public RectTransform panelPausa;

    [Header("Botones")]
    public Button botonPausa;
    public Button botonContinuar;
    public Button botonMenu;
    public Button botonReiniciar;

    [Header("Configuración")]
    public float duracionEntrada = 0.6f;
    public float duracionSalida = 0.35f;

    // IMPORTANTE:
    // Tu escena en Build Profiles se llama MainMenu
    public string nombreEscenaMenu = "MainMenu";

    public bool permitirTeclaEscape = true;
    public bool mostrarDiagnostico = true;

    public AnimacionPanelPausa animacionPanelPausa;
    public ImagenTiendaPausaUI imagenTiendaPausa;

    private Vector2 posicionFinal;
    private Vector2 posicionAbajo;

    private CanvasGroup grupo;
    private Canvas canvas;

    private bool inicializado = false;
    private bool estaPausado = false;

    private Coroutine animacionActual;
    private static AsyncOperation cargaMenu;
    private bool saliendoAlMenu;
    private bool CargandoMenu => saliendoAlMenu || (cargaMenu != null && !cargaMenu.isDone);


    // =========================================================
    // UNITY
    // =========================================================

    private void Awake()
    {
        if (!enabled) return;
        Inicializar();
        ConectarBotones();
    }


    private void Update()
    {
        if (CargandoMenu || TiendaEntreEscenas.Abierta) return;
        if ((permitirTeclaEscape && Input.GetKeyDown(KeyCode.Escape)) || EntradaMando.Pausa)
        {
            if (estaPausado)
                CerrarPausa();
            else
                AbrirPausa();
        }
    }


    // =========================================================
    // INICIALIZACIÓN
    // =========================================================

    private void Inicializar()
    {
        if (inicializado)
            return;

        if (panelPausa == null)
        {
            Debug.LogError(
                "PausaUI: falta asignar 'Panel Pausa' en el Inspector."
            );

            return;
        }

        canvas = panelPausa.GetComponentInParent<Canvas>();

        // Guardamos la posición normal del panel
        posicionFinal = panelPausa.anchoredPosition;

        // CanvasGroup para ocultar el panel
        // sin desactivar el GameObject
        grupo = panelPausa.GetComponent<CanvasGroup>();

        if (grupo == null)
        {
            grupo = panelPausa.gameObject.AddComponent<CanvasGroup>();
        }

        Ocultar();

        inicializado = true;
    }


    // =========================================================
    // POSICIÓN DEL PANEL
    // =========================================================

    private void CalcularPosicionAbajo()
    {
        Canvas.ForceUpdateCanvases();

        float alturaCanvas = canvas != null
            ? canvas.GetComponent<RectTransform>().rect.height
            : Screen.height;

        // Colocamos el panel completamente
        // por debajo de la pantalla
        posicionAbajo = new Vector2(
            posicionFinal.x,
            posicionFinal.y
                - alturaCanvas
                - panelPausa.rect.height
                - 200f
        );
    }


    // =========================================================
    // OCULTAR / MOSTRAR
    // =========================================================

    private void Ocultar()
    {
        if (panelPausa == null || grupo == null)
            return;

        if (animacionPanelPausa != null)
        {
            animacionPanelPausa.Restaurar();
            panelPausa.anchoredPosition = posicionFinal;
        }
        else
        {
            CalcularPosicionAbajo();
            panelPausa.anchoredPosition = posicionAbajo;
        }

        grupo.alpha = 0f;
        grupo.interactable = false;
        grupo.blocksRaycasts = false;
    }


    private void Mostrar()
    {
        if (grupo == null)
            return;

        grupo.alpha = 1f;
        grupo.interactable = true;
        grupo.blocksRaycasts = true;

        // Conservar la escala que se acomodo en la escena.
    }


    // =========================================================
    // CONECTAR BOTONES
    // =========================================================

    private static Button.ButtonClickedEvent EventosDe(Button boton)
    {
        BotonAnimadoUI arcade = boton.GetComponent<BotonAnimadoUI>();
        return arcade != null ? arcade.EventosClick : boton.onClick;
    }

    private void ConectarBotones()
    {
        ConectarSiFalta(botonPausa, AbrirPausa);
        ConectarSiFalta(botonContinuar, CerrarPausa);
        ConectarSiFalta(botonReiniciar, Reiniciar);
        ConectarSiFalta(botonMenu, IrAlMenu);
    }

    private static void ConectarSiFalta(Button boton, UnityAction accion)
    {
        if (boton == null) return;
        Button.ButtonClickedEvent eventos = EventosDe(boton);
        // Los eventos guardados en las escenas ya ejecutan la accion. Evitar
        // cargar dos veces una escena al agregar tambien el listener dinamico.
        for (int i = 0; i < eventos.GetPersistentEventCount(); i++)
        {
            if (eventos.GetPersistentTarget(i) == accion.Target as UnityEngine.Object &&
                eventos.GetPersistentMethodName(i) == accion.Method.Name &&
                eventos.GetPersistentListenerState(i) != UnityEventCallState.Off)
                return;
        }
        eventos.RemoveListener(accion);
        eventos.AddListener(accion);
    }


    // =========================================================
    // ABRIR PAUSA
    // =========================================================

    public void AbrirPausa()
    {
        if (CargandoMenu) return;
        Inicializar();

        // No abrir pausa sobre una victoria, derrota u otro panel modal.
        if (NavegacionMandoUI.BloqueaJuego || Time.timeScale == 0f) return;

        if (panelPausa == null || estaPausado)
            return;

        estaPausado = true;

        if (animacionPanelPausa != null)
        {
            panelPausa.gameObject.SetActive(true);
            panelPausa.anchoredPosition = posicionFinal;
            Time.timeScale = 0f;
            if (imagenTiendaPausa != null) imagenTiendaPausa.ElegirImagen();
            animacionPanelPausa.Reproducir();
            Mostrar();
            return;
        }

        CalcularPosicionAbajo();

        panelPausa.gameObject.SetActive(true);

        // Lo ponemos encima de los demás elementos
        panelPausa.SetAsLastSibling();

        // Comienza desde abajo
        panelPausa.anchoredPosition = posicionAbajo;

        Mostrar();

        if (mostrarDiagnostico)
            Diagnostico();

        // Pausar el juego
        Time.timeScale = 0f;

        if (animacionActual != null)
            StopCoroutine(animacionActual);

        animacionActual = StartCoroutine(
            AnimarEntrada()
        );
    }


    // =========================================================
    // CERRAR PAUSA
    // =========================================================

    public void CerrarPausa()
    {
        if (CargandoMenu) return;
        if (!estaPausado)
            return;

        if (animacionPanelPausa != null)
        {
            Ocultar();
            Time.timeScale = 1f;
            estaPausado = false;
            return;
        }

        if (animacionActual != null)
            StopCoroutine(animacionActual);

        animacionActual = StartCoroutine(
            AnimarSalida()
        );
    }


    // =========================================================
    // REINICIAR NIVEL
    // =========================================================

    public void Reiniciar()
    {
        if (CargandoMenu) return;
        if (LevelManager.Instance != null) LevelManager.Instance.AbandonarIntento();
        Debug.Log(
            "PausaUI: Reiniciando escena..."
        );

        // Restauramos el tiempo antes de cambiar
        // de escena
        Time.timeScale = 1f;

        Scene escenaActual =
            SceneManager.GetActiveScene();

        OMalley.Monitoring.RuntimeMonitor.LoadScene(
            escenaActual.buildIndex
        );
    }


    // =========================================================
    // IR AL MENÚ PRINCIPAL
    // =========================================================

    public void IrAlMenu()
    {
        if (CargandoMenu) return;
        if (!Application.CanStreamedLevelBeLoaded("MainMenu"))
        {
            Debug.LogError("PausaUI: MainMenu no esta habilitada para cargar.", this);
            return;
        }

        // La operacion pertenece a Unity: no depende de una coroutine ni de
        // callbacks sobre este objeto, que se destruye al activar MainMenu.
        try
        {
            cargaMenu = OMalley.Monitoring.RuntimeMonitor.LoadSceneAsync("MainMenu", LoadSceneMode.Single);
        }
        catch (System.Exception error)
        {
            Debug.LogException(error, this);
            return;
        }
        if (cargaMenu == null) return;
        saliendoAlMenu = true;

        if (LevelManager.Instance != null) LevelManager.Instance.AbandonarIntento();
        Debug.Log(
            "PausaUI: intentando cargar MainMenu..."
        );

        if (animacionActual != null) StopCoroutine(animacionActual);
        animacionActual = null;
        if (animacionPanelPausa != null) animacionPanelPausa.Restaurar();
        if (panelPausa != null) panelPausa.anchoredPosition = posicionFinal;
        if (grupo != null)
        {
            grupo.alpha = 1f;
            grupo.interactable = false;
            grupo.blocksRaycasts = true;
        }
        // Mantener el nivel pausado durante la preparacion. LoadSceneAsync no
        // usa tiempo escalado; OnDestroy restaura 1 al sustituirse la escena.
        Time.timeScale = 0f;
    }


    // =========================================================
    // ANIMACIÓN DE ENTRADA
    // =========================================================

    private IEnumerator AnimarEntrada()
    {
        Debug.Log(
            "PausaUI: entrada INICIA"
        );

        float tiempo = 0f;

        while (tiempo < duracionEntrada)
        {
            tiempo += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(
                tiempo / duracionEntrada
            );

            // Aseguramos que permanezca visible
            grupo.alpha = 1f;

            panelPausa.anchoredPosition =
                Vector2.LerpUnclamped(
                    posicionAbajo,
                    posicionFinal,
                    EaseOutBack(t)
                );

            yield return null;
        }

        panelPausa.anchoredPosition =
            posicionFinal;

        grupo.alpha = 1f;

        Vector3[] esquinas = new Vector3[4];

        panelPausa.GetWorldCorners(
            esquinas
        );

        Debug.Log(
            "PausaUI: entrada TERMINÓ. " +
            "Pos=" + panelPausa.anchoredPosition +
            " | Esquina inferior-izq=" + esquinas[0] +
            " | superior-der=" + esquinas[2] +
            " | Pantalla=" +
            Screen.width +
            "x" +
            Screen.height +
            " | Hijos=" +
            panelPausa.childCount
        );
    }


    // =========================================================
    // ANIMACIÓN DE SALIDA
    // =========================================================

    private IEnumerator AnimarSalida()
    {
        Vector2 posicionInicial =
            panelPausa.anchoredPosition;

        grupo.interactable = false;
        grupo.blocksRaycasts = false;

        float tiempo = 0f;

        while (tiempo < duracionSalida)
        {
            tiempo += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(
                tiempo / duracionSalida
            );

            panelPausa.anchoredPosition =
                Vector2.LerpUnclamped(
                    posicionInicial,
                    posicionAbajo,
                    EaseInBack(t)
                );

            yield return null;
        }

        Ocultar();

        Time.timeScale = 1f;

        estaPausado = false;
    }


    // =========================================================
    // DIAGNÓSTICO
    // =========================================================

    private void Diagnostico()
    {
        StringBuilder sb =
            new StringBuilder();

        sb.AppendLine(
            "PausaUI DIAGNÓSTICO"
        );

        sb.AppendLine(
            "Canvas: " +
            (
                canvas != null
                    ? canvas.name +
                      " / " +
                      canvas.renderMode
                    : "NINGUNO"
            )
        );

        sb.AppendLine(
            "Posición final: " +
            posicionFinal +
            " | Posición abajo: " +
            posicionAbajo
        );

        sb.AppendLine(
            "Escala: " +
            panelPausa.localScale +
            " | Alpha: " +
            grupo.alpha
        );

        sb.AppendLine(
            "Activo en jerarquía: " +
            panelPausa.gameObject.activeInHierarchy
        );

        sb.Append(
            "Componentes en el panel: "
        );

        foreach (
            Component c
            in panelPausa.GetComponents<Component>()
        )
        {
            sb.Append(
                c.GetType().Name +
                ", "
            );
        }

        Debug.Log(
            sb.ToString()
        );
    }


    // =========================================================
    // EASING
    // =========================================================

    private float EaseOutBack(float t)
    {
        const float c1 = 1.70158f;
        const float c3 = c1 + 1f;

        return
            1f +
            c3 * Mathf.Pow(t - 1f, 3f) +
            c1 * Mathf.Pow(t - 1f, 2f);
    }


    private float EaseInBack(float t)
    {
        const float c1 = 1.70158f;
        const float c3 = c1 + 1f;

        return
            c3 * t * t * t -
            c1 * t * t;
    }


    // =========================================================
    // SEGURIDAD
    // =========================================================

    private void OnDestroy()
    {
        // Por seguridad, nunca dejamos
        // el juego pausado al destruir este objeto
        Time.timeScale = 1f;
    }
}
