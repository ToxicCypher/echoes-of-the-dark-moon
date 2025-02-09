namespace TCG.Player
{
    using Cinemachine;
    using TCG.Scenes;
    using TCG.Timeline;
    using UnityEngine;
    using UnityEngine.SceneManagement;
    using VDM;

    [RequireComponent(typeof(StateManagerConfig))]
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(BoxCollider))]
    [RequireComponent(typeof(Animator))]
    public class PlayerStateManager : MonoBehaviour
    {
        /* Flag for Disabling Player. */
        [HideInInspector] public bool disabled = false;

        [Header("Shared Components")]
        [Tooltip("Reference to the camera that is rendering the scene.")]
        [SerializeField] public Camera mainCamera;
        [SerializeField] public CinemachineFreeLook thirdPersonCamera;
        [SerializeField] public Animator animator;
        [SerializeField] public CharacterController controller;
        [SerializeField] public StateManagerConfig config;

        [Header("Animation Rigging Constraint Objects")]
        [SerializeField] public Transform spineConstraint;

        [Header("General Settings")]
        [Tooltip("The state that the player should start in upon loading this scene.")]
        [SerializeField] private State startingState;

        [Header("State Definitions")]
        [SerializeField] public AmbulateState Ambulate;
        [SerializeField] public JumpingState Jumping;
        [SerializeField] public FallingState Falling;

        void Start()
        {
            /* Subscribe to Delegates [Timestoppers] */
            GlobalManager.GameManager.Cutscene.onCutscene -= () => disabled = true;
            GlobalManager.GameManager.Cutscene.onCutscene += () => disabled = true;
            GlobalManager.GameManager.GameOver.onGameOver -= () => disabled = true;
            GlobalManager.GameManager.GameOver.onGameOver += () => disabled = true;
            GlobalManager.GameManager.Paused.onPaused -= () => disabled = true;
            GlobalManager.GameManager.Paused.onPaused += () => disabled = true;

            /* Subscribe to Delegates [Not Timestoppers] */
            GlobalManager.GameManager.Exiting.onExitingGame -= () => disabled = true;
            GlobalManager.GameManager.Exiting.onExitingGame += () => disabled = true;
            GlobalManager.GameManager.Inventory.onInventory -= () => disabled = true;
            GlobalManager.GameManager.Inventory.onInventory += () => disabled = true;
            GlobalManager.GameManager.Default.onDefault -= () => disabled = false;
            GlobalManager.GameManager.Default.onDefault += () => disabled = false;

            StateTranslator.DetermineStartingState(startingState);

            /* Subscribe to SceneLoaded Event. */
            SceneManager.sceneLoaded += SceneLoaded;
        }

        void Update()
        {
            StateLineage.GetCurrentState().UpdateState(this);
        }

        void LateUpdate()
        {
            StateLineage.GetCurrentState().LateUpdateState(this);
        }

        void FixedUpdate()
        {
            StateLineage.GetCurrentState().FixedUpdateState(this);
        }

        void OnCollisionEnter(Collision collision)
        {
            if (disabled) { return; }
            StateLineage.GetCurrentState().OnCollisionEnter(this, collision);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (disabled) { return; }
            StateLineage.GetCurrentState().OnTriggerEnter(this, other);
        }

        private void OnTriggerExit(Collider other)
        {
            if (disabled) { return; }
            StateLineage.GetCurrentState().OnTriggerExit(this, other);
        }

        public void SwitchState(BaseState state)
        {
            /* Exiting Current State. */
            /* Is there a state to exit? */
            if (StateLineage.GetCurrentState() != null)
            {
                StateLineage.GetCurrentState().OnDisableState(this);
                StateLineage.GetCurrentState().ExitState(this);
            }

            /* Entering New State. */
            StateLineage.RecordState(state);
            StateLineage.GetCurrentState().EnterState(this);
            StateLineage.GetCurrentState().OnEnableState(this);
        }

        public void WarpPlayer(Vector3 position, Quaternion rotation)
        {
            SpeedManager.current = 0.0f;
            controller.enabled = false;
            controller.transform.SetPositionAndRotation(position, rotation);
            controller.enabled = true;
        }

        private void SceneLoaded(Scene scene, LoadSceneMode mode)
        {
            /* Move Player to New Active Scene. */
            SceneManager.MoveGameObjectToScene(gameObject, SceneManager.GetActiveScene());

            /* Find Spawn Point in new Scene. */
            CutsceneTriggerHandler handler = SceneSearchUtils.FindTargetLoadingZone();

            /* Update the current World Metadata with the discovered spawn point so if we ever need to respawn, we know where to do so. */
            WorldLineage.GetCurrentState().SetSpawnTransform(handler.spawnTransform);

            /* Position the player at the discovered spawn location in the new scene. */
            WarpPlayer(handler.spawnTransform.position, handler.spawnTransform.rotation);

            /* Update Save Data. */
            Vault.Data().lastSpawnPosition = handler.spawnTransform.position;
            Vault.Data().lastSpawnRotation = handler.spawnTransform.rotation;
        }
    }
}

