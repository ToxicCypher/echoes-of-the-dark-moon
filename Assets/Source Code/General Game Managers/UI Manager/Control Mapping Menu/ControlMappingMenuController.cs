using Amplifi;
using UnityEngine;
using UnityEngine.EventSystems;

public class ControlMappingMenuController : MonoBehaviour
{
    /* UI Focus Tracking */
    private GameObject current;

    private void OnEnable()
    {
        /* Comission UI Steps Here. */
        EventSystemUtils.SetFirstFocus(gameObject);

        /* Initial tracking of current EventSystem focus. */
        current = EventSystem.current.currentSelectedGameObject;
    }

    private void Update()
    {
        /* Check for input. */
        if (PlayerPackage.InputManager.GetButtonPress(InputType.Dash))
        {
            UIRegistry.Activate(PlayerPackage.UIManager.settingsMenu);
            AmplifiEngine.Core.InvokeSoundEffect(PlayerPackage.UIManager.exit, PlayerPackage.UIManager.sfxContext);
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
        /* Decomission UI Steps Here. */
        UIRegisterData data = UIRegistry.GetRegisterData(gameObject);
        UIRegistry.SetRegisterData(ui: gameObject);
    }
}
