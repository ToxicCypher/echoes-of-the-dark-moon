namespace TCG.Player
{
    using Cinemachine;
    using UnityEngine;

    [RequireComponent(typeof(StateManagerConfig))]
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(BoxCollider))]
    [RequireComponent(typeof(Animator))]
    public class PlayerStateManager : MonoBehaviour
    {
        [Header("Shared Components")]
        [Tooltip("Reference to the camera that is rendering the scene.")]
        [SerializeField] public Camera mainCamera;
        [SerializeField] public CinemachineFreeLook thirdPersonCamera;
        [SerializeField] public Animator animator;

        [SerializeField] public CharacterController controller;
        [SerializeField] public StateManagerConfig config;

        [Header("General Settings")]
        [Tooltip("The state that the player should start in upon loading this scene.")]
        [SerializeField] private State startingState;

        [Header("State Definitions")]
        [SerializeField] public IdlingState Idling;
        [SerializeField] public WalkingState Walking;
        [SerializeField] public RunningState Running;
        [SerializeField] public JumpingState Jumping;
        [SerializeField] public FallingState Falling;

        void Start()
        {
            /* Subscribe to Delegates [Timestoppers] */
            PlayerPackage.GameManager.Cutscene.onCutscene -= () => StateManagerFlags.PLAYER_DISABLED = true;
            PlayerPackage.GameManager.Cutscene.onCutscene += () => StateManagerFlags.PLAYER_DISABLED = true;
            PlayerPackage.GameManager.GameOver.onGameOver -= () => StateManagerFlags.PLAYER_DISABLED = true;
            PlayerPackage.GameManager.GameOver.onGameOver += () => StateManagerFlags.PLAYER_DISABLED = true;
            PlayerPackage.GameManager.Paused.onPaused -= () => StateManagerFlags.PLAYER_DISABLED = true;
            PlayerPackage.GameManager.Paused.onPaused += () => StateManagerFlags.PLAYER_DISABLED = true;

            /* Subscribe to Delegates [Not Timestoppers] */
            PlayerPackage.GameManager.Exiting.onExitingGame -= () => StateManagerFlags.PLAYER_DISABLED = true;
            PlayerPackage.GameManager.Exiting.onExitingGame += () => StateManagerFlags.PLAYER_DISABLED = true;
            PlayerPackage.GameManager.Inventory.onInventory -= () => StateManagerFlags.PLAYER_DISABLED = true;
            PlayerPackage.GameManager.Inventory.onInventory += () => StateManagerFlags.PLAYER_DISABLED = true;
            PlayerPackage.GameManager.Default.onDefault -= () => StateManagerFlags.PLAYER_DISABLED = false;
            PlayerPackage.GameManager.Default.onDefault += () => StateManagerFlags.PLAYER_DISABLED = false;

            StateTranslator.DetermineStartingState(startingState);
        }

        void Update()
        {
            StateLineage.currentState.UpdateState(this);
        }

        void LateUpdate()
        {
            StateLineage.currentState.LateUpdateState(this);
        }

        void FixedUpdate()
        {
            StateLineage.currentState.FixedUpdateState(this);
        }

        void OnCollisionEnter(Collision collision)
        {
            if (StateManagerFlags.PLAYER_DISABLED) { return; }
            StateLineage.currentState.OnCollisionEnter(this, collision);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (StateManagerFlags.PLAYER_DISABLED) { return; }
            StateLineage.currentState.OnTriggerEnter(this, other);
        }

        private void OnTriggerExit(Collider other)
        {
            if (StateManagerFlags.PLAYER_DISABLED) { return; }
            StateLineage.currentState.OnTriggerExit(this, other);
        }

        public void SwitchState(BaseState state)
        {
            /* Exiting Current State. */
            /* Is there a state to exit? */
            if (StateLineage.currentState != null)
            {
                StateLineage.currentState.OnDisableState(this);
                StateLineage.currentState.ExitState(this);
            }

            /* Entering New State. */
            StateLineage.currentState = state;
            StateLineage.RecordState(StateLineage.currentState);
            StateLineage.currentState.EnterState(this);
            StateLineage.currentState.OnEnableState(this);
        }
    }
}

