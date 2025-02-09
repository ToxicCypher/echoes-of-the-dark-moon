namespace Amplifi
{
    using System.Collections;
    using UnityEngine;
    using System;

    /*
     Manage audio tracks and track transitions.
     */

    public class Music
    {
        private AmplifiConfig config;
        private AmplifiEngine amplifi;
        private AudioSourceRegistry audioSourceRegistry;
        private AmplifiCoroutineRegistry coroutineRegistry;

        /* Reference to the AudioSource GUID's. */
        private Guid currentAudioSourceGuid = Guid.NewGuid();
        private Guid nextAudioSourceGuid = Guid.NewGuid();

        /* Reference to the AudioSource's. */
        private AudioSource current;
        private AudioSource next;

        /* Coroutines */
        private Coroutine transitionCurrentAudioSource;
        private Coroutine transitionNextAudioSource;

        private AudioClip previous;

        public Music(AmplifiEngine amplifi, AmplifiConfig config, AudioSourceRegistry audioSourceRegistry, AmplifiCoroutineRegistry coroutineRegistry) {
            this.amplifi = amplifi;
            this.config = config;
            this.audioSourceRegistry = audioSourceRegistry;
            this.coroutineRegistry = coroutineRegistry;

            /* Destroy pre-existing AudioSource components. */
            AudioSource[] sources = amplifi.gameObject.GetComponents<AudioSource>();
            foreach (AudioSource source in sources)
            {
                UnityEngine.Object.Destroy(source);
            }

            /* Initialize AudioSource components. */
            current = amplifi.gameObject.AddComponent<AudioSource>();
            next = amplifi.gameObject.AddComponent<AudioSource>();

            /* Initialize volume. */
            current.volume = 0.0f;
            next.volume = 0.0f;

            /* Add current and next to registry. */
            audioSourceRegistry.Record(currentAudioSourceGuid, current);
            audioSourceRegistry.Record(nextAudioSourceGuid, next);
        }

        private void ConfigureAudioSource(AudioSource source, AudioClip clip, AmplifiContext context = null, bool maintain = false, bool ignoreVolume = false)
        {
            source.clip = clip;

            /* If true, do not set the volume. */
            if (ignoreVolume == false)
            {
                source.volume = 0.0f;
            }

            /* Configure target AudioSource based on context if provided. If not, default values are used. */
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
                if (context.GetScrub() == Scrub.Random && maintain == false)
                {
                    source.time = UnityEngine.Random.Range(0.0f, source.clip.length / Mathf.Abs(source.pitch));
                }
                else if (context.GetScrub() == Scrub.Half && maintain == false)
                {
                    source.time = source.clip.length / Mathf.Abs(source.pitch) * 0.5f;
                }
            }
        }

        public AudioClip TransitionTrack(AudioClip clip, float duration = 0.0f, bool maintain = false, AmplifiContext context = null, bool force = false)
        {

            /* If the current source is null, there is no need to perform a full transition. */
            if (current == null)
            {
                return null;
            }


            if (previous == clip && force == false)
            {
                return clip;
            }
            else
            {
                previous = clip;
            }

            if (transitionNextAudioSource != null)
            {
                amplifi.StopCoroutine(transitionNextAudioSource);
                coroutineRegistry.Remove(nextAudioSourceGuid);
            }
            if (transitionCurrentAudioSource != null)
            {
                amplifi.StopCoroutine(transitionCurrentAudioSource);
                coroutineRegistry.Remove(currentAudioSourceGuid);
            }

            /* Swap current and next AudioSources. */
            SwapAudioSources();

            /* Initialize Current AudioSource. */
            ConfigureAudioSource(next, clip, context, maintain, true);

            /* Kick-off track transition process. */
            amplifi.StartCoroutine(PerformTransition(duration, maintain, targetVolume: context != null ? context.GetVolume() : 1.0f));

            return current.clip;
        }

        private IEnumerator PerformTransition(float duration, bool maintain, float targetVolume)
        {
            /* When current is null, no need to de-escalate the volume / destroy the AudioSource. */
            if (current != null)
            {
                transitionCurrentAudioSource = amplifi.StartCoroutine(TransitionCurrentAudioSource(duration, 0.0f));
            }
            transitionNextAudioSource = amplifi.StartCoroutine(TransitionNextAudioSource(duration, maintain, targetVolume));
            yield return transitionNextAudioSource;

        }

        private void SwapAudioSources()
        {
            /* Stop the "current" audio source transition if it is playing before swapping audio sources. */
            if (transitionCurrentAudioSource != null)
            {
                coroutineRegistry.Remove(currentAudioSourceGuid);
                CreateCadaverAudioSource();
                current.volume = 0.0f;
            }

            /* Swap Current and Next AudioSources. */
            var temp = current;
            current = next;
            next = temp;
        }

        private void CreateCadaverAudioSource()
        {
            AudioSource cadaver = amplifi.gameObject.AddComponent<AudioSource>();
            cadaver.clip = current.clip;
            cadaver.volume = current.volume;
            cadaver.time = current.time;
            cadaver.pitch = current.pitch;
            cadaver.priority = current.priority;
            cadaver.panStereo = current.panStereo;
            cadaver.spatialBlend = current.spatialBlend;
            cadaver.reverbZoneMix = current.reverbZoneMix;
            cadaver.loop = current.loop;
            cadaver.dopplerLevel = current.dopplerLevel;
            cadaver.spread = current.spread;
            cadaver.rolloffMode = current.rolloffMode;
            cadaver.minDistance = current.minDistance;
            cadaver.maxDistance = current.maxDistance;
            cadaver.outputAudioMixerGroup = current.outputAudioMixerGroup;
            cadaver.mute = current.mute;
            cadaver.bypassEffects = current.bypassEffects;
            cadaver.bypassListenerEffects = current.bypassListenerEffects;
            cadaver.bypassReverbZones = current.bypassReverbZones;
            cadaver.ignoreListenerPause = current.ignoreListenerPause;
            cadaver.ignoreListenerVolume = current.ignoreListenerVolume;
            amplifi.StartCoroutine(AdjustSourceVolume(cadaver));
        }

        private IEnumerator TransitionCurrentAudioSource(float duration, float targetVolume)
        {
            yield return new WaitForEndOfFrame();
            audioSourceRegistry.Remove(currentAudioSourceGuid);
            currentAudioSourceGuid = Guid.NewGuid();
            coroutineRegistry.Record(currentAudioSourceGuid, transitionCurrentAudioSource);
            audioSourceRegistry.Record(currentAudioSourceGuid, current);

            /* Turn down current AudioSource. */
            float elapsed = 0.0f;
            float initialVolume = current.volume;
            while (current.volume > targetVolume)
            {
                current.volume = Mathf.Lerp(initialVolume, targetVolume, TimeUtils.GetDynamicDeltaTime(duration, ref elapsed));
                yield return null;
            }
            current.volume = targetVolume;
            coroutineRegistry.Remove(currentAudioSourceGuid);
        }

        private IEnumerator TransitionNextAudioSource(float duration, bool maintain, float targetVolume)
        {
            yield return new WaitForEndOfFrame();
            audioSourceRegistry.Remove(nextAudioSourceGuid);
            nextAudioSourceGuid = Guid.NewGuid();
            coroutineRegistry.Record(nextAudioSourceGuid, transitionNextAudioSource);
            audioSourceRegistry.Record(nextAudioSourceGuid, next);

            /* Play AudioSource is not already playing. */
            if (next.isPlaying == false)
            {
                next.Play();
            }

            if (maintain == true && next.clip != null)
            {
                if (current.time <= (next.clip.length / Mathf.Abs(next.pitch)))
                {
                    next.time = current.time;
                }
            }

            /* Turn up next AudioSource. */
            float elapsed = 0.0f;
            float initialVolume = next.volume;
            while (next.volume < targetVolume)
            {
                next.volume = Mathf.Lerp(initialVolume, targetVolume, TimeUtils.GetDynamicDeltaTime(duration, ref elapsed));
                yield return null;
            }
            next.volume = targetVolume;
            coroutineRegistry.Remove(nextAudioSourceGuid);
        }

        private IEnumerator AdjustSourceVolume(AudioSource source)
        {
            yield return new WaitForEndOfFrame();
            if (source == null)
            {
                Debug.LogWarning("The AudioSource parameter 'source', cannot be null.");
                yield break;
            }

            if (source.isPlaying == false)
            {
                source.Play();
            }

            float elapsed = 0.0f;
            float initialVolume = source.volume;
            while (source.volume != 0.0f) 
            {
                source.volume = Mathf.Lerp(initialVolume, 0.0f, TimeUtils.GetDynamicDeltaTime(1.0f, ref elapsed));
                yield return null;
            }
            source.volume = 0.0f;
            GameObject.Destroy(source);
        }
    }
}