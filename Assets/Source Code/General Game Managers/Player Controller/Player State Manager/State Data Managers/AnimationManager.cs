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
