namespace TCG.Scenes
{

    using UnityEngine;
    using UnityEngine.SceneManagement;
    using Timeline;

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
            CutsceneTriggerHandler handler = SceneSearchUtils.FindTargetLoadingZone();

            /* Update the current World Metadata with the discovered spawn point so if we ever need to respawn, we know where to do so. */
            WorldLineage.GetCurrentState().SetSpawnTransform(handler.spawnTransform);

            /* Position the player at the discovered spawn location in the new scene. */
            GlobalManager.Player.WarpPlayer(handler.spawnTransform.position, handler.spawnTransform.rotation);

            // Position player accordingly. Probably want a WarpPlayer function in PlayerStateManager for these kinds of things.

            // MIGHT HAVE ISSUES WITH SEARCHING THE CORRECT ACTIVE SCENE. THIS NEEDS
            // TO BE AS ROBUST AND RELIABLE AS POSSIBLE.

            // ALSO NEED TO ADD A 

            /* Transition in. */
            /* This should eventually be driven by a TransitionType parameter in WorldMetadata but for now keep it a simple fade. */
            StartCoroutine(UIScreenTransitions.Transition(gameObject, Color.black, new Color(0, 0, 0, 0), 1.0f, () => { }));
        }

    }
}
