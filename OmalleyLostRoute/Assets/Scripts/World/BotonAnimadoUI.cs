using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[DisallowMultipleComponent, RequireComponent(typeof(Button))]
[AddComponentMenu("UI/Boton Arcade Animado")]
public class BotonAnimadoUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler,
    ISelectHandler, IDeselectHandler, IPointerDownHandler, IPointerUpHandler
{
    [Header("SUPERFICIE (vacio = crear capas en Play Mode)")]
    public RectTransform superficieBoton;
    public Image imagenSuperficie;
    [Tooltip("Para imagenes que otro script cambia durante el juego; conserva la ilustracion actual en la superficie arcade.")]
    public bool seguirImagenRaiz;
    [Tooltip("Resalta solamente el contorno exterior redondeado de las ilustraciones de tienda.")]
    public bool bordeExteriorRedondeado;
    [Tooltip("Margen visual hasta el marco dorado; no cambia la imagen ni la zona de clic.")]
    public Vector2 margenBordeExterior = new Vector2(12f, 10f);
    [Header("PRESION FISICA")]
    [Tooltip("Compatibilidad: controla la intensidad del relieve, nunca un desplazamiento.")]
    [Min(0)] public float profundidadClick = 6f;
    [Range(0.08f, 0.12f)] public float duracionPresion = 0.08f;
    [Range(0.08f, 0.2f)] public float duracionRegreso = 0.12f;
    [Range(1f, 12f)] public float anchoBisel = 5f;
    [Tooltip("Sombra negra localizada junto al bisel, solamente al presionar.")]
    [Range(0f, 1f)] public float intensidadSombraInterior = 0.85f;
    [Min(0)] public float esperaClick = 0.1f;
    [Tooltip("Conservado para compatibilidad con escenas anteriores.")]
    public float velocidad = 25f;
    [Header("LUZ ARCADE")]
    public Color colorBrillo = new Color(1f, 0.48f, 0.06f, 1f);
    public Vector2 distanciaContorno = new Vector2(1.5f, -1.5f);
    [Range(0.5f, 4f)] public float anchoBorde = 1.2f;
    [Range(2f, 16f)] public float radioResplandor = 7f;
    [Min(0.1f)] public float segundosPorVuelta = 2.4f;
    [Tooltip("Compatibilidad con escenas anteriores. No se aplica tinte al sprite.")]
    [Range(0, 0.3f)] public float iluminacionHover = 0.14f;
    public Color colorBase = new Color(0.22f, 0.11f, 0.055f, 1f);

    private Button boton;
    private Image imagenRaiz, borde;
    private GameObject capasGeneradas;
    private Material materialBorde, materialRelieve, materialSuperficieOriginal;
    private Color colorOriginal, colorRaiz;
    private Graphic targetOriginal;
    private Selectable.Transition transicionOriginal;
    private Button.ButtonClickedEvent eventosOriginales, puente;
    private Coroutine clickPendiente;
    private bool dentro, seleccionado, pulsado, preparado;
    private int puntero = int.MinValue;
    private float presion, luz, fase, destello;
    private bool propio;
    private readonly List<Transform> etiquetas = new List<Transform>();
    private readonly List<int> ordenEtiquetas = new List<int>();
    private readonly Dictionary<Graphic, bool> raycastsOriginales = new Dictionary<Graphic, bool>();

    // Para sistemas que conectan acciones dinamicas durante Play Mode.
    public Button.ButtonClickedEvent EventosClick => eventosOriginales ?? GetComponent<Button>().onClick;

    private bool Disponible => boton != null && boton.IsActive() && boton.IsInteractable();

    private void Awake()
    {
        boton = GetComponent<Button>();
        imagenRaiz = GetComponent<Image>();
        if (superficieBoton == null)
        {
            if (imagenRaiz == null)
            {
                Debug.LogError("BotonAnimadoUI: asigna Superficie Boton e Imagen Superficie.", this);
                enabled = false;
                return;
            }
            CrearCapas();
        }
        if (imagenSuperficie == null)
            imagenSuperficie = superficieBoton.GetComponent<Image>();
        if (superficieBoton == transform || !superficieBoton.IsChildOf(transform) || imagenSuperficie == null)
        {
            Debug.LogError("La superficie debe ser un hijo con Image, separado de la raiz Button.", this);
            enabled = false;
            return;
        }
        materialSuperficieOriginal = imagenSuperficie.material;
        colorOriginal = imagenSuperficie.color;
        targetOriginal = boton.targetGraphic;
        transicionOriginal = boton.transition;
        if (imagenRaiz != null) colorRaiz = imagenRaiz.color;
        CrearBorde();
        CrearRelieve();
        foreach (Graphic grafico in superficieBoton.GetComponentsInChildren<Graphic>(true))
        {
            raycastsOriginales[grafico] = grafico.raycastTarget;
        }
        preparado = true;
    }

    private Image CopiarImagen(string nombre, Transform padre, Image fuente)
    {
        var go = new GameObject(nombre, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        go.transform.SetParent(padre, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        var img = go.GetComponent<Image>();
        img.sprite = fuente.sprite; img.type = fuente.type;
        img.preserveAspect = fuente.preserveAspect; img.fillCenter = fuente.fillCenter;
        img.fillMethod = fuente.fillMethod; img.fillAmount = fuente.fillAmount;
        img.fillOrigin = fuente.fillOrigin; img.fillClockwise = fuente.fillClockwise;
        img.pixelsPerUnitMultiplier = fuente.pixelsPerUnitMultiplier;
        img.color = fuente.color; img.material = fuente.material;
        img.raycastTarget = false;
        return img;
    }

    private void CrearCapas()
    {
        propio = true;
        capasGeneradas = new GameObject("CapasArcade", typeof(RectTransform), typeof(LayoutElement));
        capasGeneradas.transform.SetParent(transform, false);
        capasGeneradas.transform.SetAsFirstSibling();
        capasGeneradas.GetComponent<LayoutElement>().ignoreLayout = true;
        var rt = (RectTransform)capasGeneradas.transform;
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        // El sprite ya contiene su relieve: no duplicar imagenes oscuras bajo su alpha.
        imagenSuperficie = CopiarImagen("SuperficieBoton", rt, imagenRaiz);
        superficieBoton = imagenSuperficie.rectTransform;
        // Solo etiquetas directas: no se toca la jerarquia de otros controles.
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Transform hijo = transform.GetChild(i);
            if (hijo.GetComponent<TMPro.TMP_Text>() != null || hijo.GetComponent<Text>() != null)
            {
                etiquetas.Insert(0, hijo);
                ordenEtiquetas.Insert(0, i);
                hijo.SetParent(superficieBoton, true);
            }
        }
    }

    private void CrearBorde()
    {
        Shader shader = Resources.Load<Shader>("UIBordeArcade");
        if (shader == null)
        {
            Debug.LogWarning("Falta Resources/UIBordeArcade.shader; la presion seguira funcionando.", this);
            return;
        }
        if (imagenSuperficie.type != Image.Type.Simple)
        {
            Debug.LogWarning("El borde por silueta requiere Image Type Simple. La superficie conserva su tipo actual.", this);
            return;
        }
        borde = CopiarImagen("BrilloBorde", superficieBoton, imagenSuperficie);
        if (bordeExteriorRedondeado)
        {
            borde.preserveAspect = false;
            borde.rectTransform.offsetMin = -margenBordeExterior;
            borde.rectTransform.offsetMax = margenBordeExterior;
        }
        borde.type = Image.Type.Simple; borde.useSpriteMesh = false;
        borde.color = Color.white;
        borde.enabled = false;
        materialBorde = new Material(shader) { name = "BordeArcade (instancia)", hideFlags = HideFlags.DontSave };
        borde.material = materialBorde;
    }

    private void CrearRelieve()
    {
        Shader shader = Resources.Load<Shader>("UIHundimientoArcade");
        if (shader == null || imagenSuperficie.type != Image.Type.Simple)
        {
            Debug.LogError("Hundimiento arcade requiere UIHundimientoArcade.shader e Image Type Simple.", this);
            return;
        }
        materialRelieve = new Material(shader) { name = "Relieve interior (instancia)", hideFlags = HideFlags.DontSave };
    }

    private void ActualizarRelieve(float hundimiento)
    {
        if (materialRelieve == null) return;
        Sprite sprite = imagenSuperficie.overrideSprite != null ? imagenSuperficie.overrideSprite : imagenSuperficie.sprite;
        if (sprite == null) return;
        Vector4 uv = UnityEngine.Sprites.DataUtility.GetOuterUV(sprite);
        Vector2 size = imagenSuperficie.GetPixelAdjustedRect().size;
        if (imagenSuperficie.preserveAspect)
        {
            float aspect = sprite.rect.width / sprite.rect.height;
            if (size.x / Mathf.Max(1, size.y) > aspect) size.x = size.y * aspect;
            else size.y = size.x / aspect;
        }
        Vector4 rect = new Vector4(uv.x, uv.y, uv.z - uv.x, uv.w - uv.y);
        Vector4 dimensions = new Vector4(Mathf.Max(1, size.x), Mathf.Max(1, size.y), 0, 0);
        Vector4 relief = new Vector4(hundimiento * Mathf.Clamp01(profundidadClick / 6f), anchoBisel, luz, destello);
        AplicarParametrosRelieve(materialRelieve, rect, dimensions, relief);
        Material render = imagenSuperficie.materialForRendering;
        if (render != materialRelieve)
            AplicarParametrosRelieve(render, rect, dimensions, relief);
    }

    private void AplicarParametrosRelieve(Material material, Vector4 rect, Vector4 size, Vector4 relief)
    {
        material.SetVector("_UVRect", rect);
        material.SetVector("_Size", size);
        material.SetVector("_Relief", relief);
        material.SetFloat("_InnerShadowStrength", intensidadSombraInterior);
        material.SetColor("_BevelColor", colorBase);
    }

    private void OnEnable()
    {
        if (!preparado) return;
        boton.transition = Selectable.Transition.None;
        boton.targetGraphic = imagenSuperficie;
        imagenSuperficie.CrossFadeColor(Color.white, 0f, true, true);
        if (materialRelieve != null) imagenSuperficie.material = materialRelieve;
        if (propio)
        {
            capasGeneradas.SetActive(true);
            foreach (Transform etiqueta in etiquetas)
                if (etiqueta != null) etiqueta.SetParent(superficieBoton, true);
            Color c = colorRaiz; c.a = 0; imagenRaiz.color = c;
        }
        foreach (var par in raycastsOriginales)
            if (par.Key != null) par.Key.raycastTarget = false;
        eventosOriginales = boton.onClick;
        puente = new Button.ButtonClickedEvent();
        puente.AddListener(ProgramarClick);
        boton.onClick = puente;
        seleccionado = EventSystem.current != null && EventSystem.current.currentSelectedGameObject == gameObject;
    }

    private void Update()
    {
        if (!preparado) return;
        if (seguirImagenRaiz && propio && imagenRaiz != null)
        {
            Sprite actual = imagenRaiz.overrideSprite;
            if (imagenSuperficie.overrideSprite != actual) imagenSuperficie.overrideSprite = actual;
            imagenSuperficie.enabled = imagenRaiz.enabled;
        }
        if (!Disponible) { pulsado = false; dentro = false; puntero = int.MinValue; }
        float dt = Time.unscaledDeltaTime;
        bool hundido = Disponible && (pulsado || clickPendiente != null);
        presion = Mathf.MoveTowards(presion, hundido ? 1 : 0, dt / Mathf.Max(0.01f, hundido ? duracionPresion : duracionRegreso));
        float suavizado = presion * presion * (3 - 2 * presion);
        // Profundidad optica: no se escriben posiciones, escalas ni vertices UI.
        destello = Mathf.MoveTowards(destello, 0, dt / 0.12f);
        ActualizarRelieve(suavizado);
        luz = Mathf.MoveTowards(luz, Disponible && (dentro || seleccionado) ? 1 : 0, dt / 0.12f);
        imagenSuperficie.color = colorOriginal;
        if (materialBorde == null || borde == null) return;
        fase = Mathf.Repeat(fase + dt / Mathf.Max(0.1f, segundosPorVuelta), 1);
        Sprite sprite = imagenSuperficie.overrideSprite != null ? imagenSuperficie.overrideSprite : imagenSuperficie.sprite;
        borde.sprite = sprite;
        borde.enabled = Disponible && sprite != null && luz > 0.001f;
        if (sprite == null) return;
        Vector4 uv = UnityEngine.Sprites.DataUtility.GetOuterUV(sprite);
        materialBorde.SetVector("_UVRect", new Vector4(uv.x, uv.y, uv.z - uv.x, uv.w - uv.y));
        Vector2 tamano = borde.GetPixelAdjustedRect().size;
        if (borde.preserveAspect)
        {
            float aspecto = sprite.rect.width / sprite.rect.height;
            if (tamano.x / Mathf.Max(1, tamano.y) > aspecto) tamano.x = tamano.y * aspecto;
            else tamano.y = tamano.x / aspecto;
        }
        materialBorde.SetVector("_Size", new Vector4(Mathf.Max(1, tamano.x), Mathf.Max(1, tamano.y), 0, 0));
        materialBorde.SetColor("_GlowColor", colorBrillo);
        materialBorde.SetVector("_Effect", new Vector4(anchoBorde, radioResplandor, fase, luz));
        materialBorde.SetFloat("_RoundedOutline", bordeExteriorRedondeado ? 1f : 0f);
        // Stencil materials son copias: propagar tambien a la instancia de mascara.
        Material render = borde.materialForRendering;
        if (render != materialBorde)
        {
            render.SetVector("_UVRect", materialBorde.GetVector("_UVRect"));
            render.SetVector("_Size", materialBorde.GetVector("_Size"));
            render.SetColor("_GlowColor", colorBrillo);
            render.SetVector("_Effect", materialBorde.GetVector("_Effect"));
            render.SetFloat("_RoundedOutline", bordeExteriorRedondeado ? 1f : 0f);
        }
    }

    private void ProgramarClick()
    {
        if (!Disponible || clickPendiente != null) return;
        destello = 1f;
        clickPendiente = StartCoroutine(EjecutarClick());
    }

    private IEnumerator EjecutarClick()
    {
        // Siempre mostrar una presion completa, incluso con clic rapido o Submit.
        yield return null;
        yield return new WaitForSecondsRealtime(Mathf.Max(duracionPresion, esperaClick));
        if (Disponible)
            eventosOriginales.Invoke();
        clickPendiente = null;
    }

    public void OnPointerEnter(PointerEventData e) { dentro = true; }
    public void OnPointerExit(PointerEventData e) { dentro = false; pulsado = false; }
    public void OnSelect(BaseEventData e) { seleccionado = true; }
    public void OnDeselect(BaseEventData e) { seleccionado = false; pulsado = false; }
    public void OnPointerDown(PointerEventData e)
    {
        if (e.button != PointerEventData.InputButton.Left || !Disponible || puntero != int.MinValue) return;
        puntero = e.pointerId; pulsado = true; destello = 1f;
    }
    public void OnPointerUp(PointerEventData e)
    {
        if (e.pointerId != puntero) return;
        pulsado = false; puntero = int.MinValue;
    }
    private void OnApplicationFocus(bool foco) { if (!foco) { pulsado = dentro = false; puntero = int.MinValue; } }

    private void OnDisable()
    {
        if (!preparado) return;
        if (clickPendiente != null) StopCoroutine(clickPendiente);
        clickPendiente = null;
        if (boton != null)
        {
            if (boton.onClick == puente) boton.onClick = eventosOriginales;
            boton.targetGraphic = targetOriginal;
            boton.transition = transicionOriginal;
        }
        imagenSuperficie.material = materialSuperficieOriginal;
        imagenSuperficie.color = colorOriginal;
        foreach (var par in raycastsOriginales)
            if (par.Key != null) par.Key.raycastTarget = par.Value;
        if (propio)
        {
            for (int i = 0; i < etiquetas.Count; i++)
            {
                if (etiquetas[i] == null) continue;
                etiquetas[i].SetParent(transform, true);
                etiquetas[i].SetSiblingIndex(ordenEtiquetas[i]);
            }
            capasGeneradas.SetActive(false);
            imagenRaiz.color = colorRaiz;
        }
        else if (borde != null) borde.enabled = false;
        pulsado = dentro = seleccionado = false;
        puntero = int.MinValue; presion = luz = destello = 0;
    }
    private void OnDestroy()
    {
        if (materialBorde != null) Destroy(materialBorde);
        if (materialRelieve != null) Destroy(materialRelieve);
        if (propio && capasGeneradas != null) Destroy(capasGeneradas);
        else if (borde != null) Destroy(borde.gameObject);
    }
}
