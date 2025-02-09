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
                        return GlobalManager.Player.Ambulate;
                    }
                case (State.Jumping):
                    {
                        return GlobalManager.Player.Jumping;
                    }
                case (State.Falling):
                    {
                        return GlobalManager.Player.Falling;
                    }
                default:
                    {
                        Debug.LogWarning($"[StateTranslator.ToBaseState]: No suitable case found for {state}.");
                        return GlobalManager.Player.Ambulate;
                    }
            }
        }

        public static BaseState StringToBaseState(string state)
        {
            switch (state)
            {
                case ("Ambulate"):
                    {
                        return GlobalManager.Player.Ambulate;
                    }
                case ("Jumping"):
                    {
                        return GlobalManager.Player.Jumping;
                    }
                case ("Falling"):
                    {
                        return GlobalManager.Player.Falling;
                    }
                default:
                    {
                        Debug.LogWarning($"[StateTranslator.StringToBaseState]: No suitable case found for {state}.");
                        return GlobalManager.Player.Ambulate;
                    }
            }
        }

        public static void DetermineStartingState(State state)
        {
            StateLineage.RecordState(ToBaseState(state));
            StateLineage.GetCurrentState().EnterState(GlobalManager.Player);
            StateLineage.GetCurrentState().OnEnableState(GlobalManager.Player);
        }
    }

}