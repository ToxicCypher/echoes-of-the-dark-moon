namespace TCG.Player
{
    using UnityEngine;

    public static class StateTranslator
    {

        public static State ToState(BaseState state)
        {
            switch (state)
            {
                case AmbulateState:
                    {
                        return State.Ambulate;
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
                        return State.Ambulate;
                    }

            }
        }

        public static BaseState ToBaseState(State? state)
        {
            switch (state)
            {
                case (State.Ambulate):
                    {
                        return PlayerPackage.Player.Ambulate;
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
                        return PlayerPackage.Player.Ambulate;
                    }
            }
        }

        public static BaseState StringToBaseState(string state)
        {
            switch (state)
            {
                case ("Ambulate"):
                    {
                        return PlayerPackage.Player.Ambulate;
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
                        return PlayerPackage.Player.Ambulate;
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