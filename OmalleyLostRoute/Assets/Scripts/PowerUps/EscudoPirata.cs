using UnityEngine;

public class EscudoPirata : PowerUpBase
{
[Header("ESCUDO PIRATA")]
[Tooltip("Duración del escudo al recogerlo.")]
public float duration = 8f;

[Header("SONIDO")]
public SonidoEscudo sonidoEscudo;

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

    // 1. Activar el escudo.
    player.shieldDuration = duration;
    player.ActivateShield();

    // 2. Reproducir el sonido independiente.
    if (sonidoEscudo != null)
    {
        sonidoEscudo.Reproducir();
    }

    // 3. Mostrar el banner.
    if (bannerEscudo != null)
    {
        bannerEscudo.MostrarBanner();
    }

    // 4. Activar la barra de duración.
    if (barraEscudo != null)
    {
        barraEscudo.Activar(duration);
    }
}

}