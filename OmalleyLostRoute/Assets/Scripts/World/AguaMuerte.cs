using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class AguaMuerte : MonoBehaviour
{
    private bool jugadorMurio = false;

    private void Start()
    {
        Collider2D col = GetComponent<Collider2D>();

        if (col != null && !col.isTrigger)
        {
            Debug.LogWarning(
                "⚠️ AguaMuerte: el collider de '" + gameObject.name +
                "' no tiene Is Trigger activado. No va a detectar al jugador."
            );
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        IntentarMatarJugador(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        IntentarMatarJugador(other);
    }

    private void IntentarMatarJugador(Collider2D other)
    {
        // Evita que se ejecute varias veces
        if (jugadorMurio)
            return;

        PlayerController player = other.GetComponentInParent<PlayerController>();

        if (player == null)
            return;

        if (player.EstaMuerto())
            return;

        Debug.Log("💀 PLAYER CAYÓ AL AGUA");

        jugadorMurio = true;

        // El jugador desaparece y muere
        player.MorirJugadorEnAgua();
    }
}