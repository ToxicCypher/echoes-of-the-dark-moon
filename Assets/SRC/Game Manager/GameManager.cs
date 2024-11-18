/* Michael: Never Load Scene 0. */

using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{

    /* Delegates */
    public Action onDefault;
    public Action onPause;
    public Action onCutScene;
    public Action onGameOver;
    public Action onViewingInventory;

    [SerializeField] private GameState current;

    private void Start()
    {
        /* Subscribe to Application.quitting event that will flip the isQuitting boolean. */
        Application.quitting += () => ApplicationUtils.isQuitting = true;
    }

    public void SetGameState(GameState state, bool noInvoke = false)
    {
        current = state;

        if (noInvoke) { return; }

        switch (current)
        {
            case GameState.DEFAULT:
                onDefault?.Invoke();
                break;
            case GameState.VIEWING_INVENTORY:
                onViewingInventory?.Invoke();
                break;
            case GameState.PAUSED:
                onPause?.Invoke();
                break;
            case GameState.CUTSCENE:
                onCutScene?.Invoke();
                break;
            case GameState.GAMEOVER:
                onGameOver?.Invoke();
                break;
            default:
                throw new Exception("The supplied GameState is not currently supported.");
        }
    }

    public GameState GetGameState()
    {
        return current;
    }

} 

