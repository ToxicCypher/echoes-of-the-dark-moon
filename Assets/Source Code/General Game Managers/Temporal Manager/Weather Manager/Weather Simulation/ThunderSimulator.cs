using UnityEngine;
using Amplifi;
using System.Collections;

public class ThunderLightingEffect : MonoBehaviour
{
    public Light lightningLight;
    public AudioClip thunderSound;
    public AmplifiContext context;

    /* Private Members */
    private float minInterval = 15f;
    private float maxInterval = 30f;
    private float flashDuration = 0.2f;
    private float thunderDelayMin = 0.5f;
    private float thunderDelayMax = 2f;
    private float maxLightIntensity = 2.0f;
    private float nextThunderTime;

    void Start()
    {
        ScheduleNextThunder();
    }

    void Update()
    {
        if (Time.time >= nextThunderTime)
        {
            StartCoroutine(TriggerThunderEffect());
            ScheduleNextThunder();
        }
    }

    private void ScheduleNextThunder()
    {
        nextThunderTime = Time.time + Random.Range(minInterval, maxInterval);
    }

    private IEnumerator TriggerThunderEffect()
    {
        int flashCount = Random.Range(1, 3);
        for (int i = 0; i < flashCount; i++)
        {
            float flashTime = Random.Range(0.05f, flashDuration);
            float flickerSpeed = 20f; 

            float elapsedTime = 0f;

            while (elapsedTime < flashTime)
            {
                elapsedTime += Time.deltaTime;

                float flickerIntensity = Mathf.PerlinNoise(Time.time * flickerSpeed, 0f) * maxLightIntensity;
                lightningLight.intensity = flickerIntensity;

                lightningLight.enabled = true;
                yield return null;
            }

            lightningLight.enabled = false;
            yield return new WaitForSeconds(Random.Range(0.05f, 0.2f));
        }

        float thunderDelay = Random.Range(thunderDelayMin, thunderDelayMax);
        yield return new WaitForSeconds(thunderDelay);

        if (thunderSound != null)
        {
            AmplifiEngine.Core.InvokeSoundEffect(thunderSound);
        }
    }

    private void OnDestroy()
    {
        
    }
}
