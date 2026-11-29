using UnityEngine;

public class DetectorEscalera : MonoBehaviour
{
    // =========================================================
    // CONFIGURACIÓN
    // =========================================================

    [Header("Configuración de la escalera")]
    public Transform FinEscalera;

    // =========================================================
    // VELOCIDAD
    // =========================================================

    [Header("Velocidad")]
    public float velocidadSubida = 2.5f;

    // =========================================================
    // ESTADO
    // =========================================================

    private bool escaleraUsada = false;

    // =========================================================
    // ENTRAR AL DETECTOR
    // =========================================================

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController player =
            other.GetComponent<PlayerController>();

        if (player == null)
        {
            player =
                other.GetComponentInParent<PlayerController>();
        }

        if (player == null)
        {
            return;
        }

        // =====================================================
        // COMPROBAR PLAYER
        // =====================================================

        if (!player.CompareTag("Player"))
        {
            return;
        }

        // =====================================================
        // COMPROBAR DESTINO
        // =====================================================

        if (FinEscalera == null)
        {
            Debug.LogError(
                "❌ Asigna FinEscalera en DetectorEscalera."
            );

            return;
        }

        // =====================================================
        // DETECTOR BLOQUEADO
        // =====================================================

        if (escaleraUsada)
        {
            return;
        }

        // =====================================================
        // YA ESTÁ SUBIENDO
        // =====================================================

        if (player.EstaSubiendoEscalera())
        {
            return;
        }

        // =====================================================
        // COMPROBAR SI YA ESTÁ ARRIBA
        // =====================================================

        Vector3 posicionFinal =
            player.ObtenerPosicionFinalEscalera(
                FinEscalera
            );

        float diferenciaY =
            posicionFinal.y -
            player.transform.position.y;

        if (diferenciaY <= 0.15f)
        {
            return;
        }

        // =====================================================
        // BLOQUEAR DETECTOR
        // =====================================================

        escaleraUsada = true;

        Debug.Log(
            "🟢 PLAYER DETECTADO: COMIENZA A SUBIR"
        );

        // =====================================================
        // COMENZAR SUBIDA
        // =====================================================

        player.ComenzarSubirEscalera(
            FinEscalera,
            velocidadSubida,
            this
        );
    }

    // =========================================================
    // SALIR DEL DETECTOR
    // =========================================================

    private void OnTriggerExit2D(Collider2D other)
    {
        PlayerController player =
            other.GetComponent<PlayerController>();

        if (player == null)
        {
            player =
                other.GetComponentInParent<PlayerController>();
        }

        if (player == null)
        {
            return;
        }

        if (!player.CompareTag("Player"))
        {
            return;
        }

        // =====================================================
        // SI TODAVÍA ESTÁ SUBIENDO
        // =====================================================

        if (player.EstaSubiendoEscalera())
        {
            return;
        }

        // =====================================================
        // LIBERAR DETECTOR
        // =====================================================

        escaleraUsada = false;

        Debug.Log(
            "🟢 PLAYER SALIÓ COMPLETAMENTE DEL DETECTOR."
        );
    }

    // =========================================================
    // LIBERAR ESCALERA
    // =========================================================

    public void LiberarEscalera()
    {
        escaleraUsada = false;

        Debug.Log(
            "🟡 DETECTOR DE ESCALERA LIBERADO."
        );
    }

    // =========================================================
    // GIZMOS
    // =========================================================

    private void OnDrawGizmos()
    {
        Collider2D detector =
            GetComponent<Collider2D>();

        if (detector != null)
        {
            Gizmos.color =
                Color.green;

            Gizmos.DrawWireCube(
                detector.bounds.center,
                detector.bounds.size
            );
        }

        if (FinEscalera != null)
        {
            Gizmos.color =
                Color.cyan;

            Gizmos.DrawLine(
                transform.position,
                FinEscalera.position
            );

            Gizmos.DrawWireSphere(
                FinEscalera.position,
                0.15f
            );
        }
    }
}