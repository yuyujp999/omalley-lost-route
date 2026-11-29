using Input = EntradaTeclado;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>Configura solo entrada y enlaces de navegacion durante Play; no edita escenas.</summary>
[DefaultExecutionOrder(-100)]
public sealed class NavegacionMandoUI : MonoBehaviour
{
    private EventSystem sistema;
    private Transform panel;
    private TiendaUI tiendaActiva;
    private GameObject ultimaSeleccionObservada;
    private bool omitirSonidoApertura;
    private readonly List<Selectable> opciones = new List<Selectable>();
    private readonly Dictionary<Transform, GameObject> seleccionAnterior = new Dictionary<Transform, GameObject>();
    private Selectable[] selectables = new Selectable[32];
    private readonly List<Selectable> disponibles = new List<Selectable>(32);
    private readonly List<Transform> panelesDisponibles = new List<Transform>(32);
    private readonly List<CanvasGroup> grupos = new List<CanvasGroup>(8);
    private readonly List<int> rutaA = new List<int>(16), rutaB = new List<int>(16);
    private readonly List<Selectable> opcionesAnteriores = new List<Selectable>(32);
    private readonly List<Vector2> centrosAnteriores = new List<Vector2>(32);
    private readonly List<Navigation> enlacesAnteriores = new List<Navigation>(32);
    private int selectablesAnteriores;
    private int cambioPanel;
    private bool mandoConectadoAnterior;
    public bool TienePanel => panel != null;
    public bool PuedeConfirmar => TienePanel && Time.frameCount > cambioPanel;
    public static bool BloqueaJuego { get; private set; }
    public static int UltimoFrameUI { get; private set; } = -1;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Reiniciar()
    {
        BloqueaJuego = false;
        UltimoFrameUI = -1;
        SceneManager.sceneLoaded -= PrepararEscena;
        SceneManager.sceneLoaded += PrepararEscena;
    }

    private static void PrepararEscena(Scene escena, LoadSceneMode modo)
    {
        foreach (EventSystem eventos in FindObjectsByType<EventSystem>())
        {
            if (eventos.GetComponent<NavegacionMandoUI>() != null) continue;
#if UNITY_ANDROID
            foreach (BaseInputModule otro in eventos.GetComponents<BaseInputModule>()) otro.enabled = false;
            var tactil = eventos.GetComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
            if (tactil == null) tactil = eventos.gameObject.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
            tactil.AssignDefaultActions();
            tactil.pointerBehavior = UnityEngine.InputSystem.UI.UIPointerBehavior.AllPointersAsIs;
            tactil.enabled = true;
            var navegadorAndroid = eventos.gameObject.AddComponent<NavegacionMandoUI>();
            navegadorAndroid.sistema = eventos;
            eventos.firstSelectedGameObject = null;
            continue;
#else
            // MainMenu usaba InputSystemUIInputModule y las islas StandaloneInputModule.
            // Conservar exactamente un procesador activo en ambos casos.
            StandaloneInputModule modulo = eventos.GetComponent<StandaloneInputModule>();
            foreach (BaseInputModule otro in eventos.GetComponents<BaseInputModule>())
                otro.enabled = false;
            if (modulo == null) modulo = eventos.gameObject.AddComponent<StandaloneInputModule>();
            var navegador = eventos.gameObject.AddComponent<NavegacionMandoUI>();
            navegador.sistema = eventos;
            eventos.firstSelectedGameObject = null;
            var entrada = eventos.gameObject.AddComponent<EntradaMenuMando>();
            entrada.navegacion = navegador;
            modulo.inputOverride = entrada;
            modulo.horizontalAxis = "Horizontal";
            modulo.verticalAxis = "Vertical";
            modulo.submitButton = "Submit";
            modulo.cancelButton = "Cancel";
            modulo.enabled = true;
#endif
        }
    }

