
using UnityEngine;

public class TiburonDetector : MonoBehaviour
{
    [SerializeField] private Animator animator;

    private bool atacando;

    private void Awake()
    {
        if (animator == null)
            animator = GetComponent<Animator>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (atacando || !other.CompareTag("Player"))
            return;

        if (animator == null)
        {
            Debug.LogError("El tiburón no tiene Animator asignado.");
            return;
        }

        atacando = true;
        animator.SetTrigger("Atacar");
    }

    public void TerminarAtaque()
    {
        atacando = false;
    }
}
