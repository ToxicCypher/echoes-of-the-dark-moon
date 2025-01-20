namespace Player
{
    using System.Collections.Generic;
    using Unity.VisualScripting;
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

        public override StateMetadata GetMetadata()
        {
            return new StateMetadata(
                grounded: false,
                animation: "Falling",
                style: StateStyle.Airborne,
                maxSpeed: speed,
                inputThreshold: 0.25f,
                transitionDurations: new Dictionary<State, float>
                {
                { State.Jumping, 0.5f }
                }
            );
        }

        public override void EnterState(StateManagerCore core)
        {
            AnimationManager.CrossfadeAnimation();
            if (StateMetadataInterface.StateIsGrounded(previous: true) == true)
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
            PlayerPackage.InputManager.Subscribe(OnMove, InputType.Move, performed: true, started: true, canceled: true);
        }

        public override void OnEnableState(StateManagerCore core)
        {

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

        private void OnMove(InputAction.CallbackContext context)
        {
            if (StateManagerFlags.PLAYER_DISABLED == true)
            {
                moveInput = Vector2.zero;
            }
            else if (context.ReadValue<Vector2>().magnitude >= StateMetadataInterface.GetStateInputThreshold(target: State.Walking))
            {
                moveInput = context.ReadValue<Vector2>();
            }
            else
            {
                moveInput = Vector2.zero;
            }
            MoveInputTracker.RecordMoveInput(moveInput);
        }
    }

}