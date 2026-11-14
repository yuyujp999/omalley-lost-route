using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>Construye solo la UI nueva, con recursos referenciados desde MainMenu.</summary>
public class SelectorIslasUI : MonoBehaviour
{
    private readonly Button[] botonesIslas = new Button[3];
    private readonly TMP_Text[] etiquetasIslas = new TMP_Text[3];
    private readonly GameObject[] islasBloqueadas = new GameObject[3];
    private readonly Image[] indicadores = new Image[3];
    private static readonly string[] objetosIslas = { "Isla_Tropical", "Isla_Pirata", "Isla_Tesoro" };
    [SerializeField] private Sprite estadoCompletada;
    [SerializeField] private Sprite estadoNoCompletada;
    private static readonly string[] nombresIslas = { "ISLA TROPICAL", "ISLA PIRATA", "ISLA TESORO" };
    private bool configurado;
    private GameObject panel;
    private GameObject menu;
    private AjustesAudioUI fondoCompartido;
    private Button acceso;
    private Button primeraIsla;
    private Button botonRegreso;
    private TMP_FontAsset fuente;
    private Sprite normal;
    private Sprite seleccionado;
#if UNITY_ANDROID
    private Image pergaminoAndroid;
    private RectTransform composicionAndroid;
    private float anchoVisibleReferencia;
#endif

    private void OnEnable()
    {
        ActualizarVisibilidad();
    }

    private void ActualizarVisibilidad()
    {
        // El acceso al selector es permanente; el progreso limita cada isla, no el panel.
        if (acceso == null) return;
        acceso.interactable = true;
        acceso.gameObject.SetActive(true);
    }

