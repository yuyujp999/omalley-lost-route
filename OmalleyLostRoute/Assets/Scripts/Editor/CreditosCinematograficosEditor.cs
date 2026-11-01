using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[CustomEditor(typeof(CreditosCinematograficos))]
public sealed class CreditosCinematograficosEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        EditorGUILayout.HelpBox("El recorrido comienza desde abajo al abrir el panel. La vista previa muestra la primera sección sin entrar en Play.", MessageType.Info);
        if (Application.isPlaying || !GUILayout.Button("Vista previa de distribución")) return;
        var creditos = (CreditosCinematograficos)target;
        Undo.RegisterFullObjectHierarchyUndo(creditos.gameObject, "Distribuir créditos actuales");
        Canvas.ForceUpdateCanvases();
        creditos.Distribuir();
        var rect = (RectTransform)creditos.transform;
        var mascara = rect.parent as RectTransform;
        if (mascara) rect.anchoredPosition = new Vector2(0, mascara.rect.height - 24);
        EditorSceneManager.MarkSceneDirty(creditos.gameObject.scene);
    }
}
