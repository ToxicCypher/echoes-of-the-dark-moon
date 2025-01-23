namespace TCG.Game
{
    using UnityEngine;
    using System;

    public class GameStateManager : MonoBehaviour
    {

        [Header("State Definitions")]
        [SerializeField] public DefaultState Default;
        [SerializeField] public PausedState Paused;
        [SerializeField] public InventoryState Inventory;
        [SerializeField] public CutsceneState Cutscene;
        [SerializeField] public ExitingState Exiting;
        [SerializeField] public GameOverState GameOver;
        [SerializeField] public DeveloperModeState DeveloperMode;

        void Start()
        {            
            /* Subscribe to Application.quitting event that will flip the isQuitting boolean. */
            Application.quitting += () => ApplicationUtils.isQuitting = true;
        }

        void Update()
        {
            StateLineage.currentState.UpdateState(this);
        }

        void LateUpdate()
        {
            StateLineage.currentState.LateUpdateState(this);
        }

        void FixedUpdate()
        {
            StateLineage.currentState.FixedUpdateState(this);
        }

        public void SwitchState(BaseState state)
        {

            /* Exiting Current State. */
            /* Is there a state to exit? */
            if (StateLineage.currentState != null)
            {
                StateLineage.currentState.OnDisableState(this);
                StateLineage.currentState.ExitState(this);
            }

            /* Entering New State. */
            StateLineage.currentState = state;
            StateLineage.RecordState(StateLineage.currentState);
            StateLineage.currentState.EnterState(this);
            StateLineage.currentState.OnEnableState(this);
        }

        public State GetGameState()
        {
            return StateTranslator.ToState(StateLineage.currentState);
        }
    }
}
