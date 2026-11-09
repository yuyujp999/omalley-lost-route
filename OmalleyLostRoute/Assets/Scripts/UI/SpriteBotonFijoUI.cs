using UnityEngine;
using UnityEngine.Sprites;
using UnityEngine.UI;

/// <summary>Mantiene el area dibujada del sprite normal al cambiar de estado.
/// No modifica el RectTransform, el sprite asignado ni los eventos del boton.</summary>
[DisallowMultipleComponent, RequireComponent(typeof(Image))]
public sealed class SpriteBotonFijoUI : BaseMeshEffect
{
    [Header("Alineacion opcional del dibujo visible (pixeles dentro del sprite)")]
    [SerializeField] private bool alinearContenido;
    [SerializeField] private Sprite spriteContenido;
    [SerializeField] private Rect contenidoNormal;
    [SerializeField] private Rect contenidoAlternativo;
    [System.Serializable]
    public struct EstadoContenido
    {
        public Sprite sprite;
        public Rect visible;
    }
    [SerializeField] private EstadoContenido[] estadosContenido;

    public void CopiarAlineacion(SpriteBotonFijoUI origen)
    {
        alinearContenido = origen.alinearContenido;
        spriteContenido = origen.spriteContenido;
        contenidoNormal = origen.contenidoNormal;
        contenidoAlternativo = origen.contenidoAlternativo;
        estadosContenido = origen.estadosContenido;
        if (graphic != null) graphic.SetVerticesDirty();
    }

    public override void ModifyMesh(VertexHelper vertices)
    {
        if (!IsActive() || vertices.currentVertCount == 0) return;
        Image imagen = graphic as Image;
        if (imagen == null || imagen.sprite == null || imagen.type != Image.Type.Simple ||
            imagen.overrideSprite == imagen.sprite) return;

        // Reproducir el rectangulo del estado normal, incluyendo su padding
        // de importacion, para conservar exactamente su presentacion actual.
        Sprite normal = imagen.sprite;
        Rect destino = imagen.GetPixelAdjustedRect();
        if (imagen.preserveAspect)
        {
            float aspecto = normal.rect.width / normal.rect.height;
            Vector2 tamano = destino.size;
            if (tamano.x / tamano.y > aspecto) destino.width = tamano.y * aspecto;
            else destino.height = tamano.x / aspecto;
            destino.position += Vector2.Scale(tamano - destino.size, imagen.rectTransform.pivot);
        }
        Vector4 padding = DataUtility.GetPadding(normal);
        Vector2 minimo = destino.min + Vector2.Scale(destino.size,
            new Vector2(padding.x / normal.rect.width, padding.y / normal.rect.height));
        Vector2 maximo = destino.max - Vector2.Scale(destino.size,
            new Vector2(padding.z / normal.rect.width, padding.w / normal.rect.height));

        // Igualar solo las cajas externas no compensa los margenes transparentes
        // distintos dentro de las imagenes. Esta opcion se habilita solo en Credits.
        Sprite actual = imagen.overrideSprite;
        Rect visible = actual == spriteContenido ? contenidoAlternativo : default;
        if (estadosContenido != null)
            foreach (var estado in estadosContenido)
                if (actual == estado.sprite) { visible = estado.visible; break; }
        if (alinearContenido &&
            contenidoNormal.width > 0f && contenidoNormal.height > 0f &&
            visible.width > 0f && visible.height > 0f)
        {
            Vector4 margen = DataUtility.GetPadding(actual);
            Vector2 escala = new Vector2(
                contenidoNormal.width / visible.width,
                contenidoNormal.height / visible.height);
            Vector2 desde = new Vector2(margen.x, margen.y);
            Vector2 hasta = actual.rect.size - new Vector2(margen.z, margen.w);
            Vector2 normalDesde = contenidoNormal.min + Vector2.Scale(desde - visible.min, escala);
            Vector2 normalHasta = contenidoNormal.min + Vector2.Scale(hasta - visible.min, escala);
            Vector2 unidades = new Vector2(destino.width / normal.rect.width, destino.height / normal.rect.height);
            minimo = destino.min + Vector2.Scale(normalDesde, unidades);
            maximo = destino.min + Vector2.Scale(normalHasta, unidades);
        }

        UIVertex vertice = default;
        Vector2 actualMin = new Vector2(float.PositiveInfinity, float.PositiveInfinity);
        Vector2 actualMax = new Vector2(float.NegativeInfinity, float.NegativeInfinity);
        for (int i = 0; i < vertices.currentVertCount; i++)
        {
            vertices.PopulateUIVertex(ref vertice, i);
            actualMin = Vector2.Min(actualMin, vertice.position);
            actualMax = Vector2.Max(actualMax, vertice.position);
        }
        Vector2 extension = actualMax - actualMin;
        if (extension.x <= 0f || extension.y <= 0f) return;
        for (int i = 0; i < vertices.currentVertCount; i++)
        {
            vertices.PopulateUIVertex(ref vertice, i);
            Vector3 posicion = vertice.position;
            posicion.x = Mathf.Lerp(minimo.x, maximo.x, (posicion.x - actualMin.x) / extension.x);
            posicion.y = Mathf.Lerp(minimo.y, maximo.y, (posicion.y - actualMin.y) / extension.y);
            vertice.position = posicion;
            vertices.SetUIVertex(vertice, i);
        }
    }
}
