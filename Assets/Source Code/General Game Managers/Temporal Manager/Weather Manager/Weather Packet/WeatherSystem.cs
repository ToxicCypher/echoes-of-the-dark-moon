using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Amplifi;
using VDM;

[CreateAssetMenu(fileName = "Weather System", menuName = "Temporal/Weather/Weather System")]
public class WeatherSystem : ScriptableObject
{
    [Header("Weather System Prefab")]
    [Tooltip("A Prefab containing the particle system and other associated components.")]
    [SerializeField] public GameObject prefab;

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
    private AudioSource ambience;

    /* Prior Values. */
    private float priorFogStart;
    private float priorFogEnd;

    /*
     Current Needs
    - Spawn Weather smoothly.
    - Spawn Weather Immediately/Abruptly.
    - Decomissiom Weather Smoothly.

     */

    public void Init(Transform parent)
    {
        /* Prepare References. */
        if (prefab != null)
        {
            root = Instantiate(prefab, parent);
            system = root.GetComponent<ParticleSystem>();
            main = system.main;
            emission = system.emission;
        }

        /* Prepare Prior Values. */
        priorFogStart = RenderSettings.fogStartDistance;
        priorFogEnd = RenderSettings.fogEndDistance;

        /* Assign Current Weather. */
        Vault.Data().currentWeatherCondition = condition;
    }

    public void Spawn(Transform parent)
    {
        /* Comission Weather System. */
        Init(parent);
        if (prefab != null)
        {
            coroutines.Add(GlobalObjectController.TemporalManager.WeatherManager.StartCoroutine(UpdateParticleEmissions(rateOverTime, escalationDuration, true)));
            coroutines.Add(GlobalObjectController.TemporalManager.WeatherManager.StartCoroutine(FollowPlayer()));
            coroutines.Add(GlobalObjectController.TemporalManager.WeatherManager.StartCoroutine(RecolorParticles()));
        }
        coroutines.Add(GlobalObjectController.TemporalManager.WeatherManager.StartCoroutine(UpdateEnvironmentFogStartDistance(fogStart, escalationDuration)));
        coroutines.Add(GlobalObjectController.TemporalManager.WeatherManager.StartCoroutine(UpdateEnvironmentFogEndDistance(fogEnd, escalationDuration)));
    }

    public void SpawnImmediate(Transform parent)
    {
        /* Comission Weather System Immedately/Abruptly. (Used When Entering Game / Scene) */
        Init(parent);
        if (prefab != null)
        {
            coroutines.Add(GlobalObjectController.TemporalManager.WeatherManager.StartCoroutine(UpdateParticleEmissions(rateOverTime, 0, true)));
            coroutines.Add(GlobalObjectController.TemporalManager.WeatherManager.StartCoroutine(FollowPlayer()));
            coroutines.Add(GlobalObjectController.TemporalManager.WeatherManager.StartCoroutine(RecolorParticles()));
        }
        coroutines.Add(GlobalObjectController.TemporalManager.WeatherManager.StartCoroutine(UpdateEnvironmentFogStartDistance(fogStart, 0)));
        coroutines.Add(GlobalObjectController.TemporalManager.WeatherManager.StartCoroutine(UpdateEnvironmentFogEndDistance(fogEnd, 0)));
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
                    GlobalObjectController.TemporalManager.WeatherManager.StopCoroutine(coroutine);
                }
            }
            coroutines.Clear();
        }

        // HERE - Left off with.
        // Deomissioning the ambience for the WeatherSystem isnt working properly yet. Conflict with Amplifi. Best bet is,
        // I don't call it a stray audio source since it was created by amplifi, but I add the ability to
        // reference a coroutine by GUID assigned to the audio source using Amplifi to control it while it is working through the engine.
        if (prefab != null)
        {
            GlobalObjectController.TemporalManager.WeatherManager.StartCoroutine(UpdateParticleEmissions(0.0f, descalationDuration, false));
            AmplifiEngine.Core.AlterStray(ambience, descalationDuration);
        }
        GlobalObjectController.TemporalManager.WeatherManager.StartCoroutine(UpdateEnvironmentFogStartDistance(priorFogStart, descalationDuration));
        GlobalObjectController.TemporalManager.WeatherManager.StartCoroutine(UpdateEnvironmentFogEndDistance(priorFogEnd, descalationDuration));
        GlobalObjectController.TemporalManager.WeatherManager.StartCoroutine(TimeUtils.TimeToLive(root, descalationDuration));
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
    }

    private IEnumerator RecolorParticles()
    {
        if (recolor)
        {
            while (true)
            {
                main.startColor = RenderSettings.ambientLight + new Color(0.15f,0.15f,0.15f,1);
                yield return new WaitForSeconds(recolorInterval);
            }
        }
    }

    private IEnumerator FollowPlayer()
    {
        if (follow)
        {
            while(true)
            {
                root.transform.position = GlobalObjectController.Player.transform.position + (Vector3.up * height);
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

}