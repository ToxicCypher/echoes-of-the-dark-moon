namespace TCG.Graphics
{
    using Autodesk.Fbx;
    using TCG.Scenes;
    using TCG.Timeline;
    using UnityEngine;
    using UnityEngine.Rendering;
    using UnityEngine.Rendering.PostProcessing;
    using UnityEngine.SceneManagement;
    using VDM;

    public class GraphicsManager : MonoBehaviour
    {

        [Header("Post Processing Configuration")]
        [SerializeField] private PostProcessVolume ppv;

        [Header("Internal Settings")]
        [SerializeField] private int framerate;

        private void Awake()
        {
            /* Lock Framerate. */
            Application.targetFrameRate = framerate;

            /* Subscribe to Delegates */
            GlobalManager.UIManager.onScreenBrightnessChanged -= UpdateScreenBrightness;
            GlobalManager.UIManager.onScreenBrightnessChanged += UpdateScreenBrightness;

            GlobalManager.UIManager.onScreenResolutionChanged -= UpdateScreenResolution;
            GlobalManager.UIManager.onScreenResolutionChanged += UpdateScreenResolution;

            /* Subscribe to SceneLoaded Event. */
            SceneManager.sceneLoaded += SceneLoaded;
        }

        private void Start()
        {
            /* Initialize Graphics Settings. */
            UpdateScreenBrightness(Vault.Data().screenBrightness);

            if (new Vector2Int(Screen.currentResolution.width, Screen.currentResolution.height) != Vault.Data().resolution)
            {
                Screen.SetResolution(Vault.Data().resolution.x, Vault.Data().resolution.y, true);
            }
        }

        private void UpdateScreenBrightness(float brightness)
        {
            if (GetScreenBrightness() == brightness) { return; }
            ppv.profile.GetSetting<ColorGrading>().postExposure.value = brightness;
            Vault.Data().screenBrightness = brightness;

        }

        private float GetScreenBrightness()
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

        private void UpdateScreenResolution(Vector2Int resolution)
        {
            if (Vault.Data().resolution == resolution) { return; }
            Screen.SetResolution(resolution.x, resolution.y, true);
            Vault.Data().resolution = resolution;
        }

        private void SceneLoaded(Scene scene, LoadSceneMode mode)
        {
            /* Search scene for metadata object. */
            SceneMetadata sceneMetadata = SceneSearchUtils.FindSceneMetadata();

            /* Set Graphical Settings per Scene. */
            if (GlobalManager.CameraManager.Camera != null)
            {
                GlobalManager.CameraManager.Camera.clearFlags = sceneMetadata.clearFlag;
                GlobalManager.CameraManager.Camera.backgroundColor = sceneMetadata.backgroundColor;
            }

            RenderSettings.ambientLight = sceneMetadata.ambientColor;
            RenderSettings.skybox = sceneMetadata.skybox;

            RenderSettings.fogColor = sceneMetadata.fogColor;
            RenderSettings.fogStartDistance = sceneMetadata.fogStart;
            RenderSettings.fogEndDistance = sceneMetadata.fogEnd;
        }

    }
}