namespace TCG.Scenes
{

    using UnityEngine;
    using UnityEngine.Playables;
    using UnityEngine.Timeline;
    using System.Linq;
    using UnityEngine.SceneManagement;

    public class WorldStateManager : MonoBehaviour
    {
        [Header("World Definitions")]
        [SerializeField] public HubworldState Hubworld;
        [SerializeField] public NeonMetropolisState NeonMetropolis;

        void Start()
        {
            WorldTranslator.DetermineStartingState(World.Hubworld);
        }

        public void SwitchScene(WorldMetadata metadata)
        {
            /* Is there a World to exit? */
            if (WorldLineage.GetCurrentState() != null)
            {

                /* Is the world is not the same? */
                if (WorldLineage.GetCurrentState().GetWorld() != metadata.GetWorld())
                {
                    /* If so Exit it. */
                    WorldTranslator.ToBaseWorld(WorldLineage.GetCurrentState().GetWorld()).ExitWorld(this);
                }

            }

            /* Record new State in World Lineage. */
            WorldLineage.RecordState(metadata);

            /* Entering New World. */
            WorldTranslator.ToBaseWorld(WorldLineage.GetCurrentState().GetWorld()).EnterWorld(this);

            /* Temporarily Subscribe to SceneLoaded Event. */
            SceneManager.sceneLoaded += SceneLoaded;

            /* Switch to Scene. */
            SceneManager.LoadScene(WorldLineage.GetCurrentState().GetScene(), WorldLineage.GetCurrentState().GetMode());
        }

        private void SceneLoaded(Scene scene, LoadSceneMode mode)
        {
            /* Catches SceneManager.sceneLoaded Events. */

            /* Unsubscribe from SceneLoaded Event. */
            SceneManager.sceneLoaded -= SceneLoaded;

            /* Set Active Scene - Assuming LoadScene Does not Already do this. */
            SceneManager.SetActiveScene(scene);

            /* Find Spawn Point in new Scene. */
            GameObject obj = SceneSearchUtils.FindTargetLoadingZone();



            // Position player accordingly. Probably want a WarpPlayer function in PlayerStateManager for these kinds of things.

            // MIGHT HAVE ISSUES WITH SEARCHING THE CORRECT ACTIVE SCENE. THIS NEEDS
            // TO BE AS ROBUST AND RELIABLE AS POSSIBLE.

            // ALSO NEED TO ADD A 

            // FADE IN HERE.
        }

    }
}
