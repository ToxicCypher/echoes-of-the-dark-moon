using UnityEngine;

public class RotationManager : MonoBehaviour
{
    public static Vector3 rotation;

    // Rotation seems frame rate dependent.
    public static void SetRotation(Vector2 moveInput)
    {
        if (moveInput != Vector2.zero && GlobalObjectController.Player.config.agility != 0.0f)
        {
            float rotationSmoothVelocity = 0.0f;
            float targetYRotation = Mathf.Atan2(moveInput.x, moveInput.y) * Mathf.Rad2Deg + GlobalObjectController.Player.mainCamera.transform.eulerAngles.y;
            rotation = new Vector3(GlobalObjectController.Player.transform.eulerAngles.x, Mathf.SmoothDampAngle(GlobalObjectController.Player.transform.eulerAngles.y, targetYRotation, ref rotationSmoothVelocity, GlobalObjectController.Player.config.rotationDuration), GlobalObjectController.Player.transform.eulerAngles.z);
            GlobalObjectController.Player.transform.eulerAngles = rotation;
        }
    }

    /* Functions in this sub-class pertain to TransientState functionality. */
    public class Overriden
    {
        public static void SetRotation(float targetYRotation)
        {
            float rotationSmoothVelocity = 0.0f;
            rotation = new Vector3(GlobalObjectController.Player.transform.eulerAngles.x, Mathf.SmoothDampAngle(GlobalObjectController.Player.transform.eulerAngles.y, targetYRotation, ref rotationSmoothVelocity, GlobalObjectController.Player.config.rotationDuration), GlobalObjectController.Player.transform.eulerAngles.z);
            GlobalObjectController.Player.transform.eulerAngles = rotation;
        }
    }
}
