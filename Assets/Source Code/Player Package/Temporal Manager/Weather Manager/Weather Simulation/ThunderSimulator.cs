namespace TCG.Temporal
{
    using UnityEngine;
    using Amplifi;
    using System.Collections;

    public class ThunderSimulator : MonoBehaviour
    {
        [Header("Thunder Components")]
        [SerializeField] private Light lightningLight;
        [SerializeField] private AudioClip thunderSound;
        [SerializeField] private AmplifiContext context;

        [Header("Thunder Attributes [Interval]")]
        [SerializeField] private float minimumInterval;
        [SerializeField] private float maximumInterval;

        [Header("Thunder Attributes [Flash Count]")]
        [SerializeField] private int minimumFlashCount;
        [SerializeField] private int maximumFlashCount;

        [Header("Thunder Attributes [Flash Length / Duration]")]
        [SerializeField] private float minimumFlashDuration;
        [SerializeField] private float maximumFlashDuration;

        [Header("Thunder Attributes [Flicker Speed]")]
        [SerializeField] private float minimumFlickerSpeed;
        [SerializeField] private float maximumFlickerSpeed;

        [Header("Thunder Attributes [SFX Delay]")]
        [SerializeField] private float minimumThunderDelay;
        [SerializeField] private float maximumThunderDelay;

        [Header("Thunder Attributes [Light Intensity]")]
        [SerializeField] private float minimumLightIntensity;
        [SerializeField] private float maximumLightIntensity;

        /* Private Members */
        private float nextThunderTime;

        void Start()
        {
            /* Schedule initial thunder. */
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
            nextThunderTime = Time.time + Random.Range(minimumInterval, maximumInterval);
        }

        private IEnumerator TriggerThunderEffect()
        {
            /* Generate Flash Count */
            for (int i = 0; i < Random.Range(minimumFlashCount, maximumFlashCount); i++)
            {

                /* Generate Flash Duration */
                float duration = Random.Range(minimumFlashDuration, maximumFlashDuration);
                float elapsed = 0f;

                /* Perform Flicker */
                while (elapsed < duration)
                {
                    TimeUtils.GetDeltaTime(duration, ref elapsed);
                    float intensity = Mathf.PerlinNoise(Time.time * Random.Range(minimumFlickerSpeed, maximumFlickerSpeed), 0f) * Random.Range(minimumLightIntensity, maximumLightIntensity);
                    lightningLight.intensity = intensity;
                    lightningLight.enabled = true;
                    yield return null;
                }

                /* Reset to Original State */
                lightningLight.enabled = false;
                yield return new WaitForSeconds(Random.Range(0.05f, 0.2f));
            }

            /* Delay Between Flash and SFX */
            yield return new WaitForSeconds(Random.Range(minimumThunderDelay, maximumThunderDelay));

            /* Play Thunder SFX */
            if (thunderSound != null)
            {
                AmplifiEngine.Core.InvokeSoundEffect(thunderSound);
            }
        }
    }

}