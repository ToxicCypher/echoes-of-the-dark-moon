using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using VDM;
using TMPro;
using Amplifi;

public class SettingsMenuController : MonoBehaviour, IUpdateSelectedHandler
{
    [Header("Settings Components")]
    [SerializeField] private Slider musicVolumeSlider;
    [SerializeField] private Slider sfxVolumeSlider;
    [SerializeField] private Slider ambienceVolumeSlider;
    [SerializeField] private Slider screenBrightnessSlider;
    [SerializeField] private TMP_Dropdown resolutionDropdown;

    [Header("Settings Components [Related TMPro]")]
    [SerializeField] private TextMeshProUGUI musicVolumeText;
    [SerializeField] private TextMeshProUGUI sfxVolumeText;
    [SerializeField] private TextMeshProUGUI ambienceVolumeText;
    [SerializeField] private TextMeshProUGUI screenBrightnessText;
    [SerializeField] private TextMeshProUGUI resolutionText;

    /* UI Focus Tracking */
    private GameObject current;

    private bool initialized = false;

    private void OnEnable()
    {
        /* Comission UI Steps Here. */
        EventSystemUtils.SetFirstFocus(gameObject.scene.name);

        /* Initial tracking of current EventSystem focus. */
        current = EventSystem.current.currentSelectedGameObject;

        /* Using Vault Data - Set Initial States of Settings Components/UI */
        musicVolumeSlider.value = Vault.Data().musicVolume;
        sfxVolumeSlider.value = Vault.Data().sfxVolume;
        ambienceVolumeSlider.value = Vault.Data().ambienceVolume;
        screenBrightnessSlider.value = Vault.Data().screenBrightness;
        resolutionDropdown.value = ResolutionUtils.GetResolutionIndexFromVector2Int(Vault.Data().resolution);

        /* Set Menu as Initialized. */
        initialized = true;
    }

    private void Update()
    {
        /* Check for input. */
        //if (GlobalObjectController.InputManager.GetButtonInput(InputType.DASH))
        //{
        //    UIRegistry.Activate(GlobalObjectController.UIManager.pauseMenu);
        //    AmplifiEngine.Core.InvokeSoundEffect(GlobalObjectController.UIManager.exit, GlobalObjectController.UIManager.sfxContext);
        //}

        ///* Frame over frame tracking of current EventSystem focus. */
        //if (current != EventSystem.current.currentSelectedGameObject)
        //{
        //    current = EventSystemUtils.SetNextFocus(current);
        //    AmplifiEngine.Core.InvokeSoundEffect(GlobalObjectController.UIManager.navigate, GlobalObjectController.UIManager.sfxContext);
        //}
    }

    private void OnDisable()
    {
        /* Decomission UI Steps Here. */
        UIRegisterData data = UIRegistry.GetRegisterData(gameObject.scene.name);
        UIRegistry.SetRegisterData(scene: gameObject.scene.name);
    }

    public void OnMusicVolumeChanged()
    {
        if (initialized)
        {
            AmplifiEngine.Core.InvokeSoundEffect(GlobalObjectController.UIManager.tick, GlobalObjectController.UIManager.sfxContext);
        }
        GlobalObjectController.AudioManager.SetMusicVolume(musicVolumeSlider.value);
    }

    public void OnSFXVolumeChanged()
    {
        if (initialized)
        {
            AmplifiEngine.Core.InvokeSoundEffect(GlobalObjectController.UIManager.tick, GlobalObjectController.UIManager.sfxContext);
        }
        GlobalObjectController.AudioManager.SetSFXVolume(sfxVolumeSlider.value);
    }

    public void OnAmbienceVolumeChanged()
    {
        if (initialized)
        {
            AmplifiEngine.Core.InvokeSoundEffect(GlobalObjectController.UIManager.tick, GlobalObjectController.UIManager.sfxContext);
        }
        GlobalObjectController.AudioManager.SetAmbienceVolume(ambienceVolumeSlider.value);
    }

    public void OnScreenBrightnessChanged()
    {
        if (initialized)
        {
            AmplifiEngine.Core.InvokeSoundEffect(GlobalObjectController.UIManager.tick, GlobalObjectController.UIManager.sfxContext);
        }
        GlobalObjectController.GraphicsManager.UpdateScreenBrightness(screenBrightnessSlider.value);
    }

    public void OnScreenResolutionChanged(int index)
    {
        GlobalObjectController.GraphicsManager.UpdateScreenResolution(ResolutionUtils.GetResolutionFromIndex(index));
    }

    public void OnControlMapping()
    {
        UIRegistry.Activate(GlobalObjectController.UIManager.controlMappingMenu);
        AmplifiEngine.Core.InvokeSoundEffect(GlobalObjectController.UIManager.enter, GlobalObjectController.UIManager.sfxContext);
    }

    public void OnUpdateSelected(BaseEventData eventData)
    {
        if (eventData.selectedObject.name == musicVolumeSlider.name)
        {
            musicVolumeText.color = musicVolumeSlider.colors.selectedColor;
        }
        else
        {
            musicVolumeText.color = musicVolumeSlider.colors.normalColor;
        }

        if (eventData.selectedObject.name == sfxVolumeSlider.name)
        {
            sfxVolumeText.color = sfxVolumeSlider.colors.selectedColor;
        }
        else
        {
            sfxVolumeText.color = sfxVolumeSlider.colors.normalColor;
        }

        if (eventData.selectedObject.name == ambienceVolumeSlider.name)
        {
            ambienceVolumeText.color = ambienceVolumeSlider.colors.selectedColor;
        }
        else
        {
            ambienceVolumeText.color = ambienceVolumeSlider.colors.normalColor;
        }

        if (eventData.selectedObject.name == screenBrightnessSlider.name)
        {
            screenBrightnessText.color = screenBrightnessSlider.colors.selectedColor;
        }
        else
        {
            screenBrightnessText.color = screenBrightnessSlider.colors.normalColor;
        }

        if (eventData.selectedObject.name == resolutionDropdown.name)
        {
            resolutionText.color = resolutionDropdown.colors.selectedColor;
        }
        else
        {
            resolutionText.color = resolutionDropdown.colors.normalColor;
        }
    }
}
