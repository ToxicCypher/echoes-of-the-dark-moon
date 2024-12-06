using UnityEngine;
using System.Collections;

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

    public static IEnumerator GenericTimer(float duration, System.Action<bool> callback)
    {
        yield return new WaitForSeconds(duration);
        callback(true);
    }

    public static IEnumerator AnimationClipTimer(AnimationClip clip, bool delay, System.Action<bool> callback)
    {
        if (delay == true)
        {
            yield return new WaitForEndOfFrame();
        }
        yield return new WaitForSeconds(clip.length);
        callback(true);
    }
}
