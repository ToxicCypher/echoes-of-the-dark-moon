namespace TCG.Player
{

    using TCG.Input;
    using System.Collections.Generic;
    using UnityEngine;
    using UnityEngine.InputSystem;

    [System.Serializable]
    public class WalkingState : BaseState
    {
        [Header("Movement Variables")]
        [Tooltip("The movement speed applied in this state.")]
        [Range(0.0f, 100.0f)]
        [SerializeField] public float speed;

        private Vector2 moveInput;
        private bool jumpInput;

        public override StateMetadata GetMetadata()
        {
            return new StateMetadata(
                grounded: true,
                useRootMotion: true,
                animation: "Walking",
                blendParameters: null,
                style: StateStyle.Grounded,
                maxSpeed: speed,
                inputThreshold: 0.2f,
                transitionDurations: new Dictionary<State, float>
                {
                { State.Idling, 0.025f },
                { State.Running, 0.5f },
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
            if (StateLineage.GetPreviousState() == core.Idling)
            {
                SpeedManager.currentSpeed = speed * 0.5f;
            }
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

            if (SpeedManager.currentSpeed <= core.Idling.speed)
            {
                core.SwitchState(core.Idling);
                return;
            }

            if (moveInput.magnitude > StateMetadataInterface.GetStateInputThreshold(target: State.Running) && SpeedManager.currentSpeed >= speed)
            {
                core.SwitchState(core.Running);
                return;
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