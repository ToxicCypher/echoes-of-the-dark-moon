namespace TCG.Player
{
    using UnityEngine;

    public class SpeedManager : MonoBehaviour
    {
        public static float current;
        public static float target;

        public static void SpeedOverride(float speed)
        {
            current = speed;
        }

        public static void SetSmoothSpeed(float speedMultiplier, Vector2 moveInput)
        {
            /* Get Speed Modifier for this State. */
            float speedModifier = StateStyleTranslator.DetermineStyleModifier();

            /* Get Maximum Speed for this State. */
            float maxSpeed = StateMetadataInterface.GetStateMaxSpeed();

            /* Calculate This Frames Speed to Apply. */
            target = speedMultiplier * moveInput.magnitude;

            /* Impose speed cap. */
            if (target > maxSpeed)
            {
                target = maxSpeed;
            }

            /*Targeting grounded states*/
            if (target > current)
            {
                current = Mathf.MoveTowards(current, target, speedModifier * Time.deltaTime);
            }
            else
            {
                current = Mathf.MoveTowards(current, target, (speedModifier * 2.5f) * Time.deltaTime);
            }
        }

        public static void ApplySpeed()
        {
            MovementManager.movement.z *= current;
            MovementManager.movement.x *= current;
        }
    }

}