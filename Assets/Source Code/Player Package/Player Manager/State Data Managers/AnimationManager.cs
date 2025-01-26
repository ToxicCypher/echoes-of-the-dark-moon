namespace TCG.Player
{
    using UnityEngine;
    using System.Collections;
    using UnityEngine.Animations.Rigging;

    public static class AnimationManager
    {
        public static void PlayAnimation(AnimationClip clip)
        {
            PlayerPackage.Player.animator.Play(clip.name);
        }

        public static void CrossfadeAnimation()
        {
            PlayerPackage.Player.animator.CrossFadeInFixedTime(StateMetadataInterface.GetStateAnimation(), StateMetadataInterface.GetStateTransitionDuration(), 0);
        }

        public static void SetBlendParameter(string parameter, float value)
        {
            PlayerPackage.Player.animator.SetFloat(parameter, value);
        }

        public static void ToggleRootMotion()
        {
            PlayerPackage.Player.animator.applyRootMotion = StateMetadataInterface.GetFullMetadata().GetUseRootMotion();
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
            float zTilt = PlayerPackage.Player.spineConstraint.localRotation.z + (-RotationManager.MovingTowardRotation() * (magnitude * SpeedManager.current));
            Quaternion targetRotation = Quaternion.Euler(PlayerPackage.Player.spineConstraint.localRotation.x, PlayerPackage.Player.spineConstraint.localRotation.y, zTilt);
            PlayerPackage.Player.spineConstraint.localRotation = Quaternion.Slerp(PlayerPackage.Player.spineConstraint.localRotation, targetRotation, Time.deltaTime * 2.0f);
        }
    }

}