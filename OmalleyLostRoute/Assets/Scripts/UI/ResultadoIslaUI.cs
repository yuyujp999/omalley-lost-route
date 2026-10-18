using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ResultadoIslaUI : MonoBehaviour
{
    [Header("Las cuatro estrellas grises (de la 1 a la 4)")]
    [SerializeField] private Image[] estrellasGrises = new Image[4];

    [Header("Monedas")]
    [SerializeField] private TextMeshProUGUI textoMonedas;

    [Header("Botones")]
    [SerializeField] private GameObject btnSiguienteIsla;
    [SerializeField] private GameObject btnReintentar;
    [SerializeField] private GameObject btnMenuPrincipal;

    public void MostrarResultado(int fragmentosRecogidos, int monedasRecogidas)
    {
        fragmentosRecogidos = Mathf.Clamp(fragmentosRecogidos, 0, 4);
        monedasRecogidas = Mathf.Max(0, monedasRecogidas);

        if (estrellasGrises != null)
        {
            for (int i = 0; i < estrellasGrises.Length; i++)
            {
                if (estrellasGrises[i] == null)
                    continue;

                // Una gris desaparece por cada fragmento recogido,
                // dejando ver la dorada que está debajo.
                bool mostrarGris = i >= fragmentosRecogidos;
                estrellasGrises[i].gameObject.SetActive(mostrarGris);
            }
        }

        if (textoMonedas != null)
            textoMonedas.text = monedasRecogidas.ToString();
        else
            Debug.LogWarning("ResultadoIslaUI: falta asignar Texto Monedas.");

        bool islaCompleta = fragmentosRecogidos >= 4;

        if (btnSiguienteIsla != null)
            btnSiguienteIsla.SetActive(islaCompleta);

        if (btnReintentar != null)
            btnReintentar.SetActive(!islaCompleta);

        if (btnMenuPrincipal != null)
            btnMenuPrincipal.SetActive(true);

        Debug.Log(
            $"ResultadoIslaUI: {fragmentosRecogidos}/4 fragmentos, " +
            $"{monedasRecogidas} monedas.");
    }
}