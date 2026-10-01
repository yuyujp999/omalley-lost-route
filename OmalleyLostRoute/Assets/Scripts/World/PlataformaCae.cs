using UnityEngine;

public class PlataformaCae : MonoBehaviour
{
    [Header("Tiempo")]
    public float tiempoTemblor = 0.7f;

    [Header("Temblor")]
    public float intensidadTemblor = 0.08f;
    public float velocidadTemblor = 25f;

    [Header("Caída")]
    public float velocidadRotacion = 80f;

    private Rigidbody2D rb;

    private Vector3 posicionInicial;

    private bool activada = false;
    private bool cayendo = false;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        posicionInicial = transform.position;

        rb.bodyType = RigidbodyType2D.Kinematic;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (activada)
            return;

        if (collision.gameObject.CompareTag("Player"))
        {
            activada = true;

            Invoke(nameof(ComenzarCaida), tiempoTemblor);
        }
    }

    private void Update()
    {
        if (activada && !cayendo)
        {
            Temblar();
        }

        if (cayendo)
        {
            transform.Rotate(
                Vector3.forward * velocidadRotacion * Time.deltaTime
            );
        }
    }

    private void Temblar()
    {
        float movimientoX =
            Mathf.Sin(Time.time * velocidadTemblor)
            * intensidadTemblor;

        transform.position =
            posicionInicial + new Vector3(movimientoX, 0f, 0f);
    }

    private void ComenzarCaida()
    {
        cayendo = true;

        transform.position = posicionInicial;

        rb.bodyType = RigidbodyType2D.Dynamic;

        rb.gravityScale = 1f;
    }
}