using Amplifi;
using UnityEngine;
using UnityEngine.InputSystem;

/*
 Will eventually need to deal with controller input for moving the cursor, but for now will be okay with just the mouse.
 */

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

    /* GFX Members */
    Vector3 pointerInitialPosition;

    private void OnEnable()
    {

    }

    private void Start()
    {
        /* Set starting position for pointer oscillation. */
        pointerInitialPosition = pointer.anchoredPosition;
    }


    private void Update()
    {
        /* Frame over frame tracking of current EventSystem focus. */
        //if (current != EventSystem.current.currentSelectedGameObject)
        //{
        //    current = EventSystemUtils.SetNextFocus(current);
        //    AmplifiEngine.Core.InvokeSoundEffect(PlayerPackage.UIManager.navigate, PlayerPackage.UIManager.sfxContext);
        //}

        AnimateCursor();
        cursor.transform.position = Vector3.Lerp(cursor.transform.position, Mouse.current.position.ReadValue(), cursorMoveSpeed * Time.unscaledDeltaTime);
    }

    private void AnimateCursor()
    {
        /* Cursor Animation. */
        float offset = Mathf.PingPong(Time.unscaledTime * pointerOscillationSpeed, 1f) * 2f - 1f;
        pointer.anchoredPosition = pointerInitialPosition + Vector3.up * (offset * 2);
    }
}