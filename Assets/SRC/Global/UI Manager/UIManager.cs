using System.Collections.Generic;
using UnityEngine;
using Amplifi;


public class UIManager : MonoBehaviour
{

    /* Eventually, these scene names could be mapped to Enums. Until we have solidified UI plans, this will do. */
	[Header("UI Scenes (UI Registry Managed)")]
    [SerializeField] public string pauseMenu;
    [SerializeField] public string inventoryMenu;
    [SerializeField] public string settingsMenu;
    [SerializeField] public string controlMappingMenu;
    [SerializeField] public string hud;

    [Header("UI Scenes (Not UI Registry Managed)")]
    [SerializeField] public string scapeScene;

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

    [Header("Debug Option")]
    [SerializeField] public string debugMenu;
    [SerializeField] public bool debugMode;

    private void Awake()
    {
        /* Build register when the game starts. */
        UIRegistry.Add(hud, new UIRegisterData(children: new List<string>() { pauseMenu, inventoryMenu }, parent: "", stopMovement: false));
        UIRegistry.Add(pauseMenu, new UIRegisterData(children: new List<string>() { settingsMenu, debugMenu }, parent: hud));
        UIRegistry.Add(inventoryMenu, new UIRegisterData(children: new List<string>() { }, parent: hud));
        UIRegistry.Add(settingsMenu, new UIRegisterData(children: new List<string>() { controlMappingMenu }, parent: pauseMenu));
        UIRegistry.Add(controlMappingMenu, new UIRegisterData(children: new List<string>() { }, parent: settingsMenu));
        UIRegistry.Add(debugMenu, new UIRegisterData(children: new List<string>() { }, parent: pauseMenu));
    }

    private void OnEnable()
    {
        /* Provision, initial UI. */
        UIRegistry.Activate(hud);
    }

    public void Restart()
    {
        UIRegistry.Clear();
        UIRegistry.Add(hud, new UIRegisterData(children: new List<string>() { pauseMenu, inventoryMenu }, parent: "", stopMovement: false));
        UIRegistry.Add(pauseMenu, new UIRegisterData(children: new List<string>() { settingsMenu, debugMenu }, parent: hud));
        UIRegistry.Add(inventoryMenu, new UIRegisterData(children: new List<string>() { }, parent: hud));
        UIRegistry.Add(settingsMenu, new UIRegisterData(children: new List<string>() { controlMappingMenu }, parent: pauseMenu));
        UIRegistry.Add(controlMappingMenu, new UIRegisterData(children: new List<string>() { }, parent: settingsMenu));
        UIRegistry.Add(debugMenu, new UIRegisterData(children: new List<string>() { }, parent: pauseMenu));
        UIRegistry.Activate(hud);
    }
}
