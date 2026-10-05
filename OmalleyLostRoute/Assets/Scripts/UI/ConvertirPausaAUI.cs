#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

// Convierte los hijos de PanelPausa de Sprite Renderer a Image de UI
// (y los Btn_* a Button), conservando tamaño y posición, y conecta
// los botones con PausaUI. Se usa desde el menú: Tools > Convertir PanelPausa a UI
public static class ConvertirPausaAUI
{
    [MenuItem("Tools/Convertir PanelPausa a UI")]
    public static void Convertir()
    {
        if (EditorApplication.isPlaying)
        {
            EditorUtility.DisplayDialog("Convertir PanelPausa",
                "Detén el Play primero. Los cambios hechos en Play se pierden.", "OK");
            return;
        }

        PausaUI pausa = Object.FindFirstObjectByType<PausaUI>(FindObjectsInactive.Include);
        if (pausa == null)
        {
            EditorUtility.DisplayDialog("Convertir PanelPausa",
                "No encontré el script PausaUI en la escena.", "OK");
            return;
        }

        RectTransform panel = pausa.panelPausa != null
            ? pausa.panelPausa
            : pausa.GetComponent<RectTransform>();

        Canvas canvas = panel.GetComponentInParent<Canvas>();
        if (canvas == null)
        {
            EditorUtility.DisplayDialog("Convertir PanelPausa",
                "PanelPausa no está dentro de un Canvas.", "OK");
            return;
        }

        Vector3 escalaCanvas = canvas.transform.lossyScale;

        Undo.SetCurrentGroupName("Convertir PanelPausa a UI");
        int grupoUndo = Undo.GetCurrentGroup();

        // El Image de la raíz sin sprite se vería como un rectángulo blanco
        Image imagenRaiz = panel.GetComponent<Image>();
        if (imagenRaiz != null && imagenRaiz.sprite == null)
        {
            Undo.RecordObject(imagenRaiz, "Panel transparente");
            imagenRaiz.color = new Color(1f, 1f, 1f, 0f);
        }

        // Copiamos la lista de hijos antes de modificarlos
        List<Transform> hijos = new List<Transform>();
        foreach (Transform h in panel)
            hijos.Add(h);

        Undo.RecordObject(pausa, "Conectar botones de pausa");

        int convertidos = 0;

        foreach (Transform h in hijos)
        {
            SpriteRenderer sr = h.GetComponent<SpriteRenderer>();
            if (sr == null || sr.sprite == null)
                continue;

            Sprite sprite = sr.sprite;
            Color color = sr.color;
            Bounds limites = sr.bounds;   // tamaño y posición reales en el mundo
            GameObject go = h.gameObject;
            string nombre = go.name.ToLower();

            Undo.DestroyObjectImmediate(sr);

            Image img = Undo.AddComponent<Image>(go);   // convierte Transform en RectTransform
            RectTransform rt = go.GetComponent<RectTransform>();

            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.localScale = Vector3.one;
            rt.localRotation = Quaternion.identity;
            rt.sizeDelta = new Vector2(
                limites.size.x / escalaCanvas.x,
                limites.size.y / escalaCanvas.y);
            rt.position = limites.center;

            Vector3 lp = rt.localPosition;
            lp.z = 0f;
            rt.localPosition = lp;

            img.sprite = sprite;
            img.color = color;
            img.preserveAspect = true;

            bool esBoton = nombre.StartsWith("btn");
            img.raycastTarget = esBoton;

            if (esBoton)
            {
                Button boton = Undo.AddComponent<Button>(go);
                boton.targetGraphic = img;

                if (nombre.Contains("continuar")) pausa.botonContinuar = boton;
                else if (nombre.Contains("menu")) pausa.botonMenu = boton;
                else if (nombre.Contains("reiniciar")) pausa.botonReiniciar = boton;
            }

            convertidos++;
        }

        EditorUtility.SetDirty(pausa);
        EditorSceneManager.MarkSceneDirty(panel.gameObject.scene);
        Undo.CollapseUndoOperations(grupoUndo);

        EditorUtility.DisplayDialog("Convertir PanelPausa",
            "Listo. Objetos convertidos: " + convertidos +
            "\n\nGuarda la escena (Ctrl+S) y dale Play.", "OK");
    }
}
#endif