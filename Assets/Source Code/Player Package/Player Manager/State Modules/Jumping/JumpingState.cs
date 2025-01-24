namespace TCG.Player
{

    using TCG.Input;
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

        public override StateMetadata GetMetadata()
        {
            return new StateMetadata(
                grounded: false,
                useRootMotion: false,
                animation: "Jumping",
                blendParameters: null,
                style: StateStyle.Airborne,
                maxSpeed: speed,
                inputThreshold: 0.25f,
                transitionDurations: new Dictionary<State, float>
                {
                { State.Idling, 0.1f },
                { State.Walking, 0.1f },
                { State.Running, 0.1f }
                }
            );
        }

        public override void EnterState(PlayerStateManager core)
        {
            jumpInput = true;
            AnimationManager.CrossfadeAnimation();
            AnimationManager.ToggleRootMotion();
            PlayerPackage.InputManager.Subscribe(OnMove, InputType.Move, performed: true, started: true, canceled: true);
            PlayerPackage.InputManager.Subscribe(OnJump, InputType.Jump, performed: true, started: true, canceled: true);
        }

        public override void OnEnableState(PlayerStateManager core)
        {

        }

        public override void UpdateState(PlayerStateManager core)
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

        public override void LateUpdateState(PlayerStateManager core)
        {

        }

        public override void FixedUpdateState(PlayerStateManager core)
        {

        }

        public override void OnDisableState(PlayerStateManager core)
        {

        }

        public override void ExitState(PlayerStateManager core)
        {
            jumpInput = false;
        }

        public override void OnCollisionEnter(PlayerStateManager core, Collision collision)
        {

        }

        public override void OnTriggerEnter(PlayerStateManager core, Collider other)
        {

        }

        public override void OnTriggerExit(PlayerStateManager core, Collider other)
        {

        }

        private void StateCheck(PlayerStateManager core)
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
                    core.SwitchState(core.Idling);
                    return;
                }
            }
        }

        private void OnJump(InputAction.CallbackContext context)
        {
            if (StateManagerFlags.PLAYER_DISABLED == true)
            {
                jumpInput = false;
                return;
            }
            else
            {
                jumpInput = context.ReadValueAsButton();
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