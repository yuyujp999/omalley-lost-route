using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public static class MostrarIslasEditor
{
    [MenuItem("O'Malley/Mostrar ISLAS para acomodar")]
    private static void Mostrar()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogWarning("Deten Play Mode antes de acomodar ISLAS.");
            return;
        }
        MainMenuManager menu = null;
        foreach (var candidato in Resources.FindObjectsOfTypeAll<MainMenuManager>())
            if (candidato.gameObject.scene.IsValid() && candidato.gameObject.scene.name == "MainMenu")
            { menu = candidato; break; }
        if (menu == null || menu.botonCreditos == null || menu.imagenIslas == null)
        {
            Debug.LogWarning("Abre MainMenu y comprueba las referencias del MenuManager.");
            return;
        }
        RectTransform creditos = menu.botonCreditos;
        Transform existente = creditos.parent.Find("BtnIslas");
        GameObject objeto;
        if (existente != null)
        {
            objeto = existente.gameObject;
            Undo.RecordObject(objeto, "Mostrar ISLAS");
        }
        else
        {
            objeto = new GameObject("BtnIslas", typeof(RectTransform), typeof(Image), typeof(Button));
            Undo.RegisterCreatedObjectUndo(objeto, "Crear ISLAS editable");
            objeto.transform.SetParent(creditos.parent, false);
            objeto.layer = creditos.gameObject.layer;
            var rect = (RectTransform)objeto.transform;
            rect.anchorMin = creditos.anchorMin;
            rect.anchorMax = creditos.anchorMax;
            rect.pivot = creditos.pivot;
            rect.sizeDelta = creditos.sizeDelta;
            rect.localScale = creditos.localScale;
            rect.anchoredPosition = creditos.anchoredPosition -
                new Vector2(creditos.rect.width * creditos.localScale.x + 12f, 0f);
            Image imagen = objeto.GetComponent<Image>();
            imagen.sprite = menu.imagenIslas;
            imagen.preserveAspect = true;
            Button boton = objeto.GetComponent<Button>();
            boton.targetGraphic = imagen;
            boton.transition = Selectable.Transition.SpriteSwap;
            boton.spriteState = new SpriteState {
                highlightedSprite = menu.imagenIslasSeleccionada,
                selectedSprite = menu.imagenIslasSeleccionada,
                pressedSprite = menu.imagenIslasSeleccionada };
        }
        objeto.SetActive(true);
        Selection.activeGameObject = objeto;
        EditorGUIUtility.PingObject(objeto);
        EditorSceneManager.MarkSceneDirty(objeto.scene);
    }
}
