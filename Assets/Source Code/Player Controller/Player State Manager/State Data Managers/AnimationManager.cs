using UnityEngine;

public static class AnimationManager
{
    public static void PlayAnimation(AnimationClip clip)
    {
        GlobalObjectController.Player.animator.Play(clip.name);
    }

    public static void CrossfadeAnimation()
    {
        GlobalObjectController.Player.animator.CrossFadeInFixedTime(StateMetadataInterface.GetStateAnimation(), StateMetadataInterface.GetStateTransitionDuration(), 0);
    }

    public static void EnableAnimation() /*Deprecated*/
    {
        GlobalObjectController.Player.animator.SetBool(StateMetadataInterface.GetStateAnimation(), true);
    }

    public static void DisableAnimation() /*Deprecated*/
    {
        GlobalObjectController.Player.animator.SetBool(StateMetadataInterface.GetStateAnimation(), false);
    }

    /* Functions in this sub-class pertain to TransientState functionality. */
    public class Overriden
    {
        public static void CrossfadeAnimation(int animation)
        {
            GlobalObjectController.Player.animator.CrossFadeInFixedTime(animation, 0.25f, 0);
        }
    }

}
