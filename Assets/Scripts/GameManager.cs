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

public class GameManager : MonoBehaviour
{
    public GameObject BuyLogPrefab;
    public GameObject SellLogPrefab;
    public Transform contentPanel;
    public float moneyAmount = 200f;
    public TMP_Text moneyAmountUI;
    public StockGraphUI stockGraph;
    public TMP_Text stockPriceUI;
    public TMP_Text stockCountUI;

    public TMP_InputField buyAmountInput;
    public TMP_InputField sellAmountInput;
    StockManager stockManager;

    // A dictionary to store stock counts for each stock
    private Dictionary<Stock, float> stockCounts = new Dictionary<Stock, float>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        stockManager = StockManager.Instance;
        foreach (Stock stock in stockManager.stocks)
        {
            stockCounts[stock] = 0;
        }
    }

    // Update is called once per frame
    void Update()
    {
        UpdateUILabels();
    }

    public void BuyShares(int amount)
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

    public void BuySharesByDollarAmount(bool buyMaxAmount = false)
    {
        var selectedStock = stockManager.selectedStock;
        float dollarAmount;

        if (buyMaxAmount)
        {
            dollarAmount = moneyAmount;
        }
        else
        {
            string buyAmount = buyAmountInput.text;
            // try parse to float
            if (!float.TryParse(buyAmount, out dollarAmount)) return;
        }

        // ensure no player cheesing
        if (dollarAmount > moneyAmount) return;

        float sharesToBuy = dollarAmount / selectedStock.CurrentPrice;
        stockCounts[selectedStock] += sharesToBuy;
        moneyAmount -= dollarAmount;

        // ui updates
        buyAmountInput.text = "";
        AddLogEntry(sharesToBuy, selectedStock.CurrentPrice, selectedStock.Name, StockAction.Buy);
    }

    public void SellShares(float amount)
    {
        var selectedStock = stockManager.selectedStock;

        // only proceed if we have the stock to sell
        if (!(stockCounts.ContainsKey(selectedStock) && stockCounts[selectedStock] >= amount))
        {
            return;
        }

        moneyAmount += selectedStock.CurrentPrice * amount;
        stockCounts[selectedStock] -= amount;
        AddLogEntry(amount, selectedStock.CurrentPrice, selectedStock.Name, StockAction.Sell);
    }

    public void SellSharesByDollarAmount(bool sellMaxAmount = false)
    {
        var selectedStock = stockManager.selectedStock;
        float sharesToSell;

        if (sellMaxAmount)
        {
            sharesToSell = stockCounts[selectedStock];
        }
        else
        {
            // try parse to float
            string sellAmount = sellAmountInput.text;
            if (!float.TryParse(sellAmount, out float dollarAmount)) return;
            sharesToSell = dollarAmount / selectedStock.CurrentPrice;
        }

        // only proceed if we have the stock to sell and are actually selling
        if (!(stockCounts[selectedStock] >= sharesToSell && sharesToSell > 0)) return;

        float soldAmount = sharesToSell * selectedStock.CurrentPrice;
        stockCounts[selectedStock] -= sharesToSell;
        moneyAmount += soldAmount;

        // ui updates
        sellAmountInput.text = "";
        AddLogEntry(sharesToSell, selectedStock.CurrentPrice, selectedStock.Name, StockAction.Sell);
    }

    /**
    UI Related Shenanigans
    */
    void UpdateUILabels()
    {
        moneyAmountUI.text = moneyAmount.ToString("C", CultureInfo.CurrentCulture);
        stockPriceUI.text = stockManager.selectedStock.CurrentPrice.ToString("C", CultureInfo.CurrentCulture);
        // Display the count of the selected stock
        stockCountUI.text = stockCounts[stockManager.selectedStock].ToString();
    }

    void AddLogEntry(float shares, float price, string stockName, StockAction stockAction)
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
