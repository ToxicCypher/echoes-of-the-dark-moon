namespace TCG.UI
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
                case HUDState:
                    {
                        return State.HUD;
                    }
                case PauseState:
                    {
                        return State.Pause;
                    }
                case SettingsState:
                    {
                        return State.Settings;
                    }
                case ControlMappingState:
                    {
                        return State.ControlMapping;
                    }
                case InventoryState:
                    {
                        return State.Inventory;
                    }
                case DeveloperPanelState:
                    {
                        return State.DeveloperPanel;
                    }
                default:
                    {
                        if (state == null && initialized == true)
                        {
                            Debug.LogWarning($"[StateTranslator.ToState]: 'state' is null, defaulting return value to {State.HUD}.");
                            return State.HUD;
                        }
                        else if (state == null && initialized == false)
                        {
                            initialized = true;
                            return State.HUD;
                        }
                        else
                        {
                            Debug.LogWarning($"[StateTranslator.ToState]: No suitable case found for {state}.");
                            return State.HUD;
                        }
                    }

            }
        }

        public static BaseState ToBaseState(State? state)
        {
            switch (state)
            {
                case (State.HUD):
                    {
                        return PlayerPackage.UIManager.HUD;
                    }
                case (State.Pause):
                    {
                        return PlayerPackage.UIManager.Pause;
                    }
                case (State.Settings):
                    {
                        return PlayerPackage.UIManager.Settings;
                    }
                case (State.ControlMapping):
                    {
                        return PlayerPackage.UIManager.ControlMapping;
                    }
                case (State.Inventory):
                    {
                        return PlayerPackage.UIManager.Inventory;
                    }
                case (State.DeveloperPanel):
                    {
                        return PlayerPackage.UIManager.DeveloperPanel;
                    }
                default:
                    {
                        Debug.LogWarning($"[StateTranslator.ToBaseState]: No suitable case found for {state}.");
                        return PlayerPackage.UIManager.HUD;
                    }
            }
        }

        public static BaseState StringToBaseState(string state)
        {
            switch (state)
            {
                case ("HUD"):
                    {
                        return PlayerPackage.UIManager.HUD;
                    }
                case ("Pause"):
                    {
                        return PlayerPackage.UIManager.Pause;
                    }
                case ("Settings"):
                    {
                        return PlayerPackage.UIManager.Settings;
                    }
                case ("ControlMapping"):
                    {
                        return PlayerPackage.UIManager.ControlMapping;
                    }
                case ("Inventory"):
                    {
                        return PlayerPackage.UIManager.Inventory;
                    }
                case ("DeveloperPanel"):
                    {
                        return PlayerPackage.UIManager.DeveloperPanel;
                    }
                default:
                    {
                        Debug.LogWarning($"[StateTranslator.StringToBaseState]: No suitable case found for {state}.");
                        return PlayerPackage.UIManager.HUD;
                    }
            }
        }

        public static void DetermineStartingState(State startingState)
        {
            StateLineage.currentState = ToBaseState(startingState);
            StateLineage.RecordState(StateLineage.currentState);
            StateLineage.currentState.EnterState(PlayerPackage.UIManager);
            StateLineage.currentState.OnEnableState(PlayerPackage.UIManager);
        }
    }

}