namespace Amplifi
{
    using UnityEngine;
    using UnityEngine.Audio;

    /*
     Handles Snapshots.
     */

    public class Snapshot
    {
        private AmplifiConfig config;
        private AmplifiEngine amplifi;

        public Snapshot(AmplifiEngine amplifi, AmplifiConfig config) { 
            this.amplifi = amplifi;
            this.config = config;

            /* Set initial Snapshot */
            if (config.baseSnapshot == null) { return; }
            config.baseSnapshot.TransitionTo(0.0f);
        }

        // This blend snapshot shit is not working.
        public void Blend(AudioMixer mixer, AudioMixerSnapshot snapshot, float duration)
        {
            AudioMixerSnapshot candidate = mixer.FindSnapshot(snapshot.name);
            if (candidate != null)
            {
                /* Blends w/ Scaled Time. */
                snapshot.TransitionTo(duration);
            }
            else
            {
                Debug.Log($"{mixer.name} does not contain Snapshot {snapshot.name}.");
            }
        }
    }
}
