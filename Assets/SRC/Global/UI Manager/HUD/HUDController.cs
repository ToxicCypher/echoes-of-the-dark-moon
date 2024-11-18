using Amplifi;
using TMPro;
using UnityEditor;
using UnityEngine;

public class HUDController : MonoBehaviour
{
    [Header("Debug Components")]
    [SerializeField] private RectTransform joystickIndicator;

    private void OnEnable()
    {
        if (UIRegistry.GetPreviousUIName() == GlobalObjectController.UIManager.pauseMenu)
        {
            StartCoroutine(UIScreenTransitions.Transition(gameObject, Color.black, new Color(0, 0, 0, 0), GlobalObjectController.UIManager.menuTransitionDuration, () => { }));
        }
    }

    private void OnDisable()
    {

    }

    private void Update()
    {
        /* If not in HUD - Disregard Start/Select input. */
        if (UIRegistry.GetRegisterData(GlobalObjectController.UIManager.hud).active == false) { return; }
        if (GlobalObjectController.InputManager.GetButtonInput(InputType.START))
        {
            /* Can only "Pause" into menu. */
            if (GlobalObjectController.GameManager.GetGameState() == GameState.PAUSED) { return; }
            GlobalObjectController.GameManager.SetGameState(GameState.PAUSED);
            AmplifiEngine.Core.InvokeSoundEffect(GlobalObjectController.UIManager.enter, GlobalObjectController.UIManager.sfxContext);
            AmplifiEngine.Core.baseTrack = AmplifiEngine.Core.UpdateMusic(GlobalObjectController.UIManager.menuAudio, GlobalObjectController.UIManager.menuTransitionDuration, false, GlobalObjectController.UIManager.musicContext);
            AmplifiEngine.Core.BlendSnapshot(GlobalObjectController.AudioManager.GetMixer(), GlobalObjectController.AudioManager.GetMenuingMixerSnapshot(), GlobalObjectController.UIManager.menuTransitionDuration);
            StartCoroutine(UIScreenTransitions.Transition(gameObject, new Color(0, 0, 0, 0), Color.black, GlobalObjectController.UIManager.menuTransitionDuration, () =>
            {
                UIRegistry.Activate(GlobalObjectController.UIManager.pauseMenu);
            }
            ));
        }
        else if (GlobalObjectController.InputManager.GetButtonInput(InputType.SELECT))
        {
            /* Can only "Select" into menu. */
            if (GlobalObjectController.GameManager.GetGameState() == GameState.VIEWING_INVENTORY) { return; }
            GlobalObjectController.GameManager.SetGameState(GameState.VIEWING_INVENTORY);
            AmplifiEngine.Core.InvokeSoundEffect(GlobalObjectController.UIManager.enter, GlobalObjectController.UIManager.sfxContext);
            UIRegistry.Activate(GlobalObjectController.UIManager.inventoryMenu);
        }

        Debug_Update(); 
    }

    /* ________________________________ Debugging Functions ________________________________ */
    public void Debug_Update()
    {
        if (Application.isEditor)
        {
#if UNITY_EDITOR
            joystickIndicator.transform.position = (GlobalObjectController.InputManager.GetDirectionalInput(InputType.MOVE) * 50) + (Vector2)joystickIndicator.transform.parent.position + (joystickIndicator.transform.parent.GetComponent<RectTransform>().sizeDelta / 2);
            if (GlobalObjectController.InputManager.GetButtonInput(InputType.SLOT5))
            {
                EditorApplication.isPaused = !EditorApplication.isPaused;
            }
#endif
        }
        else
        {
            joystickIndicator.parent.localScale = Vector2.zero;
        }
    }
}
