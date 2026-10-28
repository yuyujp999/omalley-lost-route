
using UnityEngine;

public class CanonDisparador : MonoBehaviour
{
    public enum DireccionDisparo
    {
        Derecha,
        Izquierda,
        Arriba,
        Abajo
    }

    [Header("Configuracion")]
    public GameObject bolaPrefab;
    public Transform puntoDisparo;
    public float intervaloDisparo = 2f;
    public float velocidadBola = 8f;

    [Header("Direccion del disparo")]
    public DireccionDisparo direccionDisparo = DireccionDisparo.Derecha;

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
            Vector2 direccion = Vector2.right;

            switch (direccionDisparo)
            {
                case DireccionDisparo.Derecha:
                    direccion = Vector2.right;
                    break;

                case DireccionDisparo.Izquierda:
                    direccion = Vector2.left;
                    break;

                case DireccionDisparo.Arriba:
                    direccion = Vector2.up;
                    break;

                case DireccionDisparo.Abajo:
                    direccion = Vector2.down;
                    break;
            }

            rb.linearVelocity = direccion * velocidadBola;
        }

        Destroy(bola, 5f);
    }
}
