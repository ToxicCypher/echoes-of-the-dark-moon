using Amplifi;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class DebugMenuController : MonoBehaviour
{
    [Header("Debug Components")]
    [SerializeField] private TMP_Dropdown loadSceneDropdown;

    [Header("Debug Attributes")]
    [SerializeField] private List<string> scenes;

    /* UI Focus Tracking */
    private GameObject current;


    private void OnEnable()
    {
        /* Comission UI Steps Here. */
        EventSystemUtils.SetFirstFocus(gameObject.scene.name);

        /* Initial tracking of current EventSystem focus. */
        current = EventSystem.current.currentSelectedGameObject;

        /* Load Dropdwon Options. */
        List<TMP_Dropdown.OptionData> optionDataList = new List<TMP_Dropdown.OptionData>();
        foreach (string option in scenes)
        {
            optionDataList.Add(new TMP_Dropdown.OptionData(option));
        }
        loadSceneDropdown.AddOptions(optionDataList);
    }

    private void Update()
    {
        /* Check for input. */
        //if (GlobalObjectController.InputManager.GetButtonInput(InputType.DASH))
        //{
        //    UIRegistry.Activate(GlobalObjectController.UIManager.pauseMenu);
        //    AmplifiEngine.Core.InvokeSoundEffect(GlobalObjectController.UIManager.exit, GlobalObjectController.UIManager.sfxContext);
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
        /* Decomission UI Steps Here. */
        UIRegisterData data = UIRegistry.GetRegisterData(gameObject.scene.name);
        UIRegistry.SetRegisterData(scene: gameObject.scene.name);
    }

    public void OnCommit()
    {
        GlobalObjectController.GameManager.SetGameState(GameState.DEFAULT);
        Time.timeScale = 1;
        UIRegistry.Deactivate(gameObject.scene.name);
        SceneManager.LoadScene(loadSceneDropdown.options[loadSceneDropdown.value].text);
    }
}
