using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>Construye solo la UI nueva, con recursos referenciados desde MainMenu.</summary>
public class SelectorIslasUI : MonoBehaviour
{
    private readonly Button[] botonesIslas = new Button[3];
    private readonly TMP_Text[] etiquetasIslas = new TMP_Text[3];
    private static readonly string[] nombresIslas = { "ISLA TROPICAL", "ISLA PIRATA", "ISLA TESORO" };
    private GameObject panel;
    private GameObject menu;
    private Button acceso;
    private Button primeraIsla;
    private TMP_FontAsset fuente;
    private Sprite normal;
    private Sprite seleccionado;

    private void OnEnable()
    {
        ActualizarVisibilidad();
    }

    private void ActualizarVisibilidad()
    {
        bool desbloqueado = ProgresoIslas.TodasCompletadas;
        if (acceso != null)
        {
            if (!desbloqueado && EventSystem.current != null &&
                EventSystem.current.currentSelectedGameObject == acceso.gameObject)
                EventSystem.current.SetSelectedGameObject(null);
            acceso.interactable = desbloqueado;
            acceso.gameObject.SetActive(desbloqueado);
        }
        if (!desbloqueado && panel != null && panel.activeSelf)
        {
            panel.SetActive(false);
            if (menu != null) menu.SetActive(true);
        }
    }

    public void Configurar(GameObject menuPrincipal, RectTransform creditos,
        Sprite naranja, Sprite verde, Sprite pergamino, TMP_FontAsset font)
    {
        // Awake puede encontrar un componente ya conectado en el Inspector.
        if (panel != null) return;
        menu = menuPrincipal;
        fuente = font;
        normal = naranja;
        seleccionado = verde;
        // Reutilizar el boton colocado en el editor y respetar su RectTransform.
        Transform existente = creditos.parent.Find("BtnIslas");
        if (existente != null)
        {
            acceso = existente.GetComponent<Button>();
            BotonArcadeMenuUI efecto = existente.GetComponent<BotonArcadeMenuUI>();
            // El controlador conserva el evento original al habilitarse.
            // Registrar alli evita perder la accion al volver del selector.
            if (efecto != null) efecto.EventosClick.AddListener(Abrir);
            else acceso.onClick.AddListener(Abrir);
        }
        else
        {
            acceso = CrearBoton("BtnIslas", creditos.parent, "", Abrir);
            RectTransform rect = (RectTransform)acceso.transform;
            rect.anchorMin = creditos.anchorMin;
            rect.anchorMax = creditos.anchorMax;
            rect.pivot = creditos.pivot;
            rect.sizeDelta = creditos.sizeDelta;
            // Mismos anchors que Creditos: conservar la alineacion al escalar el Canvas.
            const float separacion = 12f;
            rect.anchoredPosition = creditos.anchoredPosition -
                new Vector2(creditos.rect.width * creditos.localScale.x + separacion, 0f);
            rect.localScale = creditos.localScale;
        }
        ActualizarVisibilidad();

        panel = new GameObject("PanelSeleccionIslas", typeof(RectTransform), typeof(Image));
        // Construir oculto: ningun hijo debe habilitarse antes de abrir el selector.
        panel.SetActive(false);
        panel.transform.SetParent(menu.transform.parent, false);
        RectTransform fondo = (RectTransform)panel.transform;
        fondo.anchorMin = Vector2.zero;
        fondo.anchorMax = Vector2.one;
        fondo.sizeDelta = Vector2.zero;
        panel.GetComponent<Image>().color = new Color(0.025f, 0.09f, 0.08f, 0.96f);

        var papel = new GameObject("Pergamino", typeof(RectTransform), typeof(Image));
        papel.transform.SetParent(panel.transform, false);
        RectTransform papelRect = (RectTransform)papel.transform;
        papelRect.anchorMin = new Vector2(0.18f, 0.08f);
        papelRect.anchorMax = new Vector2(0.82f, 0.92f);
        papelRect.sizeDelta = Vector2.zero;
        papel.GetComponent<Image>().sprite = pergamino;
        CrearTexto(papel.transform, "ELIGE TU ISLA", new Vector2(0.5f, 0.83f), new Vector2(600, 70), 44);
        for (int i = 0; i < nombresIslas.Length; i++)
        {
            string destino = ProgresoIslas.Escenas[i];
            Button boton = CrearBoton(nombresIslas[i], papel.transform, "", () => Elegir(destino));
            botonesIslas[i] = boton;
            RectTransform isla = (RectTransform)boton.transform;
            isla.anchorMin = isla.anchorMax = new Vector2(0.25f + i * 0.25f, 0.53f);
            isla.sizeDelta = new Vector2(175, 175);
            etiquetasIslas[i] = CrearTexto(papel.transform, nombresIslas[i], new Vector2(0.25f + i * 0.25f, 0.35f), new Vector2(240, 65), 25);
            if (i == 0) primeraIsla = boton;
        }
        Button cerrar = CrearBoton("Cerrar", papel.transform, "VOLVER AL MENÚ", Cerrar);
        cerrar.image.sprite = null;
        cerrar.transition = Selectable.Transition.ColorTint;
        cerrar.image.color = new Color(0.22f, 0.12f, 0.055f);
        RectTransform volver = (RectTransform)cerrar.transform;
        volver.anchorMin = volver.anchorMax = new Vector2(0.5f, 0.2f);
        volver.sizeDelta = new Vector2(340, 65);
        panel.SetActive(false);
        ActualizarEstadoIslas();
    }

