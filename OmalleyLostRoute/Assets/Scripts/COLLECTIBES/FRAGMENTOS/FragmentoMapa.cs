
using UnityEngine;

public class FragmentoMapa : MonoBehaviour
{
    [Header("PROGRESO DEL MAPA")]
    public ProgresoMapa progresoMapa;

    [Header("BANNER DE MISIÓN COMPLETADA")]
    [SerializeField]
    private BannerFragmentosCompletados bannerCompletado;

    [Header("SONIDO DE RECOLECCION")]
    [SerializeField] private AudioClip sonidoRecoleccion;
    [SerializeField] private AudioSource fuenteSonido;
    [SerializeField, Range(0f, 1f)] private float volumenRecoleccion = 1f;

    private bool recogido = false;

    private void Start()
    {
        if (sonidoRecoleccion != null)
            sonidoRecoleccion.LoadAudioData();

        if (progresoMapa == null)
        {
            progresoMapa =
                FindFirstObjectByType<ProgresoMapa>();
        }

        if (bannerCompletado == null)
        {
            bannerCompletado =
                FindFirstObjectByType<BannerFragmentosCompletados>(
                    FindObjectsInactive.Include
                );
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

        bool esJugador = objeto.CompareTag("Player");

        if (!esJugador)
        {
            PlayerController player =
                objeto.GetComponentInParent<PlayerController>();

            esJugador = player != null;
        }

        if (!esJugador)
            return;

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
            return;
        }

        recogido = true;

        // La fuente compartida sobrevive a la destruccion del fragmento.
        // PlayOneShot conserva los efectos que ya esten sonando.
        if (fuenteSonido != null && sonidoRecoleccion != null)
            fuenteSonido.PlayOneShot(sonidoRecoleccion, volumenRecoleccion);

        // Registrar el fragmento una sola vez.
        progresoMapa.AgregarFragmento();

        int cantidad = progresoMapa.ObtenerFragmentos();

        // Sincronizar el contador que utiliza LevelManager.
        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.RegistrarFragmentosMapa(cantidad);
        }
        else
        {
            Debug.LogWarning(
                "No se encontró LevelManager. " +
                "El fragmento se registró en ProgresoMapa."
            );
        }

        Debug.Log($"¡FRAGMENTO RECOGIDO! {cantidad}/4");

        if (cantidad >= 4)
        {
            if (bannerCompletado == null)
            {
                bannerCompletado =
                    FindFirstObjectByType<BannerFragmentosCompletados>(
                        FindObjectsInactive.Include
                    );
            }

            if (bannerCompletado != null)
            {
                bannerCompletado.MostrarBanner();
            }
            else
            {
                Debug.LogWarning(
                    "No se encontró BannerFragmentosCompletados."
                );
            }
        }

        Destroy(gameObject);
    }
}
