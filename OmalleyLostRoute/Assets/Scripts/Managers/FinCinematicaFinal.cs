using UnityEngine;
using UnityEngine.Video;
using UnityEngine.UI;

[DisallowMultipleComponent]
[RequireComponent(typeof(VideoPlayer))]
public class FinCinematicaFinal : MonoBehaviour
{
    [Header("Continuidad musical hacia créditos")]
    [SerializeField] private AudioClip musicaCreditos;
    [SerializeField, Min(0)] private float inicioCancionEnVideo = 2.266625f;
    [SerializeField, Min(0)] private float transferirMusicaEnSegundo = 45f;
    [SerializeField, Range(0, 1)] private float volumenMusicaCreditos = 0.07f;
    private static FinCinematicaFinal musicaPersistente;
    private AudioSource fuenteMusica;
    private bool musicaTransferida;
    private static GameObject cubiertaTransicion;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ReiniciarCubierta()
    {
        musicaPersistente = null;
        RetirarCubierta();
    }

    private static void CubrirTransicion()
    {
        if (cubiertaTransicion != null) return;
        cubiertaTransicion = new GameObject("NegroTransicionCreditos", typeof(RectTransform),
            typeof(Canvas), typeof(GraphicRaycaster));
        DontDestroyOnLoad(cubiertaTransicion);
        Canvas canvas = cubiertaTransicion.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = short.MaxValue;
        var negro = new GameObject("Negro", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        negro.transform.SetParent(cubiertaTransicion.transform, false);
        RectTransform rect = (RectTransform)negro.transform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        negro.GetComponent<Image>().color = Color.black;
        Canvas.ForceUpdateCanvases();
    }

    public static void RetirarCubierta()
    {
        if (cubiertaTransicion == null) return;
        cubiertaTransicion.SetActive(false);
        Destroy(cubiertaTransicion);
        cubiertaTransicion = null;
    }

    private VideoPlayer reproductor;
    private bool transicionIniciada;

    private void Awake()
    {
        reproductor = GetComponent<VideoPlayer>();
        fuenteMusica = GetComponent<AudioSource>();
        if (musicaCreditos != null) musicaCreditos.LoadAudioData();
    }

    private void OnEnable()
    {
        reproductor.loopPointReached += AlTerminarVideo;
        ConfiguracionAudio.Cambio += AplicarVolumenMusica;
    }

    private void OnDisable()
    {
        reproductor.loopPointReached -= AlTerminarVideo;
        ConfiguracionAudio.Cambio -= AplicarVolumenMusica;
    }

    private void Update()
    {
        // El tramo final ya contiene solo la música: cambiar su fuente sin tocar el video.
        if (!musicaTransferida && !transicionIniciada && reproductor.isPlaying &&
            reproductor.time >= transferirMusicaEnSegundo)
            ContinuarMusica(reproductor.time);
    }

    private void ContinuarMusica(double tiempoVideo)
    {
        if (musicaTransferida || musicaCreditos == null || fuenteMusica == null) return;
        if (musicaCreditos.loadState != AudioDataLoadState.Loaded) return;
        if (musicaPersistente != null && musicaPersistente != this)
            LiberarMusicaCreditos(musicaPersistente.fuenteMusica);
        // Desconectar la pista integrada antes de reutilizar su único AudioSource.
        reproductor.audioOutputMode = VideoAudioOutputMode.None;
        fuenteMusica.Stop();
        fuenteMusica.clip = musicaCreditos;
        fuenteMusica.playOnAwake = false;
        fuenteMusica.spatialBlend = 0;
        fuenteMusica.loop = true;
        fuenteMusica.pitch = 1;
        double segundo = System.Math.Max(MainMenuManager.InicioAudibleMusicaCreditos, tiempoVideo - inicioCancionEnVideo);
        fuenteMusica.timeSamples = (int)((segundo * musicaCreditos.frequency) % musicaCreditos.samples);
        musicaTransferida = true;
        musicaPersistente = this;
        DontDestroyOnLoad(gameObject);
        AplicarVolumenMusica();
        fuenteMusica.Play();
    }

    private void AplicarVolumenMusica()
    {
        if (musicaTransferida && fuenteMusica != null)
            fuenteMusica.volume = volumenMusicaCreditos * ConfiguracionAudio.Musica;
    }

    public static AudioSource ObtenerMusicaCreditos(AudioClip clip)
    {
        return musicaPersistente != null && musicaPersistente.musicaTransferida &&
            musicaPersistente.fuenteMusica != null && musicaPersistente.fuenteMusica.clip == clip
            ? musicaPersistente.fuenteMusica : null;
    }

    public static void LiberarMusicaCreditos(AudioSource fuente)
    {
        if (musicaPersistente == null || musicaPersistente.fuenteMusica != fuente) return;
        FinCinematicaFinal anterior = musicaPersistente;
        musicaPersistente = null;
        anterior.fuenteMusica.Stop();
        Destroy(anterior.gameObject);
    }

    private void OnDestroy()
    {
        if (musicaPersistente == this) musicaPersistente = null;
    }

    private void AlTerminarVideo(VideoPlayer video)
    {
        FinalizarCinematica();
    }

    public void SaltarCinematica()
    {
        FinalizarCinematica();
    }

    private void FinalizarCinematica()
    {
        if (transicionIniciada) return;
        transicionIniciada = true;
        reproductor.loopPointReached -= AlTerminarVideo;
        ContinuarMusica(reproductor.time);
        CubrirTransicion(); // Cubrir antes de liberar la imagen del video.
        reproductor.Stop(); // La música transferida sigue en su AudioSource independiente.
        MainMenuManager.CargarConCreditos();
    }
}
