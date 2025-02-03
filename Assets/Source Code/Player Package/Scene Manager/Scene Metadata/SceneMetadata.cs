namespace TCG.Scenes
{

    /* A Custom class containing information about a particular scene. */

    public class SceneMetadata
    {

        private string scene { get; set; }
        private World world { get; set; }

        public SceneMetadata(string scene, World world)
        {
            this.scene = scene;
            this.world = world;
        }

        /* Scene Name Associated. */
        public string GetScene()
        {
            return scene;
        }

        /* World This Scene Should Push The Manager Into. */
        public World GetWorld()
        {
            return world;
        }
    }

}