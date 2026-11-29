using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonHoverEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private Vector3 escalaOriginal;
    private Quaternion rotacionOriginal;

    [SerializeField] private float escalaHover = 1.08f;
    [SerializeField] private float velocidad = 10f;

    // Pequeño efecto de inclinación
    [SerializeField] private float inclinacion = 2f;

    private bool estaSobre = false;

    private void Awake()
    {
        escalaOriginal = transform.localScale;
        rotacionOriginal = transform.localRotation;
    }

    private void Update()
    {
        // ESCALA
        Vector3 escalaObjetivo;

        if (estaSobre)
        {
            escalaObjetivo = escalaOriginal * escalaHover;
        }
        else
        {
            escalaObjetivo = escalaOriginal;
        }

        transform.localScale = Vector3.Lerp(
            transform.localScale,
            escalaObjetivo,
            Time.unscaledDeltaTime * velocidad
        );

        // BALANCEO SUAVE
        float rotacionObjetivo = 0f;

        if (estaSobre)
        {
            rotacionObjetivo = Mathf.Sin(Time.unscaledTime * 5f) * inclinacion;
        }

        Quaternion rotacionFinal =
            rotacionOriginal * Quaternion.Euler(0f, 0f, rotacionObjetivo);

        transform.localRotation = Quaternion.Lerp(
            transform.localRotation,
            rotacionFinal,
            Time.unscaledDeltaTime * velocidad
        );
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        estaSobre = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        estaSobre = false;
    }
}