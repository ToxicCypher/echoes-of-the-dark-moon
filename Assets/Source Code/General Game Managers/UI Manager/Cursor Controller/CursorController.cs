using UnityEngine;
using UnityEngine.InputSystem;

/* Obsolete, replaced with Virtual Mouse. */

public class CursorController : MonoBehaviour
{
    [Header("Cursor Configuration")]
    [Tooltip("RectTransform that follows the cursor.")]
    [SerializeField] private RectTransform cursor;


    private void OnEnable()
    {
    }

    private void Update()
    {
        //MovePointer();
    }

    private void MovePointer()
    {
        // i should try getting the scheme change callback working isntead. this is just extra computation.
        //if (PlayerPackage.InputManager.GetActiveControlScheme() == ControlScheme.Keyboard)
        //{
            //if (Mouse.current != null)
            //{
            //    cursor.transform.position = Vector3.Lerp(cursor.transform.position, Mouse.current.position.ReadValue(), 20 * Time.unscaledDeltaTime);
            //}
        //}
    }

}