using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeatherManager : MonoBehaviour
{
    //[Header("Weather Manager Configuration")]
    // try using scriptable object for a WeatherPacket object which contains all information and functions,
    // to manage a weather condition.
    // Spawn / delete a particle system, retain condition chance, chance to get the condition, prefabs, fog manip values, etc.
    // Current weather should be stored in save data so if exit game and come back, the weather is the same.
    
    // Here i would serialize each WeatherPacket.
    // Here i would be randomly selecting a weather type when updating weather.
    // get chance weight from each SO and randomly select the weather.                                                                                                                                       

    private void Awake()
    {
        /* Each Hour Roll to Change the Weather. */
        GlobalObjectController.TemporalManager.ClockManager.onHourChanged += UpdateWeather;
    }

    private void UpdateWeather(int day)
    {
        //deal with WeatherPacket Scriptable Object here.
    }

    private IEnumerator UpdateEnvironmentFogStartDistance(float target, float duration)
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

    private IEnumerator UpdateEnvironmentFogEndDistance(float target, float duration)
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
