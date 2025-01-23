namespace TCG.UI
{

    using TCG.Input;
    using UnityEngine.EventSystems;
    
    public abstract class BaseState
    {

        /* Monobehaviour Functions */
        public abstract void OnEnableState(UIStateManager core);

        public abstract void EnterState(UIStateManager core);

        public abstract void ExitState(UIStateManager core);

        public abstract void OnDisableState(UIStateManager core);

        public abstract void UpdateState(UIStateManager core);

        public abstract void LateUpdateState(UIStateManager core);

        public abstract void FixedUpdateState(UIStateManager core);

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
