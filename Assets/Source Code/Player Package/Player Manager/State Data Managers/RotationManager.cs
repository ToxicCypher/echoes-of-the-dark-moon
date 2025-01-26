namespace TCG.Player
{

    using UnityEngine;

    public class RotationManager : MonoBehaviour
    {
        public static Vector3 current;
        public static Vector3 target;

        private static Vector2 input;

        public static void SetRotation(Vector2 moveInput)
        {
            /* Record Move Input for Local Use. */
            input = moveInput;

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

                current = PlayerPackage.Player.transform.rotation.eulerAngles;
            }
        }

        /* Get the Direction the Player is Rotating Toward. */
        public static float MovingTowardRotation()
        {
            if (input.x != 0.0f)
            {
                float angle = Vector3.SignedAngle(PlayerPackage.Player.transform.forward, target, Vector3.up);

                /* Ignored if not Beyond Threshold. */
                if (Mathf.Abs(angle) > 20.0f)
                {
                    float normalized = MathUtils.NormalizeFloat(angle, min: -180.0f, max: 180.0f);
                    return normalized;
                }
            }

            /* If Criteria is not met, return 0.0f. [Not Traveling Toward Direction.] */
            return 0.0f;
        }

    }

}