using UnityEngine;
using UnityEngine.UI;

public class ProgresoMapa : MonoBehaviour
{
    [Header("Imagen del progreso")]
    public Image imagenMapa;

    [Header("Estados del mapa")]
    public Sprite mapa0;
    public Sprite mapa1;
    public Sprite mapa2;
    public Sprite mapa3;
    public Sprite mapa4;

    private int fragmentos = 0;

    private void Start()
    {
        ActualizarMapa();
    }

    public void AgregarFragmento()
    {
        if (fragmentos < 4)
        {
            fragmentos++;
            ActualizarMapa();
        }
    }

    private void ActualizarMapa()
    {
        switch (fragmentos)
        {
            case 0:
                imagenMapa.sprite = mapa0;
                break;

            case 1:
                imagenMapa.sprite = mapa1;
                break;

            case 2:
                imagenMapa.sprite = mapa2;
                break;

            case 3:
                imagenMapa.sprite = mapa3;
                break;

            case 4:
                imagenMapa.sprite = mapa4;
                break;
        }
    }
}