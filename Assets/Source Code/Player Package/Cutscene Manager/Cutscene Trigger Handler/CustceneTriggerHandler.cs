namespace TCG.Timeline
{
    using Amplifi;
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

        [Header("Scene Load Settings")]
        [Tooltip("[Is Scene Transition: true] The transform of the game object that should be used as a reference to spawn the player at a specified position and rotation when loading the scene.")]
        [SerializeField] public Transform spawnTransform;

        [Header("Scene Transition Identifiers")]
        [Tooltip("[Is Scene Transition: true] Loading zone identifier used to map this loading zone to another. Another scene will target this identifier if the player should spawn here. This can safely remain an empty string if not needed.")]
        [SerializeField] public string zoneIdentifier;
        [Tooltip("[Is Scene Transition: true] The target loading zone identifier. This identifier will be used to search the target scene. This can safely remain an empty string if not needed.")]
        [SerializeField] public string targetZoneIdentifier;

        [Header("Scene Transition FX")]
        [Tooltip("[Is Scene Transition: true] The curve controlling the scene transition animation.")]
        [SerializeField] private AnimationCurve fadeCurve;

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
            GlobalManager.CutsceneManager.QueueCutscene(gameObject.GetComponent<CutsceneTriggerHandler>());

            /* Turn down audio. */
            if (isSceneTransition)
            {
                AmplifiControlTower.Decommission(fadeCurve.length * 0.9f);
                /* Fade out scene. */
                StartCoroutine(UIScreenTransitions.Transition(gameObject, new Color(0, 0, 0, 0), Color.black, fadeCurve.length, () => {

                    /* Start Fade - Matching the Timeline duration. */
                    GlobalManager.WorldManager.SwitchScene(new WorldMetadata(targetWorld, targetScene, zoneIdentifier, targetZoneIdentifier));

                }, fadeCurve));
            }
        }
    }

}

