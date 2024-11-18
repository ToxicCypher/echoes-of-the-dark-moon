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
    private InputAction interact;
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
        move = actions.FindAction(InputType.MOVE.ToString(), throwIfNotFound: true);
        look = actions.FindAction(InputType.LOOK.ToString(), throwIfNotFound: true);
        slot1 = actions.FindAction(InputType.SLOT1.ToString(), throwIfNotFound: false); /* Set to true when defined for all control schemes */
        slot2 = actions.FindAction(InputType.SLOT2.ToString(), throwIfNotFound: false); /* Set to true when defined for all control schemes */
        slot3 = actions.FindAction(InputType.SLOT3.ToString(), throwIfNotFound: false); /* Set to true when defined for all control schemes */
        interact = actions.FindAction(InputType.INTERACT.ToString(), throwIfNotFound: true);
        dodge = actions.FindAction(InputType.DASH.ToString(), throwIfNotFound: true);
        attack = actions.FindAction(InputType.ATTACK.ToString(), throwIfNotFound: true);
        start = actions.FindAction(InputType.START.ToString(), throwIfNotFound: true);
        select = actions.FindAction(InputType.SELECT.ToString(), throwIfNotFound: true);
        slot4 = actions.FindAction(InputType.SLOT4.ToString(), throwIfNotFound: false); /* Set to true when defined for all control schemes */
        slot5 = actions.FindAction(InputType.SLOT5.ToString(), throwIfNotFound: false); /* Set to true when defined for all control schemes */
        slot6 = actions.FindAction(InputType.SLOT6.ToString(), throwIfNotFound: false); /* Set to true when defined for all control schemes */
    }

    public Vector2 GetDirectionalInput(InputType input)
    {
        switch (input)
        {
            case InputType.MOVE:
                return move.ReadValue<Vector2>();
            case InputType.LOOK:
                return look.ReadValue<Vector2>();
            case InputType.SLOT6:
                return slot6.ReadValue<Vector2>();
            default:
                throw new System.Exception($"InputType {input.ToString()} is not currently supported.");
        }
    }

    public bool GetButtonInput(InputType input)
    {
        switch (input)
        {
            case InputType.SLOT1:
                return slot1.triggered;
            case InputType.SLOT2:
                return slot2.triggered;
            case InputType.INTERACT:
                return interact.triggered;
            case InputType.DASH:
                return dodge.triggered;
            case InputType.ATTACK:
                return attack.triggered;
            case InputType.SLOT3:
                return slot3.triggered;
            case InputType.START:
                return start.triggered;
            case InputType.SELECT:
                return select.triggered;
            case InputType.SLOT4:
                return slot4.triggered;
            case InputType.SLOT5:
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
