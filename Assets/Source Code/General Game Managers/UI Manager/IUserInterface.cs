using UnityEngine.EventSystems;

public interface IUserInterface
{

    public void OnPointerEnter(PointerEventData data) { }

    public void OnPointerExit(PointerEventData data) { }

    public void OnSelect(BaseEventData data) { }

}