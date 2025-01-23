namespace TCG.Player
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Unity.VisualScripting;

    public static class StateLineage
    {
        public static Queue<BaseState> history = new Queue<BaseState> { };
        public static List<BaseState> list = new List<BaseState>();
        public static BaseState currentState;
        public static int maximum = 10;

        /* Queue the Current State */
        public static void RecordState(BaseState state)
        {
            if (history.Count >= maximum)
            {
                history.Dequeue();
            }
            history.Enqueue(state);
            list = new List<BaseState>(history.Reverse());
        }

        /* Get State History by Index */
        public static BaseState GetHistoricalIndex(int index)
        {
            if (index < list.Count)
            {
                return list[index];
            }
            else
            {
                return null;
            }
        }

        /* Previous State */
        public static BaseState GetPreviousState()
        {
            if (1 < list.Count)
            {
                return list[1];
            }
            else
            {
                return null;
            }
        }

        /* Previous State to Previous State */
        public static BaseState GetThirdStateInHistory()
        {
            if (2 < list.Count)
            {
                return list[2];
            }
            else
            {
                return null;
            }
        }

        /* Get a List Representation of State History */
        public static List<BaseState> GetFullHistory()
        {
            return list;
        }
    }

}