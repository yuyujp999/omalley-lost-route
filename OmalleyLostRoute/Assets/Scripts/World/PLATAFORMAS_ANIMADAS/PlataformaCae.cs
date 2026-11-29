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

    [Tooltip("Al caer, evita impactos con el escenario y otros objetos; conserva el contacto con el jugador.")]
    public bool aislarImpactosDuranteCaida = false;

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

        if (aislarImpactosDuranteCaida)
        {
            // Solo se activa en los ladrillos configurados, despues del despegue.
            // No cambia las colisiones del puente mientras sostiene al jugador.
            Collider2D[] propios = GetComponentsInChildren<Collider2D>();
            foreach (Collider2D otro in FindObjectsByType<Collider2D>(FindObjectsSortMode.None))
            {
                if (otro.attachedRigidbody == rb ||
                    otro.GetComponentInParent<PlayerController>() != null)
                    continue;

                foreach (Collider2D propio in propios)
                    if (propio.attachedRigidbody == rb)
                        Physics2D.IgnoreCollision(propio, otro);
            }
        }

        rb.bodyType = RigidbodyType2D.Dynamic;

        rb.gravityScale = 1f;
    }
}