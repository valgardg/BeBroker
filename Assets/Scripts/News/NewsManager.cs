using UnityEngine;
using System.Collections;
using TMPro;

public class NewsManager : MonoBehaviour
{
    public GameObject newsEventPrefab;
    public Transform newsContentPanel;

    public float eventFreqLowerBound = 20f;
    public float eventFreqUpperBound = 50f;
    private float timeToNextEvent = 10f;

    StockManager stockManager;

    void Start()
    {
        stockManager = StockManager.Instance;
        StartCoroutine(AddNews());
    }

    IEnumerator AddNews()
    {
        while (true)
        {
            // instantiate news prefab
            GameObject newsEvent = Instantiate(newsEventPrefab, newsContentPanel);

            int randomInt = UnityEngine.Random.Range(0, stockManager.stocks.Count);
            Stock chosenStock = stockManager.stocks[randomInt];
            NewsEntry newsEntry = FetchNewsEntry();
            string newsEventText = $"{chosenStock.Name} {newsEntry.text}";

            float variation = UnityEngine.Random.Range(0.9f, 1.1f);
            StockEvent stockEvent = new(newsEventText, newsEntry.duration, newsEntry.impact * variation);
            stockManager.stocks[randomInt].AddEvent(stockEvent);

            TMP_Text textComponent = newsEvent.GetComponent<TMP_Text>();
            textComponent.text = newsEventText;

            timeToNextEvent = UnityEngine.Random.Range(eventFreqLowerBound, eventFreqUpperBound);
            yield return new WaitForSeconds(timeToNextEvent);
        }
    }

    NewsEntry FetchNewsEntry()
    {
        int randomKey = UnityEngine.Random.Range(0, NewsLoader.NewsEvents.Count);
        NewsEntry entry = NewsLoader.NewsEvents[randomKey];
        return entry;
    }
}
