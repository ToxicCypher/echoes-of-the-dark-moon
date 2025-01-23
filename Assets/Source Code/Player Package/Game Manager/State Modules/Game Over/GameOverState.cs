namespace TCG.Game
{

    using System;

    [Serializable]
    public class GameOverState : BaseState
    {

        /* Delegates */
        public Action onGameOver;

        public override void EnterState(GameStateManager core)
        {
            /* Fire off game state delegate. */
            onGameOver?.Invoke();
        }

        public override void OnEnableState(GameStateManager core)
        {

        }

        public override void UpdateState(GameStateManager core)
        {

        }

        public override void LateUpdateState(GameStateManager core)
        {

        }

        public override void FixedUpdateState(GameStateManager core)
        {

        }

        public override void OnDisableState(GameStateManager core)
        {

        }

        public override void ExitState(GameStateManager core)
        {

        }

    }

}