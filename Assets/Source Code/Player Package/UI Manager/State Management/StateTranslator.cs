namespace TCG.UI
{
    using UnityEngine;

    public static class StateTranslator
    {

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
                        Debug.LogWarning($"[StateTranslator.ToState]: No suitable case found for {state}.");
                        return State.HUD;
                    }

            }
        }

        public static BaseState ToBaseState(State? state)
        {
            switch (state)
            {
                case (State.HUD):
                    {
                        return GlobalManager.UIManager.HUD;
                    }
                case (State.Pause):
                    {
                        return GlobalManager.UIManager.Pause;
                    }
                case (State.Settings):
                    {
                        return GlobalManager.UIManager.Settings;
                    }
                case (State.ControlMapping):
                    {
                        return GlobalManager.UIManager.ControlMapping;
                    }
                case (State.Inventory):
                    {
                        return GlobalManager.UIManager.Inventory;
                    }
                case (State.DeveloperPanel):
                    {
                        return GlobalManager.UIManager.DeveloperPanel;
                    }
                default:
                    {
                        Debug.LogWarning($"[StateTranslator.ToBaseState]: No suitable case found for {state}.");
                        return GlobalManager.UIManager.HUD;
                    }
            }
        }

        public static BaseState StringToBaseState(string state)
        {
            switch (state)
            {
                case ("HUD"):
                    {
                        return GlobalManager.UIManager.HUD;
                    }
                case ("Pause"):
                    {
                        return GlobalManager.UIManager.Pause;
                    }
                case ("Settings"):
                    {
                        return GlobalManager.UIManager.Settings;
                    }
                case ("ControlMapping"):
                    {
                        return GlobalManager.UIManager.ControlMapping;
                    }
                case ("Inventory"):
                    {
                        return GlobalManager.UIManager.Inventory;
                    }
                case ("DeveloperPanel"):
                    {
                        return GlobalManager.UIManager.DeveloperPanel;
                    }
                default:
                    {
                        Debug.LogWarning($"[StateTranslator.StringToBaseState]: No suitable case found for {state}.");
                        return GlobalManager.UIManager.HUD;
                    }
            }
        }

        public static void DetermineStartingState(State state)
        {
            StateLineage.RecordState(ToBaseState(state));
            StateLineage.GetCurrentState().EnterState(GlobalManager.UIManager);
            StateLineage.GetCurrentState().OnEnableState(GlobalManager.UIManager);
        }
    }

}