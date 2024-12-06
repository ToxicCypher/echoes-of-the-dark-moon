using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    [Header("Input Action Asset")]
    [Tooltip("Provides a series of controls that will be ingested by the input manager for downstream usage.")]
    [SerializeField] private InputActionAsset actions;

    /* Input Action Containers */
    private InputAction move;
    private InputAction look;
    private InputAction slot1;
    private InputAction slot2;
    private InputAction slot3;
    private InputAction jump;
    private InputAction dodge;
    private InputAction attack;
    private InputAction start;
    private InputAction select;
    private InputAction slot4;
    private InputAction slot5;
    private InputAction slot6;

    private void Awake()
    {
        Cursor.lockState = CursorLockMode.Locked;
        move = actions.FindAction(InputType.Move.ToString(), throwIfNotFound: true);
        look = actions.FindAction(InputType.Look.ToString(), throwIfNotFound: true);
        slot1 = actions.FindAction(InputType.Slot1.ToString(), throwIfNotFound: false); /* Set to true when defined for all control schemes */
        slot2 = actions.FindAction(InputType.Slot2.ToString(), throwIfNotFound: false); /* Set to true when defined for all control schemes */
        slot3 = actions.FindAction(InputType.Slot3.ToString(), throwIfNotFound: false); /* Set to true when defined for all control schemes */
        jump = actions.FindAction(InputType.Jump.ToString(), throwIfNotFound: true);
        dodge = actions.FindAction(InputType.Dash.ToString(), throwIfNotFound: true);
        attack = actions.FindAction(InputType.Attack.ToString(), throwIfNotFound: true);
        start = actions.FindAction(InputType.Start.ToString(), throwIfNotFound: true);
        select = actions.FindAction(InputType.Select.ToString(), throwIfNotFound: true);
        slot4 = actions.FindAction(InputType.Slot4.ToString(), throwIfNotFound: false); /* Set to true when defined for all control schemes */
        slot5 = actions.FindAction(InputType.Slot5.ToString(), throwIfNotFound: false); /* Set to true when defined for all control schemes */
        slot6 = actions.FindAction(InputType.Slot6.ToString(), throwIfNotFound: false); /* Set to true when defined for all control schemes */
    }

    public Vector2 GetDirectionalInput(InputType input)
    {
        switch (input)
        {
            case InputType.Move:
                return move.ReadValue<Vector2>();
            case InputType.Look:
                return look.ReadValue<Vector2>();
            case InputType.Slot6:
                return slot6.ReadValue<Vector2>();
            default:
                throw new System.Exception($"InputType {input.ToString()} is not currently supported.");
        }
    }

    public bool GetTriggerInput(InputType input)
    {
        switch (input)
        {
            case InputType.Slot1:
                return slot1.triggered;
            case InputType.Slot2:
                return slot2.triggered;
            case InputType.Jump:
                return jump.triggered;
            case InputType.Dash:
                return dodge.triggered;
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
            default:
                throw new System.Exception($"InputType {input.ToString()} is not currently supported.");
        }
    }

    public InputActionAsset GetActiveInputActionAsset()
    {
        return actions;
    }

    public void SetActiveInputActionAsset(InputActionAsset asset)
    {
        actions = asset;
    }
}
