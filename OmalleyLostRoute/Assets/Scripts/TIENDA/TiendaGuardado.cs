using System;
using UnityEngine;

/// <summary>Saldo, compras y equipo se escriben juntos en una unica clave de PlayerPrefs.</summary>
public static class TiendaGuardado
{
    public const string Clave = "OMalley.Tienda.v1";
    public static event Action Cambio;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ReiniciarEventos() => Cambio = null;

    public static TiendaDatos Leer()
    {
        var datos = new TiendaDatos();
        if (PlayerPrefs.HasKey(Clave))
        {
            try { datos = JsonUtility.FromJson<TiendaDatos>(PlayerPrefs.GetString(Clave)) ?? datos; }
            catch (ArgumentException) { Debug.LogWarning("No se pudo leer el guardado de tienda."); }
        }
        datos.Validar();
        return datos;
    }

    private static void Guardar(TiendaDatos datos)
    {
        PlayerPrefs.SetString(Clave, JsonUtility.ToJson(datos));
        PlayerPrefs.Save();
        Cambio?.Invoke();
    }

    public static bool Comprar(int conjunto)
    {
        var datos = Leer();
        if (!datos.Comprar(conjunto)) return false;
        Guardar(datos);
        OMalley.Monitoring.RuntimeMonitor.Record("store_purchase", "conjunto=" + conjunto, "TiendaGuardado");
        return true;
    }

    public static bool Equipar(int conjunto)
    {
        var datos = Leer();
        if (!datos.Equipar(conjunto)) return false;
        Guardar(datos);
        return true;
    }

    public static bool AcreditarIntento(string intento, int cantidad)
    {
        var datos = Leer();
        if (!datos.AcreditarIntento(intento, cantidad)) return false;
        Guardar(datos);
        return true;
    }

    // Compatibilidad con llamadas anteriores; usa la misma transaccion y clave.
    public static bool AcreditarVictoria(string intento, int cantidad) => AcreditarIntento(intento, cantidad);
}
