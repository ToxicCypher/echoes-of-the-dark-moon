namespace UserInterface
{
    using Player;
    using System;
    using UnityEngine;
    using UnityEngine.InputSystem;

    public class CursorController : MonoBehaviour
    {
        [Header("Digital Cursor Behaviour")]
        [Tooltip("If enabled, lock the cursor to the screen bounds.")]
        [SerializeField] private bool lockCursor;

        [Header("Hardware Cursor Presentation")]
        [Tooltip("The texture representation of the cursor.")]
        [SerializeField] private Texture2D cursorGraphic;
        [Tooltip("The offset from the center of the cursor where the cursor pointer is, A.K.A. 'hotspot'.")]
        [SerializeField] private Vector2 cursorHotspotOffset;
        [Tooltip("A prefab containing the cursor that will follow the controller navigation.")]

        private void OnEnable()
        {
            /* Set initial scheme. */
            PlayerPackage.InputManager.GetPlayerInputComponent().SwitchCurrentControlScheme(ControlSchemeUtils.ControlSchemeToString(ControlScheme.Controller));

            /* Subscribe to events. */
            PlayerPackage.InputManager.GetPlayerInputComponent().onControlsChanged -= ToggleCursor;
            PlayerPackage.InputManager.GetPlayerInputComponent().onControlsChanged += ToggleCursor;

            PlayerPackage.GameManager.onPause -= () => { SetSoftwareCursorAvailable(); };
            PlayerPackage.GameManager.onPause += () => { SetSoftwareCursorAvailable(); };
            PlayerPackage.GameManager.onViewingInventory -= () => { SetSoftwareCursorUnavailable(); };
            PlayerPackage.GameManager.onViewingInventory += () => { SetSoftwareCursorUnavailable(); };
            PlayerPackage.GameManager.onDefault -= () => { SetSoftwareCursorUnavailable(); };
            PlayerPackage.GameManager.onDefault += () => { SetSoftwareCursorUnavailable(); };
            PlayerPackage.GameManager.onCutScene -= () => { SetSoftwareCursorUnavailable(); };
            PlayerPackage.GameManager.onCutScene += () => { SetSoftwareCursorUnavailable(); };
            PlayerPackage.GameManager.onGameOver -= () => { SetSoftwareCursorUnavailable(); };
            PlayerPackage.GameManager.onGameOver += () => { SetSoftwareCursorUnavailable(); };
        }

        private void Start()
        {
            /* Lock the cursor to the screen if specified. */
            if (lockCursor)
            {
                Cursor.lockState = CursorLockMode.Confined;
            }

            /* Set the cursor graphic. */
            if (cursorGraphic != null)
            {
                Cursor.SetCursor(cursorGraphic, cursorHotspotOffset, CursorMode.Auto);
            }

            /* Initially set cursor visability. */
            Cursor.visible = false;
        }

        public void ToggleCursor(PlayerInput input)
        {
            /* Detect control scheme and handle accordingly. */
            ControlScheme scheme = ControlSchemeUtils.StringToControlScheme(input.currentControlScheme);
            switch (scheme)
            {
                case ControlScheme.Keyboard:
                    StateLineage.currentState.SetSelectedElement(scheme);
                    Cursor.visible = true;
                    break;
                case ControlScheme.Controller:
                    StateLineage.currentState.SetSelectedElement(scheme);
                    Cursor.visible = false;
                    break;
            }
        }

        private void SetSoftwareCursorUnavailable()
        {
            Cursor.visible = false;
        }

        private void SetSoftwareCursorAvailable()
        {
            ControlScheme scheme = PlayerPackage.InputManager.GetActiveControlScheme();
            if (scheme == ControlScheme.Keyboard)
            {
                Cursor.visible = true;
            }
        }
    } 
}