namespace TCG.Input
{
    using System;
    using UnityEngine;
    using UnityEngine.InputSystem;

    public class InputManager : MonoBehaviour
    {

        [Header("General Configuration")]
        [Tooltip("The input action asset used in this game for detecting various player inputs.")]
        [SerializeField] private InputActionAsset asset;
        [Tooltip("The Player Input used to detect control scheme changes.")]
        [SerializeField] private PlayerInput input;

        /* Action Maps */
        private InputActionMap player;
        private InputActionMap ui;

        /* Player Control */
        private InputAction move;
        private InputAction look;
        private InputAction slot1;
        private InputAction slot2;
        private InputAction slot3;
        private InputAction jump;
        private InputAction dash;
        private InputAction attack;
        private InputAction start;
        private InputAction select;
        private InputAction slot4;
        private InputAction slot5;
        private InputAction slot6;

        /* UI Control */
        private InputAction navigate;
        private InputAction point;
        private InputAction leftClick;
        private InputAction rightClick;
        private InputAction submit;

        /* Developer Panel */
        private InputAction debug;

        private void Awake()
        {
            /* Initialize input system(s). */
            player = asset.FindActionMap("Player", true);
            ui = asset.FindActionMap("UI", true);

            /* Enable the input system(s) we isntanced. */
            EnablePlayerActionMap();
            EnableUIActionMap();

            /* Player Control */
            move = player.FindAction("Move", true);
            look = player.FindAction("Look", true);
            slot1 = player.FindAction("Slot1", true);
            slot2 = player.FindAction("Slot2", true);
            slot3 = player.FindAction("Slot3", true);
            jump = player.FindAction("Jump", true);
            dash = player.FindAction("Dash", true);
            attack = player.FindAction("Attack", true);
            start = player.FindAction("Start", true);
            select = player.FindAction("Select", true);
            slot4 = player.FindAction("Slot4", true);
            slot5 = player.FindAction("Slot5", true);
            slot6 = player.FindAction("Slot6", true);

            /*UI Control*/
            navigate = ui.FindAction("Navigate", true);
            point = ui.FindAction("Point", true);
            leftClick = ui.FindAction("LeftClick", true);
            rightClick = ui.FindAction("RightClick", true);
            submit = ui.FindAction("Submit", true);

            /* Developer Panel */
            debug = player.FindAction("Debug", true);
        }

        public bool GetButtonPress(InputType input)
        {
            switch (input)
            {
                /* Player Control */
                case InputType.Slot1:
                    return slot1.triggered;
                case InputType.Slot2:
                    return slot2.triggered;
                case InputType.Jump:
                    return jump.triggered;
                case InputType.Dash:
                    return dash.triggered;
                case InputType.Attack:
                    return attack.triggered;
                case InputType.Slot3:
                    return slot3.triggered;
                case InputType.Start:
                    return start.triggered;
                case InputType.Select:
                    return select.triggered;
                case InputType.Slot4:
                    return slot4.triggered;
                case InputType.Slot5:
                    return slot5.triggered;

                /*UI Control*/
                case InputType.Navigate:
                    return navigate.triggered;
                case InputType.Point:
                    return point.triggered;
                case InputType.LeftClick:
                    return leftClick.triggered;
                case InputType.RightClick:
                    return rightClick.triggered;
                case InputType.Submit:
                    return submit.triggered;

                /* Developer Panel */
                case InputType.Debug:
                    return debug.triggered;

                default:
                    throw new System.Exception($"InputType {input.ToString()} is not currently supported.");
            }
        }

        private InputAction GetAction(InputType input)
        {
            switch (input)
            {
                /* Player Control */
                case InputType.Move:
                    return move;
                case InputType.Look:
                    return look;
                case InputType.Slot1:
                    return slot1;
                case InputType.Slot2:
                    return slot2;
                case InputType.Jump:
                    return jump;
                case InputType.Dash:
                    return dash;
                case InputType.Attack:
                    return attack;
                case InputType.Slot3:
                    return slot3;
                case InputType.Start:
                    return start;
                case InputType.Select:
                    return select;
                case InputType.Slot4:
                    return slot4;
                case InputType.Slot5:
                    return slot5;
                case InputType.Slot6:
                    return slot6;

                /*UI Control*/
                case InputType.Navigate:
                    return navigate;
                case InputType.Point:
                    return point;
                case InputType.LeftClick:
                    return leftClick;
                case InputType.RightClick:
                    return rightClick;
                case InputType.Submit:
                    return submit;

                /* Developer Panel */
                case InputType.Debug:
                    return debug;

                default:
                    throw new Exception($"InputType {input.ToString()} is not currently supported.");
            }
        }

        public void Subscribe(Action<InputAction.CallbackContext> function, InputType input, bool performed = false, bool started = false, bool canceled = false)
        {
            InputAction action = GetAction(input);
            Unsubscribe(function, input, action);
            if (performed)
            {
                action.performed += function;
            }
            if (started)
            {
                action.started += function;
            }
            if (canceled)
            {
                action.canceled += function;
            }
        }

        public void Unsubscribe(Action<InputAction.CallbackContext> function, InputType input, InputAction action = null)
        {
            if (action == null)
            {
                action = GetAction(input);
            }
            action.performed -= function;
            action.started -= function;
            action.canceled -= function;
        }

        public InputActionMap GetPlayerActionMap()
        {
            return player;
        }

        public void EnablePlayerActionMap()
        {
            player.Enable();
        }

        public void DisablePlayerActionMap()
        {
            player.Disable();
        }

        public InputActionMap GetUIActionMap()
        {
            return ui;
        }

        public void EnableUIActionMap()
        {
            ui.Enable();
        }

        public void DisableUIActionMap()
        {
            ui.Disable();
        }

        public PlayerInput GetPlayerInputComponent()
        {
            return input;
        }

        public ControlScheme GetActiveControlScheme()
        {
            string scheme = input.currentControlScheme;
            ControlScheme active = ControlSchemeUtils.StringToControlScheme(scheme);
            return active;
        }
    }

}