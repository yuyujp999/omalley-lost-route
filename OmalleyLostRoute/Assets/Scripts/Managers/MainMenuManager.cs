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
    public GameObject creditosPanel;

    private void Awake()
    {
        TogglePanel(creditosPanel, false);
    }

    public void AbrirCreditos()
    {
        if (creditosPanel == null)
        {
            return;
        }

        TogglePanel(menuPrincipalPanel, false);
        TogglePanel(creditosPanel, true);
    }

    /// <summary>
    /// Botón "INICIAR JUEGO".
    /// </summary>
    public void IniciarJuego()
    {
        ControladorCarga.CargarEscena(gameSceneName);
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
        TogglePanel(creditosPanel, false);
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
