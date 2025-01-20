using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using TCG.Player;
using TCG.Input;
using System.Collections.Generic;

public class DeveloperPanelController: MonoBehaviour
{
    [Header("Developer Panel Configuration")]
    [SerializeField] private GameObject panel;
    private bool active = false;

    [Header("Panel UI Components")]
    [SerializeField] private TextMeshProUGUI stateHistory;
    [SerializeField] private TextMeshProUGUI gameState;
    [SerializeField] private TextMeshProUGUI moveInputAverage;
    [SerializeField] private TextMeshProUGUI controlScheme;

    [Header("Logging Components")]
    [SerializeField] private TextMeshProUGUI logContent;
    [SerializeField] private int persistedLogCount;
    private Queue<string> logs;


    private void Start()
    {
        /* Subscribe to delegates. */
        PlayerPackage.InputManager.GetPlayerInputComponent().onControlsChanged -= DrawCurrentControlScheme;
        PlayerPackage.InputManager.GetPlayerInputComponent().onControlsChanged += DrawCurrentControlScheme;

        Application.logMessageReceived -= DrawLogs;
        Application.logMessageReceived += DrawLogs;

        /* Initialize Logs list. */
        logs = new Queue<string>();
    }

    private void Update()
    {
        /* Check Input */
        TogglePanel();

        /* Draw Steps Here. */
        DrawStateHistory();
        DrawMoveInputAverage();
    }

    private void FixedUpdate()
    {
        /* Draw Less Urgent Info Here. */
        DrawGameState();
    }

    private void DrawStateHistory()
    {
        stateHistory.text = "";
        foreach (BaseState state in StateLineage.GetFullHistory())
        {
            stateHistory.text += $"{state + "\n"}";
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

    private void TogglePanel()
    {
        if (PlayerPackage.InputManager.GetButtonPress(InputType.Debug))
        {
            active = !active;
            panel.SetActive(active);
        }
    }

    private void DrawCurrentControlScheme(PlayerInput input)
    {
        controlScheme.text = input.currentControlScheme;
    }

    private void DrawLogs(string logString, string stackTrace, LogType type)
    {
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

/*
 * Update the GameManager to be a state machine so I can have a debug mode when in the debug menu.
 * Then with this, I can tell the game to let me use the cursor in this mode.
 * Well then I would be able to be in multiple modes game states because of pause and inventory...
 * 
 * Add log stacking logic so we don't flood the logs, just increment a number next to the log if it is a duplicate.
 */