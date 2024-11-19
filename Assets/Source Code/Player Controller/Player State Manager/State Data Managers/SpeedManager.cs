using UnityEngine;

public class SpeedManager : MonoBehaviour
{
    public static float currentSpeed;

    public static void SpeedOverride(float speed)
    {
        currentSpeed = speed;
    }

    public static void SetSmoothSpeed(float targetSpeed, Vector2 moveInput)
    {
        float speedModifier = StateStyleTranslator.DetermineStyleModifier();

        /*Targeting grounded states*/
        if (moveInput.magnitude >= StateMetadataInterface.GetStateInputThreshold() && StateMetadataInterface.StateIsGrounded() == true)
        {
            currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, speedModifier * Time.deltaTime);
        }
        /*Targeting airborne states*/
        else if (moveInput.magnitude >= StateMetadataInterface.GetStateInputThreshold() && StateMetadataInterface.StateIsGrounded() == false)
        {
            currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, speedModifier * Time.deltaTime);
        }
        else
        {
            currentSpeed = Mathf.MoveTowards(currentSpeed, 0.0f, (speedModifier * 2.5f) * Time.deltaTime);
        }
    }

    public static void ApplySpeed()
    {
        MovementManager.movement.z *= currentSpeed;
        MovementManager.movement.x *= currentSpeed;
    }

    /* Functions in this sub-class pertain to TransientState functionality. */
    public class Overriden
    {
        public static void SetSmoothSpeed(float targetSpeed)
        {
            float speedModifier = StateStyleTranslator.DetermineStyleModifier();
            currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, speedModifier * Time.deltaTime);
        }
    }
}
