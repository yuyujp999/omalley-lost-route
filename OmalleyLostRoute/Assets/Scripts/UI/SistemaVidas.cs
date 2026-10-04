using UnityEngine;
using TMPro;

public class SistemaVidas : MonoBehaviour
{
    // =========================================================
    // VIDAS
    // =========================================================

    [Header("VIDAS")]
    public int vidasMaximas = 3;

    private int vidasActuales;


    // =========================================================
    // CONTADOR DE VIDAS
    // =========================================================

    [Header("CONTADOR DE VIDAS")]
    public TMP_Text textoContadorVidas;


    // =========================================================
    // CORAZONES LLENOS
    // =========================================================

    [Header("CORAZONES LLENOS")]
    public GameObject corazon1Completo;
    public GameObject corazon2Completo;
    public GameObject corazon3Completo;


    // =========================================================
    // CORAZONES VACÍOS
    // =========================================================

    [Header("CORAZONES VACÍOS")]
    public GameObject corazon1Vacio;
    public GameObject corazon2Vacio;
    public GameObject corazon3Vacio;


    // =========================================================
    // JUGADOR
    // =========================================================

    [Header("JUGADOR")]
    public Animator animatorJugador;
    public PlayerController playerController;


    // =========================================================
    // ESTADO
    // =========================================================

    private bool estaMuerto = false;


    // =========================================================
    // START
    // =========================================================

    void Start()
    {
        // =====================================================
        // INICIALIZAR VIDAS
        // =====================================================

        vidasActuales = vidasMaximas;


        // =====================================================
        // BUSCAR PLAYER CONTROLLER
        // =====================================================

        if (playerController == null)
        {
            playerController = FindFirstObjectByType<PlayerController>();
        }


        // =====================================================
        // BUSCAR ANIMATOR
        // =====================================================

        BuscarAnimatorJugador();


        // =====================================================
        // COMPROBACIONES
        // =====================================================

        if (playerController == null)
        {
            Debug.LogError(
                "❌ SistemaVidas NO encontró PlayerController."
            );
        }
        else
        {
            Debug.Log(
                "🟢 SistemaVidas encontró PlayerController."
            );
        }


        if (animatorJugador == null)
        {
            Debug.LogWarning(
                "⚠️ SistemaVidas no encontró Animator directamente. " +
                "La muerte será controlada por PlayerController."
            );
        }
        else
        {
            Debug.Log(
                "🟢 SistemaVidas encontró Animator: " +
                animatorJugador.gameObject.name
            );
        }


        // =====================================================
        // ACTUALIZAR HUD
        // =====================================================

        ActualizarVidas();


        // =====================================================
        // ACTUALIZAR LEVEL MANAGER
        // =====================================================

        ActualizarLevelManager();
    }


    // =========================================================
    // BUSCAR ANIMATOR
    // =========================================================

    void BuscarAnimatorJugador()
    {
        if (playerController == null)
        {
            return;
        }


        // Animator en el mismo PlayerController

        animatorJugador =
            playerController.GetComponent<Animator>();


        // Animator en hijos

        if (animatorJugador == null)
        {
            animatorJugador =
                playerController.GetComponentInChildren<Animator>();
        }


        // Animator en padres

        if (animatorJugador == null)
        {
            animatorJugador =
                playerController.GetComponentInParent<Animator>();
        }
    }


    // =========================================================
    // RECIBIR DAÑO
    // =========================================================

