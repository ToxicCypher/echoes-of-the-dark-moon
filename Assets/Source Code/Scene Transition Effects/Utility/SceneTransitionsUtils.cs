/* This class contains a series of Scene Transiton Effect utility scripts. */

using UnityEngine;
using UnityEngine.UI;

public static class SceneTransitionsUtils
{
    public static void InitializeRectTransform(RectTransform rect)
    {
        rect.sizeDelta = new Vector2(Screen.currentResolution.width, Screen.currentResolution.height);
        rect.anchoredPosition = new Vector2(0, 0);
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
    }

    public static void InitializeImage(Image image, Color from)
    {
        image.color = from;
    }

    public static void InitializeAnimationCurve(ref AnimationCurve curve)
    {
        if (curve == null)
        {
            curve = new AnimationCurve();
            curve.AddKey(new Keyframe(0f, 0f, 0f, 2f));
            curve.AddKey(new Keyframe(0.5f, 1f, 0f, 0f));
        }
    }

    public static void InitializeCanvas(ref Canvas subcanvas)
    {
        subcanvas.overrideSorting = true;
        subcanvas.sortingOrder = 1000;
    }

}