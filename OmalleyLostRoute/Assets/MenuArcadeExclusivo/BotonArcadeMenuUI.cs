using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>Efecto arcade compartido por MainMenu y el boton de salto de CinematicaFinal.</summary>
[DisallowMultipleComponent, RequireComponent(typeof(Button))]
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

    [Header("SUPERFICIES COMPUESTAS (opcional, tienda)")]
    public Image imagenObjetivo;
    public Image[] superficiesAdicionales = new Image[0];
    [Tooltip("Zona hija con prioridad de hover/foco. No cambia los eventos de otros botones del menu.")]
    public BotonArcadeMenuUI zonaPrioritaria;
    public bool contornoUniforme;
    [System.NonSerialized] public bool resaltadoPersistente;
    private Material[] materialesAdicionales, originalesAdicionales;

    public void CambiarSprite(Sprite sprite)
    {
        spriteFijo = true;
        spriteNormal = spriteVerde = sprite;
        if (imagen == null) return;
        // Normal limpia overrideSprite en SpriteSwap y revela la imagen base (precio).
        // La tienda conserva esa base solo como referencia geometrica.
        boton.transition = Selectable.Transition.None;
        // SpriteBotonFijoUI necesita conservar el sprite base como referencia de area.
        if (!alinearBorde) imagen.sprite = sprite;
        imagen.overrideSprite = sprite;
        // Restaurar el estado actual, nunca el precio que tenia al abrir la tienda.
        overrideOriginal = sprite;
        SpriteState estado = boton.spriteState;
        estado.highlightedSprite = estado.pressedSprite = estado.selectedSprite = estado.disabledSprite = sprite;
        boton.spriteState = estado;
    }

    private Button boton;
    private Image imagen, borde;
    private Material bordeMaterial, profundidadMaterial, materialOriginal;
    private Sprite overrideOriginal;
    private SpriteState estadoSpritesOriginal;
    private bool seleccionNativaAjustada;
    private bool alinearBorde;
    private bool spriteFijo;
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
        if (gameObject.scene.name != "MainMenu" && gameObject.scene.name != "CinematicaFinal" &&
            GetComponentInParent<TiendaUI>(true) == null)
        {
            Debug.LogWarning("BotonArcadeMenuUI solo funciona en MainMenu y CinematicaFinal.", this);
            enabled = false;
            return;
        }
        boton = GetComponent<Button>();
        imagen = imagenObjetivo != null ? imagenObjetivo : GetComponent<Image>();
        if (imagen == null || imagen.type != Image.Type.Simple || boton.targetGraphic != imagen ||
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
        objeto.transform.SetParent(imagen.transform, false);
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
        materialesAdicionales = new Material[superficiesAdicionales.Length];
        originalesAdicionales = new Material[superficiesAdicionales.Length];
        for (int i = 0; i < superficiesAdicionales.Length; i++)
        {
            if (superficiesAdicionales[i] == null) continue;
            originalesAdicionales[i] = superficiesAdicionales[i].material;
            materialesAdicionales[i] = new Material(profundidad) { hideFlags = HideFlags.DontSave };
            // Personajes y banners conservan su geometria y UV incluso al presionar.
            materialesAdicionales[i].SetFloat("_DeformationStrength", 0f);
        }
        listo = true;
    }

    private void OnEnable()
    {
        if (!listo) return;
        if (spriteFijo) imagen.overrideSprite = spriteNormal;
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
        bool hijaActiva = zonaPrioritaria != null && zonaPrioritaria.isActiveAndEnabled &&
            (zonaPrioritaria.encima || zonaPrioritaria.presionado || zonaPrioritaria.accionPendiente != null ||
             zonaPrioritaria.seleccionado && !zonaPrioritaria.seleccionPorPuntero);
        bool activo = Disponible && !hijaActiva &&
            (encima || seleccionado && !seleccionPorPuntero || presionado || accionPendiente != null);
        if (soloCambioSprite)
        {
            imagen.overrideSprite = activo ? spriteVerde : spriteNormal;
            borde.enabled = false;
            return;
        }
        hover = Mathf.MoveTowards(hover, activo ? 1f : 0f, dt / Mathf.Max(0.01f, duracionTransicion));
        bool mostrar = Disponible && (activo || brilloSiempreActivo && !brilloSoloHover);
        // Un unico borde: hover intenso o indicador tenue y estatico de seleccion.
        float objetivo = mostrar ? 1f : Disponible && resaltadoPersistente ? 0.2f : 0f;
        visibilidad = Mathf.MoveTowards(visibilidad, objetivo, dt / Mathf.Max(0.01f, duracionTransicion));
        bool hundido = Disponible && !hijaActiva && (presionado || accionPendiente != null);
        presion = Mathf.MoveTowards(presion, hundido ? 1f : 0f,
            dt / Mathf.Max(0.01f, hundido ? duracionPresion : duracionRecuperacion));
        ActualizarSuperficies();
        if (mostrar || !contornoUniforme) fase = Mathf.Repeat(fase + dt * velocidadRecorrido, 1f);
        Sprite elegido = activo ? spriteVerde : spriteNormal;
        if (!Disponible && boton.spriteState.disabledSprite != null) elegido = boton.spriteState.disabledSprite;
        if (renderNativoSinPresion && !spriteFijo)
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
            Sprite referencia = alinearBorde ? imagen.sprite : elegido;
            float aspect = referencia.rect.width / referencia.rect.height;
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

    private void ActualizarSuperficies()
    {
        float p = presion * presion * (3f - 2f * presion) * profundidadHundimiento;
        for (int i = 0; i < superficiesAdicionales.Length; i++)
        {
            Image superficie = superficiesAdicionales[i];
            if (superficie == null || materialesAdicionales[i] == null) continue;
            if (p <= 0f) { superficie.material = originalesAdicionales[i]; continue; }
            Sprite sprite = superficie.overrideSprite != null ? superficie.overrideSprite : superficie.sprite;
            if (sprite == null) continue;
            Vector4 uv = UnityEngine.Sprites.DataUtility.GetOuterUV(sprite);
            Vector2 size = superficie.GetPixelAdjustedRect().size;
            if (superficie.preserveAspect)
            {
                float aspect = sprite.rect.width / sprite.rect.height;
                if (size.x / Mathf.Max(1f, size.y) > aspect) size.x = size.y * aspect;
                else size.y = size.x / aspect;
            }
            Vector4 rect = new Vector4(uv.x, uv.y, uv.z - uv.x, uv.w - uv.y);
            Vector4 tamano = new Vector4(Mathf.Max(1f, size.x), Mathf.Max(1f, size.y), 0, 0);
            AplicarProfundidad(materialesAdicionales[i], rect, tamano, p);
            superficie.material = materialesAdicionales[i];
            if (superficie.materialForRendering != materialesAdicionales[i])
                AplicarProfundidad(superficie.materialForRendering, rect, tamano, p);
        }
    }

    private void AplicarBorde(Material material, Vector4 rect, Vector4 size, Color luz)
    {
        material.SetVector("_UVRect", rect); material.SetVector("_Size", size);
        material.SetColor("_GlowColor", luz);
        material.SetVector("_Effect", new Vector4(grosorLinea, radioResplandor, fase, visibilidad));
        material.SetFloat("_GlowStrength", intensidadResplandor);
        material.SetFloat("_BaseIntensity", contornoUniforme ? 0.85f : 0.35f);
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
        if (originalesAdicionales != null)
            for (int i = 0; i < superficiesAdicionales.Length; i++)
                if (superficiesAdicionales[i] != null) superficiesAdicionales[i].material = originalesAdicionales[i];
        encima = seleccionado = presionado = seleccionPorPuntero = false;
        puntero = int.MinValue; hover = presion = visibilidad = 0f;
    }
    private void OnDestroy()
    {
        if (materialesAdicionales != null)
            foreach (Material material in materialesAdicionales) if (material != null) Destroy(material);
        if (bordeMaterial != null) Destroy(bordeMaterial);
        if (profundidadMaterial != null) Destroy(profundidadMaterial);
        if (borde != null) Destroy(borde.gameObject);
    }
}
