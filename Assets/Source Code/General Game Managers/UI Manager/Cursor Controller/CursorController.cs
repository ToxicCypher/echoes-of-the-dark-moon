using UnityEngine;
using UnityEngine.InputSystem;

/* Obsolete, replaced with Virtual Mouse. */

public class CursorController : MonoBehaviour
{
    [Header("Cursor Configuration")]
    [Tooltip("RectTransform that follows the cursor.")]
    [SerializeField] private RectTransform cursor;
    [Tooltip("The pointer within the cursos.")]
    [SerializeField] private RectTransform pointer;
    [Tooltip("The speed at which the cursor will move to the current selection.")]
    [SerializeField] private float cursorMoveSpeed;
    [Tooltip("The speed at which the pointer will oscillate.")]
    [SerializeField] private float pointerOscillationSpeed;

    [Header("Gamepad Cursor Configuration")]
    [Tooltip("The speed at which the pointer will will move with the cursor.")]
    [SerializeField] private float cursorSensetivity;

    /* GFX Animation Members */
    Vector3 pointerInitialPosition;

    private void OnEnable()
    {
        /* Set Starting Positiong for Cursor Animations. */
        pointerInitialPosition = pointer.anchoredPosition;
    }

    private void Update()
    {
        AnimateCursor();
        MovePointer();
    }

    private void AnimateCursor()
    {
        /* Cursor Animation. */
        float offset = Mathf.PingPong(Time.unscaledTime * pointerOscillationSpeed, 1f) * 2f - 1f;
        pointer.anchoredPosition = pointerInitialPosition + Vector3.up * (offset * 2);
    }

    private void MovePointer()
    {
        if (PlayerPackage.InputManager.GetActiveControlScheme() == ControlScheme.Keyboard)
        {
            if (Mouse.current != null)
            {
                cursor.transform.position = Vector3.Lerp(cursor.transform.position, Mouse.current.position.ReadValue(), cursorMoveSpeed * Time.unscaledDeltaTime);
            }
        }
        else if (PlayerPackage.InputManager.GetActiveControlScheme() == ControlScheme.Controller)
        {
            if (Gamepad.current != null)
            {
                Vector2 position = new Vector2(cursor.transform.position.x, cursor.transform.position.y) + (Gamepad.current.leftStick.ReadValue() * cursorSensetivity);
                cursor.transform.position = Vector3.Lerp(cursor.transform.position, position, cursorMoveSpeed * Time.unscaledDeltaTime);
            }
        }
    }

}