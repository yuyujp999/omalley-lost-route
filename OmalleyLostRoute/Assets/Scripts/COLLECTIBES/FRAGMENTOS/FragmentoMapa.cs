using UnityEngine;

public class FragmentoMapa : MonoBehaviour
{
    [Header("PROGRESO DEL MAPA")]
    public ProgresoMapa progresoMapa;

    [Header("BANNER DE MISIÓN COMPLETADA")]
    [SerializeField]
    private BannerFragmentosCompletados bannerCompletado;

    private bool recogido = false;

    private void Start()
    {
        // Buscar el progreso del mapa automáticamente.
        if (progresoMapa == null)
        {
            progresoMapa =
                FindFirstObjectByType<ProgresoMapa>();
        }

        // Buscar el banner automáticamente.
        if (bannerCompletado == null)
        {
            bannerCompletado =
                FindFirstObjectByType
                <BannerFragmentosCompletados>(FindObjectsInactive.Include);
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

        // Comprobar que el objeto sea el jugador.
        bool esJugador = objeto.CompareTag("Player");

        if (!esJugador)
        {
            PlayerController player =
                objeto.GetComponentInParent<PlayerController>();

            esJugador = player != null;
        }

        if (!esJugador)
            return;

        recogido = true;

        // Buscar el progreso si aún no está asignado.
        if (progresoMapa == null)
        {
            progresoMapa =
                FindFirstObjectByType<ProgresoMapa>();
        }

        if (progresoMapa == null)
        {
            Debug.LogError(
                "No se encontró ningún ProgresoMapa."
            );

            recogido = false;
            return;
        }

        // Registrar el fragmento recogido.
        progresoMapa.AgregarFragmento();

        Debug.Log("¡FRAGMENTO RECOGIDO!");

        // Comprobar si ya se reunieron los cuatro fragmentos.
        if (progresoMapa.ObtenerFragmentos() >= 4)
        {
            if (bannerCompletado == null)
            {
                bannerCompletado =
                    FindFirstObjectByType
                    <BannerFragmentosCompletados>(
                        FindObjectsInactive.Include
                    );
            }

            if (bannerCompletado != null)
            {
                bannerCompletado.MostrarBanner();

                Debug.Log(
                    "¡MAPA COMPLETO! Mostrando banner."
                );
            }
            else
            {
                Debug.LogError(
                    "No se encontró BannerFragmentosCompletados. " +
                    "Revisa que el banner tenga el script asignado."
                );
            }
        }

        // Eliminar únicamente el fragmento recogido.
        Destroy(gameObject);
    }
}