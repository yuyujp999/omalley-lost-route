using UnityEngine;
using TMPro;
using System.Collections;

public class ContadorMonedas : MonoBehaviour
{
    public static ContadorMonedas instancia;

    [Header("HUD")]
    public TMP_Text textoMonedas;

    [Header("MONEDAS DOBLES")]
    [Tooltip("Duración de la Bolsa de Oro.")]
    public float duracionMonedasDobles = 8f;

    private int monedas = 0;

    private bool monedasDoblesActivas = false;

    private Coroutine rutinaMonedasDobles;

    public bool MonedasDoblesActivas
    {
        get
        {
            return monedasDoblesActivas;
        }
    }

    // Total de monedas recogidas (ya con el x2 aplicado).
    public int TotalMonedas
    {
        get
        {
            return monedas;
        }
    }

    private void Awake()
    {
        instancia = this;
    }

    private void Start()
    {
        ActualizarTexto();
    }

    private void OnDestroy()
    {
        if (instancia == this)
            instancia = null;
    }

    // =========================================================
    // AGREGAR UNA MONEDA
    // =========================================================

    public void AgregarMoneda()
    {
        AgregarMoneda(1);
    }

    public void AgregarMoneda(int cantidad)
    {
        if (LevelManager.Instance != null && !LevelManager.Instance.IntentoActivo)
            return;
        int cantidadFinal = cantidad;

        // Si la Bolsa de Oro está activa, las monedas valen x2
        if (monedasDoblesActivas)
        {
            cantidadFinal *= 2;
        }

        monedas += cantidadFinal;
        OMalley.Monitoring.RuntimeMonitor.Record("coin_collected", "cantidad=" + cantidadFinal + "; total=" + monedas, "ContadorMonedas");

        ActualizarTexto();

        Debug.Log(
            "Moneda recogida: +" +
            cantidadFinal +
            " | Total: " +
            monedas
        );
    }

    // =========================================================
    // AGREGAR VARIAS MONEDAS DIRECTAMENTE
    // =========================================================

    public void AgregarMonedas(int cantidad)
    {
        if (LevelManager.Instance != null && !LevelManager.Instance.IntentoActivo)
            return;
        monedas += cantidad;
        OMalley.Monitoring.RuntimeMonitor.Record("coins_added", "cantidad=" + cantidad + "; total=" + monedas, "ContadorMonedas");

        ActualizarTexto();
    }

    // =========================================================
    // ACTIVAR BOLSA DE ORO
    // =========================================================

    public void ActivarMonedasDobles(float duracion)
    {
        // Si ya estaba activa, reiniciamos el tiempo
        if (rutinaMonedasDobles != null)
        {
            StopCoroutine(rutinaMonedasDobles);
        }

        monedasDoblesActivas = true;

        rutinaMonedasDobles =
            StartCoroutine(
                RutinaMonedasDobles(duracion)
            );
    }

    // =========================================================
    // DURACIÓN DE LA BOLSA
    // =========================================================

    private IEnumerator RutinaMonedasDobles(float duracion)
    {
        yield return new WaitForSeconds(duracion);

        monedasDoblesActivas = false;

        rutinaMonedasDobles = null;
    }

    // =========================================================
    // ACTUALIZAR HUD
    // =========================================================

    private void ActualizarTexto()
    {
        if (textoMonedas != null)
        {
            textoMonedas.text =
                monedas.ToString("D3");
        }
    }
}
