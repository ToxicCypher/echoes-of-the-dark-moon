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

    /* Move crucial functions here, like stopping and resuming the Clock. */
    /* Should also use this space to define interlaced delegates between child managers so I can black box even more.
     * This approach should be better too because I won't need to worry about dependencies. Let the dependencies get create first and
     * then subscribe to delegates. 
     */
}
