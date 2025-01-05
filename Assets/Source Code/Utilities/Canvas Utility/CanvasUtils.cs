using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;

public static class CanvasUtils
{

    public static Vector2 GetMousePositionInScreenSpace(Canvas canvas)
    {
        /* Get current mouse position. */
        Vector3 mousePosition = Mouse.current.position.ReadValue();

        /* Convert screen position to UI position. */
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvas.transform as RectTransform,
            mousePosition,
            canvas.worldCamera,
            out Vector2 localPoint
        );

        /* Return result. */
        return localPoint;
    }

    public static InputSystemUIInputModule GetUIInputModule(Canvas canvas)
    {
        InputSystemUIInputModule module = canvas.GetComponentInChildren<InputSystemUIInputModule>();

        if (module == null)
        {
            throw new System.Exception($"Event Systems's InputSystemUIInputModule was not found on a child component of the {canvas.name} cavnas.");
        }

        return module;
    }

}