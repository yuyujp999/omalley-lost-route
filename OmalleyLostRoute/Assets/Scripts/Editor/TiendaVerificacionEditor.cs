using System.IO;
using UnityEditor;
using UnityEditor.TestTools.TestRunner.Api;
using UnityEngine;

/// <summary>Ejecuta las pruebas de tienda y deja un informe XML sin editar escenas.</summary>
[InitializeOnLoad]
public static class TiendaVerificacionEditor
{
    private static TestRunnerApi api;
    private const string Solicitud = "Temp/TiendaQA/ejecutar.flag";

    static TiendaVerificacionEditor() { EditorApplication.update += RevisarSolicitud; }

    private static void RevisarSolicitud()
    {
        if (!File.Exists(Solicitud) || EditorApplication.isCompiling || EditorApplication.isUpdating ||
            EditorApplication.isPlayingOrWillChangePlaymode) return;
        string solicitud = File.ReadAllText(Solicitud).Trim();
        File.Delete(Solicitud);
        if (solicitud == "recargar MainMenu")
        {
            UnityEditor.SceneManagement.EditorSceneManager.OpenScene("Assets/ESCENAS/MainMenu.unity");
            return;
        }
        Ejecutar();
    }

    [MenuItem("O'Malley/Tienda/Ejecutar pruebas")]
    public static void Ejecutar()
    {
        Directory.CreateDirectory("Temp/TiendaQA");
        api = ScriptableObject.CreateInstance<TestRunnerApi>();
        api.RegisterCallbacks(new Resultados());
        api.Execute(new ExecutionSettings(new Filter {
            testMode = TestMode.EditMode, assemblyNames = new[] { "OMalley.Tienda.Tests" }
        }));
    }

    private sealed class Resultados : ICallbacks
    {
        public void RunStarted(ITestAdaptor testsToRun) { }
        public void TestStarted(ITestAdaptor test) { }
        public void TestFinished(ITestResultAdaptor result) { }
        public void RunFinished(ITestResultAdaptor result)
        {
            File.WriteAllText("Temp/TiendaQA/resultados.xml", result.ToXml().OuterXml);
            Debug.Log($"Tienda QA: {result.PassCount} correctas, {result.FailCount} fallidas.");
        }
    }
}
