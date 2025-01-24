namespace TCG.Player
{
    using System.Collections.Generic;
    using UnityEngine;

    public class StateMetadata
    {
        public bool grounded { private get; set; }
        public bool useRootMotion { private get; set; }
        public string animation { private get; set; }
        public string blendParameter { private get; set; }
        public StateStyle style { private get; set; }
        public float maxSpeed { private get; set; }
        public Dictionary<State, float> transitionDurations { private get; set; }

        public StateMetadata(bool grounded, bool useRootMotion, string animation, string blendParameter, StateStyle style, float maxSpeed, Dictionary<State, float> transitionDurations)
        {
            this.grounded = grounded;
            this.useRootMotion = useRootMotion;
            this.animation = animation;
            this.blendParameter = blendParameter;
            this.style = style;
            this.maxSpeed = maxSpeed;
            this.transitionDurations = transitionDurations;
        }


        public bool GetGrounded()
        {
            return grounded;
        }

        public bool GetUseRootMotion()
        {
            return useRootMotion;
        }

        public int GetAnimationHash()
        {
            return Animator.StringToHash(animation);
        }

        public string GetBlendTreeParameter()
        {
            return blendParameter;
        }

        public StateStyle GetStyle()
        {
            return style;
        }

        public float GetMaxSpeed()
        {
            return maxSpeed;
        }

        public Dictionary<State, float> GetTransitionDurations()
        {
            return transitionDurations;
        }
    }

}