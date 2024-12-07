using UnityEngine;

public class TemporalManager : MonoBehaviour
{

    [Header("Monobehaviours [Sybsystems]")]
    [SerializeField] private ClockManager ClockManagerRef;
    [SerializeField] private DaylightManager DaylightManagerRef;
    [SerializeField] private WeatherManager WeatherManagerRef;

    /* Monobehaviour References. */
    [HideInInspector] public ClockManager ClockManager;
    [HideInInspector] public DaylightManager DaylightManager;
    [HideInInspector] public WeatherManager WeatherManager;

    private void Awake()
    {
        ClockManager = ClockManagerRef;
        DaylightManager = DaylightManagerRef;
        WeatherManager = WeatherManagerRef;
    }
}
