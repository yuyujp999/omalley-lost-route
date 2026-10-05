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

    private bool jugadorMuerto = false;
    private bool nivelCompletado = false;

    private Coroutine goldRushRoutine;


    // =========================================================
    // AWAKE
    // =========================================================

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        // Busca automáticamente los paneles aunque estén desactivados
        BuscarPaneles();
    }


    // =========================================================
    // START
    // =========================================================

    private void Start()
    {
        Time.timeScale = 1f;

        jugadorMuerto = false;
        nivelCompletado = false;

        BuscarPaneles();

        ActualizarUI();

        if (shieldIcon != null)
            shieldIcon.enabled = false;

        // Nos aseguramos de que los paneles comiencen ocultos
        if (panelNivelCompletado != null)
            panelNivelCompletado.SetActive(false);

        if (panelDerrota != null)
            panelDerrota.SetActive(false);
    }


    // =========================================================
    // BUSCAR PANELES AUTOMÁTICAMENTE
    // =========================================================

    private void BuscarPaneles()
    {
        if (panelNivelCompletado == null)
        {
            panelNivelCompletado = BuscarObjetoInclusoDesactivado("PanelCompletado");
        }

        if (panelDerrota == null)
        {
            panelDerrota = BuscarObjetoInclusoDesactivado("PanelDerrota");
        }

        if (panelNivelCompletado != null)
        {
            Debug.Log("✅ LevelManager encontró PanelCompletado.");
        }
        else
        {
            Debug.LogError("❌ NO SE ENCONTRÓ PanelCompletado.");
        }

        if (panelDerrota != null)
        {
            Debug.Log("✅ LevelManager encontró PanelDerrota.");
        }
    }


    private GameObject BuscarObjetoInclusoDesactivado(string nombre)
    {
        Transform[] todos = Resources.FindObjectsOfTypeAll<Transform>();

        foreach (Transform t in todos)
        {
            if (t.name == nombre)
            {
                // Solo objetos de la escena actual
                if (t.gameObject.scene == gameObject.scene)
                {
                    return t.gameObject;
                }
            }
        }

        return null;
    }


    // =========================================================
    // MONEDAS
    // =========================================================

    public void AddCoins(int amount)
    {
        if (jugadorMuerto || nivelCompletado)
            return;

        totalCoins += amount;

        UpdateCoinsUI();
    }


    // =========================================================
    // FRAGMENTOS
    // =========================================================

    public void AddFragment()
    {
        if (jugadorMuerto || nivelCompletado)
            return;

        currentFragments++;

        if (currentFragments > totalFragments)
            currentFragments = totalFragments;

        UpdateFragmentsUI();

        Debug.Log(
            "🧩 Fragmento conseguido: " +
            currentFragments +
            "/" +
            totalFragments
        );

        if (currentFragments >= totalFragments)
        {
            LevelComplete();
        }
    }


    // =========================================================
    // COMPLETAR NIVEL
    // =========================================================

    public void LevelComplete()
    {
        if (jugadorMuerto)
            return;

        if (nivelCompletado)
            return;

        nivelCompletado = true;

        Debug.Log("🏆 ¡NIVEL COMPLETADO!");


        // Buscar nuevamente por seguridad
        BuscarPaneles();


        // -----------------------------------------------------
        // ACTIVAR PANEL
        // -----------------------------------------------------

        if (panelNivelCompletado != null)
        {
            Debug.Log("🟢 ACTIVANDO PanelCompletado...");

            panelNivelCompletado.SetActive(true);

            // Lo ponemos al frente del Canvas
            panelNivelCompletado.transform.SetAsLastSibling();

            Debug.Log(
                "🟢 PanelCompletado activo = " +
                panelNivelCompletado.activeSelf
            );
        }
        else
        {
            Debug.LogError(
                "❌ ERROR: panelNivelCompletado es NULL."
            );
        }


        // -----------------------------------------------------
        // PAUSAR JUEGO
        // -----------------------------------------------------

        if (pausarAlCompletar)
        {
            Time.timeScale = 0f;
        }
    }


    // =========================================================
    // MÉTODO COMPATIBLE CON FinalCueva
    // =========================================================

    public void CompletarNivelPorCueva()
    {
        Debug.Log("🚪 Cueva alcanzada. Completando nivel...");

        LevelComplete();
    }


    // =========================================================
    // DERROTA
    // =========================================================

    public void PlayerDied()
    {
        if (nivelCompletado)
            return;

        jugadorMuerto = true;

        BuscarPaneles();

        if (panelDerrota != null)
        {
            panelDerrota.SetActive(true);
            panelDerrota.transform.SetAsLastSibling();

            Debug.Log("💀 Panel de derrota activado.");
        }
        else
        {
            Debug.LogError("❌ No se encontró PanelDerrota.");
        }
    }


    // =========================================================
    // ESCUDO
    // =========================================================

    public void UpdateShield(bool active)
    {
        if (shieldIcon != null)
        {
            shieldIcon.enabled = active;
        }
    }


    // =========================================================
    // VIDAS
    // =========================================================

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


    // =========================================================
    // GOLD RUSH
    // =========================================================

    public void ActivateGoldRush(float duration)
    {
        if (goldRushRoutine != null)
        {
            StopCoroutine(goldRushRoutine);
        }

        goldRushRoutine = StartCoroutine(GoldRushCoroutine(duration));
    }


    private System.Collections.IEnumerator GoldRushCoroutine(float duration)
    {
        IsGoldRushActive = true;

        yield return new WaitForSeconds(duration);

        IsGoldRushActive = false;

        goldRushRoutine = null;
    }


    // =========================================================
    // UI MONEDAS
    // =========================================================

    private void UpdateCoinsUI()
    {
        if (coinsText != null)
        {
            coinsText.text = totalCoins.ToString();
        }
    }


    // =========================================================
    // UI FRAGMENTOS
    // =========================================================

    private void UpdateFragmentsUI()
    {
        if (fragmentsText != null)
        {
            fragmentsText.text =
                currentFragments + "/" + totalFragments;
        }
    }


    // =========================================================
    // ACTUALIZAR TODA LA UI
    // =========================================================

    private void ActualizarUI()
    {
        UpdateCoinsUI();
        UpdateFragmentsUI();
    }


    // =========================================================
    // REINTENTAR NIVEL
    // =========================================================

    public void ReintentarNivel()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }


    // =========================================================
    // SIGUIENTE ISLA
    // =========================================================

    public void SiguienteNivel()
    {
        Time.timeScale = 1f;

        int escenaActual =
            SceneManager.GetActiveScene().buildIndex;

        int siguienteEscena =
            escenaActual + 1;

        if (siguienteEscena <
            SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(siguienteEscena);
        }
        else
        {
            Debug.LogWarning(
                "⚠️ No existe una siguiente isla en Build Settings."
            );
        }
    }


    // =========================================================
    // MENÚ PRINCIPAL
    // =========================================================

    public void VolverAlMenu()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene("MainMenu");
    }
}