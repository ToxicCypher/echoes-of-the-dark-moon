using UnityEngine;

/* This class contains all information about a given scene that may need to be used by the Global Manager on Scene Load.
 * For example, the area track might be serialized here. 
 */

public class SceneMetadata : MonoBehaviour
{

    [Header("Scene Audio Configuration")]
    [Tooltip("The initial song/track used in this scene.")]
    [SerializeField] public AudioClip track;

    [Header("Scene Camera Configuration")]
    [Tooltip("The initial camera clear flag used in this scene.")]
    [SerializeField] public CameraClearFlags clearFlag;
    [Tooltip("The initial camera background color used in this scene.")]
    [SerializeField] public Color backgroundColor;
    [Tooltip("The initial ambient color used in this scene.")]
    [SerializeField] public Color ambientColor;
    [Tooltip("The initial skybox material used in this scene.")]
    [SerializeField] public Material skybox;

    [Header("Scene Ambience Configuration")]
    [Tooltip("The method at which fog is presented.")]
    [SerializeField] public FogMode fogMode;
    [Tooltip("The initial fog color used in this scene.")]
    [SerializeField] public Color fogColor;
    [Tooltip("The initial fog start distance used in this scene.")]
    [SerializeField] public float fogStart;
    [Tooltip("The initial fog end distance used in this scene.")]
    [SerializeField] public float fogEnd;
    [Tooltip("The density of the fog used in this scene.")]
    [SerializeField] public float fogDensity;

    /* Allow live updates in editor. */
    private void OnValidate()
    {
#if UNITY_EDITOR
        if (Camera.main != null)
        {
            Camera.main.clearFlags = clearFlag;
            Camera.main.backgroundColor = backgroundColor;
        }

        RenderSettings.ambientLight = ambientColor;
        RenderSettings.skybox = skybox;

        RenderSettings.fogMode = fogMode;
        RenderSettings.fogColor = fogColor;
        RenderSettings.fogStartDistance = fogStart;
        RenderSettings.fogEndDistance = fogEnd;
        RenderSettings.fogDensity = fogDensity;

        UnityEditor.SceneView.RepaintAll();
#endif
    }
}