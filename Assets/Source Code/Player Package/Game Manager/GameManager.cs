namespace TCG.Game
{
    using System;
    using UnityEngine;

    public class GameManager : MonoBehaviour
    {

        /* Delegates */
        public Action onDefault;
        public Action onViewingInventory;
        public Action onPause;
        public Action onCutScene;
        public Action onGameOver;
        public Action onExitGame;
        public Action onDeveloperMode;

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
                case GameState.Default:
                    onDefault?.Invoke();
                    break;
                case GameState.ViewingInventory:
                    onViewingInventory?.Invoke();
                    break;
                case GameState.Paused:
                    onPause?.Invoke();
                    break;
                case GameState.Cutscene:
                    onCutScene?.Invoke();
                    break;
                case GameState.GameOver:
                    onGameOver?.Invoke();
                    break;
                case GameState.ExitGame:
                    onExitGame?.Invoke();
                    break;
                case GameState.DeveloperMode:
                    onDeveloperMode?.Invoke();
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


}