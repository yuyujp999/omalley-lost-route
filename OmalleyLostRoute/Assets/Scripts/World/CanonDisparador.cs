
using UnityEngine;

public class CanonDisparador : MonoBehaviour
{
    [Header("Configuracion")]
    public GameObject bolaPrefab;
    public Transform puntoDisparo;
    public float intervaloDisparo = 2f;
    public float velocidadBola = 8f;
    public bool disparaDerecha = true;

    private float temporizador;

    void Update()
    {
        temporizador += Time.deltaTime;

        if (temporizador >= intervaloDisparo)
        {
            Disparar();
            temporizador = 0f;
        }
    }

    void Disparar()
    {
        if (bolaPrefab == null || puntoDisparo == null)
            return;

        GameObject bola = Instantiate(
            bolaPrefab,
            puntoDisparo.position,
            Quaternion.identity
        );

        Rigidbody2D rb = bola.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            float direccion = disparaDerecha ? 1f : -1f;

            rb.linearVelocity = new Vector2(
                direccion * velocidadBola,
                0f
            );
        }

        Destroy(bola, 5f);
    }
}
