namespace TCG.Player
{
    using UnityEngine;

    public class RotationManager : MonoBehaviour
    {
        public static Vector3 rotation;

        // Rotation seems frame rate dependent.
        public static void SetRotation(Vector2 moveInput)
        {
            if (moveInput != Vector2.zero && PlayerPackage.Player.config.agility != 0.0f)
            {
                float rotationSmoothVelocity = 0.0f;
                float targetYRotation = Mathf.Atan2(moveInput.x, moveInput.y) * Mathf.Rad2Deg + PlayerPackage.Player.mainCamera.transform.eulerAngles.y;
                rotation = new Vector3(PlayerPackage.Player.transform.eulerAngles.x, Mathf.SmoothDampAngle(PlayerPackage.Player.transform.eulerAngles.y, targetYRotation, ref rotationSmoothVelocity, PlayerPackage.Player.config.rotationDuration), PlayerPackage.Player.transform.eulerAngles.z);
                PlayerPackage.Player.transform.eulerAngles = rotation;
            }
        }
    }

}