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
            AmplifiEngine.Core.InvokeSoundEffect(PlayerPackage.UIManager.navigate, PlayerPackage.UIManager.sfxContext);

            /* Route to UI. */
            StateLineage.currentState.OnPointerEnter(eventData);
        }

        void IPointerExitHandler.OnPointerExit(PointerEventData eventData)
        {
            /* Base Logic. */

            /* Route to UI. */
            StateLineage.currentState.OnPointerExit(eventData);
        }

        void IPointerClickHandler.OnPointerClick(PointerEventData eventData)
        {
            /* Base Logic. */
            if (PlayerPackage.GameManager.GetGameState() == Game.State.Exiting) { return; }
            AmplifiEngine.Core.InvokeSoundEffect(PlayerPackage.UIManager.select, PlayerPackage.UIManager.sfxContext);

            /* Route to UI. */
            StateLineage.currentState.OnPointerClick(eventData);
        }

        void ISelectHandler.OnSelect(BaseEventData eventData)
        {
            /* Base Logic. */
            if (PlayerPackage.GameManager.GetGameState() == Game.State.Exiting) { return; }
            AmplifiEngine.Core.InvokeSoundEffect(PlayerPackage.UIManager.navigate, PlayerPackage.UIManager.sfxContext);

            /* Route to UI. */
            StateLineage.currentState.OnSelect(eventData);
        }

        void ISubmitHandler.OnSubmit(BaseEventData eventData)
        {
            /* Base Logic. */
            if (PlayerPackage.GameManager.GetGameState() == Game.State.Exiting) { return; }
            AmplifiEngine.Core.InvokeSoundEffect(PlayerPackage.UIManager.select, PlayerPackage.UIManager.sfxContext);

            /* Route to UI. */
            StateLineage.currentState.OnSubmit(eventData);
        }

    }
}