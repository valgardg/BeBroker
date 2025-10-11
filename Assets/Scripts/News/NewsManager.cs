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
    private bool paused = false;

    StockManager stockManager;

    void Start()
    {
        GameManager.Instance.OnPauseTime += () => SetPauseState(true);
        GameManager.Instance.OnUnpauseTime += () => SetPauseState(false);

        stockManager = StockManager.Instance;
        StartCoroutine(AddNews());
    }

    IEnumerator AddNews()
    {
        while (true)
        {
            while (paused)
            {
                yield return null;
            }

            // instantiate news prefab
            GameObject newsEvent = Instantiate(newsEventPrefab, newsContentPanel);

            int randomInt = Random.Range(0, stockManager.stocks.Count);
            Stock chosenStock = stockManager.stocks[randomInt];
            NewsEntry newsEntry = FetchNewsEntry();
            string newsEventText = $"{chosenStock.Name} {newsEntry.text}";

            float variation = Random.Range(0.9f, 1.1f);
            StockEvent stockEvent = new(newsEventText, newsEntry.duration, newsEntry.impact * variation);
            stockManager.stocks[randomInt].AddEvent(stockEvent);

            TMP_Text textComponent = newsEvent.GetComponent<TMP_Text>();
            textComponent.text = newsEventText;

            timeToNextEvent = Random.Range(eventFreqLowerBound, eventFreqUpperBound);
            yield return new WaitForSeconds(timeToNextEvent);
        }
    }

    NewsEntry FetchNewsEntry()
    {
        int randomKey = UnityEngine.Random.Range(0, NewsLoader.NewsEvents.Count);
        NewsEntry entry = NewsLoader.NewsEvents[randomKey];
        return entry;
    }

    private void SetPauseState(bool state)
    {
        paused = state;
    }
}
