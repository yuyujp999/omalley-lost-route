
using UnityEngine;

public class TrampaMortal : MonoBehaviour
{
    private SistemaVidas sistemaVidas;

    private void Start()
    {
        sistemaVidas = FindFirstObjectByType<SistemaVidas>();

        if (sistemaVidas == null)
        {
            Debug.LogError("No se encontró SistemaVidas en la escena.");
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("¡O'Malley tocó la trampa de fuego!");

            if (sistemaVidas != null)
            {
                sistemaVidas.RecibirDano(
                    sistemaVidas.ObtenerVidas(),
                    ImagenDerrotaUI.TipoMuerte.Estructura
                );
            }
        }
    }
}
