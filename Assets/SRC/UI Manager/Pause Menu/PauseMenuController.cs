using Amplifi;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using VDM;

public class PauseMenuController : MonoBehaviour
{
    /* UI Focus Tracking */
    private GameObject current;

    private void OnEnable()
    {
        /* Enable UI Controls */
        GlobalObjectController.InputManager.GetPlayerInputSystem().UI.Enable();

        if (UIRegistry.GetPreviousUIName() == GlobalObjectController.UIManager.hud)
        {
            StartCoroutine(UIScreenTransitions.Transition(gameObject, Color.black, new Color(0, 0, 0, 0), GlobalObjectController.UIManager.menuTransitionDuration, () => { }));
            SceneManager.LoadScene(GlobalObjectController.UIManager.scapeScene, LoadSceneMode.Additive);
        }

        /* Handle initial focus. (Set dynamically between UI scenes) */
        EventSystemUtils.SetFirstFocus(gameObject.scene.name);

        /* Initial tracking of current EventSystem focus. */
        current = EventSystem.current.currentSelectedGameObject;

        /* Blcok debug mode if toggled. */
        if (GlobalObjectController.UIManager.debugMode == false) { 
            GameObject.Find("Debug Menu").SetActive(false);
        }
    }

    private void Update()
    {
        /* Block Update events during scene transition. */
        //if (EventSystem.current.sendNavigationEvents == false) { return; }

        ///* Check for input. */
        //if (GlobalObjectController.InputManager.GetButtonInput(InputType.DASH))
        //{
        //    EventSystem.current.sendNavigationEvents = false;
        //    AmplifiEngine.Core.InvokeSoundEffect(GlobalObjectController.UIManager.exit, GlobalObjectController.UIManager.sfxContext);
        //    AmplifiEngine.Core.UpdateMusic(AmplifiEngine.Core.baseTrack, GlobalObjectController.UIManager.menuTransitionDuration);
        //    AmplifiEngine.Core.BlendSnapshot(GlobalObjectController.AudioManager.GetMixer(), GlobalObjectController.AudioManager.GetInGameMixerSnapshot(), GlobalObjectController.UIManager.menuTransitionDuration);
        //    StartCoroutine(UIScreenTransitions.Transition(gameObject, new Color(0, 0, 0, 0), Color.black, GlobalObjectController.UIManager.menuTransitionDuration, () =>
        //    {
        //        GlobalObjectController.GameManager.SetGameState(GameState.DEFAULT);
        //        SceneManager.UnloadSceneAsync(GlobalObjectController.UIManager.scapeScene);
        //        UIRegistry.Activate(GlobalObjectController.UIManager.hud);
        //    }
        //    ));
        //}
        //else if (GlobalObjectController.InputManager.GetButtonInput(InputType.START))
        //{
        //    EventSystem.current.sendNavigationEvents = false;
        //    AmplifiEngine.Core.InvokeSoundEffect(GlobalObjectController.UIManager.exit, GlobalObjectController.UIManager.sfxContext);
        //    AmplifiEngine.Core.UpdateMusic(AmplifiEngine.Core.baseTrack, GlobalObjectController.UIManager.menuTransitionDuration);
        //    AmplifiEngine.Core.BlendSnapshot(GlobalObjectController.AudioManager.GetMixer(), GlobalObjectController.AudioManager.GetInGameMixerSnapshot(), GlobalObjectController.UIManager.menuTransitionDuration);
        //    StartCoroutine(UIScreenTransitions.Transition(gameObject, new Color(0, 0, 0, 0), Color.black, GlobalObjectController.UIManager.menuTransitionDuration, () =>
        //    {
        //        GlobalObjectController.GameManager.SetGameState(GameState.DEFAULT);
        //        SceneManager.UnloadSceneAsync(GlobalObjectController.UIManager.scapeScene);
        //        UIRegistry.Activate(GlobalObjectController.UIManager.hud);
        //    }
        //    ));
        //}

        ///* Frame over frame tracking of current EventSystem focus. */
        //if (current != EventSystem.current.currentSelectedGameObject)
        //{
        //    current = EventSystemUtils.SetNextFocus(current);
        //    AmplifiEngine.Core.InvokeSoundEffect(GlobalObjectController.UIManager.navigate, GlobalObjectController.UIManager.sfxContext);
        //}
    }

    private void OnDisable()
    {
        if (ApplicationUtils.isQuitting) { return; }

        /* Decomission UI Steps Here. */
        UIRegisterData data = UIRegistry.GetRegisterData(gameObject.scene.name);
        UIRegistry.SetRegisterData(scene: gameObject.scene.name);
    }

    public void OnContinue()
    {
        EventSystem.current.sendNavigationEvents = false;
        AmplifiEngine.Core.InvokeSoundEffect(GlobalObjectController.UIManager.exit, GlobalObjectController.UIManager.sfxContext);
        AmplifiEngine.Core.UpdateMusic(AmplifiEngine.Core.baseTrack, GlobalObjectController.UIManager.menuTransitionDuration);
        AmplifiEngine.Core.BlendSnapshot(GlobalObjectController.AudioManager.GetMixer(), GlobalObjectController.AudioManager.GetInGameMixerSnapshot(), GlobalObjectController.UIManager.menuTransitionDuration);
        StartCoroutine(UIScreenTransitions.Transition(gameObject, new Color(0, 0, 0, 0), Color.black, GlobalObjectController.UIManager.menuTransitionDuration, () =>
        {
            GlobalObjectController.GameManager.SetGameState(GameState.DEFAULT);
            SceneManager.UnloadSceneAsync(GlobalObjectController.UIManager.scapeScene);
            UIRegistry.Activate(GlobalObjectController.UIManager.hud);
        }
        ));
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
        StartCoroutine(UIScreenTransitions.Transition(gameObject, new Color(0, 0, 0, 0), Color.black, GlobalObjectController.UIManager.exitGameTransitionDuration, () =>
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