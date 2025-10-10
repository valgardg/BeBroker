using UnityEngine;
using TMPro;
using System.Collections.Generic;
using System.Globalization;
using System;

public class UIManager : MonoBehaviour
{
    // events
    public event Action<int> OnTriggerBuyWholeShares;
    public event Action OnTriggerBuyMaxShares;
    public event Action<float> OnTriggerBuySharesByDollarAmount;
    public event Action<int> OnTriggerSellWholeShares;
    public event Action OnTriggerSellMaxShares;
    public event Action<float> OnTriggerSellSharesByDollarAmount;

    // variables
    public static UIManager Instance;
    public GameObject BuyLogPrefab;
    public GameObject SellLogPrefab;
    public Transform stockLogsPanel;
    public StockGraphUI stockGraphUI;
    public Canvas stockCanvas;
    public TMP_Text moneyAmountUI;
    public TMP_Text stockPriceUI;
    public TMP_Text stockCountUI;
    public TMP_InputField buyDollarAmountInput;
    public TMP_InputField sellDollarAmountInput;
    public TMP_Text stockNameLabel;
    public TMP_Text currentDayUi;
    public GameObject WeekEndPanelPrefab;

    private Dictionary<Stock, List<GameObject>> stockLogs = new Dictionary<Stock, List<GameObject>>();

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        // subscribe to player manager events
        PlayerManager.Instance.OnStockTransaction += AddLogEntry;
        PlayerManager.Instance.OnHoldingsChanged += UpdateStockHoldings;
        PlayerManager.Instance.OnMoneyChanged += UpdatePlayerMoneyAmount;
        // subscribe to stock manager events
        StockManager.Instance.OnSelectStock += UpdateDisplayedStock;
        StockManager.Instance.OnStockPriceChange += UpdateStockPrice;
        // subscribe to game manager events
        GameManager.Instance.OnDayStart += UpdateCurrentDayUI; 
        GameManager.Instance.OnWeekEnd += DisplayWeekEndPanel;
    }

    public void TriggerBuyWholeShares(int amount)
    {
        OnTriggerBuyWholeShares?.Invoke(amount);
    }

    public void TriggerBuyMaxShares()
    {
        OnTriggerBuyMaxShares?.Invoke();
    }

    public void TriggerBuySharesByDollarAmount()
    {
        if (!float.TryParse(buyDollarAmountInput.text, out float buyAmount)) return;
        OnTriggerBuySharesByDollarAmount?.Invoke(buyAmount);
    }

    public void TriggerSellWholeShares(int amount)
    {
        OnTriggerSellWholeShares?.Invoke(amount);
    }

    public void TriggerSellMaxShares()
    {
        OnTriggerSellMaxShares?.Invoke();
    }

    public void TriggerSellSharesByDollarAmount()
    {
        if (!float.TryParse(sellDollarAmountInput.text, out float buyAmount)) return;
        OnTriggerSellSharesByDollarAmount?.Invoke(buyAmount);
    }

    private void AddLogEntry(Transaction transaction)
    {
        Debug.Log("Invoking OnStockTranssaction");
        // ensure stock exists in dict
        EnsureStockExists(transaction.Stock);

        string entryText = transaction.Shares.ToString("F2") + "x Share" + (transaction.Shares > 1 ? "s" : "") + " of " + transaction.Stock.Name + " @ " + transaction.Price.ToString("C2");
        GameObject newEntry = Instantiate(transaction.Type == TransactionType.Buy ? BuyLogPrefab : SellLogPrefab, stockLogsPanel);
        TMP_Text textComponent = newEntry.GetComponent<TMP_Text>();
        textComponent.text = entryText;
        stockLogs[transaction.Stock].Add(newEntry);
    }

    private void UpdateDisplayedStock(Stock previousStock, Stock selectedStock, float stockHoldings)
    {
        // ensure stocks exist in dict
        EnsureStockExists(previousStock);
        EnsureStockExists(selectedStock);

        // toggle logs
        foreach (GameObject logEntry in stockLogs[previousStock]) { logEntry.SetActive(false); }
        foreach (GameObject logEntry in stockLogs[selectedStock]) { logEntry.SetActive(true); }

        UpdateStockName(selectedStock.Name);
        UpdateStockPrice(selectedStock.CurrentPrice);
        UpdateStockHoldings(stockHoldings);
        stockGraphUI.RedrawGraph();
    }

    private void UpdatePlayerMoneyAmount(float moneyAmount)
    {
        moneyAmountUI.text = moneyAmount.ToString("C2", CultureInfo.CurrentCulture);
    }

    private void UpdateStockPrice(float stockPrice)
    {
        stockPriceUI.text = stockPrice.ToString("C2", CultureInfo.CurrentCulture);
    }

    private void UpdateStockName(string name)
    {
        stockNameLabel.text = name;
    }

    private void UpdateStockHoldings(float count)
    {
        stockCountUI.text = count.ToString("N2");
    }

    private void EnsureStockExists(Stock stock)
    {
        if (!stockLogs.ContainsKey(stock)) stockLogs.Add(stock, new List<GameObject>());
    }

    private void UpdateCurrentDayUI(int day)
    {
        currentDayUi.text = "Day " + day.ToString();
    }

    private void DisplayWeekEndPanel()
    {
        WeekEndPanelPrefab.GetComponent<WeekOverviewPanel>().OpenPanel();
    }

}