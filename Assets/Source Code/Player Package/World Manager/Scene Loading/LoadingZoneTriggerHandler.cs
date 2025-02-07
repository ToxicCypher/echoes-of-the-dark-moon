namespace TCG.Scenes
{
    using TCG.Timeline;
    using UnityEngine;
    using UnityEngine.Playables;

    [RequireComponent(typeof(CutsceneHandler))]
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

        [Header("Scene Transition Effect Settings")]
        [Tooltip("If true, the screen fade out will take as long as (timeline.duration * 0.9f) from the director attached to the required Cutscene Handler component.")]
        [SerializeField] private bool useTimelineDuration;
        [Tooltip("The duration of a scene transition fade. Only used if Use Timeline Duration is false.")]
        [SerializeField] private float fadeDuration;

        [Header("Related Components")]
        [Tooltip("The Cutscene Handler object required by the LoadingZoneTriggerHandler.")]
        [SerializeField] private CutsceneHandler handler;

        /* Private Members. */
        private Collider loadingZoneTrigger = null;

        private void Start()
        {
            /* Check if CutsceneHandler is available. */
            if (handler == null)
            {
                if (!gameObject.TryGetComponent<CutsceneHandler>(out handler))
                {
                    throw new System.Exception("The handler parameter must not be null.");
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
            /* Disable trigger. */
            loadingZoneTrigger.enabled = false;

            /* Queue Transition Cutscene. */
            PlayerPackage.CutsceneManager.QueueCutscene(gameObject.GetComponent<CutsceneHandler>());

            /* Fade out scene. */
            StartCoroutine(UIScreenTransitions.Transition(gameObject, new Color(0, 0, 0, 0), Color.black, useTimelineDuration ? (float)handler.director.duration * 0.9f : fadeDuration, () => {
                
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