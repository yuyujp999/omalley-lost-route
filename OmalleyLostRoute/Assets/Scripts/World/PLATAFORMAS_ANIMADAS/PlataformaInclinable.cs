
using UnityEngine;

public class PlataformaInclinable : MonoBehaviour
{
    [Header("Inclinacion rapida")]
    public float velocidadInclinacion = 180f;
    public float anguloMaximo = 35f;

    [Header("Caida")]
    public float tiempoParaCaer = 1.2f;
    public float gravedadAlCaer = 4f;

    private Rigidbody2D rb;
    private bool jugadorEncima = false;
    private bool cayendo = false;
    private float tiempo = 0f;
    private float anguloInicial;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anguloInicial = transform.eulerAngles.z;

        if (rb != null)
        {
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.gravityScale = 0f;
        }
    }

    void Update()
    {
        if (!jugadorEncima || cayendo)
            return;

        tiempo += Time.deltaTime;

        // Inclinar rapidamente hacia un lado.
        float anguloActual = Mathf.DeltaAngle(
            anguloInicial,
            transform.eulerAngles.z
        );

        float nuevoAngulo = Mathf.MoveTowards(
            anguloActual,
            anguloMaximo,
            velocidadInclinacion * Time.deltaTime
        );

        transform.rotation = Quaternion.Euler(
            0f,
            0f,
            anguloInicial + nuevoAngulo
        );

        // Dejar caer la plataforma despues del tiempo indicado.
        if (tiempo >= tiempoParaCaer)
        {
            EmpezarCaida();
        }
    }

    void EmpezarCaida()
    {
        cayendo = true;

        if (rb != null)
        {
            rb.bodyType = RigidbodyType2D.Dynamic;
            rb.gravityScale = gravedadAlCaer;
            rb.constraints = RigidbodyConstraints2D.None;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (cayendo)
            return;

        if (collision.gameObject.CompareTag("Player"))
        {
            jugadorEncima = true;
        }
    }
}
