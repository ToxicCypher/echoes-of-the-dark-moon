namespace Amplifi
{
    using System.Collections;
    using UnityEngine;
    using System;

    /*
     Manage SFX instancing.
     */

    public class SoundEffect
    {
        private AmplifiConfig config;
        private AmplifiEngine amplifi;
        private SoundEffectRegistry sfxRegistry;
        private AudioSourceRegistry audioSourceRegistry;
        private AmplifiCoroutineRegistry coroutineRegistry;

        /* Coroutines */
        private Coroutine generate;

        public SoundEffect(AmplifiEngine amplifi, AmplifiConfig config, SoundEffectRegistry sfxRegistry, AudioSourceRegistry audioSourceRegistry, AmplifiCoroutineRegistry coroutineRegistry) {
            this.amplifi = amplifi;
            this.config = config;
            this.sfxRegistry = sfxRegistry;
            this.audioSourceRegistry = audioSourceRegistry;
            this.coroutineRegistry = coroutineRegistry;
        }

        public void GenerateSoundEffect(AudioClip clip, AmplifiContext context = null, Transform parent = null, bool detatched = false)
        {
            if (sfxRegistry.IsEligible(clip.name, context, config.duplicateLimit) == true)
            {
                Guid guid = Guid.NewGuid();
                generate = amplifi.StartCoroutine(Generate(guid, clip, context, parent, detatched));
            }
        }

        private IEnumerator Generate(Guid guid, AudioClip clip, AmplifiContext context = null, Transform parent = null, bool detatched = false)
        {
            yield return new WaitForEndOfFrame();
            coroutineRegistry.Record(guid, generate);
            sfxRegistry.Record(clip.name);
            GameObject container = new GameObject(clip.name);
            AudioSource source = container.AddComponent<AudioSource>();
            audioSourceRegistry.Record(guid, source);

            /* Set Parent If Available */
            if (parent != null)
            {
                container.transform.position = parent.transform.position;
            }
            if (detatched == false)
            {
                container.transform.parent = parent;
            }
            else
            {
                container.transform.parent = null;
            }

            source.clip = clip;

            /* Apply Amplifi Context Settings */
            if (context != null)
            {
                source.priority = context.GetPriority();
                source.volume = context.GetVolume();
                source.pitch = context.GetPitch();
                source.panStereo = context.GetStereoPan();
                source.spatialBlend = context.GetSpacialBlend();
                source.reverbZoneMix = context.GetReverbZoneMix();
                source.loop = false;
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
            }

            source.Play();
            yield return new WaitForSecondsRealtime(clip.length / Mathf.Abs(source.pitch));
            coroutineRegistry.Remove(guid);
            sfxRegistry.Remove(clip.name);
            audioSourceRegistry.Remove(guid);
            UnityEngine.Object.Destroy(container);
        }

        public GameObject GenerateLoopedSoundEffect(AudioClip clip, AmplifiContext context = null, Transform parent = null, bool detatched = false)
        {
            if (sfxRegistry.IsEligible(clip.name, context, config.duplicateLimit) == true)
            {
                GameObject container = new GameObject(clip.name);
                AudioSource source = container.AddComponent<AudioSource>();

                /* Set position to parent position if available. */
                if (parent != null)
                {
                    container.transform.position = parent.transform.position;
                }

                /* Set Parent If Available */
                if (detatched == false)
                {
                    container.transform.parent = parent;
                }
                else
                {
                    container.transform.parent = null;
                }

                source.clip = clip;

                /* Apply Amplifi Context Settings */
                if (context != null)
                {
                    source.priority = context.GetPriority();
                    source.volume = context.GetVolume();
                    source.pitch = context.GetPitch();
                    source.panStereo = context.GetStereoPan();
                    source.spatialBlend = context.GetSpacialBlend();
                    source.reverbZoneMix = context.GetReverbZoneMix();
                    source.loop = true;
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
                }
                source.Play();
                return container;
            }
            else
            {
                return null;
            }
        }
    }
}

