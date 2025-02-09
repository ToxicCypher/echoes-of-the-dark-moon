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
        [Range(0.0f, 20.0f)]
        [SerializeField] private float speed;
        [Tooltip("The maximum movement speed the player can reach in this state.")]
        [Range(0.01f, 20.0f)]
        [SerializeField] public float maxSpeed;
        [Tooltip("The jump power applied to the player when jumping.")]
        [Range(0.0f, 50.0f)]
        [SerializeField] public float jumpPower;
        [Tooltip("The type of jump behaviour the player will exhibit.")]
        [SerializeField] public Jump jumpStyle;

        [Header("Animation Rigging Variables")]
        [Tooltip("The magnitude at which the players spine will tilt or recenter while moving.")]
        [Range(0.01f, 20.0f)]
        [SerializeField] public float spinalTilt;

        private Vector2 moveInput;
        private bool jumpInput;

        public override StateMetadata GetMetadata()
        {
            return new StateMetadata(
                grounded: false,
                useRootMotion: false,
                animation: "Jumping",
                blendParameter: null,
                style: StateStyle.Airborne,
                maxSpeed: maxSpeed,
                transitionDurations: new Dictionary<State, float>
                {
                { State.Ambulate, 0.1f }
                }
            );
        }

        public override void EnterState(PlayerStateManager core)
        {
            jumpInput = true;
            AnimationManager.CrossfadeAnimation();
            AnimationManager.ToggleRootMotion();
            GlobalManager.InputManager.Subscribe(OnMove, InputType.Move, performed: true, started: true, canceled: true);
            GlobalManager.InputManager.Subscribe(OnJump, InputType.Jump, performed: true, started: true, canceled: true);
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
            AnimationManager.ApplySpinalTilt(moveInput, spinalTilt);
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
                core.SwitchState(core.Ambulate);
                return;
            }
        }

        private void OnJump(InputAction.CallbackContext context)
        {
            if (GlobalManager.Player.disabled == true)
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
            if (GlobalManager.Player.disabled == true)
            {
                moveInput = Vector2.zero;
                return;
            }
            else
            {
                moveInput = context.ReadValue<Vector2>();
            }
            MoveInputTracker.RecordMoveInput(moveInput);
        }
    }

}