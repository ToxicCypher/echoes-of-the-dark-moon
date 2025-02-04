namespace TCG.Scenes
{

    /* A Custom class containing information about a particular world and one of its particular scenes. */
    public class WorldMetadata
    {

        private World world { get; set; }
        private string scene { get; set; }

        public WorldMetadata(World world, string scene)
        {
            this.world = world;
            this.scene = scene;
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
    }

}