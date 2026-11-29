#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Genera automáticamente una interfaz básica para la pantalla de inicio
/// (Canvas + fondo + título + botones), similar al mockup del GDD:
/// INICIAR JUEGO / TIENDA / AJUSTES / SALIR.
///
/// Cómo usarlo:
/// 1. Coloca este script dentro de una carpeta llamada "Editor" en tu
///    proyecto (por ejemplo: Assets/Editor/MenuUIBuilder.cs). Debe estar
///    en una carpeta "Editor" o Unity no lo reconocerá como herramienta
///    del editor.
/// 2. Abre o crea la escena donde quieres el menú (por ejemplo "MainMenu").
/// 3. En la barra de menú de Unity ve a: Tools > O'Malley > Crear Menú Principal.
/// 4. Se generará toda la jerarquía en la escena, ya conectada al script
///    MainMenuManager.cs (colócalo antes en Assets/Scripts/Managers).
/// 5. Solo falta que reemplaces el color de fondo por tu sprite/imagen final
///    y ajustes textos, fuentes y colores a tu gusto.
/// </summary>
public static class MenuUIBuilder
{
    [MenuItem("Tools/O'Malley/Crear Menú Principal")]
    public static void CrearMenuPrincipal()
    {
        // --- Canvas ---
        GameObject canvasGO = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        Canvas canvas = canvasGO.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasGO.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080, 1920);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        // --- EventSystem (necesario para que los botones respondan) ---
        if (Object.FindAnyObjectByType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            new GameObject("EventSystem",
                typeof(UnityEngine.EventSystems.EventSystem),
                typeof(UnityEngine.EventSystems.StandaloneInputModule));
        }

        // --- Fondo ---
        GameObject fondoGO = CrearImagenFullScreen("Fondo", canvasGO.transform, new Color(0.13f, 0.35f, 0.45f));

        // --- Panel Menú Principal ---
        GameObject panelMenu = new GameObject("PanelMenuPrincipal", typeof(RectTransform));
        panelMenu.transform.SetParent(canvasGO.transform, false);
        StretchFull(panelMenu.GetComponent<RectTransform>());

        // --- Título ---
        GameObject titulo = CrearTexto("Titulo", panelMenu.transform, "O'MALLEY: LOST ROUTE", 64,
            new Vector2(0.5f, 0.8f), new Vector2(0.5f, 0.8f), new Vector2(900, 150));

        // --- Botones ---
        float startY = 0.55f;
        float spacing = 0.12f;

        GameObject btnIniciar = CrearBoton("BtnIniciarJuego", panelMenu.transform, "INICIAR JUEGO", startY);
        GameObject btnTienda = CrearBoton("BtnTienda", panelMenu.transform, "TIENDA", startY - spacing);
        GameObject btnAjustes = CrearBoton("BtnAjustes", panelMenu.transform, "AJUSTES", startY - spacing * 2);
        GameObject btnMapa = CrearBoton("BtnMapa", panelMenu.transform, "MAPA", startY - spacing * 3);
        GameObject btnSalir = CrearBoton("BtnSalir", panelMenu.transform, "SALIR", startY - spacing * 4);

        // --- Paneles secundarios vacíos (Tienda / Ajustes / Mapa) ---
        GameObject panelTienda = CrearPanelSecundario("PanelTienda", canvasGO.transform, "TIENDA");
        GameObject panelAjustes = CrearPanelSecundario("PanelAjustes", canvasGO.transform, "AJUSTES");
        GameObject panelMapa = CrearPanelSecundario("PanelMapa", canvasGO.transform, "MAPA");

