using UnityEngine;

public class ChronicleManager : MonoBehaviour
{

    [Header("Monobehaviours [Sybsystems]")]
    [SerializeField] private ClockManager ClockManagerRef;

    /* Monobehaviour References. */
    [HideInInspector] public ClockManager ClockManager;

    private void Awake()
    {
        ClockManager = ClockManagerRef;
    }

    private void Update()
    {
        /* Debugging */
        Debug.Log(ClockManager.GetDayAndTime());
    }
}
