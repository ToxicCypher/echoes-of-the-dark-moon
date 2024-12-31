using Amplifi;
using Items;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InventoryMenuController : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Inventory Display Configuration")]
    [Tooltip("The name of the actively hovered inventory item.")]
    [SerializeField] private TextMeshProUGUI inventoryItemTitle;
    [Tooltip("A list of all inventory slots.")]
    [SerializeField] private List<RectTransform> inventorySlots;

    private void OnEnable()
    {
        /* Since we are not using a controller (currently) block navigation events. */
        EventSystem.current.sendNavigationEvents = false;

        PopulateInventory();
    }

    private void Start()
    {
        /* (Re)Subscribe to delegates. */
        PlayerPackage.InventoryManager.onInventoryUpdate -= PopulateInventory;
        PlayerPackage.InventoryManager.onInventoryUpdate += PopulateInventory;
    }

    private void Update()
    {
        /* Check for input. */
        if (PlayerPackage.InputManager.GetButtonPress(InputType.Dash))
        {
            UIRegistry.Activate(PlayerPackage.UIManager.hud);
            AmplifiEngine.Core.InvokeSoundEffect(PlayerPackage.UIManager.exit, PlayerPackage.UIManager.sfxContext);
            return;
        }
        else if (PlayerPackage.InputManager.GetButtonPress(InputType.Start))
        {
            UIRegistry.Activate(PlayerPackage.UIManager.hud);
            AmplifiEngine.Core.InvokeSoundEffect(PlayerPackage.UIManager.exit, PlayerPackage.UIManager.sfxContext);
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

    void IPointerEnterHandler.OnPointerEnter(PointerEventData eventData)
    {
        int index = GetInventoryIndexAtCursor(eventData);

        /* Don't attempt to retrieve item information if the pointer event rect was not in the inventory list. */
        if (index == -1) { return; }

        Item item = PlayerPackage.InventoryManager.GetInventoryItemByInventoryIndex(index);
        inventoryItemTitle.text = item != null ? item.name : "";
    }

    void IPointerExitHandler.OnPointerExit(PointerEventData eventData)
    {
        inventoryItemTitle.text = "";
    }
}
