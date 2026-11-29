using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ControladorCarga : MonoBehaviour
{
    private const string EscenaCarga = "Assets/ESCENAS/PantallaCarga.unity";
    private static string destinoPendiente;

    [SerializeField] private GameObject fondoCarga;
    [SerializeField] private GameObject fondoCarga2;
    [SerializeField] private GameObject fraseCarga;
    [SerializeField] private GameObject fraseCarga2;
    [SerializeField] private GameObject barraGris;
    [SerializeField] private Image barraDorada;

    [SerializeField, Min(0f)] private float duracionMinima = 3f;

    private string destino;
    private AsyncOperation operacion;
    private double inicioPresentacion;
    private FondoReferenciaPantalla fondoReferencia, fondoReferencia2;

    private void OnEnable() { Canvas.preWillRenderCanvases += AjustarFondos; }
    private void OnDisable() { Canvas.preWillRenderCanvases -= AjustarFondos; }

    private void AjustarFondos()
    {
        fondoReferencia?.Aplicar();
        fondoReferencia2?.Aplicar();
    }

    private static FondoReferenciaPantalla PrepararFondo(GameObject fondo, int orden)
    {
        if (fondo == null) return null;
        Image imagen = fondo.GetComponent<Image>();
        if (imagen == null || imagen.sprite == null) return null;
        Rect area = imagen.sprite.rect;
        return new FondoReferenciaPantalla(imagen.rectTransform, area.width / area.height, orden);
    }

    // Tambien reiniciar el destino cuando se juega sin Domain Reload.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ReiniciarSolicitud()
    {
        destinoPendiente = null;
    }

    /// <summary>Carga una escena habilitada pasando por PantallaCarga.
    /// Acepta su nombre o su ruta completa dentro de Assets.</summary>
    public static bool CargarEscena(string escenaDestino)
    {
        if (destinoPendiente != null || SceneManager.GetActiveScene().path == EscenaCarga)
            return false;

        string ruta = BuscarEscenaHabilitada(escenaDestino);
        if (ruta == null || ruta == EscenaCarga || !Application.CanStreamedLevelBeLoaded(EscenaCarga))
        {
            Debug.LogError("No se puede iniciar la carga. Revisa el destino y PantallaCarga en Build Settings: " + escenaDestino);
            return false;
        }

        destinoPendiente = ruta;
        Time.timeScale = 1f;
        OMalley.Monitoring.RuntimeMonitor.LoadScene(EscenaCarga, LoadSceneMode.Single);
        return true;
    }

    private static string BuscarEscenaHabilitada(string nombreORuta)
    {
        if (string.IsNullOrWhiteSpace(nombreORuta)) return null;
        for (int i = 0; i < SceneManager.sceneCountInBuildSettings; i++)
        {
            string ruta = SceneUtility.GetScenePathByBuildIndex(i);
            if ((ruta == nombreORuta || Path.GetFileNameWithoutExtension(ruta) == nombreORuta) &&
                Application.CanStreamedLevelBeLoaded(ruta))
                return ruta;
        }
        return null;
    }

    private void Awake()
    {
        inicioPresentacion = Time.realtimeSinceStartupAsDouble;
        destino = destinoPendiente ?? ProgresoIslas.EscenaParaJugar;
        destinoPendiente = null; // Consumir la solicitud; no reutilizar destinos viejos.
        Time.timeScale = 1f;

        if (fondoCarga == null || fondoCarga2 == null || fraseCarga == null ||
            fraseCarga2 == null || barraGris == null || barraDorada == null)
        {
            Debug.LogError("Faltan referencias en ControladorCarga.", this);
            enabled = false;
            return;
        }

        // Desactivar ambas parejas antes de elegir: nunca mezclar fondo y frase.
        fondoCarga.SetActive(false);
        fondoCarga2.SetActive(false);
        fraseCarga.SetActive(false);
        fraseCarga2.SetActive(false);
        bool primera = Random.Range(0, 2) == 0;
        (primera ? fondoCarga : fondoCarga2).SetActive(true);
        (primera ? fraseCarga : fraseCarga2).SetActive(true);
        barraGris.SetActive(true);
        barraDorada.gameObject.SetActive(true);
        barraDorada.fillAmount = 0f;
    }

    private IEnumerator Start()
    {
        if (!enabled) yield break;
        // sceneLoaded ya termino: separar solo los fondos del contenedor
        // Android, conservando frases, barra, colores y tiempos originales.
        fondoReferencia = PrepararFondo(fondoCarga, 0);
        fondoReferencia2 = PrepararFondo(fondoCarga2, 1);
        AjustarFondos();
        string ruta = BuscarEscenaHabilitada(destino);
        if (ruta == null || ruta == EscenaCarga)
        {
            Debug.LogError("El destino no existe o no esta habilitado en Build Settings: " + destino, this);
            yield break;
        }

        // Dar al Canvas su primer frame; el tiempo minimo ya cuenta desde Awake.
        yield return null;
        operacion = OMalley.Monitoring.RuntimeMonitor.LoadSceneAsync(ruta, LoadSceneMode.Single);
        if (operacion == null)
        {
            Debug.LogError("Unity no pudo iniciar la carga de " + ruta, this);
            yield break;
        }
        operacion.allowSceneActivation = false;

        float minimo = Mathf.Max(0f, duracionMinima);
        while (operacion.progress < 0.9f ||
            Time.realtimeSinceStartupAsDouble - inicioPresentacion < minimo)
        {
            // Indicador visual de carga + presentacion, no porcentaje exacto.
            // Reservar el ultimo tramo hasta cumplir AMBAS condiciones.
            float progresoReal = Mathf.Clamp01(operacion.progress / 0.9f);
            float presentacion = minimo > 0f
                ? Mathf.Clamp01((float)(Time.realtimeSinceStartupAsDouble - inicioPresentacion) / minimo)
                : 1f;
            float objetivo = 0.95f * Mathf.Min(progresoReal, presentacion);
            float rapidez = minimo > 0f ? 1f / minimo : 4f;
            barraDorada.fillAmount = Mathf.MoveTowards(
                barraDorada.fillAmount, Mathf.Max(barraDorada.fillAmount, objetivo),
                Time.unscaledDeltaTime * rapidez);
            yield return null;
        }

        // Carga preparada y tiempo cumplido: terminar suavemente antes de activar.
        // Con duracion 0 no imponer ninguna espera adicional por la animacion.
        if (minimo > 0f)
        {
            while (barraDorada.fillAmount < 1f)
            {
                barraDorada.fillAmount = Mathf.MoveTowards(
                    barraDorada.fillAmount, 1f, Time.unscaledDeltaTime * 4f);
                yield return null;
            }
        }
        else
        {
            barraDorada.fillAmount = 1f;
        }
        operacion.allowSceneActivation = true;
    }

    private void OnDestroy()
    {
        // No dejar bloqueada la cola de cargas si otro sistema cierra esta escena.
        if (operacion != null && !operacion.isDone)
            operacion.allowSceneActivation = true;
    }
}

