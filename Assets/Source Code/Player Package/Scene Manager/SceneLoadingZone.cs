namespace TCG.Scenes
{
    using System.Collections.Generic;
    using UnityEngine;

    public class SceneLoadingZone : MonoBehaviour
    {

        [Header("Loading Zone Settings")]
        [Tooltip("The scene this loading zone will load.")]
        [SerializeField] private string scene;

        /*
         When transitioning scenes, save the name of the current scene that we are leaving. In the next scene, search for all loading zones and get the position of the loading zone that has the target scene set to the scene that the player just came from and spawn there.
         BUILD THIS OUT.
         NEEDS Camera,
         Will need a coroutine that handles audio transition, scene transition, scene transition effect, etc.
         */

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag(TagMap.player))
            {
                gameObject.GetComponent<Collider>().enabled = false;
                PlayerPackage.ScenesManager.LoadScene(scene);
            }
        }

        public string GetSceneToLoad()
        {
            return scene;
        }
    } 
}