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

    [Header("Monobehaviours")]
    [SerializeField] private GameStateManager GameManagerRef;
    [SerializeField] private UIStateManager UIManagerRef;
    [SerializeField] private WorldStateManager WorldManagerRef;
    [SerializeField] private MaterialManager MaterialManagerRef;
    [SerializeField] private ItemDatabaseManager ItemDatabaseManagerRef;
    [SerializeField] private InventoryManager InventoryManagerRef;
    [SerializeField] private GraphicsManager GraphicsManagerRef;
    [SerializeField] private AudioManager AudioManagerRef;
    [SerializeField] private InputManager InputManagerRef;
    [SerializeField] private TemporalManager TemporalManagerRef;
    [SerializeField] private CameraManager CameraManagerRef;
    [SerializeField] private CutsceneManager CutsceneManagerRef;

    [Header("Prefabs")]
    [SerializeField] private GameObject PlayerRef;

    /* Monobehaviour References. */
    public static GameStateManager GameManager;
    public static UIStateManager UIManager;
    public static WorldStateManager WorldManager;
    public static MaterialManager MaterialManager;
    public static ItemDatabaseManager ItemDatabaseManager;
    public static InventoryManager InventoryManager;
    public static GraphicsManager GraphicsManager;
    public static AudioManager AudioManager;
    public static PlayerStateManager Player;
    public static InputManager InputManager;
    public static TemporalManager TemporalManager;
    public static CameraManager CameraManager;
    public static CutsceneManager CutsceneManager;

    /* Singleton */
    private static PlayerPackage _Instance;
    public static PlayerPackage Instance
    {
        get
        {
            if (_Instance == null)
            {
                _Instance = FindObjectOfType<PlayerPackage>();
                if (_Instance == null)
                {
                    GameObject singletonObj = new GameObject(typeof(PlayerPackage).Name);
                    _Instance = singletonObj.AddComponent<PlayerPackage>();
                }
            }
            return _Instance;
        }
    }

    void Awake()
    {
        /* Prevent Duplicates. */
        if (_Instance != null && _Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _Instance = this;

        #region information
        /* Initializing Vault. Assuming we want file selection, Vault will need to be initialized else where. */
        /* This will initialize for us, so no need to call Vault.Initialize() here. */
        #endregion
        Vault.FileSelect(1);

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
        WorldManager = WorldManagerRef;
        MaterialManager = MaterialManagerRef;
        ItemDatabaseManager = ItemDatabaseManagerRef;
        InventoryManager = InventoryManagerRef;
        GraphicsManager = GraphicsManagerRef;
        AudioManager = AudioManagerRef;
        InputManager = InputManagerRef;
        TemporalManager = TemporalManagerRef;
        CutsceneManager = CutsceneManagerRef;

        /* Don't Destroy This Object */
        DontDestroyOnLoad(this);
    }

}