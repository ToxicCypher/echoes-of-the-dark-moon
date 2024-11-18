namespace Amplifi
{
    using System.Collections.Generic;
    using UnityEngine;
    using UnityEngine.Audio;

    public class AmplifiAPIDemo : MonoBehaviour
    {
        [Header("Context")]
        [SerializeField] private AmplifiContext sfxContext;
        [SerializeField] private AmplifiContext musicContext;

        [Header("Audio")]
        [SerializeField] private List<AudioClip> soundEffect;
        [SerializeField] private AudioClip ambience;
        [SerializeField] private AudioClip music;
        
        [Header("Mixer")]
        [SerializeField] private AudioMixer mixer;
        [SerializeField] private AudioMixerSnapshot snapshot;

        private bool locked = false;

        /*SFX Calls*/
        public void OnInvokeSFXPressed()
        {
            if (locked) {
                Debug.Log("Amplifi Engine is locked. To unlock, execute AmplifiControlTower.UnBlockAudioSourceCreation() or AmplifiControlTower.RestartEngine().");
                return;
            }
            AmplifiEngine.Core.InvokeSoundEffect(soundEffect[Random.Range(0, soundEffect.Count)], sfxContext);
        }

        /*Music Calls*/
        public void OnTransitionMusicPressed()
        {
            if (locked)
            {
                Debug.Log("Amplifi Engine is locked. To unlock, execute AmplifiControlTower.UnBlockAudioSourceCreation() or AmplifiControlTower.RestartEngine().");
                return;
            }
            Debug.Log("Transitioning Music.");
            AmplifiEngine.Core.UpdateMusic(music, 1.0f, true, musicContext);
        }

        public void OnSilenceMusicPressed()
        {
            if (locked)
            {
                Debug.Log("Amplifi Engine is locked. To unlock, execute AmplifiControlTower.UnBlockAudioSourceCreation() or AmplifiControlTower.RestartEngine().");
                return;
            }
            Debug.Log("Turning off Music.");
            AmplifiEngine.Core.UpdateMusic(null, 1.0f, true, musicContext);
        }

        /*Ambience Calls*/
        public void OnEnableAmbiencePressed()
        {
            if (locked)
            {
                Debug.Log("Amplifi Engine is locked. To unlock, execute AmplifiControlTower.UnBlockAudioSourceCreation() or AmplifiControlTower.RestartEngine().");
                return;
            }
            Debug.Log("Enabling Ambience.");
            AmplifiEngine.Core.EnableAmbience(gameObject, ambience);
        }

        /*Snapshot Calls*/
        public void OnBlendSnapshot()
        {
            Debug.Log("Blending Snapshot.");
            AmplifiEngine.Core.BlendSnapshot(mixer, snapshot, 1.0f);
        }

        /*Snapshot Calls*/
        public void OnBlendDefaultSnapshot()
        {
            Debug.Log("Blending Snapshot.");
            AmplifiEngine.Core.BlendSnapshot(mixer, AmplifiMixerSupport.GetAudioMixerSnapshotByName(mixer, "Default"), 1.0f);
        }

        /*Utility Calls*/
        public void OnDecommissionAmplifi()
        {
            locked = true;
            Debug.Log("Deomissioning Amplifi Audio Sources and Locking the Engine.");
            AmplifiControlTower.Decommission();
        }

        public void OnRestartAmplifi()
        {
            locked = false;
            Debug.Log("Restarting Amplifi Engine.");
            AmplifiControlTower.RestartEngine();
        }

        public void OnLockAmplifi()
        {
            locked = true;
            Debug.Log("Locking Amplifi Engine.");
            AmplifiControlTower.BlockAudioSourceCreation();
        }

        public void OnUnlockAmplifi()
        {
            locked = false;
            Debug.Log("Unlocking Amplifi Engine.");
            AmplifiControlTower.UnBlockAudioSourceCreation();
        }
    }
}
