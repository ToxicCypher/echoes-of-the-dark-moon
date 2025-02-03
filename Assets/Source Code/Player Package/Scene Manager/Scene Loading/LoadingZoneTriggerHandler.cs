namespace TCG.Scenes
{
    using TCG.Timeline;
    using UnityEngine;
    using UnityEngine.Playables;

    public class LoadingZoneTriggerHandler : MonoBehaviour
    {

        [Header("Loading Zone Settings")]
        [Tooltip("The scene this loading zone will load.")]
        [SerializeField] private string scene;
        [Tooltip("The world that this scene belongs to.")]
        [SerializeField] private World world;

        [Header("General Configuration")]
        [Tooltip("The Playable Director component on this cutscene handler.")]
        [SerializeField] public PlayableDirector director;

        [Header("Player Configuration")]
        [Tooltip("Flags whether or not to pack the player in the directors bindings.")]
        [SerializeField] public bool packPlayer;

        /* Private Members. */
        private Collider loadingZoneTrigger = null;

        private void Start()
        {

            /* Check if director is available. */
            if (director == null)
            {
                if (!gameObject.TryGetComponent<PlayableDirector>(out director))
                {
                    throw new System.Exception("The director object must not be null.");
                }
            }

            /* Check if collider is available. */
            if (gameObject.TryGetComponent<Collider>(out loadingZoneTrigger))
            {
                if (!loadingZoneTrigger.isTrigger)
                {
                    throw new System.Exception("The collider on this Loading Zone Trigger Handler must be a trigger.");
                }
            }
        }

        /* Trigger cutscene w/ collision. */
        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag(TagMap.player))
            {
                TriggerLoadingZone();
            }
        }

        /* Trigger cutscene w/ code. */
        public void TriggerLoadingZone()
        {
            loadingZoneTrigger.enabled = false;

            /* This is where things should relying on a callback so a scene can transition smoothly. */
            if (packPlayer)
            {
                PlayerPackage.ScenesManager.PackDynamicBindings(director);
            }

            PlayerPackage.ScenesManager.SwitchScene(new SceneMetadata(scene, world));
        }

        /* Return the cutscene that is specified for this loading zone. */
        public string GetTargetScene()
        {
            return scene;
        }
    } 
}