    private void ActualizarEstadoIslas()
    {
        int completadas = ProgresoIslas.Completadas;
        for (int i = 0; i < botonesIslas.Length; i++)
        {
            bool completada = (completadas & (1 << i)) != 0;
            bool disponible = ProgresoIslas.EstaDesbloqueada(ProgresoIslas.Escenas[i]);
            botonesIslas[i].interactable = disponible;
            etiquetasIslas[i].text = nombresIslas[i] + "\n" +
                (completada ? "COMPLETADA" : disponible ? "DISPONIBLE" : "BLOQUEADA");
        }
    }

    private Button CrearBoton(string nombre, Transform padre, string texto, UnityAction accion)
    {
        var objeto = new GameObject(nombre, typeof(RectTransform), typeof(Image), typeof(Button));
        objeto.transform.SetParent(padre, false);
        Image imagen = objeto.GetComponent<Image>();
        imagen.sprite = normal;
        imagen.preserveAspect = true;
        Button boton = objeto.GetComponent<Button>();
        boton.targetGraphic = imagen;
        boton.transition = Selectable.Transition.SpriteSwap;
        boton.spriteState = new SpriteState { highlightedSprite = seleccionado,
            selectedSprite = seleccionado, pressedSprite = seleccionado };
        boton.onClick.AddListener(accion);
        if (!string.IsNullOrEmpty(texto))
        {
            TextMeshProUGUI etiqueta = CrearTexto(objeto.transform, texto, new Vector2(0.5f, 0.5f), new Vector2(320, 60), 28);
            etiqueta.color = new Color(1f, 0.87f, 0.58f);
        }
        return boton;
    }

    private TextMeshProUGUI CrearTexto(Transform padre, string texto, Vector2 ancla, Vector2 tamano, float puntos)
    {
        var objeto = new GameObject(texto, typeof(RectTransform), typeof(TextMeshProUGUI));
        objeto.transform.SetParent(padre, false);
        var etiqueta = objeto.GetComponent<TextMeshProUGUI>();
        etiqueta.font = fuente;
        etiqueta.text = texto;
        etiqueta.fontSize = puntos;
        etiqueta.alignment = TextAlignmentOptions.Center;
        etiqueta.color = new Color(0.22f, 0.12f, 0.055f);
        etiqueta.raycastTarget = false;
        etiqueta.rectTransform.anchorMin = etiqueta.rectTransform.anchorMax = ancla;
        etiqueta.rectTransform.sizeDelta = tamano;
        return etiqueta;
    }

    public void Abrir()
    {
        ActualizarVisibilidad();
        if (!ProgresoIslas.TodasCompletadas) return;
        if (panel == null) return;
        ActualizarEstadoIslas();
        menu.SetActive(false);
        panel.SetActive(true);
        panel.transform.SetAsLastSibling();
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(
            EntradaMando.Conectado ? primeraIsla.gameObject : null);
    }

    public void Cerrar()
    {
        panel.SetActive(false);
        menu.SetActive(true);
        if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(
            EntradaMando.Conectado ? acceso.gameObject : null);
    }

    private void Elegir(string escena)
    {
        if (ProgresoIslas.TodasCompletadas && ProgresoIslas.EstaDesbloqueada(escena))
            ControladorCarga.CargarEscena(escena);
    }
}
