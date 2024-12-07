using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeatherManager : MonoBehaviour
{
    //[Header("Weather Manager Configuration")]
    // try using scriptable object for a WeatherPacket object which contains all information and functions,
    // to manage a weather condition.
    // Spawn / delete a particle system, retain condition chance, chance to get the condition, prefabs, fog manip values, etc.

    private void Awake()
    {
        /* Each Hour Roll to Change the Weather. */
        GlobalObjectController.TemporalManager.ClockManager.onHourChanged += UpdateWeather;
    }

    public void UpdateWeather(int day)
    {
        //deal with WeatherPacket Scriptable Object here.
    }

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
