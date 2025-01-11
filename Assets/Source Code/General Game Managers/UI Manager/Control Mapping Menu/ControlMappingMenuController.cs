using Amplifi;
using UnityEngine;
using UnityEngine.EventSystems;

public class ControlMappingMenuController : MonoBehaviour, IUserInterface
{

    /* TODO
     * When selecting input, you should not be able to exit the current settings menu.
     * Update the input prompt.
     */

    private void Start()
    {
        /* Subscribe to delegates. */
        CursorController.onUsingControllerInUI = RestoreFirstSelected;
        CursorController.onUsingControllerInUI += RestoreFirstSelected;
        CursorController.onUsingMouseInUI -= DeselectCurrentElement;
        CursorController.onUsingMouseInUI += DeselectCurrentElement;
    }

    private void OnEnable()
    {
        EventSystem.current.sendNavigationEvents = true;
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

    void RestoreFirstSelected()
    {
        EventSystem.current.SetSelectedGameObject(EventSystem.current.firstSelectedGameObject);
    }

    void DeselectCurrentElement()
    {
        EventSystem.current.SetSelectedGameObject(null);
    }

    public void OnPointerEnter(PointerEventData data)
    {

    }

    public void OnPointerExit(PointerEventData data)
    {

    }

    public void OnPointerClick(PointerEventData data)
    {

    }

    public void OnSelect(BaseEventData data)
    {

    }

    public void OnSubmit(BaseEventData data)
    {

    }

}
