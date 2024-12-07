using Amplifi;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;

public class PauseMenuController : MonoBehaviour
{
    [Header("Pause Menu Configuration")]
    [SerializeField] private GameObject debugMenuElement;

    /* UI Focus Tracking */
    private GameObject current;

    private void OnEnable()
    {
        /* Enable UI Controls */
        //if (UIRegistry.GetPreviousUIName() == GlobalObjectController.UIManager.hud)
        //{
        //    StartCoroutine(SceneTransitions.SimpleFade(gameObject, Color.black, new Color(0, 0, 0, 0), GlobalObjectController.UIManager.menuTransitionDuration, () => { }));
        //    GlobalObjectController.UIManager.scapeScene.SetActive(true);
        //}
        GlobalObjectController.UIManager.scapeScene.SetActive(true);

        /* Handle initial focus. (Set dynamically between UI scenes) */
        EventSystemUtils.SetFirstFocus(gameObject);

        /* Initial tracking of current EventSystem focus. */
        current = EventSystem.current.currentSelectedGameObject;

        /* Toggle debug menu. */
        debugMenuElement.SetActive(GlobalObjectController.UIManager.debugMode);
    }

    private void Update()
    {
        /* Block Update events during scene transition. */
        if (EventSystem.current.sendNavigationEvents == false) { return; }

        /* Check for input. */
        if (GlobalObjectController.InputManager.GetTriggerInput(InputType.Dash))
        {
            EventSystem.current.sendNavigationEvents = false;
            AmplifiEngine.Core.InvokeSoundEffect(GlobalObjectController.UIManager.exit, GlobalObjectController.UIManager.sfxContext);
            AmplifiEngine.Core.UpdateMusic(AmplifiEngine.Core.baseTrack, GlobalObjectController.UIManager.menuTransitionDuration);
            AmplifiEngine.Core.BlendSnapshot(GlobalObjectController.AudioManager.GetMixer(), GlobalObjectController.AudioManager.GetInGameMixerSnapshot(), GlobalObjectController.UIManager.menuTransitionDuration);
            //StartCoroutine(SceneTransitions.SimpleFade(gameObject, new Color(0, 0, 0, 0), Color.black, GlobalObjectController.UIManager.menuTransitionDuration, () =>
            //{
            //    GlobalObjectController.GameManager.SetGameState(GameState.Default);
            //    GlobalObjectController.UIManager.scapeScene.SetActive(false);
            //    EventSystem.current.sendNavigationEvents = true;
            //    UIRegistry.Activate(GlobalObjectController.UIManager.hud);
            //}
            //));
            GlobalObjectController.GameManager.SetGameState(GameState.Default);
            GlobalObjectController.UIManager.scapeScene.SetActive(false);
            EventSystem.current.sendNavigationEvents = true;
            UIRegistry.Activate(GlobalObjectController.UIManager.hud);
            return;
        }
        else if (GlobalObjectController.InputManager.GetTriggerInput(InputType.Start))
        {
            EventSystem.current.sendNavigationEvents = false;
            AmplifiEngine.Core.InvokeSoundEffect(GlobalObjectController.UIManager.exit, GlobalObjectController.UIManager.sfxContext);
            AmplifiEngine.Core.UpdateMusic(AmplifiEngine.Core.baseTrack, GlobalObjectController.UIManager.menuTransitionDuration);
            AmplifiEngine.Core.BlendSnapshot(GlobalObjectController.AudioManager.GetMixer(), GlobalObjectController.AudioManager.GetInGameMixerSnapshot(), GlobalObjectController.UIManager.menuTransitionDuration);
            //StartCoroutine(SceneTransitions.SimpleFade(gameObject, new Color(0, 0, 0, 0), Color.black, GlobalObjectController.UIManager.menuTransitionDuration, () =>
            //{
            //    GlobalObjectController.GameManager.SetGameState(GameState.Default);
            //    GlobalObjectController.UIManager.scapeScene.SetActive(false);
            //    EventSystem.current.sendNavigationEvents = true;
            //    UIRegistry.Activate(GlobalObjectController.UIManager.hud);
            //}
            //));
            GlobalObjectController.GameManager.SetGameState(GameState.Default);
            GlobalObjectController.UIManager.scapeScene.SetActive(false);
            EventSystem.current.sendNavigationEvents = true;
            UIRegistry.Activate(GlobalObjectController.UIManager.hud);
            return;
        }

        /* Frame over frame tracking of current EventSystem focus. */
        if (current != EventSystem.current.currentSelectedGameObject)
        {
            current = EventSystemUtils.SetNextFocus(current);
            AmplifiEngine.Core.InvokeSoundEffect(GlobalObjectController.UIManager.navigate, GlobalObjectController.UIManager.sfxContext);
        }
    }

