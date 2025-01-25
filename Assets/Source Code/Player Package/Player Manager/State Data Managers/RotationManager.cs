namespace TCG.Player
{
    using UnityEngine;

    public class RotationManager : MonoBehaviour
    {
        public static Vector3 current;
        public static Vector3 target;

        public static void SetRotation(Vector2 moveInput)
        {
            float rotationModifier = StateStyleTranslator.DetermineStyleModifier();

            if (moveInput != Vector2.zero && PlayerPackage.Player.config.agility > 0.0f)
            {
                Vector3 cameraForward = PlayerPackage.Player.mainCamera.transform.forward;
                cameraForward.y = 0;
                cameraForward.Normalize();

                Vector3 cameraRight = PlayerPackage.Player.mainCamera.transform.right;
                cameraRight.y = 0;
                cameraRight.Normalize();

                target = (cameraForward * moveInput.y + cameraRight * moveInput.x).normalized;

                if (target != Vector3.zero)
                {
                    Quaternion targetRotation = Quaternion.LookRotation(target);
                    PlayerPackage.Player.transform.rotation = Quaternion.Slerp(PlayerPackage.Player.transform.rotation, targetRotation, rotationModifier * Time.deltaTime);
                }
            }
        }
    }

}