using UnityEngine;
using UnityEngine.EventSystems;

public class BotonAnimadoUI : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler,
    ISelectHandler,
    IDeselectHandler,
    IPointerDownHandler,
    IPointerUpHandler
{
    [Header("Animación")]
    public float escalaNormal = 1f;
    public float escalaSeleccionada = 1.10f;
    public float escalaPresionada = 0.95f;
    public float velocidad = 10f;

    private Vector3 escalaObjetivo;

    private void Awake()
    {
        escalaObjetivo = Vector3.one * escalaNormal;
    }

    private void Update()
    {
        transform.localScale = Vector3.Lerp(
            transform.localScale,
            escalaObjetivo,
            Time.unscaledDeltaTime * velocidad
        );
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        Activar();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Desactivar();
    }

    public void OnSelect(BaseEventData eventData)
    {
        Activar();
    }

    public void OnDeselect(BaseEventData eventData)
    {
        Desactivar();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        escalaObjetivo = Vector3.one * escalaPresionada;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        Activar();
    }

    private void Activar()
    {
        escalaObjetivo = Vector3.one * escalaSeleccionada;
    }

    private void Desactivar()
    {
        escalaObjetivo = Vector3.one * escalaNormal;
    }
}