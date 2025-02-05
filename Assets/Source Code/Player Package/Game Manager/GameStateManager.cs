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
            StateLineage.GetCurrentState().UpdateState(this);
        }

        void LateUpdate()
        {
            StateLineage.GetCurrentState().LateUpdateState(this);
        }

        void FixedUpdate()
        {
            StateLineage.GetCurrentState().FixedUpdateState(this);
        }

        public void SwitchState(BaseState state)
        {

            /* Exiting Current State. */
            /* Is there a state to exit? */
            if (StateLineage.GetCurrentState() != null)
            {
                StateLineage.GetCurrentState().OnDisableState(this);
                StateLineage.GetCurrentState().ExitState(this);
            }

            /* Entering New State. */
            StateLineage.RecordState(state);
            StateLineage.GetCurrentState().EnterState(this);
            StateLineage.GetCurrentState().OnEnableState(this);
        }

        public State GetGameState()
        {
            return StateTranslator.ToState(StateLineage.GetCurrentState());
        }
    }
}
