using UnityEngine;

public class FragmentoMapa : MonoBehaviour
{
    [Header("Progreso del mapa")]
    public ProgresoMapa progresoMapa;

    private bool recogido = false;

    private void Start()
    {
        // Si no lo asignaste manualmente en el Inspector,
        // intenta encontrarlo automáticamente.
        if (progresoMapa == null)
        {
            progresoMapa = FindFirstObjectByType<ProgresoMapa>();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        IntentarRecoger(other.gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        IntentarRecoger(collision.gameObject);
    }

    private void IntentarRecoger(GameObject objeto)
    {
        if (recogido)
            return;

        bool esJugador = false;

        // Primera opción: Tag Player
        if (objeto.CompareTag("Player"))
        {
            esJugador = true;
        }

        // Segunda opción: buscar PlayerController
        if (!esJugador)
        {
            PlayerController player = objeto.GetComponentInParent<PlayerController>();

            if (player != null)
            {
                esJugador = true;
            }
        }

        if (!esJugador)
            return;

        recogido = true;

        if (progresoMapa == null)
        {
            progresoMapa = FindFirstObjectByType<ProgresoMapa>();
        }

        if (progresoMapa != null)
        {
            progresoMapa.AgregarFragmento();
        }
        else
        {
            Debug.LogError(
                "No se encontró ningún ProgresoMapa en la escena."
            );
        }

        Debug.Log("¡FRAGMENTO RECOGIDO!");

        Destroy(gameObject);
    }
}