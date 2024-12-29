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

    /* Eventually, these scene names could be mapped to Enums. Until we have solidified UI plans, this will do. */
    [Header("UI Scenes (UI Registry Managed)")]
    [SerializeField] public GameObject pauseMenu;
    [SerializeField] public GameObject inventoryMenu;
    [SerializeField] public GameObject settingsMenu;
    [SerializeField] public GameObject controlMappingMenu;
    [SerializeField] public GameObject hud;

    [Header("UI Scenes (Not UI Registry Managed)")]
    [SerializeField] public GameObject scapeScene;

    [Header("UI Audio")]
    [SerializeField] public AudioClip navigate;
    [SerializeField] public AudioClip select;
    [SerializeField] public AudioClip enter;
    [SerializeField] public AudioClip exit;
    [SerializeField] public AudioClip tick;
    [SerializeField] public AudioClip menuAudio;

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
        /* Build register when the game starts. Now does not throw exception for duplicate registers, just ignores. */
        UIRegistry.Add(hud, new UIRegisterData(children: new List<GameObject>() { pauseMenu, inventoryMenu }, parent: null, stopMovement: false, useCursor: false));
        UIRegistry.Add(pauseMenu, new UIRegisterData(children: new List<GameObject>() { settingsMenu }, parent: hud));
        UIRegistry.Add(inventoryMenu, new UIRegisterData(children: new List<GameObject>() { }, parent: hud, stopMovement: false));
        UIRegistry.Add(settingsMenu, new UIRegisterData(children: new List<GameObject>() { controlMappingMenu }, parent: pauseMenu));
        UIRegistry.Add(controlMappingMenu, new UIRegisterData(children: new List<GameObject>() { }, parent: settingsMenu));
    }

    private void OnEnable()
    {
        /* Provision, initial UI. */
        UIRegistry.Activate(hud);
    }

    public void ToggleCursor(bool useCursor)
    {
        /* Check if we don't want a cursor. */
        if (useCursor == false) {

            /* If we don't, destroy the cursor if it exists. */
            if (cursorInstance != null)
            {
                Destroy(cursorInstance);
                cursorInstance = null;
            }
        }

        /* Otherwise we do want the cursor. */
        else
        {
            /* So create it if it does not already exist. */
            if (cursorInstance == null)
            {
                cursorInstance = Instantiate(cursor, Mouse.current.position.ReadValue(), Quaternion.identity);
            }
        }
    }

}
