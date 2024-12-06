using UnityEngine;
using System.Collections;
using System;
using VDM;

public static class TimeUtils
{
    public static void SetTimeScale(float scale)
    {
        Time.timeScale = scale;
    }

    public static IEnumerator GenericTimer(float duration, System.Action<bool> callback)
    {
        yield return new WaitForSeconds(duration);
        callback(true);
    }
}
