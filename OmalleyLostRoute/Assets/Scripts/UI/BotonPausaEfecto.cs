using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Ponlo en cada botón del panel de pausa (Btn_continuar, Btn_menup, Btn_reiniciar).
// - Cursor encima: el botón crece y flota suavemente (y puede cambiar a un sprite "hover" opcional).
// - Click (mantener presionado): cambia al sprite de otro color y se achica un poco.
// Usa tiempo sin escala, así funciona aunque el juego esté en pausa (Time.timeScale = 0).
[RequireComponent(typeof(Image))]
public class BotonPausaEfecto : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    [Header("Sprites")]
    [Tooltip("Opcional: sprite al pasar el cursor por encima")]
    public Sprite spriteHover;
    [Tooltip("Sprite del otro color, al hacer click")]
    public Sprite spritePresionado;

    [Header("Movimiento")]
    public float escalaHover = 1.08f;
    public float escalaPresionado = 0.95f;
    public float velocidad = 14f;

    [Header("Flotado al pasar el cursor")]
    public float flotarAltura = 4f;
    public float flotarVelocidad = 6f;

    private Image imagen;
    private RectTransform rt;
    private Sprite spriteNormal;
    private Vector2 posicionBase;
    private Vector3 escalaBase;

    private bool encima = false;
    private bool presionado = false;

    private void Awake()
    {
        imagen = GetComponent<Image>();
        rt = GetComponent<RectTransform>();

        spriteNormal = imagen.sprite;
        posicionBase = rt.anchoredPosition;
        escalaBase = rt.localScale;

        // El cambio de color lo hacemos con sprites, así que quitamos el tinte del Button
        Button boton = GetComponent<Button>();
        if (boton != null)
            boton.transition = Selectable.Transition.None;
    }

    private void Update()
    {
        float suavizado = 1f - Mathf.Exp(-velocidad * Time.unscaledDeltaTime);

        float factorEscala = presionado ? escalaPresionado : (encima ? escalaHover : 1f);
        rt.localScale = Vector3.Lerp(rt.localScale, escalaBase * factorEscala, suavizado);

        float flotado = (encima && !presionado)
            ? Mathf.Sin(Time.unscaledTime * flotarVelocidad) * flotarAltura
            : 0f;

        rt.anchoredPosition = Vector2.Lerp(
            rt.anchoredPosition,
            posicionBase + new Vector2(0f, flotado),
            suavizado);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        encima = true;
        ActualizarSprite();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        encima = false;
        presionado = false;
        ActualizarSprite();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        presionado = true;
        ActualizarSprite();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        presionado = false;
        ActualizarSprite();
    }

    private void ActualizarSprite()
    {
        if (presionado && spritePresionado != null)
            imagen.sprite = spritePresionado;
        else if (encima && spriteHover != null)
            imagen.sprite = spriteHover;
        else
            imagen.sprite = spriteNormal;
    }

    private void OnDisable()
    {
        // Al cerrar el panel dejamos el botón como estaba
        encima = false;
        presionado = false;

        if (imagen != null) imagen.sprite = spriteNormal;
        if (rt != null)
        {
            rt.localScale = escalaBase;
            rt.anchoredPosition = posicionBase;
        }
    }
}