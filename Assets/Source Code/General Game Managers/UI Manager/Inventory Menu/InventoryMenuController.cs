using Amplifi;
using Items;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class InventoryMenuController : MonoBehaviour
{

    [Header("Cursor Configuration")]
    [Tooltip("RectTransform that follows the cursor.")]
    [SerializeField] private RectTransform cursor;
    [Tooltip("The pointer within the cursos.")]
    [SerializeField] private RectTransform pointer;
    [Tooltip("The speed at which the cursor will move to the current selection.")]
    [SerializeField] private float cursorMoveSpeed;
    [Tooltip("The speed at which the pointer will oscillate.")]
    [SerializeField] private float pointerOscillationSpeed;

    [Header("Inventory Display Configuration")]
    [Tooltip("The name of the actively hovered inventory item.")]
    [SerializeField] private TextMeshProUGUI inventoryItemTitle;
    [Tooltip("A list of all inventory slots.")]
    [SerializeField] private List<RectTransform> inventorySlots;

    /* UI Focus Tracking */
    private GameObject current;
    Vector3 pointerInitialPosition;

    private void OnEnable()
    {
        PopulateInventory();

        /* Comission UI Steps Here. */
        EventSystemUtils.SetFirstFocus(gameObject);

        cursor.position = EventSystemUtils.GetFocusPosition();
        pointerInitialPosition = pointer.anchoredPosition;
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

        /* Frame over frame tracking of current EventSystem focus. */
        if (current != EventSystem.current.currentSelectedGameObject)
        {
            current = EventSystemUtils.SetNextFocus(current);
            AmplifiEngine.Core.InvokeSoundEffect(PlayerPackage.UIManager.navigate, PlayerPackage.UIManager.sfxContext);
        }

        AnimateCursor();
        MoveCursor();
        int currentInventoryIndex = GetInventoryIndexAtCursor();
        Item item = PlayerPackage.InventoryManager.GetInventoryItemByInventoryIndex(currentInventoryIndex);
        inventoryItemTitle.text = item != null ? item.name : "";
    }

    private void OnDisable()
    {
        /* Decomission UI Steps Here. */
        UIRegisterData data = UIRegistry.GetRegisterData(gameObject);
        UIRegistry.SetRegisterData(ui: gameObject);
        PlayerPackage.GameManager.SetGameState(GameState.Default);
    }

    private int GetInventoryIndexAtCursor()
    {
        RectTransform current = EventSystem.current.currentSelectedGameObject.GetComponent<RectTransform>();
        int index = inventorySlots.IndexOf(current);
        return index;
    }
    
    private void MoveCursor()
    {
        cursor.transform.position = Vector3.Lerp(cursor.transform.position, Mouse.current.position.ReadValue(), cursorMoveSpeed * Time.unscaledDeltaTime);
    }

    private void AnimateCursor()
    {
        /* Cursor Animation. */
        float offset = Mathf.PingPong(Time.unscaledTime * pointerOscillationSpeed, 1f) * 2f - 1f;
        pointer.anchoredPosition = pointerInitialPosition + Vector3.up * (offset * 2);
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
}
