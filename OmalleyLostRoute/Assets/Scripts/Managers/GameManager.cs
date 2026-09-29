using UnityEngine;
using System;

/// <summary>
/// Manejador general del nivel: monedas recolectadas y fragmentos de mapa
/// obtenidos, según lo definido en el GDD (4 fragmentos por isla, 12 en total).
///
/// Cómo usarlo:
/// 1. Crea un GameObject vacío llamado "GameManager" en la escena.
/// 2. Arrastra este script.
/// 3. Desde las monedas y fragmentos (otros scripts) llama a
///    GameManager.Instance.AddCoins(x) o GameManager.Instance.AddMapFragment().
/// </summary>
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Progreso del nivel actual")]
    public int coins = 0;
    public int mapFragments = 0;
    public int fragmentsNeededPerIsland = 4;

    [Header("Power-ups activos")]
    public bool doubleCoinsActive = false; // Bolsa de Oro
    public float doubleCoinsDuration = 10f;
    private float doubleCoinsTimer = 0f;

    public event Action<int> OnCoinsChanged;
    public event Action<int> OnFragmentsChanged;
    public event Action OnIslandCompleted;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Update()
    {
        if (doubleCoinsActive)
        {
            doubleCoinsTimer -= Time.deltaTime;
            if (doubleCoinsTimer <= 0f)
            {
                doubleCoinsActive = false;
            }
        }
    }

    public void AddCoins(int amount)
    {
        coins += doubleCoinsActive ? amount * 2 : amount;
        OnCoinsChanged?.Invoke(coins);
    }

    public void AddMapFragment()
    {
        mapFragments++;
        OnFragmentsChanged?.Invoke(mapFragments);

        if (mapFragments >= fragmentsNeededPerIsland)
        {
            OnIslandCompleted?.Invoke();
        }
    }

    public void ActivateGoldPouch()
    {
        doubleCoinsActive = true;
        doubleCoinsTimer = doubleCoinsDuration;
    }

    public void ResetIslandProgress()
    {
        mapFragments = 0;
    }
}
