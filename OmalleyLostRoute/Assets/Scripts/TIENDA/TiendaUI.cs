using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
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
        Seleccionar(TiendaGuardado.Leer().equipado);
    }

    private void OnEnable()
    {
        TiendaGuardado.Cambio += Refrescar;
        if (inicializado)
        {
            ultimoEquipado = -1;
            Refrescar();
        }
    }

    public void Seleccionar(int indice)
    {
        if (!inicializado || indice < 0 || indice >= 4) return;
        MostrarVistaPrevia(indice);
        if (TiendaGuardado.Leer().Posee(indice)) TiendaGuardado.Equipar(indice);
        Refrescar();
    }

    private void MostrarVistaPrevia(int indice)
    {
        seleccionado = indice;
        personajeVistaPrevia.sprite = tarjetas[indice].personaje;
        alineacionVistaPrevia.Alinear(tarjetas[indice].contenidoVisible);
        bannerDescripcion.sprite = tarjetas[indice].descripcion;
    }

    public void Accionar(int indice)
    {
        if (!inicializado || indice < 0 || indice >= 4) return;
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
        if (avisoMonedas != null) avisoMonedas.Ocultar();
    }

    private void OnDestroy()
    {
        if (!inicializado) return;
        for (int i = 0; i < 4; i++)
        {
            if (tarjetas[i].seleccion != null) tarjetas[i].seleccion.EventosClick.RemoveListener(seleccionar[i]);
            if (tarjetas[i].accion != null) tarjetas[i].accion.EventosClick.RemoveListener(actuar[i]);
        }
    }
}
