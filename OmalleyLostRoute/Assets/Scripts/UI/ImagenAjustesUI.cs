using UnityEngine;
using UnityEngine.Sprites;
using UnityEngine.UI;

// Presentation-only crop of existing imported sprites. No new texture or sprite assets.
// Slider fill remains native Image.Filled; end caps keep their round proportions.
[AddComponentMenu("Omalley/UI/Imagen Ajustes")]
public sealed class ImagenAjustesUI : Image
{
    [SerializeField] Rect regionNormalizada = new Rect(0, 0, 1, 1);
    [SerializeField] bool conservarExtremos;

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();
        Sprite actual = overrideSprite;
        if (!actual || regionNormalizada.width <= 0 || regionNormalizada.height <= 0) return;
        Rect destino = GetPixelAdjustedRect();
        if (destino.width <= 0 || destino.height <= 0) return;
        float aspecto = actual.rect.width * regionNormalizada.width /
            (actual.rect.height * regionNormalizada.height);
        if (preserveAspect)
        {
            Vector2 antes = destino.size;
            if (destino.width / destino.height > aspecto) destino.width = destino.height * aspecto;
            else destino.height = destino.width / aspecto;
            destino.position += Vector2.Scale(antes - destino.size, rectTransform.pivot);
        }
        Vector4 uv = DataUtility.GetOuterUV(actual);
        float u0 = Mathf.Lerp(uv.x, uv.z, regionNormalizada.xMin);
        float u1 = Mathf.Lerp(uv.x, uv.z, regionNormalizada.xMax);
        float v0 = Mathf.Lerp(uv.y, uv.w, regionNormalizada.yMin);
        float v1 = Mathf.Lerp(uv.y, uv.w, regionNormalizada.yMax);
        float limite = destino.xMin + destino.width * (type == Type.Filled ? fillAmount : 1f);
        if (conservarExtremos)
        {
            float borde = Mathf.Min(destino.height * 0.5f, destino.width * 0.5f);
            float uvBorde = Mathf.Min(0.5f, 0.5f / aspecto) * (u1 - u0);
            Cuadro(vh, destino.xMin, destino.xMin + borde, u0, u0 + uvBorde, destino, limite, v0, v1);
            Cuadro(vh, destino.xMin + borde, destino.xMax - borde, u0 + uvBorde, u1 - uvBorde, destino, limite, v0, v1);
            Cuadro(vh, destino.xMax - borde, destino.xMax, u1 - uvBorde, u1, destino, limite, v0, v1);
        }
        else Cuadro(vh, destino.xMin, destino.xMax, u0, u1, destino, limite, v0, v1);
    }

    void Cuadro(VertexHelper vh, float x0, float x1, float u0, float u1,
        Rect destino, float limite, float v0, float v1)
    {
        if (x0 >= limite || x1 <= x0) return;
        float fin = Mathf.Min(x1, limite);
        float uf = Mathf.Lerp(u0, u1, (fin - x0) / (x1 - x0));
        int n = vh.currentVertCount;
        vh.AddVert(new Vector3(x0, destino.yMin), color, new Vector2(u0, v0));
        vh.AddVert(new Vector3(x0, destino.yMax), color, new Vector2(u0, v1));
        vh.AddVert(new Vector3(fin, destino.yMax), color, new Vector2(uf, v1));
        vh.AddVert(new Vector3(fin, destino.yMin), color, new Vector2(uf, v0));
        vh.AddTriangle(n, n + 1, n + 2);
        vh.AddTriangle(n + 2, n + 3, n);
    }
}
