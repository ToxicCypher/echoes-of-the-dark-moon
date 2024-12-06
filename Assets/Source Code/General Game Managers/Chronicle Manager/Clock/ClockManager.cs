using System;
using System.Collections;
using UnityEngine;
using VDM;

public class ClockManager : MonoBehaviour
{
    [Header("Clock Manager Configuration")]
    [Range(0, 96)]
    [SerializeField] public int inGameClockTimeScale;

    /* Delegates */
    public Action<int> onDayChanged;
    public Action<int> onTimeChanged;
    public Action<TimeOfDay> onTimeOfDayChanged;

    /* Coroutines */
    private Coroutine cycle;

    /* Initialize Time */
    private float initialTimeOffset;
    private float initialTime;

    /* Time Tracking */
    private float currentInGameTime;

    /* Track Time Interval Changes */
    private int previousMinute;
    private int previousHour;

    private void Awake()
    {
        initialTimeOffset = Vault.Data().inGameTimeSeconds;
        initialTime = Time.time;
    }

    private void Start()
    {
        cycle = StartCoroutine(Cycle());
    }

    private IEnumerator Cycle()
    {
        while (true)
        {
            /* Incrememnt In-Game Time. */
            float elapsedTime = (Time.time - initialTime) * inGameClockTimeScale;
            currentInGameTime = (elapsedTime + initialTimeOffset);

            /* Reset In-Game Time & Increment Day & Invoke Day Change Delegate. */
            if (currentInGameTime > 86400)
            {
                CalibrateClock();
                Vault.Data().inGameDays += 1;
                onDayChanged?.Invoke(Vault.Data().inGameDays);
            }

            Vault.Data().inGameTimeSeconds = (int)currentInGameTime;
            yield return null;
        }
    }

    private void CalibrateClock()
    {
        currentInGameTime = 0.0f;
        initialTimeOffset = 0.0f;
        initialTime = Time.time;
    }

    public float GetCurrentInGameTime()
    {
        return currentInGameTime;
    }

    public string GetTime()
    {
        return $"{GetInGameHours():D2}:{GetInGameMinutes():D2}:{GetInGameSeconds():D2}";
    }

    public string GetDayAndTime()
    {
        return $"Day {GetInGameDays():D3} {GetInGameHours():D2}:{GetInGameMinutes():D2}:{GetInGameSeconds():D2}";
    }

    public int GetInGameHours()
    {
        return Mathf.FloorToInt(currentInGameTime / 3600f);
    }

    public int GetInGameMinutes()
    {
        return Mathf.FloorToInt((currentInGameTime % 3600f) / 60f);
    }

    public int GetInGameSeconds()
    {
        return Mathf.FloorToInt(currentInGameTime % 60f);
    }

    public int GetInGameDays()
    {
        return Vault.Data().inGameDays;
    }

}

// fire off delegate every in game 15 minutes.
// fire off delegate every hour.
// keep track of minutes and hours, when they change at certain intervals, fire off delegates.
// Also track the current TimeOfDay by setting the current TOD when a specific time passes.
// Set an initial TOD enum based on the current time on intialization.
// Serialize ambient color values for each TOD and hook into the GraphicsManager to update values at intervals.
