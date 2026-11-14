using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public sealed class AjustesAudioUI : MonoBehaviour
{
    [SerializeField] Slider volumenGeneral;
    [SerializeField] Slider volumenMusica;
    [SerializeField] RectTransform pergamino;
    [SerializeField] RectTransform controles;
    Vector2 ultimaMedida;
    CanvasGroup presentacion;
    UnityEngine.Video.VideoPlayer videoFondo;
    bool preparacionIniciada, preparada, aperturaSolicitada, primerFramePendiente;
    bool fondoCompartidoSolicitado;
    bool[] silenciosOriginales;
    static readonly Unity.Profiling.ProfilerMarker mostrarMarker =
        new Unity.Profiling.ProfilerMarker("Ajustes.MostrarPreparados");

    void Awake()
    {
        volumenGeneral.onValueChanged.AddListener(ConfiguracionAudio.CambiarGeneral);
        volumenMusica.onValueChanged.AddListener(ConfiguracionAudio.CambiarMusica);
    }
    void OnEnable()
    {
        ConfiguracionAudio.Cambio += Sincronizar;
        Sincronizar();
        AjustarAlPergamino();
    }
    void Sincronizar()
    {
        volumenGeneral.SetValueWithoutNotify(ConfiguracionAudio.General);
        volumenMusica.SetValueWithoutNotify(ConfiguracionAudio.Musica);
    }
    void LateUpdate()
    {
        if (pergamino && pergamino.rect.size != ultimaMedida) AjustarAlPergamino();
    }
    void AjustarAlPergamino()
    {
        if (!pergamino || !controles) return;
        ultimaMedida = pergamino.rect.size;
        // Same contain-fit and center as the existing parchment Image (1534 x 1010).
        float escala = Mathf.Min(ultimaMedida.x / 1534f, ultimaMedida.y / 1010f);
        controles.localScale = new Vector3(escala, escala, 1);
    }
    // Initialize the current panel once. No legacy child is activated or rebuilt.
    public void PrepararPresentacion(GameObject panel, UnityEngine.Video.VideoPlayer video, bool precalentar = true)
    {
        if (presentacion != null) return;
        presentacion = panel.GetComponent<CanvasGroup>();
        if (presentacion == null) presentacion = panel.AddComponent<CanvasGroup>();
        CambiarVisibilidad(false);
        videoFondo = video;
        if (videoFondo != null)
        {
            // Set this before activating the inactive panel: opening no longer starts decoding.
            videoFondo.playOnAwake = false;
            videoFondo.prepareCompleted += VideoPreparado;
            videoFondo.frameReady += PrimerFotograma;
            videoFondo.errorReceived += ErrorPreparacion;
        }
        panel.SetActive(true);
        if (precalentar) IniciarPreparacion();
    }

    public void Precalentar() { IniciarPreparacion(); }

    void IniciarPreparacion()
    {
        if (preparacionIniciada || preparada) return;
        preparacionIniciada = true;
        StartCoroutine(PrepararOculto());
    }

    System.Collections.IEnumerator PrepararOculto()
    {
        // Allow Awake/Start, normal Canvas rebuild and audio registration to finish.
        // A render boundary, not a timer or an entrance animation.
        yield return null;
        if (!videoFondo || !videoFondo.enabled)
        {
            preparacionIniciada = false;
            preparada = true;
            if (aperturaSolicitada) MostrarPreparada();
            if (fondoCompartidoSolicitado) MostrarFondoCompartido();
            yield break;
        }
        videoFondo.Pause();
        videoFondo.sendFrameReadyEvents = true;
        if (videoFondo.isPrepared) VideoPreparado(videoFondo);
        else videoFondo.Prepare();
    }

    void VideoPreparado(UnityEngine.Video.VideoPlayer video)
    {
        if (!preparacionIniciada || !video.isPrepared) return;
        // Decode a first frame without leaking any hidden video audio.
        if (video.audioOutputMode == UnityEngine.Video.VideoAudioOutputMode.Direct)
        {
            silenciosOriginales = new bool[video.controlledAudioTrackCount];
            for (ushort i = 0; i < silenciosOriginales.Length; i++)
            {
                silenciosOriginales[i] = video.GetDirectAudioMute(i);
                video.SetDirectAudioMute(i, true);
            }
        }
        video.Play();
    }

    void PrimerFotograma(UnityEngine.Video.VideoPlayer video, long indice)
    {
        if (!preparacionIniciada || primerFramePendiente) return;
        primerFramePendiente = true;
        video.Pause();
        video.sendFrameReadyEvents = false;
        RestaurarSilencios();
        StartCoroutine(ConfirmarPresentacion());
    }

    System.Collections.IEnumerator ConfirmarPresentacion()
    {
        // The first decoded frame must reach the existing RT before it is exposed.
        yield return null;
        primerFramePendiente = false;
        if (!preparacionIniciada || !videoFondo || !videoFondo.isPrepared) yield break;
        preparacionIniciada = false;
        preparada = true;
        if (aperturaSolicitada) MostrarPreparada();
        if (fondoCompartidoSolicitado) MostrarFondoCompartido();
    }

    // Comparte solo el video; no muestra Ajustes ni activa sus controles.
    public void MostrarFondoCompartido()
    {
        fondoCompartidoSolicitado = true;
        if (!preparada)
        {
            IniciarPreparacion();
            return;
        }
        if (videoFondo == null) return;
        if (videoFondo.frameCount > 0 && videoFondo.frame >= (long)videoFondo.frameCount - 1)
            videoFondo.time = 0;
        videoFondo.Play();
    }

    public void OcultarFondoCompartido()
    {
        fondoCompartidoSolicitado = false;
        if (preparada && videoFondo != null && presentacion != null && presentacion.alpha == 0)
            videoFondo.Pause();
    }

    public void MostrarPreparada()
    {
        aperturaSolicitada = true;
        if (!preparada)
        {
            IniciarPreparacion();
            return;
        }
        using (mostrarMarker.Auto())
        {
            Sincronizar();
            if (videoFondo != null)
            {
                // Resume the resident decoder instead of Stop/Prepare on every click.
                // If the unchanged non-looping clip finished, replay from its beginning.
                if (videoFondo.frameCount > 0 && videoFondo.frame >= (long)videoFondo.frameCount - 1)
                    videoFondo.time = 0;
                videoFondo.Play();
            }
            CambiarVisibilidad(true);
        }
    }

    public void OcultarPresentacion()
    {
        aperturaSolicitada = false;
        if (presentacion == null) return;
        bool visible = presentacion.alpha > 0;
        CambiarVisibilidad(false);
        if (visible && videoFondo != null) videoFondo.Pause();
        // Same persistence point as the former OnDisable path.
        if (visible) ConfiguracionAudio.Guardar();
    }

    void CambiarVisibilidad(bool visible)
    {
        presentacion.alpha = visible ? 1 : 0;
        presentacion.interactable = visible;
        presentacion.blocksRaycasts = visible;
    }

    void RestaurarSilencios()
    {
        if (videoFondo && silenciosOriginales != null)
            for (ushort i = 0; i < silenciosOriginales.Length; i++)
                videoFondo.SetDirectAudioMute(i, silenciosOriginales[i]);
        silenciosOriginales = null;
    }

    void ErrorPreparacion(UnityEngine.Video.VideoPlayer video, string mensaje)
    {
        preparacionIniciada = false;
        preparada = false;
        video.Pause();
        video.sendFrameReadyEvents = false;
        RestaurarSilencios();
        aperturaSolicitada = false;
        Debug.LogError("No se pudo preparar el fondo de Ajustes: " + mensaje, video);
    }

    public void RestaurarConfiguracion() { ConfiguracionAudio.Restaurar(); }
    void OnDisable()
    {
        ConfiguracionAudio.Cambio -= Sincronizar;
        ConfiguracionAudio.Guardar();
    }
    void OnApplicationPause(bool pausado) { if (pausado) ConfiguracionAudio.Guardar(); }
    void OnApplicationQuit() { ConfiguracionAudio.Guardar(); }
    void OnDestroy()
    {
        if (videoFondo != null)
        {
            videoFondo.prepareCompleted -= VideoPreparado;
            videoFondo.frameReady -= PrimerFotograma;
            videoFondo.errorReceived -= ErrorPreparacion;
            videoFondo.sendFrameReadyEvents = false;
            RestaurarSilencios();
        }
        volumenGeneral.onValueChanged.RemoveListener(ConfiguracionAudio.CambiarGeneral);
        volumenMusica.onValueChanged.RemoveListener(ConfiguracionAudio.CambiarMusica);
    }
}
