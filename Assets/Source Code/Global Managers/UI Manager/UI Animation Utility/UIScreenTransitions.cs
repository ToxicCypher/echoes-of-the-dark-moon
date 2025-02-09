using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using System;

public static class UIScreenTransitions
{
    public static IEnumerator Transition(GameObject origin, Color from, Color to, float duration, Action callback, AnimationCurve curve = null)
    {
        /* Create the Fade-able object. */
        GameObject obj = new GameObject("Fade");
        obj.transform.SetParent(origin.transform);
        Image image = obj.AddComponent<Image>();
        Canvas subcanvas = obj.AddComponent<Canvas>();
        RectTransform rect = obj.GetComponent<RectTransform>();

        /* Initializa Components. */
        InitializeCanvas(ref subcanvas);
        InitializeImage(image, from);
        InitializeRectTransform(rect);
        InitializeAnimationCurve(ref curve);

        /* Perform Fade. */
        float elapsed = 0;
        while (elapsed < duration)
        {
            image.color = Color.Lerp(from, to, curve.Evaluate(elapsed / duration));
            TimeUtils.GetDeltaTime(duration, ref elapsed);
            yield return null;
        }

        /* Execute Callback. */
        callback();
    }

    private static void InitializeRectTransform(RectTransform rect)
    {
        rect.sizeDelta = new Vector2(Screen.currentResolution.width, Screen.currentResolution.height);
        rect.anchoredPosition = new Vector2(0, 0);
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
    }

    private static void InitializeImage(Image image, Color from)
    {
        image.color = from;
    }

    private static void InitializeAnimationCurve(ref AnimationCurve curve)
    {
        if (curve == null)
        {
            curve = new AnimationCurve();
            curve.AddKey(new Keyframe(0f, 0f, 0f, 2f));
            curve.AddKey(new Keyframe(0.5f, 1f, 0f, 0f));
        }
    }

    private static void InitializeCanvas(ref Canvas subcanvas)
    {
        subcanvas.overrideSorting = true;
        subcanvas.sortingOrder = 1000;
        subcanvas.renderMode = RenderMode.ScreenSpaceOverlay;
    }
}
