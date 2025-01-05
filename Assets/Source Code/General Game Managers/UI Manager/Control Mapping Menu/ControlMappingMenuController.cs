using Amplifi;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class ControlMappingMenuController : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{

    /* TODO
     * When selecting input, you should not be able to exit the current settings menu.
     * Update the input prompt.
     */

    private void OnEnable()
    {
        /* Since we are not using a controller (currently) block navigation events. */
        EventSystem.current.sendNavigationEvents = false;
    }

    private void Update()
    {
        /* Check for input. */
        if (PlayerPackage.InputManager.GetButtonPress(InputType.Dash))
        {
            UIRegistry.Activate(PlayerPackage.UIManager.settingsMenu);
            AmplifiEngine.Core.InvokeSoundEffect(PlayerPackage.UIManager.exit, PlayerPackage.UIManager.sfxContext);
        }
    }

    private void OnDisable()
    {
        /* Decomission UI Steps Here. */
        UIRegisterData data = UIRegistry.GetRegisterData(gameObject);
        UIRegistry.SetRegisterData(ui: gameObject);
    }

    void IPointerEnterHandler.OnPointerEnter(PointerEventData eventData)
    {
        AmplifiEngine.Core.InvokeSoundEffect(PlayerPackage.UIManager.navigate, PlayerPackage.UIManager.sfxContext);
    }

    void IPointerExitHandler.OnPointerExit(PointerEventData eventData)
    {

    }

}
