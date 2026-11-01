using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Distribuye solamente las filas asignadas del sistema actual de créditos.</summary>
[DisallowMultipleComponent]
public sealed class CreditosCinematograficos : MonoBehaviour
{
    [SerializeField] RectTransform mascara;
    [SerializeField] TMP_Text[] textos;
    [SerializeField] Image[] separadores;
    [Header("Tipografía y distribución (unidades del Canvas)")]
    [SerializeField, Min(1)] float titulo = 24;
    [SerializeField, Min(1)] float nombre = 32;
    [SerializeField, Min(1)] float agradecimiento = 28;
    [SerializeField, Min(1)] float mensaje = 21;
    [SerializeField, Min(0)] float margenHorizontal = 36;
    [SerializeField, Min(0)] float espacioTexto = 14;
    [SerializeField, Min(0)] float espacioSeparador = 22;
    [SerializeField, Range(0.1f, 0.9f)] float anchoSeparador = 0.68f;
    [SerializeField] Color cafe = new Color(0.23137f, 0.12941f, 0.08235f, 1);
    [Header("Movimiento")]
    [SerializeField, Min(1)] float velocidad = 50;
    [SerializeField, Min(0)] float margenSalida = 12;
    RectTransform contenido;
    float recorrido;
    Vector2 medida;
    bool listo;

    void OnEnable()
    {
        if (mascara != null) mascara.ForceUpdateRectTransforms();
        if (!listo || mascara != null && medida != mascara.rect.size) Distribuir();
        recorrido = 0;
        Mover();
    }

    [ContextMenu("Actualizar distribución de créditos")]
    public void Distribuir()
    {
        contenido = transform as RectTransform;
        listo = false;
        if (!contenido || !mascara || textos == null || textos.Length != 8 ||
            separadores == null || separadores.Length != 3) return;
        // No buscar ni alterar objetos ajenos, desactivados o del sistema antiguo.
        foreach (var texto in textos)
            if (!texto || !texto.gameObject.activeSelf || texto.transform.parent != transform) return;
        foreach (var imagen in separadores)
            if (!imagen || !imagen.gameObject.activeSelf || imagen.transform.parent != transform || !imagen.sprite) return;
        medida = mascara.rect.size;
        float ancho = Mathf.Max(1, medida.x - margenHorizontal * 2);
        contenido.anchorMin = contenido.anchorMax = new Vector2(0.5f, 0);
        contenido.pivot = new Vector2(0.5f, 1);
        contenido.localScale = Vector3.one;
        float y = 0;
        for (int i = 0; i < textos.Length; i++)
        {
            TMP_Text texto = textos[i];
            texto.fontSize = i == 6 ? agradecimiento : i == 7 ? mensaje : i % 2 == 0 ? titulo : nombre;
            texto.enableAutoSizing = false;
            texto.fontStyle = FontStyles.Normal;
            texto.color = cafe;
            texto.alignment = TextAlignmentOptions.Top;
            texto.textWrappingMode = TextWrappingModes.Normal;
            texto.overflowMode = TextOverflowModes.Overflow;
            texto.raycastTarget = false;
            texto.maskable = true;
            texto.margin = Vector4.zero;
            texto.lineSpacing = 3;
            // El alto preferido incluye las líneas que necesiten ajuste horizontal.
            float alto = Mathf.Ceil(texto.GetPreferredValues(texto.text, ancho, Mathf.Infinity).y) + 4;
            Colocar(texto.rectTransform, ancho, alto, y);
            y += alto;
            if (i == 1 || i == 3 || i == 5)
            {
                Image imagen = separadores[(i - 1) / 2];
                float w = ancho * anchoSeparador;
                float h = w * imagen.sprite.rect.height / imagen.sprite.rect.width;
                y += espacioSeparador;
                imagen.preserveAspect = true;
                imagen.raycastTarget = false;
                imagen.maskable = true;
                Colocar(imagen.rectTransform, w, h, y);
                y += h + espacioSeparador;
            }
            else if (i < textos.Length - 1) y += espacioTexto;
        }
        contenido.sizeDelta = new Vector2(ancho, y);
        listo = true;
    }

    static void Colocar(RectTransform fila, float ancho, float alto, float y)
    {
        fila.anchorMin = fila.anchorMax = new Vector2(0.5f, 1);
        fila.pivot = new Vector2(0.5f, 1);
        fila.localScale = Vector3.one;
        fila.sizeDelta = new Vector2(ancho, alto);
        fila.anchoredPosition = new Vector2(0, -y);
    }

    void Update()
    {
        if (mascara && medida != mascara.rect.size) Distribuir();
        if (!listo) return;
        float ciclo = mascara.rect.height + contenido.rect.height + margenSalida * 2;
        recorrido = Mathf.Repeat(recorrido + velocidad * Time.unscaledDeltaTime, ciclo);
        Mover();
    }

    void Mover()
    {
        if (listo) contenido.anchoredPosition = new Vector2(0, -margenSalida + recorrido);
    }
}