    private bool Disponible(Selectable opcion)
    {
        if (opcion == null || !opcion.IsActive() || !opcion.IsInteractable()) return false;
        opcion.GetComponentsInParent(false, grupos);
        foreach (CanvasGroup grupo in grupos)
        {
            if (!grupo.interactable || grupo.alpha <= 0.01f) return false;
            if (grupo.ignoreParentGroups) break;
        }
        Canvas canvas = opcion.GetComponentInParent<Canvas>();
        return canvas != null && canvas.isActiveAndEnabled;
    }

    private static Transform PanelDe(Transform objeto)
    {
        for (Transform actual = objeto.parent; actual != null; actual = actual.parent)
            if (actual.name.StartsWith("Panel", System.StringComparison.OrdinalIgnoreCase)) return actual;
        return null; // El boton HUD de pausa no recibe Submit mientras se juega.
    }

    // Orden de dibujo de hermanos, sin tocar la jerarquia.
    private int Comparar(Transform a, Transform b)
    {
        if (a == b) return 0;
        rutaA.Clear();
        rutaB.Clear();
        for (Transform t = a; t != null; t = t.parent) rutaA.Insert(0, t.GetSiblingIndex());
        for (Transform t = b; t != null; t = t.parent) rutaB.Insert(0, t.GetSiblingIndex());
        for (int i = 0; i < Mathf.Min(rutaA.Count, rutaB.Count); i++)
            if (rutaA[i] != rutaB[i]) return rutaA[i].CompareTo(rutaB[i]);
        return rutaA.Count.CompareTo(rutaB.Count);
    }

