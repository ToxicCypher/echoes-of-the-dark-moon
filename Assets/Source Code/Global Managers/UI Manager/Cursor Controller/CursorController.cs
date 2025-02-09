namespace TCG.UI
{

    using TCG.Input;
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
        private bool cursorAvailable = true;

        private void OnEnable()
        {
            /* Set initial scheme. */
            GlobalManager.InputManager.GetPlayerInputComponent().SwitchCurrentControlScheme(ControlSchemeUtils.ControlSchemeToString(ControlScheme.Controller));

            /* Subscribe to events. */
            GlobalManager.InputManager.GetPlayerInputComponent().onControlsChanged -= ToggleCursor;
            GlobalManager.InputManager.GetPlayerInputComponent().onControlsChanged += ToggleCursor;

            GlobalManager.GameManager.Paused.onPaused -= () => { SetSoftwareCursorAvailable(); };
            GlobalManager.GameManager.Paused.onPaused += () => { SetSoftwareCursorAvailable(); };
            GlobalManager.GameManager.Inventory.onInventory -= () => { SetSoftwareCursorAvailable(); };
            GlobalManager.GameManager.Inventory.onInventory += () => { SetSoftwareCursorAvailable(); };
            GlobalManager.GameManager.DeveloperMode.onDeveloperMode -= () => { SetSoftwareCursorAvailable(); };
            GlobalManager.GameManager.DeveloperMode.onDeveloperMode += () => { SetSoftwareCursorAvailable(); };
            GlobalManager.GameManager.Default.onDefault -= () => { SetSoftwareCursorUnavailable(); };
            GlobalManager.GameManager.Default.onDefault += () => { SetSoftwareCursorUnavailable(); };
            GlobalManager.GameManager.Cutscene.onCutscene -= () => { SetSoftwareCursorUnavailable(); };
            GlobalManager.GameManager.Cutscene.onCutscene += () => { SetSoftwareCursorUnavailable(); };
            GlobalManager.GameManager.GameOver.onGameOver -= () => { SetSoftwareCursorUnavailable(); };
            GlobalManager.GameManager.GameOver.onGameOver += () => { SetSoftwareCursorUnavailable(); };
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

        }

        public void ToggleCursor(PlayerInput input)
        {
            if (!cursorAvailable) { return; }

            /* Detect control scheme and handle accordingly. */
            ControlScheme scheme = ControlSchemeUtils.StringToControlScheme(input.currentControlScheme);
            switch (scheme)
            {
                case ControlScheme.Keyboard:
                    Cursor.visible = true;
                    break;
                case ControlScheme.Controller:
                    Cursor.visible = false;
                    break;
            }
            StartCoroutine(StateLineage.GetCurrentState().SetSelectedElement(scheme));
        }

        private void SetSoftwareCursorUnavailable()
        {
            Cursor.visible = false;
            cursorAvailable = false;
        }

        private void SetSoftwareCursorAvailable()
        {
            ControlScheme scheme = GlobalManager.InputManager.GetActiveControlScheme();
            if (scheme == ControlScheme.Keyboard)
            {
                Cursor.visible = true;
            }
            cursorAvailable = true;
        }
    } 
}