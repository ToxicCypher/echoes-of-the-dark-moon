using UnityEngine;
using System.Collections;

public static class TimeUtils
{
    public static void SetTimeScale(float scale)
    {
        Time.timeScale = scale;
    }

    public static float GetUnscaledDeltaTime(float duration, ref float elapsed)
    {
        elapsed += Time.unscaledDeltaTime;
        float time = Mathf.Clamp01(elapsed / duration);
        return time;
    }

    public static float GetDeltaTime(float duration, ref float elapsed)
    {
        elapsed += Time.deltaTime;
        float time = Mathf.Clamp01(elapsed / duration);
        return time;
    }

    public static float GetDynamicDeltaTime(float duration, ref float elapsed)
    {
        if (Time.timeScale == 0)
        {
            elapsed += Time.unscaledDeltaTime;
        }
        else
        {
            elapsed += Time.deltaTime;
        }
        float time = Mathf.Clamp01(elapsed / duration);
        return time;
    }

    public static IEnumerator GenericTimer(float duration, System.Action callback)
    {
        yield return new WaitForSecondsRealtime(duration);
        callback();
    }

    public static IEnumerator TimeToLive(GameObject target, float duration)
    {
        yield return new WaitForSecondsRealtime(duration + 10.0f);
        GameObject.Destroy(target);
    }

}
