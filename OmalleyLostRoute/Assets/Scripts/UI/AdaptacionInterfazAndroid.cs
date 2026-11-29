#if UNITY_ANDROID
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Mantiene el espacio de diseño horizontal de escritorio dentro de la zona segura.
/// Solo existe en Android (o en Play con Android como destino). No edita escenas,
/// entradas, CanvasScaler originales ni las posiciones que animan los paneles.
/// </summary>
[DefaultExecutionOrder(-2000)]
public sealed class AdaptacionInterfazAndroid : MonoBehaviour
{
    private const float AnchoDiseno = 1920f;
    private const float AltoDiseno = 1080f;
    private Canvas canvas;
    private RectTransform contenido;
    private Rect ultimaZonaSegura;
    private float ultimoFactorCanvas;
    private bool medidasAplicadas;
    private bool hud;
    private RectTransform panelCreditos, videoCreditos, botonRegresoCreditos;
    private Vector3 escalaBotonCreditos;
    private Rect zonaCreditosAplicada;
    private int anchoCreditosAplicado, altoCreditosAplicado;
    private float factorCreditosAplicado;
    private Vector2 tamanoPadreCreditosAplicado;
    private bool creditosAjustados;
    private Vector3 escalaCreditos, posicionCreditos;
    private readonly Vector3[] esquinasCreditos = new Vector3[4];
    private readonly List<RectTransform> fondosResultados = new List<RectTransform>();
    private readonly List<RawImage> fondosPantalla = new List<RawImage>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void PrepararPantalla()
    {
        Screen.orientation = ScreenOrientation.LandscapeLeft;
        Screen.fullScreen = true;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Registrar()
    {
        SceneManager.sceneLoaded -= Preparar;
        SceneManager.sceneLoaded += Preparar;
    }

    private static void Preparar(Scene escena, LoadSceneMode modo)
    {
        if (!Application.isEditor && Application.platform != RuntimePlatform.Android) return;
        foreach (Canvas candidato in FindObjectsByType<Canvas>(FindObjectsInactive.Include))
        {
            if (candidato.gameObject.scene != escena || !candidato.isRootCanvas ||
                candidato.renderMode == RenderMode.WorldSpace ||
                candidato.GetComponent<ControlesTactiles>() != null ||
                candidato.name == "ControlesTactilesAndroid" ||
                candidato.GetComponent<AdaptacionInterfazAndroid>() != null) continue;
            var ajuste = candidato.gameObject.AddComponent<AdaptacionInterfazAndroid>();
            ajuste.Configurar(candidato);
        }
    }

    internal void Configurar(Canvas origen)
    {
        if (canvas != null) return;
        canvas = origen;
        hud = origen.name == "CanvasHUD";
        foreach (RawImage imagen in origen.GetComponentsInChildren<RawImage>(true))
        {
            // Los fondos siguen bajo su panel/CanvasGroup: no activarlos ni
            // separarlos de su visibilidad. El video de creditos conserva el
            // encuadre del pergamino al que estan alineados mascara y adornos.
            if (imagen.name == "VideoAjustes" || imagen.name == "VideoTienda" ||
                imagen.name == "FondoVideoIslas") fondosPantalla.Add(imagen);
        }
        foreach (RawImage imagen in origen.GetComponentsInChildren<RawImage>(true))
        {
            if (imagen.name != "VideoCreditos") continue;
            // Excluir el borde inferior susceptible a relleno del decodificador.
            // Medio texel adicional evita que el filtrado vuelva a muestrearlo.
            if (imagen.texture != null && imagen.texture.height > 0)
            {
                float borde = Mathf.Min(8.5f / imagen.texture.height, 0.01f);
                imagen.uvRect = new Rect(0f, borde, 1f, 1f - borde);
            }
            videoCreditos = imagen.rectTransform;
            panelCreditos = videoCreditos.parent as RectTransform;
            if (panelCreditos != null)
            {
                escalaCreditos = panelCreditos.localScale;
                posicionCreditos = panelCreditos.anchoredPosition3D;
                botonRegresoCreditos = panelCreditos.Find("BotonRegresar") as RectTransform;
                if (botonRegresoCreditos != null) escalaBotonCreditos = botonRegresoCreditos.localScale;
            }
            break;
        }
        if (System.Array.IndexOf(ProgresoIslas.Escenas, origen.gameObject.scene.name) >= 0)
        {
            foreach (Image imagen in origen.GetComponentsInChildren<Image>(true))
                if ((imagen.name == "PanelDerrota" || imagen.name == "PanelCompletado") &&
                    imagen.color.a > 0f && imagen.sprite == null)
                    fondosResultados.Add(imagen.rectTransform);
        }
        var hijos = new List<RectTransform>();
        foreach (Transform hijo in transform)
            if (hijo is RectTransform rect) hijos.Add(rect);
        var go = new GameObject("DisenoHorizontalSeguroAndroid", typeof(RectTransform));
        contenido = (RectTransform)go.transform;
        contenido.SetParent(transform, false);
        contenido.anchorMin = contenido.anchorMax = new Vector2(0.5f, 0.5f);
        contenido.pivot = new Vector2(0.5f, 0.5f);
        contenido.sizeDelta = new Vector2(AnchoDiseno, AltoDiseno);
        // El nuevo padre tiene otro pivote y tamano. SetParent por si solo no
        // expresa que queremos conservar el diseno anclado, no la posicion local.
        foreach (RectTransform hijo in hijos) CambiarPadreConDiseno(hijo, contenido);
        Aplicar();
    }

    internal static void CambiarPadreConDiseno(RectTransform hijo, RectTransform padre)
    {
        Vector2 minimo = hijo.anchorMin, maximo = hijo.anchorMax;
        Vector2 pivote = hijo.pivot, tamano = hijo.sizeDelta;
        Vector3 posicion = hijo.anchoredPosition3D, escala = hijo.localScale;
        Quaternion rotacion = hijo.localRotation;
        hijo.SetParent(padre, false);
        hijo.anchorMin = minimo;
        hijo.anchorMax = maximo;
        hijo.pivot = pivote;
        hijo.sizeDelta = tamano;
        hijo.localScale = escala;
        hijo.localRotation = rotacion;
        hijo.anchoredPosition3D = posicion;
    }

    private void OnEnable() { Canvas.preWillRenderCanvases += ActualizarPresentacion; }
    private void OnDisable() { Canvas.preWillRenderCanvases -= ActualizarPresentacion; }
    private void Update() { Aplicar(); }

    private void ActualizarPresentacion()
    {
        Aplicar();
        AjustarCreditos();
        foreach (RectTransform fondo in fondosResultados) AjustarFondoResultado(fondo);
        foreach (RawImage imagen in fondosPantalla)
        {
            if (imagen == null || imagen.texture == null || imagen.canvas == null ||
                imagen.canvas.rootCanvas != canvas) continue;
            RectTransform rect = imagen.rectTransform;
            var padre = rect.parent as RectTransform;
            if (padre == null) continue;
            Camera camara = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(padre, Vector2.zero, camara, out Vector2 minimo) ||
                !RectTransformUtility.ScreenPointToLocalPointInRectangle(padre,
                    new Vector2(Screen.width, Screen.height), camara, out Vector2 maximo)) continue;
            Vector2 tamano = maximo - minimo;
            if (tamano.x <= 0 || tamano.y <= 0) continue;
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = (minimo + maximo) * 0.5f - padre.rect.center;
            rect.sizeDelta = tamano;
            // Cover con UV centradas: un mismo factor para ambos ejes, sin
            // estirar el video ni crear otro decodificador/AudioSource.
            float origen = (float)imagen.texture.width / imagen.texture.height;
            float destino = tamano.x / tamano.y;
            float ancho = Mathf.Min(1f, destino / origen);
            float alto = Mathf.Min(1f, origen / destino);
            imagen.uvRect = new Rect((1f - ancho) * 0.5f, (1f - alto) * 0.5f, ancho, alto);
        }
    }

