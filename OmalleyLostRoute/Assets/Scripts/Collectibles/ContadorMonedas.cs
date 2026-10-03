using UnityEngine;
using TMPro;

public class ContadorMonedas : MonoBehaviour
{
    public static ContadorMonedas instancia;

    public TMP_Text textoMonedas;

    private int monedas = 0;

    private void Awake()
    {
        instancia = this;
    }

    private void Start()
    {
        ActualizarTexto();
    }

    // Para recoger una moneda normal
    public void AgregarMoneda()
    {
        monedas++;
        ActualizarTexto();
    }

    // Para recoger la bolsa de oro
    public void AgregarMonedas(int cantidad)
    {
        monedas += cantidad;
        ActualizarTexto();
    }

    private void ActualizarTexto()
    {
        if (textoMonedas != null)
        {
            textoMonedas.text = monedas.ToString("D3");
        }
    }
}