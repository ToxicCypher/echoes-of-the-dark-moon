namespace TCG.Scenes
{
    using UnityEngine.SceneManagement;
    using System.Collections.Generic;
    using UnityEngine;

    public static class SceneUtils
    {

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

        public static GameObject FindTargetLoadingZone()
        {
            LoadingZoneTriggerHandler[] scripts = GameObject.FindObjectsOfType<LoadingZoneTriggerHandler>();
            foreach (LoadingZoneTriggerHandler script in scripts)
            {
                string scene = script.GetSceneToLoad();
                if (scene == "Placeholder => Previous Scene Name") //TODO
                {
                    return script.gameObject;
                }
            }
            return null;
        }
    } 
}