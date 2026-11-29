using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Conserva la tienda original: no copia outfits, precios ni la interfaz.
public sealed class TiendaEntreEscenas : MonoBehaviour
{
    private static TiendaEntreEscenas instancia;
    public static bool PreparandoPlantilla { get; private set; }
    public static bool Abierta => instancia != null && instancia.abierta;
    public static Transform PanelActivo => Abierta && instancia.tienda != null ? instancia.tienda.transform : null;
    private GameObject tienda;
    private Canvas lienzo;
    private CanvasScaler escalador;
    private bool abierta, grupoCreado;
    private CanvasGroup origen;
    private float alfaOrigen, escalaOrigen;
    private bool interactuableOrigen, raycastsOrigen;
    private Scene escenaOrigen;
    private GameObject seleccionOrigen;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void Reiniciar()
    {
        instancia = null;
        PreparandoPlantilla = false;
        SceneManager.sceneLoaded -= AlCargarEscena;
        SceneManager.sceneLoaded += AlCargarEscena;
    }

    private static TiendaEntreEscenas Obtener()
    {
        if (instancia != null) return instancia;
        var objeto = new GameObject("TiendaCompartida", typeof(RectTransform), typeof(Canvas),
            typeof(CanvasScaler), typeof(GraphicRaycaster));
        instancia = objeto.AddComponent<TiendaEntreEscenas>();
        instancia.lienzo = objeto.GetComponent<Canvas>();
        instancia.escalador = objeto.GetComponent<CanvasScaler>();
        instancia.lienzo.renderMode = RenderMode.ScreenSpaceOverlay;
        instancia.lienzo.sortingOrder = 100;
        DontDestroyOnLoad(objeto);
        return instancia;
    }

    public static void Registrar(MainMenuManager menu)
    {
        if (menu == null || menu.tiendaPanel == null) return;
        TiendaEntreEscenas control = Obtener();
        if (control.tienda != null)
        {
            if (menu.tiendaPanel != control.tienda)
            {
                menu.tiendaPanel.SetActive(false);
                Destroy(menu.tiendaPanel);
                menu.tiendaPanel = control.tienda;
            }
            return;
        }
        control.tienda = menu.tiendaPanel;
        control.tienda.SetActive(false);
        Canvas original = control.tienda.GetComponentInParent<Canvas>();
        CanvasScaler configuracion = original != null ? original.rootCanvas.GetComponent<CanvasScaler>() : null;
        if (configuracion != null)
        {
            control.escalador.uiScaleMode = configuracion.uiScaleMode;
            control.escalador.referenceResolution = configuracion.referenceResolution;
            control.escalador.screenMatchMode = configuracion.screenMatchMode;
            control.escalador.matchWidthOrHeight = configuracion.matchWidthOrHeight;
            control.escalador.referencePixelsPerUnit = configuracion.referencePixelsPerUnit;
            control.escalador.scaleFactor = configuracion.scaleFactor;
        }
        if (original != null)
        {
            control.lienzo.targetDisplay = original.targetDisplay;
            control.lienzo.pixelPerfect = original.pixelPerfect;
            control.lienzo.additionalShaderChannels = original.additionalShaderChannels;
            control.lienzo.sortingOrder = Mathf.Max(100, original.sortingOrder + 1);
        }
        RectTransform rect = (RectTransform)control.tienda.transform;
        Vector2 minimo = rect.anchorMin, maximo = rect.anchorMax, tamano = rect.sizeDelta, pivote = rect.pivot;
        Vector3 posicion = rect.anchoredPosition3D, escala = rect.localScale;
        Quaternion rotacion = rect.localRotation;
        rect.SetParent(control.transform, false);
        rect.anchorMin = minimo; rect.anchorMax = maximo; rect.sizeDelta = tamano; rect.pivot = pivote;
        rect.anchoredPosition3D = posicion; rect.localScale = escala; rect.localRotation = rotacion;
#if UNITY_ANDROID
        control.gameObject.AddComponent<AdaptacionInterfazAndroid>().Configurar(control.lienzo);
#endif
        foreach (Button boton in control.tienda.GetComponentsInChildren<Button>(true))
            if (boton.name == "BotonRegresar" || boton.name == "BtnVolver")
            {
                Button.ButtonClickedEvent evento = Eventos(boton);
                // El regreso anterior apuntaba al manager de MainMenu, que se descarga.
                // Desactivar esa llamada solo en esta instancia; el regreso lo gestiona el contexto.
                for (int i = 0; i < evento.GetPersistentEventCount(); i++)
                    evento.SetPersistentListenerState(i, UnityEventCallState.Off);
                evento.AddListener(control.Cerrar);
            }
    }

