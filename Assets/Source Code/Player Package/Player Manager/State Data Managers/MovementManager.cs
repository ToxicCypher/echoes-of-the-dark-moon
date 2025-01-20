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
            if (movement.y <= PlayerPackage.Player.config.maximumGravity)
            {
                movement.y = PlayerPackage.Player.config.maximumGravity;
                return;
            }

            if (PlayerPackage.Player.controller.isGrounded == true)
            {
                movement.y = PlayerPackage.Player.config.groundedGravity;
            }
        }

        /* Jumping Movement */
        public static void ApplyJump(float jumpPower)
        {
            if (PlayerPackage.Player.controller.isGrounded == true)
            {
                movement.y = jumpPower;
            }
        }

        /* General Movement */
        public static void ApplyMovement()
        {
            PlayerPackage.Player.controller.Move((StateManagerFlags.PLAYER_DISABLED == false ? movement : Vector3.Scale(movement, Vector3.up)) * Time.deltaTime);
        }
    }

}