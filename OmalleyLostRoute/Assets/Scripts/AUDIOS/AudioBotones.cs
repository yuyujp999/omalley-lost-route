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
    private Selectable[] seleccionables = new Selectable[64];
    private readonly Dictionary<Button, Button.ButtonClickedEvent> enlaces =
        new Dictionary<Button, Button.ButtonClickedEvent>();
    private readonly List<Button> retirar = new List<Button>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ReiniciarEstado() { instancia = null; }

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
            if (par.Key == null || !par.Key.IsActive() || par.Key.onClick != par.Value)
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
            if (boton == null || !boton.IsActive() || enlaces.ContainsKey(boton)) continue;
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
            instancia.fuente.PlayOneShot(instancia.sonido);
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
