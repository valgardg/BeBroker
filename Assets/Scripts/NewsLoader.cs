using System.Collections.Generic;
using System.IO;
using UnityEngine;

[System.Serializable]
public class NewsEntry
{
    public string text;
    public float impact;
    public float duration;
}

[System.Serializable]
class NewsWrapper
{
    public List<NewsEntry> items = new List<NewsEntry>();
}

public class NewsLoader : MonoBehaviour
{
    public string fileName = "news.json";

    // Accessible anywhere
    public static List<NewsEntry> NewsEvents { get; private set; }

    void Awake()
    {
        LoadNews();
    }

    void LoadNews()
    {
        TextAsset jsonFile = Resources.Load<TextAsset>("news"); // no .json extension
        if (jsonFile == null)
        {
            Debug.LogError("News file not found in Resources!");
            NewsEvents = new List<NewsEntry>();
            return;
        }

        string json = jsonFile.text;

        // Wrap dictionary-style JSON into array-friendly format
        json = "{\"items\":" + json + "}";

        NewsWrapper wrapper = JsonUtility.FromJson<NewsWrapper>(json);
        NewsEvents = wrapper.items;

        Debug.Log("Loaded " + NewsEvents.Count + " news items.");
    }
}
