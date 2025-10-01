using UnityEngine;
using TMPro;

public class PriceAxis : MonoBehaviour
{
    public StockGraphUI graph;
    public RectTransform labelPrefab;
    public int divisions = 5;

    private StockManager stockManager;
    private RectTransform[] labels;

    void Start()
    {
        stockManager = StockManager.Instance;
        labels = new RectTransform[divisions + 1];
        for (int i = 0; i <= divisions; i++)
        {
            labels[i] = Instantiate(labelPrefab, transform);
        }
    }

    void Update()
    {
        if (stockManager.selectedStock.prices.Count < 2) return;

        Rect r = graph.rectTransform.rect;
        var (min, max) = graph.GetVisibleMinMax();

        for (int i = 0; i <= divisions; i++)
        {
            float t = i / (float)divisions;
            float y = r.yMin + t * r.height;
            float value = Mathf.Lerp(min, max, t);

            labels[i].anchoredPosition = new Vector2(-40f, y); // to the left
            labels[i].GetComponent<TMP_Text>().text = value.ToString("F1");
        }
    }
}
