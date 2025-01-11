using Amplifi;
using Items;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InventoryMenuController : MonoBehaviour, IUserInterface
{
    [Header("Inventory Display Configuration")]
    [Tooltip("The name of the actively hovered inventory item will be output to this TMPro component.")]
    [SerializeField] private TextMeshProUGUI inventoryItemTitle;
    [Tooltip("The description of the actively hovered inventory item will be output to this TMPro component.")]
    [SerializeField] private TextMeshProUGUI inventoryItemDescription;
    [Tooltip("A list of all inventory slots.")]
    [SerializeField] private List<RectTransform> inventorySlots;

    private void OnEnable()
    {
        EventSystem.current.sendNavigationEvents = true;

        PopulateInventory();
    }

    private void Start()
    {
        /* (Re)Subscribe to delegates. */
        PlayerPackage.InventoryManager.onInventoryUpdate -= PopulateInventory;
        PlayerPackage.InventoryManager.onInventoryUpdate += PopulateInventory;
        CursorController.onUsingControllerInUI = RestoreFirstSelected;
        CursorController.onUsingControllerInUI += RestoreFirstSelected;
        CursorController.onUsingMouseInUI -= DeselectCurrentElement;
        CursorController.onUsingMouseInUI += DeselectCurrentElement;
    }

    private void Update()
    {
        /* Check for input. */
        if (PlayerPackage.InputManager.GetButtonPress(InputType.Dash))
        {
            UIRegistry.Activate(PlayerPackage.UIManager.hud);
            AmplifiEngine.Core.InvokeSoundEffect(PlayerPackage.UIManager.exit, PlayerPackage.UIManager.sfxContext);
            PlayerPackage.GameManager.SetGameState(GameState.Default);
            return;
        }
        else if (PlayerPackage.InputManager.GetButtonPress(InputType.Start))
        {
            UIRegistry.Activate(PlayerPackage.UIManager.hud);
            AmplifiEngine.Core.InvokeSoundEffect(PlayerPackage.UIManager.exit, PlayerPackage.UIManager.sfxContext);
            PlayerPackage.GameManager.SetGameState(GameState.Default);
            return;
        }
    }

    private void OnDisable()
    {
        /* Decomission UI Steps Here. */
        UIRegisterData data = UIRegistry.GetRegisterData(gameObject);
        UIRegistry.SetRegisterData(ui: gameObject);
        PlayerPackage.GameManager.SetGameState(GameState.Default);
    }

    private int GetInventoryIndexAtCursor(PointerEventData eventData)
    {
        RectTransform current = eventData.pointerEnter.gameObject.GetComponent<RectTransform>();
        int index = inventorySlots.IndexOf(current);
        return index;
    }

    private int GetInventoryIndexAtCursor(BaseEventData eventData)
    {
        RectTransform current = eventData.selectedObject.gameObject.GetComponent<RectTransform>();
        int index = inventorySlots.IndexOf(current);
        return index;
    }

    private void PopulateInventory()
    {
        List<Item> inventoryItems = PlayerPackage.InventoryManager.GetAllInventoryItems();
        for (int i = 0; i < inventoryItems.Count; i++)
        {
            if (inventoryItems[i] != null)
            {
                Image image = inventorySlots[i].GetComponent<Image>();
                inventorySlots[i].GetComponentInChildren<TextMeshProUGUI>().text = (inventoryItems[i].quantity > 0 && inventoryItems[i].definition.stackable) ? $"{inventoryItems[i].quantity}" : "";
                if (image != null)
                {
                    image.sprite = inventoryItems[i].definition.icon;
                }
            }
        }
    }

    void RestoreFirstSelected()
    {
        EventSystem.current.SetSelectedGameObject(EventSystem.current.firstSelectedGameObject);
    }

    void DeselectCurrentElement()
    {
        EventSystem.current.SetSelectedGameObject(null);
    }

    public void OnPointerEnter(PointerEventData data)
    {
        int index = GetInventoryIndexAtCursor(data);

        /* Don't attempt to retrieve item information if the pointer event rect was not in the inventory list. */
        if (index == -1) { return; }

        Item item = PlayerPackage.InventoryManager.GetInventoryItemByInventoryIndex(index);

        if (item != null)
        {
            inventoryItemTitle.text = item.name;
            inventoryItemDescription.text = item.definition.description;
        }
        else
        {
            inventoryItemTitle.text = "";
            inventoryItemDescription.text = "";
        }
    }

    public void OnPointerExit(PointerEventData data)
    {
        inventoryItemTitle.text = "";
        inventoryItemDescription.text = "";
    }

    public void OnPointerClick(PointerEventData data)
    {

    }

    public void OnSelect(BaseEventData data)
    {
        int index = GetInventoryIndexAtCursor(data);

        /* Don't attempt to retrieve item information if the pointer event rect was not in the inventory list. */
        if (index == -1) { return; }

        Item item = PlayerPackage.InventoryManager.GetInventoryItemByInventoryIndex(index);

        if (item != null)
        {
            inventoryItemTitle.text = item.name;
            inventoryItemDescription.text = item.definition.description;
        }
        else
        {
            inventoryItemTitle.text = "";
            inventoryItemDescription.text = "";
        }
    }

    public void OnSubmit(BaseEventData data)
    {

    }
}
