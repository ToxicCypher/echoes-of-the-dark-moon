namespace TCG.Scenes
{
    using System.Collections.Generic;
    using UnityEngine;
    using UnityEngine.SceneManagement;

    /// <summary>
    /// Manages the loading and unloading of scenes in Unity. Ensures that a limited number
    /// of unique scenes are loaded at any given time based on a configurable maximum count.
    /// Handles both new scene loading and the unloading of older scenes if the limit is exceeded.
    /// </summary>
    public class AsyncScenesManager : MonoBehaviour
    {
        [Header("Scene Manager Settings")]
        [Tooltip("The maximum count of unique scenes that can be loaded at any given time.")]
        [SerializeField] private int maximumLoadedScenes;

        private Queue<string> loadedScenes = new Queue<string>() { };

        /// <summary>
        /// Initializes the SceneManager by adding the currently active scene to the loaded scenes queue.
        /// </summary>
        private void Start()
        {
            loadedScenes.Enqueue(SceneManager.GetActiveScene().name);
        }

        /// <summary>
        /// Evaluates whether a specified scene should be loaded or if it is already loaded.
        /// If the scene is already loaded, it moves it to the bottom of the queue.
        /// If not, it loads the new scene and manages the unloading of scenes based on the maximum limit.
        /// </summary>
        /// <param name="scene">The name of the scene to evaluate and potentially load.</param>
        public void EvaluateScene(string scene)
        {
            /* If the scene is already loaded. */
            if (loadedScenes.Contains(scene))
            {
                Queue<string> temporary = new Queue<string>() { };
                foreach (string element in loadedScenes)
                {
                    if (scene != element)
                    {
                        temporary.Enqueue(element);
                    }
                }
                temporary.Enqueue(scene);
                loadedScenes = temporary;
            }

            /* If the scene is not already loaded. */
            else
            {
                loadedScenes.Enqueue(scene);
                if (loadedScenes.Count > maximumLoadedScenes)
                {
                    string unload = loadedScenes.Dequeue();
                    UnloadScene(unload);
                }
                LoadScene(scene, mode: LoadSceneMode.Additive);
            }
        }

        /// <summary>
        /// Loads a specified scene asynchronously using the additive mode, which does not unload the current scenes.
        /// </summary>
        /// <param name="scene">The name of the scene to load.</param>
        public void LoadScene(string scene, LoadSceneMode mode)
        {
            SceneManager.LoadSceneAsync(scene, mode);
        }

        /// <summary>
        /// Unloads a specified scene asynchronously.
        /// </summary>
        /// <param name="scene">The name of the scene to unload.</param>
        public void UnloadScene(string scene)
        {
            SceneManager.UnloadSceneAsync(scene);
        }
    } 
}