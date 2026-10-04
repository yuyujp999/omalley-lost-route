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
        if (fragmentos < totalFragmentos)
        {
            fragmentos++;

            ActualizarProgreso();

            Debug.Log("Fragmento recogido. Progreso: " +
                      fragmentos + "/" + totalFragmentos);
        }
    }

    private void ActualizarProgreso()
    {
        if (imagenProgreso == null)
            return;

        if (spritesProgreso == null || spritesProgreso.Length == 0)
            return;

        if (fragmentos >= 0 && fragmentos < spritesProgreso.Length)
        {
            imagenProgreso.sprite = spritesProgreso[fragmentos];
        }
    }

    public int ObtenerFragmentos()
    {
        return fragmentos;
    }
}