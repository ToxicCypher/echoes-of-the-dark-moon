using UnityEngine.SceneManagement;
using UnityEngine;
using System.Collections.Generic;

public static class UIRegistry
{

    /* The Register <ui name, active> */
    private static Dictionary<GameObject, UIRegisterData> register = new Dictionary<GameObject, UIRegisterData>() { };
    private static GameObject previous = null;

    public static void SetRegisterData(GameObject ui, List<GameObject> children = null, GameObject parent = null, string lastFocusedObject = null)
    {
        if (register.ContainsKey(ui))
        {
            register[ui].children = children == null ? register[ui].children : children;
            register[ui].parent = parent == null ? register[ui].parent : parent;
            register[ui].lastFocusedObject = lastFocusedObject == null ? register[ui].lastFocusedObject : lastFocusedObject;
        }
        else
        {
            throw new System.Exception($"The '{ui}' does not exist in the register.");
        }
    }

    public static GameObject GetPreviousUIName()
    {
        return previous;
    }

    public static UIRegisterData GetRegisterData(GameObject ui)
    {
        if (register.ContainsKey(ui))
        {
            return register[ui];
        }
        else
        {
            throw new System.Exception($"The '{ui}' does not exist in the register.");
        }
    }

    public static void Add(GameObject ui, UIRegisterData data)
    {
        if (!register.ContainsKey(ui))
        {
            register[ui] = data;
        }
        else
        {
            Debug.LogWarning($"The '{ui}' ui already exists in the register.");
        }
    }

    public static List<GameObject> IsActive(GameObject ui = null, bool checkall = false)
    {
        if (ui == null && !checkall) {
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

        if (register.ContainsKey(ui))
        {
            return new List<GameObject> { ui };
        }
        else
        {
            throw new System.Exception($"The '{ui}' ui does not exist in the register.");
        }
    }

    public static void Activate(GameObject ui)
    {
        if (register.ContainsKey(ui))
        {
            if (register[ui].active == false)
            {
                List<GameObject> activeUI = IsActive(checkall: true);
                if (activeUI.Count > 0) {
                    foreach (GameObject key in activeUI)
                    {
                        if (IsRelated(ui, key))
                        {
                            Deactivate(key);
                            ui.SetActive(true);
                            register[ui].active = true;
                            PlayerPackage.UIManager.ToggleCursor(register[ui].useCursor, register[ui].rootCanvas);
                            if (register[ui].stopMovement)
                            {
                               TimeUtils.SetTimeScale(0);
                            }
                        }
                    }
                }
                else
                {
                    ui.SetActive(true);
                    register[ui].active = true;
                    PlayerPackage.UIManager.ToggleCursor(register[ui].useCursor, register[ui].rootCanvas);
                    if (register[ui].stopMovement)
                    {
                        TimeUtils.SetTimeScale(0);
                    }
                }
            }
            else
            {
                Deactivate(ui);
            }
        }
        else
        {
            throw new System.Exception($"The '{ui}' ui does not exist in the register.");
        }
    }

    public static void Deactivate(GameObject ui)
    {
        if (register.ContainsKey(ui))
        {
            if (register[ui].active == true)
            {
                previous = ui;
                ui.SetActive(false);
                register[ui].active = false;
                PlayerPackage.UIManager.ToggleCursor(register[ui].useCursor, register[ui].rootCanvas);
                if (register[ui].stopMovement)
                {
                    TimeUtils.SetTimeScale(1);
                }
            }
            else
            {
                throw new System.Exception($"The '{ui}' ui is already inactive.");
            }
        }
        else
        {
            throw new System.Exception($"The '{ui}' ui does not exist in the register.");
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
        foreach (GameObject activeUI in IsActive(checkall: true))
        {
            try
            {
                activeUI.SetActive(false);
                PlayerPackage.UIManager.ToggleCursor(register[activeUI].useCursor, register[activeUI].rootCanvas);
            }
            catch (System.Exception exception)
            {
                Debug.LogWarning($"Failed to deactivate UI {activeUI} for the following reason: {exception.Message}");
            }
        }
        register.Clear();
    }

}