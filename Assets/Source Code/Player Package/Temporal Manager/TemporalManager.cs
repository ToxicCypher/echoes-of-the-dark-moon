namespace TCG.Temporal
{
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

        [Header("Clock Manager Configuration")]
        [Range(0, 960)]
        [SerializeField] private int currentGameClockTimeScale;
        private int initialGameClockTimeScale;

        private void Awake()
        {
            ClockManager = ClockManagerRef;
            DaylightManager = DaylightManagerRef;
            WeatherManager = WeatherManagerRef;
        }

        private void Start()
        {
            initialGameClockTimeScale = currentGameClockTimeScale;
        }

        /* Clock Manager Functionality. */
        public int GetGameClockTimeScale()
        {
            return currentGameClockTimeScale;
        }

        public void AlterClockTimeScale(bool pause = false, bool rebase = false, int custom = 0)
        {
            if (pause)
            {
                currentGameClockTimeScale = 0;
            }
            else if (rebase)
            {
                currentGameClockTimeScale = initialGameClockTimeScale;
            }
            else if (custom > 0)
            {
                currentGameClockTimeScale = custom;
            }
        }
    }

}