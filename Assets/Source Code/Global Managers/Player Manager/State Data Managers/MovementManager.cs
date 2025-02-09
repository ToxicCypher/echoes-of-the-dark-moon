namespace TCG.Player
{
    using UnityEngine;

    public class MovementManager : MonoBehaviour
    {
        public static Vector3 movement;

        /* Vertical Movement / Gravity */
        public static void ApplyGravity(float magnitude = 1.0f)
        {
            movement.y += (StateManagerConstants.GRAVITY * magnitude) * Time.deltaTime;
            if (movement.y <= GlobalManager.Player.config.maximumGravity)
            {
                movement.y = GlobalManager.Player.config.maximumGravity;
                return;
            }

            if (GlobalManager.Player.controller.isGrounded == true)
            {
                movement.y = GlobalManager.Player.config.groundedGravity;
            }
        }

        /* Jumping Movement */
        public static void ApplyJump(float jumpPower)
        {
            if (GlobalManager.Player.controller.isGrounded == true)
            {
                movement.y = jumpPower;
            }
        }

        /* General Movement */
        public static void ApplyMovement()
        {
            GlobalManager.Player.controller.Move((GlobalManager.Player.disabled == false ? movement : Vector3.Scale(movement, Vector3.up)) * Time.deltaTime);
        }
    }

}