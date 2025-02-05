namespace TCG.Scenes
{
    using TCG.Timeline;
    using Unity.VisualScripting;
    using UnityEngine;
    using UnityEngine.Playables;

    public class LoadingZoneTriggerHandler : MonoBehaviour
    {

        [Header("Loading Zone Scene Settings")]
        [Tooltip("The world that this scene belongs to.")]
        [SerializeField] private World targetWorld;
        [Tooltip("The scene this loading zone will load.")]
        [SerializeField] private string targetScene;

        [Header("Loading Zone Identifiers")]
        [Tooltip("Loading zone identifier used to map this loading zone to another. Another scene will target this identifier if the player should spawn here. This can safely remain an empty string if not needed.")]
        [SerializeField] private string zoneIdentifier;
        [Tooltip("The target loading zone identifier. This identifier will be used to search the target scene. This can safely remain an empty string if not needed.")]
        [SerializeField] private string targetZoneIdentifier;

        [Header("Components")]
        [Tooltip("If true, the screen fade out will take as long as the timeline.")]
        [SerializeField] private bool useTimelineDuration;
        [Tooltip("The duration of a scene transition fade. Only used if Use Timeline Duration is false.")]
        [SerializeField] private float fadeDuration;

        [Header("Components")]
        [Tooltip("The Playable Director component on this cutscene handler.")]
        [SerializeField] private PlayableDirector director;

        [Header("Player Configuration")]
        [Tooltip("Flags whether or not to pack the player in the directors bindings.")]
        [SerializeField] private bool packPlayer;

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
                PlayerPackage.WorldManager.PackDynamicBindings(director);
            }

            /* Play the cutscene. */
            director.Play();

            /* Fade out scene. */
            StartCoroutine(UIScreenTransitions.Transition(gameObject, new Color(0, 0, 0, 0), Color.black, useTimelineDuration ? (float)director.duration * 0.9f : fadeDuration, () => {
                
                /* Start Fade - Matching the Timeline duration. */
                PlayerPackage.WorldManager.SwitchScene(new WorldMetadata(targetWorld, targetScene, zoneIdentifier, targetZoneIdentifier));
            
            }));

        }

        public string GetTargetScene()
        {
            return targetScene;
        }

        public string GetTargetZoneIdentifier()
        {
            return targetZoneIdentifier;
        }

    }
}