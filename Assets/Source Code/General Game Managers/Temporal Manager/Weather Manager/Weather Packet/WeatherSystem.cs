using UnityEngine;
using System.Collections;
using System.Collections.Generic;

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
    [SerializeField] public float DescalationDuration;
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

    public void Create(Transform parent)
    {
        /* Prepare References. */
        root = Instantiate(prefab, parent);
        system = root.GetComponent<ParticleSystem>();
        main = system.main;
        emission = system.emission;

        /* Comission Weather System. */
        coroutines.Add(GlobalObjectController.TemporalManager.WeatherManager.StartCoroutine(UpdateParticleEmissions(rateOverTime, escalationDuration, true)));
        coroutines.Add(GlobalObjectController.TemporalManager.WeatherManager.StartCoroutine(UpdateEnvironmentFogStartDistance(fogStart, escalationDuration)));
        coroutines.Add(GlobalObjectController.TemporalManager.WeatherManager.StartCoroutine(UpdateEnvironmentFogEndDistance(fogEnd, escalationDuration)));
        coroutines.Add(GlobalObjectController.TemporalManager.WeatherManager.StartCoroutine(FollowPlayer()));
        coroutines.Add(GlobalObjectController.TemporalManager.WeatherManager.StartCoroutine(RecolorParticles()));
    }

    public void Destroy()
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

        // Decomission coroutines here.
    }

    private IEnumerator UpdateParticleEmissions(float target, float duration, bool initializing)
    {
        float current = initializing ? 0 : emission.rateOverTime.constant;
        float elapsed = 0;
        while (elapsed < duration)
        {
            emission.rateOverTime = Mathf.Lerp(current, target, elapsed / duration);
            elapsed += Time.deltaTime;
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
            RenderSettings.fogStartDistance = Mathf.Lerp(current, target, elapsed / duration);
            elapsed += Time.deltaTime;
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
            RenderSettings.fogEndDistance = Mathf.Lerp(current, target, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        RenderSettings.fogEndDistance = target;
    }

}