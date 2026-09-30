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

    public void AgregarMoneda()
    {
        monedas++;
        ActualizarTexto();
    }

    private void ActualizarTexto()
    {
        textoMonedas.text = monedas.ToString("D3");
    }
}