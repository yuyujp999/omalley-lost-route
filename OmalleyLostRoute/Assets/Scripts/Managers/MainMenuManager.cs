using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Controlador del menú principal de O'Malley: Lost Route.
/// </summary>
public class MainMenuManager : MonoBehaviour
{
    [Header("Nombres de escenas")]
    public string gameSceneName = "IslaTropical";
    public string mapSceneOrPanelName = "MapaSelector";

    [Header("Paneles de UI")]
    public GameObject tiendaPanel;
    public GameObject ajustesPanel;
    public GameObject mapaPanel;
    public GameObject menuPrincipalPanel;
    public GameObject creditosPanel;
    [SerializeField] private UnityEngine.Video.VideoPlayer videoCreditos;
    [Header("Música de créditos")]
    [SerializeField] private AudioClip musicaCreditos;
    [SerializeField, Range(0, 1)] private float volumenMusicaCreditos = 0.07f;
    [SerializeField, Min(0.01f)] private float fundidoMusicaCreditos = 0.35f;
    private AudioSource fuenteMusicaCreditos;
    private Coroutine fundidoCreditos;
    private float factorMusicaCreditos;
    // El MP3 conserva ~958 ms de silencio antes del primer ataque musical.
    internal const float InicioAudibleMusicaCreditos = 0.955f;

    [Header("Selector de islas (recursos existentes)")]
    public RectTransform botonCreditos;
    public Sprite imagenIslas;
    public Sprite imagenIslasSeleccionada;
    public Sprite pergaminoIslas;
    public TMPro.TMP_Text textoReferencia;

    private static readonly Unity.Profiling.ProfilerMarker mostrarCreditosMarker =
        new Unity.Profiling.ProfilerMarker("Creditos.MostrarPreparados");
    private AjustesAudioUI presentacionAjustes;
    private CanvasGroup grupoCreditos;
    private CreditosCinematograficos carruselCreditos;
    private bool solicitarCreditos, primerFotogramaListo, preparandoCreditos, fotogramaPendiente;

    private bool entradaDirectaACreditos;
    private static bool abrirCreditosAlIniciar;
    private FondoReferenciaPantalla fondoPantalla;

    private void OnEnable()
    {
        Canvas.preWillRenderCanvases += AjustarFondoPantalla;
        ConfiguracionAudio.Cambio += AplicarVolumenCreditos;
    }

    private void OnDisable()
    {
        Canvas.preWillRenderCanvases -= AjustarFondoPantalla;
        ConfiguracionAudio.Cambio -= AplicarVolumenCreditos;
    }

    private void InicializarFondoPantalla()
    {
        if (menuPrincipalPanel == null) return;
        Canvas canvas = menuPrincipalPanel.GetComponentInParent<Canvas>();
        if (canvas == null) return;
        foreach (var imagen in canvas.rootCanvas.GetComponentsInChildren<UnityEngine.UI.RawImage>(true))
        {
            if (imagen.name != "FondoVideo" || imagen.texture == null) continue;
            VideoFondoMenuPersistente.Vincular(imagen);
            fondoPantalla = new FondoReferenciaPantalla(imagen.rectTransform,
                (float)imagen.texture.width / imagen.texture.height, 0);
            break;
        }
        AjustarFondoPantalla();
    }