    public void Configurar(GameObject menuPrincipal, RectTransform creditos,
        Sprite naranja, Sprite verde, Sprite pergamino, TMP_FontAsset font)
    {
        // Awake puede encontrar un componente ya conectado en el Inspector.
        if (configurado) return;
        configurado = true;
        menu = menuPrincipal;
        fuente = font;
        normal = naranja;
        seleccionado = verde;
        // Reutilizar el boton colocado en el editor y respetar su RectTransform.
        Transform existente = creditos.parent.Find("BtnIslas");
        if (existente != null)
        {
            acceso = existente.GetComponent<Button>();
            BotonArcadeMenuUI efecto = existente.GetComponent<BotonArcadeMenuUI>();
            // El controlador conserva el evento original al habilitarse.
            // Registrar alli evita perder la accion al volver del selector.
            if (efecto != null) efecto.EventosClick.AddListener(Abrir);
            else acceso.onClick.AddListener(Abrir);
        }
        else
        {
            acceso = CrearBoton("BtnIslas", creditos.parent, "", Abrir);
            RectTransform rect = (RectTransform)acceso.transform;
            rect.anchorMin = creditos.anchorMin;
            rect.anchorMax = creditos.anchorMax;
            rect.pivot = creditos.pivot;
            rect.sizeDelta = creditos.sizeDelta;
            // Mismos anchors que Creditos: conservar la alineacion al escalar el Canvas.
            const float separacion = 12f;
            rect.anchoredPosition = creditos.anchoredPosition -
                new Vector2(creditos.rect.width * creditos.localScale.x + separacion, 0f);
            rect.localScale = creditos.localScale;
        }
        ActualizarVisibilidad();

        PrepararPanelEdicion(menuPrincipal, naranja, verde, pergamino, font);
        // El estado guardado para editar nunca determina la visibilidad al iniciar.
        panel.SetActive(false);
        ConfigurarFondoVideo(GetComponent<MainMenuManager>().ajustesPanel);
        Transform papel = panel.transform.Find("Pergamino");
        for (int i = 0; i < nombresIslas.Length; i++)
        {
            string destino = ProgresoIslas.Escenas[i];
            Transform isla = papel.Find(objetosIslas[i]) ?? papel.Find(nombresIslas[i]);
            botonesIslas[i] = isla.GetComponent<Button>();
            Transform bloqueada = papel.Find(objetosIslas[i] + "_Bloq");
            islasBloqueadas[i] = bloqueada != null ? bloqueada.gameObject : null;
            Transform indicador = papel.Find("Estado_" + objetosIslas[i]);
            indicadores[i] = indicador != null ? indicador.GetComponent<Image>() : null;
            Transform etiqueta = papel.Find(nombresIslas[i] + " (Etiqueta)");
            etiquetasIslas[i] = etiqueta != null ? etiqueta.GetComponent<TMP_Text>() : null;
            // Registrar en el evento conservado por el arcade, no en su puente temporal.
            BotonArcadeMenuUI efectoIsla = isla.GetComponent<BotonArcadeMenuUI>();
            var eventosIsla = efectoIsla != null ? efectoIsla.EventosClick : botonesIslas[i].onClick;
            eventosIsla.AddListener(() => Elegir(destino));
        }
        primeraIsla = botonesIslas[0];
        Transform regreso = panel.transform.Find("BotonRegresar") ?? papel.Find("BotonRegresar") ?? papel.Find("Cerrar");
        botonRegreso = regreso.GetComponent<Button>();
        BotonArcadeMenuUI efectoRegreso = regreso.GetComponent<BotonArcadeMenuUI>();
        var eventosRegreso = efectoRegreso != null ? efectoRegreso.EventosClick : botonRegreso.onClick;
        // MainMenu ya guarda Cerrar en este boton; el fallback generado aun necesita conexion.
        if (eventosRegreso.GetPersistentEventCount() == 0) eventosRegreso.AddListener(Cerrar);
        ActualizarEstadoIslas();
#if UNITY_ANDROID
        PrepararComposicionAndroid((RectTransform)papel);
#endif
    }

#if UNITY_ANDROID
    private void PrepararComposicionAndroid(RectTransform papel)
    {
        pergaminoAndroid = papel.GetComponent<Image>();
        if (pergaminoAndroid == null || !pergaminoAndroid.preserveAspect ||
            pergaminoAndroid.sprite == null) return;

        // El Canvas de MainMenu tiene referencia 1080x1920; el diseno de
        // escritorio es su orientacion horizontal (1920x1080).
        CanvasScaler scaler = papel.GetComponentInParent<CanvasScaler>();
        if (scaler == null || scaler.uiScaleMode != CanvasScaler.ScaleMode.ScaleWithScreenSize) return;
        Vector2 referencia = scaler.referenceResolution;
        Vector2 panelReferencia = new Vector2(Mathf.Max(referencia.x, referencia.y),
            Mathf.Min(referencia.x, referencia.y));
        Vector2 tamano = Vector2.Scale(papel.anchorMax - papel.anchorMin, panelReferencia) + papel.sizeDelta;
        if (tamano.x <= 0f || tamano.y <= 0f) return;
        float aspecto = pergaminoAndroid.sprite.rect.width / pergaminoAndroid.sprite.rect.height;
        anchoVisibleReferencia = Mathf.Min(tamano.x, tamano.y * aspecto);

        var objeto = new GameObject("ComposicionIslasAndroid", typeof(RectTransform));
        composicionAndroid = (RectTransform)objeto.transform;
        composicionAndroid.SetParent(papel, false);
        composicionAndroid.anchorMin = composicionAndroid.anchorMax = papel.pivot;
        composicionAndroid.pivot = papel.pivot;
        composicionAndroid.sizeDelta = tamano;
        composicionAndroid.anchoredPosition = Vector2.zero;
        // Los enlaces de los botones ya estan conectados. Conservar cada
        // RectTransform serializado, incluidos los estados bloqueados e indicadores.
        for (int i = 0; i < papel.childCount;)
        {
            var hijo = papel.GetChild(i) as RectTransform;
            if (hijo == null || hijo == composicionAndroid) { i++; continue; }
            AdaptacionInterfazAndroid.CambiarPadreConDiseno(hijo, composicionAndroid);
        }
        Canvas.preWillRenderCanvases += AjustarComposicionAndroid;
        AjustarComposicionAndroid();
    }

    private void AjustarComposicionAndroid()
    {
        if (composicionAndroid == null || pergaminoAndroid == null ||
            pergaminoAndroid.sprite == null || anchoVisibleReferencia <= 0f) return;
        Rect area = pergaminoAndroid.GetPixelAdjustedRect();
        if (area.width <= 0f || area.height <= 0f) return;
        float aspecto = pergaminoAndroid.sprite.rect.width / pergaminoAndroid.sprite.rect.height;
        float anchoVisible = Mathf.Min(area.width, area.height * aspecto);
        // Una sola escala para toda la composicion: nunca reajustar cada logo.
        composicionAndroid.localScale = Vector3.one * (anchoVisible / anchoVisibleReferencia);
        // GetPixelAdjustedRect puede desplazar el pivote menos de un pixel.
        composicionAndroid.anchoredPosition = new Vector2(
            area.x + area.width * composicionAndroid.pivot.x,
            area.y + area.height * composicionAndroid.pivot.y);
    }

    private void OnDestroy()
    {
        Canvas.preWillRenderCanvases -= AjustarComposicionAndroid;
    }
#endif

