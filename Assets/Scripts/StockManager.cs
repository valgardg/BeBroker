using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class StockManager : MonoBehaviour
{
    public bool paused = false;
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
        // pause updates
        if (paused) { return; }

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
        stocks.Add(new Stock("Vallhalla Studios", 30f));
        stocks.Add(new Stock("Visual Tyrant Games", 30f));
        stocks.Add(new Stock("Super Spooky Studios", 30f));
        selectedStock = stocks[0];
    }

    public void SetPauseState(bool state)
    {
        paused = state;
    }
}
