using UnityEngine;
using System.Collections;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance;

    [Header("Progreso del nivel")]
    public int totalFragments = 4;
    private int currentFragments = 0;
    private int totalCoins = 0;

    [Header("UI (opcional, arrastra los elementos del HUD aquí)")]
    public TMPro.TextMeshProUGUI coinsText;
    public TMPro.TextMeshProUGUI fragmentsText;
    public UnityEngine.UI.Image shieldIcon;
    public GameObject[] lifeIcons;
    public GameObject panelNivelCompletado;
    public GameObject panelDerrota;

    public bool IsGoldRushActive { get; private set; }
    private Coroutine goldRushRoutine;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }
    }

    void Start()
    {
        UpdateCoinsUI();
        UpdateFragmentsUI();
        if (shieldIcon != null) shieldIcon.enabled = false;
    }

    public void AddCoins(int amount)
    {
        totalCoins += amount;
        UpdateCoinsUI();
    }

    public void AddFragment()
    {
        currentFragments++;
        UpdateFragmentsUI();

        if (currentFragments >= totalFragments)
            LevelComplete();
    }

    public void ActivateGoldRush(float duration)
    {
        if (goldRushRoutine != null) StopCoroutine(goldRushRoutine);
        goldRushRoutine = StartCoroutine(GoldRushCoroutine(duration));
    }

    IEnumerator GoldRushCoroutine(float duration)
    {
        IsGoldRushActive = true;
        yield return new WaitForSeconds(duration);
        IsGoldRushActive = false;
    }

    public void UpdateShield(bool active)
    {
        if (shieldIcon != null) shieldIcon.enabled = active;
    }

    public void UpdateLives(int lives)
    {
        if (lifeIcons == null) return;
        for (int i = 0; i < lifeIcons.Length; i++)
        {
            if (lifeIcons[i] != null) lifeIcons[i].SetActive(i < lives);
        }
    }

    public void PlayerDied()
    {
        Time.timeScale = 0f;
        if (panelDerrota != null) panelDerrota.SetActive(true);
    }

    void LevelComplete()
    {
        Time.timeScale = 0f;
        if (panelNivelCompletado != null) panelNivelCompletado.SetActive(true);
    }

    void UpdateCoinsUI()
    {
        if (coinsText != null) coinsText.text = totalCoins.ToString();
    }

    void UpdateFragmentsUI()
    {
        if (fragmentsText != null) fragmentsText.text = currentFragments + "/" + totalFragments;
    }

    // Conecta estos métodos a los botones de los paneles de Pausa/Derrota
    public void ReintentarNivel()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }

    public void VolverAlMenu()
    {
        Time.timeScale = 1f;
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
    }
}
