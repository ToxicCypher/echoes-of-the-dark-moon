namespace TCG.Audio
{
    using UnityEngine;
    using VDM;
    using UnityEngine.Audio;
    using Amplifi;
    using TCG.Scenes;
    using UnityEngine.SceneManagement;

    public class AudioManager : MonoBehaviour
    {

        [Header("Audio Settings Components")]
        [Tooltip("Audio Mixer containing master mixer.")]
        [SerializeField] private AudioMixer mixer;

        [Header("Exposed Mixer Parameters")]
        [SerializeField] private string ambienceVolumeParameter;
        [SerializeField] private string sfxVolumeParameter;
        [SerializeField] private string musicVolumeParameter;

        [Header("Exposed Mixer Parameters")]
        [SerializeField] private AudioMixerSnapshot menuingMixerSnapshot;
        [SerializeField] private AudioMixerSnapshot inGameMixerSnapshot;

        private void Awake()
        {
            /* Subscribe to Delegates */
            GlobalManager.UIManager.onMusicVolumeChanged -= SetMusicVolume;
            GlobalManager.UIManager.onMusicVolumeChanged += SetMusicVolume;

            GlobalManager.UIManager.onAmbienceVolumeChanged -= SetAmbienceVolume;
            GlobalManager.UIManager.onAmbienceVolumeChanged += SetAmbienceVolume;

            GlobalManager.UIManager.onSFXVolumeChanged -= SetSFXVolume;
            GlobalManager.UIManager.onSFXVolumeChanged += SetSFXVolume;
        }

        private void Start()
        {
            /* Initialize Audio Settings. */
            SetMusicVolume(Vault.Data().musicVolume);
            SetAmbienceVolume(Vault.Data().ambienceVolume);
            SetSFXVolume(Vault.Data().sfxVolume);

            /* Temporarily Subscribe to SceneLoaded Event. */
            SceneManager.sceneLoaded += SceneLoaded;
        }

        /* Get the specified AudioMixer. */
        public AudioMixer GetMixer()
        {
            return mixer;
        }

        /* Get Mixer Snapshot Used While in Menu. */
        public AudioMixerSnapshot GetMenuingMixerSnapshot()
        {
            return menuingMixerSnapshot;
        }

        /* Get 'Default' Mixer Snapshot Used While in Game. */
        public AudioMixerSnapshot GetInGameMixerSnapshot()
        {
            return inGameMixerSnapshot;
        }

        /* Get Music Volume from Mixer. */
        private float GetMusicVolume()
        {
            float volume = 0.0f;
            if (mixer.GetFloat(musicVolumeParameter, out volume) == true)
            {
                return volume;
            }
            else
            {
                throw new System.Exception($"Master mixer does not contain an exposed parameter named \"{musicVolumeParameter}\".");
            }
        }

        /* Set Music Volume in Mixer & Persist the Value. */
        private void SetMusicVolume(float targetVolume, bool bypassPersistence = false)
        {
            if (GetMusicVolume() != targetVolume)
            {
                if (!bypassPersistence) { Vault.Data().musicVolume = targetVolume; }
                mixer.SetFloat(musicVolumeParameter, targetVolume);
            }
        }

        /* Get Ambience Volume from Mixer. */
        private float GetAmbienceVolume()
        {
            float volume = 0.0f;
            if (mixer.GetFloat(ambienceVolumeParameter, out volume) == true)
            {
                return volume;
            }
            else
            {
                throw new System.Exception($"Master mixer does not contain an exposed parameter named \"{ambienceVolumeParameter}\".");
            }
        }

        /* Set Ambience Volume in Mixer & Persist the Value. */
        private void SetAmbienceVolume(float targetVolume, bool bypassPersistence = false)
        {
            if (GetAmbienceVolume() != targetVolume)
            {
                if (!bypassPersistence) { Vault.Data().ambienceVolume = targetVolume; }
                mixer.SetFloat(ambienceVolumeParameter, targetVolume);
            }
        }

        /* Get SFX Volume from Mixer. */
        private float GetSFXVolume()
        {
            float volume = 0.0f;
            if (mixer.GetFloat(sfxVolumeParameter, out volume) == true)
            {
                return volume;
            }
            else
            {
                throw new System.Exception($"Master mixer does not contain an exposed parameter named \"{sfxVolumeParameter}\".");
            }
        }

        /* Set SFX Volume in Mixer & Persist the Value. */
        private void SetSFXVolume(float targetVolume, bool bypassPersistence = false)
        {
            if (GetSFXVolume() != targetVolume)
            {
                if (!bypassPersistence) { Vault.Data().sfxVolume = targetVolume; }
                mixer.SetFloat(sfxVolumeParameter, targetVolume);
            }
        }

        private void SceneLoaded(Scene scene, LoadSceneMode mode)
        {
            /* Unlock Amplifi. */
            AmplifiControlTower.UnBlockAudioSourceCreation();

            /* Start scenes Audio Track. */
            SceneMetadata sceneMetadata = SceneSearchUtils.FindSceneMetadata();
            AmplifiEngine.Core.UpdateMusic(clip: sceneMetadata.track, duration: AmplifiEngine.Core.config.initialAudioEscalation, maintain: true, context: AmplifiEngine.Core.config.baseTrackContext, force: true);
        }

    }

}