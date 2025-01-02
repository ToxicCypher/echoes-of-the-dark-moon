using TMPro;
using UnityEngine;

public class DeveloperPanelController: MonoBehaviour
{
    [Header("Developer Panel Configuration")]
    [SerializeField] private GameObject panel;
    private bool active = false;

    [Header("Panel UI Components")]
    [SerializeField] private TextMeshProUGUI stateHistory;
    [SerializeField] private TextMeshProUGUI gameState;
    [SerializeField] private TextMeshProUGUI moveInputAverage;

    private void Update()
    {
        /* Check Input */
        TogglePanel();

        /* Draw Steps Here. */
        DrawStateHistory();
        DrawGameState();
        DrawMoveInputAverage();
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
}