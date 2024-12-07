using UnityEngine;

public class TemporalManager : MonoBehaviour
{

    [Header("Monobehaviours [Sybsystems]")]
    [SerializeField] private ClockManager ClockManagerRef;

    /* Monobehaviour References. */
    [HideInInspector] public ClockManager ClockManager;

    private void Awake()
    {
        ClockManager = ClockManagerRef;

        /* Debugging */
        ClockManager.onDayChanged += DebuggingDay;
        ClockManager.onTimeOfDayChanged += DebuggingTimeOfDay;
        ClockManager.onHourChanged += DebuggingHour;
    }

    private void Update()
    {

    }

    private void DebuggingDay(int day)
    {
        Debug.Log($"A new day is upon us {day}");
    }

    private void DebuggingHour(int hour)
    {
        Debug.Log($"A new hour is upon us {hour}");
    }

    private void DebuggingTimeOfDay(TimeOfDay tod)
    {
        Debug.Log($"A new TOD is upon us {tod.ToString()}");
    }

}
