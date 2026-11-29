using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>Un puntero por dedo; salto y ataque son pulsaciones, como W y Q.</summary>
public sealed class BotonTactil : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    private readonly HashSet<int> dedos = new HashSet<int>();
    private int framePulsado = -1;
    private Image imagen;
    public void ConfigurarImagen(Image madera) { imagen = madera; ActualizarImagen(); }
    private void ActualizarImagen()
    {
        if (imagen != null) imagen.color = new Color(1f, 1f, 1f, Presionado ? 1f : 0.78f);
    }
    public bool Presionado => dedos.Count > 0;
    public bool Pulsado => framePulsado == Time.frameCount;
    public void OnPointerDown(PointerEventData evento)
    {
        if (evento.button != PointerEventData.InputButton.Left) return;
        if (dedos.Add(evento.pointerId) && dedos.Count == 1) framePulsado = Time.frameCount;
        ActualizarImagen();
    }
    public void OnPointerUp(PointerEventData evento) { dedos.Remove(evento.pointerId); ActualizarImagen(); }
    public void OnPointerExit(PointerEventData evento) { dedos.Remove(evento.pointerId); ActualizarImagen(); }
    public void Limpiar() { dedos.Clear(); framePulsado = -1; ActualizarImagen(); }
    private void OnDisable() { Limpiar(); }
}
