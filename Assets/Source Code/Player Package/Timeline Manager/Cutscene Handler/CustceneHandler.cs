namespace TCG.Timeline
{
    using UnityEngine;

    public class CutsceneHandler : MonoBehaviour
    {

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

        private void Update()
        {

        }

        private void OnTriggerEnter(Collider other)
        {
            if (next != null)
            {
                if (other.CompareTag(TagMap.player))
                {
                    cutsceneTrigger.enabled = false;
                    TriggerCutscene();
                }
            }
        }

        public void TriggerCutscene()
        {
            /* Invoke this cutscene. PlayerPackage.TimelimeManager.Play(), etc. */
        }

    }

}

/* Should each of these scripts require a director? Would make the cutscene shit way easier to handle. */