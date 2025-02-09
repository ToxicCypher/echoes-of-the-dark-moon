namespace TCG.Scenes
{
    using UnityEngine;
    using UnityEngine.SceneManagement;

    /* A Custom class containing information about a particular world and one of its particular scenes. */
    public class WorldMetadata
    {

        private World world { get; set; }
        private string scene { get; set; }
        private string zoneIdentifier { get; set; }
        private string targetZoneIdentifier { get; set; }
        private LoadSceneMode mode { get; set; }
        private Transform spawn { get; set; }

        public WorldMetadata(World world, string scene, string zoneIdentifier = "", string targetZoneIdentifier = null, LoadSceneMode mode = LoadSceneMode.Single, Transform spawn = null)
        {
            this.world = world;
            this.scene = scene;
            this.zoneIdentifier = zoneIdentifier;
            this.targetZoneIdentifier = targetZoneIdentifier;
            this.mode = mode;
            this.spawn = spawn;
        }

        /* World This Scene Should Push The Manager Into. */
        public World GetWorld()
        {
            return world;
        }

        /* Scene Name Associated. */
        public string GetScene()
        {
            return scene;
        }

        /* Loading Zone Identifier. (Unique ID for Loading Zone(s) that Travel To/From Same Location(s). [Think Freeway Exit 6A and 6B.]*/
        public string GetZoneIdentifier()
        {
            if (string.IsNullOrEmpty(zoneIdentifier))
            {
                /* null = Single Unique Entrance/Exit only. */
                return null;
            }
            return zoneIdentifier;
        }

        /* Loading Zone Identifier. (Unique ID for Loading Zone(s) that Travel To/From Same Location(s). [Think Freeway Exit 6A and 6B.]*/
        public string GetTargetZoneIdentifier()
        {
            if (string.IsNullOrEmpty(targetZoneIdentifier))
            {
                /* null = Single Unique Entrance/Exit only. */
                return null;
            }
            return targetZoneIdentifier;
        }

        /* Get Mode Used When Loading Scene. [Additive/Single] */
        public LoadSceneMode GetMode()
        {
            return mode;
        }

        /* Get Transform of Spawn Marker. */
        public Transform GetSpawnTransform()
        {
            if (spawn == null)
            {
                throw new System.Exception("The current scenes spawn point must be set, but has not been.");
            }
            return spawn;
        }

        /* Set Transform of Spawn Marker. */
        /* This should be set after the new scene is loaded, wit the value of the spawn point the player spawned at. */
        public void SetSpawnTransform(Transform transform)
        {
            spawn = transform;
        }

    }
}