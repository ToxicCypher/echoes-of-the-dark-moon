using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using System;

public static class SceneTransitions
{
    public static IEnumerator SimpleFade(GameObject origin, Color from, Color to, float duration, Action callback, AnimationCurve curve = null)
    {
        /* Prepare Components. */
        GameObject obj = new GameObject("Transition");
        obj.transform.SetParent(origin.transform);
        Image image = obj.AddComponent<Image>();
        Canvas subcanvas = obj.AddComponent<Canvas>();
        RectTransform rect = obj.GetComponent<RectTransform>();

        /* SimmpleFade Setup. */
        SceneTransitionsUtils.InitializeCanvas(ref subcanvas);
        SceneTransitionsUtils.InitializeImage(image, from);
        SceneTransitionsUtils.InitializeRectTransform(rect);
        SceneTransitionsUtils.InitializeAnimationCurve(ref curve);

        /* Perform Transition. */
        float elapsed = 0;
        while (elapsed < duration)
        {
            image.color = Color.Lerp(from, to, curve.Evaluate(elapsed / duration));
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        /* Execute Callback. */
        GameObject.Destroy(obj);
        callback();
    }

}
