using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[System.Serializable]
public class FallingState : BaseState
{
    [Header("Movement Variables")]
    [Tooltip("The movement speed applied in this state.")]
    [Range(0.0f, 100.0f)]
    [SerializeField] private float speed;
    [Tooltip("The type of jump behaviour the player will exhibit.")]
    [SerializeField] public Fall fallStyle;
    private float gravityMagnitude;

    private Vector2 moveInput;
    private Dictionary<string, dynamic> meta;

    public override Dictionary<string, dynamic> GetMetadata()
    {
        meta = new Dictionary<string, dynamic>
        {
            { "Grounded", false },
            { "Animation", Animator.StringToHash("Falling") },
            { "Style", "Airborne" },
            { "Max Speed", speed },
            { "Input Threshold", 0.25f },
            { "Transition Durations", new Dictionary<State, float> {
                { State.Jumping, 0.5f }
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
        AnimationManager.CrossfadeAnimation();
        if (StateMetadataInterface.StateIsGrounded(previous : true) == true)
        {
            MovementManager.movement.y *= 0.5f;
        }
        if (fallStyle == Fall.Light)
        {
            gravityMagnitude = 1.0f;
        } 
        else if (fallStyle == Fall.Standard)
        {
            gravityMagnitude = 2.0f;
        }
        else if (fallStyle == Fall.Heavy)
        {
            gravityMagnitude = 3.0f;
        }
    }

    public override void OnEnableState(StateManagerCore core)
    {
        GlobalObjectController.InputManager.GetPlayerInputSystem().Falling.Enable();
        GlobalObjectController.InputManager.GetPlayerInputSystem().Falling.Move.performed += OnMove;
        GlobalObjectController.InputManager.GetPlayerInputSystem().Falling.Move.started += OnMove;
        GlobalObjectController.InputManager.GetPlayerInputSystem().Falling.Move.canceled += OnMove;
    }

    public override void UpdateState(StateManagerCore core)
    {
        RotationManager.SetRotation(moveInput);
        if (core.controller.velocity.y > 0.0f)
        {
            MovementManager.ApplyGravity(3.0f);
        }
        else
        {
            MovementManager.ApplyGravity(gravityMagnitude);
        }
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
        GlobalObjectController.InputManager.GetPlayerInputSystem().Falling.Disable();
    }

    public override void ExitState(StateManagerCore core)
    {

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
}
