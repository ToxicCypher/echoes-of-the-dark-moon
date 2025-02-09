namespace TCG.Player
{
    using System.Collections.Generic;
    using System.Linq;
    using UnityEngine;

    public static class MoveInputTracker
    {
        private static Queue<Vector2> history = new Queue<Vector2> { };
        public static List<Vector2> list = new List<Vector2>();
        public static int historyLimit = 10;

        /* Queue the Current MoveInput Vector2 */
        public static void RecordMoveInput(Vector2 moveInput)
        {
            if (history.Count > historyLimit)
            {
                history.Dequeue();
            }
            history.Enqueue(moveInput);
            list = new List<Vector2>(history.Reverse());
        }

        /* Get Average of the historyLimit MoveInput Values */
        public static Vector2 GetMoveInputHistoryAverage()
        {
            float xAvg = 0.0f;
            float yAvg = 0.0f;
            foreach (Vector2 moveInput in list)
            {
                xAvg += moveInput.x;
                yAvg += moveInput.y;
            }
            xAvg /= list.Count;
            yAvg /= list.Count;
            return new Vector2(xAvg, yAvg);
        }

        /* Get State History by Index */
        public static Vector2 GetHistoricalIndex(int index)
        {
            if (index < list.Count)
            {
                return list[index];
            }
            else
            {
                Debug.LogWarning("No MoveInput history found. Returning Vector2.zero.");
                return Vector2.zero;
            }
        }

        /* Get a List Representation of State History */
        public static List<Vector2> GetFullHistory()
        {
            return list;
        }
    }

}