    // Compartir la construccion conserva exactamente los mismos RectTransform y recursos.
    // No consulta progreso, no conecta navegacion ni modifica otros paneles.
    public void PrepararPanelEdicion(GameObject menuPrincipal, Sprite naranja,
        Sprite verde, Sprite pergamino, TMP_FontAsset font)
    {
        menu = menuPrincipal;
        fuente = font;
        normal = naranja;
        seleccionado = verde;
        Transform existente = menu.transform.parent.Find("PanelSeleccionIslas");
        if (existente != null)
        {
            panel = existente.gameObject;
            return;
        }
        panel = new GameObject("PanelSeleccionIslas", typeof(RectTransform), typeof(Image));
        // Construir oculto: ningun hijo debe habilitarse antes de abrir el selector.
        panel.SetActive(false);
        panel.transform.SetParent(menu.transform.parent, false);
        RectTransform fondo = (RectTransform)panel.transform;
        fondo.anchorMin = Vector2.zero;
        fondo.anchorMax = Vector2.one;
        fondo.sizeDelta = Vector2.zero;
        panel.GetComponent<Image>().color = new Color(0.025f, 0.09f, 0.08f, 0.96f);

        var papel = new GameObject("Pergamino", typeof(RectTransform), typeof(Image));
        papel.transform.SetParent(panel.transform, false);
        RectTransform papelRect = (RectTransform)papel.transform;
        papelRect.anchorMin = new Vector2(0.18f, 0.08f);
        papelRect.anchorMax = new Vector2(0.82f, 0.92f);
        papelRect.sizeDelta = Vector2.zero;
        papel.GetComponent<Image>().sprite = pergamino;
        CrearTexto(papel.transform, "ELIGE TU ISLA", new Vector2(0.5f, 0.83f), new Vector2(600, 70), 44);
        for (int i = 0; i < nombresIslas.Length; i++)
        {
            Button boton = CrearBoton(nombresIslas[i], papel.transform, "", null);
            botonesIslas[i] = boton;
            RectTransform isla = (RectTransform)boton.transform;
            isla.anchorMin = isla.anchorMax = new Vector2(0.25f + i * 0.25f, 0.53f);
            isla.sizeDelta = new Vector2(175, 175);
            etiquetasIslas[i] = CrearTexto(papel.transform, nombresIslas[i], new Vector2(0.25f + i * 0.25f, 0.35f), new Vector2(240, 65), 25);
            etiquetasIslas[i].name = nombresIslas[i] + " (Etiqueta)";
            if (i == 0) primeraIsla = boton;
        }
        Button cerrar = CrearBoton("Cerrar", papel.transform, "VOLVER AL MENÚ", null);
        cerrar.image.sprite = null;
        cerrar.transition = Selectable.Transition.ColorTint;
        cerrar.image.color = new Color(0.22f, 0.12f, 0.055f);
        RectTransform volver = (RectTransform)cerrar.transform;
        volver.anchorMin = volver.anchorMax = new Vector2(0.5f, 0.2f);
        volver.sizeDelta = new Vector2(340, 65);
        panel.SetActive(false);
    }

    // Una superficie adicional comparte la textura existente; no crea un reproductor.
    public void ConfigurarFondoVideo(GameObject ajustes)
    {
        if (panel == null || ajustes == null) return;
        Transform origen = ajustes.transform.Find("VideoAjustes");
        if (origen == null) return;
        RawImage imagenOrigen = origen.GetComponent<RawImage>();
        if (imagenOrigen == null || imagenOrigen.texture == null) return;
        fondoCompartido = ajustes.GetComponentInChildren<AjustesAudioUI>(true);
        Transform existente = panel.transform.Find("FondoVideoIslas");
        RawImage imagen;
        if (existente == null)
        {
            var objeto = new GameObject("FondoVideoIslas", typeof(RectTransform), typeof(RawImage));
            objeto.transform.SetParent(panel.transform, false);
            imagen = objeto.GetComponent<RawImage>();
        }
        else imagen = existente.GetComponent<RawImage>();
        if (imagen == null) return;
        RectTransform rect = imagen.rectTransform;
        RectTransform referencia = imagenOrigen.rectTransform;
        rect.anchorMin = referencia.anchorMin;
        rect.anchorMax = referencia.anchorMax;
        rect.pivot = referencia.pivot;
        rect.sizeDelta = referencia.sizeDelta;
        rect.anchoredPosition3D = referencia.anchoredPosition3D;
        rect.localRotation = referencia.localRotation;
        rect.localScale = referencia.localScale;
        imagen.texture = imagenOrigen.texture;
        imagen.uvRect = imagenOrigen.uvRect;
        imagen.color = imagenOrigen.color;
        imagen.material = imagenOrigen.material;
        imagen.raycastTarget = false;
        imagen.transform.SetAsFirstSibling();
        // Conservar el color serializado, pero dejar de dibujar la cubierta estatica.
        Image cubierta = panel.GetComponent<Image>();
        if (cubierta != null) cubierta.enabled = false;
    }

