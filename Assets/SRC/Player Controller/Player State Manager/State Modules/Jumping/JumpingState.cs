using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[System.Serializable]
public class JumpingState : BaseState
{
    [Header("Movement Variables")]
    [Tooltip("The movement speed applied in this state.")]
    [Range(0.0f, 100.0f)]
    [SerializeField] private float speed;
    [Tooltip("The jump power applied to the player when jumping.")]
    [Range(0.0f, 50.0f)]
    [SerializeField] public float jumpPower;
    [Tooltip("The type of jump behaviour the player will exhibit.")]
    [SerializeField] public Jump jumpStyle;

    private Vector2 moveInput;
    private bool jumpInput;
    private Dictionary<string, dynamic> meta;

    public override Dictionary<string, dynamic> GetMetadata()
    {
        meta = new Dictionary<string, dynamic>
        {
            { "Grounded", false },
            { "Animation", Animator.StringToHash("Jumping") },
            { "Style", "Airborne" },
            { "Max Speed", speed },
            { "Input Threshold", 0.25f },
            { "Transition Durations", new Dictionary<State, float> {
                { State.Idle, 0.1f },
                { State.Walking, 0.1f },
                { State.Running, 0.1f }
            }
            }
        };
        return meta;
    }

    public override void SetMetadata(Dictionary<string, dynamic> meta)
    {
        this.meta = meta;
    }

    public override void EnterState(StateManagerCore core)
    {
        jumpInput = true;
        AnimationManager.CrossfadeAnimation();
    }

    public override void OnEnableState(StateManagerCore core)
    {
        GlobalObjectController.InputManager.GetPlayerInputSystem().Jumping.Enable();
        GlobalObjectController.InputManager.GetPlayerInputSystem().Jumping.Move.performed += OnMove;
        GlobalObjectController.InputManager.GetPlayerInputSystem().Jumping.Move.started += OnMove;
        GlobalObjectController.InputManager.GetPlayerInputSystem().Jumping.Move.canceled += OnMove;
        GlobalObjectController.InputManager.GetPlayerInputSystem().Jumping.Jump.started += OnJump;
        GlobalObjectController.InputManager.GetPlayerInputSystem().Jumping.Jump.canceled += OnJump;
    }

    public override void UpdateState(StateManagerCore core)
    {
        RotationManager.SetRotation(moveInput);
        MovementManager.ApplyGravity(2.0f); 
        MovementManager.ApplyJump(jumpPower);
        DirectionManager.SetDirection(moveInput);
        SpeedManager.SetSmoothSpeed(speed, moveInput);
        SpeedManager.ApplySpeed();
        MovementManager.ApplyMovement();
        StateCheck(core);
    }

    public override void LateUpdateState(StateManagerCore core)
    {

    }

    public override void FixedUpdateState(StateManagerCore core)
    {

    }

    public override void OnDisableState(StateManagerCore core)
    {
        GlobalObjectController.InputManager.GetPlayerInputSystem().Jumping.Disable();
    }

    public override void ExitState(StateManagerCore core)
    {
        jumpInput = false;
    }

    public override void OnCollisionEnter(StateManagerCore core, Collision collision)
    {

    }

    public override void OnTriggerEnter(StateManagerCore core, Collider other)
    {

    }

    public override void OnTriggerExit(StateManagerCore core, Collider other)
    {

    }

    private void StateCheck(StateManagerCore core)
    {
        if (core.controller.velocity.y <= 0.0f || jumpInput == false)
        {
            core.SwitchState(core.Falling);
            return;
        }

        if (core.controller.isGrounded == true)
        {
            if (SpeedManager.currentSpeed >= core.Walking.speed)
            {
                core.SwitchState(core.Running);
                return;
            }
            else if (SpeedManager.currentSpeed > 0.0f)
            {
                core.SwitchState(core.Walking);
                return;
            }
            else
            {
                core.SwitchState(core.Idle);
                return;
            }
        }
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
        MoveInputTracker.RecordMoveInput(moveInput);
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        jumpInput = context.ReadValueAsButton();
    }
}
