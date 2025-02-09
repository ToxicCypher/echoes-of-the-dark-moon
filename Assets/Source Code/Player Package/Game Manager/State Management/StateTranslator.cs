namespace TCG.Game
{
    using UnityEngine;

    public static class StateTranslator
    {

        public static State ToState(BaseState state)
        {
            switch (state)
            {
                case DefaultState:
                    {
                        return State.Default;
                    }
                case PausedState:
                    {
                        return State.Paused;
                    }
                case InventoryState:
                    {
                        return State.Inventory;
                    }
                case CutsceneState:
                    {
                        return State.Cutscene;
                    }
                case ExitingState:
                    {
                        return State.Exiting;
                    }
                case GameOverState:
                    {
                        return State.GameOver;
                    }
                case DeveloperModeState:
                    {
                        return State.DeveloperMode;
                    }
                default:
                    {
                        Debug.LogWarning($"[StateTranslator.ToState]: No suitable case found for {state}.");
                        return State.Default;
                    }

            }
        }

        public static BaseState ToBaseState(State? state)
        {
            switch (state)
            {
                case (State.Default):
                    {
                        return GlobalManager.GameManager.Default;
                    }
                case (State.Paused):
                    {
                        return GlobalManager.GameManager.Paused;
                    }
                case (State.Inventory):
                    {
                        return GlobalManager.GameManager.Inventory;
                    }
                case (State.Cutscene):
                    {
                        return GlobalManager.GameManager.Cutscene;
                    }
                case (State.Exiting):
                    {
                        return GlobalManager.GameManager.Exiting;
                    }
                case (State.GameOver):
                    {
                        return GlobalManager.GameManager.GameOver;
                    }
                case (State.DeveloperMode):
                    {
                        return GlobalManager.GameManager.DeveloperMode;
                    }
                default:
                    {
                        Debug.LogWarning($"[StateTranslator.ToBaseState]: No suitable case found for {state}.");
                        return GlobalManager.GameManager.Default;
                    }
            }
        }

        public static BaseState StringToBaseState(string state)
        {
            switch (state)
            {
                case ("Default"):
                    {
                        return GlobalManager.GameManager.Default;
                    }
                case ("Paused"):
                    {
                        return GlobalManager.GameManager.Paused;
                    }
                case ("Inventory"):
                    {
                        return GlobalManager.GameManager.Inventory;
                    }
                case ("Cutscene"):
                    {
                        return GlobalManager.GameManager.Cutscene;
                    }
                case ("Exiting"):
                    {
                        return GlobalManager.GameManager.Exiting;
                    }
                case ("GameOver"):
                    {
                        return GlobalManager.GameManager.GameOver;
                    }
                case ("DeveloperMode"):
                    {
                        return GlobalManager.GameManager.DeveloperMode;
                    }
                default:
                    {
                        Debug.LogWarning($"[StateTranslator.StringToBaseState]: No suitable case found for {state}.");
                        return GlobalManager.GameManager.Default;
                    }
            }
        }

        public static void DetermineStartingState(State state)
        {
            StateLineage.RecordState(ToBaseState(state));
            StateLineage.GetCurrentState().EnterState(GlobalManager.GameManager);
            StateLineage.GetCurrentState().OnEnableState(GlobalManager.GameManager);
        }
    }

}