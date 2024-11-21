using System.Collections;
using UnityEngine;

public class LightFlicker : MonoBehaviour
{

    /* Private Members */
    private Light pointLight;
    private float intensity;
    private float smoothing;

    [Header("Light Intesnity Constraints")]
    [Tooltip("The minimum intensity value of the target light source.")]
    [SerializeField] private float minimumIntensity;
    [Tooltip("The maximum intensity value of the target light source.")]
    [SerializeField] private float maximumIntensity;

    [Header("Intensity Smoothing Constraints")]
    [Tooltip("The minimum smoothness of the intensity transition.")]
    [SerializeField] private float minimumSmoothing;
    [Tooltip("The maximum smoothness of the intensity transition.")]
    [SerializeField] private float maximumSmoothing;

    [Header("Intensity Smoothing Constraints")]
    [Tooltip("The minimum interval between intensity transitions.")]
    [SerializeField] private float minimumInterval;
    [Tooltip("The maximum interval between intensity transitions.")]
    [SerializeField] private float maximumInterval;
     
    void Start()
    {
        pointLight = GetComponent<Light>();
        intensity = pointLight.intensity;
        StartCoroutine(StepRandomizer());
    }

    void Update()
    {

        pointLight.intensity = Mathf.Lerp(pointLight.intensity, intensity, Time.deltaTime * smoothing);
    }

    private IEnumerator StepRandomizer()
    {
        while (true)
        {
            intensity = Random.Range(minimumIntensity, maximumIntensity);
            smoothing = Random.Range(minimumSmoothing, maximumSmoothing);
            yield return new WaitForSeconds(Random.Range(minimumInterval, maximumInterval));
        }
    }
}

