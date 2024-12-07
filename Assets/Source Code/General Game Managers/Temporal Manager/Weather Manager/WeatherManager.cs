using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeatherManager : MonoBehaviour
{
    //[Header("Weather Manager Configuration")]

    public IEnumerator UpdateEnvironmentFogStartDistance(float target, float duration)
    {
        float current = RenderSettings.fogStartDistance;
        float elapsed = 0;
        while (elapsed < duration)
        {
            RenderSettings.fogStartDistance = Mathf.Lerp(current, target, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        RenderSettings.fogStartDistance = target;
    }

    public IEnumerator UpdateEnvironmentFogEndDistance(float target, float duration)
    {
        float current = RenderSettings.fogEndDistance;
        float elapsed = 0;
        while (elapsed < duration)
        {
            RenderSettings.fogEndDistance = Mathf.Lerp(current, target, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        RenderSettings.fogEndDistance = target;
    }

}
