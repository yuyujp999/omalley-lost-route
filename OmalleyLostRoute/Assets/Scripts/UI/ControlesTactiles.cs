using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Solo aporta entradas; PlayerController conserva toda la mecanica.</summary>
[DefaultExecutionOrder(-50)]
public sealed class ControlesTactiles : MonoBehaviour
{
    private static ControlesTactiles instancia;
    private readonly BotonTactil[] botones = new BotonTactil[5];
    private CanvasGroup grupo;
    private PlayerController jugador;
    private bool disponible;
    private bool conFoco = true;
    private bool aplicacionPausada;
    private static readonly string[] nombresSprites = { "Izquierda", "Derecha", "Salto", "Ataque", "Agacharse" };
    public static float Horizontal => instancia != null && instancia.disponible
        ? (instancia.botones[1].Presionado ? 1f : 0f) - (instancia.botones[0].Presionado ? 1f : 0f) : 0f;
    public static bool Saltar => instancia != null && instancia.disponible && instancia.botones[2].Pulsado;
    public static bool Atacar => instancia != null && instancia.disponible && instancia.botones[3].Pulsado;
    public static bool Agacharse => instancia != null && instancia.disponible && instancia.botones[4].Presionado;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Reiniciar()
    {
        instancia = null;
#if UNITY_ANDROID
        SceneManager.sceneLoaded -= Preparar;
        SceneManager.sceneLoaded += Preparar;
#endif
    }

    private static void Preparar(Scene escena, LoadSceneMode modo)
    {
#if !UNITY_ANDROID
        return;
#else
        if (!Application.isEditor && Application.platform != RuntimePlatform.Android) return;
        if (System.Array.IndexOf(ProgresoIslas.Escenas, escena.name) < 0 || instancia != null) return;
        Screen.orientation = ScreenOrientation.LandscapeLeft;
        var sprites = new Sprite[nombresSprites.Length];
        for (int i = 0; i < sprites.Length; i++)
        {
            sprites[i] = Resources.Load<Sprite>("ControlesAndroid/" + nombresSprites[i]);
            if (sprites[i] == null)
            {
                Debug.LogError("Falta el sprite de control Android: " + nombresSprites[i]);
                return; // No crear controles incompletos ni duplicados.
            }
        }
        var go = new GameObject("ControlesTactilesAndroid", typeof(RectTransform), typeof(Canvas),
            typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(CanvasGroup));
        SceneManager.MoveGameObjectToScene(go, escena);
        var canvasControles = go.GetComponent<Canvas>();
        canvasControles.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasControles.sortingOrder = 50;
        var scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        instancia = go.AddComponent<ControlesTactiles>();
        instancia.grupo = go.GetComponent<CanvasGroup>();
        instancia.jugador = FindAnyObjectByType<PlayerController>();
        var zona = new GameObject("ZonaSegura", typeof(RectTransform));
        zona.transform.SetParent(go.transform, false);
        zona.AddComponent<ZonaSeguraAndroid>();
        instancia.CrearBoton(zona.transform, 0, sprites[0], false, new Vector2(145, 145));
        instancia.CrearBoton(zona.transform, 1, sprites[1], false, new Vector2(381, 145));
        instancia.CrearBoton(zona.transform, 2, sprites[2], true, new Vector2(-145, 381));
        instancia.CrearBoton(zona.transform, 3, sprites[3], true, new Vector2(-145, 145));
        instancia.CrearBoton(zona.transform, 4, sprites[4], true, new Vector2(-381, 145));
        instancia.Limpiar();
        instancia.grupo.alpha = 0f;
        instancia.grupo.blocksRaycasts = false;
#endif
    }

    private void CrearBoton(Transform padre, int indice, Sprite sprite, bool derecha, Vector2 posicion)
    {
        var go = new GameObject(nombresSprites[indice], typeof(RectTransform), typeof(Image), typeof(BotonTactil));
        go.transform.SetParent(padre, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = new Vector2(derecha ? 1f : 0f, 0f);
        rt.sizeDelta = new Vector2(220, 220); // Area de toque ligeramente mayor que la madera.
        rt.anchoredPosition = posicion;
        go.GetComponent<Image>().color = Color.clear;
        botones[indice] = go.GetComponent<BotonTactil>();
        var madera = new GameObject("Madera", typeof(RectTransform), typeof(Image));
        madera.transform.SetParent(go.transform, false);
        var rect = (RectTransform)madera.transform;
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(204, 204);
        var imagen = madera.GetComponent<Image>();
        imagen.sprite = sprite;
        imagen.preserveAspect = true;
        imagen.raycastTarget = false;
        botones[indice].ConfigurarImagen(imagen);
    }

    private void Update()
    {
        disponible = conFoco && !aplicacionPausada && jugador != null && !jugador.EstaMuerto() && Time.timeScale > 0f &&
            !NavegacionMandoUI.BloqueaJuego && Time.frameCount > NavegacionMandoUI.UltimoFrameUI + 1 &&
            (LevelManager.Instance == null || LevelManager.Instance.IntentoActivo);
        grupo.alpha = disponible ? 1f : 0f;
        grupo.blocksRaycasts = disponible;
        if (!disponible) Limpiar();
    }

    private void Limpiar() { foreach (var boton in botones) if (boton != null) boton.Limpiar(); }
    private void OnApplicationFocus(bool foco) { conFoco = foco; if (!foco) { disponible = false; Limpiar(); } }
    private void OnApplicationPause(bool pausa) { aplicacionPausada = pausa; if (pausa) { disponible = false; Limpiar(); } }
    private void OnDisable() { disponible = false; Limpiar(); }
    private void OnDestroy() { if (instancia == this) instancia = null; }
}
