namespace Items
{
    using System.Collections.Generic;
    using System.Text.RegularExpressions;
    using VDM;

    /* Will need to add checks for exceeding the maximum stack amount when adding inventory items. + inventory size checks. */
    /* Will need to add checks for going negative when removing inventory items. + inventory size checks. */
    /* Will need to monitor inventory size and take size into account when adding/removing items. */
    /* Not doing it yet but will need to create another Item when a stack is reached. */

    public class Inventory
    {

        private List<Item> inventory;
        private int inventorySize = 25;

        public Inventory()
        {
            /* Initialize Inventory from Save Data. */
            inventory = new List<Item>();
            InventoryVault.PopulateInventory(ref inventory, inventorySize);
        }

        /* Get Full Inventory. */
        public List<Item> GetAllInventoryItems()
        {
            return inventory;
        }

        /* Add an Item to Inventory. Respond with success/failure. */
        public bool AddInventoryItem(string name, int quantity = 1)
        {
            name = Regex.Replace(name, "\\(.*?\\)", string.Empty).Trim();
            if (!ItemDatabase.VerifyDatabaseItemExists(name)) { return false; }
            Item item = new Item(name, quantity);
            if (IsInventoryFull()) { return false; }
            if (ItemExistsInInventory(item))
            {
                if (item.definition.stackable)
                {
                    IncreaseItemQuantity(item, quantity);
                }
                else
                {
                    inventory.Add(item);
                }
            }
            else
            {
                inventory.Add(item);
            }
            InventoryVault.PersistInventory(inventory, inventorySize);
            return true;
        }

        /* Remove an Item. Respond with (success/failure, item removed). */
        public (bool, Item) RemoveInventoryItem(string name, int quantity = 1)
        {
            name = Regex.Replace(name, "\\(.*?\\)", string.Empty).Trim();
            if (!ItemDatabase.VerifyDatabaseItemExists(name)) { return (false, null); }
            Item item = new Item(name, quantity);
            if (ItemExistsInInventory(item))
            {
                if (item.definition.stackable)
                {
                    DecreaseItemQuantity(item, quantity);
                }
                else
                {
                    InventoryVault.PersistInventory(inventory, inventorySize);
                    return (inventory.Remove(item), item);
                }
            }
            else
            {
                InventoryVault.PersistInventory(inventory, inventorySize);
                return (false, item);
            }
            InventoryVault.PersistInventory(inventory, inventorySize);
            return (true, item);
        }

        public void IncreaseItemQuantity(Item item, int quantity = 1)
        {
            for (int i = 0; i < quantity; i++)
            {
                // add one at a time here.
            }
            if (item.definition.maximumStackAmount > item.quantity)
            {
                item.quantity += quantity;
                if (item.quantity > item.definition.maximumStackAmount)
                {
                    inventory.Add(item);
                }
            }
        }

        public void DecreaseItemQuantity(Item item, int quantity = 1)
        {
            if (item.quantity > 0)
            {
                item.quantity -= quantity;
                if (item.quantity <= 0)
                {
                    inventory.Remove(item);
                }
            }
            else
            {
                inventory.Remove(item);
            }
        }

        /* Get Inventory Item by Name from Inventory / Vault (Not Database). */
        public Item GetInventoryItemByName(string name)
        {
            name = Regex.Replace(name, "\\(.*?\\)", string.Empty).Trim();
            if (ItemDatabase.VerifyDatabaseItemExists(name))
            {
                foreach (Item item in inventory)
                {
                    if (item.name == name)
                    {
                        return item;
                    }
                }
            }
            return null;
        }

        /* Get Inventory Item by Inventory UI Slot Name from Inventory / Vault (Not Database). */
        public Item GetInventoryItemBySlotName(string slot)
        {
            string title = Vault.Data().inventory[slot].Item1;
            if (title != null)
            {
                if (ItemDatabase.VerifyDatabaseItemExists(title))
                {
                    foreach (Item item in inventory)
                    {
                        if (item.name == title)
                        {
                            return item;
                        }
                    }
                }
            }
            return null;
        }


        /* Check if Inventory Limit is Met. */
        public bool IsInventoryFull()
        {
            //This should accept a name and also check if there is stack space available.
            if (inventory.Count < inventorySize)
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        /* Check if Item is in Inventory already. */
        public bool ItemExistsInInventory(Item item)
        {
            if (inventory.Contains(item))
            {
                return true;
            }
            return false;
        }
    }
}