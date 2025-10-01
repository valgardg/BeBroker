using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class StockManager : MonoBehaviour
{
    public static StockManager Instance;
    public List<Stock> stocks = new List<Stock>();
    public Stock selectedStock;
    public float updateInterval = 1f;
    private float timer = 0f;
    public StockGraphUI stockGraphUI;
    public TMP_Text stockNameLabel;

    void Awake()
    {
        InitializeStocks();
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {

    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= updateInterval)
        {
            timer = 0f;
            foreach (var stock in stocks)
            {
                stock.NextPrice(); // updates internal prices list
            }
        }
    }

    public void SelectStock(int index)
    {
        // deactivate all currently selected stock's log entries
        foreach (var logEntry in selectedStock.logEntries)
        {
            logEntry.SetActive(false);
        }

        if (index < 0 || index >= stocks.Count)
        {
            Debug.LogWarning($"Stock index {index} is out of range.");
            return;
        }

        selectedStock = stocks[index];
        stockNameLabel.text = selectedStock.Name;
        Debug.Log($"Selected stock: {selectedStock.Name}");
        stockGraphUI.RedrawGraph();

        foreach (var logEntry in selectedStock.logEntries)
        {
            logEntry.SetActive(true);
        }
    }

    void InitializeStocks()
    {
        stocks.Add(new Stock("Vallhalla Studios", 50f));
        stocks.Add(new Stock("Visual Tyrant Games", 50f));
        stocks.Add(new Stock("Super Spooky Studios", 50f));
        selectedStock = stocks[0];
    }
}
