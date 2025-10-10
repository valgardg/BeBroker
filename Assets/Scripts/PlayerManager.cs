using UnityEngine;
using TMPro;
using System;
using System.Collections.Generic;

public class PlayerManager : MonoBehaviour
{
    // events
    public event Action<Transaction> OnStockTransaction;
    public event Action<float> OnHoldingsChanged;
    public event Action<float> OnMoneyChanged;
    public event Action ClearBuyInput;
    public event Action ClearSellInput;

    // variables
    public static PlayerManager Instance;
    public float moneyAmount = 200f;
    StockManager stockManager;

    // A dictionary to store stock counts for each stock
    private Dictionary<Stock, float> stockCounts = new Dictionary<Stock, float>();

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // subscribe to UI events
        UIManager.Instance.OnTriggerBuyWholeShares += BuyWholeShares;
        UIManager.Instance.OnTriggerBuyMaxShares += BuyMaxShares;
        UIManager.Instance.OnTriggerBuySharesByDollarAmount += BuySharesByDollarAmount;
        UIManager.Instance.OnTriggerSellWholeShares += SellWholeShares;
        UIManager.Instance.OnTriggerSellMaxShares += SellMaxShares;
        UIManager.Instance.OnTriggerSellSharesByDollarAmount += SellSharesByDollarAmount;
        // initialize stock manager and stock counts
        stockManager = StockManager.Instance;
        foreach (Stock stock in stockManager.stocks)
        {
            stockCounts[stock] = 0;
        }
        // update starting money amount
        OnMoneyChanged?.Invoke(moneyAmount);
    }

    public void BuyWholeShares(int amount)
    {
        var selectedStock = stockManager.selectedStock;
        var dollarAmount = selectedStock.CurrentPrice * amount;
        BuySharesByDollarAmount(dollarAmount);
    }

    public void BuyMaxShares()
    {
        BuySharesByDollarAmount(moneyAmount);
    }

    public void BuySharesByDollarAmount(float dollarAmount)
    {
        var selectedStock = stockManager.selectedStock;

        // ensure no player cheesing
        if (dollarAmount > moneyAmount) return;

        float sharesToBuy = dollarAmount / selectedStock.CurrentPrice;
        stockCounts[selectedStock] += sharesToBuy;
        moneyAmount -= dollarAmount;

        // ui updates
        ClearBuyInput?.Invoke();
        OnStockTransaction?.Invoke(new Transaction(selectedStock, sharesToBuy, selectedStock.CurrentPrice, TransactionType.Buy));
        OnHoldingsChanged?.Invoke(stockCounts[selectedStock]);
        OnMoneyChanged?.Invoke(moneyAmount);
    }

    public void SellWholeShares(int amount)
    {
        float dollarAmount = stockManager.selectedStock.CurrentPrice * amount;
        SellSharesByDollarAmount(dollarAmount);
    }

    public void SellMaxShares()
    {
        SellSharesByDollarAmount(stockCounts[stockManager.selectedStock] * stockManager.selectedStock.CurrentPrice);
    }

    public void SellSharesByDollarAmount(float dollarAmount)
    {
        var selectedStock = stockManager.selectedStock;
        float sharesToSell = dollarAmount / selectedStock.CurrentPrice;

        // only proceed if we have the stock to sell and are actually selling
        if (!(stockCounts[selectedStock] >= sharesToSell && sharesToSell > 0)) return;

        float soldAmount = sharesToSell * selectedStock.CurrentPrice;
        stockCounts[selectedStock] -= sharesToSell;
        moneyAmount += soldAmount;

        // ui updates
        ClearSellInput?.Invoke();
        OnStockTransaction?.Invoke(new Transaction(selectedStock, sharesToSell, selectedStock.CurrentPrice, TransactionType.Sell));
        OnHoldingsChanged?.Invoke(stockCounts[selectedStock]);
        OnMoneyChanged?.Invoke(moneyAmount);
    }

    public float GetStockHoldings(Stock stock)
    {
        return stockCounts[stock];
    }

    public float CalculatePlayerValue()
    {
        float totalValue = moneyAmount;
        foreach (var stockPair in stockCounts)
        {
            totalValue += stockPair.Key.CurrentPrice * stockPair.Value;
        }

        return totalValue;
    }
}
