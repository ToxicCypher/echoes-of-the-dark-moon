namespace TCG.UI
{

    using TCG.Game;
    using TCG.Input;
    using Amplifi;
    using Items;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using TMPro;
    using UnityEngine;
    using UnityEngine.EventSystems;
    using UnityEngine.InputSystem;
    using UnityEngine.UI;

    [Serializable]
    public class InventoryState : BaseState
    {
        [Header("General Configuration")]
        [Tooltip("The GameObject housing the UI.")]
        [SerializeField] private GameObject userInterface;

        [Header("Event System Parameters")]
        [Tooltip("The first selected game object supplied to the Event System under certain conditions.")]
        [SerializeField] private GameObject firstSelected;

        [Header("Inventory Display Configuration")]
        [Tooltip("The name of the actively hovered inventory item will be output to this TMPro component.")]
        [SerializeField] private TextMeshProUGUI inventoryItemTitle;
        [Tooltip("The description of the actively hovered inventory item will be output to this TMPro component.")]
        [SerializeField] private TextMeshProUGUI inventoryItemDescription;
        [Tooltip("A list of all inventory slots.")]
        [SerializeField] private List<RectTransform> inventorySlots;


        public override void EnterState(UIStateManager core)
        {
            /* Set Game State */
            PlayerPackage.GameManager.SwitchState(PlayerPackage.GameManager.Inventory);

            /* Set Time Scale. */
            TimeUtils.SetTimeScale(1);

            /* Enable the UI */
            userInterface.SetActive(true);

            /* Subscribe to Input Callbacks. */
            PlayerPackage.InputManager.Subscribe(OnStart, InputType.Start, started: true);
            PlayerPackage.InputManager.Subscribe(OnDash, InputType.Dash, started: true);

            /* Subscribe to Delegates. */
            PlayerPackage.InventoryManager.onInventoryUpdate += PopulateInventory;
        }

        public override void OnEnableState(UIStateManager core)
        {
            /* Allow Event System Navigation. */
            EventSystem.current.sendNavigationEvents = true;

            PopulateInventory();
        }

        public override void UpdateState(UIStateManager core)
        {

        }

        public override void LateUpdateState(UIStateManager core)
        {

        }

        public override void FixedUpdateState(UIStateManager core)
        {

        }

        public override void OnDisableState(UIStateManager core)
        {
            /* Return GameState to Default. */
            PlayerPackage.GameManager.SwitchState(PlayerPackage.GameManager.Default);

            /* Disable the UI. */
            userInterface.SetActive(false);

            /* Unsubscribe from Input Callbacks. */
            PlayerPackage.InputManager.Subscribe(OnStart, InputType.Start);
            PlayerPackage.InputManager.Subscribe(OnDash, InputType.Dash);

            /* Unsubscribe from Delegates. */
            PlayerPackage.InventoryManager.onInventoryUpdate -= PopulateInventory;
        }

        public override void ExitState(UIStateManager core)
        {
            /* Reset Event System. */
            EventSystem.current.SetSelectedGameObject(null);
        }

        public override void OnPointerEnter(PointerEventData data)
        {
            int index = GetInventoryIndexAtCursor(data);

            /* -1 Index Means Null */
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

        public override void OnPointerExit(PointerEventData data)
        {
            inventoryItemTitle.text = "";
            inventoryItemDescription.text = "";
        }

        public override void OnPointerClick(PointerEventData data)
        {

        }

        public override void OnSelect(BaseEventData data)
        {
            int index = GetInventoryIndexAtCursor(data);

            /* -1 Index Means Null */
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

        public override void OnSubmit(BaseEventData data)
        {

        }

        public override IEnumerator SetSelectedElement(ControlScheme scheme)
        {
            /* Wait for a frame to update EventSystem. */
            yield return new WaitForEndOfFrame();

            if (scheme == ControlScheme.Controller)
            {
                EventSystem.current.SetSelectedGameObject(firstSelected);
            }
            else if (scheme == ControlScheme.Keyboard)
            {
                EventSystem.current.SetSelectedGameObject(null);
            }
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

        private void OnStart(InputAction.CallbackContext context)
        {
            AmplifiEngine.Core.InvokeSoundEffect(PlayerPackage.UIManager.exit, PlayerPackage.UIManager.sfxContext);
            PlayerPackage.UIManager.SwitchState(PlayerPackage.UIManager.HUD);
        }

        private void OnDash(InputAction.CallbackContext context)
        {
            AmplifiEngine.Core.InvokeSoundEffect(PlayerPackage.UIManager.exit, PlayerPackage.UIManager.sfxContext);
            PlayerPackage.UIManager.SwitchState(PlayerPackage.UIManager.HUD);
        }

    }

}