    private void AjustarFondoPantalla()
    {
        fondoPantalla?.Aplicar();
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ReiniciarSolicitudCreditos()
    {
        abrirCreditosAlIniciar = false;
    }

    public static void CargarConCreditos()
    {
        const string escena = "Assets/ESCENAS/MainMenu.unity";
        if (!Application.CanStreamedLevelBeLoaded(escena))
        {
            Debug.LogError("MainMenu debe estar habilitada en Build Profiles para mostrar los creditos.");
            return;
        }

        abrirCreditosAlIniciar = true;
        OMalley.Monitoring.RuntimeMonitor.LoadScene(escena, LoadSceneMode.Single);
    }

    private void Awake()
    {
        if (TiendaEntreEscenas.PreparandoPlantilla)
        {
            TiendaEntreEscenas.Registrar(this);
            return;
        }
        // Consumir antes de inicializar la UI, incluso si no se llega a Start.
        entradaDirectaACreditos = abrirCreditosAlIniciar;
        abrirCreditosAlIniciar = false;
        if (entradaDirectaACreditos) VideoFondoMenuPersistente.SilenciarAudioPorCreditos(true);
        Time.timeScale = 1f;
        // La tienda puede quedar visible al editar su composicion. En Play empieza cerrada.
        TogglePanel(tiendaPanel, false);
        TiendaEntreEscenas.Registrar(this);
        if (entradaDirectaACreditos) TogglePanel(menuPrincipalPanel, false);
        InicializarCreditos();
        InicializarAjustes();
        ConectarRegreso(tiendaPanel);
        ConectarRegreso(ajustesPanel);
        if (menuPrincipalPanel != null && botonCreditos != null && imagenIslas != null &&
            imagenIslasSeleccionada != null && textoReferencia != null)
        {
            SelectorIslasUI selector = GetComponent<SelectorIslasUI>();
            if (selector == null) selector = gameObject.AddComponent<SelectorIslasUI>();
            selector.Configurar(menuPrincipalPanel, botonCreditos,
                imagenIslas, imagenIslasSeleccionada, pergaminoIslas, textoReferencia.font);
        }
        if (entradaDirectaACreditos) AbrirCreditos();
    }

    public void AbrirCreditos()
    {
        if (creditosPanel == null)
        {
            return;
        }

        solicitarCreditos = true;
        // La llegada desde la cinematica muestra la UI antes del primer render.
        // La decodificacion del fondo no debe mantener visible el menu.
        if (entradaDirectaACreditos || primerFotogramaListo || videoCreditos == null)
            MostrarCreditos();
        if (!primerFotogramaListo) PrepararVideoCreditos();
    }

    /// <summary>
    /// Botón "INICIAR JUEGO".
    /// </summary>
    public void IniciarJuego()
    {
        if (ProgresoIslas.TodasCompletadas)
        {
            SelectorIslasUI selector = GetComponent<SelectorIslasUI>();
            if (selector != null) selector.Abrir();
            else Debug.LogError("Falta configurar el selector de islas en MainMenu.", this);
            return;
        }
        ControladorCarga.CargarEscena(ProgresoIslas.EscenaParaJugar);
    }

    /// <summary>
    /// Botón "TIENDA".
    /// </summary>
    public void AbrirTienda()
    {
        TiendaEntreEscenas.Abrir(menuPrincipalPanel);
    }

    /// <summary>
    /// Botón "AJUSTES".
    /// </summary>
    public void AbrirAjustes()
    {
        TogglePanel(ajustesPanel, true);
    }

    /// <summary>
    /// Botón "MAPA".
    /// </summary>
    public void AbrirMapa()
    {
        TogglePanel(mapaPanel, true);
    }

    /// <summary>
    /// Botón "VOLVER".
    /// </summary>
    public void VolverAlMenu()
    {
        TogglePanel(tiendaPanel, false);
        TogglePanel(ajustesPanel, false);
        TogglePanel(mapaPanel, false);
        TogglePanel(creditosPanel, false);
        TogglePanel(menuPrincipalPanel, true);
    }

    /// <summary>
    /// Botón "SALIR".
    /// </summary>
    public void SalirDelJuego()
    {
        Debug.Log("Saliendo del juego...");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    // Estos dos botones existentes no tenian ningun OnClick en MainMenu.
    private void ConectarRegreso(GameObject panel)
    {
        if (panel == null) return;
        foreach (UnityEngine.UI.Button boton in panel.GetComponentsInChildren<UnityEngine.UI.Button>(true))
        {
            if (boton.name != "BtnVolver") continue;
            BotonAnimadoUI efecto = boton.GetComponent<BotonAnimadoUI>();
            var eventos = efecto != null ? efecto.EventosClick : boton.onClick;
            if (eventos.GetPersistentEventCount() == 0) eventos.AddListener(VolverAlMenu);
        }
    }

    private void InicializarAjustes()
    {
        if (ajustesPanel == null) return;
        Transform controles = ajustesPanel.transform.Find("PergaminoAjustes/ControlesAudioAjustes");
        Transform fondo = ajustesPanel.transform.Find("VideoAjustes");
        if (controles == null || !controles.gameObject.activeSelf) return;
        presentacionAjustes = controles.GetComponent<AjustesAudioUI>();
        if (presentacionAjustes == null) return;
        var video = fondo != null && fondo.gameObject.activeSelf
            ? fondo.GetComponent<UnityEngine.Video.VideoPlayer>() : null;
        presentacionAjustes.PrepararPresentacion(ajustesPanel, video, false);
    }

    private void InicializarCreditos()
    {
        if (creditosPanel == null) return;
        PrepararMusicaCreditos();
        grupoCreditos = creditosPanel.GetComponent<CanvasGroup>();
        if (grupoCreditos == null) grupoCreditos = creditosPanel.AddComponent<CanvasGroup>();
        OcultarGrupoCreditos();
        // Keep only the current panel resident. Inactive legacy children stay inactive.
        Transform contenido = creditosPanel.transform.Find("MascaraCreditos/ContenidoCreditos");
        if (contenido != null && contenido.gameObject.activeSelf)
            carruselCreditos = contenido.GetComponent<CreditosCinematograficos>();
        if (carruselCreditos != null) carruselCreditos.enabled = false;
        creditosPanel.SetActive(true);
        if (videoCreditos == null) return;
        videoCreditos.playOnAwake = false;
        videoCreditos.isLooping = true;
        videoCreditos.prepareCompleted += VideoCreditosPreparado;
        videoCreditos.frameReady += PrimerFotogramaCreditos;
        videoCreditos.errorReceived += ErrorVideoCreditos;
    }

    private void Start()
    {
        InicializarFondoPantalla();
        // Awake/OnEnable of current UI components have finished before preparation.
        if (carruselCreditos != null) carruselCreditos.Distribuir();
        StartCoroutine(PrepararFondosSecundarios());
    }

    private System.Collections.IEnumerator PrepararFondosSecundarios()
    {
        // Priorizar un frame nuevo del fondo principal. No ocultar el menu ni
        // agregar un temporizador: los botones pueden solicitar sus videos antes.
        while (VideoFondoMenuPersistente.EsperandoFotograma) yield return null;
        PrepararVideoCreditos();
        // Serializar la precarga oculta para no iniciar dos decodificadores a la vez.
        while (preparandoCreditos) yield return null;
        if (presentacionAjustes != null) presentacionAjustes.Precalentar();
    }

    private void PrepararVideoCreditos()
    {
        if (videoCreditos == null || preparandoCreditos || primerFotogramaListo) return;
        preparandoCreditos = true;
        videoCreditos.sendFrameReadyEvents = true;
        videoCreditos.Prepare();
    }

    private void VideoCreditosPreparado(UnityEngine.Video.VideoPlayer video)
    {
        if (!preparandoCreditos || !video.isPrepared) return;
        // Prepare alone does not guarantee a decoded frame in the Render Texture.
        video.Play();
    }

    private void PrimerFotogramaCreditos(UnityEngine.Video.VideoPlayer video, long fotograma)
    {
        if (!preparandoCreditos || fotogramaPendiente) return;
        video.Pause();
        video.sendFrameReadyEvents = false;
        fotogramaPendiente = true;
        StartCoroutine(ConfirmarFotogramaCreditos(video));
    }

    private System.Collections.IEnumerator ConfirmarFotogramaCreditos(UnityEngine.Video.VideoPlayer video)
    {
        // Cross a render boundary so the ready frame can reach the existing target texture.
        // This is not a timed delay: UI initialization and rendering finish while hidden.
        yield return null;
        fotogramaPendiente = false;
        if (!preparandoCreditos || video == null || !video.isPrepared) yield break;
        preparandoCreditos = false;
        primerFotogramaListo = true;
        if (solicitarCreditos) MostrarCreditos();
    }

    private void MostrarCreditos()
    {
        if (!solicitarCreditos || grupoCreditos == null) return;
        using (mostrarCreditosMarker.Auto())
        {
            IniciarMusicaCreditos();
            if (carruselCreditos != null) carruselCreditos.enabled = true;
            if (videoCreditos != null && primerFotogramaListo) videoCreditos.Play();
            grupoCreditos.alpha = 1;
            grupoCreditos.interactable = true;
            grupoCreditos.blocksRaycasts = true;
            TogglePanel(menuPrincipalPanel, false);
            if (entradaDirectaACreditos && (primerFotogramaListo || videoCreditos == null))
            {
                Canvas.ForceUpdateCanvases();
                FinCinematicaFinal.RetirarCubierta();
            }
        }
    }

    private void OcultarGrupoCreditos()
    {
        grupoCreditos.alpha = 0;
        grupoCreditos.interactable = false;
        grupoCreditos.blocksRaycasts = false;
    }

    private void CerrarCreditos()
    {
        if (fuenteMusicaCreditos != null)
        {
            if (fundidoCreditos != null) StopCoroutine(fundidoCreditos);
            fundidoCreditos = StartCoroutine(FundirCreditos(false));
        }
        if (entradaDirectaACreditos) FinCinematicaFinal.RetirarCubierta();
        entradaDirectaACreditos = false;
        solicitarCreditos = false;
        if (grupoCreditos == null) return;
        bool estabaVisible = grupoCreditos.alpha > 0;
        OcultarGrupoCreditos();
        if (carruselCreditos != null) carruselCreditos.enabled = false;
        if (!estabaVisible || videoCreditos == null) return;
        // Reset while hidden, never discard preparation in the click/open path.
        videoCreditos.Stop();
        primerFotogramaListo = false;
        preparandoCreditos = false;
        PrepararVideoCreditos();
    }

    private void ErrorVideoCreditos(UnityEngine.Video.VideoPlayer video, string mensaje)
    {
        preparandoCreditos = false;
        primerFotogramaListo = false;
        video.sendFrameReadyEvents = false;
        if (!entradaDirectaACreditos) solicitarCreditos = false;
        Debug.LogError("No se pudo preparar VideoCreditos: " + mensaje, video);
        // Si falla el fondo, mostrar la UI existente y permitir Volver.
        if (entradaDirectaACreditos)
        {
            MostrarCreditos();
            Canvas.ForceUpdateCanvases();
            FinCinematicaFinal.RetirarCubierta();
        }
    }

    private void OnDestroy()
    {
        if (fuenteMusicaCreditos != null)
        {
            fuenteMusicaCreditos.Stop();
            FinCinematicaFinal.LiberarMusicaCreditos(fuenteMusicaCreditos);
        }
        VideoFondoMenuPersistente.SilenciarAudioPorCreditos(false);
        if (entradaDirectaACreditos) FinCinematicaFinal.RetirarCubierta();
        if (videoCreditos == null) return;
        videoCreditos.prepareCompleted -= VideoCreditosPreparado;
        videoCreditos.frameReady -= PrimerFotogramaCreditos;
        videoCreditos.errorReceived -= ErrorVideoCreditos;
        videoCreditos.sendFrameReadyEvents = false;
        videoCreditos.Stop();
    }

    private void IniciarMusicaCreditos()
    {
        if (musicaCreditos == null) return;
        PrepararMusicaCreditos();
        VideoFondoMenuPersistente.SilenciarAudioPorCreditos(true);
        // MostrarCreditos se llama otra vez cuando llega el primer frame: no reiniciar audio.
        if (fuenteMusicaCreditos != null && fuenteMusicaCreditos.isPlaying && factorMusicaCreditos >= 1) return;
        if (fundidoCreditos != null) StopCoroutine(fundidoCreditos);
        fundidoCreditos = null;
        AudioSource continua = FinCinematicaFinal.ObtenerMusicaCreditos(musicaCreditos);
        if (continua != null)
        {
            fuenteMusicaCreditos = continua;
            factorMusicaCreditos = 1;
            AplicarVolumenCreditos();
            return;
        }
        factorMusicaCreditos = 1;
        AplicarVolumenCreditos();
        if (!fuenteMusicaCreditos.isPlaying)
        {
            fuenteMusicaCreditos.timeSamples = Mathf.Min(musicaCreditos.samples - 1,
                Mathf.RoundToInt(InicioAudibleMusicaCreditos * musicaCreditos.frequency));
            fuenteMusicaCreditos.Play();
        }
    }

    private void PrepararMusicaCreditos()
    {
        if (musicaCreditos == null) return;
        musicaCreditos.LoadAudioData();
        if (fuenteMusicaCreditos != null) return;
        fuenteMusicaCreditos = FinCinematicaFinal.ObtenerMusicaCreditos(musicaCreditos);
        if (fuenteMusicaCreditos != null) return;
        fuenteMusicaCreditos = gameObject.AddComponent<AudioSource>();
        fuenteMusicaCreditos.playOnAwake = false;
        fuenteMusicaCreditos.spatialBlend = 0;
        fuenteMusicaCreditos.loop = true;
        fuenteMusicaCreditos.clip = musicaCreditos;
        fuenteMusicaCreditos.volume = 0;
    }

    private void AplicarVolumenCreditos()
    {
        if (fuenteMusicaCreditos != null)
            fuenteMusicaCreditos.volume = volumenMusicaCreditos * factorMusicaCreditos * ConfiguracionAudio.Musica;
    }

    private System.Collections.IEnumerator FundirCreditos(bool entrada)
    {
        float inicio = factorMusicaCreditos;
        float destino = entrada ? 1 : 0;
        for (float tiempo = 0; tiempo < fundidoMusicaCreditos; tiempo += Time.unscaledDeltaTime)
        {
            factorMusicaCreditos = Mathf.Lerp(inicio, destino, Mathf.SmoothStep(0, 1, tiempo / fundidoMusicaCreditos));
            AplicarVolumenCreditos();
            yield return null;
        }
        factorMusicaCreditos = destino;
        AplicarVolumenCreditos();
        if (!entrada)
        {
            if (fuenteMusicaCreditos != null)
            {
                fuenteMusicaCreditos.Stop();
                FinCinematicaFinal.LiberarMusicaCreditos(fuenteMusicaCreditos);
            }
            VideoFondoMenuPersistente.SilenciarAudioPorCreditos(false);
        }
        fundidoCreditos = null;
    }

    private void TogglePanel(GameObject panel, bool activo)
    {
        if (panel == null) return;
        if (panel == ajustesPanel && presentacionAjustes != null)
        {
            if (activo) presentacionAjustes.MostrarPreparada();
            else presentacionAjustes.OcultarPresentacion();
            return;
        }
        if (panel == creditosPanel && grupoCreditos != null)
        {
            if (activo) AbrirCreditos();
            else CerrarCreditos();
            return;
        }
        panel.SetActive(activo);
    }
}
