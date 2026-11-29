using UnityEngine;

/// <summary>Solo almacena islas terminadas; nunca posiciones ni partidas en curso.</summary>
public static class ProgresoIslas
{
    private const string Clave = "OMalley.ProgresoIslas.v1";
    public static readonly string[] Escenas = { "IslaTropical", "IslaPirata", "IslaTesoro" };
    public static int Completadas => PlayerPrefs.GetInt(Clave, 0) & 7;
    public static bool TodasCompletadas => Completadas == 7;
    public const int FragmentosPorIsla = 4;
    public static int FragmentosGuardados
    {
        get
        {
            int total = 0;
            int bits = Completadas;
            for (int i = 0; i < Escenas.Length; i++)
                if ((bits & (1 << i)) != 0) total += FragmentosPorIsla;
            return total;
        }
    }

    public static bool EstaDesbloqueada(string escena)
    {
        int indice = System.Array.IndexOf(Escenas, escena);
        if (indice < 0) return false;
        int anteriores = (1 << indice) - 1;
        return (Completadas & anteriores) == anteriores;
    }

    public static string EscenaParaJugar
    {
        get
        {
            for (int i = 0; i < Escenas.Length; i++)
                if ((Completadas & (1 << i)) == 0) return Escenas[i];
            return "MainMenu"; // La campaña terminada se repite desde el selector.
        }
    }

    public static void RegistrarCompletada(string escena, int fragmentos)
    {
        // Llegar a la meta sin el mapa completo no desbloquea la siguiente isla.
        if (fragmentos != FragmentosPorIsla) return;
        int indice = System.Array.IndexOf(Escenas, escena);
        if (indice < 0)
        {
            Debug.LogError("No se pudo guardar la isla completada: " + escena);
            return;
        }
        int nuevo = Completadas | (1 << indice);
        if (nuevo == Completadas) return;
        PlayerPrefs.SetInt(Clave, nuevo);
        PlayerPrefs.Save();
        Debug.Log("Progreso guardado: " + escena + ". Continuar en: " + EscenaParaJugar);
    }

    public static string SiguienteEscena(string actual)
    {
        int indice = System.Array.IndexOf(Escenas, actual);
        if (indice >= 0 && indice < Escenas.Length - 1 && EstaDesbloqueada(Escenas[indice + 1]))
            return Escenas[indice + 1];
        return actual == "IslaTesoro" && TodasCompletadas ? "CinematicaFinal" : "MainMenu";
    }
}
