using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Un solo reproductor para todos los Button, incluidos los creados en Play Mode.
[DefaultExecutionOrder(-1000)]
public sealed class AudioBotones : MonoBehaviour
{
    [SerializeField] private AudioClip sonido;
    [SerializeField, Range(0f, 1f)] private float volumen = 0.18f;
    private static AudioBotones instancia;
    private AudioSource fuente;
    [SerializeField] private AudioClip sonidoNavegacion;
    [SerializeField, Range(0f, 1f)] private float volumenNavegacion = 0.18f;
    private AudioSource fuenteNavegacion;
    private int ultimoFrameClick = -1;
    private int ultimoFrameNavegacion = -1;

    public static void ReproducirNavegacion()
    {
        if (instancia == null || instancia.fuenteNavegacion == null ||
            instancia.ultimoFrameClick == Time.frameCount || instancia.ultimoFrameNavegacion == Time.frameCount) return;
        instancia.ultimoFrameNavegacion = Time.frameCount;
        instancia.fuenteNavegacion.Play();
    }
    private static readonly HashSet<Button> sinClick = new HashSet<Button>();

    // Los controles de previsualizacion tienen su propio sonido de navegacion.
    public static void ExcluirClick(Button boton)
    {
        if (boton == null) return;
        sinClick.Add(boton);
        if (instancia != null && instancia.enlaces.TryGetValue(boton, out var evento))
        {
            evento.RemoveListener(Reproducir);
            instancia.enlaces.Remove(boton);
        }
    }

    public static void RestaurarClick(Button boton) { sinClick.Remove(boton); }
    private Selectable[] seleccionables = new Selectable[64];
    private readonly Dictionary<Button, Button.ButtonClickedEvent> enlaces =
        new Dictionary<Button, Button.ButtonClickedEvent>();
    private readonly List<Button> retirar = new List<Button>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ReiniciarEstado() { instancia = null; sinClick.Clear(); }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Inicializar()
    {
        if (instancia != null) return;
        var prefab = Resources.Load<AudioBotones>("AudioBotones");
        if (prefab != null) Instantiate(prefab);
        else Debug.LogError("Falta Resources/AudioBotones.prefab para el sonido de botones.");
    }

    private void Awake()
    {
        if (instancia != null && instancia != this)
        {
            Destroy(gameObject);
            return;
        }
        instancia = this;
        DontDestroyOnLoad(gameObject);
        fuente = gameObject.AddComponent<AudioSource>();
        fuente.playOnAwake = false;
        fuente.loop = false;
        fuente.spatialBlend = 0f;
        fuente.dopplerLevel = 0f;
        fuente.ignoreListenerPause = true;
        fuente.volume = volumen;
        if (sonidoNavegacion != null)
        {
            sonidoNavegacion.LoadAudioData();
            fuenteNavegacion = gameObject.AddComponent<AudioSource>();
            fuenteNavegacion.playOnAwake = false;
            fuenteNavegacion.loop = false;
            fuenteNavegacion.spatialBlend = 0f;
            fuenteNavegacion.dopplerLevel = 0f;
            fuenteNavegacion.ignoreListenerPause = true;
            fuenteNavegacion.clip = sonidoNavegacion;
            fuenteNavegacion.volume = volumenNavegacion;
        }
    }

    private void OnEnable()
    {
        if (instancia != this) return;
        SceneManager.sceneLoaded += EscenaCargada;
        Canvas.preWillRenderCanvases += ActualizarBotones;
    }

    private void EscenaCargada(Scene escena, LoadSceneMode modo) { ActualizarBotones(); }
    private void Update() { ActualizarBotones(); }

    private void ActualizarBotones()
    {
        if (instancia != this) return;
        retirar.Clear();
        foreach (var par in enlaces)
        {
            // Los botones arcade sustituyen/restauran onClick al abrir/cerrar paneles.
            // Retirar solo nuestro listener del evento anterior evita dobles sonidos.
            if (par.Key == null || sinClick.Contains(par.Key) || !par.Key.IsActive() || par.Key.onClick != par.Value)
            {
                par.Value.RemoveListener(Reproducir);
                retirar.Add(par.Key);
            }
        }
        foreach (var boton in retirar) enlaces.Remove(boton);

        if (seleccionables.Length < Selectable.allSelectableCount)
            seleccionables = new Selectable[Selectable.allSelectableCount * 2];
        int cantidad = Selectable.AllSelectablesNoAlloc(seleccionables);
        for (int i = 0; i < cantidad; i++)
        {
            var boton = seleccionables[i] as Button;
            if (boton == null || !boton.IsActive() || sinClick.Contains(boton) || enlaces.ContainsKey(boton)) continue;
            enlaces.Add(boton, boton.onClick);
            boton.onClick.AddListener(Reproducir);
        }
        // El buffer reutilizable no debe retener objetos de escenas descargadas.
        System.Array.Clear(seleccionables, 0, seleccionables.Length);
    }

    private static void Reproducir()
    {
        // Listener estatico: sigue siendo valido si una accion anterior cierra el
        // panel o carga otra escena dentro del mismo onClick. Button valida la entrada.
        if (instancia != null && instancia.fuente != null && instancia.sonido != null)
        {
            instancia.ultimoFrameClick = Time.frameCount;
            if (instancia.fuenteNavegacion != null) instancia.fuenteNavegacion.Stop();
            instancia.fuente.PlayOneShot(instancia.sonido);
        }
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= EscenaCargada;
        Canvas.preWillRenderCanvases -= ActualizarBotones;
        foreach (var par in enlaces) par.Value.RemoveListener(Reproducir);
        enlaces.Clear();
    }

    private void OnDestroy()
    {
        if (instancia == this) instancia = null;
    }
}
