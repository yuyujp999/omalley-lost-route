using UnityEngine;

public class EnemyBase : MonoBehaviour
{
    [Header("Vida del enemigo")]
    public int vida = 1;

    private bool muerto = false;

    public void RecibirDaño(int daño = 1)
    {
        if (muerto)
        {
            return;
        }

        vida -= daño;

        if (vida <= 0)
        {
            Die();
        }
    }

    public void Die()
    {
        if (muerto)
        {
            return;
        }

        muerto = true;

        Destroy(gameObject);
    }
}