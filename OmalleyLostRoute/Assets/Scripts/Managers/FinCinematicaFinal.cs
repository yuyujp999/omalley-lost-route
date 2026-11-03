using UnityEngine;
using UnityEngine.Video;
using UnityEngine.UI;

[DisallowMultipleComponent]
[RequireComponent(typeof(VideoPlayer))]
public class FinCinematicaFinal : MonoBehaviour
{
    private static GameObject cubiertaTransicion;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ReiniciarCubierta()
    {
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
    }

    private void OnEnable()
    {
        reproductor.loopPointReached += AlTerminarVideo;
    }

    private void OnDisable()
    {
        reproductor.loopPointReached -= AlTerminarVideo;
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
        CubrirTransicion(); // Cubrir antes de liberar la imagen del video.
        reproductor.Stop(); // Detener tambien el audio antes de cargar los creditos.
        MainMenuManager.CargarConCreditos();
    }
}
