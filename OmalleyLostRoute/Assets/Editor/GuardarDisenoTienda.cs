using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Solo Editor: aplica a los objetos existentes y guarda mediante Unity, una sola vez.
[InitializeOnLoad]
public static class GuardarDisenoTienda
{
    private const string Escena = "Assets/ESCENAS/MainMenu.unity";
    private const string Recurso = "Assets/IMAGENES/PANTALLA_INICIO/TIENDA/resplandor_dorado.png";
    private const string Comprobante = "Library/TiendaVisualGuardada-v1.txt";

    static GuardarDisenoTienda()
    {
        if (!File.Exists(Comprobante)) EditorApplication.delayCall += GuardarAutomaticamente;
    }

    private static void GuardarAutomaticamente()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || File.Exists(Comprobante)) return;
        Scene escena = SceneManager.GetSceneByPath(Escena);
        if (escena.IsValid() && escena.isLoaded) Guardar(escena);
    }

    [MenuItem("O'Malley/Tienda/Aplicar ajustes y GUARDAR MainMenu")]
    public static void GuardarDesdeMenu()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            Debug.LogWarning("Deten Play Mode antes de guardar el diseno de la tienda.");
            return;
        }
        Scene escena = SceneManager.GetSceneByPath(Escena);
        if (!escena.IsValid() || !escena.isLoaded)
        {
            Debug.LogWarning("Abre Assets/ESCENAS/MainMenu.unity y ejecuta nuevamente este menu.");
            return;
        }
        Guardar(escena);
    }

    private static RectTransform Rect(Transform padre, string nombre)
    {
        Transform hijo = padre.Find(nombre);
        if (hijo == null || !(hijo is RectTransform))
            throw new InvalidOperationException("Falta el objeto existente de tienda: " + nombre);
        return (RectTransform)hijo;
    }

    private static void Limites(RectTransform rect, float izquierda, float abajo, float derecha, float arriba)
    {
        Undo.RecordObject(rect, "Acomodar tienda");
        rect.anchorMin = new Vector2(izquierda, abajo);
        rect.anchorMax = new Vector2(derecha, arriba);
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = Vector2.zero;
    }

    private static void Caja(RectTransform rect, float x, float y, float ancho, float alto)
    {
        Limites(rect, x / 1484f, 1f - (y + alto) / 946f,
            (x + ancho) / 1484f, 1f - y / 946f);
    }

    private static void Guardar(Scene escena)
    {
        try
        {
            Transform panel = null;
            foreach (GameObject raiz in escena.GetRootGameObjects())
            {
                if (raiz.name != "Canvas") continue;
                panel = raiz.transform.Find("PanelTienda");
                break;
            }
            if (panel == null) throw new InvalidOperationException("No existe Canvas/PanelTienda.");
            RectTransform composicion = Rect(panel, "ComposicionTienda");
            RectTransform marco = Rect(composicion, "MarcoTienda");
            RectTransform conjuntos = Rect(marco, "ContenedorConjuntos");
            RectTransform previa = Rect(marco, "ContenedorVistaPrevia");
            string[] nombres = { "TarjetaClasico", "TarjetaAzul", "TarjetaCarmesi", "TarjetaImperial" };
            var tarjetas = new RectTransform[4];
            // Validar todas las referencias antes de aplicar cualquier cambio.
            for (int i = 0; i < nombres.Length; i++)
            {
                tarjetas[i] = Rect(conjuntos, nombres[i]);
                Rect(tarjetas[i], "Marco");
                Rect(tarjetas[i], "Personaje");
                Rect(tarjetas[i], "Banner");
                Rect(tarjetas[i], i == 0 ? "Estado" : "Precio");
            }
            RectTransform plataforma = Rect(previa, "Base");
            RectTransform personaje = Rect(previa, "PersonajeClasico");
            RectTransform descripcion = Rect(previa, "BannerDescripcion");
            Rect(previa, "MarcoVistaPrevia");
            Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Recurso);
            if (sprite == null) throw new InvalidOperationException("No se importo el sprite " + Recurso);

            Limites(composicion, .055f, .015f, .945f, .985f);
            for (int i = 0; i < tarjetas.Length; i++)
            {
                RectTransform tarjeta = tarjetas[i];
                Caja(tarjeta, i % 2 == 0 ? 145f : 405f, i < 2 ? 255f : 555f, 250f, 290f);
                Limites(Rect(tarjeta, "Marco"), 0f, 0f, 1f, 1f);
                Limites(Rect(tarjeta, "Personaje"), .12f, .26f, .88f, .95f);
                Limites(Rect(tarjeta, "Banner"), .055f, .17f, .945f, .36f);
                Limites(Rect(tarjeta, i == 0 ? "Estado" : "Precio"), .17f, .045f, .83f, .19f);
            }
            Caja(previa, 650f, 252f, 620f, 596f);
            Limites(plataforma, .15f, .19f, .85f, .46f);
            Limites(personaje, .24f, .388f, .76f, .83f);
            Limites(descripcion, .105f, .025f, .895f, .255f);
            Transform existente = previa.Find("ResplandorDorado");
            GameObject destello;
            if (existente == null)
            {
                destello = new GameObject("ResplandorDorado", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                Undo.RegisterCreatedObjectUndo(destello, "Agregar destello tienda");
                destello.transform.SetParent(previa, false);
                destello.layer = previa.gameObject.layer;
            }
            else destello = existente.gameObject;
            Image imagen = destello.GetComponent<Image>();
            if (imagen == null) imagen = Undo.AddComponent<Image>(destello);
            Undo.RecordObject(imagen, "Configurar destello tienda");
            imagen.sprite = sprite;
            imagen.color = new Color(1f, 1f, 1f, .55f);
            imagen.preserveAspect = true;
            imagen.raycastTarget = false;
            Limites((RectTransform)destello.transform, .1f, .2f, .9f, .92f);
            Undo.RecordObject(destello.transform, "Ordenar destello tienda");
            destello.transform.SetAsFirstSibling();

            EditorSceneManager.MarkSceneDirty(escena);
            if (!EditorSceneManager.SaveScene(escena, Escena))
                throw new IOException("Unity no pudo guardar MainMenu.");
            File.WriteAllText(Comprobante, "Guardada por Unity: " + DateTime.UtcNow.ToString("O") + "\n" + Escena);
            Debug.Log("TIENDA GUARDADA EN UNITY: tarjetas, vista previa y destello. MainMenu guardada correctamente.", panel);
        }
        catch (Exception error)
        {
            Debug.LogError("No se pudo completar el guardado de la tienda: " + error.Message);
        }
    }
}
