using Cinemachine;
using System.Collections.Generic;
using System.Linq;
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
    [HideInInspector] public TransientState Transient;
    [SerializeField] public IdleState Idle;
    [SerializeField] public WalkingState Walking;
    [SerializeField] public RunningState Running;
    [SerializeField] public JumpingState Jumping;
    [SerializeField] public FallingState Falling;

    private void Awake()
    {
        StateTranslator.DetermineStartingState(startingState);
    }

    void Start()
    {

    }

    void Update()
    {
        /* Refuse Update When GameState is not Correct. */
        if (GlobalObjectController.GameManager.GetGameState() == GameState.PAUSED) { return; }
        if (GlobalObjectController.GameManager.GetGameState() == GameState.VIEWING_INVENTORY) { return; }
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
        StateHistory.currentState.OnCollisionEnter(this, collision);
    }

    private void OnTriggerEnter(Collider other)
    {
        StateHistory.currentState.OnTriggerEnter(this, other);
    }

    private void OnTriggerExit(Collider other)
    {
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

    public void ForceState(Dictionary<string, dynamic> configuration)
    {
        /* Concat Mocked State Meta w/ ForcedState Configuration */
        Dictionary<string, dynamic> meta = StateMetadataInterface.GetFullMetadata(StateTranslator.ToState(configuration["Mocked State"]));
        meta = meta.Concat(configuration).ToDictionary(pair => pair.Key, pair => pair.Value);

        /* Pull Base State for Downstream Use */
        BaseState state = meta["Mocked State"];

        StateHistory.targetState = State.Transient;
        StateHistory.currentState.OnDisableState(this);
        StateHistory.currentState.ExitState(this);
        state = Transient;
        StateHistory.currentState = state;
        StateHistory.RecordState(StateHistory.currentState);
        state.SetMetadata(meta);
        state.EnterState(this);
        state.OnEnableState(this);
    }
}