    private static Button.ButtonClickedEvent Eventos(Button boton)
    {
        var arcade = boton.GetComponent<BotonArcadeMenuUI>();
        if (arcade != null) return arcade.EventosClick;
        var animado = boton.GetComponent<BotonAnimadoUI>();
        return animado != null ? animado.EventosClick : boton.onClick;
    }

    private static void AlCargarEscena(Scene escena, LoadSceneMode modo)
    {
        if (PreparandoPlantilla && escena.name == "MainMenu")
        {
            // La tienda ya fue extraida en Awake; nada del menu auxiliar llega a Start/render.
            foreach (GameObject raiz in escena.GetRootGameObjects()) raiz.SetActive(false);
            return;
        }
        if (instancia != null && instancia.abierta && modo == LoadSceneMode.Single &&
            escena != instancia.escenaOrigen) instancia.Cerrar();
        if (escena.name == "MainMenu") return;
        foreach (GameObject raiz in escena.GetRootGameObjects())
        foreach (Button boton in raiz.GetComponentsInChildren<Button>(true))
        {
            if (boton.name.IndexOf("Tienda", System.StringComparison.OrdinalIgnoreCase) < 0 ||
                boton.GetComponentInParent<TiendaUI>(true) != null) continue;
            Button.ButtonClickedEvent evento = Eventos(boton);
            // Conservar cualquier conexion de escena que ya sea funcional.
            if (evento.GetPersistentEventCount() != 0) continue;
            GameObject acceso = boton.gameObject;
            evento.AddListener(() => Abrir(acceso));
        }
    }

    public static void Abrir(GameObject acceso)
    {
        if (acceso == null || Abierta) return;
        TiendaEntreEscenas control = Obtener();
        control.escenaOrigen = acceso.scene;
        control.escalaOrigen = Time.timeScale;
        control.seleccionOrigen = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
        Transform panel = acceso.transform;
        while (panel.parent != null && !panel.name.StartsWith("Panel", System.StringComparison.OrdinalIgnoreCase))
            panel = panel.parent;
        control.origen = panel.GetComponent<CanvasGroup>();
        control.grupoCreado = control.origen == null;
        if (control.grupoCreado) control.origen = panel.gameObject.AddComponent<CanvasGroup>();
        control.alfaOrigen = control.origen.alpha;
        control.interactuableOrigen = control.origen.interactable;
        control.raycastsOrigen = control.origen.blocksRaycasts;
        control.origen.alpha = 0f;
        control.origen.interactable = control.origen.blocksRaycasts = false;
        control.abierta = true;
        if (acceso.scene.name != "MainMenu") Time.timeScale = 0f;
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
        if (control.tienda != null) control.tienda.SetActive(true);
        else control.StartCoroutine(control.CargarOriginal());
    }

    private IEnumerator CargarOriginal()
    {
        // Soporte para Play iniciado directamente en una isla: nunca descargar el nivel.
        if (!Application.CanStreamedLevelBeLoaded("MainMenu"))
        {
            Debug.LogError("La tienda requiere MainMenu habilitada en Build Profiles.");
            Cerrar();
            yield break;
        }
        PreparandoPlantilla = true;
        AsyncOperation carga = OMalley.Monitoring.RuntimeMonitor.LoadSceneAsync("MainMenu", LoadSceneMode.Additive);
        if (carga != null) yield return carga;
        Scene auxiliar = SceneManager.GetSceneByName("MainMenu");
        if (auxiliar.IsValid() && auxiliar.isLoaded)
            yield return SceneManager.UnloadSceneAsync(auxiliar);
        PreparandoPlantilla = false;
        if (tienda != null && abierta) tienda.SetActive(true);
        else
        {
            Debug.LogError("No se encontro la tienda original en MainMenu.");
            Cerrar();
        }
    }

    private void Cerrar()
    {
        if (!abierta) return;
        if (tienda != null) tienda.SetActive(false);
        abierta = false;
        if (origen != null)
        {
            origen.alpha = alfaOrigen;
            origen.interactable = interactuableOrigen;
            origen.blocksRaycasts = raycastsOrigen;
            if (grupoCreado) Destroy(origen);
        }
        if (escenaOrigen.isLoaded) Time.timeScale = escalaOrigen;
        if (EventSystem.current != null && seleccionOrigen != null && seleccionOrigen.activeInHierarchy)
            EventSystem.current.SetSelectedGameObject(seleccionOrigen);
        origen = null;
        seleccionOrigen = null;
    }
}
