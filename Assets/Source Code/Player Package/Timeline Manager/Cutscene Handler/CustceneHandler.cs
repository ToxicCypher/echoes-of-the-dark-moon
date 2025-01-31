namespace TCG.Timeline
{
    using UnityEngine;
    using UnityEngine.Playables;

    public class CutsceneHandler : MonoBehaviour
    {
        [Header("General Configuration")]
        [Tooltip("The Playable Director component on this cutscene handler.")]
        [SerializeField] private PlayableDirector director;

        [Header("Pre-Cutscene Configuration")]
        [Tooltip("Flags whether or not to pack the player in the directors bindings.")]
        [SerializeField] private bool packPlayer;

        [Header("Post-Cutscene Configuration")]
        [Tooltip("This is the GameObject, that must contain a Cutscene Handler component, that will be invoked when the cutscene driven by this instance completes.")]
        [SerializeField] private GameObject next = null;

        /* Private Members. */
        private CutsceneHandler nextCutsceneHandler = null;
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

            /* Check if sequential cutscene is available. */
            if (next != null)
            {
                if (next.TryGetComponent<CutsceneHandler>(out nextCutsceneHandler)) { }
            }

            /* Check if collider is available. */
            if (gameObject.TryGetComponent<Collider>(out cutsceneTrigger)) {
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
                cutsceneTrigger.enabled = false;
                TriggerCutscene(director, packPlayer);
            }
        }

        /* Trigger cutscene w/ code. */
        public void TriggerCutscene(PlayableDirector director, bool packPlayer)
        {
            PlayerPackage.TimelineManager.Subscribe(director);
            PlayerPackage.TimelineManager.PackDynamicBindings(director, packPlayer);
            PlayerPackage.TimelineManager.PlayCutscene(director);
        }

    }

}

