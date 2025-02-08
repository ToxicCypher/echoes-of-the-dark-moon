namespace TCG.Player
{
    using Cinemachine;
    using UnityEngine;
    using UnityEngine.Animations.Rigging;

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
            PlayerPackage.GameManager.Cutscene.onCutscene -= () => disabled = true;
            PlayerPackage.GameManager.Cutscene.onCutscene += () => disabled = true;
            PlayerPackage.GameManager.GameOver.onGameOver -= () => disabled = true;
            PlayerPackage.GameManager.GameOver.onGameOver += () => disabled = true;
            PlayerPackage.GameManager.Paused.onPaused -= () => disabled = true;
            PlayerPackage.GameManager.Paused.onPaused += () => disabled = true;

            /* Subscribe to Delegates [Not Timestoppers] */
            PlayerPackage.GameManager.Exiting.onExitingGame -= () => disabled = true;
            PlayerPackage.GameManager.Exiting.onExitingGame += () => disabled = true;
            PlayerPackage.GameManager.Inventory.onInventory -= () => disabled = true;
            PlayerPackage.GameManager.Inventory.onInventory += () => disabled = true;
            PlayerPackage.GameManager.Default.onDefault -= () => disabled = false;
            PlayerPackage.GameManager.Default.onDefault += () => disabled = false;

            StateTranslator.DetermineStartingState(startingState);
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

    }
}

