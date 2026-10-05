using UnityEngine;
using System.Collections;

public class Cangrejo : EnemyBase
{
    // =========================================================
    // VIDA DEL CANGREJO
    // =========================================================

    [Header("VIDA DEL CANGREJO")]
    public int golpesParaMorir = 3;

    private int golpesRecibidos = 0;

    // =========================================================
    // MUERTE
    // =========================================================

    [Header("MUERTE")]
    public float tiempoAntesDeDesaparecer = 1.5f;

    private bool estaMuerto = false;

    // =========================================================
    // COMPONENTES
    // =========================================================

    private Animator animator;

    private CangrejoMovimiento movimiento;

    private Collider2D[] colliders;

    // =========================================================
    // AWAKE
    // =========================================================

    void Awake()
    {
        // Buscar Animator en este objeto o en sus hijos
        animator = GetComponentInChildren<Animator>();

        // Buscar movimiento
        movimiento = GetComponent<CangrejoMovimiento>();

        // Buscar todos los colliders
        colliders = GetComponentsInChildren<Collider2D>();

        // -----------------------------------------------------
        // COMPROBACIONES
        // -----------------------------------------------------

        if (animator == null)
        {
            Debug.LogError(
                "❌ CANGREJO: NO SE ENCONTRÓ NINGÚN ANIMATOR."
            );
        }
        else
        {
            Debug.Log(
                "🟢 CANGREJO: Animator encontrado en: " +
                animator.gameObject.name
            );
        }

        if (movimiento == null)
        {
            Debug.LogWarning(
                "⚠️ CANGREJO: No se encontró CangrejoMovimiento."
            );
        }

        if (colliders == null || colliders.Length == 0)
        {
            Debug.LogWarning(
                "⚠️ CANGREJO: No tiene Collider2D."
            );
        }

        // -----------------------------------------------------
        // ASEGURAR VALOR CORRECTO
        // -----------------------------------------------------

        if (golpesParaMorir < 1)
        {
            golpesParaMorir = 1;
        }
    }

    // =========================================================
    // RECIBIR GOLPE
    // =========================================================

    public void RecibirGolpe()
    {
        // Si ya murió no recibir más golpes
        if (estaMuerto)
        {
            Debug.Log(
                "⚠️ CANGREJO: Ya está muerto."
            );

            return;
        }

        // Sumar golpe
        golpesRecibidos++;

        Debug.Log(
            "🦀💥 CANGREJO RECIBIÓ GOLPE: " +
            golpesRecibidos +
            "/" +
            golpesParaMorir
        );

        // =====================================================
        // TODAVÍA NO MUERE
        // =====================================================

        if (golpesRecibidos < golpesParaMorir)
        {
            Debug.Log(
                "🦀 CANGREJO TODAVÍA VIVE."
            );

            return;
        }

        // =====================================================
        // LLEGÓ AL MÁXIMO DE GOLPES
        // =====================================================

        Debug.Log(
            "🦀💀 CANGREJO LLEGÓ A " +
            golpesRecibidos +
            " GOLPES. VA A MORIR."
        );

        Morir();
    }

    // =========================================================
    // MORIR
    // =========================================================

    private void Morir()
    {
        if (estaMuerto)
        {
            return;
        }

        estaMuerto = true;

        Debug.Log(
            "🦀💀💀 CANGREJO MURIÓ"
        );

        // =====================================================
        // DETENER MOVIMIENTO
        // =====================================================

        if (movimiento != null)
        {
            movimiento.enabled = false;

            Debug.Log(
                "🦀 Movimiento del cangrejo detenido."
            );
        }

        // =====================================================
        // DESACTIVAR COLLIDERS
        // =====================================================

        if (colliders != null)
        {
            foreach (Collider2D c in colliders)
            {
                if (c != null)
                {
                    c.enabled = false;
                }
            }

            Debug.Log(
                "🦀 Colliders del cangrejo desactivados."
            );
        }

        // =====================================================
        // ANIMACIÓN DE MUERTE
        // =====================================================

        if (animator != null)
        {
            // Detener ataque
            animator.ResetTrigger("Atacar");

            // Activar muerte
            animator.SetTrigger("Morir");

            Debug.Log(
                "🦀💀 Trigger MORIR enviado al Animator."
            );
        }
        else
        {
            Debug.LogError(
                "❌ CANGREJO: NO HAY ANIMATOR PARA REPRODUCIR LA MUERTE."
            );
        }

        // =====================================================
        // DESAPARECER
        // =====================================================

        StartCoroutine(
            DesaparecerDespuesDeMorir()
        );
    }

    // =========================================================
    // DESAPARECER
    // =========================================================

    private IEnumerator DesaparecerDespuesDeMorir()
    {
        yield return new WaitForSeconds(
            tiempoAntesDeDesaparecer
        );

        Debug.Log(
            "🦀 CANGREJO DESAPARECIÓ."
        );

        Destroy(gameObject);
    }

    // =========================================================
    // COMPATIBILIDAD CON ENEMYBASE
    // =========================================================

    public void RecibirDano()
    {
        RecibirGolpe();
    }

    // =========================================================
    // MÉTODOS DE PRUEBA
    // =========================================================

    public int ObtenerGolpesRecibidos()
    {
        return golpesRecibidos;
    }

    public bool EstaMuerto()
    {
        return estaMuerto;
    }
}