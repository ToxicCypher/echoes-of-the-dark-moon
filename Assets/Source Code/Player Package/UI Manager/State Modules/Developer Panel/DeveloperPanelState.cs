namespace TCG.UI
{

    using TCG.Input;
    using Amplifi;
    using System;
    using System.Collections;
    using UnityEngine;
    using UnityEngine.InputSystem;
    using UnityEngine.EventSystems;
    using System.Collections.Generic;
    using TMPro;
    using TCG.Player;
    using Unity.VisualScripting;

    [Serializable]
    public class DeveloperPanelState : BaseState
    {

        [Header("General Configuration")]
        [Tooltip("The GameObject housing the UI.")]
        [SerializeField] private GameObject userInterface;

        [Header("Event System Parameters")]
        [Tooltip("The first selected game object supplied to the Event System under certain conditions.")]
        [SerializeField] private GameObject firstSelected;

        [Header("Panel UI Components")]
        [SerializeField] private TextMeshProUGUI stateHistory;
        [SerializeField] private TextMeshProUGUI gameState;
        [SerializeField] private TextMeshProUGUI moveInputAverage;
        [SerializeField] private TextMeshProUGUI controlScheme;

        [Header("Logging Components")]
        [SerializeField] private TextMeshProUGUI logContent;
        [SerializeField] private int persistedLogCount;
        private Queue<string> logs;

        [Header("Marker Colors")]
        [SerializeField] private Color fresh;
        [SerializeField] private Color stale;

        public override void EnterState(StateManagerCore core)
        {
            /* Set Time Scale. */
            TimeUtils.SetTimeScale(1);

            /* Enable the UI. */
            userInterface.SetActive(true);

            /* Subscribe to Input Callbacks. */
            PlayerPackage.InputManager.Subscribe(OnDash, InputType.Dash, started: true);
            PlayerPackage.InputManager.Subscribe(OnDebug, InputType.Debug, started: true);

            /* Subscribe to delegates. */
            PlayerPackage.InputManager.GetPlayerInputComponent().onControlsChanged -= DrawCurrentControlScheme;
            PlayerPackage.InputManager.GetPlayerInputComponent().onControlsChanged += DrawCurrentControlScheme;

            Application.logMessageReceived -= DrawLogs;
            Application.logMessageReceived += DrawLogs;

            /* Initialize Logs list. */
            logs = new Queue<string>();
        }

        public override void OnEnableState(StateManagerCore core)
        {
            /* Allow Event System Navigation. */
            EventSystem.current.sendNavigationEvents = true;
        }

        public override void UpdateState(StateManagerCore core)
        {
            /* Draw Steps Here. */
            DrawStateHistory();
            DrawMoveInputAverage();
        }

        public override void LateUpdateState(StateManagerCore core)
        {

        }

        public override void FixedUpdateState(StateManagerCore core)
        {
            /* Draw Less Urgent Info Here. */
            DrawGameState();
        }

        public override void OnDisableState(StateManagerCore core)
        {
            /* Disable the UI. */
            userInterface.SetActive(false);

            /* Unsubscribe from Input Callbacks. */
            PlayerPackage.InputManager.Unsubscribe(OnDash, InputType.Dash);
            PlayerPackage.InputManager.Unsubscribe(OnDebug, InputType.Debug);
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

        private void OnDash(InputAction.CallbackContext context)
        {
            AmplifiEngine.Core.InvokeSoundEffect(PlayerPackage.UIManager.exit, PlayerPackage.UIManager.sfxContext);
            PlayerPackage.UIManager.SwitchState(PlayerPackage.UIManager.HUD);
        }
        private void OnDebug(InputAction.CallbackContext context)
        {
            AmplifiEngine.Core.InvokeSoundEffect(PlayerPackage.UIManager.exit, PlayerPackage.UIManager.sfxContext);
            PlayerPackage.UIManager.SwitchState(PlayerPackage.UIManager.HUD);
        }

        private void DrawStateHistory()
        {
            int steps = 10;
            int i = 0;
            stateHistory.text = "";
            foreach (Player.BaseState state in Player.StateLineage.GetFullHistory())
            {
                float t = i / (float)(steps - 1);
                Color result = Color.Lerp(fresh, stale, t);
                stateHistory.text += $"<color=#{result.ToHexString()}>{state.ToString().Split(".")[2]}</color>\n";
                i++;
            }
        }

        private void DrawGameState()
        {
            gameState.text = PlayerPackage.GameManager.GetGameState().ToString();
        }

        private void DrawMoveInputAverage()
        {
            moveInputAverage.text = MoveInputTracker.GetMoveInputHistoryAverage().ToString();
        }

        private void DrawCurrentControlScheme(PlayerInput input)
        {
            controlScheme.text = input.currentControlScheme;
        }

        private void DrawLogs(string logString, string stackTrace, LogType type)
        {
            /* This should handle duplicate logs. */

            if (type == LogType.Log)
            {
                logs.Enqueue($"{logString}");
            }
            else if (type == LogType.Warning)
            {
                logs.Enqueue($"<color=yellow>{logString}</color>");
            }
            else if (type == LogType.Error)
            {
                logs.Enqueue($"<color=red>{logString}</color>");
            }
            else if (type == LogType.Exception)
            {
                logs.Enqueue($"<color=red>{logString}\n{stackTrace}</color>");
            }

            while (logs.Count > persistedLogCount)
            {
                logs.Dequeue();
            }

            logContent.text = string.Join("\n", logs);
        }
    }

}