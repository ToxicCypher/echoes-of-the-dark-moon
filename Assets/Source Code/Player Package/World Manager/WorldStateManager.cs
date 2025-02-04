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
            // ADD DETERMINESTARTING STATE LOGIC.
            // ALSO NEED TO REVIEW OTHER STATE MACHINES AND REMOVE HOW I MANUALLY SET currentState parameter which is useless
            // Can just use StateLineage.GetCurrentState().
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

            // FADE IN HERE.
        }

        public void PackDynamicBindings(PlayableDirector director)
        {
            TrackAsset track = GetTrackInGroup(director, "Player Group", "Player Animator");
            director.SetGenericBinding(track, PlayerPackage.Player.GetComponent<Animator>());
        }

        private TrackAsset GetTrackInGroup(PlayableDirector director, string group, string track)
        {
            TimelineAsset timeline = director.playableAsset as TimelineAsset;
            GroupTrack groupTrack = timeline.GetRootTracks().OfType<GroupTrack>().FirstOrDefault(g => g.name == group);
            TrackAsset asset = groupTrack.GetChildTracks().FirstOrDefault(t => t.name == track);
            return asset;
        }

    }
}
