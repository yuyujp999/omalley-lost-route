using UnityEngine;

public abstract class PowerUpBase : MonoBehaviour
{
    protected virtual void Reset()
    {
        Collider2D col = GetComponent<Collider2D>();

        if (col != null)
        {
            col.isTrigger = true;
        }
    }

    protected virtual void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player"))
        {
            return;
        }

        PlayerController player =
            other.GetComponent<PlayerController>();

        if (player == null)
        {
            player = other.GetComponentInParent<PlayerController>();
        }

        if (player == null)
        {
            return;
        }

        Apply(player);

        // El objeto del mapa desaparece al recogerse.
        Destroy(gameObject);
    }

    protected abstract void Apply(PlayerController player);
}
