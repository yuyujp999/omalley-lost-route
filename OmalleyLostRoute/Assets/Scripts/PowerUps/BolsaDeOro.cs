using UnityEngine;

public class BolsaDeOro : PowerUpBase
{
    [Header("MONEDAS")]
    public int monedasQueDa = 50;

    protected override void Apply(PlayerController player)
    {
        // Agregar las monedas al contador
        if (ContadorMonedas.instancia != null)
        {
            ContadorMonedas.instancia.AgregarMonedas(monedasQueDa);
        }
    }
}