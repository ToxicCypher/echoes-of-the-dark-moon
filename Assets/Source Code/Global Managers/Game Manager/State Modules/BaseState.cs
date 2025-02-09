namespace TCG.Game
{
    
    public abstract class BaseState
    {

        /* Monobehaviour Functions */
        public abstract void OnEnableState(GameStateManager core);

        public abstract void EnterState(GameStateManager core);

        public abstract void ExitState(GameStateManager core);

        public abstract void OnDisableState(GameStateManager core);

        public abstract void UpdateState(GameStateManager core);

        public abstract void LateUpdateState(GameStateManager core);

        public abstract void FixedUpdateState(GameStateManager core);

    }
}