    private void OnDisable()
    {
        if (ApplicationUtils.isQuitting) { return; }

        /* Decomission UI Steps Here. */
        UIRegisterData data = UIRegistry.GetRegisterData(gameObject);
        UIRegistry.SetRegisterData(ui: gameObject);
    }

    public void OnContinue()
    {
        EventSystem.current.sendNavigationEvents = false;
        AmplifiEngine.Core.InvokeSoundEffect(GlobalObjectController.UIManager.exit, GlobalObjectController.UIManager.sfxContext);
        AmplifiEngine.Core.UpdateMusic(AmplifiEngine.Core.baseTrack, GlobalObjectController.UIManager.menuTransitionDuration);
        AmplifiEngine.Core.BlendSnapshot(GlobalObjectController.AudioManager.GetMixer(), GlobalObjectController.AudioManager.GetInGameMixerSnapshot(), GlobalObjectController.UIManager.menuTransitionDuration);
        //StartCoroutine(SceneTransitions.SimpleFade(gameObject, new Color(0, 0, 0, 0), Color.black, GlobalObjectController.UIManager.menuTransitionDuration, () =>
        //{
        //    GlobalObjectController.GameManager.SetGameState(GameState.Default);
        //    GlobalObjectController.UIManager.scapeScene.SetActive(false);
        //    EventSystem.current.sendNavigationEvents = true;
        //    UIRegistry.Activate(GlobalObjectController.UIManager.hud);
        //}
        //));
        GlobalObjectController.GameManager.SetGameState(GameState.Default);
        GlobalObjectController.UIManager.scapeScene.SetActive(false);
        EventSystem.current.sendNavigationEvents = true;
        UIRegistry.Activate(GlobalObjectController.UIManager.hud);
    }

    public void OnSettings()
    {
        UIRegistry.Activate(GlobalObjectController.UIManager.settingsMenu);
        AmplifiEngine.Core.InvokeSoundEffect(GlobalObjectController.UIManager.select, GlobalObjectController.UIManager.sfxContext);
    }

    /* Eventually send the game state back to the main menu. */
    public void OnExitGame()
    {
        EventSystem.current.sendNavigationEvents = false;
        AmplifiEngine.Core.InvokeSoundEffect(GlobalObjectController.UIManager.exit, GlobalObjectController.UIManager.sfxContext);
        AmplifiControlTower.Decommission(GlobalObjectController.UIManager.exitGameTransitionDuration);
        StartCoroutine(SceneTransitions.SimpleFade(gameObject, new Color(0, 0, 0, 0), Color.black, GlobalObjectController.UIManager.exitGameTransitionDuration, () =>
        {
            if (Application.isEditor)
            {
#if UNITY_EDITOR

                EditorApplication.isPlaying = false;
# endif
            }
            else
            {
                Application.Quit();
            }
        }
        ));
    }

    public void OnDebugMenu()
    {
        UIRegistry.Activate(GlobalObjectController.UIManager.debugMenu);
        AmplifiEngine.Core.InvokeSoundEffect(GlobalObjectController.UIManager.select, GlobalObjectController.UIManager.sfxContext);
    }

}