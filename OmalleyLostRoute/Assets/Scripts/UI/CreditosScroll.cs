using UnityEngine;

public class CreditosScroll : MonoBehaviour
{
    public float velocidad = 40f;
    public float inicioY = -400f;
    public float finY = 700f;
    RectTransform rect;

    void Start()
    {
        rect = GetComponent<RectTransform>();
        rect.anchoredPosition = new Vector2(rect.anchoredPosition.x, inicioY);
    }

    void Update()
    {
        rect.anchoredPosition += Vector2.up * velocidad * Time.deltaTime;
        if (rect.anchoredPosition.y > finY)
            rect.anchoredPosition = new Vector2(rect.anchoredPosition.x, inicioY);
    }
}