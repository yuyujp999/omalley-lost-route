using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>Efecto arcade compartido por MainMenu y el boton de salto de CinematicaFinal.</summary>
[DisallowMultipleComponent, RequireComponent(typeof(Button), typeof(Image))]
[AddComponentMenu("Omalley/Menu principal/Boton Arcade Menu UI")]
public sealed class BotonArcadeMenuUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler,
    IPointerDownHandler, IPointerUpHandler, ISelectHandler, IDeselectHandler, ISubmitHandler
{
    [Header("SPRITES (se recuperan de Image y Sprite Swap si estan vacios)")]
    public Sprite spriteNormal;
    public Sprite spriteVerde;
    [Header("COMPATIBILIDAD DE JUGAR")]
    [Tooltip("En reposo/hover conserva el material original y deja el sprite a Button.SpriteSwap. El material de profundidad solo se aplica al presionar y recuperar.")]
    public bool renderNativoSinPresion;
    [Tooltip("Solo intercambia sprites; sin borde animado ni hundimiento visual.")]
    public bool soloCambioSprite;
    [Tooltip("Borde de hover con imagen fija y sin shader de hundimiento.")]
    public bool bordeSinHundimiento;
    [Header("BORDE INDEPENDIENTE")]
    public Color colorNormal = Color.white;
    public Color colorHover = new Color(0.15f, 1f, 0.05f, 1f);
    [Min(0.5f)] public float grosorLinea = 1.8f;
    [Range(0f, 4f)] public float intensidadResplandor = 1.5f;
    [Range(1f, 16f)] public float radioResplandor = 5f;
    [Tooltip("Vueltas completas por segundo, con tiempo no escalado.")]
    [Min(0.01f)] public float velocidadRecorrido = 0.5f;
    [Min(0.01f)] public float duracionTransicion = 0.12f;
    public bool brilloSiempreActivo = true;
    [Tooltip("Tiene prioridad sobre Brillo Siempre Activo. Usar para Creditos.")]
    public bool brilloSoloHover;
    [Header("HUNDIMIENTO SIN MOVER EL RECTTRANSFORM")]
    [Range(0f, 1f)] public float profundidadHundimiento = 1f;
    [Range(1f, 12f)] public float anchoBisel = 5f;
    [Range(0f, 1f)] public float sombraInterior = 0.85f;
    [Min(0.01f)] public float duracionPresion = 0.08f;
    [Min(0.01f)] public float duracionRecuperacion = 0.12f;
    [Min(0f)] public float esperaOnClick = 0.10f;

    private Button boton;
    private Image imagen, borde;
    private Material bordeMaterial, profundidadMaterial, materialOriginal;
    private Sprite overrideOriginal;
    private SpriteState estadoSpritesOriginal;
    private bool seleccionNativaAjustada;
    private bool alinearBorde;
    private Button.ButtonClickedEvent originales, puente;
    private Coroutine accionPendiente;
    private bool listo, encima, seleccionado, presionado, seleccionPorPuntero;
    private int puntero = int.MinValue;
    private float hover, visibilidad, presion, fase;

    // Los cuatro eventos persistentes de Inspector se conservan dentro de este evento.
    public Button.ButtonClickedEvent EventosClick => originales ?? GetComponent<Button>().onClick;
    private bool Disponible => boton != null && boton.IsActive() && boton.IsInteractable();

    private void Awake()
    {
        if (gameObject.scene.name != "MainMenu" && gameObject.scene.name != "CinematicaFinal")
        {
            Debug.LogWarning("BotonArcadeMenuUI solo funciona en MainMenu y CinematicaFinal.", this);
            enabled = false;
            return;
        }
        boton = GetComponent<Button>();
        imagen = GetComponent<Image>();
        if (imagen.type != Image.Type.Simple || boton.targetGraphic != imagen ||
            boton.transition != Selectable.Transition.SpriteSwap)
        {
            Debug.LogError("Menu arcade requiere Image Simple y Button Sprite Swap con esta Image como Target Graphic.", this);
            enabled = false;
            return;
        }
        if (spriteNormal == null) spriteNormal = imagen.sprite;
        if (spriteVerde == null) spriteVerde = boton.spriteState.highlightedSprite != null
            ? boton.spriteState.highlightedSprite : boton.spriteState.pressedSprite;
        if (spriteNormal == null || spriteVerde == null)
        {
            Debug.LogError("Menu arcade: faltan sprite normal o verde.", this);
            enabled = false;
            return;
        }
        Shader contorno = Resources.Load<Shader>("UIBordeArcadeMenu");
        Shader profundidad = Resources.Load<Shader>("UIHundimientoArcadeMenu");
        if (contorno == null || profundidad == null)
        {
            Debug.LogError("Faltan los shaders exclusivos Resources/UIBordeArcadeMenu y UIHundimientoArcadeMenu.", this);
            enabled = false;
            return;
        }
        materialOriginal = imagen.material;
        overrideOriginal = imagen.overrideSprite;
        bordeMaterial = new Material(contorno) { name = "Borde MainMenu (instancia)", hideFlags = HideFlags.DontSave };
        profundidadMaterial = new Material(profundidad) { name = "Profundidad MainMenu (instancia)", hideFlags = HideFlags.DontSave };
        var objeto = new GameObject("BordeArcadeMenu (runtime)", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(LayoutElement));
        objeto.transform.SetParent(transform, false);
        objeto.GetComponent<LayoutElement>().ignoreLayout = true;
        var rect = (RectTransform)objeto.transform;
        rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
        borde = objeto.GetComponent<Image>();
        borde.type = Image.Type.Simple;
        borde.useSpriteMesh = false;
        borde.preserveAspect = imagen.preserveAspect;
        borde.raycastTarget = false;
        borde.color = Color.white;
        borde.material = bordeMaterial;
        borde.enabled = false;
        SpriteBotonFijoUI correccion = imagen.GetComponent<SpriteBotonFijoUI>();
        alinearBorde = correccion != null;
        if (alinearBorde)
            borde.gameObject.AddComponent<SpriteBotonFijoUI>().CopiarAlineacion(correccion);
        listo = true;
    }

    private void OnEnable()
    {
        if (!listo) return;
        imagen.material = renderNativoSinPresion || soloCambioSprite || bordeSinHundimiento ? materialOriginal : profundidadMaterial;
        // El controlador anterior pintaba verde al seleccionar con teclado.
        // Conservarlo mediante SpriteSwap nativo, sin imponer override en LateUpdate.
        if (renderNativoSinPresion && boton.spriteState.selectedSprite == null)
        {
            estadoSpritesOriginal = boton.spriteState;
            SpriteState estado = estadoSpritesOriginal;
            estado.selectedSprite = spriteVerde;
            boton.spriteState = estado;
            seleccionNativaAjustada = true;
        }
        originales = boton.onClick;
        puente = new Button.ButtonClickedEvent();
        puente.AddListener(ProgramarAccion);
        boton.onClick = puente;
        seleccionado = EventSystem.current != null && EventSystem.current.currentSelectedGameObject == gameObject;
        hover = seleccionado ? 1f : 0f;
        visibilidad = brilloSiempreActivo && !brilloSoloHover || seleccionado ? 1f : 0f;
        ActualizarVisuales(0f);
    }

    // Despues de EventSystem/Button: Sprite Swap no puede dejar un override desincronizado.
    private void LateUpdate()
    {
        if (listo) ActualizarVisuales(Time.unscaledDeltaTime);
    }

    private void ActualizarVisuales(float dt)
    {
        if (!Disponible) { presionado = false; encima = false; puntero = int.MinValue; }
        bool activo = Disponible && (encima || seleccionado && !seleccionPorPuntero || presionado || accionPendiente != null);
        if (soloCambioSprite)
        {
            imagen.overrideSprite = activo ? spriteVerde : spriteNormal;
            borde.enabled = false;
            return;
        }
        hover = Mathf.MoveTowards(hover, activo ? 1f : 0f, dt / Mathf.Max(0.01f, duracionTransicion));
        bool mostrar = Disponible && (activo || brilloSiempreActivo && !brilloSoloHover);
        visibilidad = Mathf.MoveTowards(visibilidad, mostrar ? 1f : 0f, dt / Mathf.Max(0.01f, duracionTransicion));
        bool hundido = Disponible && (presionado || accionPendiente != null);
        presion = Mathf.MoveTowards(presion, hundido ? 1f : 0f,
            dt / Mathf.Max(0.01f, hundido ? duracionPresion : duracionRecuperacion));
        fase = Mathf.Repeat(fase + dt * velocidadRecorrido, 1f);
        Sprite elegido = activo ? spriteVerde : spriteNormal;
        if (!Disponible && boton.spriteState.disabledSprite != null) elegido = boton.spriteState.disabledSprite;
        if (renderNativoSinPresion)
        {
            // No competir con SpriteSwap en LateUpdate. Usar el sprite que Unity
            // ya eligio para la Image; el borde debe seguir esa misma referencia.
            elegido = imagen.overrideSprite != null ? imagen.overrideSprite : imagen.sprite;
        }
        else
            imagen.overrideSprite = elegido;
        // La correccion de malla del borde usa la misma referencia normal que
        // la cara para seguir su contorno, incluso con margenes transparentes.
        borde.sprite = bordeSinHundimiento || alinearBorde ? imagen.sprite : elegido;
        if (bordeSinHundimiento || alinearBorde) borde.overrideSprite = elegido;
        borde.enabled = visibilidad > 0.001f;
        Vector4 uv = UnityEngine.Sprites.DataUtility.GetOuterUV(elegido);
        Vector4 rect = new Vector4(uv.x, uv.y, uv.z - uv.x, uv.w - uv.y);
        Vector2 size = imagen.GetPixelAdjustedRect().size;
        if (imagen.preserveAspect)
        {
            float aspect = elegido.rect.width / elegido.rect.height;
            if (size.x / Mathf.Max(1f, size.y) > aspect) size.x = size.y * aspect;
            else size.y = size.x / aspect;
        }
        Vector4 tamano = new Vector4(Mathf.Max(1f, size.x), Mathf.Max(1f, size.y), 0, 0);
        Color luz = Color.Lerp(colorNormal, colorHover, hover);
        AplicarBorde(bordeMaterial, rect, tamano, luz);
        Material bordeRender = borde.materialForRendering;
        if (bordeRender != bordeMaterial) AplicarBorde(bordeRender, rect, tamano, luz);
        if (bordeSinHundimiento) return;
        float p = presion * presion * (3f - 2f * presion) * profundidadHundimiento;
        if (renderNativoSinPresion)
        {
            // p es cero exacto al terminar MoveTowards: hover por si solo nunca
            // utiliza el shader de profundidad, ni remapea UV de la superficie.
            if (p > 0f)
            {
                // Preparar parametros antes de exponer el material al Canvas.
                AplicarProfundidad(profundidadMaterial, rect, tamano, p);
                if (imagen.material != profundidadMaterial) imagen.material = profundidadMaterial;
                Material caraRender = imagen.materialForRendering;
                if (caraRender != profundidadMaterial) AplicarProfundidad(caraRender, rect, tamano, p);
            }
            else if (imagen.material != materialOriginal)
                imagen.material = materialOriginal;
        }
        else
        {
            // Ruta anterior intacta para AJUSTES, TIENDA y CREDITOS.
            AplicarProfundidad(profundidadMaterial, rect, tamano, p);
            Material caraRender = imagen.materialForRendering;
            if (caraRender != profundidadMaterial) AplicarProfundidad(caraRender, rect, tamano, p);
        }
    }

    private void AplicarBorde(Material material, Vector4 rect, Vector4 size, Color luz)
    {
        material.SetVector("_UVRect", rect); material.SetVector("_Size", size);
        material.SetColor("_GlowColor", luz);
        material.SetVector("_Effect", new Vector4(grosorLinea, radioResplandor, fase, visibilidad));
        material.SetFloat("_GlowStrength", intensidadResplandor);
    }
    private void AplicarProfundidad(Material material, Vector4 rect, Vector4 size, float p)
    {
        material.SetVector("_UVRect", rect); material.SetVector("_Size", size);
        material.SetVector("_Relief", new Vector4(p, anchoBisel, 0, 0));
        material.SetFloat("_InnerShadowStrength", sombraInterior);
    }

    private void ProgramarAccion()
    {
        if (!Disponible || accionPendiente != null) return;
        accionPendiente = StartCoroutine(EjecutarAccion());
    }
    private IEnumerator EjecutarAccion()
    {
        yield return null;
        yield return new WaitForSecondsRealtime(Mathf.Max(duracionPresion, esperaOnClick));
        try { if (Disponible) originales.Invoke(); }
        finally { accionPendiente = null; }
    }
    public void OnPointerEnter(PointerEventData e) { encima = true; }
    public void OnPointerExit(PointerEventData e) { encima = false; presionado = false; }
    public void OnSelect(BaseEventData e)
    {
        seleccionado = true;
        seleccionPorPuntero = e is PointerEventData;
    }
    // Button conserva la ejecucion de Submit. Este handler solo actualiza el aspecto.
    public void OnSubmit(BaseEventData e)
    {
        if (Disponible) { seleccionado = true; seleccionPorPuntero = false; }
    }
    public void OnDeselect(BaseEventData e) { seleccionado = false; presionado = false; }
    public void OnPointerDown(PointerEventData e)
    {
        if (e.button != PointerEventData.InputButton.Left || !Disponible || puntero != int.MinValue) return;
        puntero = e.pointerId; presionado = true;
    }
    public void OnPointerUp(PointerEventData e)
    {
        if (e.pointerId != puntero) return;
        puntero = int.MinValue; presionado = false;
    }
    private void OnApplicationFocus(bool foco)
    {
        if (!foco) { encima = presionado = false; puntero = int.MinValue; }
    }
    private void OnDisable()
    {
        if (!listo) return;
        if (accionPendiente != null) StopCoroutine(accionPendiente);
        accionPendiente = null;
        if (boton != null && boton.onClick == puente) boton.onClick = originales;
        if (seleccionNativaAjustada && boton != null)
        {
            boton.spriteState = estadoSpritesOriginal;
            seleccionNativaAjustada = false;
        }
        if (imagen != null) { imagen.material = materialOriginal; imagen.overrideSprite = overrideOriginal; }
        if (borde != null) borde.enabled = false;
        encima = seleccionado = presionado = seleccionPorPuntero = false;
        puntero = int.MinValue; hover = presion = visibilidad = 0f;
    }
    private void OnDestroy()
    {
        if (bordeMaterial != null) Destroy(bordeMaterial);
        if (profundidadMaterial != null) Destroy(profundidadMaterial);
        if (borde != null) Destroy(borde.gameObject);
    }
}
