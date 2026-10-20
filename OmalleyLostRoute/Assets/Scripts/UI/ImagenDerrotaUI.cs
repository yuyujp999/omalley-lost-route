
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ImagenDerrotaUI : MonoBehaviour
{
    [Header("IMAGEN PRINCIPAL")]
    public Image imagenMuerte;

    [Header("TIPOS DE DERROTA")]
    public Sprite muerteEstructura;
    public Sprite muertePirata;
    public Sprite muerteSerpiente;
    public Sprite muerteCangrejo;
    public Sprite muerteAgua;

    [Header("RESPALDO PARA CAUSA DESCONOCIDA")]
    [Tooltip("Opcional. Si falta, se oculta solo la imagen de muerte.")]
    public Sprite muerteDesconocida;

    [Header("TIENDA (DOS OPCIONES EQUIPROBABLES)")]
    public Image imagenTienda;
    public Sprite tienda1;
    public Sprite tienda2;

    [Header("MONEDAS DEL INTENTO")]
    public TMP_Text textoMonedas;

    public enum TipoMuerte
    {
        Estructura,
        Pirata,
        Serpiente,
        Cangrejo,
        Agua
    }

    // Se ejecuta una vez desde PlayerDied, nunca desde OnEnable.
    public void MostrarDerrota(TipoMuerte? tipo, int monedas)
    {
        BuscarReferencias();
        if (tipo.HasValue)
            MostrarImagen(tipo.Value);
        else
        {
            Debug.LogWarning("Derrota sin causa conocida: usando respaldo explicito.", this);
            AsignarSpriteMuerte(muerteDesconocida);
        }

        if (imagenTienda != null)
        {
            Sprite tienda = Random.Range(0, 2) == 0 ? tienda1 : tienda2;
            imagenTienda.sprite = tienda;
            imagenTienda.enabled = tienda != null;
            if (tienda1 == null || tienda2 == null)
                Debug.LogWarning("Asigna los dos sprites de tienda en ImagenDerrotaUI.", this);
        }
        else
            Debug.LogWarning("Falta la referencia a ImagenTienda en ImagenDerrotaUI.", this);

        if (textoMonedas != null)
            textoMonedas.text = Mathf.Max(0, monedas).ToString();
        else
            Debug.LogWarning("Falta ContadorMonedas/TextoMonedas en ImagenDerrotaUI.", this);
    }

    private void BuscarReferencias()
    {
        Transform panel = transform;
        while (panel.parent != null && panel.name != "PanelDerrota")
            panel = panel.parent;
        foreach (Image imagen in panel.GetComponentsInChildren<Image>(true))
        {
            if (imagenMuerte == null && imagen.name == "ImagenMuerte")
                imagenMuerte = imagen;
            if (imagenTienda == null && imagen.name == "ImagenTienda")
                imagenTienda = imagen;
        }
        if (textoMonedas == null)
        {
            Transform contador = panel.Find("ContadorMonedas/TextoMonedas");
            if (contador != null)
                textoMonedas = contador.GetComponent<TMP_Text>();
        }
    }

    private void AsignarSpriteMuerte(Sprite sprite)
    {
        if (imagenMuerte == null)
        {
            Debug.LogError("Falta asignar ImagenMuerte.", this);
            return;
        }
        imagenMuerte.sprite = sprite;
        imagenMuerte.enabled = sprite != null;
    }

    public void MostrarImagen(TipoMuerte tipo)
    {
        BuscarReferencias();
        if (imagenMuerte == null)
        {
            Debug.LogError("Falta asignar ImagenMuerte.");
            return;
        }

        switch (tipo)
        {
            case TipoMuerte.Estructura:
                imagenMuerte.sprite = muerteEstructura;
                break;

            case TipoMuerte.Pirata:
                imagenMuerte.sprite = muertePirata;
                break;

            case TipoMuerte.Serpiente:
                imagenMuerte.sprite = muerteSerpiente;
                break;

            case TipoMuerte.Cangrejo:
                imagenMuerte.sprite = muerteCangrejo;
                break;

            case TipoMuerte.Agua:
                imagenMuerte.sprite = muerteAgua;
                break;

            default:
                imagenMuerte.sprite = null;
                break;
        }

        if (imagenMuerte.sprite == null)
        {
            Debug.LogWarning("Falta el sprite de derrota para " + tipo + "; usando respaldo.", this);
            AsignarSpriteMuerte(muerteDesconocida);
        }
        else
            imagenMuerte.enabled = true;
    }
}
