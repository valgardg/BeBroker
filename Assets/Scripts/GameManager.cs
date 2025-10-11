using UnityEngine;
using System;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    [Header("Time Settings")]
    public float secondsPerDay = 5f; // how long one in-game day lasts in real time
    private float timeCounter = 0f;

    public int currentDay = 1;
    public int currentWeek = 1;

    private bool runTime = true;

    // Events you can subscribe to (e.g. from other scripts)
    public event Action<int> OnDayStart;
    public event Action OnDayEnd;
    public event Action OnWeekEnd;
    public event Action OnPauseTime;
    public event Action OnUnpauseTime;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Update()
    {
        if (runTime)
        {
            AdvanceTime();
        }
    }

    void AdvanceTime()
    {
        // Advance time
        timeCounter += Time.deltaTime;

        // If a day passes
        if (timeCounter >= secondsPerDay)
        {
            timeCounter = 0f;
            EndDay();
        }
    }

    void EndDay()
    {
        // Trigger day-end logic
        OnDayEnd?.Invoke();
        Debug.Log($"Day {currentDay} ended.");

        currentDay++;

        // Check for end of week
        if (currentDay > 7)
        {
            EndWeek();
            currentDay = 1;
            currentWeek++;
        }

        // ui updates
        OnDayStart?.Invoke(currentDay);
    }

    void EndWeek()
    {
        PauseTime();
        OnWeekEnd?.Invoke();
        Debug.Log($"Week {currentWeek} ended.");

        // Example weekly logic
        PayWeeklyInterest();
    }

    void PauseTime()
    {
        runTime = false;
        OnPauseTime?.Invoke();
    }

    public void UnpauseTime()
    {
        runTime = true;
        OnUnpauseTime?.Invoke();
    }

    void PayWeeklyInterest()
    {
        Debug.Log("Weekly interest paid to player.");
        // Implement your custom logic here
    }
}
