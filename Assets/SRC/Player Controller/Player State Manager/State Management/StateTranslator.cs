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
            case TransientState:
                {
                    Debug.LogWarning($"[StateTranslator.ToState]: State returned is {State.Transient}. Is this intended?");
                    return State.Transient;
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
                    return GlobalObjectController.Player.Idle;
                }
            case (State.Walking):
                {
                    return GlobalObjectController.Player.Walking;
                }
            case (State.Running):
                {
                    return GlobalObjectController.Player.Running;
                }
            case (State.Jumping):
                {
                    return GlobalObjectController.Player.Jumping;
                }
            case (State.Falling):
                {
                    return GlobalObjectController.Player.Falling;
                }
            case (State.Transient):
                {
                    Debug.LogWarning($"[StateTranslator.ToBaseState]: State returned is {GlobalObjectController.Player.Transient}. Is this intended?");
                    return GlobalObjectController.Player.Transient;
                }
            default:
                {
                    Debug.LogWarning($"[StateTranslator.ToBaseState]: No suitable case found for {state}.");
                    return GlobalObjectController.Player.Idle;
                }
        }
    }

    public static BaseState StringToBaseState(string state)
    {
        switch (state)
        {
            case ("Idle"):
                {
                    return GlobalObjectController.Player.Idle;
                }
            case ("Walking"):
                {
                    return GlobalObjectController.Player.Walking;
                }
            case ("Running"):
                {
                    return GlobalObjectController.Player.Running;
                }
            case ("Jumping"):
                {
                    return GlobalObjectController.Player.Jumping;
                }
            case ("Falling"):
                {
                    return GlobalObjectController.Player.Falling;
                }
            case ("Transient"):
                {
                    Debug.LogWarning($"[StateTranslator.StringToBaseState]: State returned is {GlobalObjectController.Player.Transient}. Is this intended?");
                    return GlobalObjectController.Player.Transient;
                }
            default:
                {
                    Debug.LogWarning($"[StateTranslator.StringToBaseState]: No suitable case found for {state}.");
                    return GlobalObjectController.Player.Idle;
                }
        }
    }

    public static void DetermineStartingState(State startingState)
    {
        StateHistory.currentState = ToBaseState(startingState);
        StateHistory.RecordState(StateHistory.currentState);
        StateHistory.currentState.EnterState(GlobalObjectController.Player);
        StateHistory.currentState.OnEnableState(GlobalObjectController.Player);
    }
}
