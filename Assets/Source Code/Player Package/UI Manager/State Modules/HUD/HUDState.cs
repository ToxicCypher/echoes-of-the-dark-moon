namespace TCG.UI
{

    using TCG.Input;
    using Amplifi;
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

        public override void EnterState(UIStateManager core)
        {
            /* Set Game State */
            GlobalManager.GameManager.SwitchState(GlobalManager.GameManager.Default);

            /* Set Time Scale. */
            TimeUtils.SetTimeScale(1);

            /* Enable the UI. */
            userInterface.SetActive(true);

            /* Subscribe to Input Callbacks. */
            GlobalManager.InputManager.Subscribe(OnStart, InputType.Start, started: true);
            GlobalManager.InputManager.Subscribe(OnSelect, InputType.Select, started: true);
            GlobalManager.InputManager.Subscribe(OnDebug, InputType.Debug, started: true);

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
            GlobalManager.InputManager.Unsubscribe(OnStart, InputType.Start);
            GlobalManager.InputManager.Unsubscribe(OnSelect, InputType.Select);
            GlobalManager.InputManager.Unsubscribe(OnDebug, InputType.Debug);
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

        private void OnStart(InputAction.CallbackContext context)
        {
            if (GlobalManager.GameManager.GetGameState() == Game.State.Cutscene) { return; }
            AmplifiEngine.Core.InvokeSoundEffect(GlobalManager.UIManager.enter, GlobalManager.UIManager.sfxContext);
            GlobalManager.UIManager.SwitchState(GlobalManager.UIManager.Inventory);
        }

        private void OnSelect(InputAction.CallbackContext context)
        {
            AmplifiEngine.Core.InvokeSoundEffect(GlobalManager.UIManager.enter, GlobalManager.UIManager.sfxContext);
            AmplifiEngine.Core.baseTrack = AmplifiEngine.Core.UpdateMusic(GlobalManager.UIManager.menuAudio, GlobalManager.UIManager.menuAudioTransitionDuration, false, GlobalManager.UIManager.musicContext);
            AmplifiEngine.Core.BlendSnapshot(GlobalManager.AudioManager.GetMixer(), GlobalManager.AudioManager.GetMenuingMixerSnapshot(), GlobalManager.UIManager.menuAudioTransitionDuration);
            GlobalManager.UIManager.SwitchState(GlobalManager.UIManager.Pause);
        }

        private void OnDebug(InputAction.CallbackContext context)
        {
            AmplifiEngine.Core.InvokeSoundEffect(GlobalManager.UIManager.enter, GlobalManager.UIManager.sfxContext);
            GlobalManager.UIManager.SwitchState(GlobalManager.UIManager.DeveloperPanel);
        }
    }

}