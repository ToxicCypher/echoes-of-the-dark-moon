namespace TCG.Scenes
{

    using System;
    using System.Collections.Generic;
    using System.Linq;

    public static class WorldLineage
    {
        public static Queue<WorldMetadata> history = new Queue<WorldMetadata> { };
        public static List<WorldMetadata> list = new List<WorldMetadata>();
        public static int maximum = 5;

        /* Queue the Current Scene Metadata */
        public static void RecordState(WorldMetadata metadata)
        {
            if (history.Count >= maximum)
            {
                history.Dequeue();
            }
            history.Enqueue(metadata);
            list = new List<WorldMetadata>(history.Reverse());
        }

        /* Get Current Scene Metadata. */
        public static WorldMetadata GetCurrentState()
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

        /* Get Scene Metadata History by Index */
        public static WorldMetadata GetHistoricalIndex(int index)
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

        /* Get a List Representation of Scene Metadata History */
        public static List<WorldMetadata> GetFullHistory()
        {
            return list;
        }

    }
}

