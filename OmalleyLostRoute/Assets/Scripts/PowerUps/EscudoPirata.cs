using UnityEngine;

public class EscudoPirata : PowerUpBase
{
    [Header("Escudo Pirata") ]
    [Tooltip("Duración del escudo al recogerlo.")]
    public float duration = 8f;

    protected override void Apply(PlayerController player)
    {
        if (player == null)
        {
            return;
        }

        // La lógica real está en PlayerController.
        // No se crea ni se muestra otro personaje/escudo.
        player.shieldDuration = duration;
        player.ActivateShield();
    }
}
