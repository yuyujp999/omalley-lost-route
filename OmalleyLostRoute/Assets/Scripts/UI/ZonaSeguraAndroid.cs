using UnityEngine;

/// <summary>Insets de pantalla sin cambiar las posiciones guardadas en las escenas.</summary>
public sealed class ZonaSeguraAndroid : MonoBehaviour
{
    private Rect ultima;
    private Vector2 pantalla;
    private void OnEnable() { Aplicar(); }
    private void Update()
    {
        if (ultima != Screen.safeArea || pantalla != new Vector2(Screen.width, Screen.height)) Aplicar();
    }
    private void Aplicar()
    {
        if (Screen.width <= 0 || Screen.height <= 0) return;
        ultima = Screen.safeArea;
        pantalla = new Vector2(Screen.width, Screen.height);
#if UNITY_ANDROID
        // Algunos dispositivos comunican un rectangulo vacio durante el cambio
        // de superficie. No colapsar los controles ni aceptar insets fuera de ella.
        if (ultima.width <= 0f || ultima.height <= 0f)
            ultima = new Rect(Vector2.zero, pantalla);
        ultima = Rect.MinMaxRect(Mathf.Clamp(ultima.xMin, 0f, pantalla.x),
            Mathf.Clamp(ultima.yMin, 0f, pantalla.y),
            Mathf.Clamp(ultima.xMax, 0f, pantalla.x),
            Mathf.Clamp(ultima.yMax, 0f, pantalla.y));
        if (ultima.width <= 0f || ultima.height <= 0f)
            ultima = new Rect(Vector2.zero, pantalla);
#endif
        var rt = (RectTransform)transform;
        rt.anchorMin = new Vector2(ultima.xMin / pantalla.x, ultima.yMin / pantalla.y);
        rt.anchorMax = new Vector2(ultima.xMax / pantalla.x, ultima.yMax / pantalla.y);
        rt.offsetMin = rt.offsetMax = Vector2.zero;
    }
}
