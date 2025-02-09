namespace Amplifi
{
    using System.Collections;
    using UnityEngine;
    using System;

    /*
     Handles Ambience separate from the music tracks.
     */

    public class Ambience
    {
        private AmplifiConfig config;
        private AmplifiEngine amplifi;
        private AudioSourceRegistry audioSourceRegistry;
        private AmplifiCoroutineRegistry coroutineRegistry;

        /* Coroutines */
        private Coroutine adjustAmbienceVolume;

        public Ambience(AmplifiEngine amplifi, AmplifiConfig config, AudioSourceRegistry audioSourceRegistry, AmplifiCoroutineRegistry coroutineRegistry) {
            this.amplifi = amplifi;
            this.config = config;
            this.audioSourceRegistry = audioSourceRegistry;
            this.coroutineRegistry = coroutineRegistry;
        }

        public Guid EnableAmbience(AudioClip clip, float duration, GameObject node, AmplifiContext context = null)
        {
            Guid guid = Guid.NewGuid();
            AudioSource source = node.AddComponent<AudioSource>();
            audioSourceRegistry.Record(guid, source);
            source.clip = clip;
            source.volume = 0.0f;

            if (context != null)
            {
                source.priority = context.GetPriority();
                source.pitch = context.GetPitch();
                source.panStereo = context.GetStereoPan();
                source.spatialBlend = context.GetSpacialBlend();
                source.reverbZoneMix = context.GetReverbZoneMix();
                source.loop = context.GetLoop();
                source.dopplerLevel = context.GetDopplerLevel();
                source.spread = context.GetSpread();
                source.rolloffMode = context.GetVolumeRolloff();
                source.minDistance = context.GetMinimumDistance();
                source.maxDistance = context.GetMaximumDistance();
                source.outputAudioMixerGroup = context.GetAudioMixerGroup();
                source.mute = context.GetMute();
                source.bypassEffects = context.GetBypassEffects();
                source.bypassListenerEffects = context.GetBypassListenerEffects();
                source.bypassReverbZones = context.GetBypassReverbZones();
                source.ignoreListenerPause = context.GetIgnoreListenerPause();
                source.ignoreListenerVolume = context.GetIgnoreListenerVolume();
                if (context.GetScrub() == Scrub.Random)
                {
                    source.time = UnityEngine.Random.Range(0.0f, source.clip.length / Mathf.Abs(source.pitch));
                }
                else if (context.GetScrub() == Scrub.Half)
                {
                    source.time = source.clip.length / Mathf.Abs(source.pitch) * 0.5f;
                }
            }
            adjustAmbienceVolume = amplifi.StartCoroutine(AdjustAmbienceVolume(guid, source, duration, targetVolume: context != null ? context.GetVolume() : 1.0f));
            return guid;
        }

        private IEnumerator AdjustAmbienceVolume(Guid guid, AudioSource source, float duration, float targetVolume = 0.0f)
        {
            yield return new WaitForEndOfFrame();
            coroutineRegistry.Record(guid, adjustAmbienceVolume);

            source.Play();

            /* Adjust volume of the Ambience AudioSource. */
            float elapsed = 0.0f;
            float initialVolume = source.volume;
            while (elapsed < duration)
            {
                source.volume = Mathf.Lerp(initialVolume, targetVolume, TimeUtils.GetDynamicDeltaTime(duration, ref elapsed));
                yield return null;
            }
            source.volume = targetVolume;
            coroutineRegistry.Remove(guid);
        }

    }
}