    private void ActualizarEstadoIslas()
    {
        int completadas = ProgresoIslas.Completadas;
        for (int i = 0; i < botonesIslas.Length; i++)
        {
            bool completada = (completadas & (1 << i)) != 0;
            bool disponible = ProgresoIslas.EstaDesbloqueada(ProgresoIslas.Escenas[i]);
            botonesIslas[i].interactable = disponible;
            if (islasBloqueadas[i] != null)
            {
                botonesIslas[i].gameObject.SetActive(disponible);
                islasBloqueadas[i].SetActive(!disponible);
            }
            if (indicadores[i] != null)
                indicadores[i].sprite = completada ? estadoCompletada : estadoNoCompletada;
            if (etiquetasIslas[i] != null) etiquetasIslas[i].text = nombresIslas[i] + "\n" +
                (completada ? "COMPLETADA" : disponible ? "DISPONIBLE" : "BLOQUEADA");
        }
        ConfigurarNavegacionIslas();
    }

    private void ConfigurarNavegacionIslas()
    {
        primeraIsla = null;
        Button anterior = null;
        foreach (Button isla in botonesIslas)
        {
            if (!isla.gameObject.activeSelf || !isla.interactable) continue;
            if (primeraIsla == null) primeraIsla = isla;
            Navigation nav = new Navigation { mode = Navigation.Mode.Explicit,
                selectOnLeft = anterior, selectOnUp = botonRegreso, selectOnDown = botonRegreso };
            isla.navigation = nav;
            if (anterior != null)
            {
                Navigation previa = anterior.navigation;
                previa.selectOnRight = isla;
                anterior.navigation = previa;
            }
            anterior = isla;
        }
        if (botonRegreso != null)
            botonRegreso.navigation = new Navigation { mode = Navigation.Mode.Explicit,
                selectOnDown = primeraIsla, selectOnUp = anterior };
    }

    private Button CrearBoton(string nombre, Transform padre, string texto, UnityAction accion)
    {
        var objeto = new GameObject(nombre, typeof(RectTransform), typeof(Image), typeof(Button));
        objeto.transform.SetParent(padre, false);
        Image imagen = objeto.GetComponent<Image>();
        imagen.sprite = normal;
        imagen.preserveAspect = true;
        Button boton = objeto.GetComponent<Button>();
        boton.targetGraphic = imagen;
        boton.transition = Selectable.Transition.SpriteSwap;
        boton.spriteState = new SpriteState { highlightedSprite = seleccionado,
            selectedSprite = seleccionado, pressedSprite = seleccionado };
        if (accion != null) boton.onClick.AddListener(accion);
        if (!string.IsNullOrEmpty(texto))
        {
            TextMeshProUGUI etiqueta = CrearTexto(objeto.transform, texto, new Vector2(0.5f, 0.5f), new Vector2(320, 60), 28);
            etiqueta.color = new Color(1f, 0.87f, 0.58f);
        }
        return boton;
    }

    private TextMeshProUGUI CrearTexto(Transform padre, string texto, Vector2 ancla, Vector2 tamano, float puntos)
    {
        var objeto = new GameObject(texto, typeof(RectTransform), typeof(TextMeshProUGUI));
        objeto.transform.SetParent(padre, false);
        var etiqueta = objeto.GetComponent<TextMeshProUGUI>();
        etiqueta.font = fuente;
        etiqueta.text = texto;
        etiqueta.fontSize = puntos;
        etiqueta.alignment = TextAlignmentOptions.Center;
        etiqueta.color = new Color(0.22f, 0.12f, 0.055f);
        etiqueta.raycastTarget = false;
        etiqueta.rectTransform.anchorMin = etiqueta.rectTransform.anchorMax = ancla;
        etiqueta.rectTransform.sizeDelta = tamano;
        return etiqueta;
    }

    public void Abrir()
    {
        ActualizarVisibilidad();
        if (panel == null) return;
        ActualizarEstadoIslas();
        if (fondoCompartido != null) fondoCompartido.MostrarFondoCompartido();
        menu.SetActive(false);
        panel.SetActive(true);
        panel.transform.SetAsLastSibling();
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(
            EntradaMando.Conectado ? primeraIsla.gameObject : null);
    }

    public void Cerrar()
    {
        if (fondoCompartido != null) fondoCompartido.OcultarFondoCompartido();
        panel.SetActive(false);
        menu.SetActive(true);
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(
            EntradaMando.Conectado ? acceso.gameObject : null);
    }

    private void Elegir(string escena)
    {
        if (ProgresoIslas.EstaDesbloqueada(escena))
            ControladorCarga.CargarEscena(escena);
    }
}
