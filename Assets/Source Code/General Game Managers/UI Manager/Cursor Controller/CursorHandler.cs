using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class CursorHandler : MonoBehaviour
{
    /* Delegates */
    public static Action onUsingMouseInUI;
    public static Action onUsingControllerInUI;

    [Header("Digital Cursor Behaviour")]
    [Tooltip("If enabled, lock the cursor to the screen bounds.")]
    [SerializeField] private bool lockCursor;

    [Header("Digital Cursor Presentation")]
    [Tooltip("The texture representation of the cursor.")]
    [SerializeField] private Texture2D cursorGraphic;
    [Tooltip("The offset from the center of the cursor where the cursor pointer is, A.K.A. 'hotspot'.")]
    [SerializeField] private Vector2 cursorHotspotOffset;
    [Tooltip("Toggle the visibility of the devices cursor at run-time.")]
    [SerializeField] private bool showCursor;

    private void OnEnable()
    {
        /* Set initial scheme. */
        PlayerPackage.InputManager.GetPlayerInputComponent().SwitchCurrentControlScheme(ControlSchemeUtils.ControlSchemeToString(ControlScheme.Controller));

        /* Subscribe to events. */
        PlayerPackage.InputManager.GetPlayerInputComponent().onControlsChanged += ToggleCursor;
    }

    private void Start()
    {
        /* Lock the cursor to the screen if specified. */
        if (lockCursor)
        {
            Cursor.lockState = CursorLockMode.Confined;
        }

        /* Show the cursor if specified. */
        Cursor.visible = showCursor;

        /* Set the cursor graphic. */
        if (cursorGraphic != null)
        {
            Cursor.SetCursor(cursorGraphic, cursorHotspotOffset, CursorMode.Auto);
        }

    }

    public void ToggleCursor(PlayerInput input)
    {
        ControlScheme scheme = ControlSchemeUtils.StringToControlScheme(input.currentControlScheme);
        switch (scheme)
        {
            case ControlScheme.Keyboard:
                onUsingMouseInUI?.Invoke();
                Cursor.visible = true;
                break;
            case ControlScheme.Controller:
                onUsingControllerInUI?.Invoke();
                Cursor.visible = false;
                break;
        }
    }

}