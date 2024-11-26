using UnityEngine;
using VDM;

public class GlobalObjectController : MonoBehaviour
{
    /* Singleton */
    public static GlobalObjectController Instance { get; private set; }

    [SerializeField] private GameManager GameManagerRef;
    [SerializeField] private UIManager UIManagerRef;
    [SerializeField] private AsyncScenesManager AsyncScenesManagerRef;
    [SerializeField] private ScenesManager ScenesManagerRef;
    [SerializeField] private MaterialManager MaterialManagerRef;
    [SerializeField] private InventoryManager InventoryManagerRef;
    [SerializeField] private GraphicsManager GraphicsManagerRef;
    [SerializeField] private AudioManager AudioManagerRef;
    [SerializeField] private StateManagerCore PlayerRef;
    [SerializeField] private CoroutineManager CoroutineManagerRef;
    [SerializeField] private InputManager InputManagerRef;
    [SerializeField] private Camera CameraRef;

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
    public static CoroutineManager CoroutineManager;
    public static InputManager InputManager;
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
        // Input the relevant managers into this object's static references*
        // *This likely needs to be revised in the future,
        // as I would rather have all of this data already implemented in the form of singletons rather than MonoBehaviour Objects.
        // For now, this is the easiest way I could think of to test data readback between manager instances.
        #endregion

        GameManager = GameManagerRef;
        UIManager = UIManagerRef;
        AsyncScenesManager = AsyncScenesManagerRef;
        ScenesManager = ScenesManagerRef;
        MaterialManager = MaterialManagerRef;
        InventoryManager = InventoryManagerRef;
        GraphicsManager = GraphicsManagerRef;
        AudioManager = AudioManagerRef;
        Player = PlayerRef;
        CoroutineManager = CoroutineManagerRef;
        InputManager = InputManagerRef;
        Camera = CameraRef;

        #region information
        /* Initializing Vault. Assuming we want file selection, Vault will need to be initialized else where. */
        /* This will initialize for us, so no need to call Vault.Initialize() here. */
        #endregion
        Vault.FileSelect(1);
    }
}