#if UNITY_ANDROID
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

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
    private const float Margen = 24f;
    private Canvas canvas;
    private RectTransform contenido;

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

    private void Configurar(Canvas origen)
    {
        canvas = origen;
        var hijos = new List<RectTransform>();
        foreach (Transform hijo in transform)
            if (hijo is RectTransform rect) hijos.Add(rect);
        var go = new GameObject("DisenoHorizontalSeguroAndroid", typeof(RectTransform));
        contenido = (RectTransform)go.transform;
        contenido.SetParent(transform, false);
        contenido.anchorMin = contenido.anchorMax = new Vector2(0.5f, 0.5f);
        contenido.pivot = new Vector2(0.5f, 0.5f);
        contenido.sizeDelta = new Vector2(AnchoDiseno, AltoDiseno);
        // false conserva anchors, offsets, escala y posiciones locales serializadas.
        // Los paneles hermanos siguen siendo hermanos; sus scripts conservan referencias.
        foreach (RectTransform hijo in hijos) hijo.SetParent(contenido, false);
        Aplicar();
    }

    private void OnEnable() { Canvas.preWillRenderCanvases += Aplicar; }
    private void OnDisable() { Canvas.preWillRenderCanvases -= Aplicar; }
    private void Update() { Aplicar(); }

    private void Aplicar()
    {
        if (canvas == null || contenido == null || Screen.width <= 0 || Screen.height <= 0) return;
        Rect segura = Screen.safeArea;
        if (segura.width <= 0f || segura.height <= 0f) return;
        float factorCanvas = Mathf.Max(0.0001f, canvas.scaleFactor);
        // Espacio equivalente a un marco de 24 unidades a 1080p. Se calcula en
        // pixeles para que el scaler vertical del menu no afecte la distribucion.
        float margen = Mathf.Min(segura.width / AnchoDiseno, segura.height / AltoDiseno) * Margen;
        float escala = Mathf.Min((segura.width - 2f * margen) / AnchoDiseno,
            (segura.height - 2f * margen) / AltoDiseno) / factorCanvas;
        contenido.localScale = Vector3.one * escala;
        Vector2 centro = segura.center - new Vector2(Screen.width, Screen.height) * 0.5f;
        contenido.anchoredPosition = centro / factorCanvas;
    }
}
#endif
