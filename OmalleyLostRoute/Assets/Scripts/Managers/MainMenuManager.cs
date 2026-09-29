using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Controlador del menú principal de O'Malley: Lost Route.
/// </summary>
public class MainMenuManager : MonoBehaviour
{
    [Header("Nombres de escenas")]
    public string gameSceneName = "IslaTropical";
    public string mapSceneOrPanelName = "MapaSelector";

    [Header("Paneles de UI")]
    public GameObject tiendaPanel;
    public GameObject ajustesPanel;
    public GameObject mapaPanel;
    public GameObject menuPrincipalPanel;

    /// <summary>
    /// Botón "INICIAR JUEGO".
    /// </summary>
    public void IniciarJuego()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    /// <summary>
    /// Botón "TIENDA".
    /// </summary>
    public void AbrirTienda()
    {
        TogglePanel(tiendaPanel, true);
    }

    /// <summary>
    /// Botón "AJUSTES".
    /// </summary>
    public void AbrirAjustes()
    {
        TogglePanel(ajustesPanel, true);
    }

    /// <summary>
    /// Botón "MAPA".
    /// </summary>
    public void AbrirMapa()
    {
        TogglePanel(mapaPanel, true);
    }

    /// <summary>
    /// Botón "VOLVER".
    /// </summary>
    public void VolverAlMenu()
    {
        TogglePanel(tiendaPanel, false);
        TogglePanel(ajustesPanel, false);
        TogglePanel(mapaPanel, false);
        TogglePanel(menuPrincipalPanel, true);
    }

    /// <summary>
    /// Botón "SALIR".
    /// </summary>
    public void SalirDelJuego()
    {
        Debug.Log("Saliendo del juego...");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private void TogglePanel(GameObject panel, bool activo)
    {
        if (panel != null)
        {
            panel.SetActive(activo);
        }
    }
}