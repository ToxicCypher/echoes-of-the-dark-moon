using Amplifi;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UIElements;

public class PauseMenuController : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{

    private void OnEnable()
    {
        EventSystem.current.sendNavigationEvents = true;

        /* Enable UI Controls */
        PlayerPackage.UIManager.scapeScene.SetActive(true);
    }

    private void Start()
    {
        /* Subscribe to delegates. */
        CursorHandler.onUsingControllerInUI = RestoreFirstSelected;
        CursorHandler.onUsingControllerInUI += RestoreFirstSelected;
        CursorHandler.onUsingMouseInUI -= DeselectCurrentElement;
        CursorHandler.onUsingMouseInUI += DeselectCurrentElement;
    }

    private void Update()
    {
        if (PlayerPackage.GameManager.GetGameState() == GameState.ExitGame) { return; }

        /* Check for input. */
        if (PlayerPackage.InputManager.GetButtonPress(InputType.Dash))
        {
            AmplifiEngine.Core.InvokeSoundEffect(PlayerPackage.UIManager.exit, PlayerPackage.UIManager.sfxContext);
            AmplifiEngine.Core.UpdateMusic(AmplifiEngine.Core.baseTrack, PlayerPackage.UIManager.menuTransitionDuration);
            AmplifiEngine.Core.BlendSnapshot(PlayerPackage.AudioManager.GetMixer(), PlayerPackage.AudioManager.GetInGameMixerSnapshot(), PlayerPackage.UIManager.menuTransitionDuration);
            PlayerPackage.GameManager.SetGameState(GameState.Default);
            PlayerPackage.UIManager.scapeScene.SetActive(false);
            UIRegistry.Activate(PlayerPackage.UIManager.hud);
            return;
        }
        else if (PlayerPackage.InputManager.GetButtonPress(InputType.Select))
        {
            AmplifiEngine.Core.InvokeSoundEffect(PlayerPackage.UIManager.exit, PlayerPackage.UIManager.sfxContext);
            AmplifiEngine.Core.UpdateMusic(AmplifiEngine.Core.baseTrack, PlayerPackage.UIManager.menuTransitionDuration);
            AmplifiEngine.Core.BlendSnapshot(PlayerPackage.AudioManager.GetMixer(), PlayerPackage.AudioManager.GetInGameMixerSnapshot(), PlayerPackage.UIManager.menuTransitionDuration);
            PlayerPackage.GameManager.SetGameState(GameState.Default);
            PlayerPackage.UIManager.scapeScene.SetActive(false);
            UIRegistry.Activate(PlayerPackage.UIManager.hud);
            return;
        }
    }

    private void OnDisable()
    {
        if (PlayerPackage.GameManager.GetGameState() == GameState.ExitGame) { return; }

        /* Decomission UI Steps Here. */
        UIRegisterData data = UIRegistry.GetRegisterData(gameObject);
        UIRegistry.SetRegisterData(ui: gameObject);
    }

    public void OnContinue()
    {
        if (PlayerPackage.GameManager.GetGameState() == GameState.ExitGame) { return; }

        AmplifiEngine.Core.InvokeSoundEffect(PlayerPackage.UIManager.exit, PlayerPackage.UIManager.sfxContext);
        AmplifiEngine.Core.UpdateMusic(AmplifiEngine.Core.baseTrack, PlayerPackage.UIManager.menuTransitionDuration);
        AmplifiEngine.Core.BlendSnapshot(PlayerPackage.AudioManager.GetMixer(), PlayerPackage.AudioManager.GetInGameMixerSnapshot(), PlayerPackage.UIManager.menuTransitionDuration);
        PlayerPackage.GameManager.SetGameState(GameState.Default);
        PlayerPackage.UIManager.scapeScene.SetActive(false);
        UIRegistry.Activate(PlayerPackage.UIManager.hud);
    }

    public void OnSettings()
    {
        if (PlayerPackage.GameManager.GetGameState() == GameState.ExitGame) { return; }

        UIRegistry.Activate(PlayerPackage.UIManager.settingsMenu);
        AmplifiEngine.Core.InvokeSoundEffect(PlayerPackage.UIManager.select, PlayerPackage.UIManager.sfxContext);
    }

    /* Eventually send the game state back to the main menu. */
    public void OnExitGame()
    {
        if (PlayerPackage.GameManager.GetGameState() == GameState.ExitGame) { return; }

        PlayerPackage.GameManager.SetGameState(GameState.ExitGame);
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

    void IPointerEnterHandler.OnPointerEnter(PointerEventData eventData)
    {
        if (PlayerPackage.GameManager.GetGameState() == GameState.ExitGame) { return; }
        AmplifiEngine.Core.InvokeSoundEffect(PlayerPackage.UIManager.navigate, PlayerPackage.UIManager.sfxContext);
    }

    void IPointerExitHandler.OnPointerExit(PointerEventData eventData)
    {
        if (PlayerPackage.GameManager.GetGameState() == GameState.ExitGame) { return; }
    }

    void RestoreFirstSelected()
    {
        EventSystem.current.SetSelectedGameObject(EventSystem.current.firstSelectedGameObject);
    }

    void DeselectCurrentElement()
    {
        EventSystem.current.SetSelectedGameObject(null);
    }

}