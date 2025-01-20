namespace TCG.Temporal
{
    using System;
    using System.Collections.Generic;
    using UnityEngine;
    using UnityEngine.SceneManagement;
    using VDM;

    public class WeatherManager : MonoBehaviour
    {
        [Header("Weather Packets")]
        [SerializeField] private WeatherSystem clear;
        [SerializeField] private WeatherSystem raining;
        [SerializeField] private WeatherSystem storming;

        private WeatherSystem current;
        private WeatherSystem next;

        private List<WeatherSystem> weatherSystems;

        private void Awake()
        {
            /* Create iterable list of Weather Systems for use later. */
            weatherSystems = new List<WeatherSystem>();
            weatherSystems.Add(clear);
            weatherSystems.Add(raining);
            weatherSystems.Add(storming);
        }

        private void Start()
        {
            /* Determine Initial Weather Condition from Save Data. */
            TransitionWeatherSystem(WeatherConditionTranslator.StringToWeatherCondition(Vault.Data().currentWeatherCondition));

            /* Start is First Scene Start */
            SceneManager.sceneLoaded -= CalibrateOnSceneLoad; /* New Scene Start */
            SceneManager.sceneLoaded += CalibrateOnSceneLoad; /* New Scene Start */
            PlayerPackage.TemporalManager.ClockManager.onHourChangedWeatherCheck -= TransitionWeatherSystem; /* Mid Scene */
            PlayerPackage.TemporalManager.ClockManager.onHourChangedWeatherCheck += TransitionWeatherSystem; /* Mid Scene */
        }

        private void CalibrateOnSceneLoad(Scene scene, LoadSceneMode mode)
        {
            /* Determine Initial Weather Condition from Save Data. */
            TransitionWeatherSystem(WeatherConditionTranslator.StringToWeatherCondition(Vault.Data().currentWeatherCondition));
        }

        private void TransitionWeatherSystem(WeatherCondition? condition)
        {
            /* Determine next Weather System. */
            /* Retention check. */
            if (current != null)
            {
                if (MathUtils.IsInRange(current.retentionProbability))
                {
                    return;
                }
            }

            /* Check if this is the first transition. */
            if (condition != null && current == null)
            {
                MapWeatherSystem(condition);
                current = Instantiate(next);
                current.Spawn(parent: transform, immediate: true);
                return;
            }

            /* Probability selection. */
            condition = SelectWeatherSystem();

            /* Using selected condition, get related prefab. */
            MapWeatherSystem(condition);

            /* Check if same weather was selected. */
            if (current != null && current.condition == condition)
            {
                return;
            }

            /* If current is null, spawn immediate. */
            if (current == null)
            {
                current = Instantiate(next);
                current.Spawn(parent: transform, immediate: true);
            }
            /* Otherwise despawn current and load next. */
            else
            {
                current.Despawn();
                current = Instantiate(next);
                current.Spawn(parent: transform);
            }
        }

        private WeatherCondition SelectWeatherSystem()
        {
            System.Random random = new System.Random();

            if (current.rainingSelectionBias != 0)
            {
                if (random.Next(current.rainingSelectionBias) == 0)
                {
                    return WeatherCondition.Raining;
                }
            }

            else if (current.stormingSelectionBias != 0)
            {
                if (random.Next(current.stormingSelectionBias) == 0)
                {
                    return WeatherCondition.Storming;
                }
            }

            float total = 0;
            foreach (WeatherSystem system in weatherSystems)
            {
                total += system.selectionProbability;
            }
            float value = (float)(random.NextDouble() * total);
            foreach (WeatherSystem system in weatherSystems)
            {
                if (value < system.selectionProbability)
                {
                    return system.condition;
                }
                value -= system.selectionProbability;
            }

            throw new InvalidOperationException("Failed to select a Wather System. Check the probabilities, they need to add up to 100%.");
        }

        private void MapWeatherSystem(WeatherCondition? condition)
        {
            switch (condition)
            {
                case WeatherCondition.Clear:
                    next = clear;
                    break;
                case WeatherCondition.Raining:
                    next = raining;
                    break;
                case WeatherCondition.Storming:
                    next = storming;
                    break;
            }
        }

    }

}