using UnityEngine;
using System.Collections;
using TMPro;

public class NewsManager : MonoBehaviour
{
    public GameObject newsEventPrefab;
    public Transform newsContentPanel;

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

            int randomInt = Random.Range(0, stockManager.stocks.Count);
            Stock chosenStock = stockManager.stocks[randomInt];
            NewsEntry newsEntry = FetchNewsEntry();
            string newsEventText = $"{chosenStock.Name} {newsEntry.text}";

            StockEvent stockEvent = new(newsEventText, newsEntry.duration, newsEntry.impact);
            stockManager.stocks[randomInt].AddEvent(stockEvent);

            TMP_Text textComponent = newsEvent.GetComponent<TMP_Text>();
            textComponent.text = newsEventText;

            yield return new WaitForSeconds(3f);
        }
    }

    NewsEntry FetchNewsEntry()
    {
        int randomKey = Random.Range(0, NewsLoader.NewsEvents.Count);
        NewsEntry entry = NewsLoader.NewsEvents[randomKey];
        return entry;
    }
}
