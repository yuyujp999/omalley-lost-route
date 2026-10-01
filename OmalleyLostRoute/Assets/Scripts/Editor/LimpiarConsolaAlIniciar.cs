using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public static class LimpiarConsolaAlIniciar
{
    static LimpiarConsolaAlIniciar()
    {
        EditorApplication.playModeStateChanged += EstadoPlay;
    }

    private static void EstadoPlay(PlayModeStateChange estado)
    {
        if (estado == PlayModeStateChange.ExitingEditMode)
        {
            LimpiarConsola();
        }
    }

    private static void LimpiarConsola()
    {
        var tipoLogEntries = System.Type.GetType(
            "UnityEditor.LogEntries, UnityEditor.CoreModule"
        );

        var metodo = tipoLogEntries.GetMethod(
            "Clear",
            System.Reflection.BindingFlags.Static |
            System.Reflection.BindingFlags.Public
        );

        metodo.Invoke(null, null);
    }
}