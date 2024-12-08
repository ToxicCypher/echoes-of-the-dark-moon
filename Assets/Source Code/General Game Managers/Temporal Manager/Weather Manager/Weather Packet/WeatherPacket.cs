using UnityEngine;

[CreateAssetMenu(fileName = "Weather Packet", menuName = "Temporal/Weather/Weather Packet")]
public class WeatherPacket : ScriptableObject
{
    /* Needs 
     - Particle System Prefab.
     - Weather Chance Weight.
     - Retention Chance Weight.
     - WeatherCondition enum.

     Function
     - Color match ambient light
     - Increase emission
     */

    [Header("Weather Packet Components")]
    [Tooltip("A Prefab containing the particle system and other associated components.")]
    [SerializeField] private GameObject system;

    [Header("Weather Packet Metadata")]
    [Tooltip("The WeatherCondition enum associated with this Weather Packet.")]
    [SerializeField] private WeatherCondition condition;

    [Header("Weather Packet Probability")]
    [Tooltip("The probability that this weather packet will be selected.")]
    [Range(0, 100)]
    [SerializeField] private float selectionProbability;
    [Tooltip("The probability that this weather packet will be retained after each cycle.")]
    [Range(0, 100)]
    [SerializeField] private float retentionProbability;

    [Header("Weather Packet Behaviour")]
    [Tooltip("Follow the X & Z coordinates of the player.")]
    [SerializeField] private bool follow;


}