namespace TCG.Timeline
{
    using UnityEngine;
    using UnityEngine.Playables;

    /*
     This monobehaviour operates in a similar fashion to the LoadingZoneTriggerHandler. Thek key differences
     here are that this monobehaviour is purely meant for cutscenes without a Scene Transition.
     */

    public class CutsceneHandler : MonoBehaviour
    {
        [Header("General Configuration")]
        [Tooltip("The Playable Director component on this cutscene handler.")]
        [SerializeField] public PlayableDirector director;

        [Header("Player Configuration")]
        [Tooltip("Flags whether or not to pack the player in the directors bindings.")]
        [SerializeField] public bool packPlayer;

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
                TriggerCutscene();
            }
        }

        /* Trigger cutscene w/ code. */
        public void TriggerCutscene()
        {
            cutsceneTrigger.enabled = false;
            PlayerPackage.CutsceneManager.QueueCutscene(gameObject.GetComponent<CutsceneHandler>());
        }

    }

}

