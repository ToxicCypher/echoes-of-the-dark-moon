namespace TCG.Timeline
{
    using System.Collections.Generic;
    using UnityEngine;
    using UnityEngine.Animations;
    using UnityEngine.Playables;
    using UnityEngine.Timeline;

    public class CutsceneHandler : MonoBehaviour
    {
        [Header("General Configuration")]
        [Tooltip("The Timeline supplied to the director on trigger.")]
        [SerializeField] private TimelineAsset timeline;

        [Header("Pre-Cutscene Configuration")]
        [Tooltip("Flags whether or not to include the player in the directors bindings.")]
        [SerializeField] private bool packPlayer;
        [Tooltip("Flags whether or not to include the camera in the directors bindings.")]
        [SerializeField] private bool packCamera;

        [Header("Post-Cutscene Configuration")]
        [Tooltip("This is the GameObject, that must contain a Cutscene Handler component, that will be invoked when the cutscene driven by this instance completes.")]
        [SerializeField] private GameObject next = null;

        /* Private Members. */
        private CutsceneHandler nextCutsceneHandler = null;
        private Collider cutsceneTrigger = null;

        private void Start()
        {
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

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag(TagMap.player))
            {
                cutsceneTrigger.enabled = false;
                TriggerCutscene(packPlayer, packCamera);
            }
        }

        public void TriggerCutscene(bool packPlayer, bool packCamera)
        {
            PlayerPackage.TimelineManager.SetTimeline(timeline);
            PlayerPackage.TimelineManager.PackDynamicBindings(packPlayer, packCamera);
            PlayerPackage.TimelineManager.PlayCutscene();
        }

    }

}

