namespace TCG.UI
{

    using TCG.Input;
    using Amplifi;
    using System;
    using System.Collections;
    using UnityEngine;
    using UnityEngine.EventSystems;
    using UnityEngine.InputSystem;

    [Serializable]
    public class InventoryState : BaseState
    {
        [Header("General Configuration")]
        [Tooltip("The GameObject housing the UI.")]
        [SerializeField] private GameObject userInterface;

        [Header("Event System Parameters")]
        [Tooltip("The first selected game object supplied to the Event System under certain conditions.")]
        [SerializeField] private GameObject firstSelected;

        public override void EnterState(UIStateManager core)
        {
            /* Set Game State */
            GlobalManager.GameManager.SwitchState(GlobalManager.GameManager.Inventory);

            /* Set Time Scale. */
            TimeUtils.SetTimeScale(1);

            /* Enable the UI */
            userInterface.SetActive(true);

            /* Subscribe to Input Callbacks. */
            GlobalManager.InputManager.Subscribe(OnStart, InputType.Start, started: true);
            GlobalManager.InputManager.Subscribe(OnDash, InputType.Dash, started: true);
        }

        public override void OnEnableState(UIStateManager core)
        {
            /* Allow Event System Navigation. */
            EventSystem.current.sendNavigationEvents = true;
        }

        public override void UpdateState(UIStateManager core)
        {

        }

        public override void LateUpdateState(UIStateManager core)
        {

        }

        public override void FixedUpdateState(UIStateManager core)
        {

        }

        public override void OnDisableState(UIStateManager core)
        {
            /* Disable the UI. */
            userInterface.SetActive(false);

            /* Unsubscribe from Input Callbacks. */
            GlobalManager.InputManager.Subscribe(OnStart, InputType.Start);
            GlobalManager.InputManager.Subscribe(OnDash, InputType.Dash);
        }

        public override void ExitState(UIStateManager core)
        {
            /* Reset Event System. */
            EventSystem.current.SetSelectedGameObject(null);
        }

        public override void OnPointerEnter(PointerEventData data)
        {

        }

        public override void OnPointerExit(PointerEventData data)
        {

        }

        public override void OnPointerClick(PointerEventData data)
        {

        }

        public override void OnSelect(BaseEventData data)
        {

        }

        public override void OnSubmit(BaseEventData data)
        {

        }

        public override IEnumerator SetSelectedElement(ControlScheme scheme)
        {
            /* Wait for a frame to update EventSystem. */
            yield return new WaitForEndOfFrame();

            if (scheme == ControlScheme.Controller)
            {
                EventSystem.current.SetSelectedGameObject(firstSelected);
            }
            else if (scheme == ControlScheme.Keyboard)
            {
                EventSystem.current.SetSelectedGameObject(null);
            }
        }

        private void OnStart(InputAction.CallbackContext context)
        {
            AmplifiEngine.Core.InvokeSoundEffect(GlobalManager.UIManager.exit, GlobalManager.UIManager.sfxContext);
            GlobalManager.UIManager.SwitchState(GlobalManager.UIManager.HUD);
        }

        private void OnDash(InputAction.CallbackContext context)
        {
            AmplifiEngine.Core.InvokeSoundEffect(GlobalManager.UIManager.exit, GlobalManager.UIManager.sfxContext);
            GlobalManager.UIManager.SwitchState(GlobalManager.UIManager.HUD);
        }

    }

}