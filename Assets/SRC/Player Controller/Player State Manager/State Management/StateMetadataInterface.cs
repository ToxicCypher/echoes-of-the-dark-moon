using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

/*
 States are required to contain all metadata keys.
 Note the difference between State and Player metadata.
 */

public static class StateMetadataInterface
{

    /* State Grounded Check */
    public static bool StateIsGrounded(bool previous = false)
    {
        int index = 0;
        if (previous == true)
        {
            index = 1;
        }
        if (index < StateHistory.list.Count)
        {
            if (StateHistory.list[index].GetMetadata()["Grounded"] == true)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        else
        {
            Debug.LogWarning($"State at index {index} not available. Returning a default value of false.");
            return false;
        }
    }

    /* Get Animation for Current State */
    public static int GetStateAnimation()
    {
        if (StateHistory.list[0].GetMetadata().ContainsKey("Animation"))
        {
            return StateHistory.list[0].GetMetadata()["Animation"];
        }
        else
        {
            throw new System.Exception($"{StateHistory.list[0]} does not contain a metadata key 'Animation'.");
        }
    }

    /* Get Input Threshold for Current State */
    public static float GetStateInputThreshold(State? target = null)
    {
        /* If target, then get Input Threshold from specified state. */
        if (target != null)
        {
            if (StateTranslator.ToBaseState(target).GetMetadata().ContainsKey("Input Threshold"))
            {
                return StateTranslator.ToBaseState(target).GetMetadata()["Input Threshold"];
            }
            else
            {
                throw new System.Exception($"{target} does not contain a metadata key 'Input Threshold'.");
            }
        }

        /* If not target, then get Input Threshold from current state. */
        if (StateHistory.list[0].GetMetadata().ContainsKey("Input Threshold"))
        {
            return StateHistory.list[0].GetMetadata()["Input Threshold"];
        }
        else
        {
            throw new System.Exception($"{StateHistory.list[0]} does not contain a metadata key 'Input Threshold'.");
        }
    }

    /* Get Movement Style for Current State */
    public static string GetStateStyle()
    {
        if (StateHistory.list[0].GetMetadata().ContainsKey("Style"))
        {
            return StateHistory.list[0].GetMetadata()["Style"];
        }
        else
        {
            throw new System.Exception($"{StateHistory.list[0]} does not contain a metadata key 'Style'.");
        }
    }

    /* Get Animation Transition Durations for Current State */
    public static float GetStateTransitionDuration()
    {
        float defaultTime = 0.25f;
        if (StateHistory.list[0].GetMetadata().ContainsKey("Transition Durations"))
        {
            State previous = StateTranslator.ToState(StateHistory.GetPreviousState());
            Dictionary<State, float> durations = StateHistory.list[0].GetMetadata()["Transition Durations"];
            foreach (var state in durations.Keys)
            {
                if (previous == state)
                {
                    return durations[state];
                }
            }
            return defaultTime;
        }
        else
        {
            throw new System.Exception($"{StateHistory.list[0]} does not contain a metadata key 'Transition Durations'.");
        }
    }

    /* Get Maximum Speed for Current State */
    public static float GetStateMaxSpeed()
    {
        if (StateHistory.list[0].GetMetadata().ContainsKey("Max Speed"))
        {
            return StateHistory.list[0].GetMetadata()["Max Speed"];
        }
        else
        {
            throw new System.Exception($"{StateHistory.list[0]} does not contain a metadata key 'Max Speed'.");
        }
    }


    /* Get Full Metadata for Target State */
    public static Dictionary<string, dynamic> GetFullMetadata(State? target = null)
    {
        if (target != null)
        {
            return StateTranslator.ToBaseState(target).GetMetadata();
        }
        else
        {
            throw new System.Exception("Target state was not provided.");
        }
    }
}
