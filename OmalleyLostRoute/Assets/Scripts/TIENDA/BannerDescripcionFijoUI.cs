using System;
using UnityEngine;
using UnityEngine.Sprites;
using UnityEngine.UI;

/// <summary>Iguala el marco visible al de Azul sin tocar PNG, RectTransform ni orden de dibujo.</summary>
[DisallowMultipleComponent, RequireComponent(typeof(Image))]
public sealed class BannerDescripcionFijoUI : BaseMeshEffect
{
    [Serializable]
    public struct Contenido
    {
        public Sprite sprite;
        public Rect visible;
    }

    public Contenido referencia;
    public Contenido[] banners;

    public override void ModifyMesh(VertexHelper vertices)
    {
        var imagen = graphic as Image;
        if (!IsActive() || imagen == null || imagen.overrideSprite == null ||
            referencia.sprite == null || banners == null) return;
        Sprite sprite = imagen.overrideSprite;
        Rect visible = default;
        foreach (var banner in banners)
            if (banner.sprite == sprite) { visible = banner.visible; break; }
        if (visible.width <= 0 || visible.height <= 0) return;

        // Reproducir el rectangulo original de Azul, incluido preserveAspect.
        Rect dibujo = imagen.GetPixelAdjustedRect();
        if (imagen.preserveAspect)
        {
            Vector2 tamano = dibujo.size;
            float aspecto = referencia.sprite.rect.width / referencia.sprite.rect.height;
            if (tamano.x / Mathf.Max(1, tamano.y) > aspecto) dibujo.width = tamano.y * aspecto;
            else dibujo.height = tamano.x / aspecto;
            dibujo.position += Vector2.Scale(tamano - dibujo.size, imagen.rectTransform.pivot);
        }
        Vector2 unidad = dibujo.size / referencia.sprite.rect.size;
        Rect destino = new Rect(dibujo.position + Vector2.Scale(referencia.visible.position, unidad),
            Vector2.Scale(referencia.visible.size, unidad));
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
            vertice.position = new Vector3(
                destino.xMin + (pixel.x - visible.xMin) / visible.width * destino.width,
                destino.yMin + (pixel.y - visible.yMin) / visible.height * destino.height,
                vertice.position.z);
            vertices.SetUIVertex(vertice, i);
        }
    }
}
