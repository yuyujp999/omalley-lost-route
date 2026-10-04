using UnityEngine;

public class BolsaDeOro : PowerUpBase
{
    [Header("MONEDAS DOBLES")]
    [Tooltip("Tiempo que estarán activas las monedas x2.")]
    public float duracion = 8f;

    protected override void Apply(PlayerController player)
    {
        if (ContadorMonedas.instancia != null)
        {
            ContadorMonedas.instancia.ActivarMonedasDobles(duracion);
        }
    }
}