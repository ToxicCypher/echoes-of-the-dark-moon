using UnityEngine;

/* This class contains all information about a given scene that may need to be used by the Global Manager on Scene Load.
 * For example, the area track might be serialized here. 
 */

public class SceneMetadata : MonoBehaviour
{

    [Header("Scene Configuration")]
    [Tooltip("The initial song/track used in this scene.")]
    [SerializeField] public AudioClip track;

    /* Add lighting and fog settings. */
}