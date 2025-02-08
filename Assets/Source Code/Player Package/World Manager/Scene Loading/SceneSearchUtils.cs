namespace TCG.Scenes
{
    using UnityEngine.SceneManagement;
    using System.Collections.Generic;
    using UnityEngine;
    using Timeline; 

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

        /* Find the target scenes loading zone / cutscene trigger to spawn at. */
        public static CutsceneTriggerHandler FindTargetLoadingZone()
        {
            CutsceneTriggerHandler[] handlers = GameObject.FindObjectsOfType<CutsceneTriggerHandler>();
            foreach (CutsceneTriggerHandler handler in handlers)
            {
                if (handler.isSceneTransition)
                {
                    if (handler.targetScene == WorldLineage.GetCurrentState().GetScene())
                    {
                        if (handler.targetZoneIdentifier == WorldLineage.GetCurrentState().GetZoneIdentifier())
                        {
                            return handler;
                        }
                    }
                }
            }
            throw new System.Exception("Searched scene for loading zones, but no loading zones were found.");
        }
    } 
}