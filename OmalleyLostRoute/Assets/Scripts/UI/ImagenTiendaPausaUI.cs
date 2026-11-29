using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class ImagenTiendaPausaUI : MonoBehaviour
{
    public Image imagenTienda;
    [Tooltip("Boton del HUD de pausa con carrito dorado; no una ilustracion de tienda.")]
    public Sprite spriteTienda;

    [Header("IMAGENES ALEATORIAS DEL PIRATA EN PAUSA")]
    public Image imagenPausa;
    public Sprite dormir1;
    public Sprite dormir2;

    // PausaUI llama una sola vez por apertura, aunque el panel use CanvasGroup.
    public void ElegirImagen()
    {
        if (imagenPausa != null && dormir1 != null && dormir2 != null)
        {
            imagenPausa.overrideSprite = null;
            imagenPausa.sprite = Random.Range(0, 2) == 0 ? dormir1 : dormir2;
        }
        else
            Debug.LogWarning("Pausa: asigna ImagenPausa y los sprites dormir_1 y dormir_2.", this);

        if (imagenTienda == null || spriteTienda == null)
        {
            Debug.LogWarning("Pausa: asigna Image y el sprite btn_tienda del HUD.", this);
            return;
        }
        Aplicar(imagenTienda);
        var arcade = imagenTienda.GetComponent<BotonAnimadoUI>();
        if (arcade != null && arcade.imagenSuperficie != null)
            Aplicar(arcade.imagenSuperficie);
    }

    private void Aplicar(Image imagen)
    {
        imagen.overrideSprite = null;
        imagen.sprite = spriteTienda;
        imagen.preserveAspect = true;
    }
}
