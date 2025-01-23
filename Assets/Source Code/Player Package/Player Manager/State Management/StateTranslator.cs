namespace TCG.Player
{
    using UnityEngine;

    public static class StateTranslator
    {

        public static State ToState(BaseState state)
        {
            switch (state)
            {
                case IdlingState:
                    {
                        return State.Idling;
                    }
                case WalkingState:
                    {
                        return State.Walking;
                    }
                case RunningState:
                    {
                        return State.Running;
                    }
                case JumpingState:
                    {
                        return State.Jumping;
                    }
                case FallingState:
                    {
                        return State.Falling;
                    }
                default:
                    {
                        Debug.LogWarning($"[StateTranslator.ToState]: No suitable case found for {state}.");
                        return State.Idling;
                    }

            }
        }

        public static BaseState ToBaseState(State? state)
        {
            switch (state)
            {
                case (State.Idling):
                    {
                        return PlayerPackage.Player.Idling;
                    }
                case (State.Walking):
                    {
                        return PlayerPackage.Player.Walking;
                    }
                case (State.Running):
                    {
                        return PlayerPackage.Player.Running;
                    }
                case (State.Jumping):
                    {
                        return PlayerPackage.Player.Jumping;
                    }
                case (State.Falling):
                    {
                        return PlayerPackage.Player.Falling;
                    }
                default:
                    {
                        Debug.LogWarning($"[StateTranslator.ToBaseState]: No suitable case found for {state}.");
                        return PlayerPackage.Player.Idling;
                    }
            }
        }

        public static BaseState StringToBaseState(string state)
        {
            switch (state)
            {
                case ("Idling"):
                    {
                        return PlayerPackage.Player.Idling;
                    }
                case ("Walking"):
                    {
                        return PlayerPackage.Player.Walking;
                    }
                case ("Running"):
                    {
                        return PlayerPackage.Player.Running;
                    }
                case ("Jumping"):
                    {
                        return PlayerPackage.Player.Jumping;
                    }
                case ("Falling"):
                    {
                        return PlayerPackage.Player.Falling;
                    }
                default:
                    {
                        Debug.LogWarning($"[StateTranslator.StringToBaseState]: No suitable case found for {state}.");
                        return PlayerPackage.Player.Idling;
                    }
            }
        }

        public static void DetermineStartingState(State startingState)
        {
            StateLineage.currentState = ToBaseState(startingState);
            StateLineage.RecordState(StateLineage.currentState);
            StateLineage.currentState.EnterState(PlayerPackage.Player);
            StateLineage.currentState.OnEnableState(PlayerPackage.Player);
        }
    }

}