using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public static class UIColorShift
{

    public static IEnumerator ColorShiftImage(Image image, float duration, AnimationCurve curve, Color initial, List<Color> targets, bool repeat = false)
    {
        duration /= targets.Count;
        image.color = initial;
        Color next = Color.white;
        float elapsed;
        do
        {
            foreach (var target in targets)
            {
                next = target;
                elapsed = 0;
                while (elapsed < duration)
                {
                    Color current = Color.Lerp(initial, next, curve.Evaluate(elapsed / duration));
                    image.color = current;
                    elapsed += Time.unscaledDeltaTime;
                    yield return null;
                }
                image.color = target;
            }
            if (repeat)
            {
                elapsed = 0;
                while (elapsed < duration)
                {
                    Color current = Color.Lerp(next, initial, curve.Evaluate(elapsed / duration));
                    image.color = current;
                    elapsed += Time.unscaledDeltaTime;
                    yield return null;
                }
            }
        } while (repeat);
    }

    public static IEnumerator ColorShiftText(Text text, float duration, AnimationCurve curve, Color initial, List<Color> targets, bool repeat = false)
    {
        duration /= targets.Count;
        text.color = initial;
        Color next = Color.white;
        float elapsed;
        do
        {
            foreach (var target in targets)
            {
                next = target;
                elapsed = 0;
                while (elapsed < duration)
                {
                    Color current = Color.Lerp(initial, next, curve.Evaluate(elapsed / duration));
                    text.color = current;
                    elapsed += Time.unscaledDeltaTime;
                    yield return null;
                }
                text.color = target;
            }
            if (repeat)
            {
                elapsed = 0;
                while (elapsed < duration)
                {
                    Color current = Color.Lerp(next, initial, curve.Evaluate(elapsed / duration));
                    text.color = current;
                    elapsed += Time.unscaledDeltaTime;
                    yield return null;
                }
            }
        } while (repeat);
    }

    public static IEnumerator ColorShiftTMProText(TextMeshProUGUI text, float duration, AnimationCurve curve, Color initial, List<Color> targets, bool repeat = false)
    {
        duration /= targets.Count;
        text.color = initial;
        Color next = Color.white;
        float elapsed;
        do
        {
            foreach (var target in targets)
            {
                next = target;
                elapsed = 0;
                while (elapsed < duration)
                {
                    Color current = Color.Lerp(initial, next, curve.Evaluate(elapsed / duration));
                    text.color = current;
                    elapsed += Time.unscaledDeltaTime;
                    yield return null;
                }
                text.color = target;
            }
            if (repeat)
            {
                elapsed = 0;
                while (elapsed < duration)
                {
                    Color current = Color.Lerp(next, initial, curve.Evaluate(elapsed / duration));
                    text.color = current;
                    elapsed += Time.unscaledDeltaTime;
                    yield return null;
                }
            }
        } while (repeat);
    }

    public static IEnumerator ColorShiftCamera(Camera camera, float duration, AnimationCurve curve, Color initial, List<Color> targets, bool repeat = false)
    {
        duration /= targets.Count;
        camera.backgroundColor = initial;
        Color next = Color.white;
        Color current = initial;
        float elapsed;
        do
        {
            foreach (var target in targets)
            {
                next = target;
                elapsed = 0;
                while (elapsed < duration)
                {
                    current = Color.Lerp(current, next, curve.Evaluate(elapsed / duration));
                    camera.backgroundColor = current;
                    elapsed += Time.unscaledDeltaTime;
                    yield return null;
                }
                camera.backgroundColor = target;
            }
            if (repeat)
            {
                elapsed = 0;
                while (elapsed < duration)
                {
                    current = Color.Lerp(next, initial, curve.Evaluate(elapsed / duration));
                    camera.backgroundColor = current;
                    elapsed += Time.unscaledDeltaTime;
                    yield return null;
                }
            }
        } while (repeat);
    }
}
