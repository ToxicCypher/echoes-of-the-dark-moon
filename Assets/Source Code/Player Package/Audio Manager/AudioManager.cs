namespace TCG.Audio
{
    using UnityEngine;
    using VDM;
    using UnityEngine.Audio;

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
            PlayerPackage.UIManager.onMusicVolumeChanged -= SetMusicVolume;
            PlayerPackage.UIManager.onMusicVolumeChanged += SetMusicVolume;

            PlayerPackage.UIManager.onAmbienceVolumeChanged -= SetAmbienceVolume;
            PlayerPackage.UIManager.onAmbienceVolumeChanged += SetAmbienceVolume;

            PlayerPackage.UIManager.onSFXVolumeChanged -= SetSFXVolume;
            PlayerPackage.UIManager.onSFXVolumeChanged += SetSFXVolume;
        }

        private void Start()
        {
            /* Initialize Audio Settings. */
            SetMusicVolume(Vault.Data().musicVolume);
            SetAmbienceVolume(Vault.Data().ambienceVolume);
            SetSFXVolume(Vault.Data().sfxVolume);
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
    }

}