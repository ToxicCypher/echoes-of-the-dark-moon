namespace TCG.Player
{
    using UnityEngine;
    using System.Collections;
    using UnityEngine.Animations.Rigging;

    public static class AnimationManager
    {
        public static void PlayAnimation(AnimationClip clip)
        {
            GlobalManager.Player.animator.Play(clip.name);
        }

        public static void CrossfadeAnimation()
        {
            GlobalManager.Player.animator.CrossFadeInFixedTime(StateMetadataInterface.GetStateAnimation(), StateMetadataInterface.GetStateTransitionDuration(), 0);
        }

        public static void SetBlendParameter(string parameter, float value)
        {
            GlobalManager.Player.animator.SetFloat(parameter, value);
        }

        public static void ToggleRootMotion()
        {
            GlobalManager.Player.animator.applyRootMotion = StateMetadataInterface.GetFullMetadata().GetUseRootMotion();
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

        public static void ApplySpinalTilt(Vector2 moveInput, float magnitude)
        {
            float zTilt = GlobalManager.Player.spineConstraint.localRotation.z + (-RotationManager.MovingTowardRotation() * (magnitude * SpeedManager.current));
            Quaternion targetRotation = Quaternion.Euler(GlobalManager.Player.spineConstraint.localRotation.x, GlobalManager.Player.spineConstraint.localRotation.y, zTilt);
            GlobalManager.Player.spineConstraint.localRotation = Quaternion.Slerp(GlobalManager.Player.spineConstraint.localRotation, targetRotation, Time.deltaTime * 2.0f);
        }
    }

}