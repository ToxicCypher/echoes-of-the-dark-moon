namespace TCG.Temporal
{
    using UnityEngine;
    using System.Collections;
    using System.Collections.Generic;
    using System;
    using Amplifi;
    using VDM;

    [CreateAssetMenu(fileName = "Weather System", menuName = "Temporal/Weather/Weather System")]
    public class WeatherSystem : ScriptableObject
    {
        [Header("Weather System Prefab")]
        [Tooltip("A Prefab containing the particle system and other associated components.")]
        [SerializeField] public GameObject prefab;
        [Tooltip("A list of additional prefabs to load.")]
        [SerializeField] public List<GameObject> subsystems;

        [Header("Weather System Audio")]
        [Tooltip("The ambience associated with this Weather System.")]
        [SerializeField] public AudioClip ambience;
        [Tooltip("The AmplifiContext Scriptable Object associated with this Weather System.")]
        [SerializeField] public AmplifiContext amplifiContext;
        [Tooltip("Volume to apply to the audio source outside of the volume provided by Amplifi Context. Leave as 0 for no override.")]
        [SerializeField] public float volumeOverride;

        [Header("Weather System Metadata")]
        [Tooltip("The WeatherCondition enum associated with this Weather System.")]
        [SerializeField] public WeatherCondition condition;

        [Header("Weather System Probability")]
        [Tooltip("The probability that this weather system will be selected.")]
        [Range(0, 100)]
        [SerializeField] public float selectionProbability;
        [Tooltip("The probability that this weather packet will be retained after each cycle.")]
        [Range(0, 100)]
        [SerializeField] public float retentionProbability;

        [Header("Weather System Bias")]
        [Tooltip("Apply bias towards selecting raining next. [0 = No bias, 1+ = bias] For example, 32 would have a 1/32 chance of returning a raining condition and skipping selection.")]
        [SerializeField] public int rainingSelectionBias;
        [Tooltip("Apply bias towards selecting storming next. [0 = No bias, 1+ = bias] For example, 32 would have a 1/32 chance of returning a raining condition and skipping selection.")]
        [SerializeField] public int stormingSelectionBias;

        [Header("Weather System Behaviour")]
        [Tooltip("The distance at which the fog begins.")]
        [SerializeField] public float fogStart;
        [Tooltip("The distance at which the fog ends.")]
        [SerializeField] public float fogEnd;
        [Tooltip("Height, relative to player position.")]
        [SerializeField] public float height;
        [Tooltip("Length of time it takes to escalate the weather to full effect.")]
        [SerializeField] public float escalationDuration;
        [Tooltip("Length of time it takes to descalate the weather to be destroyed.")]
        [SerializeField] public float descalationDuration;
        [Tooltip("Follow the X & Z coordinates of the player.")]
        [SerializeField] public bool follow;
        [Tooltip("How often (in seconds) the system position will realign with the player position.")]
        [SerializeField] public float followInterval;

        [Header("Weather System Settings")]
        [Tooltip("Recolor the particles so it matches the current ambient light of the scene.")]
        [SerializeField] public bool recolor;
        [Tooltip("How often (in seconds) the particles will be recolored to fit the current ambient light.")]
        [SerializeField] public float recolorInterval;
        [Tooltip("The number of particles emitted every second from this particle system.")]
        [SerializeField] public float rateOverTime;

        /* Track coroutine activity. */
        private List<Coroutine> coroutines = new List<Coroutine>();

        /* Reference to this spawned system. */
        private GameObject root;
        private ParticleSystem system;
        private ParticleSystem.MainModule main;
        private ParticleSystem.EmissionModule emission;
        private Guid amplifiID;
        private AudioSource source;
        private List<GameObject> instancedSubsystems = new List<GameObject>();

        public void Init(Transform parent)
        {
            /* Prepare References. */
            root = Instantiate(prefab, parent);
            root.TryGetComponent(out system);
            if (system != null)
            {
                main = system.main;
                emission = system.emission;
            }

            if (amplifiContext != null && volumeOverride != 0.0f)
            {
                amplifiContext.SetVolume(volumeOverride);
            }

            /* Assign Current Weather. */
            Vault.Data().currentWeatherCondition = WeatherConditionTranslator.WeatherConditionToString(condition);
        }

        public void Spawn(Transform parent, bool immediate = false)
        {
            /* Comission Weather System. */
            Init(parent);
            if (system != null)
            {
                coroutines.Add(PlayerPackage.TemporalManager.WeatherManager.StartCoroutine(UpdateParticleEmissions(rateOverTime, immediate ? 0 : escalationDuration, true)));
                coroutines.Add(PlayerPackage.TemporalManager.WeatherManager.StartCoroutine(FollowPlayer()));
                coroutines.Add(PlayerPackage.TemporalManager.WeatherManager.StartCoroutine(RecolorParticles()));
            }
            amplifiID = AmplifiEngine.Core.EnableAmbience(root, immediate ? 0 : escalationDuration, ambience, amplifiContext);
            coroutines.Add(PlayerPackage.TemporalManager.WeatherManager.StartCoroutine(UpdateEnvironmentFogStartDistance(fogStart, immediate ? 0 : escalationDuration)));
            coroutines.Add(PlayerPackage.TemporalManager.WeatherManager.StartCoroutine(UpdateEnvironmentFogEndDistance(fogEnd, immediate ? 0 : escalationDuration)));
        }

        public void Despawn()
        {
            /* Kill Active Coroutines. */
            if (coroutines.Count > 0)
            {
                foreach (Coroutine coroutine in coroutines)
                {
                    if (coroutine != null)
                    {
                        PlayerPackage.TemporalManager.WeatherManager.StopCoroutine(coroutine);
                    }
                }
                coroutines.Clear();
            }

            /* Decomission Weather System */
            if (system != null)
            {
                PlayerPackage.TemporalManager.WeatherManager.StartCoroutine(UpdateParticleEmissions(0.0f, descalationDuration, false));

                Coroutine coroutine = AmplifiEngine.Core.GetCoroutineRegistry().GetRegistrant(amplifiID, unregister: true);
                if (coroutine != null)
                {
                    AmplifiEngine.Core.StopCoroutine(coroutine);
                }

                source = AmplifiEngine.Core.GetAudioSourceRegistry().GetRegistrant(amplifiID, unregister: true);

                if (source != null)
                {
                    PlayerPackage.TemporalManager.WeatherManager.StartCoroutine(AdjustSystemVolume(descalationDuration));
                }
            }
            PlayerPackage.TemporalManager.WeatherManager.StartCoroutine(TimeUtils.TimeToLive(root, descalationDuration));
            foreach (GameObject instance in instancedSubsystems)
            {
                PlayerPackage.TemporalManager.WeatherManager.StartCoroutine(TimeUtils.TimeToLive(instance, descalationDuration * 0.25f));
            }
        }

        private IEnumerator UpdateParticleEmissions(float target, float duration, bool initial)
        {
            float current = initial ? 0 : emission.rateOverTime.constant;
            float elapsed = 0;
            while (elapsed < duration)
            {
                emission.rateOverTime = Mathf.Lerp(current, target, TimeUtils.GetDeltaTime(duration, ref elapsed));
                yield return null;
            }
            emission.rateOverTime = target;

            foreach (GameObject subsystem in subsystems)
            {
                instancedSubsystems.Add(Instantiate(subsystem, root.transform));
            }
        }

        private IEnumerator RecolorParticles()
        {
            if (recolor)
            {
                while (true)
                {
                    main.startColor = RenderSettings.ambientLight + new Color(0.15f, 0.15f, 0.15f, 1);
                    yield return new WaitForSeconds(recolorInterval);
                }
            }
        }

        private IEnumerator FollowPlayer()
        {
            if (follow)
            {
                while (true)
                {
                    root.transform.position = PlayerPackage.Player.transform.position + (Vector3.up * height);
                    yield return new WaitForSeconds(followInterval);
                }
            }
        }

        private IEnumerator UpdateEnvironmentFogStartDistance(float target, float duration)
        {
            float current = RenderSettings.fogStartDistance;
            float elapsed = 0;
            while (elapsed < duration)
            {
                RenderSettings.fogStartDistance = Mathf.Lerp(current, target, TimeUtils.GetDeltaTime(duration, ref elapsed));
                yield return null;
            }
            RenderSettings.fogStartDistance = target;
        }

        private IEnumerator UpdateEnvironmentFogEndDistance(float target, float duration)
        {
            float current = RenderSettings.fogEndDistance;
            float elapsed = 0;
            while (elapsed < duration)
            {
                RenderSettings.fogEndDistance = Mathf.Lerp(current, target, TimeUtils.GetDeltaTime(duration, ref elapsed));
                yield return null;
            }
            RenderSettings.fogEndDistance = target;
        }

        private IEnumerator AdjustSystemVolume(float duration, float targetVolume = 0.0f)
        {
            /* Adjust volume of the Stray AudioSource. */
            float elapsed = 0.0f;
            float initialVolume = source.volume;
            while (elapsed < duration)
            {
                source.volume = Mathf.Lerp(initialVolume, targetVolume, TimeUtils.GetDeltaTime(duration, ref elapsed));
                yield return null;
            }
            source.volume = targetVolume;
        }

    } 
}