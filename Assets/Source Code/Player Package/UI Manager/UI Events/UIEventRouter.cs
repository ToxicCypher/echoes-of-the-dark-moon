namespace TCG.UI
{

    using TCG.Game;
    using Amplifi;
    using TMPro;
    using UnityEngine;
    using UnityEngine.EventSystems;

    /* Attach this script to any events that need to capture UI input events. */

    public class UIEventRouter : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, ISubmitHandler, IPointerClickHandler
    {

        void IPointerEnterHandler.OnPointerEnter(PointerEventData eventData)
        {
            /* Base Logic. */
            TextMeshProUGUI temp;
            if (eventData.pointerEnter.gameObject.TryGetComponent<TextMeshProUGUI>(out temp)) { return; }
            AmplifiEngine.Core.InvokeSoundEffect(GlobalManager.UIManager.navigate, GlobalManager.UIManager.sfxContext);

            /* Route to UI. */
            StateLineage.GetCurrentState().OnPointerEnter(eventData);
        }

        void IPointerExitHandler.OnPointerExit(PointerEventData eventData)
        {
            /* Base Logic. */

            /* Route to UI. */
            StateLineage.GetCurrentState().OnPointerExit(eventData);
        }

        void IPointerClickHandler.OnPointerClick(PointerEventData eventData)
        {
            /* Base Logic. */
            if (GlobalManager.GameManager.GetGameState() == Game.State.Exiting) { return; }
            AmplifiEngine.Core.InvokeSoundEffect(GlobalManager.UIManager.select, GlobalManager.UIManager.sfxContext);

            /* Route to UI. */
            StateLineage.GetCurrentState().OnPointerClick(eventData);
        }

        void ISelectHandler.OnSelect(BaseEventData eventData)
        {
            /* Base Logic. */
            if (GlobalManager.GameManager.GetGameState() == Game.State.Exiting) { return; }
            AmplifiEngine.Core.InvokeSoundEffect(GlobalManager.UIManager.navigate, GlobalManager.UIManager.sfxContext);

            /* Route to UI. */
            StateLineage.GetCurrentState().OnSelect(eventData);
        }

        void ISubmitHandler.OnSubmit(BaseEventData eventData)
        {
            /* Base Logic. */
            if (GlobalManager.GameManager.GetGameState() == Game.State.Exiting) { return; }
            AmplifiEngine.Core.InvokeSoundEffect(GlobalManager.UIManager.select, GlobalManager.UIManager.sfxContext);

            /* Route to UI. */
            StateLineage.GetCurrentState().OnSubmit(eventData);
        }

    }
}