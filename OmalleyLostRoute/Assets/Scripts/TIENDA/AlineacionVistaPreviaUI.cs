using UnityEngine;
using UnityEngine.Sprites;
using UnityEngine.UI;

/// <summary>Alinea el contenido visible de los PNG sin cambiar su RectTransform ni sus proporciones.</summary>
[DisallowMultipleComponent, RequireComponent(typeof(Image))]
public sealed class AlineacionVistaPreviaUI : BaseMeshEffect
{
    private Sprite referencia;
    private Rect visibleReferencia, visibleActual;

    public void Configurar(Sprite spriteReferencia, Rect contenidoReferencia)
    {
        referencia = spriteReferencia;
        visibleReferencia = contenidoReferencia;
    }

    public void Alinear(Rect contenido)
    {
        visibleActual = contenido;
        if (graphic != null) graphic.SetVerticesDirty();
    }

    public override void ModifyMesh(VertexHelper vertices)
    {
        var imagen = graphic as Image;
        if (!IsActive() || imagen == null || referencia == null || imagen.sprite == null ||
            visibleActual.height <= 0 || visibleReferencia.height <= 0) return;
        Rect dibujo = imagen.GetPixelAdjustedRect();
        if (imagen.preserveAspect)
        {
            Vector2 tamano = dibujo.size;
            float aspecto = referencia.rect.width / referencia.rect.height;
            if (tamano.x / Mathf.Max(1, tamano.y) > aspecto) dibujo.width = tamano.y * aspecto;
            else dibujo.height = tamano.x / aspecto;
            dibujo.position += Vector2.Scale(tamano - dibujo.size, imagen.rectTransform.pivot);
        }
        Vector2 unidadReferencia = dibujo.size / referencia.rect.size;
        float centro = dibujo.xMin + visibleReferencia.center.x * unidadReferencia.x;
        float suelo = dibujo.yMin + visibleReferencia.yMin * unidadReferencia.y;
        float escala = visibleReferencia.height * unidadReferencia.y / visibleActual.height;
        Sprite sprite = imagen.sprite;
        Vector4 uv = DataUtility.GetOuterUV(sprite), margen = DataUtility.GetPadding(sprite);
        Vector2 minimo = new Vector2(margen.x, margen.y);
        Vector2 extension = sprite.rect.size - minimo - new Vector2(margen.z, margen.w);
        UIVertex vertice = default;
        for (int i = 0; i < vertices.currentVertCount; i++)
        {
            vertices.PopulateUIVertex(ref vertice, i);
            Vector2 pixel = minimo + Vector2.Scale(extension, new Vector2(
                (vertice.uv0.x - uv.x) / Mathf.Max(0.000001f, uv.z - uv.x),
                (vertice.uv0.y - uv.y) / Mathf.Max(0.000001f, uv.w - uv.y)));
            vertice.position = new Vector3(centro + (pixel.x - visibleActual.center.x) * escala,
                suelo + (pixel.y - visibleActual.yMin) * escala, vertice.position.z);
            vertices.SetUIVertex(vertice, i);
        }
    }
}
