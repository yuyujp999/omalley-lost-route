using UnityEngine;

public class EnemyBase : MonoBehaviour
{
    [Header("Audio de impacto y muerte")]
    [SerializeField] private AudioClip sonidoImpacto;
    [SerializeField, Range(0f, 1f)] private float volumenImpacto = 0.38f;
    [SerializeField] private AudioClip sonidoMuerte;
    [SerializeField, Range(0f, 1f)] private float volumenMuerte = 0.18f;
    private bool sonidoMuerteReproducido;

    public void ReproducirSonidoImpacto()
    {
        if (!sonidoMuerteReproducido)
            ReproducirEfectoEnemigo(sonidoImpacto, volumenImpacto, gameObject.scene);
    }

    protected void ReproducirSonidoMuerte()
    {
        if (sonidoMuerteReproducido) return;
        sonidoMuerteReproducido = true;
        ReproducirEfectoEnemigo(sonidoMuerte, volumenMuerte, gameObject.scene);
    }

    internal static void ReproducirEfectoEnemigo(AudioClip clip, float volumen, UnityEngine.SceneManagement.Scene escena)
    {
        if (clip == null || volumen <= 0f) return;

        // Igual que el escudo: fuente temporal 2D independiente del enemigo.
        // Sin padre, termina el clip aunque el enemigo se destruya de inmediato.
        GameObject objetoSonido = new GameObject("AudioEnemigo_" + clip.name);
        UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(objetoSonido, escena);
        AudioSource fuente = objetoSonido.AddComponent<AudioSource>();
        fuente.playOnAwake = false;
        fuente.clip = clip;
        fuente.volume = volumen;
        fuente.pitch = 1f;
        fuente.loop = false;
        fuente.spatialBlend = 0f;
        fuente.dopplerLevel = 0f;
        fuente.Play();
        Destroy(objetoSonido, clip.length + 0.1f);
    }

    // =========================================================
    // VIDA DEL ENEMIGO
    // =========================================================

    [Header("VIDA DEL ENEMIGO")]
    public int vida = 1;

    // =========================================================
    // MUERTE
    // =========================================================

    private bool muerto = false;

    [Header("ANIMACIÓN DE MUERTE")]
    public string triggerMuerte = "Muerte";

    [Header("TIEMPO PARA DESTRUIR")]
    public float tiempoDestruccion = 1f;

    protected Animator animator;

    // =========================================================
    // AWAKE
    // =========================================================

    protected virtual void Awake()
    {
        animator = GetComponent<Animator>();

        if (animator == null)
        {
            Debug.LogWarning(
                "⚠️ " + gameObject.name +
                " no tiene Animator."
            );
        }
    }

    // =========================================================
    // RECIBIR DAÑO
    // =========================================================

    public virtual void RecibirDaño(int daño = 1)
    {
        if (muerto)
        {
            return;
        }

        if (daño <= 0)
        {
            return;
        }

        vida -= daño;

        Debug.Log(
            "💥 " + gameObject.name +
            " recibió " + daño +
            " de daño. Vida restante: " +
            vida
        );

        if (vida <= 0)
        {
            Die();
        }
    }

    // =========================================================
    // MORIR
    // =========================================================

    public virtual void Die()
    {
        if (muerto)
        {
            return;
        }

        muerto = true;
        ReproducirSonidoMuerte();

        Debug.Log(
            "💀 " + gameObject.name +
            " murió."
        );

        // =====================================================
        // DESACTIVAR COLLIDERS
        // =====================================================

        Collider2D[] colliders =
            GetComponentsInChildren<Collider2D>();

        foreach (Collider2D col in colliders)
        {
            col.enabled = false;
        }

        // =====================================================
        // DETENER FÍSICA
        // =====================================================

        Rigidbody2D rb =
            GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;
        }

        // =====================================================
        // ANIMACIÓN DE MUERTE
        // =====================================================

        if (
            animator != null &&
            TieneTriggerMuerte()
        )
        {
            animator.ResetTrigger(triggerMuerte);
            animator.SetTrigger(triggerMuerte);

            Debug.Log(
                "💀 Animación de muerte activada."
            );

            Invoke(
                nameof(DestruirEnemigo),
                tiempoDestruccion
            );

            return;
        }

        // =====================================================
        // RESPALDO
        // =====================================================

        Debug.LogWarning(
            "⚠️ No se pudo reproducir la animación de muerte. " +
            "Se destruirá directamente."
        );

        DestruirEnemigo();
    }

    // =========================================================
    // COMPROBAR TRIGGER
    // =========================================================

    private bool TieneTriggerMuerte()
    {
        if (animator == null)
        {
            return false;
        }

        foreach (
            AnimatorControllerParameter parametro
            in animator.parameters
        )
        {
            if (
                parametro.name == triggerMuerte &&
                parametro.type ==
                AnimatorControllerParameterType.Trigger
            )
            {
                return true;
            }
        }

        return false;
    }

    // =========================================================
    // DESTRUIR
    // =========================================================

    private void DestruirEnemigo()
    {
        if (gameObject != null)
        {
            Destroy(gameObject);
        }
    }

    // =========================================================
    // CONSULTAR SI ESTÁ MUERTO
    // =========================================================

    public bool EstaMuerto()
    {
        return muerto;
    }

    // =========================================================
    // CONSULTAR VIDA
    // =========================================================

    public int ObtenerVida()
    {
        return vida;
    }
}