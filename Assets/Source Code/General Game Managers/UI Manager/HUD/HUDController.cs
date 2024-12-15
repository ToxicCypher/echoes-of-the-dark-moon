using Amplifi;
using TMPro;
using UnityEngine;
using VDM;

public class HUDController : MonoBehaviour
{

    [Header("HUD Components")]
    [SerializeField] private TextMeshProUGUI timeOfDayText;
    [SerializeField] private TextMeshProUGUI standardTimeText;

    private void OnEnable()
    {
        GlobalObjectController.TemporalManager.ClockManager.onTimeOfDayBroadcast -= DrawTimeOfDay;
        GlobalObjectController.TemporalManager.ClockManager.onTimeOfDayBroadcast += DrawTimeOfDay;
        GlobalObjectController.TemporalManager.ClockManager.onStandardTimeBroadcast -= DrawStandardTimeAndDays;
        GlobalObjectController.TemporalManager.ClockManager.onStandardTimeBroadcast += DrawStandardTimeAndDays;
    }

    private void OnDisable()
    {

    }

    private void Update()
    {
        /* If not in HUD - Disregard Start/Select input. */
        if (UIRegistry.GetRegisterData(GlobalObjectController.UIManager.hud).active == false) { return; }

        if (GlobalObjectController.InputManager.GetButtonPress(InputType.Select))
        {
            /* Can only "Pause" into menu. */
            if (GlobalObjectController.GameManager.GetGameState() == GameState.Paused) { return; }
            GlobalObjectController.GameManager.SetGameState(GameState.Paused);
            AmplifiEngine.Core.InvokeSoundEffect(GlobalObjectController.UIManager.enter, GlobalObjectController.UIManager.sfxContext);
            AmplifiEngine.Core.baseTrack = AmplifiEngine.Core.UpdateMusic(GlobalObjectController.UIManager.menuAudio, GlobalObjectController.UIManager.menuTransitionDuration, false, GlobalObjectController.UIManager.musicContext);
            AmplifiEngine.Core.BlendSnapshot(GlobalObjectController.AudioManager.GetMixer(), GlobalObjectController.AudioManager.GetMenuingMixerSnapshot(), GlobalObjectController.UIManager.menuTransitionDuration);
            UIRegistry.Activate(GlobalObjectController.UIManager.pauseMenu);
        }
        else if (GlobalObjectController.InputManager.GetButtonPress(InputType.Start))
        {
            /* Can only "Select" into menu. */
            if (GlobalObjectController.GameManager.GetGameState() == GameState.ViewingInventory) { return; }
            GlobalObjectController.GameManager.SetGameState(GameState.ViewingInventory);
            AmplifiEngine.Core.InvokeSoundEffect(GlobalObjectController.UIManager.enter, GlobalObjectController.UIManager.sfxContext);
            UIRegistry.Activate(GlobalObjectController.UIManager.inventoryMenu);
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
}