        // --- MenuManager ---
        GameObject managerGO = new GameObject("MenuManager");
        var managerType = System.Type.GetType("MainMenuManager, Assembly-CSharp");
        if (managerType != null)
        {
            var manager = managerGO.AddComponent(managerType);
            SetField(manager, "tiendaPanel", panelTienda);
            SetField(manager, "ajustesPanel", panelAjustes);
            SetField(manager, "mapaPanel", panelMapa);
            SetField(manager, "menuPrincipalPanel", panelMenu);

            HookButton(btnIniciar, manager, "IniciarJuego");
            HookButton(btnTienda, manager, "AbrirTienda");
            HookButton(btnAjustes, manager, "AbrirAjustes");
            HookButton(btnMapa, manager, "AbrirMapa");
            HookButton(btnSalir, manager, "SalirDelJuego");
        }
        else
        {
            Debug.LogWarning("No se encontró el script MainMenuManager.cs. " +
                "Créalo primero (en Assets/Scripts/Managers) y vuelve a ejecutar esta herramienta " +
                "para que los botones queden conectados automáticamente.");
        }

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Selection.activeGameObject = canvasGO;
        Debug.Log("Menú principal generado correctamente.");
    }

    // ---------- Helpers ----------

    private static GameObject CrearImagenFullScreen(string nombre, Transform padre, Color color)
    {
        GameObject go = new GameObject(nombre, typeof(Image));
        go.transform.SetParent(padre, false);
        StretchFull(go.GetComponent<RectTransform>());
        go.GetComponent<Image>().color = color;
        return go;
    }

    private static void StretchFull(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    private static GameObject CrearTexto(string nombre, Transform padre, string texto, int tamano,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 size)
    {
        GameObject go = new GameObject(nombre, typeof(TextMeshProUGUI));
        go.transform.SetParent(padre, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.sizeDelta = size;
        rt.anchoredPosition = Vector2.zero;

        TextMeshProUGUI tmp = go.GetComponent<TextMeshProUGUI>();
        tmp.text = texto;
        tmp.fontSize = tamano;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;
        return go;
    }

    private static GameObject CrearBoton(string nombre, Transform padre, string texto, float posY)
    {
        GameObject go = new GameObject(nombre, typeof(Image), typeof(Button));
        go.transform.SetParent(padre, false);
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, posY);
        rt.anchorMax = new Vector2(0.5f, posY);
        rt.sizeDelta = new Vector2(500, 110);
        rt.anchoredPosition = Vector2.zero;
        go.GetComponent<Image>().color = new Color(0.55f, 0.32f, 0.12f);

        GameObject textoGO = new GameObject("Text", typeof(TextMeshProUGUI));
        textoGO.transform.SetParent(go.transform, false);
        RectTransform textRt = textoGO.GetComponent<RectTransform>();
        StretchFull(textRt);
        TextMeshProUGUI tmp = textoGO.GetComponent<TextMeshProUGUI>();
        tmp.text = texto;
        tmp.fontSize = 40;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;

        return go;
    }

    private static GameObject CrearPanelSecundario(string nombre, Transform padre, string tituloTexto)
    {
        GameObject panel = CrearImagenFullScreen(nombre, padre, new Color(0.1f, 0.1f, 0.1f, 0.9f));
        CrearTexto("Titulo", panel.transform, tituloTexto, 56,
            new Vector2(0.5f, 0.85f), new Vector2(0.5f, 0.85f), new Vector2(600, 120));

        GameObject btnVolver = CrearBoton("BtnVolver", panel.transform, "VOLVER", 0.1f);
        var managerType = System.Type.GetType("MainMenuManager, Assembly-CSharp");
        // El evento VolverAlMenu se conecta después de crear el MenuManager,
        // por eso aquí solo dejamos el botón listo con su nombre reconocible.
        btnVolver.name = "BtnVolver";

        panel.SetActive(false);
        return panel;
    }

    private static void HookButton(GameObject boton, Component target, string metodo)
    {
        Button btn = boton.GetComponent<Button>();
        UnityEditor.Events.UnityEventTools.AddPersistentListener(
            btn.onClick,
            System.Delegate.CreateDelegate(typeof(UnityEngine.Events.UnityAction), target, metodo) as UnityEngine.Events.UnityAction);
    }

    private static void SetField(Component obj, string fieldName, Object value)
    {
        var field = obj.GetType().GetField(fieldName);
        if (field != null)
            field.SetValue(obj, value);
    }
}
#endif
