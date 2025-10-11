using UnityEngine;
using TMPro;
using System.Collections.Generic;
using System;

public class StockManager : MonoBehaviour
{
    // events
    public event Action<Stock, Stock, float> OnSelectStock;
    public event Action<float> OnStockPriceChange;

    // variables
    public bool paused = false;
    public static StockManager Instance;
    public List<Stock> stocks = new List<Stock>();
    public Stock selectedStock;
    public float updateInterval = 1f;
    private float timer = 0f;

    void Awake()
    {
        InitializeStocks();
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        GameManager.Instance.OnPauseTime += () => SetPauseState(true);
        GameManager.Instance.OnUnpauseTime += () => SetPauseState(false);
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

            OnStockPriceChange?.Invoke(selectedStock.CurrentPrice);
        }
    }

    public void SelectStock(int index)
    {
        Stock previousStock = selectedStock;
        selectedStock = stocks[index];
        float stockHoldings = PlayerManager.Instance.GetStockHoldings(selectedStock);
        OnSelectStock?.Invoke(previousStock, selectedStock, stockHoldings);
    }

    void InitializeStocks()
    {
        stocks.Add(new Stock("Vallhalla Studios", 30f));
        stocks.Add(new Stock("Visual Tyrant Games", 30f));
        stocks.Add(new Stock("Super Spooky Studios", 30f));
        selectedStock = stocks[0];
    }

    private void SetPauseState(bool state)
    {
        paused = state;
    }
}
