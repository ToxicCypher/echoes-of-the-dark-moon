using Amplifi;
using UnityEngine;

public class HUDController : MonoBehaviour
{
    private void OnEnable()
    {   
        //if (UIRegistry.GetPreviousUIName() == GlobalObjectController.UIManager.pauseMenu)
        //{
        //    StartCoroutine(SceneTransitions.SimpleFade(gameObject, Color.black, new Color(0, 0, 0, 0), GlobalObjectController.UIManager.menuTransitionDuration, () => { }));
        //}
    }

    private void OnDisable()
    {

    }

    private void Update()
    {
        /* If not in HUD - Disregard Start/Select input. */
        if (UIRegistry.GetRegisterData(GlobalObjectController.UIManager.hud).active == false) { return; }
        if (GlobalObjectController.InputManager.GetTriggerInput(InputType.Start))
        {
            /* Can only "Pause" into menu. */
            if (GlobalObjectController.GameManager.GetGameState() == GameState.Paused) { return; }
            GlobalObjectController.GameManager.SetGameState(GameState.Paused);
            AmplifiEngine.Core.InvokeSoundEffect(GlobalObjectController.UIManager.enter, GlobalObjectController.UIManager.sfxContext);
            AmplifiEngine.Core.baseTrack = AmplifiEngine.Core.UpdateMusic(GlobalObjectController.UIManager.menuAudio, GlobalObjectController.UIManager.menuTransitionDuration, false, GlobalObjectController.UIManager.musicContext);
            AmplifiEngine.Core.BlendSnapshot(GlobalObjectController.AudioManager.GetMixer(), GlobalObjectController.AudioManager.GetMenuingMixerSnapshot(), GlobalObjectController.UIManager.menuTransitionDuration);
            //StartCoroutine(SceneTransitions.SimpleFade(gameObject, new Color(0, 0, 0, 0), Color.black, GlobalObjectController.UIManager.menuTransitionDuration, () =>
            //{
            //    UIRegistry.Activate(GlobalObjectController.UIManager.pauseMenu);
            //}
            //));
            UIRegistry.Activate(GlobalObjectController.UIManager.pauseMenu);
        }
        else if (GlobalObjectController.InputManager.GetTriggerInput(InputType.Select))
        {
            /* Can only "Select" into menu. */
            if (GlobalObjectController.GameManager.GetGameState() == GameState.ViewingInventory) { return; }
            GlobalObjectController.GameManager.SetGameState(GameState.ViewingInventory);
            AmplifiEngine.Core.InvokeSoundEffect(GlobalObjectController.UIManager.enter, GlobalObjectController.UIManager.sfxContext);
            UIRegistry.Activate(GlobalObjectController.UIManager.inventoryMenu);
        }
    }
}
