using UnityEngine.SceneManagement;
using System.Collections.Generic;

/// <summary>
/// Provides utility methods for working with scenes in Unity, including retrieving scenes
/// from the build settings and the entire project.
/// </summary>
public static class SceneUtils
{

    /// <summary>
    /// Retrieves a list of all scenes that are included in the build settings.
    /// </summary>
    /// <returns>A list of scene names that are included in the build settings.</returns>
    public static List<string> GetScenesInBuild()
    {
        List<string> scenes = new List<string>();
        for (int i = 0; i < UnityEngine.SceneManagement.SceneManager.sceneCountInBuildSettings; i++)
        {
            string path = SceneUtility.GetScenePathByBuildIndex(i);
            scenes.Add(System.IO.Path.GetFileNameWithoutExtension(path));
        }
        return scenes;
    }
}