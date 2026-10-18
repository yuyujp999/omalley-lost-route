using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

    [Header("PROGRESO DEL NIVEL")]
    public int totalFragments = 4;

    private int currentFragments = 0;
    private int totalCoins = 0;

    private ProgresoMapa progresoMapa;

    [Header("UI")]
    public TextMeshProUGUI coinsText;
    public TextMeshProUGUI fragmentsText;
    public Image shieldIcon;
    public GameObject[] lifeIcons;

    [Header("PANELES")]
    public GameObject panelNivelCompletado;
    public GameObject panelDerrota;

    [Header("CONFIGURACIÓN")]
    public bool pausarAlCompletar = true;

    public bool IsGoldRushActive { get; private set; }

    private bool jugadorMuerto;
    private bool nivelCompletado;
    private Coroutine goldRushRoutine;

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

    private void Start()
    {
        Time.timeScale = 1f;

        jugadorMuerto = false;
        nivelCompletado = false;
        currentFragments = 0;
        totalCoins = 0;

        BuscarPaneles();
        BuscarProgresoMapa();

        if (progresoMapa != null)
            progresoMapa.EstablecerFragmentos(0);

        ActualizarUI();

        if (shieldIcon != null)
            shieldIcon.enabled = false;

        if (panelNivelCompletado != null)
            panelNivelCompletado.SetActive(false);

        if (panelDerrota != null)
            panelDerrota.SetActive(false);
    }

    private void BuscarPaneles()
    {
        if (panelNivelCompletado == null)
            panelNivelCompletado =
                BuscarObjetoInclusoDesactivado("PanelCompletado");

        if (panelDerrota == null)
            panelDerrota =
                BuscarObjetoInclusoDesactivado("PanelDerrota");

        if (panelNivelCompletado == null)
            Debug.LogError("No se encontró PanelCompletado.");

        if (panelDerrota == null)
            Debug.LogWarning("No se encontró PanelDerrota.");
    }

    private GameObject BuscarObjetoInclusoDesactivado(string nombre)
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

    private void BuscarProgresoMapa()
    {
        if (progresoMapa == null)
            progresoMapa = FindFirstObjectByType<ProgresoMapa>();
    }

    // Si existe ContadorMonedas, ese es el total real (incluye el x2).
    private int ObtenerMonedasTotales()
    {
        if (ContadorMonedas.instancia != null)
            return ContadorMonedas.instancia.TotalMonedas;

        return totalCoins;
    }

    // =========================
    // MONEDAS
    // =========================

    public void AddCoins(int amount)
    {
        if (jugadorMuerto || nivelCompletado)
            return;

        totalCoins += amount;
        UpdateCoinsUI();
    }

    // =========================
    // FRAGMENTOS
    // =========================

    public void AddFragment()
    {
        if (jugadorMuerto || nivelCompletado)
            return;

        RegistrarFragmentosMapa(currentFragments + 1);
    }

    public void RegistrarFragmentosMapa(int cantidad)
    {
        if (jugadorMuerto || nivelCompletado)
            return;

        currentFragments = Mathf.Clamp(
            cantidad, 0, Mathf.Max(0, totalFragments));

        BuscarProgresoMapa();

        if (progresoMapa != null &&
            progresoMapa.ObtenerFragmentos() != currentFragments)
        {
            progresoMapa.EstablecerFragmentos(currentFragments);
        }

        UpdateFragmentsUI();

        Debug.Log(
            $"Fragmentos recogidos: {currentFragments}/{totalFragments}");

        // OJO: ya NO se completa la isla aquí.
        // La isla termina al llegar a la cueva (CompletarNivelPorCueva).
    }

    // =========================
    // COMPLETAR NIVEL
    // =========================

    public void LevelComplete()
    {
        if (jugadorMuerto || nivelCompletado)
            return;

        BuscarPaneles();
        BuscarProgresoMapa();

        // Recuperar el total real de fragmentos recogidos.
        if (progresoMapa != null)
        {
            currentFragments = Mathf.Clamp(
                progresoMapa.ObtenerFragmentos(),
                0,
                Mathf.Max(0, totalFragments));
        }

        currentFragments = Mathf.Clamp(
            currentFragments, 0, Mathf.Max(0, totalFragments));

        nivelCompletado = true;

        UpdateFragmentsUI();

        int monedasFinales = ObtenerMonedasTotales();

        Debug.Log(
            $"ISLA COMPLETADA: {currentFragments}/{totalFragments} " +
            $"| Monedas: {monedasFinales}");

        if (panelNivelCompletado != null)
        {
            ResultadoIslaUI resultadoUI =
                panelNivelCompletado
                    .GetComponentInChildren<ResultadoIslaUI>(true);

            if (resultadoUI != null)
            {
                resultadoUI.MostrarResultado(currentFragments, monedasFinales);
            }
            else
            {
                Debug.LogError(
                    "No se encontró ResultadoIslaUI en PanelCompletado.");
            }

            panelNivelCompletado.SetActive(true);
            panelNivelCompletado.transform.SetAsLastSibling();
        }
        else
        {
            Debug.LogError(
                "No se encontró PanelCompletado. Asigna el panel en el Inspector.");
        }

        if (pausarAlCompletar)
            Time.timeScale = 0f;
    }

    public void CompletarNivelPorCueva()
    {
        Debug.Log("Cueva alcanzada. Completando nivel...");
        LevelComplete();
    }

    // =========================
    // DERROTA
    // =========================

    public void PlayerDied()
    {
        if (nivelCompletado || jugadorMuerto)
            return;

        jugadorMuerto = true;

        BuscarPaneles();

        if (panelDerrota != null)
        {
            panelDerrota.SetActive(true);
            panelDerrota.transform.SetAsLastSibling();

            Debug.Log("Panel de derrota activado.");
        }
        else
        {
            Debug.LogError("No se encontró PanelDerrota.");
        }
    }

    // =========================
    // ESCUDO
    // =========================

    public void UpdateShield(bool active)
    {
        if (shieldIcon != null)
            shieldIcon.enabled = active;
    }

    // =========================
    // VIDAS
    // =========================

    public void UpdateLives(int lives)
    {
        if (lifeIcons == null)
            return;

        for (int i = 0; i < lifeIcons.Length; i++)
        {
            if (lifeIcons[i] != null)
                lifeIcons[i].SetActive(i < lives);
        }
    }

    // =========================
    // GOLD RUSH
    // =========================

    public void ActivateGoldRush(float duration)
    {
        if (goldRushRoutine != null)
            StopCoroutine(goldRushRoutine);

        goldRushRoutine = StartCoroutine(GoldRushCoroutine(duration));
    }

    private IEnumerator GoldRushCoroutine(float duration)
    {
        IsGoldRushActive = true;

        yield return new WaitForSeconds(duration);

        IsGoldRushActive = false;
        goldRushRoutine = null;
    }

    // =========================
    // ACTUALIZAR UI
    // =========================

    private void UpdateCoinsUI()
    {
        if (coinsText != null)
            coinsText.text = totalCoins.ToString();
    }

    private void UpdateFragmentsUI()
    {
        if (fragmentsText != null)
            fragmentsText.text = $"{currentFragments}/{totalFragments}";
    }

    private void ActualizarUI()
    {
        UpdateCoinsUI();
        UpdateFragmentsUI();
    }

    // =========================
    // REINTENTAR
    // =========================

    public void ReintentarNivel()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex);
    }

    // =========================
    // SIGUIENTE ISLA
    // =========================

    public void SiguienteNivel()
    {
        Time.timeScale = 1f;

        int siguienteEscena =
            SceneManager.GetActiveScene().buildIndex + 1;

        if (siguienteEscena <
            SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(siguienteEscena);
        }
        else
        {
            Debug.LogWarning(
                "No existe una siguiente isla en Build Settings.");
        }
    }

    // =========================
    // MENÚ PRINCIPAL
    // =========================

    public void VolverAlMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}