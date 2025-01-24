namespace TCG.Player
{
    using UnityEngine;

    public class SpeedManager : MonoBehaviour
    {
        public static float currentSpeed;

        public static void SpeedOverride(float speed)
        {
            currentSpeed = speed;
        }

        public static void SetSmoothSpeed(float speedMultiplier, Vector2 moveInput)
        {
            /* Get Speed Modifier for this State. */
            float speedModifier = StateStyleTranslator.DetermineStyleModifier();

            /* Get Maximum Speed for this State. */
            float maxSpeed = StateMetadataInterface.GetStateMaxSpeed();

            /* Calculate This Frames Speed to Apply. */
            float targetSpeed = speedMultiplier * moveInput.magnitude;

            /* Impose speed cap. */
            if (targetSpeed > maxSpeed)
            {
                targetSpeed = maxSpeed;
            }

            /*Targeting grounded states*/
            if (targetSpeed > currentSpeed)
            {
                currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, speedModifier * Time.deltaTime);
            }
            else
            {
                currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, (speedModifier * 2.5f) * Time.deltaTime);
            }
        }

        public static void ApplySpeed()
        {
            MovementManager.movement.z *= currentSpeed;
            MovementManager.movement.x *= currentSpeed;
        }
    }

}