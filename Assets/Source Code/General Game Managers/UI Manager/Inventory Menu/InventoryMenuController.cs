using Amplifi;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InventoryMenuController : MonoBehaviour
{

    [Header("Cursor Configuration")]
    [Tooltip("RectTransform that follows the cursor.")]
    [SerializeField] private RectTransform cursor;
    [Tooltip("The speed at which the cursor will move to the current selection.")]
    [SerializeField] private float cursorMoveSpeed;
    [Tooltip("The speed at which the cursor will rotate.")]
    [SerializeField] private float cursorRotationSpeed;

    [Header("Inventory Display Configuration")]
    [Tooltip("The name of the actively hovered inventory item.")]
    [SerializeField] private TextMeshProUGUI inventoryItemTitle;
    [Tooltip("A list of all inventory slots.")]
    [SerializeField] private List<RectTransform> inventorySlots;

    /* UI Focus Tracking */
    private GameObject current;

    private void OnEnable()
    {
        PopulateInventory();

        /* Comission UI Steps Here. */
        EventSystemUtils.SetFirstFocus(gameObject);

        cursor.position = EventSystemUtils.GetFocusPosition();
                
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

        /* Frame over frame tracking of current EventSystem focus. */
        if (current != EventSystem.current.currentSelectedGameObject)
        {
            current = EventSystemUtils.SetNextFocus(current);
            AmplifiEngine.Core.InvokeSoundEffect(PlayerPackage.UIManager.navigate, PlayerPackage.UIManager.sfxContext);
        }

        AnimateCursor();

        ItemDetail item = PlayerPackage.InventoryManager.GetInventory().GetInventoryItem(EventSystem.current.currentSelectedGameObject.name);
        inventoryItemTitle.text = item != null ? item.name : "";
    }

    private void OnDisable()
    {
        /* Decomission UI Steps Here. */
        UIRegisterData data = UIRegistry.GetRegisterData(gameObject);
        UIRegistry.SetRegisterData(ui: gameObject);
        PlayerPackage.GameManager.SetGameState(GameState.Default);
    }

    private void AnimateCursor()
    {
        /* Cursor Animation. */
        cursor.Rotate(0, 0, cursorRotationSpeed * Time.unscaledDeltaTime);
        cursor.transform.position = Vector3.Lerp(cursor.transform.position, EventSystemUtils.GetFocusPosition(), cursorMoveSpeed * Time.unscaledDeltaTime);
    }

    private void PopulateInventory()
    {
        List<ItemDetail> inventoryItems = PlayerPackage.InventoryManager.GetInventory().GetAllInventoryItems();
        for (int i = 0; i < inventoryItems.Count; i++)
        {
            Image image = inventorySlots[i].GetComponent<Image>();
            inventorySlots[i].name = inventoryItems[i].name;
            inventorySlots[i].GetComponentInChildren<TextMeshProUGUI>().text = (inventoryItems[i].quantity > 0 && inventoryItems[i].definition.stackable) ? $"{inventoryItems[i].quantity}" : "";
            if (image != null)
            {
                image.sprite = inventoryItems[i].definition.icon;
            }
        }
    }

    private ItemDetail GetNextInventoryItem()
    {
        ItemDetail item = PlayerPackage.InventoryManager.GetInventory().GetInventoryItem(EventSystem.current.currentSelectedGameObject.name);
        if (item != null)
        {
            return item;
        }
        else
        {
            return null;
        }
    }
}
