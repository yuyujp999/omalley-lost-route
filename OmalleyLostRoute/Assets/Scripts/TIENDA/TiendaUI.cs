using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>Solo conecta las imagenes y botones existentes de PanelTienda.</summary>
[DisallowMultipleComponent]
public sealed class TiendaUI : MonoBehaviour
{
    [Serializable]
    public sealed class Tarjeta
    {
        public BotonArcadeMenuUI seleccion;
        public BotonArcadeMenuUI accion;
        public Sprite personaje;
        public Sprite descripcion;
        public Sprite precio;
        public Rect contenidoVisible;
    }

    public Tarjeta[] tarjetas;
    public Image personajeVistaPrevia;
    public Image bannerDescripcion;
    public TMP_Text textoMonedas;
    public Sprite equipar;
    public Sprite equipado;
    public AlineacionVistaPreviaUI alineacionVistaPrevia;
    public AvisoMonedasUI avisoMonedas;

    [Header("Sonido de cambio de outfit")]
    [SerializeField] private AudioClip sonidoNavegacion;
    [SerializeField, Range(0f, 1f)] private float volumenNavegacion = 0.18f;
    private AudioSource audioNavegacion;
    private bool silenciarNavegacion = true;
    private GameObject ultimoFoco;

    private void Awake()
    {
        if (sonidoNavegacion == null) return;
        sonidoNavegacion.LoadAudioData();
        audioNavegacion = gameObject.AddComponent<AudioSource>();
        audioNavegacion.playOnAwake = false;
        audioNavegacion.loop = false;
        audioNavegacion.spatialBlend = 0f;
        audioNavegacion.dopplerLevel = 0f;
        audioNavegacion.ignoreListenerPause = true;
        audioNavegacion.clip = sonidoNavegacion;
        audioNavegacion.volume = volumenNavegacion;
    }

    private int seleccionado;
    private int ultimoEquipado = -1;
    private bool inicializado;
    private UnityAction[] seleccionar, actuar;
    private readonly float[] siguienteAccion = new float[4];

    private void Start()
    {
        if (tarjetas == null || tarjetas.Length != 4 || personajeVistaPrevia == null ||
            bannerDescripcion == null || textoMonedas == null || equipar == null || equipado == null ||
            alineacionVistaPrevia == null || avisoMonedas == null)
        {
            Debug.LogError("TiendaUI: faltan referencias de la tienda.", this);
            enabled = false;
            return;
        }
        alineacionVistaPrevia.Configurar(tarjetas[0].personaje, tarjetas[0].contenidoVisible);
        seleccionar = new UnityAction[4];
        actuar = new UnityAction[4];
        for (int i = 0; i < 4; i++)
        {
            int indice = i;
            seleccionar[i] = () => Seleccionar(indice);
            actuar[i] = () => Accionar(indice);
            tarjetas[i].seleccion.EventosClick.AddListener(seleccionar[i]);
            tarjetas[i].accion.EventosClick.AddListener(actuar[i]);
        }
        inicializado = true;
        ConfigurarClicksNavegacion(true);
        ConfigurarNavegacionOutfits();
        Seleccionar(TiendaGuardado.Leer().equipado);
        silenciarNavegacion = false;
    }

    private void OnEnable()
    {
        TiendaGuardado.Cambio += Refrescar;
        if (inicializado)
        {
            ConfigurarNavegacionOutfits();
            ultimoEquipado = -1;
            silenciarNavegacion = true;
            Refrescar();
            silenciarNavegacion = false;
        }
    }

    public void Seleccionar(int indice)
    {
        if (!inicializado || indice < 0 || indice >= 4) return;
        PrevisualizarNavegacion(indice);
        if (TiendaGuardado.Leer().Posee(indice)) TiendaGuardado.Equipar(indice);
        Refrescar();
    }

    private void MostrarVistaPrevia(int indice)
    {
        seleccionado = indice;
        personajeVistaPrevia.sprite = tarjetas[indice].personaje;
        alineacionVistaPrevia.Alinear(tarjetas[indice].contenidoVisible);
        bannerDescripcion.sprite = tarjetas[indice].descripcion;
        // Tras comprar con raton, conservar el foco en el outfit ahora visible.
        // La siguiente direccion debe partir de el, no de una tarjeta anterior.
        GameObject foco = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
        if (foco != null && foco != tarjetas[indice].seleccion.gameObject)
        {
            foreach (Tarjeta tarjeta in tarjetas)
            {
                if (foco != tarjeta.seleccion.gameObject && foco != tarjeta.accion.gameObject) continue;
                EventSystem.current.SetSelectedGameObject(tarjetas[indice].seleccion.gameObject);
                break;
            }
        }
    }

