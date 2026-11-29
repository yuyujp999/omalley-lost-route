using UnityEngine;

public class PolvoAnimado : MonoBehaviour
{
    RectTransform rect;
    float velocidad = 15f;

    void Start()
    {
        rect = GetComponent<RectTransform>();
    }

    void Update()
    {
        // Hace que el polvo palpite como si estuviera corriendo
        float escala = 1f + Mathf.Sin(Time.time * velocidad) * 0.15f;
        rect.localScale = new Vector3(escala, escala, 1f);
    }
}