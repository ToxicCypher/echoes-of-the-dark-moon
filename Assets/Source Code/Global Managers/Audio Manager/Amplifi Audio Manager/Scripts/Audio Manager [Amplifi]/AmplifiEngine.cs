namespace Amplifi
{
    using System;
    using System.Collections;
    using UnityEngine;
    using UnityEngine.Audio;

    public class AmplifiEngine : MonoBehaviour
    {
        /* Actions/Events */
        public static Action OnAmbienceEnabled;
        public static Action OnMusicTransition;
        public static Action OnSoundEffectGenerated;
        public static Action OnSnapshotBlend;

        /* Configuration Declaration */
        [HideInInspector] public AmplifiConfig config;
        [SerializeField] public AudioMixerSnapshot baseSnapshot;
        [SerializeField] public AudioClip baseTrack;
        [SerializeField] public AmplifiContext baseTrackContext;
        [SerializeField] public float initialAudioEscalation;
        [SerializeField] public int duplicateLimit;

        /* Helper Object References */
        [HideInInspector] private SoundEffectRegistry sfxRegistry;
        [HideInInspector] private AudioSourceRegistry audioSourceRegistry;
        [HideInInspector] private AmplifiCoroutineRegistry coroutineRegistry;

        /* Other Object References */
        [HideInInspector] private SoundEffect sfx;
        [HideInInspector] private Music music;
        [HideInInspector] private Ambience ambience;
        [HideInInspector] private Snapshot snapshot;
        [HideInInspector] private Stray stray;

        /* Singleton */
        private static AmplifiEngine core;
        public static AmplifiEngine Core
        {
            get
            {
                if (core == null)
                {
                    core = FindObjectOfType<AmplifiEngine>();
                    if (core == null)
                    {
                        GameObject ae = new GameObject("Amplifi Engine");
                        core = ae.AddComponent<AmplifiEngine>();
                    }
                }
                return core;
            }
        }

        private void Awake()
        {
            if (core != null && core != this)
            {
                Destroy(gameObject);
                return;
            }
            else
            {
                core = this;
            }
            Initialize();
        }

        private void Initialize()
        {
            sfxRegistry = new SoundEffectRegistry();
            audioSourceRegistry = new AudioSourceRegistry();
            coroutineRegistry = new AmplifiCoroutineRegistry();

            /* Perform Setup */
            AmplifiControlTower.UnBlockAudioSourceCreation();
            AmplifiControlTower.StopAmplifiCoroutines();

            /* Clean registers. */
            sfxRegistry.ClearRegister();
            audioSourceRegistry.ClearRegister();
            coroutineRegistry.ClearRegister();

            /* Module setup. */
            config = new AmplifiConfig(baseSnapshot, baseTrack, baseTrackContext, initialAudioEscalation, duplicateLimit);
            sfx = new SoundEffect(Core, config, sfxRegistry, audioSourceRegistry, coroutineRegistry);
            music = new Music(Core, config, audioSourceRegistry, coroutineRegistry);
            ambience = new Ambience(Core, config, audioSourceRegistry, coroutineRegistry);
            snapshot = new Snapshot(Core, config);
            stray = new Stray(Core, config, audioSourceRegistry, coroutineRegistry);

            /* Invoke Initial UpdateMusic call. */
            if (baseTrack != null)
            {
                UpdateMusic(baseTrack, initialAudioEscalation, false, baseTrackContext);
            }
        }

        #region Function Document
        /// <summary>
        /// Invokes a single sound effect using the specified audio clip and context.
        /// </summary>
        /// <param name="clip">The audio clip to play as the sound effect.</param>
        /// <param name="context">The context in which the sound effect will be played. Optional.</param>
        /// <param name="parent">The parent transform to which the sound effect will be attached. Optional.</param>
        /// <param name="detatched">If true, the sound effect will be detached from its parent after being played. Default is false.</param>
        #endregion
        public void InvokeSoundEffect(AudioClip clip, AmplifiContext context = null, Transform parent = null, bool detatched = false)
        {
            if (AmplifiControlTower.IsLocked() == false)
            {
                OnSoundEffectGenerated?.Invoke();
                sfx.GenerateSoundEffect(clip, context, parent, detatched);
            }
        }

        #region Function Document
        /// <summary>
        /// Invokes a looping sound effect using the specified audio clip and context.
        /// </summary>
        /// <param name="clip">The audio clip to play as the looping sound effect.</param>
        /// <param name="context">The context in which the looping sound effect will be played. Optional.</param>
        /// <param name="parent">The parent transform to which the looping sound effect will be attached. Optional.</param>
        /// <param name="detatched">If true, the looping sound effect will be detached from its parent after being played. Default is false.</param>
        /// <returns>The GameObject that is playing the looping sound effect, or null if the control tower is locked.</returns>
        #endregion
        public GameObject InvokeLoopingSoundEffect(AudioClip clip, AmplifiContext context = null, Transform parent = null, bool detatched = false)
        {
            if (AmplifiControlTower.IsLocked() == false)
            {
                OnSoundEffectGenerated?.Invoke();
                return sfx.GenerateLoopedSoundEffect(clip, context, parent, detatched);
            }
            return null;
        }

        #region Function Document
        /// <summary>
        /// Enables ambient sound using the specified audio clip and context when triggered by an Amplifi Node.
        /// </summary>
        /// <param name="node">The GameObject representing the Amplifi Node triggering the ambience.</param>
        /// <param name="clip">The audio clip to play as the ambient sound. Optional.</param>
        /// <param name="context">The context in which the ambient sound will be played. Optional.</param>
        #endregion
        public Guid EnableAmbience(GameObject node, float duration = 0.0f, AudioClip clip = null, AmplifiContext context = null)
        {
            if (AmplifiControlTower.IsLocked() == false)
            {
                OnAmbienceEnabled?.Invoke();
                return ambience.EnableAmbience(clip, duration, node, context);
            }
            return Guid.Empty;
        }

        #region Function Document
        /// <summary>
        /// Transitions the music to a new track with the specified duration and context when triggered by an Amplifi Node.
        /// </summary>
        /// <param name="clip">The new audio clip to play as the music track.</param>
        /// <param name="duration">The duration of the transition. Default is 0.0f.</param>
        /// <param name="maintain">If true, maintains the current context during the transition. Default is false.</param>
        /// <param name="context">The context in which the music will be played. Optional.</param>
        /// <returns>The previously playing audio clip, or null if the engine is refusing new audio sources.</returns>
        #endregion
        public AudioClip UpdateMusic(AudioClip clip, float duration = 0.0f, bool maintain = false, AmplifiContext context = null, bool force = false)
        {
            if (AmplifiControlTower.IsLocked() == false)
            {
                OnMusicTransition?.Invoke();
                return music.TransitionTrack(clip, duration, maintain, context, force);
            } 
            else
            {
                return null;
            }
        }

        #region Function Document
        /// <summary>
        /// Blends the audio mixer to a new snapshot with the specified duration when triggered by an Amplifi Node.
        /// </summary>
        /// <param name="mixer">The audio mixer to blend.</param>
        /// <param name="snapshot">The new snapshot to blend to.</param>
        /// <param name="duration">The duration of the blend.</param>
        #endregion
        public void BlendSnapshot(AudioMixer mixer, AudioMixerSnapshot snapshot, float duration = 1.0f)
        {
            if (AmplifiControlTower.IsLocked() == false)
            {
                OnSnapshotBlend?.Invoke();
                this.snapshot.Blend(mixer, snapshot, duration);
            }
        }

        public void AlterStray(AudioSource source, float duration, float targetVolume = 0.0f)
        {
            if (AmplifiControlTower.IsLocked() == false)
            {
                stray.UpdateStray(source, duration, targetVolume);
            }
        }

        #region Function Document
        /// <summary>
        /// Gets the audio source registry.
        /// </summary>
        /// <returns>The audio source registry.</returns>
        #endregion
        public AudioSourceRegistry GetAudioSourceRegistry()
        {
            return audioSourceRegistry;
        }

        #region Function Document
        /// <summary>
        /// Gets the sound effect registry.
        /// </summary>
        /// <returns>The sound effect registry.</returns>
        #endregion
        public SoundEffectRegistry GetSoundEffectRegistry()
        {
            return sfxRegistry;
        }

        #region Function Document
        /// <summary>
        /// Gets the coroutine registry.
        /// </summary>
        /// <returns>The coroutine registry.</returns>
        #endregion
        public AmplifiCoroutineRegistry GetCoroutineRegistry()
        {
            return coroutineRegistry;
        }
    }
}
