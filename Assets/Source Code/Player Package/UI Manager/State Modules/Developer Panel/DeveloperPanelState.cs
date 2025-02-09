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
    using TCG.Scenes;
    using System.Drawing.Printing;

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
        [SerializeField] private TextMeshProUGUI playerStateHistory;
        [SerializeField] private TextMeshProUGUI gameStateHistory;
        [SerializeField] private TextMeshProUGUI uiStateHistory;
        [SerializeField] private TextMeshProUGUI worldStateHistory;
        [SerializeField] private TextMeshProUGUI moveInputAverage;
        [SerializeField] private TextMeshProUGUI playerCurrentSpeed;
        [SerializeField] private TextMeshProUGUI playerCurrentRotation;
        [SerializeField] private TextMeshProUGUI playerCurrentDirection;
        [SerializeField] private TextMeshProUGUI controlScheme;

        [Header("Logging Components")]
        [SerializeField] private TextMeshProUGUI logContent;
        [SerializeField] private int persistedLogCount;
        private Queue<string> logs;

        [Header("Marker Colors")]
        [SerializeField] private Color freshest;
        [SerializeField] private Color fresh;
        [SerializeField] private Color stale;
        [SerializeField] private Color stalest;

        public override void EnterState(UIStateManager core)
        {
            /* Set Game State */
            GlobalManager.GameManager.SwitchState(GlobalManager.GameManager.DeveloperMode);

            /* Set Time Scale. */
            TimeUtils.SetTimeScale(1);

            /* Enable the UI. */
            userInterface.SetActive(true);

            /* Subscribe to Input Callbacks. */
            GlobalManager.InputManager.Subscribe(OnDash, InputType.Dash, started: true);
            GlobalManager.InputManager.Subscribe(OnDebug, InputType.Debug, started: true);

            /* Subscribe to delegates. */
            GlobalManager.InputManager.GetPlayerInputComponent().onControlsChanged -= DrawCurrentControlScheme;
            GlobalManager.InputManager.GetPlayerInputComponent().onControlsChanged += DrawCurrentControlScheme;

            Application.logMessageReceived -= DrawLogs;
            Application.logMessageReceived += DrawLogs;

            /* Initialize Logs list. */
            logs = new Queue<string>();
        }

        public override void OnEnableState(UIStateManager core)
        {
            /* Allow Event System Navigation. */
            EventSystem.current.sendNavigationEvents = true;
        }

        public override void UpdateState(UIStateManager core)
        {
            /* Draw Steps Here. */
            DrawPlayerStateHistory();
            DrawMoveInputAverage();
            DrawPlayerSpeed();
            DrawPlayerDirection();
            DrawPlayerRotation();

            DrawGizmos();
        }

        public override void LateUpdateState(UIStateManager core)
        {

        }

        public override void FixedUpdateState(UIStateManager core)
        {
            /* Draw Less Urgent Info Here. */
            DrawGameStateHistory();
            DrawUIStateHistory();
            DrawWorldStateHistory();
        }

        public override void OnDisableState(UIStateManager core)
        {
            /* Disable the UI. */
            userInterface.SetActive(false);

            /* Unsubscribe from Input Callbacks. */
            GlobalManager.InputManager.Unsubscribe(OnDash, InputType.Dash);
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

        private void OnDash(InputAction.CallbackContext context)
        {
            AmplifiEngine.Core.InvokeSoundEffect(GlobalManager.UIManager.exit, GlobalManager.UIManager.sfxContext);
            GlobalManager.UIManager.SwitchState(GlobalManager.UIManager.HUD);
        }
        private void OnDebug(InputAction.CallbackContext context)
        {
            AmplifiEngine.Core.InvokeSoundEffect(GlobalManager.UIManager.exit, GlobalManager.UIManager.sfxContext);
            GlobalManager.UIManager.SwitchState(GlobalManager.UIManager.HUD);
        }

        private void DrawPlayerStateHistory()
        {
            int steps = Player.StateLineage.maximum;
            int i = 0;
            playerStateHistory.text = "";
            foreach (Player.BaseState state in Player.StateLineage.GetFullHistory())
            {
                float t = i / (float)(steps - 1);
                Color a = Color.Lerp(freshest, fresh, t);
                Color b = Color.Lerp(stale, stalest, t);
                Color result = Color.Lerp(a, b, t);
                playerStateHistory.text += $"<color=#{result.ToHexString()}>{state.ToString().Split(".")[2]}</color>\n";
                i++;
            }
        }

        private void DrawGameStateHistory()
        {
            int steps = Game.StateLineage.maximum;
            int i = 0;
            gameStateHistory.text = "";
            foreach (Game.BaseState state in Game.StateLineage.GetFullHistory())
            {
                float t = i / (float)(steps - 1);
                Color a = Color.Lerp(freshest, fresh, t);
                Color b = Color.Lerp(stale, stalest, t);
                Color result = Color.Lerp(a, b, t);
                gameStateHistory.text += $"<color=#{result.ToHexString()}>{state.ToString().Split(".")[2]}</color>\n";
                i++;
            }
        }

        private void DrawUIStateHistory()
        {
            int steps = UI.StateLineage.maximum;
            int i = 0;
            uiStateHistory.text = "";
            foreach (UI.BaseState state in UI.StateLineage.GetFullHistory())
            {
                float t = i / (float)(steps - 1);
                Color a = Color.Lerp(freshest, fresh, t);
                Color b = Color.Lerp(stale, stalest, t);
                Color result = Color.Lerp(a, b, t);
                uiStateHistory.text += $"<color=#{result.ToHexString()}>{state.ToString().Split(".")[2]}</color>\n";
                i++;
            }
        }

        private void DrawWorldStateHistory()
        {
            int steps = Scenes.WorldLineage.maximum;
            int i = 0;
            worldStateHistory.text = "";
            foreach (WorldMetadata metadata in Scenes.WorldLineage.GetFullHistory())
            {
                float t = i / (float)(steps - 1);
                Color a = Color.Lerp(freshest, fresh, t);
                Color b = Color.Lerp(stale, stalest, t);
                Color result = Color.Lerp(a, b, t);
                worldStateHistory.text += $"<color=#{result.ToHexString()}>{metadata.GetWorld().ToString()} | {metadata.GetScene()}</color>\n";
                i++;
            }
        }

        private void DrawMoveInputAverage()
        {
            moveInputAverage.text = MoveInputTracker.GetMoveInputHistoryAverage().ToString();
        }

        private void DrawPlayerSpeed()
        {
            playerCurrentSpeed.text = Player.SpeedManager.current.ToString();
        }

        private void DrawPlayerDirection()
        {
            playerCurrentDirection.text = Player.DirectionManager.current.ToString();
        }

        private void DrawPlayerRotation()
        {
            playerCurrentRotation.text = Player.RotationManager.current.ToString();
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

        private void DrawGizmos()
        {
            Debug.DrawLine(GlobalManager.Player.transform.position, GlobalManager.Player.transform.position + DirectionManager.current * 1.5f, Color.blue);
        }
    }

}