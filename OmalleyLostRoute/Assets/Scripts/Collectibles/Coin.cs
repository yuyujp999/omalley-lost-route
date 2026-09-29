using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Coin : MonoBehaviour
{
    public int value = 1;

    void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        int amount = value;

        // Si la Bolsa de Oro está activa, se duplica el valor
        if (LevelManager.Instance != null && LevelManager.Instance.IsGoldRushActive)
            amount *= 2;

        if (LevelManager.Instance != null)
            LevelManager.Instance.AddCoins(amount);

        Destroy(gameObject);
    }
}
