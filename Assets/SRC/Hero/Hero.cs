using UnityEngine;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(AudioSource))]
public class Hero : MonoBehaviour
{
    public IHeroState currentState;
    
    // Define all possible states
    public DefaultState defaultState = new();
    public FreemoveState freemoveState = new();
    public JumpState jumpState = new();
    public FallState fallState = new();
    public LadderState ladderState = new();
    public FallRecoverState fallRecoverState = new();

    // Component References
    public CharacterController heroCol;
    public Animator animator;
    public AudioSource audioSource;
    public Transform camera_transform;

    // Properties
    public float speed = 4;
    public Vector3 movement;
    public Vector3 lastVelocity;
    public Vector3 additionalForces;
    public bool canLeap;
    public Transform attachedGround;
    public float terminalVelocity = 50;
    public float elevatorHeight = 0;
    public Ladder currentLadder;
    
    // later: auto-evaluate step timing based on animation duration, likely using root motion as well
    public float ladderStepSpeed = 0.5f;
    public short currentStep;
    public float ladderExitTime;

    void Awake()
    {
        heroCol = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
        camera_transform = Camera.main.transform;
    }

    void Start()
    {
        // Initialize with the desired default state
        TransitionToState(freemoveState);
    }

    void Update()
    {
        /* Explicitly block player movement when in Select/Start Menu(s). */
        if (GlobalObjectController.GameManager.GetGameState() == GameState.VIEWING_INVENTORY) { return; }
        if (GlobalObjectController.GameManager.GetGameState() == GameState.PAUSED) { return; }

        // Update the current state via Unity's update loop.
        currentState.UpdateState(this);
    }

    public void TransitionToState(IHeroState newState)
    {
        currentState?.ExitState(this);       
        currentState = newState;
        currentState.EnterState(this);
    }

    public float MovementInput()
    {        
        if(GlobalObjectController.InputManager.GetDirectionalInput(InputType.MOVE).sqrMagnitude >= 0.125f)
            return GlobalObjectController.InputManager.GetDirectionalInput(InputType.MOVE).sqrMagnitude;
        else
            return 0;
    }

    public void OnControllerColliderHit(ControllerColliderHit hit)
    {
        attachedGround = hit.transform;
    }
}