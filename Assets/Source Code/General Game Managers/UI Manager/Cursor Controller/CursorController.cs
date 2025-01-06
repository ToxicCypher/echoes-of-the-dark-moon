using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/* Obsolete, replaced with Virtual Mouse. */

public class CursorController : MonoBehaviour
{
    [Header("Cursor Configuration")]
    [Tooltip("RectTransform that follows the hardware cursor.")]
    [SerializeField] private RectTransform cursor;

    private void OnEnable()
    {

    }

    private void Update()
    {
        // check if hardware mouse has moved. If it has, hide the software cursor and show the hardware cursor.
        // KEEP WATCHING VIDEO TUTORIAL. 
        // I WANT TO MOVE TOGGLE CURSOR LOGIC HERE.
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