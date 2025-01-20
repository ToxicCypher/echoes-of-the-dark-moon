namespace TCG.Player
{
    using System.Collections.Generic;
    using UnityEngine;

    public class StateMetadata
    {
        public bool grounded { private get; set; }
        public string animation { private get; set; }
        public StateStyle style { private get; set; }
        public float maxSpeed { private get; set; }
        public float inputThreshold { private get; set; }
        public Dictionary<State, float> transitionDurations { private get; set; }

        public StateMetadata(bool grounded, string animation, StateStyle style, float maxSpeed, float inputThreshold, Dictionary<State, float> transitionDurations)
        {
            this.grounded = grounded;
            this.animation = animation;
            this.style = style;
            this.maxSpeed = maxSpeed;
            this.inputThreshold = inputThreshold;
            this.transitionDurations = transitionDurations;
        }


        public bool GetGrounded()
        {
            return grounded;
        }

        public int GetAnimationHash()
        {
            return Animator.StringToHash(animation);
        }

        public StateStyle GetStyle()
        {
            return style;
        }

        public float GetMaxSpeed()
        {
            return maxSpeed;
        }

        public float GetInputThreshold()
        {
            return inputThreshold;
        }

        public Dictionary<State, float> GetTransitionDurations()
        {
            return transitionDurations;
        }
    }

}