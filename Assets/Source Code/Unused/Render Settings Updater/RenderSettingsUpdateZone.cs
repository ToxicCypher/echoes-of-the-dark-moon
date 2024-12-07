using System.Collections.Generic;
using UnityEngine;

public class RenderSettingsUpdateZone : MonoBehaviour
{

    [Header("Target Camera Settings")]
    [SerializeField] private Color targetBackgroundColor;
    [SerializeField] private Material targetSkybox;

    [Header("Target Render Settings")]
    [SerializeField] private Color targetAmbientColor;
    [SerializeField] private Color targetFogColor;
    [SerializeField] private float targetFogStart;
    [SerializeField] private float targetFogEnd;

    /* Remember the initial scene settings. */
    private Color initialBackgroundColor;
    private Material initialSkybox;
    private Color initialAmbientColor;
    private Color initialFogColor;
    private float initialFogStart;
    private float initialFogEnd;

    /* Track coroutine activity. */
    private List<Coroutine> coroutines = new List<Coroutine>();

    private void Start()
    {
        initialBackgroundColor = GlobalObjectController.Camera.backgroundColor;
        initialSkybox = RenderSettings.skybox;
        initialAmbientColor = RenderSettings.ambientLight;
        initialFogColor = RenderSettings.fogColor;
        initialFogStart = RenderSettings.fogStartDistance;
        initialFogEnd = RenderSettings.fogEndDistance;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(TagMap.player))
        {
            UpdateRenderSettings();
        }
    }

    private void OnTriggerExit(Collider other)          
    {
        if (other.CompareTag(TagMap.player))
        {
            RevertRenderSettings();
        }
    }

    public void UpdateRenderSettings()
    {
        if (coroutines.Count > 0)
        {
            foreach (Coroutine coroutine in coroutines)
            {
                StopCoroutine(coroutine);
            }
            coroutines.Clear();
        }
        //coroutines.Add(StartCoroutine(GlobalObjectController.TemporalManager.DaylightManager.UpdateCameraBackgroundColor(targetBackgroundColor, 1.0f)));
        //coroutines.Add(StartCoroutine(GlobalObjectController.TemporalManager.DaylightManager.UpdateEnvironmentLighting(targetAmbientColor, 1.0f)));
        //coroutines.Add(StartCoroutine(GlobalObjectController.TemporalManager.DaylightManager.UpdateEnvironmentFogColor(targetFogColor, 1.0f)));
        //coroutines.Add(StartCoroutine(GlobalObjectController.TemporalManager.WeatherManager.UpdateEnvironmentFogStartDistance(targetFogStart, 1.0f)));
        //coroutines.Add(StartCoroutine(GlobalObjectController.TemporalManager.WeatherManager.UpdateEnvironmentFogEndDistance(targetFogEnd, 1.0f)));
    }

    public void RevertRenderSettings()
    {
        if (coroutines.Count > 0)
        {
            foreach (Coroutine coroutine in coroutines)
            {
                StopCoroutine(coroutine);
            }
            coroutines.Clear();
        }
        //coroutines.Add(StartCoroutine(GlobalObjectController.TemporalManager.DaylightManager.UpdateCameraBackgroundColor(initialBackgroundColor, 1.0f)));
        //coroutines.Add(StartCoroutine(GlobalObjectController.TemporalManager.DaylightManager.UpdateEnvironmentLighting(initialAmbientColor, 1.0f)));
        //coroutines.Add(StartCoroutine(GlobalObjectController.TemporalManager.DaylightManager.UpdateEnvironmentFogColor(initialFogColor, 1.0f)));
        //coroutines.Add(StartCoroutine(GlobalObjectController.TemporalManager.WeatherManager.UpdateEnvironmentFogStartDistance(initialFogStart, 1.0f)));
        //coroutines.Add(StartCoroutine(GlobalObjectController.TemporalManager.WeatherManager.UpdateEnvironmentFogEndDistance(initialFogEnd, 1.0f)));
    }
}