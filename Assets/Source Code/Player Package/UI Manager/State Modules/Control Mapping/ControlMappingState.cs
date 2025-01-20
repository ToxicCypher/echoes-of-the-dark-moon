namespace TCG.UI
{

    using TCG.Input;
    using Amplifi;
    using System;
    using System.Collections;
    using UnityEngine;
    using UnityEngine.InputSystem;
    using UnityEngine.EventSystems;

    [Serializable]
    public class ControlMappingState : BaseState
    {

        [Header("General Configuration")]
        [Tooltip("The GameObject housing the UI.")]
        [SerializeField] private GameObject userInterface;

        [Header("Event System Parameters")]
        [Tooltip("The first selected game object supplied to the Event System under certain conditions.")]
        [SerializeField] private GameObject firstSelected;

        public override void EnterState(StateManagerCore core)
        {
            /* Set Time Scale. */
            TimeUtils.SetTimeScale(0);

            /* Enable the UI. */
            userInterface.SetActive(true);

            /* Subscribe to Input Callbacks. */
            PlayerPackage.InputManager.Subscribe(OnDash, InputType.Dash, started: true);
        }

        public override void OnEnableState(StateManagerCore core)
        {
            /* Allow Event System Navigation. */
            EventSystem.current.sendNavigationEvents = true;
        }

        public override void UpdateState(StateManagerCore core)
        {

        }

        public override void LateUpdateState(StateManagerCore core)
        {

        }

        public override void FixedUpdateState(StateManagerCore core)
        {

        }

        public override void OnDisableState(StateManagerCore core)
        {
            /* Disable the UI. */
            userInterface.SetActive(false);

            /* Unsubscribe from Input Callbacks. */
            PlayerPackage.InputManager.Unsubscribe(OnDash, InputType.Dash);
        }

        public override void ExitState(StateManagerCore core)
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

        private void OnDash(InputAction.CallbackContext context)
        {
            AmplifiEngine.Core.InvokeSoundEffect(PlayerPackage.UIManager.exit, PlayerPackage.UIManager.sfxContext);
            PlayerPackage.UIManager.SwitchState(PlayerPackage.UIManager.Settings);
        }
    }

}