    private void AjustarCreditos()
    {
        if (panelCreditos == null || videoCreditos == null || !panelCreditos.gameObject.activeInHierarchy) return;
        var padre = panelCreditos.parent as RectTransform;
        if (padre == null) return;
        if (creditosAjustados && anchoCreditosAplicado == Screen.width && altoCreditosAplicado == Screen.height &&
            zonaCreditosAplicada == Screen.safeArea && factorCreditosAplicado == canvas.scaleFactor &&
            tamanoPadreCreditosAplicado == padre.rect.size) return;
        Camera camara = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(padre, Vector2.zero, camara, out Vector2 minimo) ||
            !RectTransformUtility.ScreenPointToLocalPointInRectangle(padre, new Vector2(Screen.width, Screen.height), camara, out Vector2 maximo)) return;
        panelCreditos.localScale = escalaCreditos;
        panelCreditos.anchoredPosition3D = posicionCreditos;
        videoCreditos.GetWorldCorners(esquinasCreditos);
        Vector3 inferior = padre.InverseTransformPoint(esquinasCreditos[0]);
        Vector3 superior = padre.InverseTransformPoint(esquinasCreditos[2]);
        float ancho = superior.x - inferior.x, alto = superior.y - inferior.y;
        if (ancho <= 0f || alto <= 0f) return;
        float sx = (maximo.x - minimo.x) / ancho, sy = (maximo.y - minimo.y) / alto;
        panelCreditos.localScale = new Vector3(escalaCreditos.x * sx, escalaCreditos.y * sy, escalaCreditos.z);
        videoCreditos.GetWorldCorners(esquinasCreditos);
        inferior = padre.InverseTransformPoint(esquinasCreditos[0]);
        superior = padre.InverseTransformPoint(esquinasCreditos[2]);
        Vector2 desplazamiento = (minimo + maximo - new Vector2(inferior.x + superior.x, inferior.y + superior.y)) * 0.5f;
        panelCreditos.anchoredPosition3D += new Vector3(desplazamiento.x, desplazamiento.y, 0f);
        // Compensar el escalado heredado sin alterar la imagen con Preserve Aspect,
        // su centro, sus eventos ni el RectTransform usado por el raycast.
        if (botonRegresoCreditos != null && sx > 0f)
            botonRegresoCreditos.localScale = new Vector3(escalaBotonCreditos.x * sy / sx,
                escalaBotonCreditos.y, escalaBotonCreditos.z);
        anchoCreditosAplicado = Screen.width;
        altoCreditosAplicado = Screen.height;
        zonaCreditosAplicada = Screen.safeArea;
        factorCreditosAplicado = canvas.scaleFactor;
        tamanoPadreCreditosAplicado = padre.rect.size;
        creditosAjustados = true;
    }

    private void AjustarFondoResultado(RectTransform fondo)
    {
        if (fondo == null || !fondo.gameObject.activeInHierarchy) return;
        var padre = fondo.parent as RectTransform;
        if (padre == null) return;
        Camera camara = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(padre, Vector2.zero, camara, out Vector2 minimo) ||
            !RectTransformUtility.ScreenPointToLocalPointInRectangle(padre, new Vector2(Screen.width, Screen.height), camara, out Vector2 maximo)) return;
        Vector3 escala = fondo.localScale;
        if (Mathf.Abs(escala.x) < 0.0001f || Mathf.Abs(escala.y) < 0.0001f) return;
        fondo.anchorMin = fondo.anchorMax = new Vector2(0.5f, 0.5f);
        fondo.pivot = new Vector2(0.5f, 0.5f);
        fondo.anchoredPosition = (minimo + maximo) * 0.5f - padre.rect.center;
        fondo.sizeDelta = new Vector2((maximo.x - minimo.x) / Mathf.Abs(escala.x), (maximo.y - minimo.y) / Mathf.Abs(escala.y));
    }

    private void Aplicar()
    {
        if (canvas == null || contenido == null || Screen.width <= 0 || Screen.height <= 0) return;
        Rect segura = Screen.safeArea;
        if (segura.width <= 0f || segura.height <= 0f) return;
        float factorCanvas = Mathf.Max(0.0001f, canvas.scaleFactor);
        if (medidasAplicadas && segura == ultimaZonaSegura && factorCanvas == ultimoFactorCanvas) return;
        ultimaZonaSegura = segura;
        ultimoFactorCanvas = factorCanvas;
        medidasAplicadas = true;
        // Ajustar solo la UI al area segura, sin margenes adicionales ni cambiar
        // el viewport de la camara. El escenario y los fondos siguen a pantalla completa.
        float escala = Mathf.Min(segura.width / AnchoDiseno,
            segura.height / AltoDiseno) / factorCanvas;
        contenido.localScale = Vector3.one * escala;
        // HUD anclado a los bordes seguros, sin limitarlo a una franja 16:9.
        // Los paneles del menu mantienen su composicion original centrada.
        contenido.sizeDelta = new Vector2(hud ? segura.width / (factorCanvas * escala) : AnchoDiseno, AltoDiseno);
        Vector2 centro = segura.center - new Vector2(Screen.width, Screen.height) * 0.5f;
        contenido.anchoredPosition = centro / factorCanvas;
    }
}
#endif
