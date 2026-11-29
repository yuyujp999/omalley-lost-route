
using UnityEngine;
using TMPro;

public class SistemaVidas : MonoBehaviour
{
    // =====================================================
    // VIDAS
    // =====================================================

    [Header("VIDAS")]
    public int vidasMaximas = 3;

    private int vidasActuales;

    // =====================================================
    // CONTADOR DE VIDAS
    // =====================================================

    [Header("CONTADOR DE VIDAS")]
    public TMP_Text textoContadorVidas;

    // =====================================================
    // CORAZONES LLENOS
    // =====================================================

    [Header("CORAZONES LLENOS")]
    public GameObject corazon1Completo;
    public GameObject corazon2Completo;
    public GameObject corazon3Completo;

    // =====================================================
    // CORAZONES VACÍOS
    // =====================================================

    [Header("CORAZONES VACÍOS")]
    public GameObject corazon1Vacio;
    public GameObject corazon2Vacio;
    public GameObject corazon3Vacio;

    // =====================================================
    // JUGADOR
    // =====================================================

    [Header("JUGADOR")]
    public Animator animatorJugador;
    public PlayerController playerController;

    // =====================================================
    // CAUSA DE MUERTE
    // =====================================================

    [Header("CAUSA DE MUERTE")]

    public ImagenDerrotaUI.TipoMuerte causaMuerte =
        ImagenDerrotaUI.TipoMuerte.Estructura;

    // =====================================================
    // ESTADO
    // =====================================================

    private bool estaMuerto = false;
    private bool causaConocida;
    private float proximoDanoPermitido;

    // =====================================================
    // START
    // =====================================================

    private void Start()
    {
        vidasActuales = Mathf.Max(1, vidasMaximas);

        estaMuerto = false;

        causaMuerte =
            ImagenDerrotaUI.TipoMuerte.Estructura;

        // Buscar PlayerController

        if (playerController == null)
        {
            playerController =
                GetComponent<PlayerController>();
        }

        if (playerController == null)
        {
            playerController =
                GetComponentInParent<PlayerController>();
        }

        if (playerController == null)
        {
            playerController =
                FindFirstObjectByType<PlayerController>();
        }

        // Buscar Animator

        if (animatorJugador == null)
        {
            BuscarAnimatorJugador();
        }

        // Comprobaciones

        if (playerController == null)
        {
            Debug.LogError(
                "SistemaVidas NO encontró PlayerController.");
        }
        else
        {
            Debug.Log(
                "SistemaVidas encontró PlayerController.");
        }

        if (animatorJugador == null)
        {
            Debug.LogWarning(
                "SistemaVidas no encontró Animator. " +
                "La muerte será controlada por PlayerController.");
        }
        else
        {
            Debug.Log(
                "SistemaVidas encontró Animator: " +
                animatorJugador.gameObject.name);
        }

        // Actualizar HUD

        ActualizarVidas();

        // Actualizar LevelManager

        ActualizarLevelManager();
    }

    // =====================================================
    // BUSCAR ANIMATOR
    // =====================================================

    private void BuscarAnimatorJugador()
    {
        if (playerController == null)
            return;

        animatorJugador =
            playerController.GetComponent<Animator>();

        if (animatorJugador == null)
        {
            animatorJugador =
                playerController
                .GetComponentInChildren<Animator>();
        }

        if (animatorJugador == null)
        {
            animatorJugador =
                playerController
                .GetComponentInParent<Animator>();
        }
    }

    // =====================================================
    // REGISTRAR CAUSA DE MUERTE
    // =====================================================

    public void RegistrarCausaMuerte(
        ImagenDerrotaUI.TipoMuerte tipo)
    {
        if (estaMuerto)
            return;

        causaMuerte = tipo;
        causaConocida = true;

        if (LevelManager.Instance != null)
        {
            LevelManager.Instance
                .RegistrarCausaMuerte(tipo);
        }

        Debug.Log(
            "Causa de muerte registrada: " +
            causaMuerte);
    }

    // =====================================================
    // RECIBIR DAÑO NORMAL
    // =====================================================

    public void RecibirDano(int dano)
    {
        AplicarDano(dano, null);
    }

    public void RecibirDano(int dano, ImagenDerrotaUI.TipoMuerte tipo)
    {
        AplicarDano(dano, tipo);
    }

    private void AplicarDano(int dano, ImagenDerrotaUI.TipoMuerte? tipo)
    {
        if (estaMuerto || dano <= 0 || Time.time < proximoDanoPermitido)
            return;

        if (playerController != null && !playerController.PuedeRecibirDano())
            return;

        // Todas las rutas comparten la misma ventana de inmunidad.
        // La reserva ocurre antes de restar vidas para evitar impactos duplicados.
        float inmunidad = playerController != null
            ? Mathf.Max(0f, playerController.invulnerabilityTime) : 0f;
        proximoDanoPermitido = Time.time + Mathf.Max(0.001f, inmunidad);
        causaConocida = tipo.HasValue;
        if (tipo.HasValue)
            RegistrarCausaMuerte(tipo.Value);
        else
        {
            Debug.LogWarning("Dano aplicado sin causa: se usara el sprite de respaldo si es mortal.", this);
            if (LevelManager.Instance != null)
                LevelManager.Instance.LimpiarCausaMuerte();
        }

        vidasActuales = Mathf.Max(0, vidasActuales - dano);
        OMalley.Monitoring.RuntimeMonitor.Record("player_damage", "dano=" + dano + "; vidas=" + vidasActuales, "SistemaVidas");
        ActualizarVidas();
        ActualizarLevelManager();

        if (vidasActuales <= 0)
            Morir();
        else if (playerController != null)
            playerController.NotificarDanoAplicado();
    }

