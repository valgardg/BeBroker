using System.Collections.Generic;
using UnityEngine;

public class Stock
{
    public string Name { get; private set; }
    public float CurrentPrice { get; private set; }
    private List<StockEvent> activeEvents = new List<StockEvent>();
    public List<float> prices = new List<float>();
    public List<Transaction> logEntries = new List<Transaction>();


    public Stock(string name, float startingPrice)
    {
        Name = name;
        CurrentPrice = startingPrice;

        // initialize stock prices
        for (int i = 0; i < 50; i++)
        {
            NextPrice();
        }
    }

    public void AddEvent(StockEvent e)
    {
        Debug.Log("adding new event");
        activeEvents.Add(e);
    }

    public void NextPrice()
    {
        float basePercentageChange = UnityEngine.Random.Range(-0.05f, 0.05f); // random walk

        // Apply event impacts
        float eventPercentImpact = 0f;
        for (int i = activeEvents.Count - 1; i >= 0; i--)
        {
            StockEvent e = activeEvents[i];
            eventPercentImpact += e.Impact;
            e.TimeRemaining -= 1f; // tick down by 1 second (if you call once per second)

            if (e.IsExpired)
                activeEvents.RemoveAt(i);
        }

        float totalPercentChange = basePercentageChange + eventPercentImpact;
        // Debug.Log($"{totalPercentChange}% - {Name}");

        CurrentPrice *= 1 + totalPercentChange;
        prices.Add(CurrentPrice);
    }

    public IEnumerable<StockEvent> ActiveEvents => activeEvents;


    public override string ToString()
    {
        return $"{Name}\nCurrent Price: {CurrentPrice}\nNo. of active events: {activeEvents.Count}";
    }
}
