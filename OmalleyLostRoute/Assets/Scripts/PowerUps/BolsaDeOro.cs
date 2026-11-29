
using UnityEngine;

public class BolsaDeOro : PowerUpBase
{
    [Header("MONEDAS DOBLES")]
    [Tooltip("Tiempo que estarán activas las monedas x2.")]
    public float duracion = 8f;

    [Header("BANNER DE RECOLECCION")]
    public BannerMonedasUI bannerMonedas;

    [Header("BARRA DE TIEMPO")]
    public BarraMonedasDoblesUI barraMonedasDobles;

    [Header("SONIDO DE RECOLECCION")]
    [Tooltip("Objeto que reproduce el sonido de la bolsa.")]
    public SonidoBolsaDinero sonidoBolsa;

    protected override void Apply(PlayerController player)
    {
        // 1. Reproducir el sonido de recolección.
        if (sonidoBolsa == null)
        {
            sonidoBolsa =
                FindFirstObjectByType<SonidoBolsaDinero>();
        }

        if (sonidoBolsa != null)
        {
            sonidoBolsa.ReproducirSonido();
        }
        else
        {
            Debug.LogWarning(
                "BolsaDeOro: no se encontró SonidoBolsaDinero."
            );
        }

        // 2. Activar las monedas dobles.
        if (ContadorMonedas.instancia != null)
        {
            ContadorMonedas.instancia
                .ActivarMonedasDobles(duracion);
        }
        else
        {
            Debug.LogWarning(
                "BolsaDeOro: no se encontró ContadorMonedas.instancia."
            );
        }

        // 3. Preparar y mostrar el banner de recolección.
        if (bannerMonedas != null)
        {
            bannerMonedas.MostrarBanner();
        }
        else
        {
            Debug.LogWarning(
                "BolsaDeOro: asigna BannerMonedasUI en el Inspector."
            );
        }

        // 4. Mostrar la barra de tiempo.
        if (barraMonedasDobles != null)
        {
            barraMonedasDobles.Activar(duracion);
        }
        else
        {
            Debug.LogWarning(
                "BolsaDeOro: asigna BarraMonedasDoblesUI en el Inspector."
            );
        }
    }
}
