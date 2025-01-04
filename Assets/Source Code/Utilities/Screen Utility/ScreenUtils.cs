using UnityEngine;

public static class ScreenUtils
{

    public static Vector2 GetCenterOfScreenCoordinates()
    {
        float x = Screen.width * 0.5f;
        float y = Screen.height * 0.5f;
        return new Vector2(x, y);
    }

}