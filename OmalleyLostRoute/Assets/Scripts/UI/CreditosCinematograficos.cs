using System.Collections.Generic;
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
    [SerializeField, Min(1)] float titulo = 28;
    [SerializeField, Min(1)] float nombre = 34;
    [SerializeField, Min(1)] float agradecimiento = 30;
    [SerializeField, Min(1)] float mensaje = 23;
    [SerializeField, Min(0)] float margenHorizontal = 36;
    [SerializeField, Min(0)] float espacioTexto = 18;
    [SerializeField, Min(0)] float espacioSeparador = 26;
    [SerializeField, Range(0.1f, 0.9f)] float anchoSeparador = 0.68f;
    [SerializeField] Color cafe = new Color(0.23137f, 0.12941f, 0.08235f, 1);
    [Header("Movimiento")]
    [Tooltip("Velocidad constante de subida, en unidades del Canvas por segundo.")]
    [SerializeField, Min(1)] float velocidad = 60;
    [SerializeField, Min(0)] float margenSalida = 12;
    RectTransform contenido;
    float recorrido;
    Vector2 medida;
    bool listo;
    readonly List<TMP_Text> filasAudio = new List<TMP_Text>();
    ScrollRect lectura;
    // Los reconocimientos públicos no certifican la procedencia de archivos locales.
    // La evidencia y los pendientes se conservan en docs/AUDIO-LICENCIAS.md.
    static readonly string[,] recursos = {
        { "PIXABAY", "Biblioteca de efectos de sonido.", "Licencia de contenido de Pixabay.", "https://pixabay.com/es/sound-effects/", "pixabay.com" },
        { "KENNEY", "Recursos de audio para videojuegos.", "Licencia CC0 1.0.", "https://kenney.nl/", "kenney.nl" },
        { "OPENGAMEART", "Recurso: Cannon Hit · Autor: Thimras.", "Licencia: CC0 1.0.", "https://opengameart.org/content/cannon-hit", "Cannon Hit en OpenGameArt" },
        { "MIXKIT", "Biblioteca de efectos de sonido.", "Mixkit Sound Effects Free License.", "https://mixkit.co/free-sound-effects/", "mixkit.co" },
        { "FREESOUND", "Biblioteca colaborativa de efectos de sonido.", "", "https://freesound.org/", "freesound.org" },
        { "BFXR", "Herramienta para generar efectos de sonido retro.", "", "https://www.bfxr.net/", "bfxr.net" },
        { "JSFXR", "Herramienta para generar efectos de sonido retro.", "", "https://sfxr.me/", "sfxr.me" }
    };

    void OnEnable()
    {
        if (mascara != null) mascara.ForceUpdateRectTransforms();
        if (!listo || mascara != null && medida != mascara.rect.size) Distribuir();
        recorrido = 0;
        DesactivarDesplazamientoManual();
        Mover();
    }

    void OnDisable()
    {
        if (lectura) lectura.enabled = false;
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
        // El encabezado decorativo permanece fijo; no repetirlo en el carrusel.
        Transform encabezadoDuplicado = transform.Find("Encabezado_Creditos");
        if (encabezadoDuplicado) encabezadoDuplicado.gameObject.SetActive(false);
        RectMask2D recorte = mascara.GetComponent<RectMask2D>();
        if (recorte)
        {
            Vector4 margen = recorte.padding;
            margen.w = 49f;
            recorte.padding = margen;
        }
        // Mantener el inicio independiente del ajuste del borde de recorte.
        float y = 72f + espacioTexto;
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
            texto.lineSpacing = 5;
            texto.characterSpacing = i < 6 && i % 2 == 0 ? 1.5f : 0.4f;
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
            if (i == 5) AgregarAudio(ancho, ref y);
        }
        contenido.sizeDelta = new Vector2(ancho, y);
        listo = true;
        DesactivarDesplazamientoManual();
    }

    void DesactivarDesplazamientoManual()
    {
        // Un único propietario de la posición: este carrusel automático.
        if (!mascara) return;
        lectura = mascara.GetComponent<ScrollRect>();
        if (lectura)
        {
            lectura.StopMovement();
            lectura.inertia = false;
            lectura.horizontal = lectura.vertical = false;
            lectura.enabled = false;
        }
        var eventos = mascara.GetComponent<UnityEngine.EventSystems.EventTrigger>();
        if (eventos) eventos.enabled = false;
    }

    void AgregarAudio(float ancho, ref float y)
    {
        filasAudio.Clear();
        AgregarFila("Audio_Titulo", "RECURSOS Y EFECTOS DE SONIDO", titulo, ancho, ref y);
        y += espacioSeparador;
        for (int i = 0; i < recursos.GetLength(0); i++)
        {
            AgregarFila("Audio_" + i + "_Nombre", recursos[i, 0], agradecimiento, ancho, ref y);
            string detalle = recursos[i, 1];
            if (recursos[i, 2].Length > 0) detalle += "\n" + recursos[i, 2];
            AgregarFila("Audio_" + i + "_Detalle", detalle, mensaje, ancho, ref y);
            AgregarFila("Audio_" + i + "_Enlace", "<link=\"" + i + "\"><u>" + recursos[i, 4] + "</u></link>", mensaje, ancho, ref y);
            TMP_Text enlace = filasAudio[filasAudio.Count - 1];
            enlace.raycastTarget = true;
            Button boton = enlace.GetComponent<Button>();
            if (!boton) boton = enlace.gameObject.AddComponent<Button>();
            boton.targetGraphic = enlace;
            boton.onClick.RemoveAllListeners();
            int indice = i;
            boton.onClick.AddListener(() => Application.OpenURL(recursos[indice, 3]));
            y += espacioSeparador;
        }
        AgregarFila("Audio_Agradecimientos", "AGRADECIMIENTOS", titulo, ancho, ref y);
        AgregarFila("Audio_Gracias", "A quienes comparten sus sonidos y herramientas,\ny a quienes nos acompañaron en esta travesía.", mensaje, ancho, ref y);
        y += espacioSeparador * 2;
    }

    void AgregarFila(string id, string valor, float tamano, float ancho, ref float y)
    {
        Transform existente = transform.Find(id);
        TMP_Text fila = existente ? existente.GetComponent<TMP_Text>() : Instantiate(textos[0], transform);
        fila.name = id;
        fila.text = valor;
        fila.fontSize = tamano;
        fila.enableAutoSizing = false;
        fila.fontStyle = FontStyles.Normal;
        fila.color = cafe;
        fila.alignment = TextAlignmentOptions.Top;
        fila.textWrappingMode = TextWrappingModes.Normal;
        fila.overflowMode = TextOverflowModes.Overflow;
        fila.richText = true;
        fila.raycastTarget = false;
        fila.maskable = true;
        fila.margin = Vector4.zero;
        fila.lineSpacing = 5;
        fila.characterSpacing = id.EndsWith("_Detalle") || id.EndsWith("_Enlace") || id == "Audio_Gracias" ? 0.2f : 1.2f;
        float alto = Mathf.Ceil(fila.GetPreferredValues(valor, ancho, Mathf.Infinity).y) + 6;
        Colocar(fila.rectTransform, ancho, alto, y);
        y += alto + espacioTexto;
        filasAudio.Add(fila);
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
        // El último renglón sale por completo antes de recolocar todo bajo la máscara.
        // Se conserva el exceso de distancia para mantener la velocidad entre fotogramas.
        float fin = contenido.rect.height + margenSalida * 2;
        recorrido += velocidad * Time.unscaledDeltaTime;
        if (recorrido >= fin)
            recorrido = Mathf.Repeat(recorrido + mascara.rect.height, fin + mascara.rect.height) - mascara.rect.height;
        Mover();
    }

    void Mover()
    {
        if (listo) contenido.anchoredPosition = new Vector2(0, mascara.rect.height - margenSalida + recorrido);
    }
}
