using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasRenderer))]
public class StockGraphUI : MaskableGraphic
{
    public int maxPoints = 50;   // number of visible points
    public float yPadding = 10f; // extra space at top/bottom
    public float redrawInterval = 1f; // match stock tick interval
    private float redrawTimer = 0f;

    private StockManager stockManager;

    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();

        if (stockManager == null)
            return;
        if (stockManager.selectedStock == null)
            return;
        if (stockManager.selectedStock.prices.Count < 2)
            return;

        Rect r = rectTransform.rect;
        float width = r.width;
        float height = r.height;

        // get the subset of data that is visible (last maxPoints)
        int startIndex = Mathf.Max(0, stockManager.selectedStock.prices.Count - maxPoints);
        List<float> visible = stockManager.selectedStock.prices.GetRange(startIndex, stockManager.selectedStock.prices.Count - startIndex);

        float minPrice = Mathf.Min(visible.ToArray());
        float maxPrice = Mathf.Max(visible.ToArray());
        float range = Mathf.Max(1f, (maxPrice - minPrice) + yPadding);

        float stepX = width / (maxPoints - 1);

        Vector2 prevPoint = Vector2.zero;

        for (int i = 0; i < visible.Count; i++)
        {
            float normalizedY = (visible[i] - minPrice) / range;
            Vector2 newPoint = new(r.xMin + i * stepX, r.yMin + normalizedY * height);

            Color lineColor = newPoint.y > prevPoint.y ? Color.green : Color.red;

            if (i > 0)
                DrawLine(vh, prevPoint, newPoint, 2f, lineColor);

            prevPoint = newPoint;
        }
    }

    protected override void Start()
    {
        base.Start(); // or just remove this line altogether
        stockManager = StockManager.Instance;

        if (stockManager != null)
            stockManager.OnStockPriceChange += price => SetVerticesDirty();
        else
            Debug.LogError("StockManager.Instance is null when StockGraphUI.Start() runs!");
    }

    // void Update()
    // {
    //     redrawTimer += Time.deltaTime;
    //     if (redrawTimer >= redrawInterval)
    //     {
    //         redrawTimer = 0f;
    //         SetVerticesDirty(); // redraw the graph
    //     }
    // }

    void DrawLine(VertexHelper vh, Vector2 p1, Vector2 p2, float thickness, Color col)
    {
        Vector2 dir = (p2 - p1).normalized;
        Vector2 normal = new Vector2(-dir.y, dir.x) * thickness * 0.5f;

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

    public int PricesCount => stockManager.selectedStock.prices.Count;

    public (float min, float max) GetVisibleMinMax()
    {
        int startIndex = Mathf.Max(0, stockManager.selectedStock.prices.Count - maxPoints);
        List<float> visible = stockManager.selectedStock.prices.GetRange(startIndex, stockManager.selectedStock.prices.Count - startIndex);

        float min = Mathf.Min(visible.ToArray());
        float max = Mathf.Max(visible.ToArray());
        return (min, max);
    }

    public void RedrawGraph()
    {
        SetVerticesDirty();
    }
}
