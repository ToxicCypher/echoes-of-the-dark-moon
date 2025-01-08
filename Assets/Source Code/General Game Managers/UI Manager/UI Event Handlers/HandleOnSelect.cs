using Amplifi;
using UnityEngine;
using UnityEngine.EventSystems;

public class HandleOnSelect: MonoBehaviour, ISelectHandler
{
    void ISelectHandler.OnSelect(BaseEventData eventData)
    {
        if (PlayerPackage.GameManager.GetGameState() == GameState.ExitGame) { return; }
        AmplifiEngine.Core.InvokeSoundEffect(PlayerPackage.UIManager.navigate, PlayerPackage.UIManager.sfxContext);
    }

}