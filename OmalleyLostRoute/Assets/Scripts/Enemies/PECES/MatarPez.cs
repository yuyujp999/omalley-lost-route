using UnityEngine;
using System.Collections;

public class MatarPez : MonoBehaviour
{
    [Header("Animación de muerte")]
    public GameObject animacionMuerte;

    [Header("Rebote del jugador")]
    public float fuerzaRebote = 6f;

    [Header("Audio de impacto")]
    [SerializeField] private AudioClip sonidoImpacto;
    [SerializeField, Range(0f, 1f)] private float volumenImpacto = 0.38f;

    private bool muerto = false;

    private Collider2D colliderPez;

    void Start()
    {
        colliderPez = GetComponent<Collider2D>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (muerto)
            return;

        if (!collision.gameObject.CompareTag("Player"))
            return;

        // Comprobar que el jugador viene desde arriba
        ContactPoint2D contacto = collision.GetContact(0);

        if (contacto.point.y > transform.position.y)
        {
            Matar(collision.gameObject);
        }
    }

    void Matar(GameObject jugador)
    {
        muerto = true;
        EnemyBase.ReproducirEfectoEnemigo(sonidoImpacto, volumenImpacto, gameObject.scene);

        // Quitar el collider del pez
        if (colliderPez != null)
            colliderPez.enabled = false;

        // Apagar el pez normal
        SpriteRenderer sprite = GetComponent<SpriteRenderer>();

        if (sprite != null)
            sprite.enabled = false;

        // Activar animación de muerte
        if (animacionMuerte != null)
        {
            animacionMuerte.SetActive(true);
        }

        // Hacer rebotar al jugador
        Rigidbody2D rbJugador = jugador.GetComponent<Rigidbody2D>();

        if (rbJugador != null)
        {
            rbJugador.linearVelocity = new Vector2(
                rbJugador.linearVelocity.x,
                fuerzaRebote
            );
        }

        StartCoroutine(DestruirDespues());
    }

    IEnumerator DestruirDespues()
    {
        yield return new WaitForSeconds(1f);

        Destroy(gameObject);
    }
}