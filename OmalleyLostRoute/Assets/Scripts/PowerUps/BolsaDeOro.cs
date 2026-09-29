using UnityEngine;

public class BolsaDeOro : PowerUpBase
{
    public float duration = 8f;

    protected override void Apply(PlayerController player)
    {
        if (LevelManager.Instance != null)
            LevelManager.Instance.ActivateGoldRush(duration);
    }
}
