namespace TCG.UI
{

    using TCG.Input;
    using TCG.Game;
    using Amplifi;
    using System;
    using System.Collections;
    using UnityEditor;
    using UnityEngine;
    using UnityEngine.EventSystems;
    using UnityEngine.InputSystem;
    using UnityEngine.UI;

    [Serializable]
    public class PauseState : BaseState
    {

        [Header("General Configuration")]
        [Tooltip("The GameObject housing the UI.")]
        [SerializeField] private GameObject userInterface;

        [Header("Event System Parameters")]
        [Tooltip("The first selected game object supplied to the Event System under certain conditions.")]
        [SerializeField] private GameObject firstSelected;

        [Header("Pause Menu Behaviour")]
        [Tooltip("Duration it takes for the game to fade to black when exiting via the Pause Menu.")]
        [SerializeField] public float exitGameTransitionDuration;

        [Header("Interactable Components")]
        [SerializeField] private Button continueButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button exitGameButton;

        public override void EnterState(UIStateManager core)
        {
            if (StateLineage.GetPreviousState() == core.HUD)
            {
                /* Set Game State */
                GlobalManager.GameManager.SwitchState(GlobalManager.GameManager.Paused);

                /* Set Time Scale. */
                TimeUtils.SetTimeScale(0);
            }

            /* Enable the UI. */
            userInterface.SetActive(true);

            /* Subscribe to Input Callbacks. */
            GlobalManager.InputManager.Subscribe(OnSelect, InputType.Select, started: true);
            GlobalManager.InputManager.Subscribe(OnDash, InputType.Dash, started: true);

            /* Add Button Event Listeners */
            continueButton.onClick.AddListener(OnContinue);
            settingsButton.onClick.AddListener(OnSettings);
            exitGameButton.onClick.AddListener(OnExitGame);
        }

        public override void OnEnableState(UIStateManager core)
        {
            /* Allow Event System Navigation. */
            EventSystem.current.sendNavigationEvents = true;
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
            if (GlobalManager.GameManager.GetGameState() == Game.State.Exiting) { return; }

            /* Disable the UI. */
            userInterface.SetActive(false);

            /* Unsubscribe from Input Callbacks. */
            GlobalManager.InputManager.Unsubscribe(OnSelect, InputType.Select);
            GlobalManager.InputManager.Unsubscribe(OnDash, InputType.Dash);

            /* Remove Listeners from Buttons. */
            continueButton.onClick.RemoveAllListeners();
            settingsButton.onClick.RemoveAllListeners();
            exitGameButton.onClick.RemoveAllListeners();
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

        public void OnContinue()
        {
            if (GlobalManager.GameManager.GetGameState() == Game.State.Exiting) { return; }

            AmplifiEngine.Core.InvokeSoundEffect(GlobalManager.UIManager.exit, GlobalManager.UIManager.sfxContext);
            AmplifiEngine.Core.UpdateMusic(AmplifiEngine.Core.baseTrack, GlobalManager.UIManager.menuAudioTransitionDuration);
            AmplifiEngine.Core.BlendSnapshot(GlobalManager.AudioManager.GetMixer(), GlobalManager.AudioManager.GetInGameMixerSnapshot(), GlobalManager.UIManager.menuAudioTransitionDuration);
            GlobalManager.UIManager.SwitchState(GlobalManager.UIManager.HUD);
        }

        public void OnSettings()
        {
            if (GlobalManager.GameManager.GetGameState() == Game.State.Exiting) { return; }

            AmplifiEngine.Core.InvokeSoundEffect(GlobalManager.UIManager.select, GlobalManager.UIManager.sfxContext);
            GlobalManager.UIManager.SwitchState(GlobalManager.UIManager.Settings);
        }

        /* Eventually send the game state back to the main menu. */
        public void OnExitGame()
        {
            if (GlobalManager.GameManager.GetGameState() == Game.State.Exiting) { return; }
            EventSystem.current.sendNavigationEvents = false;
            GlobalManager.GameManager.SwitchState(GlobalManager.GameManager.Exiting);
            AmplifiEngine.Core.InvokeSoundEffect(GlobalManager.UIManager.exit, GlobalManager.UIManager.sfxContext);
            AmplifiControlTower.Decommission(exitGameTransitionDuration);
            GlobalManager.UIManager.StartCoroutine(SceneTransitions.SimpleFade(userInterface, new Color(0, 0, 0, 0), Color.black, exitGameTransitionDuration, () =>
            {
                if (Application.isEditor)
                {
#if UNITY_EDITOR

                    EditorApplication.isPlaying = false;
#endif
                }
                else
                {
                    Application.Quit();
                }
            }
            ));
        }

        private void OnSelect(InputAction.CallbackContext context)
        {
            if (GlobalManager.GameManager.GetGameState() == Game.State.Exiting) { return; }
            AmplifiEngine.Core.InvokeSoundEffect(GlobalManager.UIManager.exit, GlobalManager.UIManager.sfxContext);
            AmplifiEngine.Core.UpdateMusic(AmplifiEngine.Core.baseTrack, GlobalManager.UIManager.menuAudioTransitionDuration);
            AmplifiEngine.Core.BlendSnapshot(GlobalManager.AudioManager.GetMixer(), GlobalManager.AudioManager.GetInGameMixerSnapshot(), GlobalManager.UIManager.menuAudioTransitionDuration);
            GlobalManager.UIManager.SwitchState(GlobalManager.UIManager.HUD);
        }

        private void OnDash(InputAction.CallbackContext context)
        {
            if (GlobalManager.GameManager.GetGameState() == Game.State.Exiting) { return; }
            AmplifiEngine.Core.InvokeSoundEffect(GlobalManager.UIManager.exit, GlobalManager.UIManager.sfxContext);
            AmplifiEngine.Core.UpdateMusic(AmplifiEngine.Core.baseTrack, GlobalManager.UIManager.menuAudioTransitionDuration);
            AmplifiEngine.Core.BlendSnapshot(GlobalManager.AudioManager.GetMixer(), GlobalManager.AudioManager.GetInGameMixerSnapshot(), GlobalManager.UIManager.menuAudioTransitionDuration);
            GlobalManager.UIManager.SwitchState(GlobalManager.UIManager.HUD);
        }
    } 
}