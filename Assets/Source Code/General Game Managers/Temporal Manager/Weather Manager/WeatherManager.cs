using UnityEngine;

public class WeatherManager : MonoBehaviour
{
    [Header("Weather Packets")]
    [SerializeField] private WeatherSystem rain;

    private WeatherCondition currentWeatherCondition;
    private WeatherSystem currentWeatherSystem;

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

    private void Update()
    {
        /* Debugging */
        if (GlobalObjectController.InputManager.GetTriggerInput(InputType.Jump))
        {
            currentWeatherSystem.Despawn();
        }
    }

    private void UpdateWeather(int day)
    {
        // just spawn rain for now. will eventually calculate random weather.
        currentWeatherSystem = Instantiate(rain);
        currentWeatherSystem.SpawnImmediate(parent: transform);
    }

}
