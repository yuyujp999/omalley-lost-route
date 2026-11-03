
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ResultadoIslaUI : MonoBehaviour
{
    [Header("FRAGMENTOS")]
    [SerializeField] private TextMeshProUGUI textoFragmentos;

    [Header("MONEDAS")]
    [SerializeField] private TextMeshProUGUI textoMonedas;

    [Header("IMAGENES ALEATORIAS DE VICTORIA")]
    [SerializeField] private Image imagenVictoria;
    [SerializeField] private Sprite[] imagenesVictoria = new Sprite[3];

    [Header("IMAGENES ALEATORIAS DE TIENDA")]
    [SerializeField] private Image imagenTienda;
    [SerializeField] private Sprite[] imagenesTienda = new Sprite[2];

    [Header("BOTONES")]
    [SerializeField] private GameObject btnSiguienteIsla;
    [SerializeField] private GameObject btnReintentar;
    [SerializeField] private GameObject btnMenuPrincipal;

    public void MostrarResultado(int fragmentosRecogidos, int monedasRecogidas)
    {
        // Evitar valores incorrectos.
        fragmentosRecogidos = Mathf.Clamp(fragmentosRecogidos, 0, 4);
        monedasRecogidas = Mathf.Max(0, monedasRecogidas);

        // Mostrar los fragmentos recogidos.
        if (textoFragmentos != null)
        {
            textoFragmentos.text = fragmentosRecogidos + "/4";
        }
        else
        {
            Debug.LogWarning(
                "ResultadoIslaUI: falta asignar TextoFragmentos."
            );
        }

        // Mostrar las monedas recogidas.
        if (textoMonedas != null)
        {
            textoMonedas.text = monedasRecogidas.ToString();
        }
        else
        {
            Debug.LogWarning(
                "ResultadoIslaUI: falta asignar TextoMonedas."
            );
        }

        // Elegir una imagen aleatoria de victoria.
        AsignarSpriteAleatorio(
            imagenVictoria,
            imagenesVictoria
        );

        // Elegir una imagen aleatoria de tienda.
        AsignarSpriteAleatorio(
            imagenTienda,
            imagenesTienda
        );

        // Comprobar si consiguió todos los fragmentos.
        bool tieneTodosLosFragmentos = fragmentosRecogidos == 4;
        bool esIslaTesoro = gameObject.scene.name == "IslaTesoro";

        // Mostrar SIGUIENTE solamente con 4/4.
        if (btnSiguienteIsla != null)
        {
            btnSiguienteIsla.SetActive(tieneTodosLosFragmentos && !esIslaTesoro);
        }

        // Mostrar REINTENTAR cuando falten fragmentos.
        if (btnReintentar != null)
        {
            // Tesoro solo llega a este panel si no pudo activar el final.
            btnReintentar.SetActive(!tieneTodosLosFragmentos || esIslaTesoro);
        }

        // En el resultado de Tesoro solo se ofrece Reintentar.
        if (btnMenuPrincipal != null)
        {
            btnMenuPrincipal.SetActive(!esIslaTesoro);
        }

        Debug.Log(
            $"ResultadoIslaUI: {fragmentosRecogidos}/4 fragmentos, " +
            $"{monedasRecogidas} monedas."
        );
    }

    private void AsignarSpriteAleatorio(
        Image destino,
        Sprite[] opciones
    )
    {
        if (destino == null ||
            opciones == null ||
            opciones.Length == 0)
        {
            return;
        }

        // Contar solamente los sprites asignados.
        int disponibles = 0;

        foreach (Sprite sprite in opciones)
        {
            if (sprite != null)
            {
                disponibles++;
            }
        }

        if (disponibles == 0)
        {
            return;
        }

        // Elegir una opción aleatoria.
        int elegido = Random.Range(0, disponibles);

        foreach (Sprite sprite in opciones)
        {
            if (sprite == null)
            {
                continue;
            }

            if (elegido == 0)
            {
                destino.sprite = sprite;
                destino.enabled = true;
             destino.preserveAspect = false;
                return;
            }

            elegido--;
        }
    }
}
