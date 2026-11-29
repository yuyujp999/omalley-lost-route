using System.Collections;
using UnityEngine;

public class BanderaFinal : MonoBehaviour
{
    [Header("Animator de la bandera")]
    public Animator animatorBandera;

    [Header("Parámetro para bajar la bandera")]
    public string parametroActivar = "BajarBandera";

    [Header("Jugador")]
    public GameObject player;

    [Header("Animator del jugador")]
    public Animator animatorPlayer;

    [Header("Parámetro de caminar hacia la meta")]
    public string parametroCaminarMeta = "CaminarMeta";

    [Header("Destino dentro de la cueva")]
    public Transform destinoCueva;

    [Header("Velocidad caminando")]
    public float velocidadCaminata = 2f;

    [Header("Tiempo antes de comenzar a caminar")]
    public float esperaAntesDeCaminar = 0.6f;

    [Header("Tiempo dentro de la cueva antes de desaparecer")]
    public float esperaDentroDeCueva = 0.2f;

    [Header("Audio de llegada")]
    [SerializeField] private AudioClip sonidoLlegada;
    [SerializeField, Range(0f, 1f)] private float volumenLlegada = 0.3f;

    private bool activada = false;

    private void Start()
    {
        activada = false;

        // ==========================================
        // BANDERA INICIAL
        // ==========================================

        if (animatorBandera != null)
        {
            animatorBandera.SetBool(parametroActivar, false);
        }

        // ==========================================
        // JUGADOR SIN CAMINAR
        // ==========================================

        if (animatorPlayer != null)
        {
            animatorPlayer.SetBool(parametroCaminarMeta, false);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (activada)
            return;

        if (other.CompareTag("Player"))
        {
            // Guardar automáticamente el Player
            if (player == null)
            {
                player = other.gameObject;
            }

            ActivarBandera();
        }
    }

    public void ActivarBandera()
    {
        if (activada)
            return;

        activada = true;
        AudioLlegadaMeta.Reproducir(sonidoLlegada, volumenLlegada, gameObject.scene);

        Debug.Log("🏴 ¡META ALCANZADA! BANDERA ACTIVADA");

        // ==========================================
        // BAJAR BANDERA
        // ==========================================

        if (animatorBandera != null)
        {
            animatorBandera.SetBool(parametroActivar, true);
        }

        // ==========================================
        // COMENZAR SECUENCIA
        // ==========================================

        StartCoroutine(SecuenciaFinal());
    }

    private IEnumerator SecuenciaFinal()
    {
        // ==========================================
        // ESPERAR A QUE BAJE LA BANDERA
        // ==========================================

        yield return new WaitForSeconds(esperaAntesDeCaminar);

        // ==========================================
        // COMPROBAR PLAYER
        // ==========================================

        if (player == null)
        {
            Debug.LogWarning("⚠️ BanderaFinal: No hay Player asignado.");
            yield break;
        }

        // ==========================================
        // COMPROBAR ANIMATOR
        // ==========================================

        if (animatorPlayer == null)
        {
            Debug.LogWarning("⚠️ BanderaFinal: No hay Animator del Player asignado.");
            yield break;
        }

        // ==========================================
        // COMPROBAR DESTINO
        // ==========================================

        if (destinoCueva == null)
        {
            Debug.LogWarning("⚠️ BanderaFinal: No hay DestinoCueva asignado.");
            yield break;
        }

        // ==========================================
        // DESACTIVAR CONTROL DEL PLAYER
        // ==========================================

        MonoBehaviour[] scripts = player.GetComponents<MonoBehaviour>();

        foreach (MonoBehaviour script in scripts)
        {
            if (script == null)
                continue;

            // Desactivar únicamente PlayerController
            if (script.GetType().Name == "PlayerController")
            {
                script.enabled = false;
            }
        }

        // ==========================================
        // DETENER FÍSICA
        // ==========================================

        Rigidbody2D rb = player.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;

            // Desactivar física para que no altere
            // la posición mientras camina
            rb.simulated = false;
        }

        // ==========================================
        // GUARDAR ALTURA ACTUAL
        // ==========================================

        float alturaFija = player.transform.position.y;

        // ==========================================
        // ACTIVAR ANIMACIÓN DE CAMINAR
        // ==========================================

        animatorPlayer.SetBool(parametroCaminarMeta, true);

        Debug.Log("🚶 O'Malley comenzó a caminar hacia la cueva.");

        // ==========================================
        // CAMINAR SOLAMENTE EN X
        // ==========================================

        while (player != null)
        {
            float posicionXActual = player.transform.position.x;
            float destinoX = destinoCueva.position.x;

            // Mover únicamente X
            float nuevaX = Mathf.MoveTowards(
                posicionXActual,
                destinoX,
                velocidadCaminata * Time.deltaTime
            );

            // Mantener EXACTAMENTE la misma Y
            player.transform.position = new Vector3(
                nuevaX,
                alturaFija,
                player.transform.position.z
            );

            // ¿Ya llegó horizontalmente?
            if (Mathf.Abs(nuevaX - destinoX) <= 0.01f)
            {
                break;
            }

            yield return null;
        }

        // ==========================================
        // ASEGURAR POSICIÓN FINAL
        // ==========================================

        if (player != null)
        {
            player.transform.position = new Vector3(
                destinoCueva.position.x,
                alturaFija,
                player.transform.position.z
            );
        }

        // ==========================================
        // DETENER ANIMACIÓN DE CAMINAR
        // ==========================================

        if (animatorPlayer != null)
        {
            animatorPlayer.SetBool(parametroCaminarMeta, false);
        }

        Debug.Log("🕳️ O'Malley llegó a la entrada de la cueva.");

        // ==========================================
        // PEQUEÑA PAUSA
        // ==========================================

        yield return new WaitForSeconds(esperaDentroDeCueva);

        // ==========================================
        // DESAPARECER
        // ==========================================

        if (player != null)
        {
            player.SetActive(false);
        }

        Debug.Log("👻 O'Malley desapareció dentro de la cueva.");

        // ==========================================
        // NIVEL COMPLETADO -> MOSTRAR PANEL
        // ==========================================

        if (LevelManager.Instance != null)
        {
            // Activa PanelCompletado, lo pone al frente y pausa el juego
            LevelManager.Instance.CompletarNivelPorCueva();
        }
        else
        {
            Debug.LogError("❌ BanderaFinal: NO EXISTE LevelManager.Instance.");
        }
    }
}