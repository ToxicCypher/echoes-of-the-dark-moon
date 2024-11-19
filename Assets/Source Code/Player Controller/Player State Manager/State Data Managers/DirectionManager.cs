using UnityEngine;

public class DirectionManager : MonoBehaviour
{
    public static Vector3 direction;

    public static void SetDirection(Vector2 moveInput)
    {
        float directionModifier = StateStyleTranslator.DetermineStyleModifier();

        if (moveInput != Vector2.zero)
        {
            Vector3 cameraForward = Vector3.Scale(GlobalObjectController.Player.mainCamera.transform.forward, new Vector3(1, 0, 1)).normalized;
            Vector3 cameraRight = Vector3.Scale(GlobalObjectController.Player.mainCamera.transform.right, new Vector3(1, 0, 1)).normalized;
            Vector3 targetDirection = (cameraForward * moveInput.y + cameraRight * moveInput.x).normalized;
            direction = Vector3.MoveTowards(direction, targetDirection, directionModifier * Time.deltaTime);
            MovementManager.movement.x = direction.x;
            MovementManager.movement.z = direction.z;
        }
        else
        {
            if (MoveInputTracker.list.Count < MoveInputTracker.historyLimit)
            {
                direction = Vector3.MoveTowards(direction, GlobalObjectController.Player.transform.forward, directionModifier * Time.deltaTime);
                MovementManager.movement.x = direction.x;
                MovementManager.movement.z = direction.z;
            }
            else
            {
                direction = Vector3.MoveTowards(direction, MoveInputTracker.GetMoveInputHistoryAverage(), directionModifier * Time.deltaTime);
                MovementManager.movement.x = direction.x;
                MovementManager.movement.z = direction.z;
            }
        }
    }

    /* Functions in this sub-class pertain to TransientState functionality. */
    public class Overriden
    {
        public static void SetDirection()
        {
            float directionModifier = StateStyleTranslator.DetermineStyleModifier();
            direction = Vector3.MoveTowards(direction, GlobalObjectController.Player.transform.forward, directionModifier * Time.deltaTime);
            MovementManager.movement.x = direction.x;
            MovementManager.movement.z = direction.z;
        }
    }
}
