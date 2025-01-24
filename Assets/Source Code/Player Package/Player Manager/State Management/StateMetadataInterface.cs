namespace TCG.Player
{
    using System;
    using System.Collections.Generic;
    using UnityEngine;

    /*
     States are required to contain all metadata keys.
     Note the difference between State and Player metadata.
     */

    public static class StateMetadataInterface
    {

        private static bool initial = true;

        /* State Grounded Check */
        public static bool StateIsGrounded(bool previous = false)
        {
            int index = 0;
            if (previous == true)
            {
                index = 1;
            }
            if (index < StateLineage.list.Count)
            {
                return StateLineage.list[index].GetMetadata().GetGrounded();

            }
            else
            {
                if (initial)
                {
                    initial = false;
                }
                else
                {
                    Debug.LogWarning($"State at index {index} not available. Returning a default value of false.");
                }
                return false;
            }
        }

        /* Get Animation for Current State */
        public static int GetStateAnimation()
        {
            return StateLineage.list[0].GetMetadata().GetAnimationHash();
        }

        /* Get Input Threshold for Current State */
        public static float GetStateInputThreshold(State? target = null)
        {
            /* If target, then get Input Threshold from specified state. */
            if (target != null)
            {
                return StateTranslator.ToBaseState(target).GetMetadata().GetInputThreshold();
            }

            /* If not target, then get Input Threshold from current state. */
            return StateLineage.list[0].GetMetadata().GetInputThreshold();

        }

        /* Get Movement Style for Current State */
        public static StateStyle GetStateStyle()
        {
            return StateLineage.list[0].GetMetadata().GetStyle();
        }

        /* Get Animation Transition Durations for Current State */
        public static float GetStateTransitionDuration()
        {
            float defaultTime = 0.25f;
            State previous = StateTranslator.ToState(StateLineage.GetPreviousState());
            Dictionary<State, float> durations = StateLineage.list[0].GetMetadata().GetTransitionDurations();
            foreach (var state in durations.Keys)
            {
                if (previous == state)
                {
                    return durations[state];
                }
            }
            return defaultTime;
        }

        /* Get Maximum Speed for Current State */
        public static float GetStateMaxSpeed()
        {
            return StateLineage.list[0].GetMetadata().GetMaxSpeed();
        }


        /* Get Full Metadata for Target State, Return Current State Metadata if no Target Specified. */
        public static StateMetadata GetFullMetadata(State? target = null)
        {
            if (target != null)
            {
                return StateTranslator.ToBaseState(target).GetMetadata();
            }
            else
            {
                return StateLineage.list[0].GetMetadata();
            }
        }
    }

}