    private void Update()
    {
        if (sistema == null || !sistema.isActiveAndEnabled) return;
        bool mandoConectado = EntradaMando.Conectado;
        if (mandoConectadoAnterior && !mandoConectado)
            sistema.SetSelectedGameObject(null);
        mandoConectadoAnterior = mandoConectado;
        Transform siguiente = null;
        opciones.Clear();
        disponibles.Clear();
        panelesDisponibles.Clear();
        int total = Selectable.allSelectableCount;
        if (selectables.Length < total) System.Array.Resize(ref selectables, Mathf.NextPowerOfTwo(total));
        int cantidad = Selectable.AllSelectablesNoAlloc(selectables);
        // No retener botones destruidos en el tramo que ya no se utiliza.
        if (cantidad < selectablesAnteriores)
            System.Array.Clear(selectables, cantidad, selectablesAnteriores - cantidad);
        selectablesAnteriores = cantidad;
        for (int i = 0; i < cantidad; i++)
        {
            Selectable opcion = selectables[i];
            if (TiendaEntreEscenas.Abierta && (TiendaEntreEscenas.PanelActivo == null ||
                opcion == null || !opcion.transform.IsChildOf(TiendaEntreEscenas.PanelActivo))) continue;
            if (!Disponible(opcion)) continue;
            Transform candidato = PanelDe(opcion.transform);
            disponibles.Add(opcion);
            panelesDisponibles.Add(candidato);
            if (candidato != null && (siguiente == null ||
                (siguiente.name == "PanelMenuPrincipal" && candidato.name != "PanelMenuPrincipal") ||
                (candidato.name != "PanelMenuPrincipal" && Comparar(candidato, siguiente) > 0)))
                siguiente = candidato;
        }
        omitirSonidoApertura = siguiente != panel;
        if (siguiente != panel)
        {
            ultimaSeleccionObservada = null;
            opcionesAnteriores.Clear();
            centrosAnteriores.Clear();
            enlacesAnteriores.Clear();
            if (panel != null) seleccionAnterior[panel] = sistema.currentSelectedGameObject;
            panel = siguiente;
            tiendaActiva = panel != null ? panel.GetComponent<TiendaUI>() : null;
            cambioPanel = Time.frameCount;
            sistema.SetSelectedGameObject(null);
        }
        BloqueaJuego = panel != null;
        if (panel != null) UltimoFrameUI = Time.frameCount;
        if (panel == null)
        {
            sistema.SetSelectedGameObject(null);
            return;
        }
        for (int i = 0; i < disponibles.Count; i++)
            if (panelesDisponibles[i] == panel &&
                (tiendaActiva == null || !tiendaActiva.EsAccionSoloRaton(disponibles[i])))
                opciones.Add(disponibles[i]);

        // Seguir detectando visibilidad y movimiento cada frame, pero calcular
        // los vecinos solo cuando cambien opciones, geometria o enlaces externos.
        ActualizarEnlaces();
        var seleccion = sistema.currentSelectedGameObject == null ? null :
            sistema.currentSelectedGameObject.GetComponent<Selectable>();
        bool navegarConTeclado = Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.DownArrow) ||
            Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.RightArrow) ||
            Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.S) ||
            Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.D);
        // Sin mando, seleccionar solo al navegar expresamente con el teclado.
        if (!opciones.Contains(seleccion) && (mandoConectado || navegarConTeclado))
        {
            GameObject anterior;
            seleccionAnterior.TryGetValue(panel, out anterior);
            // Antes de que EventSystem procese Move, partir del outfit visible.
            // Asi la primera direccion avanza, incluso despues de usar el raton.
            Selectable preferida = tiendaActiva != null ? tiendaActiva.OpcionNavegacionActual :
                anterior != null ? anterior.GetComponent<Selectable>() : null;
            if (!opciones.Contains(preferida)) preferida = PrimeraOpcion();
            sistema.SetSelectedGameObject(preferida != null ? preferida.gameObject : null);
            if (ultimaSeleccionObservada == null)
                ultimaSeleccionObservada = sistema.currentSelectedGameObject;
        }
        if (EntradaMando.Cancelar || Input.GetKeyDown(KeyCode.Escape)) Volver();
    }

    private void LateUpdate()
    {
        // Comparar con el resultado del frame anterior: EventSystem puede procesar
        // Move antes de nuestro Update (su orden de ejecucion es -1000).
        if (sistema == null || !sistema.isActiveAndEnabled) return;
        GameObject anterior = ultimaSeleccionObservada;
        GameObject actual = sistema.currentSelectedGameObject;
        ultimaSeleccionObservada = actual;
        if (omitirSonidoApertura || tiendaActiva != null || anterior == null ||
            actual == null || actual == anterior || panel == null ||
            PanelDe(actual.transform) != panel) return;
        if (Input.GetMouseButtonDown(0) || Input.GetMouseButtonUp(0) ||
            Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) ||
            Input.GetKeyDown(KeyCode.Space) || EntradaMando.Confirmar || EntradaMando.Cancelar) return;
        bool direccion = Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.DownArrow) ||
            Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.RightArrow) ||
            Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.S) ||
            Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.D) || EntradaMando.Direccion.sqrMagnitude >= 0.25f;
        if (direccion && actual.GetComponent<Button>() != null) AudioBotones.ReproducirNavegacion();
    }

    private void ActualizarEnlaces()
    {
        // La tienda ya enlaza sus cuatro tarjetas; no reintroducir sus acciones.
        if (tiendaActiva != null || panel.name == "PanelSeleccionIslas") return;
        bool cambio = opciones.Count != opcionesAnteriores.Count;
        for (int i = 0; i < opciones.Count; i++)
        {
            Selectable opcion = opciones[i];
            Canvas canvas = opcion.GetComponentInParent<Canvas>();
            Camera camara = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
            var rect = (RectTransform)opcion.transform;
            Vector2 centro = RectTransformUtility.WorldToScreenPoint(camara, rect.TransformPoint(rect.rect.center));
            Navigation actual = opcion.navigation;
            if (i >= opcionesAnteriores.Count || opcionesAnteriores[i] != opcion ||
                !centrosAnteriores[i].Equals(centro) || !MismosEnlaces(actual, enlacesAnteriores[i]))
                cambio = true;
            if (i >= opcionesAnteriores.Count)
            {
                opcionesAnteriores.Add(opcion);
                centrosAnteriores.Add(centro);
                enlacesAnteriores.Add(actual);
            }
            else
            {
                opcionesAnteriores[i] = opcion;
                centrosAnteriores[i] = centro;
            }
        }
        if (opcionesAnteriores.Count > opciones.Count)
        {
            int quitar = opcionesAnteriores.Count - opciones.Count;
            opcionesAnteriores.RemoveRange(opciones.Count, quitar);
            centrosAnteriores.RemoveRange(opciones.Count, quitar);
            enlacesAnteriores.RemoveRange(opciones.Count, quitar);
        }
        if (!cambio) return;
        for (int i = 0; i < opciones.Count; i++)
        {
            Selectable opcion = opciones[i];
            Navigation nav = opcion.navigation;
            nav.mode = Navigation.Mode.Explicit;
            nav.selectOnUp = BuscarVecino(opcion, Vector2.up);
            nav.selectOnDown = BuscarVecino(opcion, Vector2.down);
            nav.selectOnLeft = BuscarVecino(opcion, Vector2.left);
            nav.selectOnRight = BuscarVecino(opcion, Vector2.right);
            opcion.navigation = nav;
            enlacesAnteriores[i] = nav;
        }
    }

    private static bool MismosEnlaces(Navigation a, Navigation b)
    {
        return a.mode == b.mode && a.selectOnUp == b.selectOnUp && a.selectOnDown == b.selectOnDown &&
            a.selectOnLeft == b.selectOnLeft && a.selectOnRight == b.selectOnRight;
    }

    private Selectable PrimeraOpcion()
    {
        foreach (Selectable opcion in opciones)
            if (opcion.name == "BtnIniciarJuego" || opcion.name == "BtnContinuar" ||
                opcion.name == "BtnSiguienteIsla" || opcion.name == "BtnReintentar" ||
                opcion.name == "ISLA TROPICAL" || opcion.name == "Isla_Tropical") return opcion;
        return opciones.Count > 0 ? opciones[0] : null;
    }

    private Selectable BuscarVecino(Selectable origen, Vector2 direccion)
    {
        Selectable mejor = null;
        float puntuacion = float.NegativeInfinity;
        Canvas canvas = origen.GetComponentInParent<Canvas>();
        Camera camara = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
        Vector2 centro = RectTransformUtility.WorldToScreenPoint(camara,
            ((RectTransform)origen.transform).TransformPoint(((RectTransform)origen.transform).rect.center));
        foreach (Selectable opcion in opciones)
        {
            if (opcion == origen) continue;
            var rect = (RectTransform)opcion.transform;
            Vector2 delta = RectTransformUtility.WorldToScreenPoint(camara, rect.TransformPoint(rect.rect.center)) - centro;
            float avance = Vector2.Dot(delta, direccion);
            if (avance <= 0.01f) continue;
            float valor = avance / delta.sqrMagnitude;
            if (valor > puntuacion) { puntuacion = valor; mejor = opcion; }
        }
        // En los extremos, recorrer tambien filas aisladas con arriba/abajo.
        if (mejor == null && direccion.y != 0f && opciones.Count > 1)
        {
            int indice = opciones.IndexOf(origen);
            int paso = direccion.y < 0 ? 1 : -1;
            return opciones[(indice + paso + opciones.Count) % opciones.Count];
        }
        return mejor;
    }

    private void Volver()
    {
        // PausaUI es el unico responsable de Escape en pausa.
        if (panel.name == "PanelPausa")
        {
            if (EntradaMando.Cancelar)
                FindAnyObjectByType<PausaUI>()?.CerrarPausa();
            return;
        }
        if (panel.name == "PanelSeleccionIslas")
        {
            FindAnyObjectByType<SelectorIslasUI>()?.Cerrar();
            return;
        }
        if (panel.name == "PanelMenuPrincipal") return;
        // Usar Submit para conservar todos los eventos y las animaciones existentes.
        foreach (Selectable opcion in opciones)
        {
            string nombre = opcion.name.ToLowerInvariant();
            if (nombre.Contains("volver") || nombre.Contains("regresar") ||
                nombre.Contains("cerrar") || nombre.Contains("menuprincipal"))
            {
                ExecuteEvents.Execute(opcion.gameObject, new BaseEventData(sistema), ExecuteEvents.submitHandler);
                return;
            }
        }
    }

    private void OnDestroy() { BloqueaJuego = false; }
}
