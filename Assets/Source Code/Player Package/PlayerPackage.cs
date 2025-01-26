using UnityEngine;
using TCG.Temporal;
using TCG.Material;
using TCG.Graphics;
using TCG.Timeline;
using TCG.Player;
using TCG.Camera;
using TCG.Scenes;
using TCG.Audio;
using TCG.Input;
using TCG.Items;
using TCG.Game;
using TCG.UI;
using VDM;

public class PlayerPackage : MonoBehaviour
{
    /* Singleton */
    public PlayerPackage Instance { get; private set; }

    [Header("Monobehaviours")]
    [SerializeField] private GameStateManager GameManagerRef;
    [SerializeField] private UIStateManager UIManagerRef;
    [SerializeField] private AsyncScenesManager AsyncScenesManagerRef;
    [SerializeField] private ScenesManager ScenesManagerRef;
    [SerializeField] private MaterialManager MaterialManagerRef;
    [SerializeField] private ItemDatabaseManager ItemDatabaseManagerRef;
    [SerializeField] private InventoryManager InventoryManagerRef;
    [SerializeField] private GraphicsManager GraphicsManagerRef;
    [SerializeField] private AudioManager AudioManagerRef;
    [SerializeField] private InputManager InputManagerRef;
    [SerializeField] private TemporalManager TemporalManagerRef;
    [SerializeField] private CameraManager CameraManagerRef;
    [SerializeField] private TimelineManager TimelineManagerRef;

    [Header("Prefabs")]
    [SerializeField] private GameObject PlayerRef;

    /* Monobehaviour References. */
    public static GameStateManager GameManager;
    public static UIStateManager UIManager;
    public static AsyncScenesManager AsyncScenesManager;
    public static ScenesManager ScenesManager;
    public static MaterialManager MaterialManager;
    public static ItemDatabaseManager ItemDatabaseManager;
    public static InventoryManager InventoryManager;
    public static GraphicsManager GraphicsManager;
    public static AudioManager AudioManager;
    public static PlayerStateManager Player;
    public static InputManager InputManager;
    public static TemporalManager TemporalManager;
    public static CameraManager CameraManager;
    public static TimelineManager TimelineManager;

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
        CameraManager = CameraManagerRef;

        /* Prepare & Setup Player */
        PlayerRef = Instantiate(PlayerRef, gameObject.transform.position, Quaternion.identity, gameObject.transform);
        PlayerRef.GetComponent<PlayerStateManager>().mainCamera = CameraManager.Camera;
        PlayerRef.GetComponent<PlayerStateManager>().thirdPersonCamera = CameraManager.CinemachineFreelookCamera;
        Player = PlayerRef.GetComponent<PlayerStateManager>();

        /* Setup Free-Look Camera */
        PlayerRef.GetComponent<PlayerStateManager>().thirdPersonCamera.LookAt = PlayerRef.transform;
        PlayerRef.GetComponent<PlayerStateManager>().thirdPersonCamera.Follow = PlayerRef.transform;

        /* Setup Managers */
        GameManager = GameManagerRef;
        UIManager = UIManagerRef;
        AsyncScenesManager = AsyncScenesManagerRef;
        ScenesManager = ScenesManagerRef;
        MaterialManager = MaterialManagerRef;
        ItemDatabaseManager = ItemDatabaseManagerRef;
        InventoryManager = InventoryManagerRef;
        GraphicsManager = GraphicsManagerRef;
        AudioManager = AudioManagerRef;
        InputManager = InputManagerRef;
        TemporalManager = TemporalManagerRef;
        TimelineManager = TimelineManagerRef;

        /* Don't Destroy This Object */
        DontDestroyOnLoad(this);
    }
}