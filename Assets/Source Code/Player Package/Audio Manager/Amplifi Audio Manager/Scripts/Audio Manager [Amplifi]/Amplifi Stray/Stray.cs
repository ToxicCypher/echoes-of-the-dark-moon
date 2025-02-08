namespace Amplifi
{
    using System.Collections;
    using UnityEngine;
    using System;

    /*
     Handles the alterations of stray Audio Sources which may be decoupled AudioSources or AudioSources that have reference loss.
     */

    public class Stray
    {
        private AmplifiConfig config;
        private AmplifiEngine amplifi;
        private AudioSourceRegistry audioSourceRegistry;
        private AmplifiCoroutineRegistry coroutineRegistry;

        /* Coroutines */
        private Coroutine adjustStrayVolume;

        public Stray(AmplifiEngine amplifi, AmplifiConfig config, AudioSourceRegistry audioSourceRegistry, AmplifiCoroutineRegistry coroutineRegistry) {
            this.amplifi = amplifi;
            this.config = config;
            this.audioSourceRegistry = audioSourceRegistry;
            this.coroutineRegistry = coroutineRegistry;
        }

        public void UpdateStray(AudioSource source, float duration, float targetVolume = 0.0f)
        {
            Guid guid = Guid.NewGuid();
            adjustStrayVolume = amplifi.StartCoroutine(AdjustStrayVolume(guid, source, duration, targetVolume));
        }

        private IEnumerator AdjustStrayVolume(Guid guid, AudioSource source, float duration, float targetVolume = 0.0f)
        {
            yield return new WaitForEndOfFrame();
            coroutineRegistry.Record(guid, adjustStrayVolume);

            /* Adjust volume of the Stray AudioSource. */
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