    public void RecibirDano(int dano)
    {
        // =====================================================
        // SI YA MURIÓ
        // =====================================================

        if (estaMuerto)
        {
            return;
        }


        // =====================================================
        // SEGURIDAD
        // =====================================================

        if (dano <= 0)
        {
            return;
        }


        // =====================================================
        // ESCUDO PIRATA: BLOQUEA EL DAÑO DE TODOS LOS ENEMIGOS
        // =====================================================

        if (
            playerController != null &&
            playerController.TieneEscudo()
        )
        {
            Debug.Log(
                "🛡️ SistemaVidas: daño bloqueado por el escudo."
            );

            return;
        }


        // =====================================================
        // RESTAR VIDAS
        // =====================================================

        vidasActuales -= dano;


        // =====================================================
        // EVITAR NEGATIVOS
        // =====================================================

        if (vidasActuales < 0)
        {
            vidasActuales = 0;
        }


        Debug.Log(
            "❤️ VIDAS ACTUALES: " +
            vidasActuales
        );


        // =====================================================
        // ACTUALIZAR CORAZONES Y CONTADOR
        // =====================================================

        ActualizarVidas();


        // =====================================================
        // ACTUALIZAR LEVEL MANAGER
        // =====================================================

        ActualizarLevelManager();


        // =====================================================
        // SI LLEGA A 0
        // =====================================================

        if (vidasActuales <= 0)
        {
            Morir();
        }
    }


    // =========================================================
    // MUERTE
    // =========================================================

    void Morir()
    {
        if (estaMuerto)
        {
            return;
        }


        estaMuerto = true;


        Debug.Log(
            "💀💀💀 SISTEMA DE VIDAS: OMALLEY MURIÓ 💀💀💀"
        );


        // =====================================================
        // AVISAR AL PLAYER CONTROLLER
        // =====================================================

        if (playerController != null)
        {
            playerController.MorirJugador();
        }
        else
        {
            Debug.LogError(
                "❌ NO SE PUEDE MATAR AL PLAYER: " +
                "PlayerController no encontrado."
            );


            // Respaldo

            if (animatorJugador != null)
            {
                if (
                    TieneTrigger(
                        animatorJugador,
                        "Muerte"
                    )
                )
                {
                    animatorJugador.SetTrigger(
                        "Muerte"
                    );
                }
            }


            // Si no hay PlayerController,
            // mostrar Game Over directamente.

            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.PlayerDied();
            }
        }
    }


    // =========================================================
    // COMPROBAR TRIGGER
    // =========================================================

    bool TieneTrigger(
        Animator animator,
        string nombre
    )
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
                parametro.name == nombre &&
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
    // ACTUALIZAR VIDAS
    // =========================================================

    void ActualizarVidas()
    {
        // =====================================================
        // ACTUALIZAR CONTADOR DE TEXTO
        // =====================================================

        if (textoContadorVidas != null)
        {
            textoContadorVidas.text = " " + vidasActuales;
        }


        // =====================================================
        // CORAZÓN 1
        // =====================================================

        if (corazon1Completo != null)
        {
            corazon1Completo.SetActive(
                vidasActuales >= 1
            );
        }


        if (corazon1Vacio != null)
        {
            corazon1Vacio.SetActive(
                vidasActuales < 1
            );
        }


        // =====================================================
        // CORAZÓN 2
        // =====================================================

        if (corazon2Completo != null)
        {
            corazon2Completo.SetActive(
                vidasActuales >= 2
            );
        }


        if (corazon2Vacio != null)
        {
            corazon2Vacio.SetActive(
                vidasActuales < 2
            );
        }


        // =====================================================
        // CORAZÓN 3
        // =====================================================

        if (corazon3Completo != null)
        {
            corazon3Completo.SetActive(
                vidasActuales >= 3
            );
        }


        if (corazon3Vacio != null)
        {
            corazon3Vacio.SetActive(
                vidasActuales < 3
            );
        }
    }


    // =========================================================
    // ACTUALIZAR LEVEL MANAGER
    // =========================================================

    void ActualizarLevelManager()
    {
        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.UpdateLives(
                vidasActuales
            );
        }
    }


    // =========================================================
    // CONSULTAR SI ESTÁ MUERTO
    // =========================================================

    public bool EstaMuerto()
    {
        return estaMuerto;
    }


    // =========================================================
    // CONSULTAR VIDAS ACTUALES
    // =========================================================

    public int ObtenerVidas()
    {
        return vidasActuales;
    }
}