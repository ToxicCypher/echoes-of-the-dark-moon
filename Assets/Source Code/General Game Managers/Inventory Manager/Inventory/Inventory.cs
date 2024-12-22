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
            InventoryVault.PopulateInventory(inventory, inventorySize);
        }

        /* Get Full Inventory. */
        public List<Item> GetAllInventoryItems()
        {
            return inventory;
        }

        /* Add an Item to Inventory. Respond with success/failure. */
        public (bool, Item) AddInventoryItem(string name, int quantity = 1)
        {
            name = Regex.Replace(name, "\\(.*?\\)", string.Empty).Trim();
            if (!ItemDatabase.VerifyDatabaseItemExists(name)) { return (false, null); }
            Item item = new Item(name, quantity);
            if (IsInventoryFull()) { return (false, item); }
            (bool, int) results = ItemExistsInInventory(item);
            if (results.Item1)
            {
                if (item.definition.stackable)
                {
                    IncreaseItemQuantity(results.Item2, quantity);
                }
                else
                {
                    int index = FindAvailableInventoryIndex();
                    inventory[index] = item;
                }
            }
            else
            {
                int index = FindAvailableInventoryIndex();
                inventory[index] = item;
            }
            InventoryVault.PersistInventory(inventory, inventorySize);
            return (false, item);
        }

        /* Remove an Item. Respond with (success/failure, item removed). */
        public (bool, Item) RemoveInventoryItem(string name, int index, int quantity = 1)
        {
            name = Regex.Replace(name, "\\(.*?\\)", string.Empty).Trim();
            if (!ItemDatabase.VerifyDatabaseItemExists(name)) { return (false, null); }
            Item item = new Item(name, quantity);
            (bool, int) results = ItemExistsInInventory(item);
            if (results.Item1)
            {
                if (item.definition.stackable)
                {
                    DecreaseItemQuantity(results.Item2, quantity);
                }
                else
                {
                    inventory[index] = null;
                    InventoryVault.PersistInventory(inventory, inventorySize);
                    return (true, item);
                }
            }
            else
            {
                InventoryVault.PersistInventory(inventory, inventorySize);
                return (false, item);
            }
            InventoryVault.PersistInventory(inventory, inventorySize);
            return (false, item);
        }

        private void IncreaseItemQuantity(int itemIndex, int quantity = 1)
        {
            for (int i = 0; i < quantity; i++)
            {
                inventory[itemIndex].quantity += 1;
            }

            /* Disregarding stack limites for now. */
            //if (item.definition.maximumStackAmount > item.quantity)
            //{
            //    item.quantity += quantity;
            //    if (item.quantity > item.definition.maximumStackAmount)
            //    {
            //        inventory.Add(item);
            //    }
            //}
        }

        private void DecreaseItemQuantity(int itemIndex, int quantity = 1)
        {
            for (int i = 0; i < quantity; i++)
            {
                inventory[itemIndex].quantity -= 1;
            }

            /* Disregarding stack limites for now. */
            //if (item.quantity > 0)
            //{
            //    item.quantity -= quantity;
            //    if (item.quantity <= 0)
            //    {
            //        inventory.Remove(item);
            //    }
            //}
            //else
            //{
            //    inventory.Remove(item);
            //}
        }

        /* Get Inventory Item by the Index at which it is in the Inventory. */
        public Item GetInventoryItemByInventoryIndex(int index)
        {
            if (inventory[index] == null) { return null; }
            string title = inventory[index].name;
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
            /* Ignoring stack limits for now. */
            foreach (Item item in inventory)
            {
                if (item == null)
                {
                    return false;
                }
            }
            return true;
        }

        /* Check if Item is in Inventory already. Return success/failure and inventory index of existing item. */
        public (bool, int) ItemExistsInInventory(Item item)
        {
            for (int i = 0; i < inventory.Count; i++)
            {
                if (inventory[i] == null) { continue; }
                if (inventory[i].name == item.name)
                {
                    return (true, i);
                }
            }
            return (false, -1);
        }

        /* Find First Available Slot. */
        public int FindAvailableInventoryIndex()
        {
            for (int i = 0; i < inventory.Count; i++)
            {
                if (inventory[i] == null)
                {
                    return i;
                }
            }
            throw new System.Exception("No availale inventory space. Check if inventory is full with IsInventoryFull first.");
        }

    }
}