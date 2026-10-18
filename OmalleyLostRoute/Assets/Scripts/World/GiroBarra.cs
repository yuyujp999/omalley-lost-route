
using UnityEngine;

public class GiroBarra : MonoBehaviour
{
    [SerializeField] private float velocidad = 90f;

    void Update()
    {
        transform.Rotate(
            0f,
            0f,
            velocidad * Time.deltaTime
        );
    }
}
