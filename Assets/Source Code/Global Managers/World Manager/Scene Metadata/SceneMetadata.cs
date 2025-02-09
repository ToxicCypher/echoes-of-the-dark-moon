using UnityEditor;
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
    [SerializeField] public CameraClearFlags clearFlag;
    [SerializeField] public Color backgroundColor;
    [SerializeField] public Color ambientColor;
    [SerializeField] public Material skybox;

    [Header("Scene Ambience Configuration")]
    [SerializeField] public Color fogColor;
    [SerializeField] public float fogStart;
    [SerializeField] public float fogEnd;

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

        RenderSettings.fogColor = fogColor;
        RenderSettings.fogStartDistance = fogStart;
        RenderSettings.fogEndDistance = fogEnd;

        UnityEditor.SceneView.RepaintAll();
#endif
    }
}