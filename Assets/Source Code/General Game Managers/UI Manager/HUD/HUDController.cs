using Amplifi;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using VDM;

public class HUDController : MonoBehaviour
{

    [Header("HUD Components")]
    [SerializeField] private TextMeshProUGUI timeOfDayText;
    [SerializeField] private TextMeshProUGUI standardTimeText;

    private void OnEnable()
    {
        /* Since we are not using a controller (currently) block navigation events. */
        EventSystem.current.sendNavigationEvents = false;

        PlayerPackage.TemporalManager.ClockManager.onTimeOfDayBroadcast -= DrawTimeOfDay;
        PlayerPackage.TemporalManager.ClockManager.onTimeOfDayBroadcast += DrawTimeOfDay;
        PlayerPackage.TemporalManager.ClockManager.onStandardTimeBroadcast -= DrawStandardTimeAndDays;
        PlayerPackage.TemporalManager.ClockManager.onStandardTimeBroadcast += DrawStandardTimeAndDays;
    }

    private void OnDisable()
    {

    }

    private void Update()
    {
        /* If not in HUD - Disregard Start/Select input. */
        if (UIRegistry.GetRegisterData(PlayerPackage.UIManager.hud).active == false) { return; }

        if (PlayerPackage.InputManager.GetButtonPress(InputType.Select))
        {
            /* Can only "Pause" into menu. */
            if (PlayerPackage.GameManager.GetGameState() == GameState.Paused) { return; }
            PlayerPackage.GameManager.SetGameState(GameState.Paused);
            AmplifiEngine.Core.InvokeSoundEffect(PlayerPackage.UIManager.enter, PlayerPackage.UIManager.sfxContext);
            AmplifiEngine.Core.baseTrack = AmplifiEngine.Core.UpdateMusic(PlayerPackage.UIManager.menuAudio, PlayerPackage.UIManager.menuTransitionDuration, false, PlayerPackage.UIManager.musicContext);
            AmplifiEngine.Core.BlendSnapshot(PlayerPackage.AudioManager.GetMixer(), PlayerPackage.AudioManager.GetMenuingMixerSnapshot(), PlayerPackage.UIManager.menuTransitionDuration);
            UIRegistry.Activate(PlayerPackage.UIManager.pauseMenu);
        }
        else if (PlayerPackage.InputManager.GetButtonPress(InputType.Start))
        {
            /* Can only "Select" into menu. */
            if (PlayerPackage.GameManager.GetGameState() == GameState.ViewingInventory) { return; }
            PlayerPackage.GameManager.SetGameState(GameState.ViewingInventory);
            AmplifiEngine.Core.InvokeSoundEffect(PlayerPackage.UIManager.enter, PlayerPackage.UIManager.sfxContext);
            UIRegistry.Activate(PlayerPackage.UIManager.inventoryMenu);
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
