using System;
using System.IO;
using UnityEditor;
using UnityEngine;

// Herramienta manual: no participa en el juego ni modifica escenas o preferencias ajenas.
public static class ReiniciarProgresoPrueba
{
    private const string Clave = "OMalley.ProgresoIslas.v1";
    private const string Menu = "Tools/O'Malley/Progreso de prueba/";

    [Serializable]
    private class Respaldo
    {
        public string clave = Clave;
        public bool existia;
        public int valor;
        public string fechaUtc;
        public string proyecto;
    }

    [MenuItem(Menu + "Consultar estado")]
    private static void Consultar()
    {
        int bits = ProgresoIslas.Completadas;
        EditorUtility.DisplayDialog("Progreso guardado",
            Clave + " = " + PlayerPrefs.GetInt(Clave, 0) +
            " (existe: " + PlayerPrefs.HasKey(Clave) + ")\n\n" +
            "Tropical completada: " + ((bits & 1) != 0) + "\n" +
            "Pirata completada: " + ((bits & 2) != 0) + "\n" +
            "Tesoro completada: " + ((bits & 4) != 0) + "\n" +
            "Escena para jugar: " + ProgresoIslas.EscenaParaJugar +
            "\nFragmentos guardados: " + ProgresoIslas.FragmentosGuardados + "/12" +
            "\n\nSolo se conservan los cuatro fragmentos de cada isla completada. No se guarda el recorrido parcial.", "Aceptar");
    }

    [MenuItem(Menu + "Respaldar y reiniciar")]
    private static void Reiniciar()
    {
        if (!EditorUtility.DisplayDialog("Reiniciar progreso de prueba",
            "Se respaldara y eliminara unicamente " + Clave +
            ".\nNo se borraran audio, controles ni otras preferencias.\nDeten Play Mode antes de continuar.",
            "Respaldar y reiniciar", "Cancelar")) return;

        string ruta = EditorUtility.SaveFilePanel("Guardar respaldo antes del reinicio", "",
            "OMalley-progreso-" + DateTime.UtcNow.ToString("yyyyMMdd-HHmmss") + ".json", "json");
        if (string.IsNullOrEmpty(ruta)) return;
        try
        {
            var copia = new Respaldo { existia = PlayerPrefs.HasKey(Clave),
                valor = PlayerPrefs.GetInt(Clave, 0), fechaUtc = DateTime.UtcNow.ToString("O"),
                proyecto = Application.dataPath };
            File.WriteAllText(ruta, JsonUtility.ToJson(copia, true));
            PlayerPrefs.DeleteKey(Clave);
            PlayerPrefs.Save();
            Debug.Log("Progreso de prueba reiniciado. Respaldo: " + ruta);
            Consultar();
        }
        catch (Exception error)
        {
            Debug.LogException(error);
            EditorUtility.DisplayDialog("No se pudo completar el reinicio", error.Message, "Aceptar");
        }
    }

    [MenuItem(Menu + "Restaurar respaldo")]
    private static void Restaurar()
    {
        string ruta = EditorUtility.OpenFilePanel("Seleccionar respaldo de progreso", "", "json");
        if (string.IsNullOrEmpty(ruta)) return;
        try
        {
            var copia = JsonUtility.FromJson<Respaldo>(File.ReadAllText(ruta));
            if (copia == null || copia.clave != Clave || copia.proyecto != Application.dataPath ||
                string.IsNullOrEmpty(copia.fechaUtc))
                throw new InvalidDataException("El respaldo no corresponde al progreso de este proyecto.");
            if (!EditorUtility.DisplayDialog("Restaurar progreso",
                "Se reemplazara solo " + Clave + " con el respaldo de " + copia.fechaUtc + ".",
                "Restaurar", "Cancelar")) return;
            if (copia.existia) PlayerPrefs.SetInt(Clave, copia.valor);
            else PlayerPrefs.DeleteKey(Clave);
            PlayerPrefs.Save();
            Consultar();
        }
        catch (Exception error)
        {
            Debug.LogException(error);
            EditorUtility.DisplayDialog("No se pudo restaurar", error.Message, "Aceptar");
        }
    }

    [MenuItem(Menu + "Consultar estado", true)]
    [MenuItem(Menu + "Respaldar y reiniciar", true)]
    [MenuItem(Menu + "Restaurar respaldo", true)]
    private static bool FueraDePlayMode() => !EditorApplication.isPlayingOrWillChangePlaymode;
}
