namespace TCG.UI
{

    using TCG.Input;
    using UnityEngine;
    using UnityEngine.EventSystems;
    using UnityEngine.UI;
    using VDM;
    using TMPro;
    using Amplifi;
    using System;
    using UnityEngine.InputSystem;
    using System.Collections;

    [Serializable]
    public class SettingsState : BaseState
    {
        [Header("General Configuration")]
        [Tooltip("The GameObject housing the UI.")]
        [SerializeField] private GameObject userInterface;

        [Header("Event System Parameters")]
        [Tooltip("The first selected game object supplied to the Event System under certain conditions.")]
        [SerializeField] private GameObject firstSelected;

        [Header("Interactable Components")]
        [SerializeField] private Slider musicVolumeSlider;
        [SerializeField] private Slider sfxVolumeSlider;
        [SerializeField] private Slider ambienceVolumeSlider;
        [SerializeField] private Slider screenBrightnessSlider;
        [SerializeField] private TMP_Dropdown resolutionDropdown;
        [SerializeField] private Button controlMappingButton;

        [Header("Settings Component Labels")]
        [SerializeField] private TextMeshProUGUI musicVolumeText;
        [SerializeField] private TextMeshProUGUI sfxVolumeText;
        [SerializeField] private TextMeshProUGUI ambienceVolumeText;
        [SerializeField] private TextMeshProUGUI screenBrightnessText;
        [SerializeField] private TextMeshProUGUI resolutionText;

        public override void EnterState(StateManagerCore core)
        {
            /* Set Time Scale. */
            TimeUtils.SetTimeScale(0);

            /* Enable the UI. */
            userInterface.SetActive(true);

            /* Subscribe to Input Callbacks. */
            PlayerPackage.InputManager.Subscribe(OnDash, InputType.Dash, started: true);

            /* Add Slider/Dropdown/Button Event Listeners */
            musicVolumeSlider.onValueChanged.AddListener(OnMusicVolumeChanged);
            sfxVolumeSlider.onValueChanged.AddListener(OnSFXVolumeChanged);
            ambienceVolumeSlider.onValueChanged.AddListener(OnAmbienceVolumeChanged);
            screenBrightnessSlider.onValueChanged.AddListener(OnScreenBrightnessChanged);
            resolutionDropdown.onValueChanged.AddListener(OnScreenResolutionChanged);
            controlMappingButton.onClick.AddListener(OnControlMapping);
        }

        public override void OnEnableState(StateManagerCore core)
        {
            /* Allow Event System Navigation. */
            EventSystem.current.sendNavigationEvents = true;

            /* Using Vault Data - Set Initial States of Settings Components/UI */
            musicVolumeSlider.value = Vault.Data().musicVolume;
            sfxVolumeSlider.value = Vault.Data().sfxVolume;
            ambienceVolumeSlider.value = Vault.Data().ambienceVolume;
            screenBrightnessSlider.value = Vault.Data().screenBrightness;
            resolutionDropdown.value = ResolutionUtils.GetResolutionIndexFromVector2Int(Vault.Data().resolution);
        }

        public override void UpdateState(StateManagerCore core)
        {

        }

        public override void LateUpdateState(StateManagerCore core)
        {

        }

        public override void FixedUpdateState(StateManagerCore core)
        {

        }

        public override void OnDisableState(StateManagerCore core)
        {
            /* Disable the UI. */
            userInterface.SetActive(false);

            /* Unsubscribe from Input Callbacks. */
            PlayerPackage.InputManager.Unsubscribe(OnDash, InputType.Dash);

            /* Remove Listeners from Slider/Dropdown/Button. */
            musicVolumeSlider.onValueChanged.RemoveAllListeners();
            sfxVolumeSlider.onValueChanged.RemoveAllListeners();
            ambienceVolumeSlider.onValueChanged.RemoveAllListeners();
            screenBrightnessSlider.onValueChanged.RemoveAllListeners();
            resolutionDropdown.onValueChanged.RemoveAllListeners();
            controlMappingButton.onClick.RemoveAllListeners();
        }

        public override void ExitState(StateManagerCore core)
        {
            /* Reset Event System. */
            EventSystem.current.SetSelectedGameObject(null);
        }

        public override void OnPointerEnter(PointerEventData data)
        {

        }

        public override void OnPointerExit(PointerEventData data)
        {

        }

        public override void OnPointerClick(PointerEventData data)
        {

        }

        public override void OnSelect(BaseEventData data)
        {

        }

        public override void OnSubmit(BaseEventData data)
        {

        }

        public override IEnumerator SetSelectedElement(ControlScheme scheme)
        {
            /* Wait for a frame to update EventSystem. */
            yield return new WaitForEndOfFrame();

            if (scheme == ControlScheme.Controller)
            {
                EventSystem.current.SetSelectedGameObject(firstSelected);
            }
            else if (scheme == ControlScheme.Keyboard)
            {
                EventSystem.current.SetSelectedGameObject(null);
            }
        }

        public void OnMusicVolumeChanged(float value)
        {
            PlayerPackage.UIManager.onMusicVolumeChanged?.Invoke(value, false);
        }

        public void OnSFXVolumeChanged(float value)
        {
            PlayerPackage.UIManager.onSFXVolumeChanged?.Invoke(value, false);
        }

        public void OnAmbienceVolumeChanged(float value)
        {
            PlayerPackage.UIManager.onAmbienceVolumeChanged?.Invoke(value, false);
        }

        public void OnScreenBrightnessChanged(float value)
        {
            PlayerPackage.UIManager.onScreenBrightnessChanged?.Invoke(value);
        }

        public void OnScreenResolutionChanged(int index)
        {
            PlayerPackage.UIManager.onScreenResolutionChanged?.Invoke(ResolutionUtils.GetResolutionFromIndex(index));
        }

        public void OnControlMapping()
        {
            AmplifiEngine.Core.InvokeSoundEffect(PlayerPackage.UIManager.enter, PlayerPackage.UIManager.sfxContext);
            PlayerPackage.UIManager.SwitchState(PlayerPackage.UIManager.ControlMapping);
        }

        private void OnDash(InputAction.CallbackContext context)
        {
            AmplifiEngine.Core.InvokeSoundEffect(PlayerPackage.UIManager.exit, PlayerPackage.UIManager.sfxContext);
            PlayerPackage.UIManager.SwitchState(PlayerPackage.UIManager.Pause);
        }
    }

}