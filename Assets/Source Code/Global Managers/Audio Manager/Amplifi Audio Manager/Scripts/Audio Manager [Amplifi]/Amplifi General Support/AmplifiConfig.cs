namespace Amplifi
{
    using UnityEngine;
    using UnityEngine.Audio;

    public class AmplifiConfig
    {
        public AudioMixerSnapshot baseSnapshot { get; set; }
        public AudioClip baseTrack { get; set; }
        public AmplifiContext baseTrackContext { get; set; }
        public float initialAudioEscalation { get; set; }
        public int duplicateLimit { get; set; }

        public AmplifiConfig(AudioMixerSnapshot baseSnapshot, AudioClip baseTrack, AmplifiContext baseTrackContext, float initialAudioEscalation, int duplicateLimit)
        {
            this.baseSnapshot = baseSnapshot;
            this.baseTrack = baseTrack;
            this.baseTrackContext = baseTrackContext;
            this.initialAudioEscalation = initialAudioEscalation;
            this.duplicateLimit = duplicateLimit;
        }
    }
}