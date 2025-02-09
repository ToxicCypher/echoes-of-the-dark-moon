namespace TCG.UI
{
    using Amplifi;
    using System;
    using UnityEngine;

    public class UIStateManager : MonoBehaviour
    {
        /* delegates */
        public Action<float> onScreenBrightnessChanged;
        public Action<Vector2Int> onScreenResolutionChanged;
        public Action<float, bool> onMusicVolumeChanged;
        public Action<float, bool> onAmbienceVolumeChanged;
        public Action<float, bool> onSFXVolumeChanged;

        [Header("UI Audio")]
        [SerializeField] public AudioClip navigate;
        [SerializeField] public AudioClip select;
        [SerializeField] public AudioClip enter;
        [SerializeField] public AudioClip exit;
        [SerializeField] public AudioClip tick;
        [SerializeField] public AudioClip menuAudio;

        [Header("UI Audio Context")]
        [SerializeField] public AmplifiContext sfxContext;
        [SerializeField] public AmplifiContext musicContext;
        [SerializeField] public AmplifiContext ambienceContext;
        [SerializeField] public float menuAudioTransitionDuration;

        [Header("State Definitions")]
        [SerializeField] public HUDState HUD;
        [SerializeField] public PauseState Pause;
        [SerializeField] public SettingsState Settings;
        [SerializeField] public ControlMappingState ControlMapping;
        [SerializeField] public InventoryState Inventory;
        [SerializeField] public DeveloperPanelState DeveloperPanel;

        void Start()
        {
            StateTranslator.DetermineStartingState(State.HUD);
        }

        void Update()
        {
            StateLineage.GetCurrentState().UpdateState(this);
        }

        void LateUpdate()
        {
            StateLineage.GetCurrentState().LateUpdateState(this);
        }

        void FixedUpdate()
        {
            StateLineage.GetCurrentState().FixedUpdateState(this);
        }

        public void SwitchState(BaseState state)
        {
            /* Exiting Current State. */
            /* Is there a state to exit? */
            if (StateLineage.GetCurrentState() != null)
            {
                StateLineage.GetCurrentState().OnDisableState(this);
                StateLineage.GetCurrentState().ExitState(this);
            }

            /* Entering New State. */
            StateLineage.RecordState(state);
            StateLineage.GetCurrentState().EnterState(this);
            StateLineage.GetCurrentState().OnEnableState(this);
            StartCoroutine(StateLineage.GetCurrentState().SetSelectedElement(GlobalManager.InputManager.GetActiveControlScheme()));
        }

    }
}
