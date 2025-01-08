using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using VDM;
using TMPro;
using Amplifi;
using UnityEngine.InputSystem;

public class SettingsMenuController : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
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

    private void Start()
    {
        /* Subscribe to delegates. */
        CursorHandler.onUsingControllerInUI = RestoreFirstSelected;
        CursorHandler.onUsingControllerInUI += RestoreFirstSelected;
        CursorHandler.onUsingMouseInUI -= DeselectCurrentElement;
        CursorHandler.onUsingMouseInUI += DeselectCurrentElement;
    }

    private void OnEnable()
    {
        EventSystem.current.sendNavigationEvents = true;

        /* Using Vault Data - Set Initial States of Settings Components/UI */
        musicVolumeSlider.value = Vault.Data().musicVolume;
        sfxVolumeSlider.value = Vault.Data().sfxVolume;
        ambienceVolumeSlider.value = Vault.Data().ambienceVolume;
        screenBrightnessSlider.value = Vault.Data().screenBrightness;
        resolutionDropdown.value = ResolutionUtils.GetResolutionIndexFromVector2Int(Vault.Data().resolution);
    }

    private void Update()
    {
        /* Check for input. */
        if (PlayerPackage.InputManager.GetButtonPress(InputType.Dash))
        {
            UIRegistry.Activate(PlayerPackage.UIManager.pauseMenu);
            AmplifiEngine.Core.InvokeSoundEffect(PlayerPackage.UIManager.exit, PlayerPackage.UIManager.sfxContext);
        }
    }

    private void OnDisable()
    {
        /* Decomission UI Steps Here. */
        UIRegisterData data = UIRegistry.GetRegisterData(gameObject);
        UIRegistry.SetRegisterData(ui: gameObject);
    }

    public void OnMusicVolumeChanged()
    {
        PlayerPackage.UIManager.onMusicVolumeChanged?.Invoke(musicVolumeSlider.value, false);
    }

    public void OnSFXVolumeChanged()
    {
        PlayerPackage.UIManager.onSFXVolumeChanged?.Invoke(sfxVolumeSlider.value, false);
    }

    public void OnAmbienceVolumeChanged()
    {
        PlayerPackage.UIManager.onAmbienceVolumeChanged?.Invoke(ambienceVolumeSlider.value, false);
    }

    public void OnScreenBrightnessChanged()
    {
        PlayerPackage.UIManager.onScreenBrightnessChanged?.Invoke(screenBrightnessSlider.value);
    }

    public void OnScreenResolutionChanged(int index)
    {
        PlayerPackage.UIManager.onScreenResolutionChanged?.Invoke(ResolutionUtils.GetResolutionFromIndex(index));
    }

    public void OnControlMapping()
    {
        UIRegistry.Activate(PlayerPackage.UIManager.controlMappingMenu);
        AmplifiEngine.Core.InvokeSoundEffect(PlayerPackage.UIManager.enter, PlayerPackage.UIManager.sfxContext);
    }

    void IPointerEnterHandler.OnPointerEnter(PointerEventData eventData)
    {
        TextMeshProUGUI temp;
        if (eventData.pointerEnter.gameObject.TryGetComponent<TextMeshProUGUI>(out temp)) { return; }

        AmplifiEngine.Core.InvokeSoundEffect(PlayerPackage.UIManager.navigate, PlayerPackage.UIManager.sfxContext);
    }

    void IPointerExitHandler.OnPointerExit(PointerEventData eventData)
    {

    }

    void RestoreFirstSelected()
    {
        EventSystem.current.SetSelectedGameObject(EventSystem.current.firstSelectedGameObject);
    }

    void DeselectCurrentElement()
    {
        EventSystem.current.SetSelectedGameObject(null);
    }

}
