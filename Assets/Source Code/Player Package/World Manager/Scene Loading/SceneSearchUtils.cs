namespace TCG.Scenes
{
    using UnityEngine.SceneManagement;
    using System.Collections.Generic;
    using UnityEngine;

    public static class SceneSearchUtils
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

        /* Find the target scenes loadign zone to spawn at. */
        public static GameObject FindTargetLoadingZone()
        {
            LoadingZoneTriggerHandler[] handlers = GameObject.FindObjectsOfType<LoadingZoneTriggerHandler>();
            foreach (LoadingZoneTriggerHandler handler in handlers)
            {
                if (handler.GetTargetScene() == WorldLineage.GetCurrentState().GetScene())
                {
                    if (handler.GetTargetZoneIdentifier() == WorldLineage.GetCurrentState().GetZoneIdentifier())
                    {
                        return handler.gameObject;
                    }
                }
            }
            return null;
        }
    } 
}