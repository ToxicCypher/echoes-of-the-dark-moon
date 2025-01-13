using UnityEngine.EventSystems;
using System.Collections.Generic;

namespace UserInterface
{
    public abstract class BaseState
    {

        /* Monobehaviour Functions */
        public abstract void OnEnableState(StateManagerCore core);

        public abstract void EnterState(StateManagerCore core);

        public abstract void ExitState(StateManagerCore core);

        public abstract void OnDisableState(StateManagerCore core);

        public abstract void UpdateState(StateManagerCore core);

        public abstract void LateUpdateState(StateManagerCore core);

        public abstract void FixedUpdateState(StateManagerCore core);

        /* Selectable Input Events */
        public abstract void OnPointerEnter(PointerEventData data);

        public abstract void OnPointerExit(PointerEventData data);

        public abstract void OnPointerClick(PointerEventData data);

        public abstract void OnSelect(BaseEventData data);

        public abstract void OnSubmit(BaseEventData data);

        /* Event System Tasks */
        public abstract System.Collections.IEnumerator SetSelectedElement(ControlScheme scheme);
    }
}
