namespace TCG.UI
{

    using TCG.Input;
    using TCG.Game;
    using TCG.Temporal;
    using Amplifi;
    using VDM;
    using TMPro;
    using System;
    using System.Collections;
    using UnityEngine;
    using UnityEngine.EventSystems;
    using UnityEngine.InputSystem;

    [Serializable]
    public class HUDState : BaseState
    {

        [Header("General Configuration")]
        [Tooltip("The GameObject housing the UI.")]
        [SerializeField] private GameObject userInterface;

        [Header("Event System Parameters")]
        [Tooltip("The first selected game object supplied to the Event System under certain conditions.")]
        [HideInInspector] private GameObject firstSelected = null;

        [Header("HUD Components")]
        [SerializeField] private TextMeshProUGUI timeOfDayText;
        [SerializeField] private TextMeshProUGUI standardTimeText;

        public override void EnterState(UIStateManager core)
        {
            /* Set Game State */
            PlayerPackage.GameManager.SwitchState(PlayerPackage.GameManager.Default);

            /* Set Time Scale. */
            TimeUtils.SetTimeScale(1);

            /* Enable the UI. */
            userInterface.SetActive(true);

            /* Subscribe to Input Callbacks. */
            PlayerPackage.InputManager.Subscribe(OnStart, InputType.Start, started: true);
            PlayerPackage.InputManager.Subscribe(OnSelect, InputType.Select, started: true);
            PlayerPackage.InputManager.Subscribe(OnDebug, InputType.Debug, started: true);

            /* Subscribe to Delegates. */
            PlayerPackage.TemporalManager.ClockManager.onTimeOfDayBroadcast += DrawTimeOfDay;
            PlayerPackage.TemporalManager.ClockManager.onStandardTimeBroadcast += DrawStandardTimeAndDays;
        }

        public override void OnEnableState(UIStateManager core)
        {
            /* Do Not Allow Event System Navigation. */
            EventSystem.current.sendNavigationEvents = false;
        }

        public override void UpdateState(UIStateManager core)
        {

        }

        public override void LateUpdateState(UIStateManager core)
        {

        }

        public override void FixedUpdateState(UIStateManager core)
        {

        }

        public override void OnDisableState(UIStateManager core)
        {
            /* Disable the UI. */
            userInterface.SetActive(false);

            /* Unsubscribe from Input Callbacks. */
            PlayerPackage.InputManager.Unsubscribe(OnStart, InputType.Start);
            PlayerPackage.InputManager.Unsubscribe(OnSelect, InputType.Select);
            PlayerPackage.InputManager.Unsubscribe(OnDebug, InputType.Debug);

            /* Unsubscribe from Delegates. */
            PlayerPackage.TemporalManager.ClockManager.onTimeOfDayBroadcast -= DrawTimeOfDay;
            PlayerPackage.TemporalManager.ClockManager.onStandardTimeBroadcast -= DrawStandardTimeAndDays;
        }

        public override void ExitState(UIStateManager core)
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

        private void DrawTimeOfDay(TimeOfDay timeOfDay)
        {
            timeOfDayText.text = timeOfDay.ToString();
        }

        private void DrawStandardTimeAndDays(string time)
        {
            standardTimeText.text = $"Day {Vault.Data().inGameDays} {time}";
        }

        private void OnStart(InputAction.CallbackContext context)
        {
            if (PlayerPackage.GameManager.GetGameState() == Game.State.Cutscene) { return; }
            AmplifiEngine.Core.InvokeSoundEffect(PlayerPackage.UIManager.enter, PlayerPackage.UIManager.sfxContext);
            PlayerPackage.UIManager.SwitchState(PlayerPackage.UIManager.Inventory);
        }

        private void OnSelect(InputAction.CallbackContext context)
        {
            AmplifiEngine.Core.InvokeSoundEffect(PlayerPackage.UIManager.enter, PlayerPackage.UIManager.sfxContext);
            AmplifiEngine.Core.baseTrack = AmplifiEngine.Core.UpdateMusic(PlayerPackage.UIManager.menuAudio, PlayerPackage.UIManager.menuAudioTransitionDuration, false, PlayerPackage.UIManager.musicContext);
            AmplifiEngine.Core.BlendSnapshot(PlayerPackage.AudioManager.GetMixer(), PlayerPackage.AudioManager.GetMenuingMixerSnapshot(), PlayerPackage.UIManager.menuAudioTransitionDuration);
            PlayerPackage.UIManager.SwitchState(PlayerPackage.UIManager.Pause);
        }

        private void OnDebug(InputAction.CallbackContext context)
        {
            AmplifiEngine.Core.InvokeSoundEffect(PlayerPackage.UIManager.enter, PlayerPackage.UIManager.sfxContext);
            PlayerPackage.UIManager.SwitchState(PlayerPackage.UIManager.DeveloperPanel);
        }
    }

}