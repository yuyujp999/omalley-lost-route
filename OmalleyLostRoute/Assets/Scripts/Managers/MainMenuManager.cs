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

    [Header("Selector de islas (recursos existentes)")]
    public RectTransform botonCreditos;
    public Sprite imagenIslas;
    public Sprite imagenIslasSeleccionada;
    public Sprite pergaminoIslas;
    public TMPro.TMP_Text textoReferencia;

    private void Awake()
    {
        Time.timeScale = 1f;
        TogglePanel(creditosPanel, false);
        ConectarRegreso(tiendaPanel);
        ConectarRegreso(ajustesPanel);
        if (menuPrincipalPanel != null && botonCreditos != null && imagenIslas != null &&
            imagenIslasSeleccionada != null && textoReferencia != null)
        {
            gameObject.AddComponent<SelectorIslasUI>().Configurar(menuPrincipalPanel, botonCreditos,
                imagenIslas, imagenIslasSeleccionada, pergaminoIslas, textoReferencia.font);
        }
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
        ControladorCarga.CargarEscena(ProgresoIslas.EscenaParaJugar);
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

    // Estos dos botones existentes no tenian ningun OnClick en MainMenu.
    private void ConectarRegreso(GameObject panel)
    {
        if (panel == null) return;
        foreach (UnityEngine.UI.Button boton in panel.GetComponentsInChildren<UnityEngine.UI.Button>(true))
        {
            if (boton.name != "BtnVolver") continue;
            BotonAnimadoUI efecto = boton.GetComponent<BotonAnimadoUI>();
            var eventos = efecto != null ? efecto.EventosClick : boton.onClick;
            if (eventos.GetPersistentEventCount() == 0) eventos.AddListener(VolverAlMenu);
        }
    }

    private void TogglePanel(GameObject panel, bool activo)
    {
        if (panel != null)
        {
            panel.SetActive(activo);
        }
    }
}