// Ajuste compartido por los dos fondos de carga y el video de MainMenu.
// No es un componente y no cambia los valores guardados en las escenas.
internal sealed class FondoReferenciaPantalla
{
    private readonly RectTransform fondo, lienzo;
    private readonly Vector2 tamanoOriginal, amplitudAnchors, anchorPivote;
    private readonly float aspecto;

    internal FondoReferenciaPantalla(RectTransform referencia, float proporcion, int orden)
    {
        fondo = referencia;
        Canvas canvas = fondo.GetComponentInParent<Canvas>();
        if (canvas == null || proporcion <= 0f) return;
        lienzo = canvas.rootCanvas.transform as RectTransform;
        aspecto = proporcion;
        tamanoOriginal = fondo.sizeDelta;
        amplitudAnchors = fondo.anchorMax - fondo.anchorMin;
        anchorPivote = fondo.anchorMin + Vector2.Scale(amplitudAnchors, fondo.pivot);
#if UNITY_ANDROID
        // Invertir el traslado del adaptador sin perder el encuadre anclado.
        AdaptacionInterfazAndroid.CambiarPadreConDiseno(fondo, lienzo);
#else
        fondo.SetParent(lienzo, false);
#endif
        fondo.SetSiblingIndex(orden);
    }

    internal void Aplicar()
    {
        if (fondo == null || lienzo == null || aspecto <= 0f) return;
        Rect pantalla = lienzo.rect;
        Vector2 escala = new Vector2(fondo.localScale.x, fondo.localScale.y);
        if (pantalla.width <= 0f || pantalla.height <= 0f || escala.x <= 0f || escala.y <= 0f) return;
        Vector2 pivote = pantalla.min + Vector2.Scale(pantalla.size, anchorPivote) + fondo.anchoredPosition;
        Vector2 baseDiseno = Vector2.Scale(pantalla.size, amplitudAnchors) + tamanoOriginal;
        // Crecer alrededor del pivote original, sin recentrar la composicion.
        float ancho = Mathf.Max(baseDiseno.x * escala.x, baseDiseno.y * escala.y * aspecto);
        Vector2 p = fondo.pivot;
        if (p.x > 0f) ancho = Mathf.Max(ancho, (pivote.x - pantalla.xMin) / p.x);
        if (p.x < 1f) ancho = Mathf.Max(ancho, (pantalla.xMax - pivote.x) / (1f - p.x));
        if (p.y > 0f) ancho = Mathf.Max(ancho, (pivote.y - pantalla.yMin) / p.y * aspecto);
        if (p.y < 1f) ancho = Mathf.Max(ancho, (pantalla.yMax - pivote.y) / (1f - p.y) * aspecto);
        fondo.sizeDelta = new Vector2(ancho / escala.x, ancho / aspecto / escala.y)
            - Vector2.Scale(pantalla.size, amplitudAnchors);
    }
}
