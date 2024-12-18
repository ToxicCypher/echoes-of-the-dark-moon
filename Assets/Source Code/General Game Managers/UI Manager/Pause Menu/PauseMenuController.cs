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
        PlayerPackage.UIManager.scapeScene.SetActive(true);

        /* Handle initial focus. (Set dynamically between UI scenes) */
        EventSystemUtils.SetFirstFocus(gameObject);

        /* Initial tracking of current EventSystem focus. */
        current = EventSystem.current.currentSelectedGameObject;

        /* Toggle debug menu. */
        debugMenuElement.SetActive(PlayerPackage.UIManager.debugMode);
    }

    private void Update()
    {
        /* Block Update events during scene transition. */
        if (EventSystem.current.sendNavigationEvents == false) { return; }

        /* Check for input. */
        if (PlayerPackage.InputManager.GetButtonPress(InputType.Dash))
        {
            EventSystem.current.sendNavigationEvents = false;
            AmplifiEngine.Core.InvokeSoundEffect(PlayerPackage.UIManager.exit, PlayerPackage.UIManager.sfxContext);
            AmplifiEngine.Core.UpdateMusic(AmplifiEngine.Core.baseTrack, PlayerPackage.UIManager.menuTransitionDuration);
            AmplifiEngine.Core.BlendSnapshot(PlayerPackage.AudioManager.GetMixer(), PlayerPackage.AudioManager.GetInGameMixerSnapshot(), PlayerPackage.UIManager.menuTransitionDuration);
            PlayerPackage.GameManager.SetGameState(GameState.Default);
            PlayerPackage.UIManager.scapeScene.SetActive(false);
            EventSystem.current.sendNavigationEvents = true;
            UIRegistry.Activate(PlayerPackage.UIManager.hud);
            return;
        }
        else if (PlayerPackage.InputManager.GetButtonPress(InputType.Select))
        {
            EventSystem.current.sendNavigationEvents = false;
            AmplifiEngine.Core.InvokeSoundEffect(PlayerPackage.UIManager.exit, PlayerPackage.UIManager.sfxContext);
            AmplifiEngine.Core.UpdateMusic(AmplifiEngine.Core.baseTrack, PlayerPackage.UIManager.menuTransitionDuration);
            AmplifiEngine.Core.BlendSnapshot(PlayerPackage.AudioManager.GetMixer(), PlayerPackage.AudioManager.GetInGameMixerSnapshot(), PlayerPackage.UIManager.menuTransitionDuration);
            PlayerPackage.GameManager.SetGameState(GameState.Default);
            PlayerPackage.UIManager.scapeScene.SetActive(false);
            EventSystem.current.sendNavigationEvents = true;
            UIRegistry.Activate(PlayerPackage.UIManager.hud);
            return;
        }

        /* Frame over frame tracking of current EventSystem focus. */
        if (current != EventSystem.current.currentSelectedGameObject)
        {
            current = EventSystemUtils.SetNextFocus(current);
            AmplifiEngine.Core.InvokeSoundEffect(PlayerPackage.UIManager.navigate, PlayerPackage.UIManager.sfxContext);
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
        AmplifiEngine.Core.InvokeSoundEffect(PlayerPackage.UIManager.exit, PlayerPackage.UIManager.sfxContext);
        AmplifiEngine.Core.UpdateMusic(AmplifiEngine.Core.baseTrack, PlayerPackage.UIManager.menuTransitionDuration);
        AmplifiEngine.Core.BlendSnapshot(PlayerPackage.AudioManager.GetMixer(), PlayerPackage.AudioManager.GetInGameMixerSnapshot(), PlayerPackage.UIManager.menuTransitionDuration);
        PlayerPackage.GameManager.SetGameState(GameState.Default);
        PlayerPackage.UIManager.scapeScene.SetActive(false);
        EventSystem.current.sendNavigationEvents = true;
        UIRegistry.Activate(PlayerPackage.UIManager.hud);
    }

    public void OnSettings()
    {
        UIRegistry.Activate(PlayerPackage.UIManager.settingsMenu);
        AmplifiEngine.Core.InvokeSoundEffect(PlayerPackage.UIManager.select, PlayerPackage.UIManager.sfxContext);
    }

    /* Eventually send the game state back to the main menu. */
    public void OnExitGame()
    {
        EventSystem.current.sendNavigationEvents = false;
        AmplifiEngine.Core.InvokeSoundEffect(PlayerPackage.UIManager.exit, PlayerPackage.UIManager.sfxContext);
        AmplifiControlTower.Decommission(PlayerPackage.UIManager.exitGameTransitionDuration);
        StartCoroutine(SceneTransitions.SimpleFade(gameObject, new Color(0, 0, 0, 0), Color.black, PlayerPackage.UIManager.exitGameTransitionDuration, () =>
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
        UIRegistry.Activate(PlayerPackage.UIManager.debugMenu);
        AmplifiEngine.Core.InvokeSoundEffect(PlayerPackage.UIManager.select, PlayerPackage.UIManager.sfxContext);
    }

}