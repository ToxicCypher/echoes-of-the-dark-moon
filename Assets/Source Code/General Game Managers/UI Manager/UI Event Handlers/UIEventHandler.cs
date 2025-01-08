using Amplifi;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

/* Routes all UI events to current active UI. */

public class UIEventHandler: MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, ISelectHandler
{

    /* OnPointerEnter */
    void IPointerEnterHandler.OnPointerEnter(PointerEventData eventData)
    {
        /* Base Logic. */
        TextMeshProUGUI temp;
        if (eventData.pointerEnter.gameObject.TryGetComponent<TextMeshProUGUI>(out temp)) { return; }
        AmplifiEngine.Core.InvokeSoundEffect(PlayerPackage.UIManager.navigate, PlayerPackage.UIManager.sfxContext);

        /* Route to UI. */
        UIRegistry.GetCurrentUI().GetComponent<IUserInterface>().OnPointerEnter(eventData);
    }

    /* OnPointerExit */
    void IPointerExitHandler.OnPointerExit(PointerEventData eventData)
    {
        /* Base Logic. */

        /* Route to UI. */
        UIRegistry.GetCurrentUI().GetComponent<IUserInterface>().OnPointerExit(eventData);
    }

    /* OnSelect */
    void ISelectHandler.OnSelect(BaseEventData eventData)
    {
        /* Base Logic. */
        if (PlayerPackage.GameManager.GetGameState() == GameState.ExitGame) { return; }
        AmplifiEngine.Core.InvokeSoundEffect(PlayerPackage.UIManager.navigate, PlayerPackage.UIManager.sfxContext);

        /* Route to UI. */
        UIRegistry.GetCurrentUI().GetComponent<IUserInterface>().OnSelect(eventData);
    }

}