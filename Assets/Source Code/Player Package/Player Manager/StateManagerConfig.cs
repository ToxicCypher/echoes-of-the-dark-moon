namespace TCG.Player
{
    using UnityEngine;
    /*
    Store shared serialized variables here.
    */

    [System.Serializable]
    public class StateManagerConfig : MonoBehaviour
    {
        [Header("Gravity Configuration")]
        [Range(0.0f, -50.0f)]
        [Tooltip("The maximum downward force that can be applied to the player.")]
        [SerializeField] public float maximumGravity;
        [Range(0.0f, -50.0f)]
        [Tooltip("The maximum downward force applied consistently while grounded.")]
        [SerializeField] public float groundedGravity;

        [Header("Character Attributes")]
        [Tooltip("The agility magnitude of the character while grounded. The higher the value, the quicker the player will be able to move, the lower the value, the slower the player will be able to move.")]
        [Range(0.0f, 100.0f)]
        [SerializeField] public float agility;
        [Tooltip("The agility magnitude of the character while airborne. The higher the value, the quicker the player will be able to move, the lower the value, the slower the player will be able to move.")]
        [Range(0.0f, 100.0f)]
        [SerializeField] public float aerodynamics;
        [Tooltip("The length of time at which the player takes to align its forward with the forward direction of the camera.")]
        [Range(0.0f, 5.0f)]
        [SerializeField] public float rotationDuration;
    }

}