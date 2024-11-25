using System.Collections.Generic;
using UnityEngine;

public class SceneLoadingZone : MonoBehaviour
{

    [Header("Loading Zone Settings")]
    [Tooltip("The scene this loading zone will load.")]
    [SerializeField] private GameObject scene;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(TagMap.player))
        {
            gameObject.GetComponent<Collider>().enabled = false;
            GlobalObjectController.ScenesManager.LoadScene(scene.name);
        }
    }
}