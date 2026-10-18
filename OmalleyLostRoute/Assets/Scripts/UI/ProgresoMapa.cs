
using UnityEngine;
using UnityEngine.UI;

public class ProgresoMapa : MonoBehaviour
{
    [Header("Imagen del progreso")]
    public Image imagenProgreso;

    [Header("Sprites del progreso")]
    public Sprite[] spritesProgreso;

    [Header("Cantidad de fragmentos")]
    public int totalFragmentos = 4;

    private int fragmentos = 0;

    private void Start()
    {
        ActualizarProgreso();
    }

    public void AgregarFragmento()
    {
        if (fragmentos >= totalFragmentos)
            return;

        EstablecerFragmentos(fragmentos + 1);
    }

    public void EstablecerFragmentos(int cantidad)
    {
        fragmentos = Mathf.Clamp(cantidad, 0, totalFragmentos);
        ActualizarProgreso();

        Debug.Log(
            $"ProgresoMapa: {fragmentos}/{totalFragmentos}"
        );
    }

    private void ActualizarProgreso()
    {
        if (imagenProgreso == null)
            return;

        if (spritesProgreso == null || spritesProgreso.Length == 0)
            return;

        int indice = Mathf.Clamp(
            fragmentos, 0, spritesProgreso.Length - 1
        );

        if (spritesProgreso[indice] != null)
            imagenProgreso.sprite = spritesProgreso[indice];
    }

    public int ObtenerFragmentos()
    {
        return fragmentos;
    }
}
