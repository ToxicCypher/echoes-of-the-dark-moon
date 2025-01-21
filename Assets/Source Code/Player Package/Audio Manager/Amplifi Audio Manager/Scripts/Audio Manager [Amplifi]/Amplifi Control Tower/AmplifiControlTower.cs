
namespace Amplifi
{

    using System.Collections.Generic;
    using UnityEngine;
    using System;
    using System.Collections;
    using UnityEngine.Audio;

    public static class AmplifiControlTower
    {
        /* Actions/Events */
        public static Action OnEngineRestart;
        public static Action OnEngineDecommission;
        public static Action OnEngineLock;
        public static Action OnEngineUnlock;

        private static bool locked = false;

        #region Function Document
        /// <summary>
        /// Blocks the creation of new audio sources.
        /// </summary>
        /// <remarks>
        /// This method sets a flag that prevents new audio sources from being created within the Amplifi system.
        /// </remarks>
        #endregion
        public static void BlockAudioSourceCreation()
        {
            locked = true;
            OnEngineLock?.Invoke();
        }

        #region Function Document
        /// <summary>
        /// Unblocks the creation of new audio sources.
        /// </summary>
        /// <remarks>
        /// This method sets a flag that allows new audio sources to be created within the Amplifi system.
        /// </remarks>
        #endregion
        public static void UnBlockAudioSourceCreation() { 
            locked = false;
            OnEngineUnlock?.Invoke();
        }

        public static bool IsLocked()
        {
            if (locked == true)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        #region Function Document
        /// <summary>
        /// Restarts the audio engine by decommissioning existing audio sources and then unblocking new audio source creation.
        /// </summary>
        /// <param name="duration">The duration over which to decommission the audio sources. Default is 1.0f seconds.</param>
        #endregion
        public static void RestartEngine(float duration = 1.0f)
        {
            StopAmplifiCoroutines();
            DecommissionAudioSources(duration);
            UnBlockAudioSourceCreation();
            OnEngineRestart?.Invoke();
        }

        #region Function Document
        /// <summary>
        /// Rebuilds the Amplifi configuration with the specified parameters.
        /// </summary>
        /// <param name="baseSnapshot">The base audio mixer snapshot to be used in the configuration.</param>
        /// <param name="baseTrack">The base audio clip to be used as the initial track in the configuration.</param>
        /// <param name="baseTrackContext">The context for the base track, providing additional configuration details.</param>
        /// <param name="initialAudioEscalation">The initial audio escalation value, determining the starting audio level.</param>
        /// <param name="duplicateLimit">The limit on the number of duplicate audio sources allowed.</param>
        /// <remarks>
        /// This method updates the configuration of the AmplifiEngine singleton instance by creating a new instance
        /// of the <see cref="AmplifiConfig"/> class with the provided parameters. It is typically used to reset or
        /// reconfigure the audio settings of the Amplifi system at runtime.
        /// </remarks>
        #endregion
        public static void RebuildAmplifiConfiguration(AudioMixerSnapshot baseSnapshot, AudioClip baseTrack, AmplifiContext baseTrackContext, float initialAudioEscalation, int duplicateLimit)
        {
            AmplifiEngine.Core.config = new AmplifiConfig(baseSnapshot, baseTrack, baseTrackContext, initialAudioEscalation, duplicateLimit);
        }

        #region Function Document
        /// <summary>
        /// Decommissions the Amplifi audio system over a specified duration.
        /// </summary>
        /// <param name="duration">The duration over which to decommission the audio sources, in seconds. Default is 1.0 second.</param>
        /// <remarks>
        /// This method blocks the creation of new audio sources, stops all active Amplifi coroutines, and fades out existing audio sources over the specified duration.
        /// </remarks>
        #endregion
        public static void Decommission(float duration = 1.0f)
        {
            BlockAudioSourceCreation();
            StopAmplifiCoroutines();
            DecommissionAudioSources(duration);
            OnEngineDecommission?.Invoke();
        }

        #region Function Document
        /// <summary>
        /// Stops all active Amplifi coroutines.
        /// </summary>
        /// <remarks>
        /// This method iterates through all registered coroutines in the Amplifi engine and stops them. It also clears the coroutine registry.
        /// </remarks>
        #endregion
        public static void StopAmplifiCoroutines()
        {
            Dictionary<Guid, Coroutine> register = AmplifiEngine.Core.GetCoroutineRegistry().GetRegistry();
            foreach (Guid key in register.Keys)
            {
                if (register[key] != null)
                {
                    AmplifiEngine.Core.StopCoroutine(register[key]);
                }
            }
            AmplifiEngine.Core.GetCoroutineRegistry().ClearRegister();
        }

        #region Function Document
        /// <summary>
        /// Decommissions all audio sources over a specified duration.
        /// </summary>
        /// <param name="duration">The duration over which to decommission the audio sources, in seconds.</param>
        /// <remarks>
        /// This method fades out all registered audio sources over the specified duration by starting coroutines that gradually reduce their volume.
        /// </remarks>
        #endregion
        public static void DecommissionAudioSources(float duration = 1.0f)
        {
            Dictionary<Guid, AudioSource> register = AmplifiEngine.Core.GetAudioSourceRegistry().GetRegistry();
            if (register.Count > 0)
            {
                foreach (AudioSource source in register.Values)
                {
                    if (source != null)
                    {
                        AmplifiEngine.Core.StartCoroutine(DecommissionAudioSource(source, duration));
                    }
                }
            }
        }

        private static IEnumerator DecommissionAudioSource(AudioSource source, float duration = 1.0f)
        {
            float elapsed = 0.0f;
            float initialCurrentVolume = source.volume;
            while (elapsed < duration)
            {
                if (source == null)
                {
                    yield break;
                }
                source.volume = Mathf.Lerp(initialCurrentVolume, 0.0f, TimeUtils.GetUnscaledDeltaTime(duration, ref elapsed));
                yield return null;
            }
            source.volume = 0.0f;
        }

    }
}