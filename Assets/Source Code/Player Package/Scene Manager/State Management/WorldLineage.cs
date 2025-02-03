namespace TCG.Scenes
{

    using System;
    using System.Collections.Generic;
    using System.Linq;

    public static class WorldLineage
    {
        public static Queue<SceneMetadata> history = new Queue<SceneMetadata> { };
        public static List<SceneMetadata> list = new List<SceneMetadata>();
        public static int maximum = 10;

        /* Queue the Current State */
        public static void RecordState(SceneMetadata metadata)
        {
            if (history.Count >= maximum)
            {
                history.Dequeue();
            }
            history.Enqueue(metadata);
            list = new List<SceneMetadata>(history.Reverse());
        }

        /* Get Current State. */
        public static SceneMetadata GetCurrentState()
        {
            if (list.Count > 0)
            {
                return list[0];
            }
            else
            {
                return null;
            }
        }

        /* Get State History by Index */
        public static SceneMetadata GetHistoricalIndex(int index)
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

        /* Get a List Representation of State History */
        public static List<SceneMetadata> GetFullHistory()
        {
            return list;
        }

    }
}

