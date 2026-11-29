using UnityEngine;

// Úsalo en rocas, cofres trampa, cañones, etc. Pon el GameObject en el tag "Hazard".
public class Obstacle : MonoBehaviour
{
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;

        PlayerController player = collision.gameObject.GetComponent<PlayerController>();
        if (player != null) player.TakeDamage(ImagenDerrotaUI.TipoMuerte.Estructura);
    }
}
