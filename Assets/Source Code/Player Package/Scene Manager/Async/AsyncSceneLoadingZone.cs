namespace TCG.Scenes
{
    using System.Collections.Generic;
    using UnityEngine;

    /// <summary>
    /// The LoadingZone class handles loading specific scenes when a player
    /// enters a designated trigger zone. This is done using scene paths provided in
    /// a serialized list of target scenes.
    /// </summary>
    public class AsyncSceneLoadingZone : MonoBehaviour
    {

        [Header("Scenes")]
        [Tooltip("The list of target scene paths that will be loaded when the trigger is entered.")]
        [SerializeField] private List<string> scenes;

        /// <summary>
        /// Called when another collider enters the trigger attached to this GameObject.
        /// If the collider belongs to an object tagged as "Player", it will load the scenes
        /// specified in the scenes list.
        /// </summary>
        /// <param name="other">The Collider that has entered the trigger zone.</param>
        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag(TagMap.player))
            {
                foreach (string scene in scenes)
                {
                    PlayerPackage.AsyncScenesManager.EvaluateScene(scene);
                }
            }
        }
    } 
}