    private void PrevisualizarNavegacion(int indice)
    {
        bool cambioVisible = personajeVistaPrevia.sprite != tarjetas[indice].personaje;
        MostrarVistaPrevia(indice);
        if (cambioVisible && !silenciarNavegacion && audioNavegacion != null)
        {
            // Una sola voz: reiniciar el efecto al cambiar rapido, sin acumularlo.
            audioNavegacion.Play();
        }
    }

    private void LateUpdate()
    {
        if (!inicializado || EventSystem.current == null) return;
        GameObject foco = EventSystem.current.currentSelectedGameObject;
        if (foco == ultimoFoco) return;
        ultimoFoco = foco;
        if (foco == null) return;
        for (int i = 0; i < tarjetas.Length; i++)
        {
            if (tarjetas[i].seleccion.gameObject != foco) continue;
            // El foco de teclado/mando previsualiza; no compra ni equipa.
            PrevisualizarNavegacion(i);
            return;
        }
    }

    public Selectable OpcionNavegacionActual => inicializado
        ? tarjetas[seleccionado].seleccion.GetComponent<Button>() : null;

    public bool EsAccionSoloRaton(Selectable opcion)
    {
        if (tarjetas == null || opcion == null) return false;
        foreach (Tarjeta tarjeta in tarjetas)
            if (tarjeta.accion != null && tarjeta.accion.gameObject == opcion.gameObject) return true;
        return false;
    }

    private void ConfigurarNavegacionOutfits()
    {
        for (int i = 0; i < tarjetas.Length; i++)
        {
            Button anterior = i > 0 ? tarjetas[i - 1].seleccion.GetComponent<Button>() : null;
            Button siguiente = i + 1 < tarjetas.Length ? tarjetas[i + 1].seleccion.GetComponent<Button>() : null;
            tarjetas[i].seleccion.GetComponent<Button>().navigation = new Navigation
            {
                mode = Navigation.Mode.Explicit,
                selectOnLeft = anterior, selectOnUp = anterior,
                selectOnRight = siguiente, selectOnDown = siguiente
            };
            // None conserva clics del raton y evita que PointerDown robe el foco.
            tarjetas[i].accion.GetComponent<Button>().navigation = new Navigation { mode = Navigation.Mode.None };
        }
    }

    private void ConfigurarClicksNavegacion(bool excluir)
    {
        foreach (Tarjeta tarjeta in tarjetas)
        {
            Button boton = tarjeta.seleccion.GetComponent<Button>();
            if (excluir) AudioBotones.ExcluirClick(boton);
            else AudioBotones.RestaurarClick(boton);
        }
    }

    public void Accionar(int indice)
    {
        if (!inicializado || indice < 0 || indice >= 4) return;
        if (audioNavegacion != null) audioNavegacion.Stop();
        if (Time.unscaledTime < siguienteAccion[indice]) return;
        siguienteAccion[indice] = Time.unscaledTime + 0.4f;
        TiendaDatos datos = TiendaGuardado.Leer();
        if (datos.Posee(indice))
            TiendaGuardado.Equipar(indice);
        else if (!TiendaGuardado.Comprar(indice))
        {
            avisoMonedas.Mostrar();
            Refrescar();
            return;
        }
        // Tambien al pulsar EQUIPADO tras previsualizar otra tarjeta.
        MostrarVistaPrevia(indice);
        Refrescar();
    }

    private void Refrescar()
    {
        if (!inicializado) return;
        TiendaDatos datos = TiendaGuardado.Leer();
        if (ultimoEquipado != datos.equipado)
        {
            ultimoEquipado = datos.equipado;
            MostrarVistaPrevia(datos.equipado);
        }
        textoMonedas.text = datos.monedas.ToString();
        for (int i = 0; i < 4; i++)
        {
            tarjetas[i].accion.CambiarSprite(datos.equipado == i ? equipado :
                datos.Posee(i) ? equipar : tarjetas[i].precio);
            tarjetas[i].seleccion.resaltadoPersistente = seleccionado == i;
        }
    }

    private void OnDisable()
    {
        TiendaGuardado.Cambio -= Refrescar;
        ultimoFoco = null;
        if (audioNavegacion != null) audioNavegacion.Stop();
        if (avisoMonedas != null) avisoMonedas.Ocultar();
    }

    private void OnDestroy()
    {
        if (!inicializado) return;
        ConfigurarClicksNavegacion(false);
        for (int i = 0; i < 4; i++)
        {
            if (tarjetas[i].seleccion != null) tarjetas[i].seleccion.EventosClick.RemoveListener(seleccionar[i]);
            if (tarjetas[i].accion != null) tarjetas[i].accion.EventosClick.RemoveListener(actuar[i]);
        }
    }
}
