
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

    protected override void Apply(PlayerController player)
    {
        // 1. Activar las monedas dobles.
        if (ContadorMonedas.instancia != null)
        {
            ContadorMonedas.instancia.ActivarMonedasDobles(duracion);
        }
        else
        {
            Debug.LogWarning(
                "BolsaDeOro: no se encontro ContadorMonedas.instancia."
            );
        }

        // 2. Preparar y mostrar el banner de recoleccion.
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

        // 3. Mostrar la barra en la misma recogida.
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
