using UnityEngine;
using TCG.Temporal;
using TCG.Material;
using TCG.Graphics;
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
    [SerializeField] private GameManager GameManagerRef;
    [SerializeField] private TCG.UI.StateManagerCore UIManagerRef;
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

    [Header("Prefabs")]
    [SerializeField] private GameObject PlayerRef;

    /* Monobehaviour References. */
    public static GameManager GameManager;
    public static TCG.UI.StateManagerCore UIManager;
    public static AsyncScenesManager AsyncScenesManager;
    public static ScenesManager ScenesManager;
    public static MaterialManager MaterialManager;
    public static ItemDatabaseManager ItemDatabaseManager;
    public static InventoryManager InventoryManager;
    public static GraphicsManager GraphicsManager;
    public static AudioManager AudioManager;
    public static TCG.Player.StateManagerCore Player;
    public static InputManager InputManager;
    public static TemporalManager TemporalManager;
    public static CameraManager CameraManager;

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
        PlayerRef.GetComponent<TCG.Player.StateManagerCore>().mainCamera = CameraManager.Camera;
        PlayerRef.GetComponent<TCG.Player.StateManagerCore>().thirdPersonCamera = CameraManager.CinemachineFreelookCamera;
        Player = PlayerRef.GetComponent<TCG.Player.StateManagerCore>();

        /* Setup Free-Look Camera */
        PlayerRef.GetComponent<TCG.Player.StateManagerCore>().thirdPersonCamera.LookAt = PlayerRef.transform;
        PlayerRef.GetComponent<TCG.Player.StateManagerCore>().thirdPersonCamera.Follow = PlayerRef.transform;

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

        /* Initially Set Game State. */
        GameManager.SetGameState(GameState.Default);

        /* Don't Destroy This Object */
        DontDestroyOnLoad(this);
    }
}