using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    [Header("Input Action Asset")]
    [Tooltip("Provides a series of controls that will be ingested by the input manager for downstream usage.")]
    [SerializeField] private PlayerInputSystem input;

    private void Awake()
    {
        input = new PlayerInputSystem();
    }

    public PlayerInputSystem GetPlayerInputSystem()
    {
        return input;
    }
}
