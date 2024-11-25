using System.Collections;
using System.Security.Cryptography;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;
using VDM;

public class GraphicsManager : MonoBehaviour
{
    /*
    2. Will want to create functionality for interpolating between displayed graphical values like Fog, Skybox, etc.
     */

    [Header("Post Processing Configuration")]
    [SerializeField] private PostProcessVolume ppv;

    [Header("Internal Settings")]
    [SerializeField] private int framerate;

    private void Start()
    {
        /* Lock Framerate. */
        Application.targetFrameRate = framerate;

        /* Initialize Graphics Settings. */
        UpdateScreenBrightness(Vault.Data().screenBrightness);

        if (new Vector2Int(Screen.currentResolution.width, Screen.currentResolution.height) != Vault.Data().resolution)
        {
            Screen.SetResolution(Vault.Data().resolution.x, Vault.Data().resolution.y, true);
        }
    }

    public void UpdateScreenBrightness(float brightness, float contrast = 1.0f)
    {
        if (GetScreenBrightness() == brightness) { return; }
        ppv.profile.GetSetting<ColorGrading>().postExposure.value = brightness;
        Vault.Data().screenBrightness = brightness;

    }

    public float GetScreenBrightness()
    {
        if (ppv.profile.TryGetSettings(out ColorGrading colorGrading))
        {
            return colorGrading.postExposure.value;
        }
        else
        {
            throw new System.Exception("ColorGrading effect is not present in the PostProcessVolume profile.");
        }
    }

    public void UpdateScreenResolution(Vector2Int resolution)
    {
        if (Vault.Data().resolution == resolution) { return; }
        Screen.SetResolution(resolution.x, resolution.y, true);
        Vault.Data().resolution = resolution;
    }

    public void UpdateCameraSkybox(Material target)
    {
        GlobalObjectController.Camera.clearFlags = CameraClearFlags.Skybox;
        RenderSettings.skybox = target;
    }

    public IEnumerator UpdateCameraBackgroundColor(Color target, float duration)
    {
        GlobalObjectController.Camera.clearFlags = CameraClearFlags.Color;
        Color current = GlobalObjectController.Camera.backgroundColor;
        float elapsed = 0;
        while (elapsed < duration)
        {
            GlobalObjectController.Camera.backgroundColor = Color.Lerp(current, target, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        GlobalObjectController.Camera.backgroundColor = target;
    }

    public IEnumerator UpdateEnvironmentLighting(Color target, float duration)
    {
        Color current = RenderSettings.ambientLight;
        float elapsed = 0;
        while (elapsed < duration)
        {
            RenderSettings.ambientLight = Color.Lerp(current, target, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        RenderSettings.ambientLight = target;
    }

    public IEnumerator UpdateEnvironmentFogColor(Color target, float duration)
    {

        Color current = RenderSettings.fogColor;
        float elapsed = 0;
        while (elapsed < duration)
        {
            RenderSettings.fogColor = Color.Lerp(current, target, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        RenderSettings.fogColor = target;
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