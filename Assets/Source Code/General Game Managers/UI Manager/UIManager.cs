using System.Collections.Generic;
using UnityEngine;
using Amplifi;
using System;
using UnityEngine.InputSystem;

public class UIManager : MonoBehaviour
{
    /* delegates */
    public Action<float> onScreenBrightnessChanged;
    public Action<Vector2Int> onScreenResolutionChanged;
    public Action<float, bool> onMusicVolumeChanged;
    public Action<float, bool> onAmbienceVolumeChanged;
    public Action<float, bool> onSFXVolumeChanged;

    [Header("UI Prefabs (UI Registry Managed)")]
    [SerializeField] public GameObject pauseMenu;
    [SerializeField] public GameObject inventoryMenu;
    [SerializeField] public GameObject settingsMenu;
    [SerializeField] public GameObject controlMappingMenu;
    [SerializeField] public GameObject hud;

    [Header("UI Prefabs (Not UI Registry Managed)")]
    [SerializeField] public GameObject scapeScene;

    [Header("UI Audio")]
    [SerializeField] public AudioClip navigate;
    [SerializeField] public AudioClip select;
    [SerializeField] public AudioClip enter;
    [SerializeField] public AudioClip exit;
    [SerializeField] public AudioClip tick;
    [SerializeField] public AudioClip menuAudio;

    [Header("UI Canvases")]
    [SerializeField] public Canvas pauseMenuCanvas;
    [SerializeField] public Canvas inventoryMenuCanvas;
    [SerializeField] public Canvas settingsMenuCanvas;
    [SerializeField] public Canvas controlMappingMenuCanvas;
    [SerializeField] public Canvas hudCanvas;

    [Header("UI Input Modules")]
    [SerializeField] public PlayerInput pauseMenuPlayerInput;
    [SerializeField] public PlayerInput inventoryMenuPlayerInput;
    [SerializeField] public PlayerInput settingsMenuPlayerInput;
    [SerializeField] public PlayerInput controlMappingMenuPlayerInput;
    [SerializeField] public PlayerInput hudPlayerInput;

    [Header("UI Audio Context")]
    [SerializeField] public AmplifiContext sfxContext;
    [SerializeField] public AmplifiContext musicContext;
    [SerializeField] public AmplifiContext ambienceContext;

    [Header("General Configuration")]
    [SerializeField] public float menuTransitionDuration;
    [SerializeField] public float exitGameTransitionDuration;

    [Header("Cursor Configuration")]
    [Tooltip("A reference to the game object containing the Cursor Controller script.")]
    [SerializeField] private GameObject cursor;
    private GameObject cursorInstance;

    private void Awake()
    {
        /* Build register when the game starts. Duplicate entries are ignored. */
        UIRegistry.Add(hud, new UIRegisterData(children: new List<GameObject>() { pauseMenu, inventoryMenu }, parent: null, stopMovement: false, useCursor: false, rootCanvas: hudCanvas));
        UIRegistry.Add(pauseMenu, new UIRegisterData(children: new List<GameObject>() { settingsMenu }, parent: hud, rootCanvas: pauseMenuCanvas));
        UIRegistry.Add(inventoryMenu, new UIRegisterData(children: new List<GameObject>() { }, parent: hud, stopMovement: false, rootCanvas: inventoryMenuCanvas));
        UIRegistry.Add(settingsMenu, new UIRegisterData(children: new List<GameObject>() { controlMappingMenu }, parent: pauseMenu, rootCanvas: settingsMenuCanvas));
        UIRegistry.Add(controlMappingMenu, new UIRegisterData(children: new List<GameObject>() { }, parent: settingsMenu, rootCanvas: controlMappingMenuCanvas));
    }

    private void OnEnable()
    {
        /* Provision, initial UI. */
        UIRegistry.Activate(hud);
    }

    public void ToggleCursor(bool useCursor, Canvas rootCanvas)
    {

        /* Always destroy the cursor on UI change. */
        Destroy(cursorInstance);
        cursorInstance = null;
            
        /* Check if we want a cursor again. */
        if (useCursor == true) 
        {
            
            /* Cursor instance should always be null when we get here. */
            if (cursorInstance == null)
            {

                /* Instance the cursor. */
                cursorInstance = Instantiate(cursor, rootCanvas.transform);

                /* Set position of the cursor. */
                cursorInstance.GetComponent<RectTransform>().position = Mouse.current.position.ReadValue();
            }
        }
    }
}
