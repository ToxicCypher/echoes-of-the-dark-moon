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
                        return PlayerPackage.GameManager.Default;
                    }
                case (State.Paused):
                    {
                        return PlayerPackage.GameManager.Paused;
                    }
                case (State.Inventory):
                    {
                        return PlayerPackage.GameManager.Inventory;
                    }
                case (State.Cutscene):
                    {
                        return PlayerPackage.GameManager.Cutscene;
                    }
                case (State.Exiting):
                    {
                        return PlayerPackage.GameManager.Exiting;
                    }
                case (State.GameOver):
                    {
                        return PlayerPackage.GameManager.GameOver;
                    }
                case (State.DeveloperMode):
                    {
                        return PlayerPackage.GameManager.DeveloperMode;
                    }
                default:
                    {
                        Debug.LogWarning($"[StateTranslator.ToBaseState]: No suitable case found for {state}.");
                        return PlayerPackage.GameManager.Default;
                    }
            }
        }

        public static BaseState StringToBaseState(string state)
        {
            switch (state)
            {
                case ("Default"):
                    {
                        return PlayerPackage.GameManager.Default;
                    }
                case ("Paused"):
                    {
                        return PlayerPackage.GameManager.Paused;
                    }
                case ("Inventory"):
                    {
                        return PlayerPackage.GameManager.Inventory;
                    }
                case ("Cutscene"):
                    {
                        return PlayerPackage.GameManager.Cutscene;
                    }
                case ("Exiting"):
                    {
                        return PlayerPackage.GameManager.Exiting;
                    }
                case ("GameOver"):
                    {
                        return PlayerPackage.GameManager.GameOver;
                    }
                case ("DeveloperMode"):
                    {
                        return PlayerPackage.GameManager.DeveloperMode;
                    }
                default:
                    {
                        Debug.LogWarning($"[StateTranslator.StringToBaseState]: No suitable case found for {state}.");
                        return PlayerPackage.GameManager.Default;
                    }
            }
        }

        public static void DetermineStartingState(State startingState)
        {
            StateLineage.currentState = ToBaseState(startingState);
            StateLineage.RecordState(StateLineage.currentState);
            StateLineage.currentState.EnterState(PlayerPackage.GameManager);
            StateLineage.currentState.OnEnableState(PlayerPackage.GameManager);
        }
    }

}