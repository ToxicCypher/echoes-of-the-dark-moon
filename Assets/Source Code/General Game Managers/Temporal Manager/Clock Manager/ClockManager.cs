using System;
using System.Collections;
using UnityEngine;
using VDM;

public class ClockManager : MonoBehaviour
{
    [Header("Clock Manager Configuration")]
    [Range(0, 192)]
    [SerializeField] private int inGameClockTimeScale;

    /* Delegates */
    public Action<int> onDayChanged;
    public Action<int> onHourChanged;
    public Action<int> onMinutesChanged;
    public Action<TimeOfDay> onTimeOfDayChanged;

    /* Coroutines */
    private Coroutine cycle;

    /* Initialize Time */
    private float initialTimeOffset;
    private float initialTime;

    /* Time Tracking */
    private float currentInGameTime;

    /* Track Time Interval Changes */
    private int currentHour;
    private int currentMinutes;
    private TimeOfDay currentTimeOfDay;

    private void Awake()
    {
        /* Initialize Entry Time Variables. */
        initialTimeOffset = Vault.Data().inGameTimeSeconds;
        initialTime = Time.time;

        /* Initialize Current Intervals. */
        currentInGameTime = initialTimeOffset;
        currentHour = GetHourOfDay();
        currentMinutes = GetMinutesOfDay();
        currentTimeOfDay = GetTimeOfDay();

        /* Subscribe to Check for New Time of Day when Hour Passes. */
        onHourChanged += NewTimeOfDayCheck;

        /* Fire off Initial Actions. */
        onHourChanged?.Invoke(currentHour);
        onMinutesChanged?.Invoke(currentMinutes);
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

            /* Perform a Series of TOD Checks */
            NewDayCheck();
            NewHourCheck();
            NewMinutesCheck();

            Vault.Data().inGameTimeSeconds = (int)currentInGameTime;
            yield return null;
        }
    }

    private void NewDayCheck()
    {
        if (currentInGameTime > 86400)
        {
            currentInGameTime = 0.0f;
            initialTimeOffset = 0.0f;
            initialTime = Time.time;
            Vault.Data().inGameDays += 1;
            onDayChanged?.Invoke(Vault.Data().inGameDays);
        }
    }

    private void NewHourCheck()
    {
        int next = GetHourOfDay();
        if (currentHour != next)
        {
            currentHour = next;
            onHourChanged?.Invoke(currentHour);
        }
    }

    private void NewMinutesCheck()
    {
        int next = GetMinutesOfDay();
        if (currentMinutes != next)
        {
            currentMinutes = next;
            onMinutesChanged?.Invoke(currentMinutes);
        }
    }

    private void NewTimeOfDayCheck(int hour)
    {
        TimeOfDay next = GetTimeOfDay();
        if (currentTimeOfDay != next)
        {
            currentTimeOfDay = next;
            onTimeOfDayChanged?.Invoke(currentTimeOfDay);
        }
    }

    private int GetHourOfDay()
    {
        return Mathf.FloorToInt(currentInGameTime / 3600f);
    }

    private int GetMinutesOfDay()
    {
        return Mathf.FloorToInt((currentInGameTime % 3600f) / 60f);
    }

    private int GetSecondsOfDay()
    {
        return Mathf.FloorToInt(currentInGameTime % 60f);
    }

    private TimeOfDay GetTimeOfDay() {
        int currentHour = GetHourOfDay();
        if (currentHour < 5)
        {
            return TimeOfDay.Night;
        }
        else if (currentHour >= 5 && currentHour < 8)
        {
            return TimeOfDay.Dawn;
        }
        else if (currentHour >= 8 && currentHour < 12)
        {
            return TimeOfDay.Morning;
        }
        else if (currentHour >= 12 && currentHour < 17)
        {
            return TimeOfDay.Afternoon;
        }
        else if (currentHour >= 17 && currentHour < 20)
        {
            return TimeOfDay.Evening;
        }
        else if (currentHour >= 20 && currentHour < 21)
        {
            return TimeOfDay.Dusk;
        }
        else if (currentHour >= 21)
        {
            return TimeOfDay.Night;
        }
        throw new Exception($"A valid Time Of Day was not detected for the hour {currentHour}.");
    }

    public string GetMilitaryTime()
    {
        return $"{GetHourOfDay():D2}:{GetMinutesOfDay():D2}:{GetSecondsOfDay():D2}";
    }

    public string GetStandardTime()
    {
        string militaryTime = GetMilitaryTime();
        if (DateTime.TryParseExact(militaryTime, "HH:mm:ss", null, System.Globalization.DateTimeStyles.None, out DateTime dateTime))
        {
            return dateTime.ToString("hh:mm:ss tt");
        }
        else
        {
            throw new ArgumentException("Invalid time format. Please use HH:mm:ss.");
        }
    }

    public string GetDay()
    {
        return $"{Vault.Data().inGameDays:D3}";
    }
}
