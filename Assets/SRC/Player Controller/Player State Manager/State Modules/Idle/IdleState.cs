using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[System.Serializable]
public class IdleState : BaseState
{
    [Header("Movement Variables")]
    [Tooltip("The movement speed applied in this state.")]
    [Range(0.01f, 100.0f)]
    [SerializeField] public float speed;

    private Vector2 moveInput;
    private bool jumpInput;
    private Dictionary<string, dynamic> meta;

    public override Dictionary<string, dynamic> GetMetadata()
    {
        meta = new Dictionary<string, dynamic>
        {
            { "Grounded", true },
            { "Animation", Animator.StringToHash("Idle") },
            { "Style", "Grounded" },
            { "Max Speed", speed },
            { "Input Threshold", 0.0f },
            { "Transition Durations", new Dictionary<State, float> {
                { State.Falling, 0.1f },
                { State.Jumping, 0.1f }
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
        jumpInput = false;
        AnimationManager.CrossfadeAnimation();
    }

    public override void OnEnableState(StateManagerCore core)
    {
        GlobalObjectController.InputManager.GetPlayerInputSystem().Idle.Enable();
        GlobalObjectController.InputManager.GetPlayerInputSystem().Idle.Move.performed += OnMove;
        GlobalObjectController.InputManager.GetPlayerInputSystem().Idle.Move.started += OnMove;
        GlobalObjectController.InputManager.GetPlayerInputSystem().Idle.Move.canceled += OnMove;
        GlobalObjectController.InputManager.GetPlayerInputSystem().Idle.Jump.started += OnJump;
        GlobalObjectController.InputManager.GetPlayerInputSystem().Idle.Jump.canceled += OnJump;
    }

    public override void UpdateState(StateManagerCore core)
    {
        RotationManager.SetRotation(moveInput);
        MovementManager.ApplyGravity();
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
        GlobalObjectController.InputManager.GetPlayerInputSystem().Idle.Disable();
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
        if (jumpInput == true && core.controller.isGrounded == true)
        {
            core.SwitchState(core.Jumping);
            return;
        }

        if (core.controller.isGrounded == false)
        {
            core.SwitchState(core.Falling);
            return;
        }

        if (moveInput != Vector2.zero)
        {
            core.SwitchState(core.Walking);
            return;
        }
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        if (context.ReadValue<Vector2>().magnitude >= StateMetadataInterface.GetStateInputThreshold(target: State.Walking))
        {
            moveInput = context.ReadValue<Vector2>();
        }
        else
        {
            moveInput = Vector2.zero;
        }
        MoveInputTracker.RecordMoveInput(moveInput);
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        jumpInput = context.ReadValueAsButton();
    }
}
