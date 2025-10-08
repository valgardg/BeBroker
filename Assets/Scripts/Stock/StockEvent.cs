using UnityEngine;

public class StockEvent
{
    public string Text { get; private set; }
    public float Duration { get; private set; }
    public float TimeRemaining { get; set; }
    public float Impact { get; private set; } // +/- effect per tick
    public bool IsExpired => TimeRemaining <= 0f;

    public StockEvent(string text, float duration, float impact)
    {
        Text = text;
        Duration = duration;
        TimeRemaining = duration;
        Impact = impact;
    }
}