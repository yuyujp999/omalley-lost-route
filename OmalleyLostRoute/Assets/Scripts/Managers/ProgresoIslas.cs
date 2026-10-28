using UnityEngine;

/// <summary>Solo almacena islas terminadas; nunca posiciones ni partidas en curso.</summary>
public static class ProgresoIslas
{
    private const string Clave = "OMalley.ProgresoIslas.v1";
    public static readonly string[] Escenas = { "IslaTropical", "IslaPirata", "IslaTesoro" };
    public static int Completadas => PlayerPrefs.GetInt(Clave, 0) & 7;
    public static bool TodasCompletadas => Completadas == 7;

    public static string EscenaParaJugar
    {
        get
        {
            for (int i = 0; i < Escenas.Length; i++)
                if ((Completadas & (1 << i)) == 0) return Escenas[i];
            return Escenas[0];
        }
    }

    public static void RegistrarCompletada(string escena)
    {
        int indice = System.Array.IndexOf(Escenas, escena);
        if (indice < 0) return;
        int nuevo = Completadas | (1 << indice);
        if (nuevo == Completadas) return;
        PlayerPrefs.SetInt(Clave, nuevo);
        PlayerPrefs.Save();
    }

    public static string SiguienteEscena(string actual)
    {
        int indice = System.Array.IndexOf(Escenas, actual);
        return indice >= 0 && indice < Escenas.Length - 1 ? Escenas[indice + 1] : "MainMenu";
    }
}
