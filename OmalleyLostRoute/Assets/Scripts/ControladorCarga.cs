using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ControladorCarga : MonoBehaviour
{
    private const string EscenaCarga = "Assets/ESCENAS/PantallaCarga.unity";
    private const string DestinoPredeterminado = "IslaTropical";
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
        SceneManager.LoadScene(EscenaCarga, LoadSceneMode.Single);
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
        destino = destinoPendiente ?? DestinoPredeterminado;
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
        string ruta = BuscarEscenaHabilitada(destino);
        if (ruta == null || ruta == EscenaCarga)
        {
            Debug.LogError("El destino no existe o no esta habilitado en Build Settings: " + destino, this);
            yield break;
        }

        // Dar al Canvas su primer frame; el tiempo minimo ya cuenta desde Awake.
        yield return null;
        operacion = SceneManager.LoadSceneAsync(ruta, LoadSceneMode.Single);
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
