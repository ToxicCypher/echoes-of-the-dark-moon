namespace TCG.UI
{

    using UnityEngine;
    using System;
    using System.Collections.Generic;
    using System.Linq;

    public static class StateLineage
    {
        public static Queue<BaseState> history = new Queue<BaseState> { };
        public static List<BaseState> list = new List<BaseState>();
        public static int maximum = 5;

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
            if (list.Count >= index)
            {
                return list[index];
            }
            else
            {
                return null;
            }
        }

        /* Current State */
        public static BaseState GetCurrentState()
        {
            if (list.Count >= 1)
            {
                return list[0];
            }
            else
            {
                return null;
            }
        }

        /* Previous State */
        public static BaseState GetPreviousState()
        {
            if (list.Count >= 2)
            {
                return list[1];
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

