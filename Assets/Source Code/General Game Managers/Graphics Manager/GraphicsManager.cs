using System.Collections;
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
}