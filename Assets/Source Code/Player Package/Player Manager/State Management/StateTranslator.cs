namespace TCG.Player
{
    using UnityEngine;

    public static class StateTranslator
    {

        /* Disregard ToState Errors on First Frame. */
        private static bool initialized = false;

        public static State ToState(BaseState state)
        {
            switch (state)
            {
                case IdleState:
                    {
                        return State.Idle;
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
                        if (state == null && initialized == true)
                        {
                            Debug.LogWarning($"[StateTranslator.ToState]: 'state' is null, defaulting return value to {State.Idle}.");
                            return State.Idle;
                        }
                        else if (state == null && initialized == false)
                        {
                            initialized = true;
                            return State.Idle;
                        }
                        else
                        {
                            Debug.LogWarning($"[StateTranslator.ToState]: No suitable case found for {state}.");
                            return State.Idle;
                        }
                    }

            }
        }

        public static BaseState ToBaseState(State? state)
        {
            switch (state)
            {
                case (State.Idle):
                    {
                        return PlayerPackage.Player.Idle;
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
                        return PlayerPackage.Player.Idle;
                    }
            }
        }

        public static BaseState StringToBaseState(string state)
        {
            switch (state)
            {
                case ("Idle"):
                    {
                        return PlayerPackage.Player.Idle;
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
                        return PlayerPackage.Player.Idle;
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