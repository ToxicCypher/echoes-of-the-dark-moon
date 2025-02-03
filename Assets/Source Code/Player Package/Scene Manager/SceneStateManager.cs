namespace TCG.Scenes
{

    using UnityEngine;
    using UnityEngine.Playables;
    using UnityEngine.Timeline;
    using System.Linq;
    using UnityEngine.SceneManagement;

    /*
     
    REVIEW THIS -->
     
    State Manager Explained:
        
        Access Scene Information using the SceneLineage class. Scene lineage is updated only when SwitchState is called.
        
        Depending on SceneMetadata passed to SwitchState, this manager will change its state based on the BaseState state parameter supplied
        within the attached SceneMetadata.

        BaseState classes are used simply to perform actions based on the entry and exit of a scene of a particular type.
        Update functions are not intended to operate within these states.

    */

    public class SceneStateManager : MonoBehaviour
    {
        [Header("World Definitions")]
        [SerializeField] public HubworldState Hubworld;
        [SerializeField] public NeonMetropolisState NeonMetropolis;

        void Start()
        {
            /* Start off in a no-world-state. */
        }

        public void SwitchScene(SceneMetadata metadata)
        {
            /* TEMPORARILY HERE. */
            SceneManager.LoadScene(name);
            // This is where  I would call the scene transition effects.
            // Should probably wrap the enter/exit content in a callback after the fade out.
            /* TEMPORARILY HERE. */

            /* Is the world the same? */
            if (WorldLineage.GetCurrentState().GetWorld() == metadata.GetWorld())
            {
                return;
            }

            /* Exiting Current World. */
            /* Is there a World to exit? */
            if (WorldLineage.GetCurrentState() != null)
            {
                WorldTranslator.ToBaseWorld(WorldLineage.GetCurrentState().GetWorld()).ExitWorld(this);
            }

            /* Entering New World. */
            WorldLineage.RecordState(metadata);
            WorldTranslator.ToBaseWorld(WorldLineage.GetCurrentState().GetWorld()).EnterWorld(this);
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
