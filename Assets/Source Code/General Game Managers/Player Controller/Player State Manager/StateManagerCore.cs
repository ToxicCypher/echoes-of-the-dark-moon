using Cinemachine;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(StateManagerConfig))]
[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(BoxCollider))]
[RequireComponent(typeof(Animator))]
public class StateManagerCore : MonoBehaviour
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
    [SerializeField] public IdleState Idle;
    [SerializeField] public WalkingState Walking;
    [SerializeField] public RunningState Running;
    [SerializeField] public JumpingState Jumping;
    [SerializeField] public FallingState Falling;

    private void Awake()
    {
    }

    void Start()
    {
        /* Subscribe to Delegates */
        GlobalObjectController.GameManager.onCutScene -= () => StateManagerFlags.PLAYER_DISABLED = true;
        GlobalObjectController.GameManager.onCutScene += () => StateManagerFlags.PLAYER_DISABLED = true;
        GlobalObjectController.GameManager.onGameOver -= () => StateManagerFlags.PLAYER_DISABLED = true;
        GlobalObjectController.GameManager.onGameOver += () => StateManagerFlags.PLAYER_DISABLED = true;
        GlobalObjectController.GameManager.onPause -= () => StateManagerFlags.PLAYER_DISABLED = true;
        GlobalObjectController.GameManager.onPause += () => StateManagerFlags.PLAYER_DISABLED = true;
        GlobalObjectController.GameManager.onViewingInventory -= () => StateManagerFlags.PLAYER_DISABLED = true;
        GlobalObjectController.GameManager.onViewingInventory += () => StateManagerFlags.PLAYER_DISABLED = true;
        GlobalObjectController.GameManager.onDefault -= () => StateManagerFlags.PLAYER_DISABLED = false;
        GlobalObjectController.GameManager.onDefault += () => StateManagerFlags.PLAYER_DISABLED = false;

        StateTranslator.DetermineStartingState(startingState);
    }

    void Update()
    {
        if (StateManagerFlags.PLAYER_DISABLED) { return; }
        StateHistory.currentState.UpdateState(this);
    }

    void LateUpdate()
    {
        if (StateManagerFlags.PLAYER_DISABLED) { return; }
        StateHistory.currentState.LateUpdateState(this);
    }

    void FixedUpdate()
    {
        if (StateManagerFlags.PLAYER_DISABLED) { return; }
        StateHistory.currentState.FixedUpdateState(this);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (StateManagerFlags.PLAYER_DISABLED) { return; }
        StateHistory.currentState.OnCollisionEnter(this, collision);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (StateManagerFlags.PLAYER_DISABLED) { return; }
        StateHistory.currentState.OnTriggerEnter(this, other);
    }

    private void OnTriggerExit(Collider other)
    {
        if (StateManagerFlags.PLAYER_DISABLED) { return; }
        StateHistory.currentState.OnTriggerExit(this, other);
    }

    public void SwitchState(BaseState state)
    {
        StateHistory.targetState = StateTranslator.ToState(state);
        StateHistory.currentState.OnDisableState(this);
        StateHistory.currentState.ExitState(this);
        StateHistory.currentState = state;
        StateHistory.RecordState(StateHistory.currentState);
        state.EnterState(this);
        state.OnEnableState(this);
    }
}
