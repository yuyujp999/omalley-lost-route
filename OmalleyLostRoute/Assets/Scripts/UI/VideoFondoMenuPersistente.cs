using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

// Solo acompana al VideoFondoMenu original; no conserva Canvas ni controladores.
[DefaultExecutionOrder(-10000)]
[RequireComponent(typeof(VideoPlayer))]
public sealed class VideoFondoMenuPersistente : MonoBehaviour
{
    private static VideoFondoMenuPersistente instancia;
    private static bool audioSilenciadoPorCreditos;
    private VideoPlayer video;
    private bool enMenu, preparando, primerFrame;
    private bool reproduccionSolicitada, esperandoFotograma;
    private long frameAlReanudar;
    public static bool EsperandoFotograma => instancia != null && instancia.enMenu &&
        (instancia.preparando || instancia.esperandoFotograma);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Reiniciar() { instancia = null; audioSilenciadoPorCreditos = false; }

    public static void SilenciarAudioPorCreditos(bool silenciar)
    {
        audioSilenciadoPorCreditos = silenciar;
        if (instancia != null) instancia.AplicarSilencioCreditos();
    }

    private void AplicarSilencioCreditos()
    {
        if (video.audioOutputMode != VideoAudioOutputMode.Direct) return;
        for (ushort i = 0; i < video.controlledAudioTrackCount; i++)
            video.SetDirectAudioMute(i, audioSilenciadoPorCreditos);
    }

    private void Awake()
    {
        video = GetComponent<VideoPlayer>();
        video.playOnAwake = false;
        if (instancia != null && instancia != this)
        {
            // El duplicado nunca debe escribir ni limpiar la textura conservada.
            video.targetTexture = null;
            video.enabled = false;
            Destroy(gameObject);
            return;
        }
        instancia = this;
        enMenu = gameObject.scene.name == "MainMenu";
        DontDestroyOnLoad(gameObject);
        video.isLooping = true;
        video.prepareCompleted += Preparado;
        video.frameReady += FotogramaListo;
        video.errorReceived += ErrorVideo;
        video.sendFrameReadyEvents = true;
        SceneManager.sceneLoaded += EscenaCargada;
        Preparar();
    }

    public static void Vincular(UnityEngine.UI.RawImage imagen)
    {
        if (instancia == null || imagen == null) return;
        imagen.texture = instancia.video.targetTexture;
        instancia.enMenu = true;
        instancia.Reanudar();
    }

    private void Preparar()
    {
        if (preparando) return;
        preparando = true;
        primerFrame = false;
        reproduccionSolicitada = false;
        esperandoFotograma = true;
        video.sendFrameReadyEvents = true;
        video.Prepare();
    }

    private void Preparado(VideoPlayer origen)
    {
        preparando = false;
        if (!origen.isPrepared) return;
        AplicarSilencioCreditos();
        // Obtener al menos un frame incluso si se abandono el menu muy pronto.
        ComenzarReproduccion();
    }

    private void FotogramaListo(VideoPlayer origen, long indice)
    {
        if (!origen.isPrepared || indice < 0 || !reproduccionSolicitada) return;
        // Una textura retenida no prueba que el decodificador haya avanzado.
        if (primerFrame && esperandoFotograma && indice == frameAlReanudar && enMenu) return;
        primerFrame = true;
        esperandoFotograma = false;
        origen.sendFrameReadyEvents = false;
        if (!enMenu) Pausar();
    }

    private void EscenaCargada(Scene escena, LoadSceneMode modo)
    {
        if (modo != LoadSceneMode.Single) return;
        enMenu = escena.name == "MainMenu";
        if (enMenu) Reanudar();
        else if (primerFrame) Pausar();
    }

    private void Reanudar()
    {
        if (!video.isPrepared)
        {
            Preparar();
            return;
        }
        if (primerFrame && video.targetTexture != null && !video.targetTexture.IsCreated())
        {
            // Recuperacion excepcional de recursos graficos perdidos.
            video.Stop();
            Preparar();
            return;
        }
        ComenzarReproduccion();
    }

    private void ComenzarReproduccion()
    {
        // sceneLoaded y Vincular pueden llegar antes de que Play se complete.
        // isPlaying por si solo no evita solicitudes repetidas en ese intervalo.
        if (reproduccionSolicitada) return;
        frameAlReanudar = video.frame;
        reproduccionSolicitada = true;
        esperandoFotograma = true;
        video.sendFrameReadyEvents = true;
        video.Play();
    }

    private void Pausar()
    {
        reproduccionSolicitada = false;
        esperandoFotograma = false;
        video.sendFrameReadyEvents = false;
        video.Pause();
    }

    private void ErrorVideo(VideoPlayer origen, string mensaje)
    {
        preparando = false;
        reproduccionSolicitada = false;
        esperandoFotograma = false;
        Debug.LogError("VideoFondoMenu: " + mensaje, this);
    }

    private void OnDestroy()
    {
        if (instancia != this) return;
        SceneManager.sceneLoaded -= EscenaCargada;
        if (video != null)
        {
            video.prepareCompleted -= Preparado;
            video.frameReady -= FotogramaListo;
            video.errorReceived -= ErrorVideo;
        }
        instancia = null;
    }
}
