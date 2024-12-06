using Cinemachine;
using UnityEngine;
using VDM;

public class GlobalObjectController : MonoBehaviour
{
    /* Singleton */
    public static GlobalObjectController Instance { get; private set; }

    [Header("Monobehaviours")]
    [SerializeField] private GameManager GameManagerRef;
    [SerializeField] private UIManager UIManagerRef;
    [SerializeField] private AsyncScenesManager AsyncScenesManagerRef;
    [SerializeField] private ScenesManager ScenesManagerRef;
    [SerializeField] private MaterialManager MaterialManagerRef;
    [SerializeField] private InventoryManager InventoryManagerRef;
    [SerializeField] private GraphicsManager GraphicsManagerRef;
    [SerializeField] private AudioManager AudioManagerRef;
    [SerializeField] private InputManager InputManagerRef;
    [SerializeField] private ChronicleManager ChronicleManagerRef;
    [SerializeField] private Camera CameraRef;

    [Header("Prefabs")]
    [SerializeField] private GameObject PlayerRef;

    /* Monobehaviour References. */
    public static GameManager GameManager;
    public static UIManager UIManager;
    public static AsyncScenesManager AsyncScenesManager;
    public static ScenesManager ScenesManager;
    public static MaterialManager MaterialManager;
    public static InventoryManager InventoryManager;
    public static GraphicsManager GraphicsManager;
    public static AudioManager AudioManager;
    public static StateManagerCore Player;
    public static InputManager InputManager;
    public static ChronicleManager ChronicleManager;
    public static Camera Camera;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            DestroyImmediate(gameObject);
            return;
        }

        #region information
        /* Initializing Vault. Assuming we want file selection, Vault will need to be initialized else where. */
        /* This will initialize for us, so no need to call Vault.Initialize() here. */
        #endregion
        Vault.FileSelect(1);

        #region information
        // Input the relevant managers into this object's static references*
        // *This likely needs to be revised in the future,
        // as I would rather have all of this data already implemented in the form of singletons rather than MonoBehaviour Objects.
        // For now, this is the easiest way I could think of to test data readback between manager instances.
        #endregion

        /* Prepare Camera */
        Camera = CameraRef;

        /* Prepare & Setup Player */
        PlayerRef = Instantiate(PlayerRef, gameObject.transform.position, Quaternion.identity, gameObject.transform);
        PlayerRef.GetComponent<StateManagerCore>().mainCamera = Camera.GetComponent<Camera>();
        PlayerRef.GetComponent<StateManagerCore>().thirdPersonCamera = Camera.GetComponent<CinemachineFreeLook>();
        Player = PlayerRef.GetComponent<StateManagerCore>();

        /* Setup Free-Look Camera */
        PlayerRef.GetComponent<StateManagerCore>().thirdPersonCamera.LookAt = PlayerRef.transform;
        PlayerRef.GetComponent<StateManagerCore>().thirdPersonCamera.Follow = PlayerRef.transform;

        /* Setup Managers */
        GameManager = GameManagerRef;
        UIManager = UIManagerRef;
        AsyncScenesManager = AsyncScenesManagerRef;
        ScenesManager = ScenesManagerRef;
        MaterialManager = MaterialManagerRef;
        InventoryManager = InventoryManagerRef;
        GraphicsManager = GraphicsManagerRef;
        AudioManager = AudioManagerRef;
        InputManager = InputManagerRef;
        ChronicleManager = ChronicleManagerRef;

        /* Don't Destroy This Object */
        DontDestroyOnLoad(this);
    }
}