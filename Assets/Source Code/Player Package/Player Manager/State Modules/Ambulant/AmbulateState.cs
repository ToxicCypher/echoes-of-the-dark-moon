namespace TCG.Player
{

    using TCG.Input;
    using System.Collections.Generic;
    using UnityEngine;
    using UnityEngine.InputSystem;

    [System.Serializable]
    public class AmbulateState : BaseState
    {
        [Header("Movement Variables")]
        [Tooltip("The movement speed applied in this state.")]
        [Range(0.01f, 20.0f)]
        [SerializeField] public float speed;
        [Tooltip("The maximum movement speed the player can reach in this state.")]
        [Range(0.01f, 20.0f)]
        [SerializeField] public float maxSpeed;

        [Header("Animation Rigging Variables")]
        [Tooltip("The magnitude at which the players spine will tilt or recenter while moving.")]
        [Range(0.01f, 20.0f)]
        [SerializeField] public float spinalTilt;

        private Vector2 moveInput;
        private bool jumpInput;

        public override StateMetadata GetMetadata()
        {
            return new StateMetadata(
                grounded: true,
                useRootMotion: true,
                animation: "Idling",
                blendParameter: "Ambulation",
                style: StateStyle.Grounded,
                maxSpeed: maxSpeed,
                transitionDurations: new Dictionary<State, float>
                {
                { State.Falling, 0.1f },
                { State.Jumping, 0.1f }
                }
            );
        }

        public override void EnterState(PlayerStateManager core)
        {
            jumpInput = false;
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
            MovementManager.ApplyGravity();
            DirectionManager.SetDirection(moveInput);
            SpeedManager.SetSmoothSpeed(speed, moveInput);
            SpeedManager.ApplySpeed();
            MovementManager.ApplyMovement();
            AnimationManager.SetBlendParameter(GetMetadata().GetBlendTreeParameter(), SpeedManager.current);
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
            AnimationManager.SetBlendParameter(GetMetadata().GetBlendTreeParameter(), 0.0f);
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
        }

        private void OnJump(InputAction.CallbackContext context)
        {
            if (PlayerPackage.Player.disabled == true)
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
            if (PlayerPackage.Player.disabled == true)
            {
                moveInput = Vector2.zero;
            }
            else
            {
                moveInput = context.ReadValue<Vector2>();
            }
            MoveInputTracker.RecordMoveInput(moveInput);
        }
    }

}