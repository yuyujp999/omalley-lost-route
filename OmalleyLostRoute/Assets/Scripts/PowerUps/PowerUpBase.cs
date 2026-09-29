using UnityEngine;

public abstract class PowerUpBase : MonoBehaviour
{
    void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        PlayerController player = other.GetComponent<PlayerController>();
        if (player != null)
        {
            Apply(player);
            Destroy(gameObject);
        }
    }

    protected abstract void Apply(PlayerController player);
}
