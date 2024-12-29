using UnityEngine;
using UnityEngine.InputSystem;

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

}