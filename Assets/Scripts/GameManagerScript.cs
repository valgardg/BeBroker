using UnityEngine;
using TMPro;
using System.Globalization;
using System.Collections.Generic;
using System;

enum StockAction
{
    Buy,
    Sell
}

public class GameManagerScript : MonoBehaviour
{
    public GameObject BuyLogPrefab;
    public GameObject SellLogPrefab;
    public Transform contentPanel;
    public float moneyAmount = 200;
    public TMP_Text moneyAmountUI;
    public StockGraphUI stockGraph;
    public TMP_Text stockPriceUI;
    public TMP_Text stockCountUI;
    StockManager stockManager;

    // A dictionary to store stock counts for each stock
    private Dictionary<Stock, int> stockCounts = new Dictionary<Stock, int>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        stockManager = StockManager.Instance;
    }

    // Update is called once per frame
    void Update()
    {
        UpdateUILabels();
    }

    public void BuyStock(int amount)
    {
        var selectedStock = stockManager.selectedStock;
        if (moneyAmount < selectedStock.CurrentPrice * amount) { return; }
        moneyAmount -= selectedStock.CurrentPrice * amount;

        // Update stock count in dictionary
        if (stockCounts.ContainsKey(selectedStock))
        {
            stockCounts[selectedStock] += amount;
        }
        else
        {
            stockCounts[selectedStock] = amount;
        }

        AddLogEntry(amount, selectedStock.CurrentPrice, selectedStock.Name, StockAction.Buy);
    }

    public void BuyMaxStock()
    {
        var selectedStock = stockManager.selectedStock;
        if (selectedStock.CurrentPrice <= 0) return;

        int amount = (int)Math.Floor(moneyAmount / selectedStock.CurrentPrice);
        BuyStock(amount);
    }

    public void SellStock(int amount)
    {
        var selectedStock = stockManager.selectedStock;

        // only proceed if we have the stock to sell
        if (stockCounts.ContainsKey(selectedStock) && stockCounts[selectedStock] >= amount)
        {
            moneyAmount += selectedStock.CurrentPrice * amount;
            stockCounts[selectedStock] -= amount;

            // Optionally, remove the stock from the dictionary if count is zero
            if (stockCounts[selectedStock] == 0)
            {
                stockCounts.Remove(selectedStock);
            }
        }

        AddLogEntry(amount, selectedStock.CurrentPrice, selectedStock.Name, StockAction.Sell);
    }

    public void SellMaxStock()
    {
        var selectedStock = stockManager.selectedStock;

        if (stockCounts.ContainsKey(selectedStock))
        {
            SellStock(stockCounts[selectedStock]);
        }
    }

    /**
    UI Related Shenanigans
    */
    void UpdateUILabels()
    {
        moneyAmountUI.text = moneyAmount.ToString("C", CultureInfo.CurrentCulture);
        stockPriceUI.text = stockManager.selectedStock.CurrentPrice.ToString("C", CultureInfo.CurrentCulture);
        // Display the count of the selected stock
        if (stockCounts.ContainsKey(stockManager.selectedStock))
        {
            stockCountUI.text = stockCounts[stockManager.selectedStock].ToString();
        }
        else
        {
            stockCountUI.text = "0";
        }
    }

    void AddLogEntry(int shares, float price, string stockName, StockAction stockAction)
    {
        // Format the string
        string entryText = shares + "x Share" + (shares > 1 ? "s" : "") + " of " + stockName + " @ $" + price.ToString("F2");

        // Create a new entry
        GameObject newEntry;
        if (stockAction == StockAction.Buy)
        {
            newEntry = Instantiate(BuyLogPrefab, contentPanel);
        }
        else
        {
            newEntry = Instantiate(SellLogPrefab, contentPanel);
        }
        TMP_Text textComponent = newEntry.GetComponent<TMP_Text>();
        textComponent.text = entryText;
        stockManager.selectedStock.logEntries.Add(newEntry);
    }
}
