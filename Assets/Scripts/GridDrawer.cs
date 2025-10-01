using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasRenderer))]
public class GridDrawer : MaskableGraphic
{
    public int verticalLines = 5;   // X-axis divisions (time)
    public int horizontalLines = 5; // Y-axis divisions (price)
    public Color gridColor = new Color(1f, 1f, 1f, 0.2f); // faint white

    [Tooltip("Line thickness in pixels (physical screen pixels). Use 1 for a single pixel line.")]
    public float lineThicknessPixels = 1f;

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();

        // get rect in local units
        Rect r = rectTransform.rect;

        // find canvas scale factor (physical pixels per unit)
        Canvas parentCanvas = GetComponentInParent<Canvas>();
        float scale = parentCanvas ? parentCanvas.scaleFactor : 1f;
        if (scale <= 0f) scale = 1f;

        // convert rect edges to pixel space (round them so edges align to pixel grid)
        float xMinPx = Mathf.Round(r.xMin * scale);
        float yMinPx = Mathf.Round(r.yMin * scale);
        float widthPx = Mathf.Round(r.width * scale);
        float heightPx = Mathf.Round(r.height * scale);

        // clamp divisors
        int vCount = Mathf.Max(1, verticalLines);
        int hCount = Mathf.Max(1, horizontalLines);

        // integer pixel step (may be fractional if widthPx not divisible by vCount)
        float stepXPx = widthPx / (float)vCount;
        float stepYPx = heightPx / (float)hCount;

        // thickness in pixels, rounded to integer (at least 1)
        float thicknessPx = Mathf.Max(1f, Mathf.Round(lineThicknessPixels));
        // convert thickness back to local units
        float thicknessUnits = thicknessPx / scale;

        // vertical lines (compute in pixel space, then snap and convert back)
        for (int i = 0; i <= vCount; i++)
        {
            float xiPx = xMinPx + i * stepXPx;
            float xiPxSnapped = Mathf.Round(xiPx); // snap to integer pixel
            float x = xiPxSnapped / scale;         // back to local units

            DrawLine(vh, new Vector2(x, r.yMin), new Vector2(x, r.yMax), thicknessUnits, gridColor);
        }

        // horizontal lines
        for (int j = 0; j <= hCount; j++)
        {
            float yjPx = yMinPx + j * stepYPx;
            float yjPxSnapped = Mathf.Round(yjPx);
            float y = yjPxSnapped / scale;

            DrawLine(vh, new Vector2(r.xMin, y), new Vector2(r.xMax, y), thicknessUnits, gridColor);
        }
    }

    void DrawLine(VertexHelper vh, Vector2 p1, Vector2 p2, float thickness, Color col)
    {
        // compute perpendicular and scale by half-thickness
        Vector2 dir = (p2 - p1).normalized;
        Vector2 normal = new Vector2(-dir.y, dir.x) * (thickness * 0.5f);

        UIVertex v1 = UIVertex.simpleVert; v1.color = col; v1.position = p1 - normal;
        UIVertex v2 = UIVertex.simpleVert; v2.color = col; v2.position = p1 + normal;
        UIVertex v3 = UIVertex.simpleVert; v3.color = col; v3.position = p2 + normal;
        UIVertex v4 = UIVertex.simpleVert; v4.color = col; v4.position = p2 - normal;

        int index = vh.currentVertCount;

        vh.AddVert(v1);
        vh.AddVert(v2);
        vh.AddVert(v3);
        vh.AddVert(v4);

        vh.AddTriangle(index + 0, index + 1, index + 2);
        vh.AddTriangle(index + 2, index + 3, index + 0);
    }
}
