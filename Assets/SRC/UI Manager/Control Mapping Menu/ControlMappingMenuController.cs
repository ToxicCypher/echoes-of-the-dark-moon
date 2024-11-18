using Amplifi;
using UnityEngine;
using UnityEngine.EventSystems;

public class ControlMappingMenuController : MonoBehaviour
{
    //[Header("Settings Components")]

    /* UI Focus Tracking */
    private GameObject current;

    private void OnEnable()
    {
        /* Comission UI Steps Here. */
        EventSystemUtils.SetFirstFocus(gameObject.scene.name);

        /* Initial tracking of current EventSystem focus. */
        current = EventSystem.current.currentSelectedGameObject;
    }

    private void Update()
    {
        // all commented out for testing.

        /* Check for input. */
        //if (GlobalObjectController.InputManager.GetButtonInput(InputType.DASH))
        //{
        //    UIRegistry.Activate(GlobalObjectController.UIManager.settingsMenu);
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
}
