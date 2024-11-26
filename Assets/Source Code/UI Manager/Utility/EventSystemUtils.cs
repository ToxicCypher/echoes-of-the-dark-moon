using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public static class EventSystemUtils
{

    public static void SetFirstFocus(GameObject scene)
    {
        UIRegisterData data = UIRegistry.GetRegisterData(scene);
        if (data.lastFocusedObject != null)
        {
            EventSystem.current.SetSelectedGameObject(GameObject.Find(data.lastFocusedObject));
        }
        else
        {
            EventSystem.current.SetSelectedGameObject(EventSystem.current.firstSelectedGameObject);
        }
    }

    public static GameObject SetNextFocus(GameObject current)
    {
        TextMeshProUGUI component = EventSystem.current.currentSelectedGameObject.GetComponentInChildren<TextMeshProUGUI>();
        EventSystem.current.SetSelectedGameObject(EventSystem.current.currentSelectedGameObject);
        return EventSystem.current.currentSelectedGameObject;
    }

    public static Vector3 GetFocusPosition()
    {
        return EventSystem.current.currentSelectedGameObject.transform.position;
    }
}
