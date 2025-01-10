using Amplifi;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

/* Routes all UI events to current active UI. */

public class UIEventHandler: MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, ISubmitHandler, IPointerClickHandler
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

    /* OnPointerClick */
    void IPointerClickHandler.OnPointerClick(PointerEventData eventData)
    {
        /* Base Logic. */
        if (PlayerPackage.GameManager.GetGameState() == GameState.ExitGame) { return; }
        AmplifiEngine.Core.InvokeSoundEffect(PlayerPackage.UIManager.select, PlayerPackage.UIManager.sfxContext);

        /* Route to UI. */
        UIRegistry.GetCurrentUI().GetComponent<IUserInterface>().OnPointerClick(eventData);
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

    /* OnSubmit */
    void ISubmitHandler.OnSubmit(BaseEventData eventData)
    {
        /* Base Logic. */
        if (PlayerPackage.GameManager.GetGameState() == GameState.ExitGame) { return; }
        AmplifiEngine.Core.InvokeSoundEffect(PlayerPackage.UIManager.select, PlayerPackage.UIManager.sfxContext);

        /* Route to UI. */
        UIRegistry.GetCurrentUI().GetComponent<IUserInterface>().OnSubmit(eventData);
    }


}