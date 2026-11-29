using UnityEngine;

public class PersonajeCorriendo : MonoBehaviour
{
    [Header("Ajuste individual")]
    public float velocidad = 160f;
    public float inicioX = -800f;
    public float finX = 900f;
    public float separacionInicial = 0f; // para separarlos

    RectTransform rect;

    void Start()
    {
        rect = GetComponent<RectTransform>();
        rect.anchoredPosition = new Vector2(inicioX - separacionInicial, rect.anchoredPosition.y);
    }

    void Update()
    {
        rect.anchoredPosition += Vector2.right * velocidad * Time.deltaTime;
        if (rect.anchoredPosition.x > finX)
            rect.anchoredPosition = new Vector2(inicioX - separacionInicial, rect.anchoredPosition.y);
    }
}