    // =====================================================
    // MUERTE POR AGUA
    // =====================================================

    public void MorirPorAgua()
    {
        MuerteInstantanea(
            ImagenDerrotaUI.TipoMuerte.Agua);
    }

    // =====================================================
    // MUERTE POR ESTRUCTURA
    // =====================================================

    public void MorirPorEstructura()
    {
        MuerteInstantanea(
            ImagenDerrotaUI.TipoMuerte.Estructura);
    }

    // =====================================================
    // MUERTE INSTANTÁNEA
    // =====================================================

    public void MuerteInstantanea(
        ImagenDerrotaUI.TipoMuerte tipo)
    {
        if (estaMuerto || (playerController != null && playerController.EstaMuerto()))
            return;

        if (tipo != ImagenDerrotaUI.TipoMuerte.Agua &&
            playerController != null && !playerController.PuedeRecibirDano())
            return;
        RegistrarCausaMuerte(tipo);

        vidasActuales = 0;

        ActualizarVidas();
        ActualizarLevelManager();

        Morir();
    }

    public void MuerteSinCausa()
    {
        if (estaMuerto)
            return;
        causaConocida = false;
        Debug.LogWarning("Muerte directa sin causa. Se usara la imagen de respaldo.", this);
        vidasActuales = 0;
        ActualizarVidas();
        ActualizarLevelManager();
        Morir();
    }

    // =====================================================
    // MUERTE DEL JUGADOR
    // =====================================================

    private void Morir()
    {
        if (estaMuerto)
            return;

        estaMuerto = true;
        OMalley.Monitoring.RuntimeMonitor.Record("player_death", "causa=" + (causaConocida ? causaMuerte.ToString() : "desconocida"), "SistemaVidas");

        Debug.Log(
            "SISTEMA DE VIDAS: OMALLEY MURIÓ.");

        Debug.Log(
            "CAUSA DE MUERTE: " +
            causaMuerte);

        // Asegurar causa en LevelManager

        if (LevelManager.Instance != null)
        {
            if (causaConocida)
                LevelManager.Instance.RegistrarCausaMuerte(causaMuerte);
            else
                LevelManager.Instance.LimpiarCausaMuerte();
        }

        // AVISAR A PLAYER CONTROLLER

        if (playerController != null)
        {
            if (causaConocida && causaMuerte == ImagenDerrotaUI.TipoMuerte.Agua)
                playerController.MorirJugadorEnAgua();
            else
                playerController.MorirJugador();
        }
        else
        {
            Debug.LogError(
                "PlayerController no encontrado.");

            if (LevelManager.Instance != null)
                LevelManager.Instance.IniciarSecuenciaDerrota();

            // Animación de respaldo

            if (animatorJugador != null &&
                TieneTrigger(animatorJugador, "Muerte"))
            {
                animatorJugador.SetTrigger("Muerte");
            }

            // Mostrar derrota de respaldo

            if (LevelManager.Instance != null)
            {
                StartCoroutine(MostrarDerrotaDeRespaldo());
            }
        }
    }

    private System.Collections.IEnumerator MostrarDerrotaDeRespaldo()
    {
        // Sin controlador, tampoco adelantar el panel al trigger de muerte.
        yield return null;
        float espera = 1.2f;
        if (animatorJugador != null)
        {
            animatorJugador.Update(0f);
            AnimatorStateInfo estado = animatorJugador.GetCurrentAnimatorStateInfo(0);
            espera = Mathf.Max(espera, estado.length);
        }
        yield return new WaitForSecondsRealtime(espera);
        if (LevelManager.Instance != null)
            LevelManager.Instance.PlayerDied();
    }

    // =====================================================
    // COMPROBAR TRIGGER
    // =====================================================

    private bool TieneTrigger(
        Animator animator,
        string nombre)
    {
        if (animator == null)
            return false;

        foreach (
            AnimatorControllerParameter parametro
            in animator.parameters)
        {
            if (parametro.name == nombre &&
                parametro.type ==
                AnimatorControllerParameterType.Trigger)
            {
                return true;
            }
        }

        return false;
    }

    // =====================================================
    // ACTUALIZAR VIDAS
    // =====================================================

    private void ActualizarVidas()
    {
        // CONTADOR DE TEXTO

        if (textoContadorVidas != null)
        {
            textoContadorVidas.text =
                " " + vidasActuales;
        }

        // CORAZÓN 1

        if (corazon1Completo != null)
        {
            corazon1Completo.SetActive(
                vidasActuales >= 1);
        }

        if (corazon1Vacio != null)
        {
            corazon1Vacio.SetActive(
                vidasActuales < 1);
        }

        // CORAZÓN 2

        if (corazon2Completo != null)
        {
            corazon2Completo.SetActive(
                vidasActuales >= 2);
        }

        if (corazon2Vacio != null)
        {
            corazon2Vacio.SetActive(
                vidasActuales < 2);
        }

        // CORAZÓN 3

        if (corazon3Completo != null)
        {
            corazon3Completo.SetActive(
                vidasActuales >= 3);
        }

        if (corazon3Vacio != null)
        {
            corazon3Vacio.SetActive(
                vidasActuales < 3);
        }
    }

    // =====================================================
    // ACTUALIZAR LEVEL MANAGER
    // =====================================================

    private void ActualizarLevelManager()
    {
        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.UpdateLives(
                vidasActuales);
        }
    }

    // =====================================================
    // CONSULTAR SI ESTÁ MUERTO
    // =====================================================

    public bool EstaMuerto()
    {
        return estaMuerto;
    }

    // =====================================================
    // CONSULTAR VIDAS ACTUALES
    // =====================================================

    public int ObtenerVidas()
    {
        return vidasActuales;
    }
}
