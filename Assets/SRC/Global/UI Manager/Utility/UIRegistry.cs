using UnityEngine.SceneManagement;
using UnityEngine;
using System.Collections.Generic;

public static class UIRegistry
{

    /* The Register <scene name, active> */
    private static Dictionary<string, UIRegisterData> register = new Dictionary<string, UIRegisterData>() { };
    private static string previous = "";

    public static void SetRegisterData(string scene, List<string> children = null, string parent = null, string lastFocusedObject = null)
    {
        if (register.ContainsKey(scene))
        {
            register[scene].children = children == null ? register[scene].children : children;
            register[scene].parent = parent == null ? register[scene].parent : parent;
            register[scene].lastFocusedObject = lastFocusedObject == null ? register[scene].lastFocusedObject : lastFocusedObject;
        }
        else
        {
            throw new System.Exception($"The '{scene}' does not exist in the register.");
        }
    }

    public static string GetPreviousUIName()
    {
        return previous;
    }

    public static UIRegisterData GetRegisterData(string scene)
    {
        if (register.ContainsKey(scene))
        {
            return register[scene];
        }
        else
        {
            throw new System.Exception($"The '{scene}' does not exist in the register.");
        }
    }

    public static void Add(string scene, UIRegisterData data)
    {
        if (!register.ContainsKey(scene))
        {
            register[scene] = data;
        }
        else
        {
            throw new System.Exception($"The '{scene}' scene already exists in the register.");
        }
    }

    public static List<string> IsActive(string scene = null, bool checkall = false)
    {
        if (scene == null && !checkall) {
            throw new System.Exception($"An entry must be provided if 'checkall' is not set to true.");
        }

        if (checkall)
        {
            List<string> list = new List<string>();
            foreach (string key in register.Keys)
            {
                if (register[key].active == true)
                {
                    list.Add(key);
                }
            }
            return list;
        }

        if (register.ContainsKey(scene))
        {
            return new List<string> { scene };
        }
        else
        {
            throw new System.Exception($"The '{scene}' scene does not exist in the register.");
        }
    }

    public static void Activate(string scene)
    {
        if (register.ContainsKey(scene))
        {
            if (register[scene].active == false)
            {
                List<string> activeScenes = IsActive(checkall: true);
                if (activeScenes.Count > 0) {
                    foreach (string key in activeScenes)
                    {
                        if (IsRelated(scene, key))
                        {
                            Deactivate(key);
                            SceneManager.LoadScene(scene, LoadSceneMode.Additive);
                            register[scene].active = true;
                            if (register[scene].stopMovement)
                            {
                                Time.timeScale = 0;
                            }
                        }
                    }
                }
                else
                {
                    SceneManager.LoadScene(scene, LoadSceneMode.Additive);
                    register[scene].active = true;
                    if (register[scene].stopMovement)
                    {
                        Time.timeScale = 0;
                    }
                }
            }
            else
            {
                Deactivate(scene);
            }
        }
        else
        {
            throw new System.Exception($"The '{scene}' scene does not exist in the register.");
        }
    }

    public static void Deactivate(string scene)
    {
        if (register.ContainsKey(scene))
        {
            if (register[scene].active == true)
            {
                previous = scene;
                SceneManager.UnloadSceneAsync(scene);
                register[scene].active = false;
                if (register[scene].stopMovement)
                {
                    Time.timeScale = 1;
                }
            }
            else
            {
                throw new System.Exception($"The '{scene}' scene is already inactive.");
            }
        }
        else
        {
            throw new System.Exception($"The '{scene}' scene does not exist in the register.");
        }
    }

    public static bool IsRelated(string a, string b)
    {
        if (register[a].parent == b)
        {
            if (register[b].children.Contains(a))
            {
                return true;
            }
        }

        if (register[b].parent == a)
        {
            if (register[a].children.Contains(b))
            {
                return true;
            }
        }

        return false;
    }

    public static void Clear()
    {
        foreach (string activeScene in IsActive(checkall: true))
        {
            try
            {
                AsyncOperation operation = SceneManager.UnloadSceneAsync(activeScene);
                while (!operation.isDone) { }
            }
            catch (System.Exception exception)
            {
                Debug.LogWarning($"Failed to deactivate scene {activeScene} for the following reason: {exception.Message}");
            }
        }
        register.Clear();
    }

}