using UnityEngine;

public class FinalCueva : MonoBehaviour
{
    [Header("Configuración")]
    public bool activarAlEntrar = true;

    private bool nivelActivado = false;


    private void OnTriggerEnter2D(Collider2D other)
    {
        // Este log sale con CUALQUIER cosa que toque el trigger.
        // Si no aparece nunca, el trigger no está tocando al jugador.
        Debug.Log(
            "🔎 FinalCueva tocado por: " + other.name +
            " | Tag: " + other.tag
        );

        if (!activarAlEntrar)
            return;

        if (nivelActivado)
            return;

        if (EsElJugador(other))
        {
            nivelActivado = true;

            Debug.Log("🚪 EL JUGADOR ENTRÓ A LA CUEVA.");

            CompletarNivel();
        }
    }


    // Detecta al jugador por Tag o por tener PlayerController
    // (en el objeto o en su padre), por si el collider está en un hijo.
    private bool EsElJugador(Collider2D other)
    {
        if (other.CompareTag("Player"))
            return true;

        if (other.GetComponentInParent<PlayerController>() != null)
            return true;

        return false;
    }


    // Se puede llamar desde otro script (por ejemplo, el que hace
    // desaparecer a O'Malley) al terminar la animación de la cueva.
    public void CompletarNivel()
    {
        if (LevelManager.Instance != null)
        {
            Debug.Log("🏆 Enviando orden a LevelManager...");

            LevelManager.Instance.CompletarNivelPorCueva();
        }
        else
        {
            Debug.LogError(
                "❌ NO EXISTE LevelManager.Instance."
            );
        }
    }
}