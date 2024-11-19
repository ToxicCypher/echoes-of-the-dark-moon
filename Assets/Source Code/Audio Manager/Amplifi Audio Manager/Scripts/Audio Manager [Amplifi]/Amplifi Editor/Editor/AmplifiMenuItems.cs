namespace Amplifi
{
    using UnityEditor;
    using UnityEngine;
    using System.IO;

    public class AmplifiMenuItems
    {
        private static string[] nodePath = AssetDatabase.FindAssets("Amplifi Node");
        private static string[] enginePath = AssetDatabase.FindAssets("Amplifi Engine");


        [MenuItem("GameObject/Amplifi/Amplifi Node")]
        private static void CreateAmplifiNode()
        {
            Create(AssetDatabase.GUIDToAssetPath(nodePath[0]), "Amplifi Node");
            CreateAmplifiEngine();
        }

        [MenuItem("GameObject/Amplifi/Amplifi Engine")]
        private static void CreateAmplifiEngine()
        {
            if (GameObject.Find("Amplifi Engine")) { return; }
            Create(AssetDatabase.GUIDToAssetPath(enginePath[0]), "Amplifi Engine");
        }

        private static void Create(string path, string name)
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null)
            {
                Debug.LogError($"Prefab not found at path: {path}");
                return;
            }
            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            PrefabUtility.UnpackPrefabInstance(instance, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            instance.transform.position = Vector3.zero;
            Undo.RegisterCreatedObjectUndo(instance, name);
            Selection.activeObject = instance;
        }

    }
}
