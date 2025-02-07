namespace TCG.Timeline
{
    using TCG.Scenes;
    using UnityEngine;
    using UnityEngine.Playables;

    /*
     This monobehaviour operates in a similar fashion to the LoadingZoneTriggerHandler. Thek key differences
     here are that this monobehaviour is purely meant for cutscenes without a Scene Transition.
     */

    public class CutsceneTriggerHandler : MonoBehaviour
    {
        [Header("Cutscene Configuration")]
        [Tooltip("The Playable Director component on this cutscene handler.")]
        [SerializeField] public PlayableDirector director;
        [Tooltip("Flags whether or not to pack the player in the directors bindings.")]
        [SerializeField] public bool packPlayer;
        [Tooltip("Flags whether or not this component should trigger a cutscene change.")]
        [SerializeField] public bool isSceneTransition;

        /* Loading Zone Parameters. */
        [Header("Scene Transition Settings")]
        [Tooltip("[Is Scene Transition: true] The world that this scene belongs to.")]
        [SerializeField] public World targetWorld;
        [Tooltip("[Is Scene Transition: true] The scene this loading zone will load.")]
        [SerializeField] public string targetScene;

        [Header("Scene Transition Identifiers")]
        [Tooltip("[Is Scene Transition: true] Loading zone identifier used to map this loading zone to another. Another scene will target this identifier if the player should spawn here. This can safely remain an empty string if not needed.")]
        [SerializeField] public string zoneIdentifier;
        [Tooltip("[Is Scene Transition: true] The target loading zone identifier. This identifier will be used to search the target scene. This can safely remain an empty string if not needed.")]
        [SerializeField] public string targetZoneIdentifier;

        [Header("Scene Transition FX")]
        [Tooltip("[Is Scene Transition: true] If true, the screen fade out will take as long as (timeline.duration * 0.9f) from the director attached to the required Cutscene Handler component.")]
        [SerializeField] private bool useTimelineDuration;
        [Tooltip("[Is Scene Transition: true] The duration of a scene transition fade. Only used if Use Timeline Duration is false.")]
        [SerializeField] private float fadeDuration;
        [Tooltip("[Is Scene Transition: true] The curve controlling the scene transition animation.")]
        [SerializeField] private AnimationCurve curve;

        /* Private Members. */
        private Collider cutsceneTrigger = null;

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
            if (gameObject.TryGetComponent<Collider>(out cutsceneTrigger)) 
            {
                if (!cutsceneTrigger.isTrigger)
                {
                    throw new System.Exception("The collider on this Cutscene Handler must be a trigger.");
                }
            }
        }

        /* Trigger cutscene w/ collision. */
        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag(TagMap.player))
            {
                TriggerCutscene();
            }
        }

        /* Trigger cutscene w/ code. */
        public void TriggerCutscene()
        {
            /* Disable trigger. */
            cutsceneTrigger.enabled = false;

            /* Queue Transition Cutscene. */
            PlayerPackage.CutsceneManager.QueueCutscene(gameObject.GetComponent<CutsceneTriggerHandler>());

            /* Fade out scene. */
            StartCoroutine(UIScreenTransitions.Transition(gameObject, new Color(0, 0, 0, 0), Color.black, useTimelineDuration ? (float)director.duration * 0.9f : fadeDuration, () => {

                /* Start Fade - Matching the Timeline duration. */
                PlayerPackage.WorldManager.SwitchScene(new WorldMetadata(targetWorld, targetScene, zoneIdentifier, targetZoneIdentifier));

            }));
        }

    }

}

