using UnityEngine.SceneManagement;
using UnityEngine;
using System.Collections.Generic;

public static class UIRegistry
{

    /* The Register <scene name, active> */
    private static Dictionary<GameObject, UIRegisterData> register = new Dictionary<GameObject, UIRegisterData>() { };
    private static GameObject previous = null;

    public static void SetRegisterData(GameObject scene, List<GameObject> children = null, GameObject parent = null, string lastFocusedObject = null)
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

    public static GameObject GetPreviousUIName()
    {
        return previous;
    }

    public static UIRegisterData GetRegisterData(GameObject scene)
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

    public static void Add(GameObject scene, UIRegisterData data)
    {
        if (!register.ContainsKey(scene))
        {
            register[scene] = data;
        }
        else
        {
            Debug.LogWarning($"The '{scene}' scene already exists in the register.");
        }
    }

    public static List<GameObject> IsActive(GameObject scene = null, bool checkall = false)
    {
        if (scene == null && !checkall) {
            throw new System.Exception($"An entry must be provided if 'checkall' is not set to true.");
        }

        if (checkall)
        {
            List<GameObject> list = new List<GameObject>();
            foreach (GameObject key in register.Keys)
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
            return new List<GameObject> { scene };
        }
        else
        {
            throw new System.Exception($"The '{scene}' scene does not exist in the register.");
        }
    }

    public static void Activate(GameObject scene)
    {
        if (register.ContainsKey(scene))
        {
            if (register[scene].active == false)
            {
                List<GameObject> activeScenes = IsActive(checkall: true);
                if (activeScenes.Count > 0) {
                    foreach (GameObject key in activeScenes)
                    {
                        if (IsRelated(scene, key))
                        {
                            Deactivate(key);
                            scene.SetActive(true);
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
                    scene.SetActive(true);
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

    public static void Deactivate(GameObject scene)
    {
        if (register.ContainsKey(scene))
        {
            if (register[scene].active == true)
            {
                previous = scene;
                scene.SetActive(false);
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

    public static bool IsRelated(GameObject a, GameObject b)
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
        foreach (GameObject activeScene in IsActive(checkall: true))
        {
            try
            {
                activeScene.SetActive(false);
            }
            catch (System.Exception exception)
            {
                Debug.LogWarning($"Failed to deactivate UI {activeScene} for the following reason: {exception.Message}");
            }
        }
        register.Clear();
    }

}