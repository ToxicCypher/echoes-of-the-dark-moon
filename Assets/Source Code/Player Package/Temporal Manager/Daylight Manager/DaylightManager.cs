namespace TCG.Temporal
{
    using System.Collections;
    using System.Collections.Generic;
    using UnityEngine;
    using VDM;
    using UnityEngine.SceneManagement;

    /// <summary>
    /// Manages ambient lighting transitions based on the current time of day.
    /// Updates environmental properties such as camera background color, 
    /// ambient lighting, and fog color, ensuring smooth transitions between 
    /// predefined color sets for Dawn, Morning, Afternoon, Evening, Dusk, and Night.
    /// </summary>
    public class DaylightManager : MonoBehaviour
    {
        [Header("Daylight Colors")]
        [Tooltip("List of Colors representing the ambient light when TimeOfDay.Dawn.")]
        [SerializeField] private List<Color> dawnColors;
        [Tooltip("List of Colors representing the ambient light when TimeOfDay.Morning.")]
        [SerializeField] private List<Color> morningColors;
        [Tooltip("List of Colors representing the ambient light when TimeOfDay.Afternoon.")]
        [SerializeField] private List<Color> afternoonColors;
        [Tooltip("List of Colors representing the ambient light when TimeOfDay.Evening.")]
        [SerializeField] private List<Color> eveningColors;
        [Tooltip("List of Colors representing the ambient light when TimeOfDay.Dusk.")]
        [SerializeField] private List<Color> duskColors;
        [Tooltip("List of Colors representing the ambient light when TimeOfDay.Night.")]
        [SerializeField] private List<Color> nightColors;

        [Header("Update Speed")]
        [Tooltip("Length of time in seconds it takes to transition daylight colors.")]
        [SerializeField] private float duration;

        /* Track coroutine activity. */
        private List<Coroutine> coroutines = new List<Coroutine>();

        private Color current;

        private void Awake()
        {
            /* Start is First Scene Start */
            SceneManager.sceneLoaded -= CalibrateOnSceneLoad; /* New Scene Start */
            SceneManager.sceneLoaded += CalibrateOnSceneLoad; /* New Scene Start */
            PlayerPackage.TemporalManager.ClockManager.onTimeOfDayChanged -= UpdateDaylight; /* Mid Scene */
            PlayerPackage.TemporalManager.ClockManager.onTimeOfDayChanged += UpdateDaylight; /* Mid Scene */
        }

        private void Start()
        {
            /* Determine Initial Time of Day from Save Data. */
            UpdateDaylight(TimeOfDayTranslator.StringToTimeOfDay(Vault.Data().currentTimeOfDay), immediate: true);
        }

        private void CalibrateOnSceneLoad(Scene scene, LoadSceneMode mode)
        {
            /* Determine Initial Time of Day from Save Data. */
            UpdateDaylight(TimeOfDayTranslator.StringToTimeOfDay(Vault.Data().currentTimeOfDay), immediate: true, preserve: true);
        }

        private void UpdateDaylight(TimeOfDay tod, bool immediate = false, bool preserve = false)
        {
            /* Kill Active Coroutines. */
            if (coroutines.Count > 0)
            {
                foreach (Coroutine coroutine in coroutines)
                {
                    if (coroutine != null)
                    {
                        StopCoroutine(coroutine);
                    }
                }
                coroutines.Clear();
            }

            List<Color> selected = new List<Color>();

            /* Determine Colors to use Based on Time Of Day. */
            switch (tod)
            {
                case TimeOfDay.Dawn:
                    selected = dawnColors;
                    break;
                case TimeOfDay.Morning:
                    selected = morningColors;
                    break;
                case TimeOfDay.Afternoon:
                    selected = afternoonColors;
                    break;
                case TimeOfDay.Evening:
                    selected = eveningColors;
                    break;
                case TimeOfDay.Dusk:
                    selected = duskColors;
                    break;
                case TimeOfDay.Night:
                    selected = nightColors;
                    break;
                default:
                    throw new System.Exception($"Provided TimeOfDay is not supported.");
            }

            /* Pick Color. */
            if (!preserve)
            {
                current = selected[Random.Range(0, selected.Count - 1)];
            }

            /* Perform Transitions. */
            coroutines.Add(StartCoroutine(UpdateCameraBackgroundColor(current, immediate ? 0.0f : duration)));
            coroutines.Add(StartCoroutine(UpdateEnvironmentLighting(current, immediate ? 0.0f : duration)));
            coroutines.Add(StartCoroutine(UpdateEnvironmentFogColor(current * 0.5f, immediate ? 0.0f : duration)));
        }

        private IEnumerator UpdateCameraBackgroundColor(Color target, float duration)
        {
            if (duration == 0.0f)
            {
                PlayerPackage.CameraManager.Camera.backgroundColor = target;
                yield break;
            }

            PlayerPackage.CameraManager.Camera.clearFlags = CameraClearFlags.Color;
            Color current = PlayerPackage.CameraManager.Camera.backgroundColor;
            float elapsed = 0;
            while (elapsed < duration)
            {
                PlayerPackage.CameraManager.Camera.backgroundColor = Color.Lerp(current, target, TimeUtils.GetDeltaTime(duration, ref elapsed));
                yield return null;
            }
        }

        private IEnumerator UpdateEnvironmentLighting(Color target, float duration)
        {
            if (duration == 0.0f)
            {
                RenderSettings.ambientLight = target;
                yield break;
            }

            Color current = RenderSettings.ambientLight;
            float elapsed = 0;
            while (elapsed < duration)
            {
                RenderSettings.ambientLight = Color.Lerp(current, target, TimeUtils.GetDeltaTime(duration, ref elapsed));
                yield return null;
            }
            RenderSettings.ambientLight = target;
        }

        private IEnumerator UpdateEnvironmentFogColor(Color target, float duration)
        {
            if (duration == 0.0f)
            {
                RenderSettings.fogColor = target;
                yield break;
            }

            Color current = RenderSettings.fogColor;
            float elapsed = 0;
            while (elapsed < duration)
            {
                RenderSettings.fogColor = Color.Lerp(current, target, TimeUtils.GetDeltaTime(duration, ref elapsed));
                yield return null;
            }
            RenderSettings.fogColor = target;
        }
    }

}