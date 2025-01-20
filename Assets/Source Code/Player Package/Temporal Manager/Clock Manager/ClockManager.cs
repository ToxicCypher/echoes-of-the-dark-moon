namespace TCG.Temporal
{
    using System;
    using System.Collections;
    using UnityEngine;
    using VDM;

    /// <summary>
    /// Manages the in-game clock and triggers events for changes in time.
    /// The class supports time tracking, such as hours, minutes, and days, 
    /// and emits events for significant changes like the hour, day, time of day, 
    /// and a formatted standard time.
    /// </summary>
    public class ClockManager : MonoBehaviour
    {

        /* Delegates */
        public Action<int> onDayChanged;
        public Action<int> onHourChanged;
        public Action<WeatherCondition?> onHourChangedWeatherCheck;
        public Action<int> onMinutesChanged;
        public Action<string> onStandardTimeBroadcast;
        public Action<TimeOfDay> onTimeOfDayBroadcast;
        public Action<TimeOfDay, bool, bool> onTimeOfDayChanged;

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
            initialTimeOffset = Vault.Data().inGameTimeOfDay;
            initialTime = Time.time;

            /* Initialize Current Intervals. */
            currentInGameTime = initialTimeOffset;
            currentHour = DetermineHourOfDay();
            currentMinutes = DetermineMinutesOfDay();
            currentTimeOfDay = DetermineTimeOfDay();

            /* Subscribe to Check for New Time of Day when Hour Passes. */
            onHourChanged += NewTimeOfDayCheck;
        }

        private void Start()
        {
            /* Fire off Initial Actions. */
            onMinutesChanged?.Invoke(currentMinutes);
            onTimeOfDayBroadcast?.Invoke(currentTimeOfDay);

            /* Start Clock. */
            cycle = StartCoroutine(Cycle());
        }

        private IEnumerator Cycle()
        {
            while (true)
            {
                /* Incrememnt In-Game Time. */
                float elapsedTime = (Time.time - initialTime) * PlayerPackage.TemporalManager.GetGameClockTimeScale();
                currentInGameTime = (elapsedTime + initialTimeOffset);

                /* Perform a Series of TOD Checks */
                NewDayCheck();
                NewHourCheck();
                NewMinutesCheck();

                /* Save In Game Time. */
                Vault.Data().inGameTimeOfDay = (int)currentInGameTime;

                /* Emit Standard Time String. */
                onStandardTimeBroadcast?.Invoke(GetStandardTime());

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
            int next = DetermineHourOfDay();
            if (currentHour != next)
            {
                currentHour = next;
                onHourChanged?.Invoke(currentHour);
                onHourChangedWeatherCheck?.Invoke(null);
            }
        }

        private void NewMinutesCheck()
        {
            int next = DetermineMinutesOfDay();
            if (currentMinutes != next)
            {
                currentMinutes = next;
                onMinutesChanged?.Invoke(currentMinutes);
            }
        }

        private void NewTimeOfDayCheck(int hour)
        {
            TimeOfDay next = DetermineTimeOfDay();
            Vault.Data().currentTimeOfDay = TimeOfDayTranslator.TimeOfDayToString(next);
            if (currentTimeOfDay != next)
            {
                currentTimeOfDay = next;
                onTimeOfDayChanged?.Invoke(currentTimeOfDay, false, false);
                onTimeOfDayBroadcast?.Invoke(currentTimeOfDay);
            }
        }

        private int DetermineHourOfDay()
        {
            return Mathf.FloorToInt(currentInGameTime / 3600f);
        }

        private int DetermineMinutesOfDay()
        {
            return Mathf.FloorToInt((currentInGameTime % 3600f) / 60f);
        }

        private int DetermineSecondsOfDay()
        {
            return Mathf.FloorToInt(currentInGameTime % 60f);
        }

        private TimeOfDay DetermineTimeOfDay()
        {
            int currentHour = DetermineHourOfDay();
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

        private string GetStandardTime()
        {
            if (DateTime.TryParseExact($"{DetermineHourOfDay():D2}:{DetermineMinutesOfDay():D2}:{DetermineSecondsOfDay():D2}", "HH:mm:ss", null, System.Globalization.DateTimeStyles.None, out DateTime dateTime))
            {
                return dateTime.ToString("hh:mm:ss tt");
            }
            else
            {
                throw new ArgumentException("Invalid time format. Please use HH:mm:ss.");
            }
        }
    }

}