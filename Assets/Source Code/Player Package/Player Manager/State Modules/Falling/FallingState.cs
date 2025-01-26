namespace TCG.Player
{

    using TCG.Input;
    using System.Collections.Generic;
    using UnityEngine;
    using UnityEngine.InputSystem;

    [System.Serializable]
    public class FallingState : BaseState
    {
        [Header("Movement Variables")]
        [Tooltip("The movement speed applied in this state.")]
        [Range(0.0f, 20.0f)]
        [SerializeField] private float speed;
        [Tooltip("The maximum movement speed the player can reach in this state.")]
        [Range(0.01f, 20.0f)]
        [SerializeField] public float maxSpeed;
        [Tooltip("The type of jump behaviour the player will exhibit.")]
        [SerializeField] public Fall fallStyle;

        [Header("Animation Rigging Variables")]
        [Tooltip("The magnitude at which the players spine will tilt or recenter while moving.")]
        [Range(0.01f, 20.0f)]
        [SerializeField] public float spinalTilt;

        private float gravityMagnitude;
        private Vector2 moveInput;

        public override StateMetadata GetMetadata()
        {
            return new StateMetadata(
                grounded: false,
                useRootMotion: false,
                animation: "Falling",
                blendParameter: null,
                style: StateStyle.Airborne,
                maxSpeed: maxSpeed,
                transitionDurations: new Dictionary<State, float>
                {
                { State.Jumping, 0.5f }
                }
            );
        }

        public override void EnterState(PlayerStateManager core)
        {
            AnimationManager.CrossfadeAnimation();
            AnimationManager.ToggleRootMotion();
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

        public override void OnEnableState(PlayerStateManager core)
        {

        }

        public override void UpdateState(PlayerStateManager core)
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
            if (core.controller.isGrounded == true)
            {
                core.SwitchState(core.Ambulate);
                return;
            }
        }

        private void OnMove(InputAction.CallbackContext context)
        {
            if (PlayerPackage.Player.disabled == true)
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