using UnityEngine;

public class EscudoPirata : PowerUpBase
{
    [Header("ESCUDO PIRATA")]
    [Tooltip("Duración del escudo al recogerlo.")]
    public float duration = 8f;

    [Header("BANNER DE RECOLECCIÓN")]
    public BannerMonedasUI bannerEscudo;

    [Header("BARRA DE DURACIÓN")]
    public BarraEscudoUI barraEscudo;

    protected override void Apply(PlayerController player)
    {
        if (player == null)
        {
            Debug.LogWarning(
                "EscudoPirata: no se encontró el jugador."
            );
            return;
        }

        // 1. Activar el escudo del jugador.
        player.shieldDuration = duration;
        player.ActivateShield();

        // 2. Mostrar el banner y la barra en el mismo frame.
        if (bannerEscudo != null)
        {
            bannerEscudo.MostrarBanner();
        }
        else
        {
            Debug.LogWarning(
                "EscudoPirata: falta asignar BannerEscudo."
            );
        }

        if (barraEscudo != null)
        {
            barraEscudo.Activar(duration);
        }
        else
        {
            Debug.LogWarning(
                "EscudoPirata: falta asignar BarraEscudo."
            );
        }
    }
}