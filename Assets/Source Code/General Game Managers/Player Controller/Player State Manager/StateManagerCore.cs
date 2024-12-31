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

    void Start()
    {
        /* Subscribe to Delegates [Timestoppers] */
        PlayerPackage.GameManager.onCutScene -= () => StateManagerFlags.PLAYER_DISABLED = true;
        PlayerPackage.GameManager.onCutScene += () => StateManagerFlags.PLAYER_DISABLED = true;
        PlayerPackage.GameManager.onGameOver -= () => StateManagerFlags.PLAYER_DISABLED = true;
        PlayerPackage.GameManager.onGameOver += () => StateManagerFlags.PLAYER_DISABLED = true;
        PlayerPackage.GameManager.onPause -= () => StateManagerFlags.PLAYER_DISABLED = true;
        PlayerPackage.GameManager.onPause += () => StateManagerFlags.PLAYER_DISABLED = true;

        /* Subscribe to Delegates [Not Timestoppers] */
        PlayerPackage.GameManager.onExitGame -= () => StateManagerFlags.PLAYER_DISABLED = true;
        PlayerPackage.GameManager.onExitGame += () => StateManagerFlags.PLAYER_DISABLED = true;
        PlayerPackage.GameManager.onViewingInventory -= () => StateManagerFlags.PLAYER_DISABLED = true;
        PlayerPackage.GameManager.onViewingInventory += () => StateManagerFlags.PLAYER_DISABLED = true;
        PlayerPackage.GameManager.onDefault -= () => StateManagerFlags.PLAYER_DISABLED = false;
        PlayerPackage.GameManager.onDefault += () => StateManagerFlags.PLAYER_DISABLED = false;

        StateTranslator.DetermineStartingState(startingState);
    }

    void Update()
    {
        StateHistory.currentState.UpdateState(this);
    }

    void LateUpdate()
    {
        StateHistory.currentState.LateUpdateState(this);
    }

    void FixedUpdate()
    {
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
