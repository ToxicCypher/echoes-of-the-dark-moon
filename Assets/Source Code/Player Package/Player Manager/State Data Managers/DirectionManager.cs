namespace TCG.Player
{
    using UnityEngine;

    public class DirectionManager : MonoBehaviour
    {
        public static Vector3 current;
        public static Vector3 target;

        public static void SetDirection(Vector2 moveInput)
        {
            float directionModifier = StateStyleTranslator.DetermineStyleModifier();

            if (moveInput != Vector2.zero)
            {
                Vector3 cameraForward = Vector3.Scale(PlayerPackage.Player.mainCamera.transform.forward, new Vector3(1, 0, 1)).normalized;
                Vector3 cameraRight = Vector3.Scale(PlayerPackage.Player.mainCamera.transform.right, new Vector3(1, 0, 1)).normalized;
                target = (cameraForward * moveInput.y + cameraRight * moveInput.x).normalized;
                current = Vector3.Slerp(current, target, directionModifier * Time.deltaTime);
                MovementManager.movement.x = current.x;
                MovementManager.movement.z = current.z;
            }
            else
            {
                if (MoveInputTracker.list.Count < MoveInputTracker.historyLimit)
                {
                    current = Vector3.Slerp(current, PlayerPackage.Player.transform.forward, directionModifier * Time.deltaTime);
                    MovementManager.movement.x = current.x;
                    MovementManager.movement.z = current.z;
                }
                else
                {
                    current = Vector3.Slerp(current, MoveInputTracker.GetMoveInputHistoryAverage(), directionModifier * Time.deltaTime);
                    MovementManager.movement.x = current.x;
                    MovementManager.movement.z = current.z;
                }
            }
        }

        public static bool IsDirectionAbuptlyShifting()
        {
            if (current != Vector3.zero)
            {
                if (target != Vector3.zero)
                {
                    if (Vector3.Angle(current, target) >= 125)
                    {
                        return true;
                    }
                }
            }
            return false;
        }
    }

}