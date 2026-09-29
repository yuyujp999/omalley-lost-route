using UnityEngine;

public class EscudoPirata : PowerUpBase
{
    protected override void Apply(PlayerController player)
    {
        player.ActivateShield();
    }
}
