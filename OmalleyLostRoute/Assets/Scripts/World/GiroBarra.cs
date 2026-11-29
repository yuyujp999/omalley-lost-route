
using UnityEngine;

public class GiroBarra : MonoBehaviour
{
    public enum DireccionGiro
    {
        Derecha,
        Izquierda
    }

    [Header("Configuracion de giro")]
    [SerializeField] private DireccionGiro direccion = DireccionGiro.Derecha;

    [SerializeField] private float velocidad = 90f;

    void Update()
    {
        float sentido = direccion == DireccionGiro.Derecha ? -1f : 1f;

        transform.Rotate(
            0f,
            0f,
            sentido * velocidad * Time.deltaTime
        );
    }
}
