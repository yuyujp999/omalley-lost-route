
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

    // =====================================================
    // PROGRESO DEL NIVEL
    // =====================================================

    [Header("PROGRESO DEL NIVEL")]
    public int totalFragments = 4;

    private int currentFragments = 0;
    private int totalCoins = 0;

    private ProgresoMapa progresoMapa;

    // =====================================================
    // UI
    // =====================================================

    [Header("UI")]
    public TextMeshProUGUI coinsText;
    public TextMeshProUGUI fragmentsText;
    public Image shieldIcon;
    public GameObject[] lifeIcons;

    // =====================================================
    // PANELES
    // =====================================================

    [Header("PANELES")]
    public GameObject panelNivelCompletado;
    public GameObject panelDerrota;

    // =====================================================
    // CONFIGURACIÓN
    // =====================================================

    [Header("CONFIGURACIÓN")]
    public bool pausarAlCompletar = true;

    public bool IsGoldRushActive { get; private set; }

    private bool jugadorMuerto;
    private bool secuenciaDerrotaIniciada;
    private bool causaMuerteRegistrada;
    private int monedasAlMorir;
    private bool nivelCompletado;
    // Nuevo identificador por intento; no se guarda progreso a mitad de la isla.
    private readonly string intentoTienda = System.Guid.NewGuid().ToString("N");
    public enum ResultadoIntento
    {
        EnCurso,
        Muerte,
        IslaCompletada,
        ObjetivoIncompleto,
        AbandonoVoluntario
    }

    public ResultadoIntento ResultadoActual { get; private set; } = ResultadoIntento.EnCurso;
    public bool IntentoActivo => ResultadoActual == ResultadoIntento.EnCurso;

    // El resultado se reserva antes de guardar o notificar a la tienda.
    // Paneles, callbacks repetidos y cambios de escena no pueden cobrarlo de nuevo.
    private void TerminarIntento(ResultadoIntento resultado)
    {
        if (!IntentoActivo || resultado == ResultadoIntento.EnCurso) return;
        ResultadoActual = resultado;
        if (resultado != ResultadoIntento.AbandonoVoluntario &&
            System.Array.IndexOf(ProgresoIslas.Escenas, gameObject.scene.name) >= 0)
            TiendaGuardado.AcreditarIntento(intentoTienda, ObtenerMonedasTotales());
    }

    public void AbandonarIntento() => TerminarIntento(ResultadoIntento.AbandonoVoluntario);

    private Coroutine goldRushRoutine;

    // =====================================================
    // TIPO DE DERROTA
    // =====================================================

    [Header("TIPO DE DERROTA")]

    public ImagenDerrotaUI.TipoMuerte causaMuerte =
        ImagenDerrotaUI.TipoMuerte.Estructura;

    // =====================================================
    // AWAKE
    // =====================================================

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        BuscarPaneles();
        BuscarProgresoMapa();
    }

    // =====================================================
    // START
    // =====================================================

    private void Start()
    {
        Time.timeScale = 1f;

        jugadorMuerto = false;
        nivelCompletado = false;

        currentFragments = 0;
        totalCoins = 0;

        causaMuerte =
            ImagenDerrotaUI.TipoMuerte.Estructura;

        BuscarPaneles();
        BuscarProgresoMapa();

        if (progresoMapa != null)
        {
            progresoMapa.EstablecerFragmentos(0);
        }

        ActualizarUI();

        if (shieldIcon != null)
        {
            shieldIcon.enabled = false;
        }

        if (panelNivelCompletado != null)
        {
            panelNivelCompletado.SetActive(false);
        }

        if (panelDerrota != null)
        {
            panelDerrota.SetActive(false);
        }
    }

    // =====================================================
    // BUSCAR PANELES
    // =====================================================

    private void BuscarPaneles()
    {
        if (panelNivelCompletado == null)
        {
            panelNivelCompletado =
                BuscarObjetoInclusoDesactivado(
                    "PanelCompletado");
        }

        if (panelDerrota == null)
        {
            panelDerrota =
                BuscarObjetoInclusoDesactivado(
                    "PanelDerrota");
        }

        if (panelNivelCompletado == null)
        {
            Debug.LogError(
                "No se encontró PanelCompletado.");
        }

        if (panelDerrota == null)
        {
            Debug.LogWarning(
                "No se encontró PanelDerrota.");
        }
    }

    // =====================================================
    // BUSCAR OBJETOS DESACTIVADOS
    // =====================================================

    private GameObject BuscarObjetoInclusoDesactivado(
        string nombre)
    {
        Transform[] objetos =
            Resources.FindObjectsOfTypeAll<Transform>();

        foreach (Transform objeto in objetos)
        {
            if (objeto.name == nombre &&
                objeto.gameObject.scene == gameObject.scene)
            {
                return objeto.gameObject;
            }
        }

        return null;
    }

    // =====================================================
    // BUSCAR PROGRESO MAPA
    // =====================================================

    private void BuscarProgresoMapa()
    {
        if (progresoMapa == null)
        {
            progresoMapa =
                FindFirstObjectByType<ProgresoMapa>();
        }
    }

    // =====================================================
    // OBTENER MONEDAS REALES
    // =====================================================

    private int ObtenerMonedasTotales()
    {
        if (ContadorMonedas.instancia != null &&
            ContadorMonedas.instancia.gameObject.scene == gameObject.scene)
        {
            return ContadorMonedas.instancia.TotalMonedas;
        }

        return totalCoins;
    }

    // =====================================================
    // MONEDAS
    // =====================================================

    public void AddCoins(int amount)
    {
        if (!IntentoActivo || jugadorMuerto || nivelCompletado || secuenciaDerrotaIniciada)
            return;

        totalCoins += amount;

        UpdateCoinsUI();
    }

    // =====================================================
    // FRAGMENTOS
    // =====================================================

    public void AddFragment()
    {
        if (!IntentoActivo || jugadorMuerto || nivelCompletado || secuenciaDerrotaIniciada)
            return;

        RegistrarFragmentosMapa(currentFragments + 1);
    }

    public void RegistrarFragmentosMapa(int cantidad)
    {
        if (!IntentoActivo || jugadorMuerto || nivelCompletado || secuenciaDerrotaIniciada)
            return;

        currentFragments = Mathf.Clamp(
            cantidad,
            0,
            Mathf.Max(0, totalFragments));

        BuscarProgresoMapa();

        if (progresoMapa != null &&
            progresoMapa.ObtenerFragmentos() !=
            currentFragments)
        {
            progresoMapa.EstablecerFragmentos(
                currentFragments);
        }

        UpdateFragmentsUI();

        Debug.Log(
            $"Fragmentos recogidos: " +
            $"{currentFragments}/{totalFragments}");

        // La isla NO termina al recoger fragmentos.
        // Termina al llegar a la cueva.
    }

    // =====================================================
    // COMPLETAR NIVEL
    // =====================================================

    public void LevelComplete()
    {
        if (!IntentoActivo || jugadorMuerto || nivelCompletado || secuenciaDerrotaIniciada)
            return;

        BuscarPaneles();
        BuscarProgresoMapa();

        if (progresoMapa != null)
        {
            currentFragments = Mathf.Clamp(
                progresoMapa.ObtenerFragmentos(),
                0,
                Mathf.Max(0, totalFragments));
        }

        currentFragments = Mathf.Clamp(
            currentFragments,
            0,
            Mathf.Max(0, totalFragments));

        nivelCompletado = true;
        string escenaActual = gameObject.scene.name;
        bool esIslaTesoro = escenaActual == "IslaTesoro";
        bool mapaActualCompleto = currentFragments == ProgresoIslas.FragmentosPorIsla;
        OMalley.Monitoring.RuntimeMonitor.Record("level_finished", "escena=" + escenaActual + "; objetivo_completo=" + mapaActualCompleto, "LevelManager");
        // Los ocho fragmentos anteriores y los cuatro actuales deben estar presentes
        // antes de registrar el final. Repetir Tesoro tambien exige recoger sus 4/4.
        bool puedeTerminarCampana = esIslaTesoro && mapaActualCompleto &&
            ProgresoIslas.EstaDesbloqueada(escenaActual);

        if (!esIslaTesoro || puedeTerminarCampana)
        {
            ProgresoIslas.RegistrarCompletada(escenaActual, currentFragments);
            if (mapaActualCompleto) OMalley.Monitoring.RuntimeMonitor.Record("mission_completed", "escena=" + escenaActual + "; fragmentos=" + currentFragments, "LevelManager");
        }

        // Llegar al final cierra el intento incluso si faltan fragmentos.
        // El progreso de las islas conserva sus requisitos originales.
        TerminarIntento(mapaActualCompleto
            ? ResultadoIntento.IslaCompletada : ResultadoIntento.ObjetivoIncompleto);

        UpdateFragmentsUI();

        if (puedeTerminarCampana && ProgresoIslas.FragmentosGuardados == 12)
        {
            // RegistrarCompletada ya ejecuta PlayerPrefs.Save antes de cambiar escena.
            if (panelNivelCompletado != null) panelNivelCompletado.SetActive(false);
            const string final = "CinematicaFinal";
            if (!Application.CanStreamedLevelBeLoaded(final))
            {
                Debug.LogError("Escena no habilitada en Build Settings: " + final, this);
                return;
            }
            Time.timeScale = 1f;
            OMalley.Monitoring.RuntimeMonitor.LoadScene(final, LoadSceneMode.Single);
            return;
        }

        if (esIslaTesoro && mapaActualCompleto)
            Debug.LogWarning("No se puede activar el final: faltan islas anteriores completadas. No se registra Tesoro.", this);

        int monedasFinales =
            ObtenerMonedasTotales();

        Debug.Log(
            $"ISLA COMPLETADA: " +
            $"{currentFragments}/{totalFragments} " +
            $"| Monedas: {monedasFinales}");

        if (panelNivelCompletado != null)
        {
            ResultadoIslaUI resultadoUI =
                panelNivelCompletado
                .GetComponentInChildren<ResultadoIslaUI>(
                    true);

            if (resultadoUI != null)
            {
                resultadoUI.MostrarResultado(
                    currentFragments,
                    monedasFinales);
            }
            else
            {
                Debug.LogError(
                    "No se encontró ResultadoIslaUI " +
                    "en PanelCompletado.");
            }

            panelNivelCompletado.SetActive(true);

            panelNivelCompletado.transform
                .SetAsLastSibling();
        }
        else
        {
            Debug.LogError(
                "No se encontró PanelCompletado. " +
                "Asigna el panel en el Inspector.");
        }

        if (pausarAlCompletar)
        {
            Time.timeScale = 0f;
        }
    }

    // =====================================================
    // COMPLETAR POR CUEVA
    // =====================================================

    public void CompletarNivelPorCueva()
    {
        Debug.Log(
            "Cueva alcanzada. Completando nivel...");

        LevelComplete();
    }

    // =====================================================
    // REGISTRAR CAUSA DE MUERTE
    // =====================================================

    public void RegistrarCausaMuerte(
        ImagenDerrotaUI.TipoMuerte tipo)
    {
        if (jugadorMuerto || nivelCompletado || secuenciaDerrotaIniciada)
            return;

        causaMuerte = tipo;
        causaMuerteRegistrada = true;

        Debug.Log(
            "Causa de muerte registrada: " +
            causaMuerte);
    }

    public void LimpiarCausaMuerte()
    {
        if (!jugadorMuerto && !nivelCompletado && !secuenciaDerrotaIniciada)
            causaMuerteRegistrada = false;
    }

    public void IniciarSecuenciaDerrota()
    {
        if (!IntentoActivo || jugadorMuerto || nivelCompletado || secuenciaDerrotaIniciada)
            return;
        monedasAlMorir = ObtenerMonedasTotales();
        secuenciaDerrotaIniciada = true;
        TerminarIntento(ResultadoIntento.Muerte);
    }

    // =====================================================
    // DERROTA
    // =====================================================

    public void PlayerDied()
    {
        if (ResultadoActual == ResultadoIntento.AbandonoVoluntario || nivelCompletado || jugadorMuerto)
            return;

        IniciarSecuenciaDerrota();
        jugadorMuerto = true;

        BuscarPaneles();

        if (panelDerrota != null)
        {
            ImagenDerrotaUI imagenUI =
                panelDerrota
                .GetComponent<ImagenDerrotaUI>();

            if (imagenUI == null)
            {
                imagenUI =
                    panelDerrota
                    .GetComponentInChildren<ImagenDerrotaUI>(
                        true);
            }

            if (imagenUI != null)
            {
                imagenUI.MostrarDerrota(
                    causaMuerteRegistrada ? (ImagenDerrotaUI.TipoMuerte?)causaMuerte : null,
                    monedasAlMorir);

                Debug.Log(
                    "Imagen de derrota seleccionada: " +
                    causaMuerte);
            }
            else
            {
                Debug.LogWarning(
                    "No se encontró ImagenDerrotaUI " +
                    "en PanelDerrota.");
            }

            panelDerrota.SetActive(true);

            panelDerrota.transform.SetAsLastSibling();

            Debug.Log(
                "Panel de derrota activado.");
        }
        else
        {
            Debug.LogError(
                "No se encontró PanelDerrota.");
        }
    }

    // =====================================================
    // ESCUDO
    // =====================================================

    public void UpdateShield(bool active)
    {
        if (shieldIcon != null)
        {
            shieldIcon.enabled = active;
        }
    }

    // =====================================================
    // VIDAS
    // =====================================================

    public void UpdateLives(int lives)
    {
        if (lifeIcons == null)
            return;

        for (int i = 0; i < lifeIcons.Length; i++)
        {
            if (lifeIcons[i] != null)
            {
                lifeIcons[i].SetActive(i < lives);
            }
        }
    }

    // =====================================================
    // GOLD RUSH
    // =====================================================

    public void ActivateGoldRush(float duration)
    {
        if (goldRushRoutine != null)
        {
            StopCoroutine(goldRushRoutine);
        }

        goldRushRoutine =
            StartCoroutine(
                GoldRushCoroutine(duration));
    }

    private IEnumerator GoldRushCoroutine(float duration)
    {
        IsGoldRushActive = true;

        yield return new WaitForSeconds(duration);

        IsGoldRushActive = false;
        goldRushRoutine = null;
    }

    // =====================================================
    // ACTUALIZAR MONEDAS
    // =====================================================

    private void UpdateCoinsUI()
    {
        if (coinsText != null)
        {
            coinsText.text =
                totalCoins.ToString();
        }
    }

    // =====================================================
    // ACTUALIZAR FRAGMENTOS
    // =====================================================

    private void UpdateFragmentsUI()
    {
        if (fragmentsText != null)
        {
            fragmentsText.text =
                $"{currentFragments}/{totalFragments}";
        }
    }

    // =====================================================
    // ACTUALIZAR TODA LA UI
    // =====================================================

    private void ActualizarUI()
    {
        UpdateCoinsUI();
        UpdateFragmentsUI();
    }

    // =====================================================
    // REINTENTAR NIVEL
    // =====================================================

    public void ReintentarNivel()
    {
        AbandonarIntento(); // Si ya hubo resultado, no cambia ni vuelve a acreditar nada.
        Time.timeScale = 1f;

        OMalley.Monitoring.RuntimeMonitor.LoadScene(
            gameObject.scene.path, LoadSceneMode.Single);
    }

    // =====================================================
    // SIGUIENTE ISLA
    // =====================================================

    public void SiguienteNivel()
    {
        if (!nivelCompletado || currentFragments != ProgresoIslas.FragmentosPorIsla) return;
        // Tesoro termina automaticamente en la cueva, nunca desde este boton.
        if (gameObject.scene.name != "IslaTropical" && gameObject.scene.name != "IslaPirata") return;
        string destino = ProgresoIslas.SiguienteEscena(gameObject.scene.name);
        if (!ProgresoIslas.EstaDesbloqueada(destino)) return;
        if (!Application.CanStreamedLevelBeLoaded(destino))
        {
            Debug.LogError("Escena no habilitada en Build Settings: " + destino, this);
            return;
        }
        Time.timeScale = 1f;
        OMalley.Monitoring.RuntimeMonitor.LoadScene(destino, LoadSceneMode.Single);
    }

    // =====================================================
    // MENÚ PRINCIPAL
    // =====================================================

    public void VolverAlMenu()
    {
        AbandonarIntento();
        Time.timeScale = 1f;

        OMalley.Monitoring.RuntimeMonitor.LoadScene("MainMenu");
    }

    // =====================================================
    // LIMPIAR INSTANCIA
    // =====================================================

    private void OnDestroy()
    {
        if (Instance == this)
        {
            AbandonarIntento(); // Incluye cambios de escena externos, sin guardar el intento activo.
            Instance = null;
        }
    }

    private void OnApplicationQuit() => AbandonarIntento();
}
