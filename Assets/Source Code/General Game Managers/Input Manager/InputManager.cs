using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    private PlayerInputSystem input;

    [Header("Digital Cursor Configuration")]
    [Tooltip("Toggle the visibility of the devices cursor at run-time.")]
    [SerializeField] private bool lockCursor;
    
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
    private InputAction point;

    /* Developer Panel */
    private InputAction Debug;

    private void Update()
    {

    }

    private void Awake()
    {

        /* Lock the cursor the screen if specified. */
        if (lockCursor)
        {
            Cursor.lockState = CursorLockMode.Confined;
            Cursor.visible = false;
        }

        /* Initialize input system. */
        input = new PlayerInputSystem();

        /* Enable the input system we isntanced. */
        Enable();

        /* Player Control */
        move = input.Player.Move;
        look = input.Player.Look;
        slot1 = input.Player.Slot1;
        slot2 = input.Player.Slot2;
        slot3 = input.Player.Slot3;
        jump = input.Player.Jump;
        dash = input.Player.Dash;
        attack = input.Player.Attack;
        start = input.Player.Start;
        select = input.Player.Select;
        slot4 = input.Player.Slot4;
        slot5 = input.Player.Slot5;
        slot6 = input.Player.Slot6;

        /*UI Control*/
        point = input.UI.Point;

        /* Developer Panel */
        Debug = input.Player.Debug;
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

            /* Developer Panel */
            case InputType.Debug:
                return Debug.triggered;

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
            case InputType.Point:
                return point;

            default:
                throw new System.Exception($"InputType {input.ToString()} is not currently supported.");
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

    public PlayerInputSystem GetPlayerInputSystem()
    {
        return input;
    }

    public void Enable()
    {
        input.Enable();
    }

    public void Disable()
    {
        input.Disable();
    }
}
