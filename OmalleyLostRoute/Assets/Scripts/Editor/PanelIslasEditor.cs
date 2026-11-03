using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Solo se compila en el editor. La UI creada se guarda como objetos normales de escena.
[InitializeOnLoad]
public static class PanelIslasEditor
{
    static PanelIslasEditor()
    {
        EditorSceneManager.sceneOpened += AlAbrirEscena;
        EditorApplication.delayCall += PrepararEscenaAbierta;
    }

    private static void AlAbrirEscena(Scene escena, OpenSceneMode modo)
    {
        Preparar(escena, false);
    }

    private static void PrepararEscenaAbierta()
    {
        for (int i = 0; i < SceneManager.sceneCount; i++)
            Preparar(SceneManager.GetSceneAt(i), false);
    }

    [MenuItem("Tools/O'Malley/Editar Panel de Islas")]
    private static void Mostrar()
    {
        Preparar(SceneManager.GetActiveScene(), true);
    }

    private static void Preparar(Scene escena, bool seleccionar)
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || !escena.isLoaded ||
            escena.path != "Assets/ESCENAS/MainMenu.unity") return;

        MainMenuManager manager = null;
        foreach (GameObject raiz in escena.GetRootGameObjects())
        {
            manager = raiz.GetComponentInChildren<MainMenuManager>(true);
            if (manager != null) break;
        }
        if (manager == null || manager.menuPrincipalPanel == null ||
            manager.textoReferencia == null) return;

        Transform padre = manager.menuPrincipalPanel.transform.parent;
        Transform panel = padre.Find("PanelSeleccionIslas");
        bool creado = panel == null;
        var constructor = manager.gameObject.AddComponent<SelectorIslasUI>();
        try
        {
            constructor.PrepararPanelEdicion(manager.menuPrincipalPanel,
                manager.imagenIslas, manager.imagenIslasSeleccionada,
                manager.pergaminoIslas, manager.textoReferencia.font);
            constructor.ConfigurarFondoVideo(manager.ajustesPanel);
        }
        finally
        {
            Object.DestroyImmediate(constructor);
        }
        panel = padre.Find("PanelSeleccionIslas");
        if (creado)
        {
            Undo.RegisterCreatedObjectUndo(panel.gameObject, "Preparar Panel de Islas");
            panel.gameObject.SetActive(true);
        }
        EditorSceneManager.MarkSceneDirty(escena);
        if (!seleccionar) return;
        Undo.RecordObject(panel.gameObject, "Mostrar Panel de Islas");
        panel.gameObject.SetActive(true);
        Selection.activeGameObject = panel.gameObject;
        EditorSceneManager.MarkSceneDirty(escena);
        SceneView.RepaintAll();
    }
}
