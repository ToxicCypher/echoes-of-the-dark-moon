using UnityEngine;

[CreateAssetMenu(fileName = "Weather Packet", menuName = "Temporal/Weather/Weather Packet")]
public class WeatherPacket : ScriptableObject
{
    /* Needs 
     - Particle System Prefab.
     - Weather Chance Weight.
     - Retention Chance Weight.
     - Audio / Amplifi Node for Ambience.
     - WeatherCondition enum.

     Function
     - Color match ambient light
     - Increase emission
     */

    [Header("Weather Packet Components")]
    [Tooltip("A Prefab containing the particle system.")]
    [SerializeField] private GameObject particles;
    [Tooltip("A Prefab containing the Ambient Amplifi node.")]
    [SerializeField] private GameObject amplifiNode;

    [Header("Weather Packet Behaviour")]
    [Tooltip("The probability that this weather packet will be selected.")]
    [Range(0, 100)]
    [SerializeField] private float selectionProbability;
    [Tooltip("The probability that this weather packet will be retained after each cycle.")]
    [Range(0, 100)]
    [SerializeField] private float retentionProbability;

}